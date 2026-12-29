using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Domain.Windowing;

namespace AuraDock.Desktop.Features.Windowing.Motion;

// Stays ready off screen, because creating a full size window at animation time would flash.
internal sealed class ThumbnailStage : Window
{
    private const int OffScreen = -32000;
    private int corner = OffScreen;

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
        this.WhenScaleChanges(() => Fit(PrimaryScreen.Scale));
    }

    public nint Handle { get; }
    public GenieView Genie { get; } = new();

    public void Fit(double scale)
    {
        Width = PrimaryScreen.Width;
        Height = PrimaryScreen.Height;
        var (pixelWidth, pixelHeight) = (Width * scale, Height * scale);
        Genie.Fit(pixelWidth, pixelHeight);
        if (Handle != 0) WindowPlatform.Surfaces.Place(Handle, new ScreenRect(corner, corner, pixelWidth, pixelHeight));
    }

    public void Enter() => MoveTo(0);

    public void Leave() => MoveTo(OffScreen);

    private void MoveTo(int newCorner)
    {
        corner = newCorner;
        WindowPlatform.Surfaces.MoveTo(Handle, corner, corner);
    }
}
