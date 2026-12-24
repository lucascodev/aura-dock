using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Sound;

namespace AuraDock.Desktop.Features.Preferences.Sound;

internal sealed class SoundPage(SoundServices services, PageContext page) : IPreferencePage
{
    public PreferencePage Create() => new("Som", "\uE767", "#FF375F", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        new SliderRow("Volume", 0, 100, "%", () => Percent.From(services.Volume.GetLevel()), value => services.Volume.SetLevel(value / 100)),
        SwitchRow.Create("Sem som", services.Volume.IsMuted, services.Volume.SetMuted),
        new ChoiceRow("Saída de som", () => CreateAudioChoices(AudioFlow.Output)),
        new ChoiceRow("Microfone", () => CreateAudioChoices(AudioFlow.Input)),
        new SliderRow("Volume do microfone", 0, 100, "%", () => Percent.From(services.Devices.GetMicrophoneLevel()), value => services.Devices.SetMicrophoneLevel(value / 100)),
        new HeadingRow("Volume de cada app"),
        new LiveRows("Volume de cada app", ReadAppVolumesAsync),
        new HeadingRow("Mais opções"),
        page.Link("Formato, efeitos e som espacial", "sound-devices")
    ];

    private List<ChoiceItem> CreateAudioChoices(AudioFlow flow) => services.Devices.GetAll(flow)
        .Select(device => new ChoiceItem(device.Name, device.IsDefault, () => Task.Run(() => services.Devices.SetDefault(device))))
        .ToList();

    private async Task<IReadOnlyList<PreferenceRow>> ReadAppVolumesAsync(Action refresh)
    {
        var apps = await Task.Run(services.Apps.GetAll);
        var rows = apps.Select(app => (PreferenceRow)new SliderRow(app.Name, 0, 100, "%", () => app.IsMuted ? 0 : Math.Round(app.Level * 100), value => services.Apps.SetLevel(app.ProcessPath, value / 100))).ToList();
        if (rows.Count == 0) rows.Add(new InformationRow("Nenhum app está usando o som agora", ""));
        rows.Add(new ActionRow("Lista de apps", "Atualizar", () => RowActions.Run(refresh), "Um app só aparece depois de tocar alguma coisa."));
        return rows;
    }
}
