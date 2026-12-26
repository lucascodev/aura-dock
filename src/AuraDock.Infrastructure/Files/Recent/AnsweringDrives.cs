namespace AuraDock.Infrastructure.Files.Recent;

// A server that is off takes many seconds to answer, and each of its files would wait for it again.
internal sealed class AnsweringDrives
{
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(2);

    private readonly Dictionary<string, bool> known = new(StringComparer.OrdinalIgnoreCase);

    public bool Has(string path)
    {
        if (Path.GetPathRoot(path) is not { Length: > 0 } root) return false;
        if (!known.TryGetValue(root, out var isAnswering)) known[root] = isAnswering = Ask(root);
        return isAnswering;
    }

    private static bool Ask(string root)
    {
        var asking = Task.Run(() => Directory.Exists(root));
        return asking.Wait(Patience) && asking.Result;
    }
}
