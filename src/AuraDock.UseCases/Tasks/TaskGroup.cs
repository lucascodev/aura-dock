namespace AuraDock.UseCases.Tasks;

public sealed record TaskGroup(string ProcessName, string Title, string Path, IReadOnlyList<int> ProcessIds, double CpuPercent, long MemoryBytes, bool HasWindow, bool IsProtected);
