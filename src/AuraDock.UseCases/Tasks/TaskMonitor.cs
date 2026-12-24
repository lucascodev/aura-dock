namespace AuraDock.UseCases.Tasks;

public sealed class TaskMonitor(IProcessCatalog processes)
{
    private static readonly HashSet<string> ProtectedProcesses = new(StringComparer.OrdinalIgnoreCase)
    {
        "System", "Idle", "Registry", "Secure System", "Memory Compression", "smss", "csrss", "wininit", "winlogon",
        "services", "lsass", "svchost", "dwm", "fontdrvhost", "AuraDock"
    };

    private Dictionary<int, TimeSpan> previousTimes = [];
    private DateTime previousAt;

    public IReadOnlyList<TaskGroup> Sample(DateTime now)
    {
        var samples = processes.GetSamples();
        var elapsed = (now - previousAt).TotalMilliseconds * Environment.ProcessorCount;
        var groups = samples
            .GroupBy(sample => sample.ProcessName, StringComparer.OrdinalIgnoreCase)
            .Select(group => CreateGroup(group, elapsed))
            .ToList();

        previousTimes = samples.Where(sample => sample.ProcessorTime is not null).ToDictionary(sample => sample.Id, sample => sample.ProcessorTime!.Value);
        previousAt = now;
        return groups;
    }

    public void End(TaskGroup group)
    {
        if (group.IsProtected) return;
        foreach (var id in group.ProcessIds) processes.End(id);
    }

    public static IReadOnlyList<TaskGroup> Arrange(IEnumerable<TaskGroup> groups, string query, bool onlyApps, TaskSort sort, bool descending)
    {
        var text = query.Trim();
        var visible = groups.Where(group =>
            (!onlyApps || group.HasWindow)
            && (text.Length == 0 || group.Title.Contains(text, StringComparison.CurrentCultureIgnoreCase) || group.ProcessName.Contains(text, StringComparison.CurrentCultureIgnoreCase)));

        Func<TaskGroup, IComparable> key = sort switch
        {
            TaskSort.Cpu => group => Math.Round(group.CpuPercent, 1),
            TaskSort.Memory => group => group.MemoryBytes,
            _ => group => group.Title.ToUpperInvariant()
        };
        var ordered = descending ? visible.OrderByDescending(key) : visible.OrderBy(key);
        return ordered.ThenBy(group => group.Title, StringComparer.CurrentCultureIgnoreCase).ToList();
    }

    private TaskGroup CreateGroup(IGrouping<string, ProcessSample> group, double elapsed)
    {
        var main = group.FirstOrDefault(sample => sample.HasWindow) ?? group.First();
        var cpu = elapsed <= 0 ? 0 : group.Sum(GetUsedMilliseconds) / elapsed * 100;
        return new TaskGroup(
            group.Key,
            main.Title,
            main.Path,
            group.Select(sample => sample.Id).ToList(),
            Math.Clamp(cpu, 0, 100),
            group.Sum(sample => sample.MemoryBytes),
            group.Any(sample => sample.HasWindow),
            ProtectedProcesses.Contains(group.Key));
    }

    private double GetUsedMilliseconds(ProcessSample sample) =>
        sample.ProcessorTime is { } current && previousTimes.TryGetValue(sample.Id, out var previous)
            ? Math.Max(0, (current - previous).TotalMilliseconds)
            : 0;
}
