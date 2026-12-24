using AuraDock.UseCases.Computer.Accounts;

namespace AuraDock.Desktop.Features.Preferences.Accounts;

internal sealed record AccountServices(IAccounts Accounts, ISavedCredentials Credentials);
