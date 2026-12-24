using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Privacy;
using AuraDock.UseCases.Computer.Protection;
using AuraDock.UseCases.Computer.Switches;

namespace AuraDock.Desktop.Features.Preferences.Privacy;

internal sealed class PrivacyPage(IAppPermissions appPermissions, ISystemProtection systemProtection, PageContext page) : IPreferencePage
{
    private readonly ProtectionRows protection = new(systemProtection, page.OpenWindows);
    private readonly PermissionRows permissions = new(appPermissions, page.OpenWindows);

    public PreferencePage Create() => new(T("Privacy and security"), "\uE72E", "#0A84FF", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        ..protection.Create(),
        new HeadingRow(T("Privacy")),
        page.CreateSwitch(T("Advertising ID"), WindowsSwitch.AdvertisingId, T("Lets apps show ads based on how you use the PC.")),
        page.CreateSwitch(T("Tips and ads based on diagnostics"), WindowsSwitch.TailoredExperiences),
        page.CreateSwitch(T("Record the apps you open"), WindowsSwitch.AppLaunchTracking, T("Used by Windows in the suggestions of Start and of the search.")),
        page.CreateSwitch(T("Sites can see your list of languages"), WindowsSwitch.LanguageListForSites),
        ..permissions.Create(),
        new HeadingRow(T("More options")),
        page.Link(T("Device encryption"), "deviceencryption"),
        page.Link(T("Find my device"), "findmydevice"),
        page.Link(T("Activity history"), "privacy-activityhistory"),
        page.Link(T("Diagnostics sent to Microsoft"), "privacy-feedback"),
        page.Link(T("Windows Search"), "search-permissions")
    ];
}
