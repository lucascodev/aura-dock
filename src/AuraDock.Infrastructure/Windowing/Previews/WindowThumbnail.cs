using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Windowing;
using AuraDock.Infrastructure.Native.Drawing;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Native.Windowing;
using AuraDock.UseCases.Windowing.Previews;

namespace AuraDock.Infrastructure.Windowing.Previews;

// Live copy of another window, drawn by Windows over the stage.
internal sealed class WindowThumbnail : IWindowThumbnail
{
    private const uint DestinationFlag = 0x1;
    private const uint OpacityFlag = 0x4;
    private const uint VisibleFlag = 0x8;
    private const int MinimumSourceHeight = 60;

    private readonly nint handle;

    private WindowThumbnail(nint handle) => this.handle = handle;

    public static WindowThumbnail? TryCreate(nint stage, nint window)
    {
        if (Dwmapi.DwmRegisterThumbnail(stage, window, out var handle) != 0) return null;
        // A window that is already minimized may expose only its title bar, which is not worth animating.
        if (Dwmapi.DwmQueryThumbnailSourceSize(handle, out var size) == 0 && size.Height >= MinimumSourceHeight) return new WindowThumbnail(handle);
        Dwmapi.DwmUnregisterThumbnail(handle);
        return null;
    }

    public void Place(ScreenRect bounds, double opacity)
    {
        var left = (int)Math.Round(bounds.Left);
        var top = (int)Math.Round(bounds.Top);
        var properties = new ThumbnailProperties
        {
            Flags = DestinationFlag | OpacityFlag | VisibleFlag,
            Destination = new NativeRect
            {
                Left = left,
                Top = top,
                Right = Math.Max(left + 1, (int)Math.Round(bounds.Right)),
                Bottom = Math.Max(top + 1, (int)Math.Round(bounds.Bottom))
            },
            Opacity = (byte)Math.Round(255 * Math.Clamp(opacity, 0, 1)),
            IsVisible = 1
        };
        Dwmapi.DwmUpdateThumbnailProperties(handle, ref properties);
    }

    public void Dispose() => Dwmapi.DwmUnregisterThumbnail(handle);
}
