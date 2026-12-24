using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Computer.Privacy;

namespace AuraDock.Desktop.Features.Preferences.Privacy;

internal sealed class PermissionRows(IAppPermissions permissions, Action<string> openWindowsPage)
{
    private static readonly (string Text, AppCapability Capability, string Page)[] Options =
    [
        (T("Camera"), AppCapability.Camera, "privacy-webcam"),
        (T("Microphone"), AppCapability.Microphone, "privacy-microphone"),
        (T("Location", "permission"), AppCapability.Location, "privacy-location"),
        (T("Contacts"), AppCapability.Contacts, "privacy-contacts"),
        (T("Calendar"), AppCapability.Calendar, "privacy-calendar"),
        (T("Screen capture"), AppCapability.ScreenCapture, "privacy-graphicscaptureprogrammatic")
    ];

    private AppCapability selected = AppCapability.Camera;

    public IReadOnlyList<PreferenceRow> Create() =>
    [
        new HeadingRow(T("What each app can use")),
        new LiveRows(T("Camera, microphone, location and other permissions"), ReadAsync, "", T("Reading permissions…"))
    ];

    private async Task<IReadOnlyList<PreferenceRow>> ReadAsync(Action refresh)
    {
        var (text, capability, page) = Options.First(option => option.Capability == selected);
        var (canChange, apps, recent) = await Task.Run(() => (permissions.CanChange(capability), permissions.GetApps(capability), permissions.GetRecentPrograms(capability)));
        var rows = new List<PreferenceRow>
        {
            new ChoiceRow(T("Permission"), () => Options.Select(option => new ChoiceItem(option.Text, option.Capability == selected, () => Select(option.Capability, refresh))).ToList())
        };
        if (!canChange)
        {
            rows.Add(new ActionRow(T($"{text}: off for the whole PC"), "Windows ↗", () => RowActions.Run(() => openWindowsPage(page)), T("Only an administrator can turn it on again.")));
            return rows;
        }

        rows.Add(SwitchRow.Create(T($"{text}: allow for apps"), () => permissions.IsAllowed(capability), value => permissions.Allow(capability, value), T("When off, no Store app uses it, even the ones turned on below.")));
        rows.Add(SwitchRow.Create(T($"{text}: allow for ordinary programs"), () => permissions.AreProgramsAllowed(capability), value => permissions.AllowPrograms(capability, value), T("Browsers, Discord and others installed outside the Store. Windows has a single switch for all of them.")));
        rows.AddRange(apps.Select(app => SwitchRow.Create(app.Name, () => permissions.IsAllowed(capability, app.Id), value => permissions.Allow(capability, app.Id, value))));
        if (recent.Count == 0) return rows;
        rows.Add(new HeadingRow(T("Programs that used it last")));
        rows.AddRange(recent.Select(use => new InformationRow(use.Name, use.End is null ? T("Using it now") : RegionalDisplay.Current.FormatMoment(use.Start))));
        return rows;
    }

    private Task Select(AppCapability capability, Action refresh)
    {
        selected = capability;
        return RowActions.Run(refresh);
    }
}
