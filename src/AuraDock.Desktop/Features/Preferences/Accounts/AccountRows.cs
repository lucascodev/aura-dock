using System.Windows;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Computer.Accounts;

namespace AuraDock.Desktop.Features.Preferences.Accounts;

internal sealed class AccountRows(AccountServices services, ShellTheme theme, Window owner)
{
    public PreferenceRow CreateProfile() => new ViewRow(T("Your picture and your name"), () => new ProfileView(services.Accounts, theme, owner));

    public PreferenceRow CreateSecurity() => new LiveRows(T("PIN, password and work account"), ReadSecurityAsync);

    public IReadOnlyList<PreferenceRow> CreateLists() =>
    [
        new HeadingRow(T("Other users of this PC")),
        new LiveRows(T("Other users of this PC"), ReadOthersAsync, "", T("Reading users…")),
        new HeadingRow(T("Saved passwords and logins")),
        new LiveRows(T("Saved passwords and logins"), ReadCredentialsAsync, "", T("Reading logins…"))
    ];

    private async Task<IReadOnlyList<PreferenceRow>> ReadSecurityAsync(Action refresh)
    {
        var profile = await services.Accounts.GetCurrentAsync();
        var rows = new List<PreferenceRow> { new InformationRow(T("Windows Hello PIN"), profile.HasPin ? T("Set up") : T("Not set up")) };
        if (!profile.IsMicrosoftAccount) rows.Add(new InformationRow(T("Password changed"), profile.PasswordDays == 1 ? T("1 day") : T($"{profile.PasswordDays} days")));
        rows.Add(new InformationRow(T("Work or school account"), profile.Workplace.Length > 0 ? profile.Workplace : T("This PC is not in a domain")));
        return rows;
    }

    private async Task<IReadOnlyList<PreferenceRow>> ReadOthersAsync(Action refresh)
    {
        var others = await Task.Run(services.Accounts.GetOthers);
        var rows = new List<PreferenceRow>();
        if (others.Count == 0) rows.Add(new InformationRow(T("Only you use this PC"), ""));
        foreach (var account in others)
        {
            var name = account.FullName.Length > 0 ? account.FullName : account.Name;
            rows.Add(new SwitchRow(name, () => Task.FromResult<bool?>(services.Accounts.GetOthers().FirstOrDefault(other => other.Name == account.Name)?.IsEnabled), value => services.Accounts.SetEnabledAsync(account.Name, value), Describe(account)));
            rows.Add(new ActionRow(T($"Remove {name}"), T("Remove"), () => RemoveAsync(account, name, refresh), T("Requires administrator.")));
        }
        rows.Add(new ActionRow(T("Add user"), T("Add"), () => AddAsync(refresh), T("Local account without administrator rights. The password is chosen at the first sign-in, and until then the account has none.")));
        return rows;
    }

    private static string Describe(OtherAccount account)
    {
        var kind = account.IsAdministrator ? T("Administrator") : T("Standard user");
        return account.LastLogon is { } moment ? T($"{kind}, signed in on {RegionalDisplay.Current.FormatMoment(moment)}") : T($"{kind}, has not signed in yet");
    }

    private async Task AddAsync(Action refresh)
    {
        var prompt = new TextPromptWindow(T("Add user"), "", theme, T("User name")) { Owner = owner };
        if (prompt.ShowDialog() != true) return;
        await services.Accounts.AddAsync(prompt.Value);
        refresh();
    }

    private async Task RemoveAsync(OtherAccount account, string name, Action refresh)
    {
        var question = T($"Remove {name} from this PC?\n\nThe account will no longer exist. Its files stay in the Users folder until someone deletes them.");
        if (!Confirmation.Ask(owner, question, T("Remove user"), true)) return;
        await services.Accounts.RemoveAsync(account.Name);
        refresh();
    }

    private async Task<IReadOnlyList<PreferenceRow>> ReadCredentialsAsync(Action refresh)
    {
        var credentials = await Task.Run(services.Credentials.GetAll);
        return credentials.Count == 0
            ? [new InformationRow(T("Nothing saved"), "")]
            : credentials.Select(credential => (PreferenceRow)new ActionRow(credential.Name, T("Remove"), () => RemoveAsync(credential, refresh), Describe(credential))).ToList();
    }

    private static string Describe(SavedCredential credential)
    {
        var date = T($"saved on {RegionalDisplay.Current.FormatDate(credential.SavedAt)}");
        return credential.UserName.Length > 0 ? $"{credential.UserName}, {date}" : $"S{date[1..]}";
    }

    private async Task RemoveAsync(SavedCredential credential, Action refresh)
    {
        var question = T($"Remove the saved login for {credential.Name}?\n\nThe app that uses it will ask you to sign in again.");
        if (!Confirmation.Ask(owner, question, T("Remove login"), true)) return;
        await Task.Run(() => services.Credentials.Remove(credential));
        refresh();
    }
}
