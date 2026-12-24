using System.Windows.Media;
using AuraDock.Desktop.Features.Files.Browser;

namespace AuraDock.Desktop.Features.Files.Selection;

internal interface IFolderHost
{
    string CurrentPath { get; }
    bool AcceptsFiles { get; }
    bool IsShowingSearch { get; }
    ImageSource FolderIcon { get; }
    bool IsFavorite(string path);
    // Where a new item made from these ones goes.
    string GetFolder(IReadOnlyList<FileItemViewModel> items);
    void Visit(string path);
    void OpenItem(FileItemViewModel item);
    void Refresh();
    void ShowProgress(string? text);
}
