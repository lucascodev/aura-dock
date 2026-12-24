using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Sound;

namespace AuraDock.Desktop.Features.Preferences.Sound;

internal sealed class SoundPage(SoundServices services, PageContext page) : IPreferencePage
{
    public PreferencePage Create() => new(T("Sound"), "\uE767", "#FF375F", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        new SliderRow("Volume", 0, 100, "%", () => Percent.From(services.Volume.GetLevel()), value => services.Volume.SetLevel(value / 100)),
        SwitchRow.Create(T("Mute"), services.Volume.IsMuted, services.Volume.SetMuted),
        new ChoiceRow(T("Sound output"), () => CreateAudioChoices(AudioFlow.Output)),
        new ChoiceRow(T("Microphone"), () => CreateAudioChoices(AudioFlow.Input)),
        new SliderRow(T("Microphone volume"), 0, 100, "%", () => Percent.From(services.Devices.GetMicrophoneLevel()), value => services.Devices.SetMicrophoneLevel(value / 100)),
        new HeadingRow(T("Volume of each app")),
        new LiveRows(T("Volume of each app"), ReadAppVolumesAsync),
        new HeadingRow(T("More options")),
        page.Link(T("Format, effects and spatial sound"), "sound-devices")
    ];

    private List<ChoiceItem> CreateAudioChoices(AudioFlow flow) => services.Devices.GetAll(flow)
        .Select(device => new ChoiceItem(device.Name, device.IsDefault, () => Task.Run(() => services.Devices.SetDefault(device))))
        .ToList();

    private async Task<IReadOnlyList<PreferenceRow>> ReadAppVolumesAsync(Action refresh)
    {
        var apps = await Task.Run(services.Apps.GetAll);
        var rows = apps.Select(app => (PreferenceRow)new SliderRow(app.Name, 0, 100, "%", () => app.IsMuted ? 0 : Math.Round(app.Level * 100), value => services.Apps.SetLevel(app.ProcessPath, value / 100))).ToList();
        if (rows.Count == 0) rows.Add(new InformationRow(T("No app is using sound now"), ""));
        rows.Add(new ActionRow(T("List of apps"), T("Refresh"), () => RowActions.Run(refresh), T("An app only appears after playing something.")));
        return rows;
    }
}
