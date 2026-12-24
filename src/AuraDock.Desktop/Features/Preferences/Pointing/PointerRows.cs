using System.Windows;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Computer.Pointing;

namespace AuraDock.Desktop.Features.Preferences.Pointing;

internal sealed class PointerRows(IPointerColor pointer, ShellTheme theme, Window owner)
{
    private static readonly (string Text, string Color)[] Colors =
        [(T("White"), ""), (T("Black"), "#000000"), (T("Blue"), "#0A84FF"), (T("Green"), "#30D158"), (T("Yellow"), "#FFD60A"), (T("Orange"), "#FF9F0A"), (T("Pink"), "#FF375F"), (T("Purple"), "#BF5AF2")];

    public PreferenceRow Create() => new ChoiceRow(T("Pointer color"), CreateChoices, T("The waiting circle keeps its original color."));

    private List<ChoiceItem> CreateChoices()
    {
        var current = pointer.Current;
        var isKnown = Colors.Any(option => option.Color == current);
        var items = Colors.Select(option => new ChoiceItem(option.Text, option.Color == current, () => Task.Run(() => pointer.Set(option.Color)))).ToList();
        items.Add(new ChoiceItem(isKnown ? T("Another color") : T($"Another color ({current})"), !isKnown, () => AskAsync(current)));
        return items;
    }

    private Task AskAsync(string current)
    {
        var prompt = new TextPromptWindow(T("Pointer color"), current, theme, "#RRGGBB") { Owner = owner };
        return prompt.ShowDialog() == true && prompt.Value.Trim().Length > 0 ? Task.Run(() => pointer.Set(prompt.Value)) : Task.CompletedTask;
    }
}
