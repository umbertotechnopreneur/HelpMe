// SPDX-License-Identifier: MIT

namespace HelpMe.Services;

/// <summary>Stores the independent presentation settings next to the common theme.</summary>
internal sealed record CliDisplayPreferences(bool Emoji = true, bool Motion = true, bool Color = true, bool Compact = false)
{
    /// <summary>Uses the original HelpMe defaults for missing, unsupported or inaccessible settings.</summary>
    internal static CliDisplayPreferences Read(out string? issue)
    {
        var directory = CliThemePreferences.PreferenceDirectory();
        var (emoji, emojiIssue) = CliThemePreferences.ReadPreference(directory, "emoji.txt", IsSwitch);
        var (motion, motionIssue) = CliThemePreferences.ReadPreference(directory, "motion.txt", IsSwitch);
        var (color, colorIssue) = CliThemePreferences.ReadPreference(directory, "color.txt", IsSwitch);
        var (density, densityIssue) = CliThemePreferences.ReadPreference(directory, "density.txt",
            value => value is "compact" or "normal");
        issue = emojiIssue ?? motionIssue ?? colorIssue ?? densityIssue;
        return new(emoji != "off", motion != "off", color != "off", density == "compact");
    }

    /// <summary>Limits shared Boolean settings to their two portable spellings.</summary>
    private static bool IsSwitch(string value) => value is "on" or "off";

    /// <summary>Updates only the changed files so unedited preferences remain under the other apps' control.</summary>
    internal void SaveChanges(CliDisplayPreferences original)
    {
        if (this == original) return;
        var directory = CliThemePreferences.PreferenceDirectory();
        Directory.CreateDirectory(directory);
        if (Emoji != original.Emoji)
            CliThemePreferences.WriteAtomic(Path.Combine(directory, "emoji.txt"), Emoji ? "on" : "off");
        if (Motion != original.Motion)
            CliThemePreferences.WriteAtomic(Path.Combine(directory, "motion.txt"), Motion ? "on" : "off");
        if (Color != original.Color)
            CliThemePreferences.WriteAtomic(Path.Combine(directory, "color.txt"), Color ? "on" : "off");
        if (Compact != original.Compact)
            CliThemePreferences.WriteAtomic(Path.Combine(directory, "density.txt"), Compact ? "compact" : "normal");
    }
}
