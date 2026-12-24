using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Pointing;

namespace AuraDock.Desktop.Features.Preferences.Pointing;

internal sealed class LayoutRows(IKeyboardLayouts layouts)
{
    public PreferenceRow Create() => new LiveRows(T("Keyboard layout"), ReadAsync);

    private async Task<IReadOnlyList<PreferenceRow>> ReadAsync(Action refresh)
    {
        var (enabled, suggested) = await Task.Run(() => (layouts.GetEnabled(), layouts.GetSuggested()));
        var rows = new List<PreferenceRow>
        {
            new ChoiceRow(T("Default keyboard layout"), () => enabled.Select(layout => new ChoiceItem(layout.Name, layout.IsDefault, () => RowActions.ChangeAsync(() => layouts.SetDefault(layout.Id), refresh))).ToList(), T("Win+Space switches between the installed layouts."))
        };
        if (enabled.Count > 1) rows.AddRange(enabled.Select(layout => new ActionRow(layout.Name, T("Remove"), () => RowActions.ChangeAsync(() => layouts.Remove(layout.Id), refresh), T("Layout in use"))));
        rows.Add(new ChoiceRow(T("Add layout"), () => suggested.Select(layout => new ChoiceItem(layout.Name, false, () => RowActions.ChangeAsync(() => layouts.Add(layout.Id), refresh))).ToList()));
        return rows;
    }
}
