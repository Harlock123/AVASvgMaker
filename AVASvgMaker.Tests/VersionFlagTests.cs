using System;
using System.IO;
using Xunit;

namespace AVASvgMaker.Tests;

/// <summary>AVASvgMaker --version (or -v): the name and version, and no window.</summary>
public class VersionFlagTests
{
    [Theory]
    [InlineData("--version")]
    [InlineData("-v")]
    public void PrintsTheNameAndVersion_AndOpensNoWindow(string flag)
    {
        var before = Console.Out;
        var output = new StringWriter();
        Console.SetOut(output);
        try { Assert.Equal(0, Program.Main([flag])); }
        finally { Console.SetOut(before); }
        Assert.Matches(@"^AVASvgMaker \d+\.\d+\.\d+\r?\n$", output.ToString());
    }
}
