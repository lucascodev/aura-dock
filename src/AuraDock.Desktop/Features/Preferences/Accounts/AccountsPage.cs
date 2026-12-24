using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Switches;

namespace AuraDock.Desktop.Features.Preferences.Accounts;

internal sealed class AccountsPage(AccountServices services, PageContext page) : IPreferencePage
{
    public static string Title => T("Accounts");
    private readonly AccountRows accounts = new(services, page.Theme, page.Owner);

    public PreferencePage Create() => new(Title, "\uE77B", "#8E8E93", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        accounts.CreateProfile(),
        new HeadingRow(T("Sign-in and lock")),
        accounts.CreateSecurity(),
        page.CreateSwitch(T("Lock when the phone moves away"), WindowsSwitch.DynamicLock, T("The phone must be paired by Bluetooth.")),
        page.CreateSwitch(T("Reopen the apps after restarting"), WindowsSwitch.ReopenApps, T("Only the ones that Windows is able to reopen.")),
        new ActionRow(T("Lock the screen"), T("Lock"), () => RowActions.Run(page.System.Lock)),
        new ActionRow(T("Sign out"), T("Sign out", "button"), () => RowActions.Run(SignOut), T("Closes every app.")),
        ..accounts.CreateLists(),
        new HeadingRow(T("More options")),
        page.Link(T("Password, PIN and biometrics"), "signinoptions", T("Changing the password and the PIN stays in Windows, for security.")),
        page.Link(T("Picture on the sign-in screen"), "yourinfo", T("The picture chosen here is used by Aura Dock.")),
        page.Link(T("Email and app accounts"), "emailandaccounts"),
        page.Link(T("Family and Microsoft accounts"), "otherusers"),
        page.Link(T("Sync"), "sync"),
        page.Link(T("Connect a work or school account"), "workplace")
    ];

    private void SignOut()
    {
        if (Confirmation.Ask(page.Owner, T("Sign out now? What was not saved in the open apps may be lost."), T("Sign out"), true)) page.System.SignOut();
    }
}
