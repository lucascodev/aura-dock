namespace AuraDock.UseCases.Storage.Analysis;

// The oldest file comes first and is taken as the original.
public sealed record DuplicateGroup(long Bytes, IReadOnlyList<LargeFile> Files)
{
    public long WastedBytes => Bytes * (Files.Count - 1);
}
