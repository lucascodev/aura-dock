using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.ThemeEditing.Definitions;

internal sealed record ColorSetting(
    string Label,
    Func<ShellTheme, string> Get,
    Func<ShellTheme, string, ShellTheme> Set,
    bool AllowsAutomatic = false,
    string Note = "") : SettingDefinition(Label, Note);
