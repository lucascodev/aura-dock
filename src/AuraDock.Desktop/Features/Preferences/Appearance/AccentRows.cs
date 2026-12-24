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
        (T("Blue"), "#0A84FF"), (T("Purple"), "#BF5AF2"), (T("Pink"), "#FF375F"), (T("Red"), "#E5484D"),
        (T("Orange"), "#FF9F0A"), (T("Yellow"), "#E0B400"), (T("Green"), "#30A14E"), (T("Graphite"), "#7A7A80")
    ];

    public PreferenceRow Create() => new ChoiceRow(T("Windows accent color"), CreateChoices, T("Buttons, selections and links of the Windows apps. Some only change after reopening."));

    private List<ChoiceItem> CreateChoices()
    {
        var followsWallpaper = accent.FollowsWallpaper;
        var current = accent.Current;
        var choices = Colors.Prepend((T("Same as Aura Dock"), theme.Appearance.AccentColor.ToUpperInvariant())).ToList();
        var isKnown = choices.Any(option => option.Item2 == current);
        // Two options may have the same color, and only the first one is marked.
        var selected = followsWallpaper ? -1 : choices.FindIndex(option => option.Item2 == current);

        var items = new List<ChoiceItem> { new(T("From the wallpaper"), followsWallpaper, () => Task.Run(() => accent.FollowsWallpaper = true)) };
        items.AddRange(choices.Select((option, index) => new ChoiceItem(option.Item1, index == selected, () => Task.Run(() => accent.Set(option.Item2)))));
        items.Add(new ChoiceItem(isKnown || followsWallpaper || current.Length == 0 ? T("Another color") : T($"Another color ({current})"), !isKnown && !followsWallpaper && current.Length > 0, () => ChooseOtherAsync(current)));
        return items;
    }

    private Task ChooseOtherAsync(string current)
    {
        var prompt = new TextPromptWindow(T("Accent color"), current, theme, "#RRGGBB") { Owner = owner };
        return prompt.ShowDialog() == true ? Task.Run(() => accent.Set(prompt.Value)) : Task.CompletedTask;
    }
}
