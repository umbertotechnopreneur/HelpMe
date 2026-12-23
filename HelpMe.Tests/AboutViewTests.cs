// SPDX-License-Identifier: MIT

using System.IO.Compression;
using HelpMe.Models;
using HelpMe.Services;
using HelpMe.Views;
using Microsoft.Extensions.Logging.Abstractions;
using Spectre.Console;

namespace HelpMe.Tests;

/// <summary>Exercises the About popup without touching the desktop, system clipboard or network.</summary>
public sealed class AboutViewTests
{
    private static readonly BuildInformation Build = new("1.2.3", "private-builder", DateTimeOffset.UnixEpoch, "abc012345678");

    /// <summary>Checks identity, shortcut labels, attribution and the accessible plain alternative in every language.</summary>
    [Theory]
    [InlineData(60, 24, false)]
    [InlineData(80, 24, true)]
    [InlineData(120, 32, true)]
    public void AboutKeepsEssentialDetailsAcrossSizesAndLanguages(int width, int height, bool unicode)
    {
        foreach (var language in SupportedLanguages.Codes)
        {
            using var output = new StringWriter();
            var (console, text, shell) = CreateConsole(output, language, width, height, unicode);
            var view = new AboutView(console, text, shell, Build);
            var contentWidth = Math.Min(94, width - 9) - 6;
            var rows = Math.Min(23, height - 4) - 7;
            console.Profile.Width = contentWidth;
            console.Write(view.CreatePopupContent(contentWidth, rows));
            var body = output.ToString().ReplaceLineEndings("\n").Split('\n');
            var firstPage = string.Join('\n', body.Take(rows));
            Assert.Contains("HelpMe 1.2.3", firstPage);
            Assert.Contains("Umberto Giacobbi", firstPage);
            Assert.Contains("[V] " + text.Text("About.CopyVersion"), firstPage);
            Assert.Contains("[M]", firstPage);
            Assert.Contains("[G]", firstPage);
            Assert.Contains("[U]", firstPage);
            Assert.Contains("hm --third-party", output.ToString());
            Assert.DoesNotContain(Build.MachineName, output.ToString());
            Assert.All(body, row => Assert.InRange(TerminalText.Width(row), 0, contentWidth));

            output.GetStringBuilder().Clear();
            view.Render();
            var plain = output.ToString();
            Assert.StartsWith("HelpMe 1.2.3" + Environment.NewLine, plain);
            Assert.Contains(ProjectLinks.Manifesto, plain);
            Assert.Contains(ProjectLinks.Repository, plain);
            Assert.Contains(ProjectLinks.Privacy, plain);
            Assert.Contains(ProjectLinks.Terms, plain);
            Assert.Contains(text.Text("About.Purpose"), plain);
            Assert.DoesNotContain('\x1b', plain);
            Assert.DoesNotContain(Build.MachineName, plain);

            output.GetStringBuilder().Clear();
            shell.RenderVersion(Build);
            Assert.Equal("HelpMe 1.2.3" + Environment.NewLine, output.ToString());
        }
    }

    /// <summary>Checks that only V copies, with an explicit fallback and independent close actions.</summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CopyUsesOnlyTheVersion(bool accepted)
    {
        using var output = new StringWriter();
        var (console, text, shell) = CreateConsole(output, "it", 80, 24, true);
        var copies = new List<string>();
        var clipboard = TestProxy.Create<ICommandClipboard>((_, args) =>
        {
            copies.Add((string)args![0]!);
            return accepted;
        });
        var view = new AboutView(console, text, shell, Build, clipboard: clipboard);
        Assert.True(view.HandleKey(new('\u0016', ConsoleKey.V, false, false, true)));
        Assert.Empty(copies);
        Assert.True(view.HandleKey(new('v', ConsoleKey.V, false, false, false)));
        console.Write(view.CreatePopupContent(65, 13));
        Assert.Contains(text.Text(accepted ? "About.VersionCopied" : "About.CopyManually", Build.Version), output.ToString());
        foreach (var key in new[] { ConsoleKey.A, ConsoleKey.Enter, ConsoleKey.Escape })
            Assert.False(view.HandleKey(new('\0', key, false, false, false)));
        Assert.Equal(Build.Version, Assert.Single(copies));
    }

    /// <summary>Checks preview cancellation and the optional inclusion of logs using only synthetic data.</summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DiagnosticArchiveRequiresConfirmationAndSeparateLogOptIn(bool includeLogs)
    {
        using var fixture = new RegressionFixture();
        using var output = new StringWriter();
        var (console, text, shell) = CreateConsole(output, "en", 80, 24, true);
        var diagnostics = new DiagnosticBundleService(fixture.Paths, new SensitiveDataRedactor(), NullLogger<DiagnosticBundleService>.Instance);
        var log = Path.Combine(fixture.Paths.LogsDirectory, "helpme-test.log");
        File.WriteAllText(log, "synthetic message");
        File.SetLastWriteTimeUtc(log, DateTime.UtcNow.AddHours(-1));
        var directory = Path.Combine(fixture.Paths.DataDirectory, "diagnostics");
        var view = new AboutView(console, text, shell, Build, diagnostics);
        Assert.True(view.HandleKey(new('l', ConsoleKey.L, false, false, false)));
        Assert.True(view.HandleKey(new('\0', ConsoleKey.Escape, false, false, false)));
        Assert.False(Directory.Exists(directory));
        Assert.True(view.HandleKey(new('l', ConsoleKey.L, false, false, false)));
        if (includeLogs) Assert.True(view.HandleKey(new('r', ConsoleKey.R, false, false, false)));
        console.Write(view.CreatePopupContent(65, 13));
        Assert.Contains("\"includedFiles\": " + (includeLogs ? 1 : 0), output.ToString());
        Assert.False(Directory.Exists(directory));
        Assert.True(view.HandleKey(new('s', ConsoleKey.S, false, false, false)));
        using var zip = ZipFile.OpenRead(Assert.Single(Directory.GetFiles(directory, "*.zip")));
        Assert.Equal(includeLogs, zip.GetEntry("logs/helpme-test.log") is not null);
        Assert.NotNull(zip.GetEntry("diagnostics.json"));
    }

    /// <summary>Uses a fixed terminal size and a memory writer rather than real console input.</summary>
    private static (IAnsiConsole Console, LocalizationService Text, ConsoleShellView Shell) CreateConsole(
        StringWriter output, string language, int width, int height, bool unicode)
    {
        var console = AnsiConsole.Create(new AnsiConsoleSettings { Out = new AnsiConsoleOutput(output), Ansi = AnsiSupport.No });
        console.Profile.Width = width;
        console.Profile.Height = height;
        console.Profile.Capabilities.Unicode = unicode;
        var text = new LocalizationService();
        text.SetLanguage(language);
        var shell = new ConsoleShellView(console, text, new AlwaysShowProjectBannerSchedule());
        shell.Configure(new ConsoleRenderOptions(NoAnimation: true, NoEmoji: !unicode));
        return (console, text, shell);
    }
}
