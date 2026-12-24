namespace AuraDock.UseCases.Computer.Accounts;

// The names go to a command that runs as administrator, so nothing beyond what Windows accepts may pass.
public static class AccountName
{
    private const int MaximumLength = 20;
    private const int MaximumFullLength = 100;
    private const string Forbidden = "\"/\\[]:;|=,+*?<>@%&^";

    public static string? FindProblem(string name)
    {
        if (name.Trim().Length == 0) return T("Type a name.");
        if (name.Length > MaximumLength) return T($"The name can have up to {MaximumLength} characters.");
        if (name.Any(character => char.IsControl(character) || Forbidden.Contains(character))) return T("The name cannot have symbols like / \\ : * ? \" < > | @.");
        return name.All(character => character is '.' or ' ') || name.EndsWith('.') ? T("The name cannot end with a period.") : null;
    }

    public static string? FindFullNameProblem(string name)
    {
        if (name.Length > MaximumFullLength) return T($"The name can have up to {MaximumFullLength} characters.");
        return name.Any(character => char.IsControl(character) || character is '"' or '%' or '\\') ? T("The name cannot have quotation marks, % or \\.") : null;
    }
}
