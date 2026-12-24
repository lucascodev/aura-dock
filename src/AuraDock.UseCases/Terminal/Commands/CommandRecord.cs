namespace AuraDock.UseCases.Terminal.Commands;

public sealed class CommandRecord(string text, CommandPlace place, string folder, DateTime startedAt)
{
    public string Text => text;
    // Where the command was typed, to go back to it and to draw its mark.
    public CommandPlace Place => place;
    public string Folder => folder;
    public DateTime StartedAt => startedAt;
    public TimeSpan? Duration { get; private set; }
    // Unknown for shells that do not tell it, such as the classic command prompt.
    public int? ExitCode { get; private set; }

    public bool IsRunning => Duration is null;
    public bool HasFailed => ExitCode is not null and not 0;

    internal void Finish(DateTime now, int? exitCode)
    {
        Duration = now - startedAt;
        ExitCode = exitCode;
    }
}
