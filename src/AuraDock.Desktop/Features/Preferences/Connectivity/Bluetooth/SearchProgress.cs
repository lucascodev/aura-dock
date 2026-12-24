using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace AuraDock.Desktop.Features.Preferences.Connectivity.Bluetooth;

internal sealed class SearchProgress : Border
{
    private readonly ScaleTransform scale = new(0, 1);

    public SearchProgress()
    {
        var fill = new Border { RenderTransform = scale, CornerRadius = new CornerRadius(1.5) };
        fill.SetResourceReference(BackgroundProperty, "Accent");
        Child = fill;
        Height = 3;
        CornerRadius = new CornerRadius(1.5);
        Margin = new Thickness(2, 0, 2, 10);
        ClipToBounds = true;
        Visibility = Visibility.Collapsed;
        SetResourceReference(BackgroundProperty, "Fill");
    }

    public void Start(TimeSpan duration)
    {
        Visibility = Visibility.Visible;
        scale.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(0, 1, duration));
    }

    public void Stop()
    {
        Visibility = Visibility.Collapsed;
        scale.BeginAnimation(ScaleTransform.ScaleXProperty, null);
    }
}
