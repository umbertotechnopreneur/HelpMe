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

using HelpMe.Models;
using HelpMe.Services;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace HelpMe.Views;

/// <summary>Keeps the exact reviewed command, interpreter and local risk together for the lifetime of the turn.</summary>
internal sealed class CommandPresentation(ILocalizationService text, string command, CommandRiskAssessment assessment,
    string icon, string color)
{
    private readonly string _command = TerminalText.VisibleControls(command.ReplaceLineEndings("\n"));
    internal bool HasAiReview => assessment.UsedAi;

    /// <summary>Identifies common command families in the picker without parsing localized labels.</summary>
    internal string PageIcon => _command.Contains("Export-Csv", StringComparison.OrdinalIgnoreCase) ? "📄"
        : _command.Contains("-Directory", StringComparison.OrdinalIgnoreCase) ? "📁"
        : _command.Contains("Get-ChildItem", StringComparison.OrdinalIgnoreCase) ? "🔎" : "⚡";

    /// <summary>Builds an accessible, theme-aware risk label for the preview and the final transcript.</summary>
    internal static CommandPresentation Create(ILocalizationService text, string command, CommandRiskAssessment assessment,
        ConsoleRenderOptions options) => new(text, command, assessment, RiskIcon(options, assessment.Level), RiskColor(assessment.Level));

    /// <summary>Maps severity to the selected theme independently of the status of the process.</summary>
    internal static string RiskColor(CommandRiskLevel level) => level switch
    {
        CommandRiskLevel.Low => TerminalTheme.Success,
        CommandRiskLevel.Medium or CommandRiskLevel.High => TerminalTheme.Warning,
        CommandRiskLevel.Critical => TerminalTheme.Error,
        _ => TerminalTheme.Muted
    };

    /// <summary>Uses the reviewed effect to style the execution action.</summary>
    internal static TerminalMenuTone ExecuteTone(CommandRiskLevel level) => level switch
    {
        CommandRiskLevel.Low => TerminalMenuTone.Positive,
        CommandRiskLevel.Critical => TerminalMenuTone.Danger,
        _ => TerminalMenuTone.Caution
    };

    internal TerminalMenuTone ExecutionTone => ExecuteTone(assessment.Level);

    /// <summary>Keeps a textual indicator in terminals where emoji are disabled.</summary>
    internal static string RiskIcon(ConsoleRenderOptions options, CommandRiskLevel level) => level switch
    {
        CommandRiskLevel.Low => TerminalTheme.IconPrefix(options, "🟢", "+"),
        CommandRiskLevel.Medium => TerminalTheme.IconPrefix(options, "🟡", "!"),
        CommandRiskLevel.High => TerminalTheme.IconPrefix(options, "🟠", "!!"),
        CommandRiskLevel.Critical => TerminalTheme.IconPrefix(options, "🔴", "x"),
        _ => TerminalTheme.IconPrefix(options, "⚪", "?")
    };

    /// <summary>Draws the complete local text and keeps the risk visible beside short commands.</summary>
    internal IRenderable Summary(int width)
    {
        var risk = $"{icon}{text.Text("Command.InlineRisk")} {text.Text($"Command.Risk.{assessment.Level}")} · {assessment.Score}/100";
        var space = width - TerminalText.Width(_command) - TerminalText.Width(risk);
        var code = CommandCode.Render(_command);
        var riskStyle = Style.Parse($"bold {color}");
        if (space < 2 || _command.Contains('\n'))
            return new Rows(new Text(risk, riskStyle), code);

        return code.Append(new string(' ', space)).Append(risk, riskStyle);
    }

    /// <summary>Pairs the selected shell with its directory without changing the reviewed text.</summary>
    internal IRenderable Context(int width)
    {
        var label = CommandShellResolver.DisplayName(assessment.Shell);
        var directory = TerminalText.Safe(assessment.WorkingDirectory);
        var remaining = width - TerminalText.Width(label) - 3;
        if (remaining >= 4 && directory.Length > 0) label += " · " + TerminalText.ClipMiddle(directory, remaining);
        return new Text(TerminalText.Clip(label, width), Style.Parse(TerminalTheme.Muted));
    }

    /// <summary>Creates a compact preview with details only when explicitly expanded.</summary>
    internal IRenderable Preview(int width, bool expanded, bool localOnly = false)
    {
        IRenderable preview = Summary(width);
        if (ExecutionRecommendation(text, assessment) is { } recommendation) preview = new Rows(preview, recommendation);
        return expanded ? new Rows(preview, new Text(" "), Review(width, localOnly)) : preview;
    }

    /// <summary>Shows the exact command, interpreter, directory, risk and assessed effect before approval.</summary>
    internal IRenderable ApprovalPreview(int width, bool expanded)
    {
        var rows = new List<IRenderable> { ExecutionContext(width), Summary(width) };
        if (!string.IsNullOrWhiteSpace(assessment.DescriptionMarkdown))
            rows.Add(PoorMarkdownRenderer.CommandReviewContent(assessment.DescriptionMarkdown));
        if (ExecutionRecommendation(text, assessment) is { } recommendation)
            rows.Add(recommendation);
        if (expanded)
            rows.Add(Review(width, includeContext: false));
        return new Rows(rows);
    }

    /// <summary>Shows the full interpreter and directory, wrapping both on narrow terminals.</summary>
    private IRenderable ExecutionContext(int width) => TerminalTheme.PairGrid(
    [
        TerminalTheme.CompactMetric(text.Text("Shell.PreviewLabel"), CommandShellResolver.Describe(assessment.Shell), TerminalTheme.Info),
        TerminalTheme.CompactMetric(text.Text("Chat.DirectoryLabel"), TerminalText.Safe(assessment.WorkingDirectory))
    ], preferredPairs: 1, width: width);

    /// <summary>Shows a one-line recommendation without treating the AI's suggestion as authorization.</summary>
    internal static IRenderable? ExecutionRecommendation(ILocalizationService text, CommandRiskAssessment assessment)
    {
        if (!assessment.UsedAi || assessment.RequiresTerminal is not { } terminal) return null;

        var choice = text.Text(terminal ? "Command.TerminalTitle" : "Command.Execute");
        var recommendation = text.Text("Command.AiExecutionSuggestion", choice);
        if (!string.IsNullOrWhiteSpace(assessment.ExecutionReason))
            recommendation += " · " + TerminalText.Safe(assessment.ExecutionReason).ReplaceLineEndings(" ").Trim();
        return new FullscreenLine(recommendation, Style.Parse(terminal ? TerminalTheme.Warning : TerminalTheme.Info));
    }

    /// <summary>Rebuilds the localized review at the actual content width on each layout change.</summary>
    internal IRenderable Review(int width, bool localOnly = false, bool includeContext = true)
    {
        var rows = new List<IRenderable>();
        if (includeContext)
            rows.Add(ExecutionContext(width));
        rows.Add(new Text(" "));
        if (includeContext || !string.IsNullOrWhiteSpace(assessment.ExplanationMarkdown))
        {
            rows.Add(new Text(text.Text(assessment.UsedAi ? "Command.AiReview" : "Command.LocalReview"), Style.Parse($"bold {TerminalTheme.Accent}")));
            rows.Add(PoorMarkdownRenderer.CommandReviewContent(assessment.ExplanationMarkdown ?? assessment.DescriptionMarkdown));
        }
        if (!string.IsNullOrWhiteSpace(assessment.Advisory))
            rows.Add(new Text(TerminalText.Safe(assessment.Advisory), Style.Parse(TerminalTheme.Warning)));
        rows.Add(new Text(" "));
        rows.Add(new Text(text.Text(localOnly ? "Command.SentLocal" : "Command.SendOutput"), Style.Parse(TerminalTheme.Muted)));
        return new Rows(rows);
    }
}
