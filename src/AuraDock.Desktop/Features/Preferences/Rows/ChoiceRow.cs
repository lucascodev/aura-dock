namespace AuraDock.Desktop.Features.Preferences.Rows;

internal sealed record ChoiceRow(string Label, Func<IReadOnlyList<ChoiceItem>> Read, string Note = "") : PreferenceRow(Label, Note);
