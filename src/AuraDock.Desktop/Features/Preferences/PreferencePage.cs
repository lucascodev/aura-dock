using System.Windows;
using AuraDock.Desktop.Features.Preferences.Rows;

namespace AuraDock.Desktop.Features.Preferences;

internal sealed record PreferencePage(string Title, string Glyph, string Color, Func<IReadOnlyList<PreferenceRow>> CreateRows)
{
    // Pages with their own interaction, such as the list of installed apps.
    public Func<FrameworkElement>? CreateView { get; init; }

    // Long lists scroll by themselves, because they only build the rows on screen.
    public bool ScrollsItself { get; init; }
}
