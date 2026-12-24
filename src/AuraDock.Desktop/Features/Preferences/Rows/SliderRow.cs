namespace AuraDock.Desktop.Features.Preferences.Rows;

internal sealed record SliderRow(string Label, double Minimum, double Maximum, string Unit, Func<double?> Read, Action<double> Write, string Note = "") : PreferenceRow(Label, Note);
