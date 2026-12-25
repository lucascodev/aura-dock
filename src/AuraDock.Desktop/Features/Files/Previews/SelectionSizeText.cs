using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Files.Details;

namespace AuraDock.Desktop.Features.Files.Previews;

internal static class SelectionSizeText
{
    public static string Format(SelectionSize size)
    {
        var total = T($"{FileSizeFormatter.Format(size.Bytes)} ({size.Files:N0} files, {size.Folders:N0} folders)");
        return size.Unread == 0 ? total : $"{total}\n{T($"Could not be read: {size.Unread:N0}")}";
    }
}
