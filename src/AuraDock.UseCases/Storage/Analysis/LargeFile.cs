namespace AuraDock.UseCases.Storage.Analysis;

public sealed record LargeFile(string Name, string Path, long Bytes, DateTime ModifiedAt);
