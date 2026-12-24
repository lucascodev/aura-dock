namespace AuraDock.Domain.Files.Renaming;

public sealed record NumberedNameRule(string Name) : IRenameRule
{
    private const int MinimumDigits = 2;

    // The zeros on the left keep the order in programs that sort by letter.
    public string Apply(string name, int position, int total)
    {
        if (Name.Length == 0) return name;
        var digits = Math.Max(MinimumDigits, total.ToString().Length);
        return $"{Name} {(position + 1).ToString($"D{digits}")}";
    }
}
