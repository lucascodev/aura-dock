using AuraDock.UseCases.Computer.Updates;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Computer.Updates;

public sealed class SystemUpdates : ISystemUpdates
{
    private const string RestartKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\WindowsUpdate\Auto Update\RebootRequired";
    private const string PendingQuery = "IsInstalled=0 and IsHidden=0";
    private const int HistoryLength = 40;
    private const int MaximumRecent = 8;
    private const int InstallOperation = 1;
    private const int Succeeded = 2;
    private const int SucceededWithErrors = 3;

    public bool NeedsRestart
    {
        get
        {
            using var key = Registry.LocalMachine.OpenSubKey(RestartKey);
            return key is not null;
        }
    }

    public IReadOnlyList<string> FindPending()
    {
        dynamic updates = CreateSearcher().Search(PendingQuery).Updates;
        var titles = new List<string>();
        for (var index = 0; index < (int)updates.Count; index++) titles.Add((string)updates.Item(index).Title);
        return titles;
    }

    public IReadOnlyList<InstalledUpdate> GetRecent()
    {
        var searcher = CreateSearcher();
        int total = searcher.GetTotalHistoryCount();
        if (total == 0) return [];
        dynamic entries = searcher.QueryHistory(0, Math.Min(total, HistoryLength));
        var recent = new List<InstalledUpdate>();
        for (var index = 0; index < (int)entries.Count; index++)
        {
            var entry = entries.Item(index);
            if ((int)entry.Operation != InstallOperation || entry.Title is not string { Length: > 0 } title) continue;
            var date = DateTime.SpecifyKind((DateTime)entry.Date, DateTimeKind.Utc).ToLocalTime();
            recent.Add(new InstalledUpdate(title, date, (int)entry.ResultCode is Succeeded or SucceededWithErrors));
        }
        return recent.DistinctBy(update => update.Title).Take(MaximumRecent).ToList();
    }

    private static dynamic CreateSearcher()
    {
        var type = Type.GetTypeFromProgID("Microsoft.Update.Session") ?? throw new InvalidOperationException("O Windows Update não está disponível.");
        dynamic session = Activator.CreateInstance(type)!;
        return session.CreateUpdateSearcher();
    }
}
