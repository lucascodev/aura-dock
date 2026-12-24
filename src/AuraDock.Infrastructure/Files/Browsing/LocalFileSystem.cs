using System.Diagnostics;
using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Files;
using AuraDock.Infrastructure.Common.Processes;
using AuraDock.Infrastructure.Files.Transfer;
using AuraDock.Infrastructure.Launcher;
using AuraDock.UseCases.Common.Text;
using AuraDock.UseCases.Files.Browsing;

namespace AuraDock.Infrastructure.Files.Browsing;

public sealed class LocalFileSystem(DriveCatalog drives, NetworkNeighborhood network, LinuxDistributionCatalog linux, LaunchFocus focus) : IFileSystem
{
    public string HomePath { get; } = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    public IReadOnlyList<string> DesktopPaths { get; } =
    [
        Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
        Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory)
    ];

    public IReadOnlyList<Place> GetPlaces(IReadOnlyList<string> favorites)
    {
        Place[] personal =
        [
            new(T("Home"), HomePath, PlaceKind.Home),
            new(T("Desktop", "folder"), Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), PlaceKind.Desktop),
            new(T("Documents"), Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), PlaceKind.Documents),
            new("Downloads", Path.Combine(HomePath, "Downloads"), PlaceKind.Downloads),
            new(T("Pictures"), Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), PlaceKind.Pictures),
            new(T("Music", "folder"), Environment.GetFolderPath(Environment.SpecialFolder.MyMusic), PlaceKind.Music),
            new(T("Videos"), Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), PlaceKind.Videos),
            new("OneDrive", Environment.GetEnvironmentVariable("OneDrive") ?? "", PlaceKind.Cloud)
        ];
        var pinned = favorites.Select(path => new Place(LocationPath.GetName(path), path, PlaceKind.Favorite));
        var devices = drives.GetPlaces();
        return
        [
            .. personal.Concat(pinned).Where(IsAvailable),
            new Place(LocationPath.GetName(LocationPath.Computer), LocationPath.Computer, PlaceKind.Computer),
            .. devices.Where(place => place.Kind != PlaceKind.NetworkDrive),
            new Place(LocationPath.GetName(LocationPath.Network), LocationPath.Network, PlaceKind.Network),
            .. devices.Where(place => place.Kind == PlaceKind.NetworkDrive),
            .. linux.GetPlaces()
        ];
    }

    public IReadOnlyList<FileItem> List(string path, bool includeHidden)
    {
        if (path == LocationPath.Computer) return [.. drives.GetItems(), .. linux.GetItems()];
        if (path == LocationPath.Network) return [.. network.FindComputers(), .. drives.GetNetworkItems()];
        if (LocationPath.Same(path, LocationPath.Linux)) return linux.GetItems();
        if (LocationPath.IsServer(path)) return network.GetShares(path);
        try
        {
            return new DirectoryInfo(path).EnumerateFileSystemInfos("*", GetOptions(includeHidden, false)).Select(ToItem).ToList();
        }
        catch (IOException exception) when (LocationPath.IsRemote(path) && NetworkNeighborhood.IsSignInError(exception))
        {
            throw new UnauthorizedAccessException(exception.Message, exception);
        }
    }

    public IEnumerable<FileItem> Search(string path, string text, bool includeHidden)
    {
        if (!LocationPath.AcceptsFiles(path)) return List(path, includeHidden).Where(item => TextMatch.Contains(item.Name, text));
        return new DirectoryInfo(path)
            .EnumerateFileSystemInfos("*", GetOptions(includeHidden, true))
            .Where(info => TextMatch.Contains(info.Name, text))
            .Select(ToItem);
    }

    public string ResolveFolder(string address)
    {
        var path = LocationPath.Normalize(Environment.ExpandEnvironmentVariables(address));
        if (File.Exists(path)) return Path.GetDirectoryName(path)!;
        if (!LocationPath.AcceptsFiles(path) || path.StartsWith(@"\\", StringComparison.Ordinal) || Directory.Exists(path)) return path;
        throw new IOException(T($"\"{path}\" was not found. Check the path."));
    }

    public void CreateFolder(string parent, string baseName) => Directory.CreateDirectory(AvailablePath.Find(parent, baseName, ""));

    public void CreateTextFile(string parent, string baseName) => File.WriteAllText(AvailablePath.Find(parent, baseName, ".txt"), "");

    public void CreateShortcut(string target, string folder)
    {
        dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell")!)!;
        var shortcut = shell.CreateShortcut(AvailablePath.Find(folder, T($"{Path.GetFileNameWithoutExtension(target)} - Shortcut"), ".lnk"));
        shortcut.TargetPath = target;
        shortcut.WorkingDirectory = Path.GetDirectoryName(target) ?? "";
        shortcut.Save();
    }

    public void Rename(string path, string name)
    {
        if (name.Length == 0 || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) throw new IOException(T("The name cannot be empty or contain \\ / : * ? \" < > |"));
        var target = Path.Combine(Path.GetDirectoryName(path)!, name);
        if (target == path) return;
        var changesOnlyCase = target.Equals(path, StringComparison.OrdinalIgnoreCase);
        if (!changesOnlyCase && Path.Exists(target)) throw new IOException(T("There is already an item with this name in this folder."));
        if (Directory.Exists(path)) Directory.Move(path, target);
        else File.Move(path, target);
    }

    public void Open(string path)
    {
        focus.Begin();
        Process.Start(new ProcessStartInfo(path) { UseShellExecute = true, WorkingDirectory = Path.GetDirectoryName(path) ?? "" })?.Dispose();
    }

    public void ShowInExplorer(string path)
    {
        var arguments = path switch
        {
            LocationPath.Computer => "shell:MyComputerFolder",
            LocationPath.Network => "shell:NetworkPlacesFolder",
            _ => File.Exists(path) ? $"/select,\"{path}\"" : $"\"{path}\""
        };
        Process.Start(new ProcessStartInfo(SystemProgram.Explorer, arguments) { UseShellExecute = true })?.Dispose();
    }

    // Checking a folder on a server that is off would hold the whole sidebar back.
    private static bool IsAvailable(Place place) => place.Path.StartsWith(@"\\", StringComparison.Ordinal) || LocationPath.IsVirtual(place.Path) || Directory.Exists(place.Path);


    private static EnumerationOptions GetOptions(bool includeHidden, bool isRecursive) => new()
    {
        IgnoreInaccessible = isRecursive,
        RecurseSubdirectories = isRecursive,
        AttributesToSkip = (includeHidden ? FileAttributes.System : FileAttributes.Hidden | FileAttributes.System) | (isRecursive ? FileAttributes.ReparsePoint : 0)
    };

    private static FileItem ToItem(FileSystemInfo info) => new(
        info.Name,
        info.FullName,
        info is DirectoryInfo,
        info is FileInfo { Exists: true } file ? file.Length : 0,
        info.LastWriteTime);
}
