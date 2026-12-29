using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using AuraDock.Desktop.Common.Windowing;

namespace AuraDock.Desktop.Features.Windowing.Motion;

// Stays ready off screen, because creating a full size window at animation time would flash.
internal sealed class ThumbnailStage : Window
{
    private const int OffScreen = -32000;

    public ThumbnailStage(double scale)
    {
        Title = "Aura Dock";
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        Background = Brushes.Transparent;
        ShowInTaskbar = false;
        ShowActivated = false;
        IsHitTestVisible = false;
        Left = OffScreen;
        Top = OffScreen;
        Content = Genie;
        Fit(scale);
        Handle = new WindowInteropHelper(this).EnsureHandle();
        if (HwndSource.FromHwnd(Handle)?.CompositionTarget is { } target) target.BackgroundColor = Colors.Transparent;
        WindowPlatform.Surfaces.DisableActivation(Handle);
        WindowPlatform.Surfaces.MakeTransparent(Handle);
    }

    public nint Handle { get; }
    public GenieView Genie { get; } = new();

    public void Fit(double scale)
    {
        Width = SystemParameters.PrimaryScreenWidth;
        Height = SystemParameters.PrimaryScreenHeight;
        Genie.Fit(Width * scale, Height * scale);
    }

    public void Enter() => WindowPlatform.Surfaces.MoveTo(Handle, 0, 0);

    public void Leave() => WindowPlatform.Surfaces.MoveTo(Handle, OffScreen, OffScreen);
}
