namespace AuraDock.UseCases.Computer.Machine;

// The pending name takes the place of the current one when the computer restarts.
public sealed record ComputerName(string Current, string Pending)
{
    private const int MaximumLength = 15;

    public bool WaitsForRestart => Pending.Length > 0 && !Pending.Equals(Current, StringComparison.OrdinalIgnoreCase);

    public static string? FindProblem(string name)
    {
        if (name.Length is 0 or > MaximumLength) return $"O nome precisa ter de 1 a {MaximumLength} caracteres.";
        if (!name.All(character => char.IsAsciiLetterOrDigit(character) || character == '-')) return "Use só letras sem acento, números e hífen.";
        if (name.StartsWith('-') || name.EndsWith('-')) return "O nome não pode começar nem terminar com hífen.";
        return name.All(char.IsAsciiDigit) ? "O nome precisa ter pelo menos uma letra." : null;
    }
}
