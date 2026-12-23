// SPDX-License-Identifier: MIT

using System.ComponentModel;
using System.Diagnostics;

namespace HelpMe.Services;

/// <summary>Provides the HelpMe project links and opens an explicitly selected destination.</summary>
internal static class ProjectLinks
{
    private const string Source = "https://github.com/umbertotechnopreneur/helpMe";
    internal const string Repository = Source;
    internal const string Issues = Source + "/issues";
    internal const string Website = "https://umbertogiacobbi.biz";
    internal const string Manifesto = Website + "/vibeware/manifesto";
    internal const string Privacy = Website + "/privacy/";
    internal const string Terms = Website + "/terms/";

    /// <summary>Passes one of the product's fixed URLs to the desktop's default browser.</summary>
    internal static bool TryOpen(string destination)
    {
        if (destination is not (Repository or Website or Manifesto))
            throw new ArgumentOutOfRangeException(nameof(destination));

        try
        {
            var start = OperatingSystem.IsWindows()
                ? new ProcessStartInfo(destination) { UseShellExecute = true }
                : new ProcessStartInfo("xdg-open") { ArgumentList = { destination } };
            using var process = Process.Start(start);
            return true;
        }
        catch (Exception exception) when (exception is Win32Exception or InvalidOperationException or IOException)
        {
            return false;
        }
    }
}
