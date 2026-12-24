using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Common.Settings;
using AuraDock.UseCases.Computer.Appearance;
using Microsoft.Win32;
using Windows.Storage;
using Windows.System.UserProfile;

namespace AuraDock.Infrastructure.Computer.Appearance;

public sealed class LockScreenPicture : ILockScreen
{
    private const string ContentKey = @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager";

    public string GetPicture()
    {
        try
        {
            return LockScreen.OriginalImageFile is { IsFile: true } picture ? picture.LocalPath : "";
        }
        catch (Exception exception) when (exception is COMException or IOException)
        {
            return "";
        }
    }

    public async Task SetPictureAsync(string path)
    {
        // Otherwise the picture of the day comes back.
        UserRegistry.Write(ContentKey, "RotatingLockScreenEnabled", 0);
        await LockScreen.SetImageFileAsync(await StorageFile.GetFileFromPathAsync(path));
    }
}
