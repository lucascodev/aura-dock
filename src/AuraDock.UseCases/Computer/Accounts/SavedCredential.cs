namespace AuraDock.UseCases.Computer.Accounts;

// The password itself is never read.
public sealed record SavedCredential(string Target, int Kind, string UserName, DateTime SavedAt)
{
    private const string LegacyPrefix = "LegacyGeneric:target=";

    public string Name => Target.StartsWith(LegacyPrefix, StringComparison.OrdinalIgnoreCase) ? Target[LegacyPrefix.Length..] : Target;
}
