namespace AuraDock.UseCases.Terminal.Commands;

public sealed class CommandHistory
{
    private const int MaximumEntries = 5000;
    private const int MaximumLength = 2000;

    private readonly ICommandHistoryStore store;
    private readonly List<HistoryEntry> entries;

    public CommandHistory(ICommandHistoryStore store)
    {
        this.store = store;
        entries = [.. store.Load()];
    }

    // From the oldest to the newest.
    public IReadOnlyList<HistoryEntry> Entries => entries;

    public void Add(HistoryEntry entry)
    {
        if (entry.Text.Length is 0 or > MaximumLength || SecretDetector.HasSecret(entry.Text)) return;
        entries.RemoveAll(known => known.Text == entry.Text);
        entries.Add(entry);
        if (entries.Count > MaximumEntries) entries.RemoveRange(0, entries.Count - MaximumEntries);
        store.Save(entries);
    }

    public void Clear()
    {
        entries.Clear();
        store.Save(entries);
    }

    // What was used in this folder is the best guess, and then what was used last.
    public string? Complete(string prefix, string folder)
    {
        if (string.IsNullOrWhiteSpace(prefix)) return null;
        HistoryEntry? best = null;
        for (var i = entries.Count - 1; i >= 0; i--)
        {
            var entry = entries[i];
            if (entry.Text.Length <= prefix.Length || !entry.Text.StartsWith(prefix, StringComparison.Ordinal)) continue;
            if (string.Equals(entry.Folder, folder, StringComparison.OrdinalIgnoreCase)) return entry.Text;
            best ??= entry;
        }
        return best?.Text;
    }

    // Every word must appear, in any order. The newest come first.
    public IReadOnlyList<HistoryEntry> Search(string query, int maximum)
    {
        var words = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return entries.AsEnumerable().Reverse().Where(entry => words.All(word => entry.Text.Contains(word, StringComparison.OrdinalIgnoreCase))).Take(maximum).ToList();
    }
}
