namespace AuraDock.Desktop.Features.Preferences.Rows;

internal sealed record ChoiceItem(string Text, bool IsSelected, Func<Task> Select);
