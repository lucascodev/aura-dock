using System.Runtime.InteropServices;
using System.Security;
using AuraDock.Domain.Files.Places;

namespace AuraDock.UseCases.Files.Browsing;

public sealed class BrowseFolder(IFileSystem files)
{
    // Servers and Linux distributions can take seconds to answer, so this never runs on the caller's thread.
    public Task<FolderContent> ExecuteAsync(string path, bool includeHidden) => Task.Run(() => Execute(path, includeHidden));

    public FolderContent Execute(string path, bool includeHidden)
    {
        try
        {
            var items = FileSorter.Sort(files.List(path, includeHidden), path == LocationPath.Recent ? FileSort.Used : FileSort.Name);
            return new FolderContent(items, items.Count == 0 ? GetEmptyNotice(path) : null);
        }
        catch (UnauthorizedAccessException)
        {
            return LocationPath.IsRemote(path)
                ? new FolderContent([], T("This location asks for a user name and password."), true)
                : new FolderContent([], T("You do not have permission to open this folder."));
        }
        catch (IOException)
        {
            var isRemote = LocationPath.IsRemote(path);
            return new FolderContent([], isRemote ? T("This network location could not be reached.") : T("This folder could not be opened. It may have been moved or deleted."), isRemote);
        }
        catch (Exception exception) when (exception is ExternalException or ArgumentException or NotSupportedException or SecurityException or InvalidOperationException)
        {
            return new FolderContent([], T("Windows could not list this location."));
        }
    }

    // The other places only say that they are empty.
    private static string? GetEmptyNotice(string path) => path switch
    {
        LocationPath.Network => T("No computer found on the network.\nUse Connect to server, in the network button above, or turn on network discovery in Windows."),
        LocationPath.Recent => T("No recent files"),
        _ => null
    };
}
