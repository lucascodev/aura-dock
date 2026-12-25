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
    // These return the path, because the name changes when it is taken.
    string CreateFolder(string parent, string baseName);
    string CreateTextFile(string parent, string baseName);
    string CreateImage(string parent, string baseName, byte[] png);
    string CreateFromTemplate(string template, string parent);
    string CreateShortcut(string target, string folder);
    void Open(string path);
    void ShowInExplorer(string path);
}
