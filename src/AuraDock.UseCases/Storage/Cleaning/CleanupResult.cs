namespace AuraDock.UseCases.Storage.Cleaning;

public sealed record CleanupResult(long FreedBytes, int SkippedFiles);
