using System.Windows;
using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Computer.Switches;
using AuraDock.UseCases.Shell;

namespace AuraDock.Desktop.Features.Preferences;

// What any page may need, besides the services of its own subject.
internal sealed record PageContext(ISystemActions System, IWindowsSwitches Switches, PreferenceNavigation Navigation, ShellTheme Theme, Window Owner)
{
    public void OpenWindows(string page) => System.OpenSettings(page);

    // For what only Windows can change.
    public ActionRow Link(string label, string page, string note = "") => new(label, "Windows ↗", () => RowActions.Run(() => OpenWindows(page)), note);

    public SwitchRow CreateSwitch(string label, WindowsSwitch option, string note = "") => SwitchRow.Create(label, () => Switches.Get(option), value => Switches.Set(option, value), note);
}
