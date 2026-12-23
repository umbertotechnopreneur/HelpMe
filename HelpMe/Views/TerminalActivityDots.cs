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
 * Modified with AI: OpenAI Codex.
 * Human guidance: Keep command review and execution in the conversation.
 *
 * Copyright (c) 2026 Umberto Giacobbi
 * License: MIT - see LICENSE
 *
 * VBWR E */

using Spectre.Console;

namespace HelpMe.Views;

/// <summary>Shares four gently changing theme colors across model and command activity.</summary>
internal sealed class TerminalActivityDots
{
    private const int DotCount = 4;
    private const double CycleSeconds = 8;
    private readonly Color[] _gradient = ThemeSeparator.GradientColors(64);

    /// <summary>Keeps one space between dots and honors the user's animation preference.</summary>
    internal Paragraph Append(Paragraph row, TimeSpan elapsed, bool unicode, bool animate = true)
    {
        var angle = elapsed.TotalSeconds / CycleSeconds * Math.Tau;
        for (var index = 0; index < DotCount; index++)
        {
            if (index > 0) row.Append(" ");
            var position = index / (double)(DotCount - 1);
            var phase = angle + index * Math.Tau / DotCount;
            var blend = animate ? 0.32 * (1 - Math.Cos(phase)) : 0;
            var sample = position + (1 - 2 * position) * blend;
            var color = _gradient[(int)Math.Round(sample * (_gradient.Length - 1))];
            row.Append(unicode ? "●" : ".", new Style(color));
        }

        return row;
    }
}
