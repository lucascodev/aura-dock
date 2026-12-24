namespace AuraDock.Domain.Files.Renaming;

public sealed record AddTextRule(string Before, string After) : IRenameRule
{
    public string Apply(string name, int position, int total) => Before + name + After;
}
