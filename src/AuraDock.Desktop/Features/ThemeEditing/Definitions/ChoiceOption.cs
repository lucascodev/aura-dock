using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.ThemeEditing.Definitions;

internal sealed record ChoiceOption(string Text, Func<ShellTheme, bool> IsSelected, Func<ShellTheme, ShellTheme> Select);
