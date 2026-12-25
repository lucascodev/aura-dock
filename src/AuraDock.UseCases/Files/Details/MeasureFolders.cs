using System.Runtime.CompilerServices;
using AuraDock.Domain.Files;

namespace AuraDock.UseCases.Files.Details;

public sealed class MeasureFolders(IFileTools tools)
{
    // One at a time, because several would only compete for the disk. Without bytes when a folder could not be read.
    public async IAsyncEnumerable<(FileItem Folder, long? Bytes)> ExecuteAsync(IEnumerable<FileItem> folders, [EnumeratorCancellation] CancellationToken cancellation)
    {
        foreach (var folder in folders)
        {
            var size = await tools.TryMeasureAsync(folder, cancellation);
            cancellation.ThrowIfCancellationRequested();
            yield return (folder, size?.Bytes);
        }
    }
}
