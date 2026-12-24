using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Files;

namespace AuraDock.UseCases.Files.Browsing;

public interface IFileSystem
{
    string HomePath { get; }
    IReadOnlyList<string> DesktopPaths { get; }
    IReadOnlyList<Place> GetPlaces(IReadOnlyList<string> favorites);
    IReadOnlyList<FileItem> List(string path, bool includeHidden);
    IEnumerable<FileItem> Search(string path, string text, bool includeHidden);
    string ResolveFolder(string address);
    void CreateFolder(string parent, string baseName);
    void CreateTextFile(string parent, string baseName);
    void CreateShortcut(string target, string folder);
    void Rename(string path, string name);
    void Open(string path);
    void ShowInExplorer(string path);
}
