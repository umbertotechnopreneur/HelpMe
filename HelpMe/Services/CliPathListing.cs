// SPDX-License-Identifier: MIT

namespace HelpMe.Services;

/// <summary>Lists just one directory of local picker entries without accessing file contents.</summary>
internal sealed record CliPathListing(string DirectoryPath, string? Parent, IReadOnlyList<CliPathEntry> Entries, bool Failed)
{
    /// <summary>Surfaces access failures while preserving parent navigation and manual entry.</summary>
    internal static CliPathListing Read(string? directory, bool foldersOnly, CancellationToken cancellation)
    {
        var current = new DirectoryInfo(directory ?? Environment.CurrentDirectory);
        var parent = current.Parent?.FullName;
        try
        {
            var entries = new List<CliPathEntry>();
            foreach (var item in current.EnumerateFileSystemInfos())
            {
                cancellation.ThrowIfCancellationRequested();
                var folder = item is DirectoryInfo;
                if ((!folder && foldersOnly) || item.Name.Any(char.IsControl)) continue;
                entries.Add(new(item.FullName, item.Name, folder));
            }
            return new(current.FullName, parent, entries.OrderByDescending(item => item.Folder)
                .ThenBy(item => item.Name, StringComparer.CurrentCultureIgnoreCase).ToArray(), false);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return new(current.FullName, parent, [], true);
        }
    }
}

/// <summary>Preserves the full selected path independently of the truncated display label.</summary>
internal sealed record CliPathEntry(string FullPath, string Name, bool Folder);
