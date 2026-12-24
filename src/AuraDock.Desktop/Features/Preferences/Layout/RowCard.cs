using System.Windows.Controls;

namespace AuraDock.Desktop.Features.Preferences.Layout;

internal sealed class RowCard : CardSurface
{
    private readonly RowsPanel rows = new();

    public RowCard()
    {
        Child = rows;
    }

    public UIElementCollection Children => rows.Children;
}
