namespace AuraDock.Desktop.Features.Preferences.Rows;

// Rows that depend on the state of the computer. They are read when the page opens and again when one of them asks for it.
internal sealed record LiveRows(string Label, Func<Action, Task<IReadOnlyList<PreferenceRow>>> Read, string Note = "", string Waiting = "Carregando…") : PreferenceRow(Label, Note);
