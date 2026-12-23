// SPDX-License-Identifier: MIT

using HelpMe.Services;
using HelpMe.Views;
using Spectre.Console;

namespace HelpMe.Tests;

/// <summary>Runs display preference tests apart from any code that reads process-wide environment variables.</summary>
[CollectionDefinition("Isolated CLI preferences", DisableParallelization = true)]
public sealed class IsolatedCliPreferencesCollection;

/// <summary>Exercises the actual modal keyboard loop with a scripted console and disposable preference files.</summary>
[Collection("Isolated CLI preferences")]
public sealed class TerminalPaletteTests
{
    /// <summary>Filters case-insensitively across accents and returns the original index only on Enter.</summary>
    [Theory]
    [InlineData(ConsoleKey.Enter, 1)]
    [InlineData(ConsoleKey.Escape, null)]
    public void FilterRetainsTheOriginalSelectionContract(ConsoleKey finish, int? expected)
    {
        var menu = Create(out _, new('e', ConsoleKey.E, false, false, false), Key(finish));
        Assert.Equal(expected, menu.Choose("Filter", ["Alpha", "Éclair", "Gamma"]));
    }

    /// <summary>Checks both cancellation and explicit application without changing unedited files or command flags.</summary>
    [Fact]
    public void PreferencesCancelOrApplyExplicitly()
    {
        using var fixture = new RegressionFixture();
        var root = fixture.Paths.DataDirectory;
        var variable = OperatingSystem.IsWindows() ? "APPDATA" : "XDG_CONFIG_HOME";
        var original = Environment.GetEnvironmentVariable(variable);
        var noColor = Environment.GetEnvironmentVariable("NO_COLOR");
        try
        {
            Environment.SetEnvironmentVariable(variable, root);
            Environment.SetEnvironmentVariable("NO_COLOR", "1");
            var directory = Path.Combine(root, "VibeWare", "CLI");
            Assert.Equal(directory, CliThemePreferences.PreferenceDirectory());
            Create(out _, Key(ConsoleKey.Spacebar), Key(ConsoleKey.Escape)).Preferences();
            Assert.False(Directory.Exists(directory));

            var menu = Create(out var console, Key(ConsoleKey.Spacebar), Key(ConsoleKey.DownArrow), Key(ConsoleKey.DownArrow),
                Key(ConsoleKey.DownArrow), Key(ConsoleKey.Spacebar), Key(ConsoleKey.Enter));
            var session = TerminalSession.For(console);
            session.Reset(new ConsoleRenderOptions(true, false));
            menu.Preferences();
            Assert.Equal("off", File.ReadAllText(Path.Combine(directory, "emoji.txt")).Trim());
            Assert.Equal("compact", File.ReadAllText(Path.Combine(directory, "density.txt")).Trim());
            Assert.False(File.Exists(Path.Combine(directory, "motion.txt")));
            Assert.False(File.Exists(Path.Combine(directory, "color.txt")));
            Assert.True(session.Options.Compact);
            Assert.True(session.Options.NoAnimation);
            Assert.True(session.Options.NoEmoji);
            Assert.Equal(ColorSystem.NoColors, console.Profile.Capabilities.ColorSystem);
        }
        finally
        {
            Environment.SetEnvironmentVariable(variable, original);
            Environment.SetEnvironmentVariable("NO_COLOR", noColor);
        }
    }

    /// <summary>Creates a raw function key without a printable character.</summary>
    private static ConsoleKeyInfo Key(ConsoleKey key) => new('\0', key, false, false, false);

    /// <summary>Provides real Spectre rendering without reading from a terminal or opening an alternate screen.</summary>
    private static TerminalPalette Create(out IAnsiConsole wrapped, params ConsoleKeyInfo[] keys)
    {
        var console = AnsiConsole.Create(new AnsiConsoleSettings
        {
            Ansi = AnsiSupport.Yes,
            Out = new AnsiConsoleOutput(new StringWriter())
        });
        console.Profile.Width = 60;
        console.Profile.Height = 24;
        console.Profile.Capabilities.ColorSystem = ColorSystem.TrueColor;
        var queue = new Queue<ConsoleKeyInfo>(keys);
        var input = TestProxy.Create<IAnsiConsoleInput>((method, _) => method.Name == "ReadKeyAsync"
            ? Task.FromResult<ConsoleKeyInfo?>(queue.Dequeue())
            : throw new InvalidOperationException(method.Name));
        wrapped = TestProxy.Create<IAnsiConsole>((method, args) => method.Name == "get_Input" ? input : method.Invoke(console, args));
        var text = new LocalizationService();
        return new TerminalPalette(wrapped, text, new FullscreenInput(wrapped, text), _ => new Text("Home"));
    }
}
