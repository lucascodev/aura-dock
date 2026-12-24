using System.Security.Principal;
using AuraDock.Infrastructure.Common.Configuration;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Computer.Accounts;

public sealed class AccountPhoto(ConfigurationFolder folder)
{
    private const string WindowsKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\AccountPicture\Users\";
    private static readonly string[] Sizes = ["Image448", "Image240", "Image192", "Image96"];

    public bool HasOwn => File.Exists(folder.AccountPhotoFile);

    public string Find()
    {
        if (HasOwn) return folder.AccountPhotoFile;
        using var identity = WindowsIdentity.GetCurrent();
        using var key = Registry.LocalMachine.OpenSubKey(WindowsKey + identity.User?.Value);
        return Sizes.Select(size => key?.GetValue(size) as string).FirstOrDefault(File.Exists) ?? "";
    }

    public void Set(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(folder.AccountPhotoFile)!);
        File.Copy(path, folder.AccountPhotoFile, true);
    }

    public void Remove() => File.Delete(folder.AccountPhotoFile);
}
