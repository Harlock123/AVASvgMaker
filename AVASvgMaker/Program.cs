using Avalonia;
using System;

namespace AVASvgMaker;

class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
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
}
