using System.ComponentModel;
using AuraDock.Infrastructure.Common.Settings;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Wallpapers;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Wallpapers;

public sealed class WallpaperControl : IWallpaperControl
{
    private const string DesktopKey = @"Control Panel\Desktop";
    private const uint SetWallpaper = 0x14;
    private const uint SaveAndAnnounce = 0x1 | 0x2;

    private static readonly Dictionary<WallpaperFit, string> Styles = new()
    {
        [WallpaperFit.Fill] = "10",
        [WallpaperFit.Fit] = "6",
        [WallpaperFit.Stretch] = "2",
        [WallpaperFit.Center] = "0",
        [WallpaperFit.Tile] = "0",
        [WallpaperFit.Span] = "22"
    };

    public string CurrentPath => Read("WallPaper");

    public WallpaperFit Fit
    {
        get
        {
            if (Read("TileWallpaper") == "1") return WallpaperFit.Tile;
            var style = Read("WallpaperStyle");
            return Styles.FirstOrDefault(entry => entry.Value == style).Key;
        }
    }

    public void Set(string path, WallpaperFit fit)
    {
        using (var key = Registry.CurrentUser.CreateSubKey(DesktopKey))
        {
            key.SetValue("WallpaperStyle", Styles[fit]);
            key.SetValue("TileWallpaper", fit == WallpaperFit.Tile ? "1" : "0");
        }
        if (!User32.SystemParametersInfoW(SetWallpaper, 0, path, SaveAndAnnounce)) throw new Win32Exception();
    }

    private static string Read(string name)
    {
        return UserRegistry.Read(DesktopKey, name)?.ToString() ?? "";
    }
}
