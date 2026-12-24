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
        new HeadingRow("Tela de bloqueio"),
        new LiveRows("Imagem da tela de bloqueio", ReadAsync)
    ];

    private async Task<IReadOnlyList<PreferenceRow>> ReadAsync(Action refresh)
    {
        var picture = await Task.Run(lockScreen.GetPicture);
        return
        [
            new ActionRow("Escolher imagem", "Escolher", () => ChooseAsync(refresh), picture.Length > 0 ? $"Agora: {Path.GetFileName(picture)}" : "Agora: escolhida pelo Windows"),
            new ActionRow("Usar o papel de parede atual", "Usar", () => SetAsync(wallpaper.CurrentPath, refresh))
        ];
    }

    private async Task ChooseAsync(Action refresh)
    {
        if (FilePicker.ChooseImage(owner, "Imagem da tela de bloqueio") is { } picture) await SetAsync(picture, refresh);
    }

    private async Task SetAsync(string path, Action refresh)
    {
        if (!File.Exists(path)) throw new InvalidOperationException("O papel de parede atual não é uma imagem que possa ser usada.");
        await lockScreen.SetPictureAsync(path);
        refresh();
    }
}
