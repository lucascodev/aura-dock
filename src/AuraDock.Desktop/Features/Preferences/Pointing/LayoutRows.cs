using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Pointing;

namespace AuraDock.Desktop.Features.Preferences.Pointing;

internal sealed class LayoutRows(IKeyboardLayouts layouts)
{
    public PreferenceRow Create() => new LiveRows("Layout do teclado", ReadAsync);

    private async Task<IReadOnlyList<PreferenceRow>> ReadAsync(Action refresh)
    {
        var (enabled, suggested) = await Task.Run(() => (layouts.GetEnabled(), layouts.GetSuggested()));
        var rows = new List<PreferenceRow>
        {
            new ChoiceRow("Layout padrão do teclado", () => enabled.Select(layout => new ChoiceItem(layout.Name, layout.IsDefault, () => RowActions.ChangeAsync(() => layouts.SetDefault(layout.Id), refresh))).ToList(), "Win+Espaço troca entre os layouts instalados.")
        };
        if (enabled.Count > 1) rows.AddRange(enabled.Select(layout => new ActionRow(layout.Name, "Remover", () => RowActions.ChangeAsync(() => layouts.Remove(layout.Id), refresh), "Layout em uso")));
        rows.Add(new ChoiceRow("Adicionar layout", () => suggested.Select(layout => new ChoiceItem(layout.Name, false, () => RowActions.ChangeAsync(() => layouts.Add(layout.Id), refresh))).ToList()));
        return rows;
    }
}
