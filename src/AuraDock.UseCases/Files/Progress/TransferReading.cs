namespace AuraDock.UseCases.Files.Progress;

// A transfer can be running without appearing here, when it is too short to show or when Windows is asking something.
public sealed record TransferReading(IReadOnlyList<RunningTransfer> Transfers, bool IsOver);
