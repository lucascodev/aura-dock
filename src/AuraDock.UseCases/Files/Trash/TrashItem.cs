namespace AuraDock.UseCases.Files.Trash;

public sealed record TrashItem(string Name, string OriginalFolder, string DeletedAt, string Size, string Path, bool IsFolder);
