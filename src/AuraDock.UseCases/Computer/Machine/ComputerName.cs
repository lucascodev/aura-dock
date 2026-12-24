namespace AuraDock.UseCases.Computer.Machine;

// The pending name takes the place of the current one when the computer restarts.
public sealed record ComputerName(string Current, string Pending)
{
    private const int MaximumLength = 15;

    public bool WaitsForRestart => Pending.Length > 0 && !Pending.Equals(Current, StringComparison.OrdinalIgnoreCase);

    public static string? FindProblem(string name)
    {
        if (name.Length is 0 or > MaximumLength) return T($"The name must have 1 to {MaximumLength} characters.");
        if (!name.All(character => char.IsAsciiLetterOrDigit(character) || character == '-')) return T("Use only letters without accents, numbers and hyphens.");
        if (name.StartsWith('-') || name.EndsWith('-')) return T("The name cannot start or end with a hyphen.");
        return name.All(char.IsAsciiDigit) ? T("The name must have at least one letter.") : null;
    }
}
