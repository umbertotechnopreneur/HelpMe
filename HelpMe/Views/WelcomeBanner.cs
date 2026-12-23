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


using Spectre.Console;
using Spectre.Console.Rendering;

namespace HelpMe.Views;

/// <summary>Draws the shared product wordmark with active theme colors and an optional compact presentation.</summary>
internal sealed class WelcomeBanner(bool compact = false) : IRenderable
{

    #region Fields

    private const string Wordmark = "HELP ME";
    internal const int WordmarkWidth = 41;
    internal const int ArtworkHeight = 4;
    private static readonly IReadOnlyDictionary<char, string[]> Glyphs = new Dictionary<char, string[]>
    {
        ['H'] = ["11011", "11011", "11011", "11111", "11011", "11011", "11011"],
        ['E'] = ["11111", "11000", "11000", "11110", "11000", "11000", "11111"],
        ['L'] = ["11000", "11000", "11000", "11000", "11000", "11000", "11111"],
        ['P'] = ["11110", "11011", "11011", "11110", "11000", "11000", "11000"],
        ['M'] = ["10001", "11011", "11111", "10101", "10001", "10001", "10001"]
    };
    #endregion

    #region Methods

    /// <summary>Adds the shared wordmark to a scrolling surface with one blank row on either side.</summary>
    internal static void Render(IAnsiConsole console, bool compact)
    {
        console.WriteLine();
        console.Write(new WelcomeBanner(compact));
        console.WriteLine();
    }

    /// <summary>Allows the containing view to center either the complete artwork or the compact product name.</summary>
    public Measurement Measure(RenderOptions options, int maxWidth) =>
        CreateContent(options, maxWidth).Measure(options, maxWidth);

    /// <summary>Rebuilds the color bands at render time so previews and theme changes remain consistent.</summary>
    public IEnumerable<Segment> Render(RenderOptions options, int maxWidth) =>
        CreateContent(options, maxWidth).Render(options, maxWidth);

    #endregion

    #region Implementation

    /// <summary>Keeps the product name readable when the full wordmark cannot fit.</summary>
    private IRenderable CreateContent(RenderOptions options, int maxWidth)
    {
        if (compact || maxWidth < WordmarkWidth)
        {
            return new Text(options.Capabilities.Unicode ? "›_ HelpMe" : ">_ HelpMe", Style.Parse("bold " + TerminalTheme.Accent));
        }

        var colors = ThemeSeparator.GradientColors(WordmarkWidth);
        var rows = new List<IRenderable>();
        for (var row = 0; row < ArtworkHeight; row++)
        {
            var line = new Paragraph();
            for (var letter = 0; letter < Wordmark.Length; letter++)
            {
                if (letter > 0) line.Append(" ");
                if (!Glyphs.TryGetValue(Wordmark[letter], out var glyph))
                {
                    line.Append("     ");
                    continue;
                }

                for (var column = 0; column < 5; column++)
                {
                    var top = glyph[row * 2][column] == '1';
                    var bottom = row * 2 + 1 < glyph.Length && glyph[row * 2 + 1][column] == '1';
                    var block = !top && !bottom ? " " : !options.Capabilities.Unicode ? "#"
                        : top && bottom ? "█" : top ? "▀" : "▄";
                    line.Append(block, new Style(colors[letter * 6 + column]));
                }
            }

            rows.Add(line);
        }
        return new Rows(rows);
    }

    #endregion
}
