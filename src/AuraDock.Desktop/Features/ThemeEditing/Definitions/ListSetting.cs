using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.ThemeEditing.Definitions;

internal sealed record ListSetting(
    string Label,
    Func<ShellTheme, IReadOnlyList<string>> Get,
    Func<ShellTheme, IReadOnlyList<string>, ShellTheme> Set,
    string EmptyText,
    string Note = "") : SettingDefinition(Label, Note);
