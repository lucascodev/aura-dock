using System.Windows;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Computer.Pointing;

namespace AuraDock.Desktop.Features.Preferences.Pointing;

internal sealed class PointerRows(IPointerColor pointer, ShellTheme theme, Window owner)
{
    private static readonly (string Text, string Color)[] Colors =
        [("Branco", ""), ("Preto", "#000000"), ("Azul", "#0A84FF"), ("Verde", "#30D158"), ("Amarelo", "#FFD60A"), ("Laranja", "#FF9F0A"), ("Rosa", "#FF375F"), ("Roxo", "#BF5AF2")];

    public PreferenceRow Create() => new ChoiceRow("Cor do ponteiro", CreateChoices, "O círculo de espera continua com a cor original.");

    private List<ChoiceItem> CreateChoices()
    {
        var current = pointer.Current;
        var isKnown = Colors.Any(option => option.Color == current);
        var items = Colors.Select(option => new ChoiceItem(option.Text, option.Color == current, () => Task.Run(() => pointer.Set(option.Color)))).ToList();
        items.Add(new ChoiceItem(isKnown ? "Outra cor" : $"Outra cor ({current})", !isKnown, () => AskAsync(current)));
        return items;
    }

    private Task AskAsync(string current)
    {
        var prompt = new TextPromptWindow("Cor do ponteiro", current, theme, "#RRGGBB") { Owner = owner };
        return prompt.ShowDialog() == true && prompt.Value.Trim().Length > 0 ? Task.Run(() => pointer.Set(prompt.Value)) : Task.CompletedTask;
    }
}
