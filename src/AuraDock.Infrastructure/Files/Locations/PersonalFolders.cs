using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Files.Locations;

namespace AuraDock.Infrastructure.Files.Locations;

public sealed class PersonalFolders : IPersonalFolders
{
    private const string AppearanceFile = "desktop.ini";

    private static readonly Dictionary<PersonalFolder, Guid> Identifiers = new()
    {
        [PersonalFolder.Documents] = new("FDD39AD0-238F-46AF-ADB4-6C85480369C7"),
        [PersonalFolder.Downloads] = new("374DE290-123F-4565-9164-39C4925E467B"),
        [PersonalFolder.Pictures] = new("33E28130-4E1E-4676-835A-98395C3BC3BB"),
        [PersonalFolder.Videos] = new("18989B1D-99B5-455B-841C-AB7C74E4DDFC"),
        [PersonalFolder.Music] = new("4BD8D571-6D19-48D3-BE97-422220080E43"),
        [PersonalFolder.Desktop] = new("B4BFCC3A-DB2C-424C-B029-7FE99A87C641"),
        [PersonalFolder.Captures] = new("EDC0FE71-98D8-4F4A-B920-C8DC133CB165")
    };

    public string GetPath(PersonalFolder folder)
    {
        var identifier = Identifiers[folder];
        if (KnownFolders.SHGetKnownFolderPath(ref identifier, KnownFolders.WithoutChecking, 0, out var text) != 0)
        {
            Marshal.FreeCoTaskMem(text);
            return "";
        }
        var path = Marshal.PtrToStringUni(text) ?? "";
        Marshal.FreeCoTaskMem(text);
        return path;
    }

    public void SetPath(PersonalFolder folder, string path)
    {
        var identifier = Identifiers[folder];
        Marshal.ThrowExceptionForHR(KnownFolders.SHSetKnownFolderPath(ref identifier, 0, 0, path));
    }

    public IReadOnlyList<string> GetContent(string path) => !Directory.Exists(path) ? [] : new DirectoryInfo(path)
        .EnumerateFileSystemInfos("*", new EnumerationOptions { IgnoreInaccessible = true, AttributesToSkip = FileAttributes.ReparsePoint })
        .Where(item => !item.Name.Equals(AppearanceFile, StringComparison.OrdinalIgnoreCase))
        .Select(item => item.FullName)
        .ToList();
}
