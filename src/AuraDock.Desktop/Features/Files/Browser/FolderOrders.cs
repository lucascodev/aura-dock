using AuraDock.Domain.Files.Places;
using AuraDock.UseCases.Files.Browsing;

namespace AuraDock.Desktop.Features.Files.Browser;

// The recent files have an order of their own, because the one of the folders would hide which was used last.
internal sealed class FolderOrders
{
    private FolderOrder recent = new(FileSort.Used, false);
    private FolderOrder folders = new(FileSort.Name, false);

    public FolderOrder Get(string path) => path == LocationPath.Recent ? recent : folders;

    public void Set(string path, FolderOrder order)
    {
        if (path == LocationPath.Recent) recent = order;
        else SetFolders(order);
    }

    public void SetFolders(FolderOrder order) => folders = order;
}
