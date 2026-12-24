using AuraDock.UseCases.Storage.Analysis;

namespace AuraDock.UseCases.Computer.Machine;

public sealed record MachineInformation(
    string ComputerName,
    string Model,
    string Processor,
    int LogicalProcessors,
    long MemoryBytes,
    IReadOnlyList<string> Graphics,
    string WindowsName,
    string WindowsVersion,
    TimeSpan Uptime,
    IReadOnlyList<StorageDrive> Drives);
