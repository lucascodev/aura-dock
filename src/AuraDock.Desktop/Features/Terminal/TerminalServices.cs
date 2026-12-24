using AuraDock.UseCases.Terminal.Commands;
using AuraDock.UseCases.Terminal.Options;
using AuraDock.UseCases.Terminal.Plugins;
using AuraDock.UseCases.Terminal.Sessions;
using AuraDock.UseCases.Terminal.Shells;

namespace AuraDock.Desktop.Features.Terminal;

internal sealed record TerminalServices(
    IShellLauncher Launcher,
    TerminalPreferences Preferences,
    CommandHistory History,
    KnownCommands Known,
    IGitStatusReader Git,
    TimeProvider Clock)
{
    public SyntaxHighlighter Highlighter { get; } = new(Known);
    public TypoCorrector Typos { get; } = new(Known);
}
