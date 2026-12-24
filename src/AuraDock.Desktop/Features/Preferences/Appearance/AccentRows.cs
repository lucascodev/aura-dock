using System.Windows;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Computer.Appearance;

namespace AuraDock.Desktop.Features.Preferences.Appearance;

internal sealed class AccentRows(IAccentColor accent, ShellTheme theme, Window owner)
{
    private static readonly (string Text, string Color)[] Colors =
    [
        ("Azul", "#0A84FF"), ("Roxo", "#BF5AF2"), ("Rosa", "#FF375F"), ("Vermelho", "#E5484D"),
        ("Laranja", "#FF9F0A"), ("Amarelo", "#E0B400"), ("Verde", "#30A14E"), ("Grafite", "#7A7A80")
    ];

    public PreferenceRow Create() => new ChoiceRow("Cor de destaque do Windows", CreateChoices, "Botões, seleções e links dos apps do Windows. Alguns só mudam ao reabrir.");

    private List<ChoiceItem> CreateChoices()
    {
        var followsWallpaper = accent.FollowsWallpaper;
        var current = accent.Current;
        var choices = Colors.Prepend(("Igual ao Aura Dock", theme.Appearance.AccentColor.ToUpperInvariant())).ToList();
        var isKnown = choices.Any(option => option.Item2 == current);
        // Two options may have the same color, and only the first one is marked.
        var selected = followsWallpaper ? -1 : choices.FindIndex(option => option.Item2 == current);

        var items = new List<ChoiceItem> { new("Do papel de parede", followsWallpaper, () => Task.Run(() => accent.FollowsWallpaper = true)) };
        items.AddRange(choices.Select((option, index) => new ChoiceItem(option.Item1, index == selected, () => Task.Run(() => accent.Set(option.Item2)))));
        items.Add(new ChoiceItem(isKnown || followsWallpaper || current.Length == 0 ? "Outra cor" : $"Outra cor ({current})", !isKnown && !followsWallpaper && current.Length > 0, () => ChooseOtherAsync(current)));
        return items;
    }

    private Task ChooseOtherAsync(string current)
    {
        var prompt = new TextPromptWindow("Cor de destaque", current, theme, "#RRGGBB") { Owner = owner };
        return prompt.ShowDialog() == true ? Task.Run(() => accent.Set(prompt.Value)) : Task.CompletedTask;
    }
}
