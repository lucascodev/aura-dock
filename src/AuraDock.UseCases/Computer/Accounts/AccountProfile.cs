namespace AuraDock.UseCases.Computer.Accounts;

// The e-mail only exists in Microsoft accounts. The workplace is empty in a personal computer.
public sealed record AccountProfile(string Name, string FullName, string Email, bool IsAdministrator, string PhotoPath, bool HasOwnPhoto, string Workplace, bool HasPin, int PasswordDays)
{
    public string DisplayName => FullName.Length > 0 ? FullName : Name;
    public bool IsMicrosoftAccount => Email.Length > 0;
}
