namespace AuraDock.Desktop.Features.Preferences.Rows;

// A null value means that this computer does not have the feature, and the row is hidden.
internal sealed record SwitchRow(string Label, Func<Task<bool?>> Read, Func<bool, Task> Write, string Note = "") : PreferenceRow(Label, Note)
{
    public static SwitchRow Create(string label, Func<bool> read, Action<bool> write, string note = "") => new(
        label,
        () => Task.Run(() => (bool?)read()),
        value => Task.Run(() => write(value)),
        note);
}
