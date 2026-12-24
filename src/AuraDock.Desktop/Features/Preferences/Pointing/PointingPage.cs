using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Accessibility;
using AuraDock.UseCases.Computer.Switches;

namespace AuraDock.Desktop.Features.Preferences.Pointing;

internal sealed class PointingPage(PointingServices services, IAccessibilityOptions accessibility, PageContext page) : IPreferencePage
{
    private readonly PointerRows pointer = new(services.Color, page.Theme, page.Owner);
    private readonly LayoutRows layouts = new(services.Layouts);
    private readonly KeyAssistanceRows assistance = new(accessibility);

    public PreferencePage Create() => new("Mouse e teclado", "\uE962", "#636366", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        new HeadingRow("Mouse"),
        new SliderRow("Velocidade do ponteiro", 1, 20, "", () => services.Input.PointerSpeed, value => services.Input.PointerSpeed = (int)value),
        SwitchRow.Create("Aceleração do ponteiro", () => services.Input.PointerAcceleration, value => services.Input.PointerAcceleration = value, "Muita gente desliga para jogos."),
        new SliderRow("Linhas por giro da roda", 1, 20, "", () => services.Input.ScrollLines, value => services.Input.ScrollLines = (int)value),
        SwitchRow.Create("Trocar botões esquerdo e direito", () => services.Input.SwapsButtons, value => services.Input.SwapsButtons = value),
        new SliderRow("Tamanho do ponteiro", 1, 15, "", () => services.Input.PointerSize, value => services.Input.PointerSize = (int)value),
        SwitchRow.Create("Mostrar o ponteiro ao apertar Ctrl", () => services.Input.FindsPointerWithControl, value => services.Input.FindsPointerWithControl = value, "Um círculo aparece em volta dele."),
        SwitchRow.Create("Esconder o ponteiro ao digitar", () => services.Input.HidesPointerWhileTyping, value => services.Input.HidesPointerWhileTyping = value),
        pointer.Create(),
        page.Link("Touchpad", "devices-touchpad"),
        new HeadingRow("Teclado"),
        new SliderRow("Velocidade de repetição", 0, 31, "", () => services.Input.KeyRepeatSpeed, value => services.Input.KeyRepeatSpeed = (int)value),
        new ChoiceRow("Espera antes de repetir", () => CreateDelays().ToList()),
        layouts.Create(),
        page.CreateSwitch("Sugestões ao digitar", WindowsSwitch.TypingSuggestions),
        page.CreateSwitch("Corrigir erros sozinho", WindowsSwitch.Autocorrection, "Nos apps que usam a correção do Windows."),
        page.CreateSwitch("Sublinhar palavras erradas", WindowsSwitch.Spelling),
        ..assistance.Create(),
        new HeadingRow("Mais opções"),
        page.Link("Outros idiomas e layouts", "regionlanguage")
    ];

    private IEnumerable<ChoiceItem> CreateDelays()
    {
        string[] names = ["Curta", "Média", "Longa", "Muito longa"];
        var current = services.Input.KeyRepeatDelay;
        return names.Select((name, index) => new ChoiceItem(name, index == current, () => RowActions.Run(() => services.Input.KeyRepeatDelay = index)));
    }
}
