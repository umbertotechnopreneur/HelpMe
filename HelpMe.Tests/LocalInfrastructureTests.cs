// SPDX-License-Identifier: MIT

using HelpMe.Infrastructure;
using HelpMe.Services;
using HelpMe.Views;
using Serilog.Events;
using Serilog.Parsing;

namespace HelpMe.Tests;

/// <summary>Exercises the locally owned diagnostics, process monitor and file navigation without external services.</summary>
public sealed class LocalInfrastructureTests
{
    /// <summary>Checks that support logs keep one UTC line and omit addresses, tokens and exception text.</summary>
    [Fact]
    public void SupportLogRedactsPrivateValues()
    {
        var timestamp = new DateTimeOffset(2026, 10, 10, 12, 0, 0, TimeSpan.FromHours(2));
        var template = new MessageTemplateParser().Parse("Sample user@example.org\r\nBearer example-token");
        var entry = new LogEvent(timestamp, LogEventLevel.Warning, new InvalidOperationException("sensitive detail"), template, []);
        using var output = new StringWriter();

        new VibeWareDiagnostics.SupportFormatter().Format(entry, output);

        var row = output.ToString().TrimEnd();
        Assert.StartsWith("2026-10-10T10:00:00.000Z [WRN]", row);
        Assert.Contains("[redacted]", row);
        Assert.Contains(nameof(InvalidOperationException), row);
        Assert.DoesNotContain("user@example.org", row);
        Assert.DoesNotContain("example-token", row);
        Assert.DoesNotContain("sensitive detail", row);
        Assert.DoesNotContain("\n", row);
    }

    /// <summary>Ensures an invalid memory budget cannot arm an immediate shutdown.</summary>
    [Fact]
    public void WatchdogRejectsInvalidBudget()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ProcessMemoryWatchdog("HelpMe", Path.GetTempPath(), 0));
    }

    /// <summary>Disposing an idle monitor repeatedly leaves the shutdown callback untouched.</summary>
    [Fact]
    public void WatchdogDisposesWithoutRequestingShutdown()
    {
        var requested = false;
        using var monitor = new ProcessMemoryWatchdog("HelpMe", Path.GetTempPath(), long.MaxValue, () => requested = true);
        monitor.Dispose();
        Assert.False(monitor.Triggered);
        Assert.False(requested);
    }

    /// <summary>Verifies directory-only selection, manual fallback after a missing folder and inert file labels.</summary>
    [Fact]
    public void FolderNavigationSeparatesFilesAndDirectories()
    {
        using var fixture = new RegressionFixture();
        var root = fixture.Paths.DataDirectory;
        var folder = Directory.CreateDirectory(Path.Combine(root, "sample entries"));
        var path = Path.Combine(root, "[demo].txt");
        File.WriteAllText(path, "Example");

        var files = CliPathListing.Read(root, false, default);
        Assert.False(files.Failed);
        Assert.Contains(files.Entries, item => !item.Folder && item.FullPath == path);
        var folders = CliPathListing.Read(root, true, default);
        Assert.Contains(folders.Entries, item => item.Folder && item.FullPath == folder.FullName);
        Assert.All(folders.Entries, item => Assert.True(item.Folder));
        var missing = CliPathListing.Read(Path.Combine(root, "missing"), false, default);
        Assert.True(missing.Failed);
        Assert.Equal(root, missing.Parent);
    }

    /// <summary>Ensures an accented character or emoji is erased as a single search term element.</summary>
    [Theory]
    [InlineData("a💬", "a")]
    [InlineData("ae\u0301", "a")]
    [InlineData("", "")]
    public void PaletteBackspaceDeletesOneElement(string text, string expected)
    {
        Assert.Equal(expected, TerminalPalette.Backspace(text));
    }
}
