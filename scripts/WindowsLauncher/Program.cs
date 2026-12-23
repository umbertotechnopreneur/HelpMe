// SPDX-License-Identifier: MIT

using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;

internal static class Program
{
    /// <summary>Opens the packaged console app directly after the Windows app host resolves .NET.</summary>
    private static int Main()
    {
        var start = new ProcessStartInfo
        {
            FileName = Path.Combine(AppContext.BaseDirectory, "hm.exe"),
            WorkingDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            UseShellExecute = false
        };
        try
        {
            using var process = Process.Start(start);
            if (process is null)
                throw new InvalidOperationException("HelpMe did not start.");
            return 0;
        }
        catch (Exception error) when (error is Win32Exception or InvalidOperationException)
        {
            var message = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName switch
            {
                "it" => "Impossibile aprire il terminale di HelpMe.",
                "fr" => "Impossible d’ouvrir le terminal de HelpMe.",
                "de" => "Das HelpMe-Terminal konnte nicht geöffnet werden.",
                "es" => "No se pudo abrir el terminal de HelpMe.",
                "vi" => "Không thể mở cửa sổ dòng lệnh HelpMe.",
                _ => "Could not open the HelpMe terminal."
            };
            MessageBox(IntPtr.Zero, $"{message}\n\n{error.Message}", "HelpMe", 0x10);
            return 1;
        }
    }

    /// <summary>Shows a Windows error message without opening a console window.</summary>
    [DllImport("user32.dll", EntryPoint = "MessageBoxW", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern int MessageBox(IntPtr window, string text, string caption, uint type);
}
