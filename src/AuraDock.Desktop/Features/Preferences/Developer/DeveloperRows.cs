using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Developer;

namespace AuraDock.Desktop.Features.Preferences.Developer;

internal sealed class DeveloperRows(IDeveloperOptions developer)
{
    public IReadOnlyList<PreferenceRow> Create() =>
    [
        CreateSwitch(T("Developer mode"), DeveloperOption.DeveloperMode, T("Installs apps under test and creates symbolic links without administrator. Requires administrator to change.")),
        CreateSwitch(T("Paths longer than 260 characters"), DeveloperOption.LongPaths, T("Avoids errors in very deep node_modules folders. Requires administrator to change.")),
        CreateSwitch(T("sudo command"), DeveloperOption.Sudo, T("Runs a command as administrator in the same terminal window. Requires administrator to change.")),
        CreateSwitch(T("Run .ps1 scripts from this PC"), DeveloperOption.LocalScripts, T("In Windows PowerShell, for your user. The ones downloaded from the internet still need a signature.")),
        ActionRow.Open(T("Environment variables"), developer.OpenEnvironmentVariables, T("PATH and others, in the window of Windows."))
    ];

    private SwitchRow CreateSwitch(string label, DeveloperOption option, string note) => new(label, () => Task.Run(() => developer.Get(option)), value => developer.SetAsync(option, value), note);
}
