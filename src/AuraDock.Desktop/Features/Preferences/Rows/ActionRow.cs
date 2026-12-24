namespace AuraDock.Desktop.Features.Preferences.Rows;

internal sealed record ActionRow(string Label, string ButtonText, Func<Task> Execute, string Note = "") : PreferenceRow(Label, Note)
{
    public static ActionRow Open(string label, Action open, string note = "") => new(label, "Abrir", () =>
    {
        open();
        return Task.CompletedTask;
    }, note);
}
