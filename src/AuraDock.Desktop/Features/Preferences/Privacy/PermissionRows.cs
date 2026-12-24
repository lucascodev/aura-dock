using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Computer.Privacy;

namespace AuraDock.Desktop.Features.Preferences.Privacy;

internal sealed class PermissionRows(IAppPermissions permissions, Action<string> openWindowsPage)
{
    private static readonly (string Text, AppCapability Capability, string Page)[] Options =
    [
        ("Câmera", AppCapability.Camera, "privacy-webcam"),
        ("Microfone", AppCapability.Microphone, "privacy-microphone"),
        ("Localização", AppCapability.Location, "privacy-location"),
        ("Contatos", AppCapability.Contacts, "privacy-contacts"),
        ("Calendário", AppCapability.Calendar, "privacy-calendar"),
        ("Captura de tela", AppCapability.ScreenCapture, "privacy-graphicscaptureprogrammatic")
    ];

    private AppCapability selected = AppCapability.Camera;

    public IReadOnlyList<PreferenceRow> Create() =>
    [
        new HeadingRow("O que cada app pode usar"),
        new LiveRows("Câmera, microfone, localização e outras permissões", ReadAsync, "", "Lendo permissões…")
    ];

    private async Task<IReadOnlyList<PreferenceRow>> ReadAsync(Action refresh)
    {
        var (text, capability, page) = Options.First(option => option.Capability == selected);
        var (canChange, apps, recent) = await Task.Run(() => (permissions.CanChange(capability), permissions.GetApps(capability), permissions.GetRecentPrograms(capability)));
        var rows = new List<PreferenceRow>
        {
            new ChoiceRow("Permissão", () => Options.Select(option => new ChoiceItem(option.Text, option.Capability == selected, () => Select(option.Capability, refresh))).ToList())
        };
        if (!canChange)
        {
            rows.Add(new ActionRow($"{text}: desligada para o PC inteiro", "Windows ↗", () => RowActions.Run(() => openWindowsPage(page)), "Só um administrador pode ligar de novo."));
            return rows;
        }

        rows.Add(SwitchRow.Create($"{text}: permitir para apps", () => permissions.IsAllowed(capability), value => permissions.Allow(capability, value), "Desligado, nenhum app da Store usa, mesmo os ligados abaixo."));
        rows.Add(SwitchRow.Create($"{text}: permitir para programas comuns", () => permissions.AreProgramsAllowed(capability), value => permissions.AllowPrograms(capability, value), "Navegadores, Discord e outros instalados fora da Store. O Windows só tem um botão para todos eles."));
        rows.AddRange(apps.Select(app => SwitchRow.Create(app.Name, () => permissions.IsAllowed(capability, app.Id), value => permissions.Allow(capability, app.Id, value))));
        if (recent.Count == 0) return rows;
        rows.Add(new HeadingRow("Programas que usaram por último"));
        rows.AddRange(recent.Select(use => new InformationRow(use.Name, use.End is null ? "Usando agora" : RegionalDisplay.Current.FormatMoment(use.Start))));
        return rows;
    }

    private Task Select(AppCapability capability, Action refresh)
    {
        selected = capability;
        return RowActions.Run(refresh);
    }
}
