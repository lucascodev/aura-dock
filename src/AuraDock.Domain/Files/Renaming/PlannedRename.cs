namespace AuraDock.Domain.Files.Renaming;

public sealed record PlannedRename(FileItem Item, string NewName, RenameProblem Problem)
{
    public bool HasChange => NewName != Item.Name;
}
