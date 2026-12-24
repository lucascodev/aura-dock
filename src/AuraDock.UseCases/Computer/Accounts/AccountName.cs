namespace AuraDock.UseCases.Computer.Accounts;

// The names go to a command that runs as administrator, so nothing beyond what Windows accepts may pass.
public static class AccountName
{
    private const int MaximumLength = 20;
    private const int MaximumFullLength = 100;
    private const string Forbidden = "\"/\\[]:;|=,+*?<>@%&^";

    public static string? FindProblem(string name)
    {
        if (name.Trim().Length == 0) return "Digite um nome.";
        if (name.Length > MaximumLength) return $"O nome pode ter até {MaximumLength} caracteres.";
        if (name.Any(character => char.IsControl(character) || Forbidden.Contains(character))) return "O nome não pode ter símbolos como / \\ : * ? \" < > | @.";
        return name.All(character => character is '.' or ' ') || name.EndsWith('.') ? "O nome não pode terminar com ponto." : null;
    }

    public static string? FindFullNameProblem(string name)
    {
        if (name.Length > MaximumFullLength) return $"O nome pode ter até {MaximumFullLength} caracteres.";
        return name.Any(character => char.IsControl(character) || character is '"' or '%' or '\\') ? "O nome não pode ter aspas, % ou \\." : null;
    }
}
