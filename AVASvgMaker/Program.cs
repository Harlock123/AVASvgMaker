using Avalonia;
using System;
using System.Runtime.InteropServices;

namespace AVASvgMaker;

class Program
{
    /// <summary>"1.22.0", from the Version the build passes in (the csproj's, or the release tag's).</summary>
    public static string Version =>
        typeof(Program).Assembly.GetName().Version is { } v ? $"{v.Major}.{v.Minor}.{v.Build}" : "?";

    [STAThread]
    public static int Main(string[] args)
    {
        // --version (or -v): the name and version, and no window. A WinExe has no console of its own on
        // Windows, so it borrows the one it was started from to print.
        if (args is ["--version" or "-v"])
        {
            if (OperatingSystem.IsWindows())
                AttachConsole(-1);
            Console.WriteLine($"AVASvgMaker {Version}");
            return 0;
        }
        // Linux: put the program in the app launcher, with its icon (or take it out); no window opens.
        if (DesktopEntry.IsCommand(args)) return DesktopEntry.Run(args[0].ToLowerInvariant(), Console.Out, Console.Error);
        // AVASvgMaker --mcp: the MCP server for AI agents, with no window (see Agents/AgentMain).
        return Agents.Mcp.McpCommandLine.Wanted(args) ? Agents.AgentMain.Run(args) : BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();

    [DllImport("kernel32.dll")]
    private static extern bool AttachConsole(int processId);
}
