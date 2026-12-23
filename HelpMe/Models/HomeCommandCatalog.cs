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


using System.Globalization;

namespace HelpMe.Models;

/// <summary>Names one field of a CLI task and the option that receives its value.</summary>
internal sealed record HomeCommandField(string LabelKey, string? Option = null, bool Optional = false);

/// <summary>Describes one task using the same arguments and translations as its command-line entry point.</summary>
internal sealed record HomeCommand(string LabelKey, string HelpKey, string DetailKey, string[] Arguments,
    HomeCommandField[]? Fields = null)
{
    /// <summary>Builds individual parser arguments, keeping positional text separate from CLI switches.</summary>
    internal string[] Bind(IReadOnlyList<string> values)
    {
        var fields = Fields ?? [];
        if (values.Count != fields.Length) throw new ArgumentException("Incorrect field count.", nameof(values));
        var arguments = new List<string>(Arguments);
        string? positional = null;
        for (var index = 0; index < fields.Length; index++)
        {
            var value = values[index].Trim();
            var field = fields[index];
            if (value.Length == 0 && field.Optional) continue;
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            if (field.Option == "--") positional = value;
            else
            {
                if (field.Option is not null) arguments.Add(field.Option);
                arguments.Add(value);
            }
        }
        if (positional is not null) arguments.AddRange(["--", positional]);
        return arguments.ToArray();
    }
}

/// <summary>Lists the launchable CLI tasks, including variants with different required inputs.</summary>
internal static class HomeCommandCatalog
{
    internal static IReadOnlyList<HomeCommand> All { get; } =
    [
        new("Home.Chat", "Help.Chat", "Home.ChatHint", ["--chat"]),
        new("Catalog.Ask", "Help.Query", "Catalog.Ask.Detail", ["--query"], [new("Catalog.Text")]),
        new("Catalog.Direct", "Catalog.Direct.Description", "Catalog.Direct.Detail", ["--direct"], [new("Catalog.Text", "--")]),
        new("Home.Diagnose", "Catalog.Diagnose.Description", "Catalog.Diagnose.Detail", ["--diagnose"], [new("Home.ErrorRequest", "--")]),
        new("Catalog.DiagnoseFile", "Catalog.Diagnose.Description", "Catalog.DiagnoseFile.Detail", ["--diagnose"], [new("Catalog.Source", "--file")]),
        new("Home.Script", "Catalog.Script.Description", "Catalog.Script.Detail", ["--script"],
            [new("Catalog.Text", "--"), new("Catalog.Source", "--file", true), new("Catalog.Target", "--output", true)]),
        new("Catalog.Plan", "Catalog.Plan.Description", "Catalog.Plan.Detail", ["--plan"], [new("Help.Argument.Goal", "--")]),
        new("Catalog.Resume", "Catalog.Resume.Description", "Catalog.Resume.Detail", ["--plan"], [new("Catalog.PlanId", "--resume")]),
        new("Catalog.Copy", "Catalog.Copy.Description", "Catalog.Transfer.Detail", ["--preview", "copy"],
            [new("Catalog.Source", "--file"), new("Catalog.Target", "--output"), new("Catalog.Pattern", "--pattern", true)]),
        new("Catalog.Move", "Catalog.Move.Description", "Catalog.Transfer.Detail", ["--preview", "move"],
            [new("Catalog.Source", "--file"), new("Catalog.Target", "--output"), new("Catalog.Pattern", "--pattern", true)]),
        new("Catalog.Rename", "Catalog.Rename.Description", "Catalog.Rename.Detail", ["--preview", "rename"],
            [new("Catalog.Source", "--file"), new("Catalog.Prefix", "--prefix"), new("Catalog.Pattern", "--pattern", true)]),
        new("Catalog.Delete", "Help.Browse.PreviewDelete", "Catalog.Delete.Detail", ["--preview", "delete"],
            [new("Catalog.Source", "--file"), new("Catalog.Pattern", "--pattern", true)]),
        new("Home.Memories", "Help.Memories", "Catalog.Memories.Detail", ["--memories"]),
        new("Catalog.Remember", "MemoryCli.RememberHelp", "Catalog.Remember.Detail", ["--remember"], [new("Catalog.Memory")]),
        new("Catalog.Forget", "Catalog.Forget.Description", "Catalog.Forget.Detail", ["--forget"], [new("Catalog.MemoryId")]),
        new("Home.Skills", "Catalog.Skills.Description", "Catalog.Skills.Detail", ["--skills"]),
        new("Catalog.Learning", "Catalog.Learning.Description", "Catalog.Learning.Detail", ["--learning"]),
        new("Catalog.Proposals", "Catalog.Proposals.Description", "Catalog.Proposals.Detail", ["--proposals"]),
        new("Catalog.Dream", "Catalog.Dream.Description", "Catalog.Dream.Detail", ["--dream"]),
        new("Catalog.Heartbeat", "Catalog.Heartbeat.Description", "Catalog.Heartbeat.Detail", ["--heartbeat"]),
        new("Home.Settings", "Help.Setup", "Home.SettingsHint", ["--setup"]),
        new("Catalog.AI", "Catalog.AI.Description", "Catalog.AI.Detail", ["--ai-setup"]),
        new("Catalog.Theme", "Theme.Help", "Catalog.Theme.Detail", ["--theme"]),
        new("Catalog.Status", "Help.Status", "Catalog.Status.Detail", ["--status"]),
        new("Catalog.Costs", "Help.Costs", "Catalog.Costs.Detail", ["--costs"]),
        new("Catalog.Test", "Catalog.Test.Description", "Catalog.Test.Result", ["--test-ai"]),
        new("Catalog.Logs", "Catalog.Logs.Description", "Catalog.Logs.Detail", ["--prepare-logs"]),
        new("Catalog.Where", "Catalog.Where.Description", "Catalog.Where.Detail", ["--where"]),
        new("Catalog.Path", "Help.Path", "Catalog.Path.Detail", ["--path"]),
        new("Path.Preview.Status", "Catalog.PathStatus.Description", "Catalog.PathStatus.Detail", ["--path", "status"]),
        new("Path.Install", "Path.Preview.Install", "Catalog.PathInstall.Detail", ["--path", "install"]),
        new("Path.Remove", "Path.Preview.Remove", "Catalog.PathRemove.Detail", ["--path", "remove"]),
        new("Catalog.Font", "Help.Font", "Font.TerminalHint", ["--install-font"]),
        new("Catalog.FontPreview", "Help.DryRun", "Catalog.FontPreview.Detail", ["--install-font", "--dry-run"]),
        new("Catalog.Version", "Help.Version", "Catalog.Version.Detail", ["--version"]),
        new("Catalog.Licenses", "Help.ThirdParty", "Catalog.Licenses.Detail", ["--third-party"]),
        new("About.Title", "Help.About", "Catalog.About.Detail", ["--about"]),
        new("Home.Help", "Catalog.Help.Description", "Catalog.Help.Detail", ["--help"]),
        new("Catalog.Reset", "Catalog.Reset.Description", "Catalog.Reset.Detail", ["--reset"]),
        new("Catalog.ResetAll", "Catalog.ResetAll.Description", "Catalog.ResetAll.Detail", ["--reset", "all"]),
        new("Catalog.Lenna", "Catalog.Lenna.Description", "Catalog.Lenna.Detail", ["--lenna"]),
    ];

    /// <summary>Finds tasks by localized activity, CLI name, or description and ranks the closest matches first.</summary>
    internal static IReadOnlyList<HomeCommand> Find(string query, Func<string, string> translate, CultureInfo culture)
    {
        var words = query.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (words.Length == 0) return All;
        var terms = words.Length > 1 ? words.Where(word => word.Length > 2).ToArray() : words;
        if (terms.Length == 0) terms = words;
        var compare = culture.CompareInfo;
        const CompareOptions options = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;
        return All.Select(command =>
        {
            var label = translate(command.LabelKey);
            var syntax = string.Join(' ', command.Arguments);
            var description = translate(command.HelpKey);
            var score = terms.Sum(term => compare.IndexOf(label, term, options) >= 0 ? 3
                : compare.IndexOf(syntax, term, options) >= 0 ? 2 : compare.IndexOf(description, term, options) >= 0 ? 1 : 0);
            return (command, score);
        }).Where(match => match.score > 0).OrderByDescending(match => match.score).Select(match => match.command).ToArray();
    }
}
