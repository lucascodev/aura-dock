using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using AuraDock.Domain.Theming.Panels;

namespace AuraDock.Desktop.Common.Animations;

internal static class PopupAnimator
{
    private const double StartScale = 0.88;
    private const double SlideDistance = 24;

    public static void Play(FrameworkElement element, MenuTheme theme, bool opensUpward)
    {
        if (theme.Entrance == PopupEntrance.None || theme.EntranceDurationMs == 0) return;

        element.BeginAnimation(UIElement.OpacityProperty, Animate(0, 1, theme));
        element.RenderTransformOrigin = new Point(0.5, opensUpward ? 1 : 0);

        if (theme.Entrance == PopupEntrance.Grow)
        {
            var scale = new ScaleTransform();
            element.RenderTransform = scale;
            scale.BeginAnimation(ScaleTransform.ScaleXProperty, Animate(StartScale, 1, theme));
            scale.BeginAnimation(ScaleTransform.ScaleYProperty, Animate(StartScale, 1, theme));
        }
        else if (theme.Entrance == PopupEntrance.Slide)
        {
            var translate = new TranslateTransform();
            element.RenderTransform = translate;
            translate.BeginAnimation(TranslateTransform.YProperty, Animate(opensUpward ? SlideDistance : -SlideDistance, 0, theme));
        }
    }

    private static DoubleAnimation Animate(double from, double to, MenuTheme theme) =>
        new(from, to, TimeSpan.FromMilliseconds(theme.EntranceDurationMs))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
            FillBehavior = FillBehavior.Stop
        };
}
