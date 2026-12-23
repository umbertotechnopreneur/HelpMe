// SPDX-License-Identifier: MIT

namespace HelpMe.Services;

/// <summary>Reads and saves terminal theme preferences shared by VibeWare applications.</summary>
public sealed class CliThemePreferences
{
    internal static readonly IReadOnlyList<string> CommonThemes = ["cyan", "coffee", "violet"];

    /// <summary>Reads both preferences without creating files and retains the fallback for invalid values.</summary>
    internal CliThemeState Read(IThemeCatalogService catalog)
    {
        var directory = PreferenceDirectory();
        var (local, localIssue) = ReadPreference(directory, "helpme.theme.txt",
            id => catalog.Themes.Any(theme => theme.Id == id));
        var (common, commonIssue) = ReadPreference(directory, "theme.txt",
            id => CommonThemes.Contains(id) && catalog.Themes.Any(theme => theme.Id == id));
        return new(local, common, localIssue ?? commonIssue);
    }

    /// <summary>Commits only the scope the user selected.</summary>
    internal void Save(CliThemeChange change)
    {
        var directory = PreferenceDirectory();
        var local = Path.Combine(directory, "helpme.theme.txt");
        if (change.Scope == CliThemeScope.Inherit)
        {
            try { File.Delete(local); }
            catch (DirectoryNotFoundException) { }
            return;
        }

        Directory.CreateDirectory(directory);
        if (change.Scope == CliThemeScope.Local)
        {
            WriteAtomic(local, change.Id!);
            return;
        }

        var backup = Path.Combine(directory, $".helpme-theme-{Guid.NewGuid():N}.tmp");
        var savedLocal = false;
        try
        {
            try
            {
                File.Move(local, backup);
                savedLocal = true;
            }
            catch (FileNotFoundException) { }
            WriteAtomic(Path.Combine(directory, "theme.txt"), change.Id!);
        }
        catch
        {
            if (savedLocal) File.Move(backup, local);
            throw;
        }
        if (savedLocal) File.Delete(backup);
    }

    /// <summary>Uses the same per-user configuration directory on Windows and Linux as the other CLI apps.</summary>
    internal static string PreferenceDirectory()
    {
        var config = Environment.GetEnvironmentVariable(OperatingSystem.IsWindows() ? "APPDATA" : "XDG_CONFIG_HOME");
        if (OperatingSystem.IsWindows() && (string.IsNullOrEmpty(config) || !Path.IsPathFullyQualified(config)))
            config = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        if (string.IsNullOrEmpty(config) || !Path.IsPathFullyQualified(config))
            config = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".config");
        return Path.Combine(config, "VibeWare", "CLI");
    }

    /// <summary>Returns a supported ID or the filename the user can correct.</summary>
    internal static (string? Id, string? Issue) ReadPreference(string directory, string name, Func<string, bool> supports)
    {
        try
        {
            var id = File.ReadAllText(Path.Combine(directory, name)).Trim();
            return ThemeCatalogService.IsValidId(id) && supports(id) ? (id, null) : (null, name);
        }
        catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
        {
            return (null, null);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return (null, name);
        }
    }

    /// <summary>Replaces a preference from a complete UTF-8 file in the same directory.</summary>
    internal static void WriteAtomic(string path, string id)
    {
        var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temporary, id + "\n");
            File.Move(temporary, path, overwrite: true);
        }
        finally
        {
            File.Delete(temporary);
        }
    }
}

internal enum CliThemeScope { Inherit, Local, Common }

internal sealed record CliThemeChange(CliThemeScope Scope, string? Id = null);

internal sealed record CliThemeState(string? Local, string? Common, string? Issue)
{
    /// <summary>Resolves the app override, the shared choice, or the existing app setting in that order.</summary>
    internal string Resolve(string fallback) => Local ?? Common ?? fallback;
}
