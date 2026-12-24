using AuraDock.UseCases.Computer.Developer;

namespace AuraDock.Desktop.Features.Preferences.Developer;

internal sealed class DeveloperPage(IDeveloperOptions options) : IPreferencePage
{
    private readonly DeveloperRows rows = new(options);

    public PreferencePage Create() => new("Desenvolvedor", "\uE943", "#5E5CE6", rows.Create);
}
