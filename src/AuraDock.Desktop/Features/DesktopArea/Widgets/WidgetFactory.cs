using System.Windows;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Domain.DesktopArea.Widgets;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.DesktopArea.Widgets;

internal sealed class WidgetFactory(WidgetServices services)
{
    public FrameworkElement Create(WidgetPlacement placement, ShellTheme theme, double innerHeight, Action<string> textChanged)
    {
        var brushes = new PopupBrushes(theme);
        return placement.Kind switch
        {
            WidgetKind.Calendar => new CalendarWidget(theme, brushes),
            WidgetKind.Machine => new MachineWidget(services.Load, brushes),
            WidgetKind.Music => new MusicWidget(services.Media, brushes),
            WidgetKind.Note => new NoteWidget(placement.Text, innerHeight, brushes, textChanged),
            _ => throw new NotSupportedException(placement.Kind.ToString())
        };
    }

    public static string GetName(WidgetKind kind) => kind switch
    {
        WidgetKind.Calendar => T("Calendar"),
        WidgetKind.Machine => T("PC usage"),
        WidgetKind.Music => T("Music"),
        _ => T("Note")
    };
}
