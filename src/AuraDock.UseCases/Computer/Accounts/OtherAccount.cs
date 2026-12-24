namespace AuraDock.UseCases.Computer.Accounts;

public sealed record OtherAccount(string Name, string FullName, bool IsAdministrator, bool IsEnabled, DateTime? LastLogon);
