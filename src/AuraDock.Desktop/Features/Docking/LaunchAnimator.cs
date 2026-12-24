using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using AuraDock.Domain.Theming.Docking;
using AuraDock.Domain.Theming.Windowing;

namespace AuraDock.Desktop.Features.Docking;

internal static class LaunchAnimator
{
    private const double PulseScale = 1.22;

    public static void Play(UIElement element, AnimationTheme theme, DockPosition position)
    {
        element.RenderTransformOrigin = new Point(0.5, 0.5);
        switch (theme.Launch)
        {
            case LaunchAnimation.Bounce:
                var isVertical = position == DockPosition.Bottom;
                var height = position == DockPosition.Left ? theme.BounceHeight : -theme.BounceHeight;
                var translate = new TranslateTransform();
                element.RenderTransform = translate;
                translate.BeginAnimation(isVertical ? TranslateTransform.YProperty : TranslateTransform.XProperty, RoundTrip(0, height, theme));
                break;
            case LaunchAnimation.Pulse:
                var scale = new ScaleTransform();
                element.RenderTransform = scale;
                scale.BeginAnimation(ScaleTransform.ScaleXProperty, RoundTrip(1, PulseScale, theme));
                scale.BeginAnimation(ScaleTransform.ScaleYProperty, RoundTrip(1, PulseScale, theme));
                break;
            case LaunchAnimation.Spin:
                var rotate = new RotateTransform();
                element.RenderTransform = rotate;
                rotate.BeginAnimation(RotateTransform.AngleProperty, new DoubleAnimation(0, 360, TimeSpan.FromMilliseconds(theme.RepetitionDurationMs))
                {
                    RepeatBehavior = new RepeatBehavior(theme.Repetitions),
                    FillBehavior = FillBehavior.Stop
                });
                break;
        }
    }

    private static DoubleAnimation RoundTrip(double from, double to, AnimationTheme theme) =>
        new(from, to, TimeSpan.FromMilliseconds(theme.RepetitionDurationMs / 2.0))
        {
            AutoReverse = true,
            RepeatBehavior = new RepeatBehavior(theme.Repetitions),
            EasingFunction = new QuadraticEase(),
            FillBehavior = FillBehavior.Stop
        };
}
