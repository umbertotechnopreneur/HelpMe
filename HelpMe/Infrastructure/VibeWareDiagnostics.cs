// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Umberto Giacobbi

using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Serilog.Events;
using Serilog.Formatting;

namespace HelpMe.Infrastructure;

/// <summary>Distinguishes an attached draft, a manual attachment and an unavailable mail client.</summary>
internal enum SupportEmailResult { Completed, ManualAttachment, NoEmailApp }

/// <summary>Formats the existing HelpMe log and opens a draft for a locally prepared support archive.</summary>
internal static class VibeWareDiagnostics
{
    internal const string SupportAddress = "hello@umbertogiacobbi.biz";
    internal const string TimestampFormat = "yyyy-MM-dd'T'HH:mm:ss.fff'Z'";
    private static readonly Regex PrivateText = new(
        "(?:[a-z][a-z0-9+.-]*://[^\\s<>]+|[a-z]:\\\\[^\\r\\n<>\"]*|\\\\\\\\[^\\r\\n<>\"]*|[\\w.+-]+@[\\w.-]+\\.[a-z]{2,}|\\b(?:bearer\\s+|sk-)[a-z0-9_.-]+)",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    /// <summary>Opens a mail composer for review and falls back to a manual attachment when needed.</summary>
    internal static SupportEmailResult OpenEmailDraft(string displayName, string archivePath)
    {
        archivePath = Path.GetFullPath(archivePath);
        if (!File.Exists(archivePath)) throw new FileNotFoundException("Create a diagnostics ZIP first.");
        string subject = $"{displayName} diagnostics";
        string body = "Please describe the problem, what you expected, and how to reproduce it. Review the diagnostic ZIP before sending.";
        // MAPI_DIALOG requires the mail client to show a compose dialog. The user controls delivery.
        if (OperatingSystem.IsWindows() && TryOpenAttachedDraft(subject, body, archivePath)) return SupportEmailResult.Completed;
        try
        {
            body += $"\r\n\r\nAttach this file: {Path.GetFileName(archivePath)}";
            var uri = $"mailto:{SupportAddress}?subject={Uri.EscapeDataString(subject)}&body={Uri.EscapeDataString(body)}";
            Process.Start(new ProcessStartInfo(uri) { UseShellExecute = true })?.Dispose();
            return SupportEmailResult.ManualAttachment;
        }
        catch (Exception error) when (error is Win32Exception or InvalidOperationException)
        {
            return SupportEmailResult.NoEmailApp;
        }
    }

    /// <summary>Writes a single redacted UTC record per event for HelpMe's rotating file sink.</summary>
    internal sealed class SupportFormatter : ITextFormatter
    {
        /// <summary>Limits the message length and omits private exception details.</summary>
        public void Format(LogEvent entry, TextWriter writer)
        {
            var level = entry.Level switch
            {
                LogEventLevel.Verbose => "VRB",
                LogEventLevel.Debug => "DBG",
                LogEventLevel.Information => "INF",
                LogEventLevel.Warning => "WRN",
                LogEventLevel.Error => "ERR",
                _ => "FTL"
            };
            var message = entry.RenderMessage(CultureInfo.InvariantCulture).Replace('\r', ' ').Replace('\n', ' ');
            message = PrivateText.Replace(message, "[redacted]");
            writer.Write(entry.Timestamp.ToUniversalTime().ToString(TimestampFormat, CultureInfo.InvariantCulture));
            writer.Write($" [{level}] ");
            writer.Write(message.Length > 4000 ? message[..4000] : message);
            // Framework exception messages and stack paths can contain private data.
            if (entry.Exception is { } error) writer.Write($" ({error.GetType().Name}; 0x{error.HResult:X8})");
            writer.WriteLine();
        }
    }

    /// <summary>Requests a visible Windows mail dialog with the selected ZIP already attached.</summary>
    private static bool TryOpenAttachedDraft(string subject, string body, string path)
    {
        var recipient = new MapiRecipient { Class = 1, Name = SupportAddress, Address = "SMTP:" + SupportAddress };
        var attachment = new MapiFile { Position = uint.MaxValue, Path = path, Name = Path.GetFileName(path) };
        nint recipientPointer = 0, filePointer = 0;
        try
        {
            recipientPointer = Marshal.AllocHGlobal(Marshal.SizeOf<MapiRecipient>());
            Marshal.StructureToPtr(recipient, recipientPointer, false);
            filePointer = Marshal.AllocHGlobal(Marshal.SizeOf<MapiFile>());
            Marshal.StructureToPtr(attachment, filePointer, false);
            var message = new MapiMessage
            {
                Subject = subject,
                Body = body,
                RecipientCount = 1,
                Recipients = recipientPointer,
                FileCount = 1,
                Files = filePointer
            };
            return MAPISendMailW(0, 0, ref message, 0x8, 0) is 0 or 1;
        }
        catch (Exception error) when (error is DllNotFoundException or EntryPointNotFoundException) { return false; }
        finally
        {
            if (filePointer != 0) { Marshal.DestroyStructure<MapiFile>(filePointer); Marshal.FreeHGlobal(filePointer); }
            if (recipientPointer != 0) { Marshal.DestroyStructure<MapiRecipient>(recipientPointer); Marshal.FreeHGlobal(recipientPointer); }
        }
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct MapiMessage
    {
        public uint Reserved;
        public string? Subject, Body, MessageType, DateReceived, ConversationId;
        public uint Flags;
        public nint Originator;
        public uint RecipientCount;
        public nint Recipients;
        public uint FileCount;
        public nint Files;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct MapiRecipient
    {
        public uint Reserved, Class;
        public string? Name, Address;
        public uint EntryIdSize;
        public nint EntryId;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct MapiFile
    {
        public uint Reserved, Flags, Position;
        public string? Path, Name;
        public nint FileType;
    }

    /// <summary>Invokes Simple MAPI with a Unicode draft and the supplied dialog options.</summary>
    [DllImport("mapi32.dll", ExactSpelling = true)]
    private static extern uint MAPISendMailW(nint session, nuint owner, ref MapiMessage message, uint flags, uint reserved);
}
