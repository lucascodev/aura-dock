namespace AuraDock.Domain.Files.Renaming;

// The name is the one that people know, because the paths may have a temporary one.
public sealed record RenameStep(string Name, string From, string To)
{
    public RenameStep Reverse() => new(Name, To, From);
}
