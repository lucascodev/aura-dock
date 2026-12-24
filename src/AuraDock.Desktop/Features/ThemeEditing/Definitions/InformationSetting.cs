using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.ThemeEditing.Definitions;

// Shows what the other settings add up to, and follows them.
internal sealed record InformationSetting(
    string Label,
    Func<ShellTheme, IReadOnlyList<(string Name, string Value)>> Get,
    string Note = "") : SettingDefinition(Label, Note);
