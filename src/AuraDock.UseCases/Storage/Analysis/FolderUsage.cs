namespace AuraDock.UseCases.Storage.Analysis;

public sealed record FolderUsage(string Name, string Path, long Bytes)
{
    // The files that are directly in the folder appear together, and there is nothing to open inside them.
    public bool HasInside { get; init; } = true;
}
