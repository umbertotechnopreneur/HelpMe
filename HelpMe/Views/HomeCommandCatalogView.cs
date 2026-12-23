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
 * Copyright (c) 2026 Umberto Giacobbi
 * License: MIT - see LICENSE
 *
 * VBWR E */


using HelpMe.Models;
using HelpMe.Services;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace HelpMe.Views;

/// <summary>Finds CLI tasks by intent and collects their inputs without running processes in the view.</summary>
internal sealed class HomeCommandCatalogView(IAnsiConsole console, ILocalizationService text, ConsoleRenderOptions options)
{
    private static readonly HomeCommand Preferences = new("Cli.Preferences", "Cli.Display", "Cli.Shared", ["Ctrl+K"]);

    /// <summary>Adds the presentation-only command to the same live search as launchable tasks.</summary>
    private IReadOnlyList<HomeCommand> Find(string query)
    {
        var matches = HomeCommandCatalog.Find(query, key => text.Text(key), text.Culture).ToList();
        var labels = text.Text(Preferences.LabelKey) + " " + text.Text(Preferences.HelpKey) + " preferences Ctrl+K";
        if (text.Culture.CompareInfo.IndexOf(labels, query,
            System.Globalization.CompareOptions.IgnoreCase | System.Globalization.CompareOptions.IgnoreNonSpace) >= 0)
            matches.Insert(Math.Min(1, matches.Count), Preferences);
        return matches;
    }

    /// <summary>Collects a task and its arguments, allowing the user to back out before dispatch.</summary>
    internal async Task<string[]?> ChooseAsync(int maximumCharacters, CancellationToken ct)
    {
        HomeCommand? command = null;
        if (FullscreenViewport.CanUse(console))
            FullscreenViewport.Run(console, () => command = Browse(ct));
        else
            command = await BrowseScrollingAsync(ct).ConfigureAwait(false);
        if (command is null) return null;

        TerminalTheme.WriteRule(console, text.Text(command.LabelKey), TerminalTheme.Accent);
        console.WriteLine("hm " + string.Join(' ', command.Arguments));
        var values = new List<string>();
        foreach (var field in command.Fields ?? [])
        {
            var label = FieldLabel(field);
            if (FullscreenViewport.CanUse(console)
                && (field.Option == "--file" || field.Option == "--output" && command.Arguments[0] == "--preview"))
            {
                (bool Accepted, string? Value) result = default;
                FullscreenViewport.Run(console, () => result = PickPath(command, field, maximumCharacters, ct));
                if (!result.Accepted) return null;
                if (result.Value is { } path)
                {
                    console.WriteLine(label + " · " + path);
                    values.Add(path);
                    continue;
                }
            }
            var prompt = new TextPrompt<string>(Markup.Escape(label) + " ").AllowEmpty()
                .Validate(value => value.Length > maximumCharacters
                    ? ValidationResult.Error(Markup.Escape(text.Text("Chat.InputTooLong", maximumCharacters)))
                    : !field.Optional && string.IsNullOrWhiteSpace(value)
                        ? ValidationResult.Error(Markup.Escape(label)) : ValidationResult.Success());
            values.Add(await prompt.ShowAsync(console, ct).ConfigureAwait(false));
        }
        if (command.Arguments[0] is "--reset" or "--forget")
        {
            console.WriteLine(text.Text(command.DetailKey));
            var confirmation = await TerminalChoiceMenu.SelectActionAsync<bool>(console, text,
                [new(false, text.Text("Common.Cancel"), Tone: TerminalMenuTone.Muted),
                 new(true, text.Text(command.LabelKey), Tone: TerminalMenuTone.Danger)], ct).ConfigureAwait(false);
            if (!confirmation.Value) return null;
        }
        return command.Bind(values);
    }

    /// <summary>Browses files or preview directories in a disposable dialog and keeps manual path entry available.</summary>
    private (bool Accepted, string? Value) PickPath(HomeCommand command, HomeCommandField field, int limit, CancellationToken ct)
    {
        var foldersOnly = field.Option == "--output";
        var allowFolder = command.Arguments[0] == "--preview";
        var dialog = new TerminalPalette(console, text, new FullscreenInput(console, text),
            frame => HomeView.CreateBackdrop(text, options, frame, HomeAction.Catalog), ct);
        string? directory = null;
        while (true)
        {
            var listing = CliPathListing.Read(directory, foldersOnly, ct);
            var labels = new List<string> { text.Text(listing.Failed ? "Cli.FolderError" : "Cli.TypePath") };
            var skip = field.Optional ? labels.Count : -1;
            if (field.Optional) labels.Add(text.Text("Cli.Skip"));
            var here = allowFolder && !listing.Failed ? labels.Count : -1;
            if (here >= 0) labels.Add(text.Text("Cli.UseFolder"));
            var up = listing.Parent is not null ? labels.Count : -1;
            if (up >= 0) labels.Add("↑  ..");
            var start = labels.Count;
            labels.AddRange(listing.Entries.Select(item => (item.Folder ? "›  " : "   ") + item.Name));
            var title = FieldLabel(field) + " · " + TerminalText.VisibleControls(listing.DirectoryPath);
            var choice = dialog.Choose(title, labels);
            if (choice is null) return (false, null);
            if (choice == 0) return (true, null);
            if (choice == skip) return (true, "");
            if (choice == up)
            {
                directory = listing.Parent;
                continue;
            }
            string path;
            if (choice == here) path = listing.DirectoryPath;
            else
            {
                var entry = listing.Entries[choice.Value - start];
                if (entry.Folder)
                {
                    directory = entry.FullPath;
                    continue;
                }
                path = entry.FullPath;
            }
            if (path.Length <= limit && !path.Any(char.IsControl)) return (true, path);
            dialog.Help(FieldLabel(field), text.Text("Chat.InputTooLong", limit));
        }
    }

    /// <summary>Filters tasks on each keystroke in an alternate buffer, retaining the selection on resize.</summary>
    private HomeCommand? Browse(CancellationToken ct)
    {
        var keyboard = new FullscreenInput(console, text);
        var session = TerminalSession.For(console);
        TerminalPalette Palette() => new(console, text, keyboard,
            frame => HomeView.CreateBackdrop(text, session.Options, frame, session.HomeFocus), ct);
        var query = "";
        var index = 0;
        var matches = Find(query);
        FullscreenFrame? previous = null;
        void Paint()
        {
            previous = FullscreenViewport.BeginFrame(console, previous);
            PaintFullscreen(previous.Value, query, matches, index);
        }
        while (true)
        {
            Paint();
            var key = keyboard.ReadKey(Paint, cancellationToken: ct, allowEndOfInput: true);
            if (key is null || key.Value.Key == ConsoleKey.Escape) return null;
            if (console.Profile.Width < 60 || console.Profile.Height < 20) continue;
            if (TerminalPalette.IsShortcut(key.Value))
            {
                Palette().Preferences();
                return null;
            }
            switch (key.Value.Key)
            {
                case ConsoleKey.F1:
                    Palette().Help(text.Text("Home.Catalog"), text.Text("Catalog.Keys"),
                        matches.Count > 0 ? text.Text(matches[index].DetailKey) : text.Text("Catalog.Empty"),
                        "Ctrl+K · " + text.Text("Cli.Preferences"));
                    previous = null;
                    continue;
                case ConsoleKey.Enter:
                    if (matches.Count > 0 && matches[index] == Preferences)
                    {
                        Palette().Preferences();
                        return null;
                    }
                    if (matches.Count > 0) return matches[index];
                    continue;
                case ConsoleKey.UpArrow: index = Math.Max(0, index - 1); continue;
                case ConsoleKey.DownArrow: index = Math.Max(0, Math.Min(matches.Count - 1, index + 1)); continue;
                case ConsoleKey.Backspace: query = TerminalPalette.Backspace(query); break;
                default:
                    if (char.IsControl(key.Value.KeyChar) || query.Length >= 128) continue;
                    query += key.Value.KeyChar;
                    break;
            }
            matches = Find(query);
            index = 0;
        }
    }

    /// <summary>Shows a fixed search and action bar around the results and the selected command.</summary>
    private void PaintFullscreen(FullscreenFrame frame, string query, IReadOnlyList<HomeCommand> matches, int index)
    {
        if (frame.Width < 60 || frame.Height < 20)
        {
            console.Write(new FormSurface(new FullscreenLine(text.Text("Form.TooSmall"), Style.Parse(TerminalTheme.Warning))));
            return;
        }

        const int searchRows = 2;
        const int columnGap = 3;
        var width = frame.Width - 5;
        var split = width >= 88;
        var contentRows = frame.Height - 1 - FullscreenHeader.Height - FullscreenFooter.SingleLineHeight - searchRows;
        var primary = Style.Parse(TerminalTheme.Primary);
        IRenderable? details = null;
        var detailRows = 0;
        if (matches.Count > 0)
        {
            var selected = matches[index];
            var renderOptions = new RenderOptions(console.Profile.Capabilities, new Size(frame.Width, frame.Height));
            details = CreateDetails(selected, primary, split, frame.Height >= 24);
            detailRows = CountRows(details, renderOptions, split ? width - width / 2 - columnGap : width);
            if (split && detailRows > contentRows)
            {
                split = false;
                details = CreateDetails(selected, primary, split, spacious: false);
                detailRows = CountRows(details, renderOptions, width);
            }
        }

        var listWidth = split ? width / 2 : width;
        var footerSpacing = Math.Clamp(contentRows - detailRows - (split ? 0 : 1), 0, 2);
        var pageSize = Math.Max(1, contentRows - footerSpacing - (split ? 0 : detailRows));
        var first = Math.Clamp(index - pageSize / 2, 0, Math.Max(0, matches.Count - pageSize));
        var last = Math.Min(first + pageSize, matches.Count);
        var focus = Style.Parse($"bold {TerminalTheme.SelectionForeground} on {TerminalTheme.SelectionBackground}");
        var rows = new List<IRenderable>();

        for (var row = first; row < last; row++)
        {
            var selected = row == index;
            var label = TerminalText.Clip((selected ? "› " : "  ") + text.Text(matches[row].LabelKey), listWidth);
            if (selected) label += new string(' ', listWidth - TerminalText.Width(label));
            rows.Add(new FullscreenLine(label, selected ? focus : primary));
        }

        IRenderable results = rows.Count == 0
            ? new Text(text.Text("Catalog.Empty"), Style.Parse(TerminalTheme.Muted))
            : new Rows(rows);
        if (details is not null)
        {
            if (split)
            {
                var columns = new Grid()
                    .AddColumn(new GridColumn { Width = listWidth, Padding = new Padding(0) })
                    .AddColumn(new GridColumn { Padding = new Padding(columnGap, 0, 0, 0) });
                columns.AddRow(results, details);
                results = columns;
            }
            else
            {
                results = new Rows(results, details);
            }
        }

        var labelWidth = TerminalText.Width(text.Text("Catalog.Search")) + 3;
        var search = new Paragraph()
            .Append(text.Text("Catalog.Search") + "  ", Style.Parse("bold " + TerminalTheme.Accent))
            .Append(TerminalText.ClipMiddle(query, width - labelWidth) + "▏", primary);
        var body = new Padder(new Rows(search, new ThemeSeparator(), results), new Padding(2, 0, 2, footerSpacing));
        var range = matches.Count == 0 ? string.Empty : $"{first + 1}–{last} / {matches.Count}";
        var footer = FullscreenFooter.Create(new FullscreenLine(range, Style.Parse(TerminalTheme.Muted)),
            new TerminalShortcutHint(TerminalText.Width(text.Text("Catalog.Keys")) + 5 <= width
                ? text.Text("Catalog.Keys") + " · F1" : text.Text("Cli.Keys") + " · F1", options, [], [], width));
        console.Write(FullscreenWorkspace.Create(text.Text("Home.Catalog"), options, frame.Width, body, null, footer,
            FullscreenFooter.NoticeRows, showRepository: true, footerHeight: FullscreenFooter.SingleLineHeight));
    }

    /// <summary>Counts the terminal rows used after wrapping the localized preview.</summary>
    private static int CountRows(IRenderable content, RenderOptions options, int width) =>
        Segment.SplitLines(content.Render(options, width)).Count();

    /// <summary>Separates the command, its purpose, and any inputs or expected outcome.</summary>
    private IRenderable CreateDetails(HomeCommand command, Style primary, bool showHeading, bool spacious)
    {
        var details = new List<IRenderable>();
        details.Add(showHeading ? new ThemeSeparator(text.Text(command.LabelKey), TerminalTheme.Accent) : Text.Empty);
        if (showHeading && spacious) details.Add(Text.Empty);
        var invocation = command == Preferences ? "Ctrl+K" : "hm " + string.Join(' ', command.Arguments);
        details.Add(new FullscreenLine(invocation, Style.Parse("bold " + TerminalTheme.Info)));
        if (spacious) details.Add(Text.Empty);
        details.Add(new Text(text.Text(command.HelpKey), primary));
        details.Add(Text.Empty);
        details.Add(new Text(text.Text(command.DetailKey), primary));

        return new Rows(details);
    }

    /// <summary>Marks optional inputs in the prompt.</summary>
    private string FieldLabel(HomeCommandField field)
    {
        var label = text.Text(field.LabelKey);
        return field.Optional ? $"{label} ({text.Text("Catalog.Optional")})" : label;
    }

    /// <summary>Offers the same task search when the terminal cannot open an alternate buffer.</summary>
    private async Task<HomeCommand?> BrowseScrollingAsync(CancellationToken ct)
    {
        while (true)
        {
            var query = await new TextPrompt<string>(Markup.Escape(text.Text("Catalog.Search")) + " ").AllowEmpty()
                .ShowAsync(console, ct).ConfigureAwait(false);
            var matches = HomeCommandCatalog.Find(query, key => text.Text(key), text.Culture);
            if (matches.Count == 0)
            {
                console.WriteLine(text.Text("Catalog.Empty"));
                continue;
            }
            var choices = matches.Select(command => new TerminalMenuChoice<HomeCommand?>(command, text.Text(command.LabelKey)))
                .Append(new(null, text.Text("Common.Back"))).ToArray();
            return (await TerminalChoiceMenu.SelectChoiceAsync(console, choices, ct).ConfigureAwait(false)).Value;
        }
    }
}
