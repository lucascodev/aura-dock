namespace AuraDock.Domain.Files.Renaming;

public interface IRenameRule
{
    // The name comes without the extension. The position starts at zero.
    string Apply(string name, int position, int total);
}
