namespace AuraDock.UseCases.Terminal.Plugins;

public sealed record TerminalPlugin(string Id, string Name, string Description)
{
    public const string Syntax = "syntax";
    public const string Suggestions = "suggestions";
    public const string HistorySearch = "history";
    public const string Typos = "typos";
    public const string Danger = "danger";
    public const string Paste = "paste";
    public const string Marks = "marks";
    public const string Git = "git";
    public const string Links = "links";
    public const string LongCommands = "longCommands";

    public static IReadOnlyList<TerminalPlugin> All { get; } =
    [
        new(Syntax, T("Colors in the command"), T("Command, options, texts and variables in different colors while you type. A known command turns green.")),
        new(Suggestions, T("Automatic suggestions"), T("Shows in gray the rest of a command already used. The right arrow accepts all of it, Ctrl + arrow accepts one word.")),
        new(HistorySearch, T("Search in the history"), T("Ctrl+R opens a list of the commands of every shell.")),
        new(Typos, T("Did you mean"), T("Suggests the right command when the one typed does not exist.")),
        new(Danger, T("Dangerous command warning"), T("Asks for confirmation before deleting everything, formatting a disk or forcing a push.")),
        new(Paste, T("Warning when pasting several lines"), T("Shows the text first, because each pasted line may become a command.")),
        new(Marks, T("Result marks"), T("A green or red dot beside each command. Ctrl + up and down arrows jump between them.")),
        new(Git, T("Bar with folder and Git"), T("Current folder, branch, changes and how long the last command took.")),
        new(Links, T("Clickable links"), T("Ctrl + click opens web addresses and files.")),
        new(LongCommands, T("Long command notice"), T("Tells you when a long command finishes and you are in another window."))
    ];
}
