using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.ThemeEditing.Definitions;

internal sealed record RangeSetting(
    string Label,
    double Minimum,
    double Maximum,
    double Step,
    string Unit,
    Func<ShellTheme, double> Get,
    Func<ShellTheme, double, ShellTheme> Set,
    string Note = "") : SettingDefinition(Label, Note);
