using AuraDock.UseCases.Computer.Appearance;
using AuraDock.UseCases.Wallpapers;

namespace AuraDock.Desktop.Features.Preferences.Wallpapers;

internal sealed record WallpaperServices(IWallpaperControl Current, WallpaperRotation Rotation, ILockScreen LockScreen);
