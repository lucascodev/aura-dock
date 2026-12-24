namespace AuraDock.Desktop.Features.ThemeEditing.Definitions;

internal sealed record SettingsSection(string Title, string Glyph, IReadOnlyList<SettingDefinition> Settings);
