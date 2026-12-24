using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.ThemeEditing.Definitions;

internal sealed record ToggleSetting(
    string Label,
    Func<ShellTheme, bool> Get,
    Func<ShellTheme, bool, ShellTheme> Set,
    string Note = "") : SettingDefinition(Label, Note);
