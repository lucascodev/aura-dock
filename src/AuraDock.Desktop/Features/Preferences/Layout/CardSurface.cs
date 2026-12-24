using System.Windows;
using System.Windows.Controls;

namespace AuraDock.Desktop.Features.Preferences.Layout;

// The background shared by the groups of rows and by the parts of a page with their own drawing.
internal abstract class CardSurface : Border
{
    protected CardSurface()
    {
        Margin = new Thickness(0, 0, 0, 12);
        SetResourceReference(BackgroundProperty, "Card");
        SetResourceReference(CornerRadiusProperty, "CardRadius");
    }
}
