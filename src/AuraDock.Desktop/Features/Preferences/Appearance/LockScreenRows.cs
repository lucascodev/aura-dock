using System.IO;
using System.Windows;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Appearance;
using AuraDock.UseCases.Wallpapers;

namespace AuraDock.Desktop.Features.Preferences.Appearance;

internal sealed class LockScreenRows(ILockScreen lockScreen, IWallpaperControl wallpaper, Window owner)
{
    public IReadOnlyList<PreferenceRow> Create() =>
    [
        new HeadingRow(T("Lock screen")),
        new LiveRows(T("Lock screen picture"), ReadAsync)
    ];

    private async Task<IReadOnlyList<PreferenceRow>> ReadAsync(Action refresh)
    {
        var picture = await Task.Run(lockScreen.GetPicture);
        return
        [
            new ActionRow(T("Choose picture"), T("Choose"), () => ChooseAsync(refresh), picture.Length > 0 ? T($"Now: {Path.GetFileName(picture)}") : T("Now: chosen by Windows")),
            new ActionRow(T("Use the current wallpaper"), T("Use"), () => SetAsync(wallpaper.CurrentPath, refresh))
        ];
    }

    private async Task ChooseAsync(Action refresh)
    {
        if (FilePicker.ChooseImage(owner, T("Lock screen picture")) is { } picture) await SetAsync(picture, refresh);
    }

    private async Task SetAsync(string path, Action refresh)
    {
        if (!File.Exists(path)) throw new InvalidOperationException(T("The current wallpaper is not a picture that can be used."));
        await lockScreen.SetPictureAsync(path);
        refresh();
    }
}
