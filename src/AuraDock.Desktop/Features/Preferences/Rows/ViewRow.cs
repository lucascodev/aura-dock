using System.Windows;

namespace AuraDock.Desktop.Features.Preferences.Rows;

// For parts of a page with their own interaction.
internal sealed record ViewRow(string Label, Func<FrameworkElement> Create, string Note = "") : PreferenceRow(Label, Note);
