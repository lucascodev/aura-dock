using System.Windows.Media;
using AuraDock.UseCases.Files.Trash;

namespace AuraDock.Desktop.Features.Files.Trash;

internal sealed record TrashRow(TrashItem Item, ImageSource? Icon)
{
    public string Name => Item.Name;
    public string OriginalFolder => Item.OriginalFolder;
    public string DeletedAt => Item.DeletedAt;
    public string Size => Item.Size;
}
