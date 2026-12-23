// SPDX-License-Identifier: MIT
/* VBWR B
 *
 * Project: HelpMe
 * Repository: https://github.com/umbertotechnopreneur/PromptMeUp
 * Creator: Umberto Giacobbi | https://umbertogiacobbi.biz
 *
 * VibeWare: Human intent, AI execution, and plenty of tokens
 * Manifesto: https://umbertogiacobbi.biz/vibeware/manifesto
 *
 * Modified with AI: OpenAI Codex; added this header on 2026-10-10.
 * Human guidance: Umberto Giacobbi; requested VibeWare branding.
 *
 * Copyright (c) 2026 Umberto Giacobbi
 * License: MIT - see LICENSE
 *
 * VBWR E */


using HelpMe.Models;
using HelpMe.Services;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace HelpMe.Views;

/// <summary>Presents project information and supplies reusable about-page content.</summary>
public interface IAboutView
{

    #region Methods

    /// <summary>Uses a disposable fullscreen buffer when supported and ordinary scrolling output otherwise.</summary>
    void Render();

    /// <summary>Opens product information over the invoking Home view.</summary>
    void RenderFromHome() => Render();

    /// <summary>Provides shared product content, with an optional installation card for first-run setup.</summary>
    IRenderable CreateContent(bool renderInstallationCard = false);

    #endregion
}

/// <summary>Presents the project artwork and information in an adaptive, passive terminal page.</summary>
public sealed class AboutView(
    IAnsiConsole console,
    ILocalizationService text,
    IConsoleShellView shell,
    BuildInformation buildInformation,
    DiagnosticBundleService? diagnostics = null,
    ICommandClipboard? clipboard = null) : IAboutView
{

    #region Fields

    private const int MinimumWidth = 32;
    private const int MinimumHeight = 12;
    private int _offset;
    private int _lineCount;
    private int _visibleRows;
    private FullscreenFrame? _lastFrame;
    private TerminalOverlayPainter? _overlay;
    private DiagnosticBundleResult? _supportBundle;
    private DiagnosticBundleService.Preview? _preview;
    private bool _includeLogs;
    private int _aboutOffset;
    private string? _supportNotice;
    private readonly FullscreenInput _input = new(console, text);

    #endregion

    #region Methods

    /// <summary>Uses a disposable fullscreen buffer when supported and ordinary scrolling output otherwise.</summary>
    public void Render() => Render(aboveHome: false);

    /// <summary>Shows the About popup above the current Home selection.</summary>
    public void RenderFromHome() => Render(aboveHome: true);

    /// <summary>Keeps the invoking terminal view intact while the information popup owns its input.</summary>
    private void Render(bool aboveHome)
    {
        if (!console.Profile.Out.IsTerminal || Console.IsOutputRedirected || Console.IsInputRedirected)
        {
            WritePlainAbout();
            return;
        }

        if (!FullscreenViewport.CanUse(console, MinimumWidth, MinimumHeight))
        {
            TerminalTheme.WriteRule(console, text.Text("About.Title"));
            console.Write(CreateContent());
            if (diagnostics is not null)
                console.WriteLine(text.Text("About.DiagnosticsCli"));
            console.WriteLine();
            console.WriteLine();

            return;
        }

        _offset = 0;
        _lastFrame = null;
        _supportNotice = null;
        _supportBundle = null;
        _preview = null;
        _input.Reset();
        var focus = TerminalSession.For(console).HomeFocus;
        _overlay = new TerminalOverlayPainter(console,
            frame => aboveHome && frame.Width >= 60 && frame.Height >= 20
                ? HomeView.CreateBackdrop(text, shell.Options, frame, focus)
                : Text.Empty,
            maxWidth: 94, maxHeight: 23, topInset: _ => 1, bottomInset: _ => 2,
            backdropVersion: () => text.Language, centerTitle: true);

        try
        {
            FullscreenViewport.Run(console, RunLoop);
        }
        catch (InteractiveFlowCanceledException)
        {
            // Escape closes this read-only page without canceling the surrounding application.
        }
        finally
        {
            _input.Reset();
            _overlay = null;
        }
    }

    /// <summary>Provides shared product content, with an optional installation card for first-run setup.</summary>
    /// <param name="renderInstallationCard">Whether to emphasize installation details during first-run setup.</param>
    public IRenderable CreateContent(bool renderInstallationCard = false)
    {
        var banner = new ProductBanner(text);
        var installation = new InstallationInfo(text, buildInformation, renderCard: renderInstallationCard);
        var trialNotice = TrialNotice.Create(console, text, detailed: renderInstallationCard);
        if (renderInstallationCard)
        {
            return new Rows(
                new VibeWareBrand(console, banner),
                new Text(" "),
                new Text(text.Text("About.Description"), Style.Parse(TerminalTheme.Primary)),
                new Text(" "),
                installation,
                trialNotice);
        }

        return new Rows(
            banner,
            Align.Center(new Text($"{text.Text("Footer.Version")} {buildInformation.Version}", Style.Parse(TerminalTheme.Muted))),
            Text.Empty,
            Align.Center(new Text(text.Text("About.Purpose"), Style.Parse(TerminalTheme.Primary))),
            Align.Center(new Text(text.Text("About.AuthorCredit"), Style.Parse(TerminalTheme.Primary))),
            Align.Center(new Text(LicenseLine, Style.Parse(TerminalTheme.Muted))),
            Align.Center(new Text(text.Text("About.Credits"), Style.Parse(TerminalTheme.Info))),
            Text.Empty,
            installation,
            trialNotice,
            Text.Empty,
            new VibeWareBrand(console, InstallationInfo.CreateAboutLinks(text), centered: true));
    }

    #endregion

    #region Implementation

    private string LicenseLine => text.Text(TerminalSession.For(console).License?.Invoke().State
        is null or AppLicenseState.Source or AppLicenseState.Development ? "About.StackLicense" : "About.StoreLicense");

    /// <summary>Prints unwrapped URLs and plain build information for scripts and redirected streams.</summary>
    private void WritePlainAbout()
    {
        var writer = console.Profile.Out.Writer;
        writer.WriteLine($"HelpMe {buildInformation.Version}");
        writer.WriteLine(text.Text("About.Purpose"));
        writer.WriteLine("Umberto Giacobbi");
        writer.WriteLine(ProjectLinks.Website);
        writer.WriteLine($"{text.Text("About.VibeWareMember")} · {ProjectLinks.Manifesto}");
        writer.WriteLine(LicenseLine);
        writer.WriteLine(text.Text("About.Credits"));
        writer.WriteLine($"{text.Text("About.Repository")} · {ProjectLinks.Repository}");
        writer.WriteLine($"{text.Text("About.Terms")} · {ProjectLinks.Terms}");
        writer.WriteLine($"{text.Text("About.Privacy")} · {ProjectLinks.Privacy}");
        writer.WriteLine($"{text.Text("About.BuildDate")} {buildInformation.BuildTimestamp} · {buildInformation.GitCommit}");
        writer.WriteLine($".NET {Environment.Version} · {System.Runtime.InteropServices.RuntimeInformation.RuntimeIdentifier}");
        if (TerminalSession.For(console).License?.Invoke() is { } license &&
            TrialNotice.MarkupFor(text, license) is { Length: > 0 } notice)
            writer.WriteLine(Markup.Remove(notice) + " · " + AppLicense.StoreUrl);
        if (diagnostics is not null) writer.WriteLine(text.Text("About.DiagnosticsCli"));
    }

    /// <summary>Scrolls the project information while leaving a permanently focused close action available.</summary>
    private void RunLoop()
    {
        while (true)
        {
            PaintScreen();
            var key = _input.ReadKey(PaintScreen) ?? throw new IOException(text.Text("Form.EndOfInput"));

            if (!HandleKey(key)) return;
        }
    }

    /// <summary>Handles one local shortcut and returns false when the popup should close.</summary>
    internal bool HandleKey(ConsoleKeyInfo key)
    {
        if ((key.Modifiers & (ConsoleModifiers.Control | ConsoleModifiers.Alt)) != 0) return true;
        if (key.Key == ConsoleKey.Escape && _preview is not null)
        {
            _preview = null;
            _offset = _aboutOffset;
            return true;
        }
        if (key.Key is ConsoleKey.Enter or ConsoleKey.Escape or ConsoleKey.A or ConsoleKey.Q) return false;

        if (_preview is null && key.Key == ConsoleKey.V)
        {
            _supportNotice = text.Text(clipboard?.TryCopy(buildInformation.Version) == true
                ? "About.VersionCopied" : "About.CopyManually", buildInformation.Version);
            _offset = 0;
            return true;
        }

        var destination = key.Key switch
        {
            ConsoleKey.M => ProjectLinks.Manifesto,
            ConsoleKey.G => ProjectLinks.Repository,
            ConsoleKey.U => ProjectLinks.Website,
            _ => null
        };
        if (_preview is null && destination is not null)
        {
            if (!ProjectLinks.TryOpen(destination))
            {
                _supportNotice = text.Text("About.OpenLinkFailed", destination);
                _offset = 0;
            }
            return true;
        }

        if (diagnostics is not null && (_preview is null
                ? key.Key is ConsoleKey.L or ConsoleKey.E : key.Key is ConsoleKey.R or ConsoleKey.S))
        {
            RunSupportAction(key.Key);
            return true;
        }

        var maximum = Math.Max(0, _lineCount - _visibleRows);
        _offset = key.Key switch
        {
            ConsoleKey.UpArrow => Math.Max(0, _offset - 1),
            ConsoleKey.DownArrow => Math.Min(maximum, _offset + 1),
            ConsoleKey.PageUp => Math.Max(0, _offset - _visibleRows),
            ConsoleKey.PageDown => Math.Min(maximum, _offset + _visibleRows),
            ConsoleKey.Home => 0,
            ConsoleKey.End => maximum,
            _ => _offset
        };
        return true;
    }

    /// <summary>Dispatches the selected support action and displays its local result.</summary>
    private void RunSupportAction(ConsoleKey key)
    {
        try
        {
            if (key == ConsoleKey.L)
            {
                _preview = diagnostics!.CreatePreview();
                _aboutOffset = _offset;
                _includeLogs = false;
                _offset = 0;
                return;
            }
            if (key == ConsoleKey.R)
            {
                if (_preview!.Logs.Length > 0) _includeLogs = !_includeLogs;
                _offset = 0;
                return;
            }
            if (key == ConsoleKey.S)
            {
                _supportBundle = null;
                _supportBundle = diagnostics!.PrepareForSupportAsync(_preview!, _includeLogs).GetAwaiter().GetResult();
                _supportNotice = text.Text("About.DiagnosticsSaved", _supportBundle.Path, _supportBundle.LogFileCount);
            }
            else if (_supportBundle is null)
            {
                _supportNotice = text.Text("About.DiagnosticsPrepareFirst");
            }
            else
            {
                _supportNotice = text.Text(diagnostics!.OpenSupportEmail(_supportBundle)
                    ? "About.DiagnosticsEmailOpened" : "About.DiagnosticsEmailUnavailable", _supportBundle.Path);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            _supportNotice = text.Text("About.DiagnosticsFailed");
        }
        _preview = null;
        _offset = 0;
    }

    /// <summary>Fits styled content between the shared fullscreen header and footer without erasing terminal history.</summary>
    private void PaintScreen()
    {
        if (console.Profile.Width < MinimumWidth || console.Profile.Height < MinimumHeight)
        {
            _lastFrame = FullscreenViewport.BeginFrame(console, _lastFrame);
            _overlay?.InvalidateBackdrop();
            console.Write(new Rows(
                new FullscreenLine($"HelpMe · v{buildInformation.Version}", Style.Parse("bold " + TerminalTheme.Accent)),
                new FullscreenLine(text.Text("About.CloseHint"), Style.Parse(TerminalTheme.Primary))));
            return;
        }

        var overlay = _overlay!;
        var width = overlay.ContentWidth;
        var height = overlay.ContentHeight;
        _visibleRows = Math.Max(1, height - 3);
        var renderOptions = new RenderOptions(console.Profile.Capabilities, new Size(width, height));
        var lines = Segment.SplitLines(CreatePopupContent(width, _visibleRows).Render(renderOptions, width)).ToArray();

        _lineCount = lines.Length;
        _offset = Math.Clamp(_offset, 0, Math.Max(0, _lineCount - _visibleRows));
        var range = _lineCount > _visibleRows
            ? "↑↓  " + text.Text("Help.Browse.Range", _offset + 1, Math.Min(_lineCount, _offset + _visibleRows), _lineCount)
            : " ";
        if (!console.Profile.Capabilities.Unicode) range = range.Replace("↑↓", "^v", StringComparison.Ordinal);
        var footer = new IRenderable[]
        {
            Align.Center(new FullscreenLine(range, Style.Parse(TerminalTheme.Muted))),
            new ThemeSeparator(),
            Align.Center(new FullscreenLine(_preview is null ? text.Text("About.CloseHint") : "[Esc] " + text.Text("Common.Back"),
                Style.Parse(TerminalTheme.Primary)))
        };
        overlay.PaintWithFooter(new VisibleLines(lines.Skip(_offset).Take(_visibleRows).ToArray()), footer, text.Text("About.Title"));
    }

    /// <summary>Places project identity and keyboard links before installation and credit details.</summary>
    internal IRenderable CreatePopupContent(int width, int visibleRows)
    {
        if (_preview is not null)
        {
            var state = _preview.Logs.Length == 0 ? text.Text("About.NoLogs")
                : (_includeLogs ? "[x] " : "[ ] ") + text.Text("About.AddLogs", _preview.Logs.Length);
            return new Rows(
                new Text(text.Text("About.Review"), Style.Parse("bold " + TerminalTheme.Primary)),
                new Text(state, Style.Parse(TerminalTheme.Info)),
                new Text(text.Text("About.SaveZip"), Style.Parse(TerminalTheme.Info)),
                Text.Empty,
                new Text(_preview.Describe(_includeLogs), Style.Parse(TerminalTheme.Primary)));
        }

        var website = "[U] umbertogiacobbi.biz";
        var repository = "[G] " + text.Text("About.Repository");
        var links = new List<IRenderable>
        {
            Align.Center(new Text("[M] " + text.Text("About.Manifesto"), Style.Parse("underline " + TerminalTheme.Info)))
        };
        var linkStyle = Style.Parse("underline " + TerminalTheme.Info);
        if (TerminalText.Width(repository + website) + 4 <= width)
            links.Add(Align.Center(new Paragraph().Append(repository, linkStyle).Append("    ").Append(website, linkStyle)));
        else
        {
            links.Add(Align.Center(new Text(repository, linkStyle)));
            links.Add(Align.Center(new Text(website, linkStyle)));
        }

        var rows = new List<IRenderable>();
        if (_supportNotice is not null)
            rows.Add(new Text(_supportNotice, Style.Parse(TerminalTheme.Info)));
        if (visibleRows >= 12 && width >= 42)
            rows.Add(Align.Center(new WelcomeBanner(compact: false)));
        var version = $"HelpMe {buildInformation.Version}";
        var copyHint = "[V] " + text.Text("About.CopyVersion");
        if (TerminalText.Width(version + copyHint) + 3 <= width)
            rows.Add(Align.Center(new Paragraph().Append(version, Style.Parse("bold " + TerminalTheme.Primary))
                .Append("   ").Append(copyHint, Style.Parse(TerminalTheme.Info))));
        else
        {
            rows.Add(Align.Center(new Text(version, Style.Parse("bold " + TerminalTheme.Primary))));
            rows.Add(Align.Center(new Text(copyHint, Style.Parse(TerminalTheme.Info))));
        }
        rows.AddRange([
            Align.Center(new Text(text.Text("About.Purpose"), Style.Parse(TerminalTheme.Muted))),
            Align.Center(new Text(text.Text("About.AuthorCredit"), Style.Parse(TerminalTheme.Primary))),
            Align.Center(new Text(text.Text("About.VibeWareMember"), Style.Parse(TerminalTheme.Primary))),
            new Rows(links),
            Align.Center(new Text(LicenseLine, Style.Parse(TerminalTheme.Muted))),
            Align.Center(new Text(text.Text("About.Credits"), Style.Parse(TerminalTheme.Info))),
            TrialNotice.Create(console, text)
        ]);
        if (diagnostics is not null)
            rows.Add(new Text(text.Text(_supportBundle is null ? "About.DiagnosticsPreviewShortcut" : "About.DiagnosticsShortcuts"),
                Style.Parse(TerminalTheme.Info)));
        rows.AddRange([
            Text.Empty,
            new InstallationInfo(text, buildInformation, renderCard: false),
            new VibeWareBrand(console, InstallationInfo.CreateAboutLinks(text), centered: true)
        ]);
        return new Rows(rows);
    }

    #endregion

    #region Types

    /// <summary>Preserves the already wrapped text, letter shapes, and link styles within the visible body rows.</summary>
    private sealed class VisibleLines(IReadOnlyList<SegmentLine> lines) : IRenderable
    {

        #region Methods

        /// <summary>Accepts the content width assigned by the shared fullscreen margins.</summary>
        public Measurement Measure(RenderOptions options, int maxWidth) => new(0, Math.Max(0, maxWidth));

        /// <summary>Emits only complete measured lines while preserving every terminal-cell boundary.</summary>
        public IEnumerable<Segment> Render(RenderOptions options, int maxWidth)
        {
            foreach (var line in lines)
            {
                foreach (var segment in Segment.Truncate(line, maxWidth))
                {
                    yield return segment;
                }

                yield return Segment.LineBreak;
            }
        }

        #endregion
    }

    #endregion
}
