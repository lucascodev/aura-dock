namespace AuraDock.UseCases.Files.Progress;

// The fraction is missing while Windows is still counting the files.
public sealed record RunningTransfer(string Id, string Description, double? Fraction, string ItemName, string TimeLeft, string ItemsLeft, bool IsPaused);
