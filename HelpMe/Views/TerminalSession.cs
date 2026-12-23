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


using System.Diagnostics;
using System.Runtime.CompilerServices;
using HelpMe.Services;
using Spectre.Console;

namespace HelpMe.Views;

/// <summary>Holds ephemeral presentation state shared by views on the same console, without persisting conversation data.</summary>
internal sealed class TerminalSession
{

    #region Fields

    private static readonly ConditionalWeakTable<IAnsiConsole, TerminalSession> Sessions = new();
    private readonly Stopwatch _elapsed = Stopwatch.StartNew();
    private InlineCommandOutput? _lastCommand;
    private int _turnAtLastCommand;
    private ColorSystem? _nativeColors;
    private ConsoleRenderOptions _requested = new(false, false);

    #endregion

    #region Properties

    internal ConsoleRenderOptions Options { get; set; } = new(false, false);
    internal TimeSpan Elapsed => _elapsed.Elapsed;
    internal string ModeKey { get; set; } = "Terminal.Mode.Chat";
    internal TerminalActivityState State { get; set; } = TerminalActivityState.Ready;
    internal ShellRuntimeStatus? LastStatus { get; set; }

    internal Func<HelpMe.Models.AppLicense>? License { get; set; }

    internal InlineCommandOutput? LastCommand
    {
        get => _lastCommand;
        set
        {
            _lastCommand = value;
            _turnAtLastCommand = History.Turns.LastOrDefault()?.Number ?? 0;
        }
    }

    internal InlineCommandOutput? LatestCommandDetails =>
        LastCommand is { HasEarlier: true } command && (History.LatestDetails?.Number ?? 0) <= _turnAtLastCommand
            ? command
            : null;
    internal TerminalTranscript History { get; } = new();
    internal TerminalTurnBorder? TurnBorder { get; set; }
    internal bool HasPromptDock { get; set; }
    internal HomeAction HomeFocus { get; set; } = HomeAction.Settings;

    internal int ChatIndent => ModeKey == "Terminal.Mode.Chat" && HasPromptDock ? 2 : 0;

    #endregion

    #region Methods

    /// <summary>Finds the console-local presentation state without coupling views to application services.</summary>
    internal static TerminalSession For(IAnsiConsole console) => Sessions.GetValue(console, _ => new TerminalSession());

    /// <summary>Combines shared display settings with the terminal's capabilities and explicit invocation limits.</summary>
    internal void ApplyDisplay(IAnsiConsole console, CliDisplayPreferences display)
    {
        _nativeColors ??= console.Profile.Capabilities.ColorSystem;
        console.Profile.Capabilities.ColorSystem = display.Color && string.IsNullOrEmpty(Environment.GetEnvironmentVariable("NO_COLOR"))
            ? _nativeColors.Value : ColorSystem.NoColors;
        Options = Options with
        {
            NoEmoji = _requested.NoEmoji || !display.Emoji,
            NoAnimation = _requested.NoAnimation || !display.Motion,
            Compact = _requested.Compact || display.Compact
        };
    }

    /// <summary>Changes workflow identity without showing metrics left over from a different workflow.</summary>
    internal void SetMode(ConversationDisplayMode mode, bool hasPromptDock = false)
    {
        var next = "Terminal.Mode." + mode;

        if (ModeKey != next) LastStatus = null;

        ModeKey = next;
        HasPromptDock = hasPromptDock;
    }

    /// <summary>Starts a new top-level invocation without changing terminal scrollback.</summary>
    internal void Reset(ConsoleRenderOptions options)
    {
        _requested = Options = options;
        ModeKey = "Terminal.Mode.Chat";
        State = TerminalActivityState.Ready;
        LastStatus = null;
        HasPromptDock = false;
        TurnBorder = null;
        LastCommand = null;
        HomeFocus = HomeAction.Settings;
        History.Clear();
        _elapsed.Restart();
    }

    #endregion
}
