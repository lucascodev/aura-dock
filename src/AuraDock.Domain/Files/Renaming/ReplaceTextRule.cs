namespace AuraDock.Domain.Files.Renaming;

public sealed record ReplaceTextRule(string Text, string Replacement) : IRenameRule
{
    public string Apply(string name, int position, int total) =>
        Text.Length == 0 ? name : name.Replace(Text, Replacement, StringComparison.OrdinalIgnoreCase);
}
