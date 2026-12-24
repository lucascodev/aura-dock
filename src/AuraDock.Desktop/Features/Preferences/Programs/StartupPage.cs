using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Programs;

namespace AuraDock.Desktop.Features.Preferences.Programs;

internal sealed class StartupPage(IStartupApps startup, PageContext page) : IPreferencePage
{
    public PreferencePage Create() => new(T("Startup"), "\uE7B5", "#30D158", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows()
    {
        var rows = new List<PreferenceRow>
        {
            SwitchRow.Create(T("Open Aura Dock with Windows"), () => startup.StartsAuraDock, value => startup.StartsAuraDock = value),
            new HeadingRow(T("Apps that open together with Windows"))
        };
        rows.AddRange(startup.GetAll().Select(app => SwitchRow.Create(app.Name, () => startup.GetAll().Any(current => current.Id == app.Id && current.IsEnabled), value => startup.SetEnabled(app, value), app.Command)));
        rows.Add(page.Link(T("Apps installed for all users"), "startupapps", T("These require administrator.")));
        return rows;
    }
}
