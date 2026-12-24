namespace AuraDock.UseCases.Computer.Updates;

public interface ISystemUpdates
{
    bool NeedsRestart { get; }
    // Asks the servers of Microsoft, which may take a minute.
    IReadOnlyList<string> FindPending();
    IReadOnlyList<InstalledUpdate> GetRecent();
}
