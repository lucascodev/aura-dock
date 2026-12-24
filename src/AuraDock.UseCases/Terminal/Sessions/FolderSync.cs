using AuraDock.UseCases.Terminal.Shells;

namespace AuraDock.UseCases.Terminal.Sessions;

// Keeps a shell and the folder on the screen in the same place, whichever of the two moves.
public sealed class FolderSync(string start)
{
    private string reported = start;
    private string current = start;
    private string followed = "";
    private string? asked;
    private string? waiting;

    // The person went to another folder in the shell.
    public event Action<string>? Moved;

    // The shell only receives it when it is free, and only the last one matters.
    public void Follow(string folder)
    {
        // A folder that the shell could not open is not asked again and again.
        if (ShellFolder.Same(folder, followed)) return;
        followed = folder;
        waiting = folder;
    }

    // Returns the folder that the shell should open now, if any.
    public string? Update(string folder, bool isFree)
    {
        if (!ShellFolder.Same(folder, reported)) OnReported(folder);
        if (waiting is not { } next) return null;
        if (ShellFolder.Same(next, current))
        {
            waiting = null;
            return null;
        }
        if (!isFree) return null;
        waiting = null;
        asked = next;
        // The shell is not believed when it says that it is in another computer, so its answer will not come.
        if (!FolderAddress.IsTrusted(next)) current = next;
        return next;
    }

    private void OnReported(string folder)
    {
        reported = folder;
        current = folder;
        var wasAsked = asked is not null && ShellFolder.Same(folder, asked);
        asked = null;
        if (wasAsked) return;
        waiting = null;
        followed = folder;
        Moved?.Invoke(folder);
    }
}
