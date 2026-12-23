// SPDX-License-Identifier: MIT

using System.Globalization;
using HelpMe.Services;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace HelpMe.Views;

/// <summary>Owns read-only navigation and display preferences inside an existing alternate buffer.</summary>
internal sealed class TerminalPalette(IAnsiConsole console, ILocalizationService text, FullscreenInput input,
    Func<FullscreenFrame, IRenderable> backdrop, CancellationToken cancellation = default)
{
    private readonly TerminalOverlayPainter _panel = new(console, backdrop, maxWidth: 78, maxHeight: 18, widthPercent: 88);
    private readonly TerminalSession _session = TerminalSession.For(console);

    /// <summary>Recognizes the single palette shortcut without consuming ordinary letters in the editor.</summary>
    internal static bool IsShortcut(ConsoleKeyInfo key) => key is { Key: ConsoleKey.K, Modifiers: ConsoleModifiers.Control };

    /// <summary>Removes one full text element, including accents and surrogate pairs.</summary>
    internal static string Backspace(string value) => value.Length == 0 ? value
        : value[..StringInfo.ParseCombiningCharacters(value)[^1]];

    /// <summary>Shows plain localized guidance for the active item, keeping the calling view's state intact.</summary>
    internal void Help(string title, params string[] lines)
    {
        void Paint() => _panel.PaintWithFooter(new Rows(lines.Where(line => line.Length > 0)
            .Select(line => new Text(line, Style.Parse(TerminalTheme.Primary)))),
            [new ThemeSeparator(), new FullscreenLine("Esc · " + text.Text("Common.Back"), Style.Parse(TerminalTheme.Info))],
            "F1 · " + title);
        Paint();
        while (input.ReadKey(Paint, cancellationToken: cancellation, allowEndOfInput: true) is { } key)
            if (key.Key is ConsoleKey.Escape or ConsoleKey.Enter or ConsoleKey.F1) return;
    }

    /// <summary>Filters local display labels and returns only the original item index after explicit selection.</summary>
    internal int? Choose(string title, IReadOnlyList<string> items, int current = 0)
    {
        var query = "";
        var matches = Enumerable.Range(0, items.Count).ToArray();
        var index = Math.Clamp(current, 0, Math.Max(0, items.Count - 1));
        void Paint()
        {
            var count = Math.Max(1, _panel.ContentHeight - 4);
            var first = Math.Clamp(index - count / 2, 0, Math.Max(0, matches.Length - count));
            var rows = new List<IRenderable>
            {
                new FullscreenLine("/ " + TerminalText.ClipMiddle(query, _panel.ContentWidth - 3) + "▏",
                    Style.Parse("bold " + TerminalTheme.Accent)),
                new ThemeSeparator()
            };
            if (matches.Length == 0)
                rows.Add(new Text(text.Text("Cli.NoMatches"), Style.Parse(TerminalTheme.Muted)));
            for (var i = first; i < Math.Min(matches.Length, first + count); i++)
                rows.Add(Choice(items[matches[i]], i == index));
            var suffix = " · " + matches.Length;
            Draw(TerminalText.ClipMiddle(title, _panel.ContentWidth - suffix.Length) + suffix, rows, "Cli.Keys");
        }

        while (true)
        {
            Paint();
            var read = input.ReadKey(Paint, cancellationToken: cancellation, allowEndOfInput: true);
            if (read is not { } key || key.Key == ConsoleKey.Escape) return null;
            switch (key.Key)
            {
                case ConsoleKey.Enter:
                    if (matches.Length > 0 && CanSelect()) return matches[index];
                    continue;
                case ConsoleKey.UpArrow: index = Math.Max(0, index - 1); continue;
                case ConsoleKey.DownArrow: index = Math.Max(0, Math.Min(index + 1, matches.Length - 1)); continue;
                case ConsoleKey.Backspace: query = Backspace(query); break;
                default:
                    if (char.IsControl(key.KeyChar) || query.Length >= 128) continue;
                    query += key.KeyChar;
                    break;
            }
            matches = Enumerable.Range(0, items.Count).Where(i =>
                text.Culture.CompareInfo.IndexOf(items[i], query, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0).ToArray();
            index = 0;
        }
    }

    /// <summary>Changes only a local draft until the user confirms, and reports recoverable storage failures.</summary>
    internal void Preferences()
    {
        var original = CliDisplayPreferences.Read(out var issue);
        var draft = original;
        var selected = 0;
        var warning = issue is null ? null : text.Text("Cli.ReadError", issue);
        string Switch(bool enabled) => text.Text(enabled ? "Cli.On" : "Cli.Off");
        void Paint()
        {
            string[] labels = ["Emoji", text.Text("Cli.Motion"), text.Text("Cli.Color"), text.Text("Cli.Density")];
            string[] values = [Switch(draft.Emoji), Switch(draft.Motion), Switch(draft.Color),
                text.Text(draft.Compact ? "Cli.Compact" : "Cli.Normal")];
            var widest = labels.Max(TerminalText.Width);
            var rows = new List<IRenderable> { new Text(text.Text("Cli.Shared")), new ThemeSeparator() };
            for (var i = 0; i < labels.Length; i++)
            {
                var pad = new string(' ', widest - TerminalText.Width(labels[i]));
                rows.Add(Choice(labels[i] + pad + ": " + values[i], i == selected));
            }
            if (warning is not null) rows.Add(new Text(warning, Style.Parse(TerminalTheme.Warning)));
            else if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("NO_COLOR")))
                rows.Add(new Text("NO_COLOR", Style.Parse(TerminalTheme.Muted)));
            Draw(text.Text("Cli.Preferences"), rows, "Cli.PrefKeys");
        }
        while (true)
        {
            Paint();
            var read = input.ReadKey(Paint, cancellationToken: cancellation, allowEndOfInput: true);
            if (read is not { } key || key.Key == ConsoleKey.Escape) return;
            if (!CanSelect()) continue;
            switch (key.Key)
            {
                case ConsoleKey.UpArrow: selected = (selected + 3) % 4; break;
                case ConsoleKey.DownArrow: selected = (selected + 1) % 4; break;
                case ConsoleKey.LeftArrow:
                case ConsoleKey.RightArrow:
                case ConsoleKey.Spacebar:
                    draft = selected switch
                    {
                        0 => draft with { Emoji = !draft.Emoji },
                        1 => draft with { Motion = !draft.Motion },
                        2 => draft with { Color = !draft.Color },
                        _ => draft with { Compact = !draft.Compact }
                    };
                    break;
                case ConsoleKey.Enter:
                    try
                    {
                        draft.SaveChanges(original);
                        _session.ApplyDisplay(console, CliDisplayPreferences.Read(out _));
                        return;
                    }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                    {
                        original = CliDisplayPreferences.Read(out _);
                        _session.ApplyDisplay(console, original);
                        warning = text.Text("Cli.WriteError");
                    }
                    break;
            }
        }
    }

    /// <summary>Offers only presentation commands in chat and never changes or submits the draft.</summary>
    internal static ConsoleKeyInfo? Chat(IAnsiConsole console, ILocalizationService text, TerminalInputReader reader, bool help)
    {
        var session = TerminalSession.For(console);
        var title = text.Text("Terminal.Mode.Chat");
        var menu = new TerminalPalette(console, text, new FullscreenInput(console, text, reader),
            _ => new FormSurface(new ThemeSeparator(title)));
        var actions = new List<(string Label, ConsoleKey Key)>
        {
            (text.Text("Cli.Preferences"), ConsoleKey.P),
            ("F1 · " + text.Text("Home.Help"), ConsoleKey.F1)
        };
        if (session.LatestCommandDetails is not null || session.History.LatestDetails is not null)
            actions.Add(("F2 · " + text.Text("Cli.Details"), ConsoleKey.F2));
        if (session.History.Turns.Count > 0)
        {
            actions.Add(("Ctrl+PgUp · " + text.Text("Cli.Previous"), ConsoleKey.PageUp));
            actions.Add(("Ctrl+PgDn · " + text.Text("Cli.Next"), ConsoleKey.PageDown));
        }

        ConsoleKeyInfo? result = null;
        FullscreenViewport.Run(console, () =>
        {
            var index = help ? 1 : menu.Choose("Ctrl+K · " + title, actions.Select(action => action.Label).ToArray());
            if (index is null) return;
            var action = actions[index.Value].Key;
            if (action == ConsoleKey.P) menu.Preferences();
            else if (action == ConsoleKey.F1)
            {
                var keys = new[] { "Enter", "Newline", "Arrows", "Escape" }.Select(key => text.Text("Chat.Key." + key) + " ").ToArray();
                menu.Help(title, text.Text("Chat.MultilineHint", keys), "Ctrl+K · " + text.Text("Cli.Preferences"),
                    text.Text("Terminal.NavigationKeys"), "F2 · " + text.Text("Cli.Details"));
            }
            else result = new ConsoleKeyInfo('\0', action, false, false, action is ConsoleKey.PageUp or ConsoleKey.PageDown);
        });
        return result;
    }

    /// <summary>Uses visible focus even with color disabled.</summary>
    private static IRenderable Choice(string label, bool selected) =>
        new FullscreenLine((selected ? "› " : "  ") + label, Style.Parse(selected
            ? $"bold {TerminalTheme.SelectionForeground} on {TerminalTheme.SelectionBackground}" : TerminalTheme.Primary));

    /// <summary>Blocks invisible confirmations while the terminal is too small to show the choices.</summary>
    private bool CanSelect() => console.Profile.Width >= 60 && console.Profile.Height >= 20;

    /// <summary>Reflows the footer at the actual modal width on every key and resize.</summary>
    private void Draw(string title, List<IRenderable> rows, string keys)
    {
        if (!CanSelect())
        {
            _panel.Paint(new Text(text.Text("Form.TooSmall")), title);
            return;
        }
        _panel.PaintWithFooter(new Rows(rows), [new ThemeSeparator(),
            new TerminalShortcutHint(text.Text(keys), _session.Options, [], [], _panel.ContentWidth)], title);
    }
}
