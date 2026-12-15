using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Xunit;

namespace AVASvgMaker.Tests;

/// <summary>The program's icon: on every window, in the program, and the Linux desktop entry (install-desktop).</summary>
public class AppIconTests
{
    [AvaloniaFact]
    public void EveryWindow_WearsTheIcon()
    {
        // App.axaml's style gives every Window the icon once it is shown: the main window, a plain one (as the AI
        // menu's dialogs are), and every dialog that can be made from words alone.
        Assert.True(HasIcon(new MainWindow()), "MainWindow has no icon");
        Assert.True(HasIcon(new Window()), "a plain Window has no icon");
        var dialogs = typeof(MainWindow).Assembly.GetTypes()
            .Where(t => typeof(Window).IsAssignableFrom(t) && !t.IsAbstract && t != typeof(MainWindow))
            .Select(t => t.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .FirstOrDefault(c => c.GetParameters().All(p => p.ParameterType == typeof(string) || p.ParameterType == typeof(bool))))
            .OfType<ConstructorInfo>()
            .ToList();
        Assert.True(dialogs.Count >= 3, $"only {dialogs.Count} dialogs could be made");
        foreach (var ctor in dialogs)
        {
            var args = ctor.GetParameters().Select(p => p.ParameterType == typeof(bool) ? (object)false : "x").ToArray();
            Assert.True(HasIcon((Window)ctor.Invoke(args)), $"{ctor.DeclaringType!.Name} has no icon");
        }
    }

    private static bool HasIcon(Window window)
    {
        window.Show();
        try { return window.Icon is not null; }
        finally { window.Close(); }
    }

    [Fact]
    public void TheProgram_CarriesThePictureForTheDesktopEntry()
    {
        using var png = typeof(DesktopEntry).Assembly.GetManifestResourceStream("AppIcon.png");
        Assert.NotNull(png);
        var header = new byte[8];
        png.ReadExactly(header);
        Assert.Equal(new byte[] { 0x89, (byte)'P', (byte)'N', (byte)'G', 0x0D, 0x0A, 0x1A, 0x0A }, header);
    }

    [Fact]
    public void TheEntry_RunsTheProgram_WithItsIcon_AndMatchesItsWindow()
    {
        var lines = DesktopEntry.Text("/opt/AVASvgMaker/AVASvgMaker", "/home/me/.local/share/icons/hicolor/512x512/apps/avasvgmaker.png").Split('\n');
        Assert.Equal("[Desktop Entry]", lines[0]);
        Assert.Contains("Name=AVASvgMaker", lines);
        Assert.Contains("Exec=\"/opt/AVASvgMaker/AVASvgMaker\"", lines);
        Assert.Contains("TryExec=/opt/AVASvgMaker/AVASvgMaker", lines);
        Assert.Contains("Icon=/home/me/.local/share/icons/hicolor/512x512/apps/avasvgmaker.png", lines);
        Assert.Contains("Categories=Graphics;2DGraphics;VectorGraphics;", lines);
        Assert.Contains("StartupWMClass=AVASvgMaker", lines);
    }

    [Theory]
    [InlineData("/opt/My Apps/AVASvgMaker", "\"/opt/My Apps/AVASvgMaker\"")]
    [InlineData("/opt/a\"b/AVASvgMaker", "\"/opt/a\\\\\"b/AVASvgMaker\"")]
    [InlineData("/opt/$HOME/AVASvgMaker", "\"/opt/\\\\$HOME/AVASvgMaker\"")]
    [InlineData("/opt/100%/AVASvgMaker", "\"/opt/100%%/AVASvgMaker\"")]
    public void Exec_QuotesThePath_AsTheSpecSays(string path, string expected) =>
        Assert.Equal(expected, DesktopEntry.Quote(path));

    [Fact]
    public void Install_WritesTheEntryAndIcon_AndUninstallTakesThemAway()
    {
        var home = Directory.CreateTempSubdirectory();
        try
        {
            var written = DesktopEntry.Install(home.FullName, "/opt/AVASvgMaker/AVASvgMaker", [1, 2, 3]);
            Assert.Equal([Path.Combine(home.FullName, "applications", "avasvgmaker.desktop"),
                          Path.Combine(home.FullName, "icons", "hicolor", "512x512", "apps", "avasvgmaker.png")], written);
            Assert.Contains("Icon=" + written[1], File.ReadAllText(written[0]));
            DesktopEntry.Install(home.FullName, "/elsewhere/AVASvgMaker", [4]);       // after moving: replaced
            Assert.Contains("TryExec=/elsewhere/AVASvgMaker", File.ReadAllText(written[0]));
            Assert.Equal(written, DesktopEntry.Uninstall(home.FullName));
            Assert.Empty(DesktopEntry.Uninstall(home.FullName));
        }
        finally { home.Delete(recursive: true); }
    }

    [Fact]
    public void TheCommands_AreRecognised_AndTheDataFolderIsXdgs()
    {
        Assert.True(DesktopEntry.IsCommand(["install-desktop"]));
        Assert.True(DesktopEntry.IsCommand(["UNINSTALL-DESKTOP"]));
        Assert.False(DesktopEntry.IsCommand(["--mcp"]));
        Assert.False(DesktopEntry.IsCommand([]));
        Assert.Equal("/data", DesktopEntry.DataHome("/data", "/home/me"));
        Assert.Equal(Path.Combine("/home/me", ".local", "share"), DesktopEntry.DataHome(null, "/home/me"));
        Assert.Equal(Path.Combine("/home/me", ".local", "share"), DesktopEntry.DataHome("relative", "/home/me"));
    }
}
