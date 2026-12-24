namespace AuraDock.UseCases.Files.Trash;

public sealed record TrashSummary(long Count, long Bytes)
{
    public bool IsEmpty => Count == 0;
}
