using System.IO;
using System.Windows.Controls;
using AuraDock.Desktop.Features.Files.Previews;
using AuraDock.Domain.Files.Places;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Files.Details;

namespace AuraDock.Desktop.Features.Files.Browser;

// What the bottom of the window tells about the selection and the disk.
internal sealed class FolderFooter(TextBlock selection, TextBlock space, IDiskSpace disk)
{
    private readonly DelayedRead reading = new();
    private string? shownRoot;

    // The size of a folder is not known without reading all of it, which the information does when the person asks.
    public void ShowSelection(IReadOnlyList<FileItemViewModel> items)
    {
        var count = items.Count == 1 ? T("1 selected") : T($"{items.Count} selected");
        selection.Text = items.Count == 0 ? "" : items.Any(item => item.Bytes is null) ? count : $"{count}, {FileSizeFormatter.Format(items.Sum(item => item.Bytes ?? 0))}";
    }

    public void ShowSpace(string folder)
    {
        reading.Cancel();
        var root = LocationPath.AcceptsFiles(folder) ? Path.GetPathRoot(folder) : null;
        // The number of another disk would be wrong while this one does not answer.
        if (root != shownRoot) space.Text = "";
        shownRoot = root;
        if (root is not null) reading.Start(cancelled => ReadSpaceAsync(folder, cancelled));
    }

    public void Close() => reading.Cancel();

    private async Task ReadSpaceAsync(string folder, CancellationToken cancelled)
    {
        var free = await disk.GetFreeAsync(folder);
        cancelled.ThrowIfCancellationRequested();
        space.Text = free is { } bytes ? T($"{FileSizeFormatter.Format(bytes)} free") : "";
    }
}
