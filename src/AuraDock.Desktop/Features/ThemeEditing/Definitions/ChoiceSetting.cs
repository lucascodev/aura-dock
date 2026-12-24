using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.ThemeEditing.Definitions;

internal sealed record ChoiceSetting(string Label, IReadOnlyList<ChoiceOption> Options, string Note = "") : SettingDefinition(Label, Note)
{
    public static ChoiceSetting Create<T>(
        string label,
        Func<ShellTheme, T> get,
        Func<ShellTheme, T, ShellTheme> set,
        IReadOnlyList<(string Text, T Value)> options,
        string note = "") where T : notnull =>
        new(label, options.Select(option => new ChoiceOption(option.Text, theme => get(theme).Equals(option.Value), theme => set(theme, option.Value))).ToList(), note);
}
