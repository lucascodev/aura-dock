namespace AuraDock.UseCases.Tasks;

public sealed record ProcessSample(int Id, string ProcessName, string Title, string Path, TimeSpan? ProcessorTime, long MemoryBytes, bool HasWindow);
