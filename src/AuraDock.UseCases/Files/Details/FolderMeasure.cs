using AuraDock.Domain.Files;

namespace AuraDock.UseCases.Files.Details;

internal static class FolderMeasure
{
    // Nothing for a folder that is gone or closed to the person, which does not hide the size of the others.
    public static async Task<FolderSize?> TryMeasureAsync(this IFileTools tools, FileItem folder, CancellationToken cancellation)
    {
        try
        {
            return await tools.MeasureAsync(folder.FullPath, cancellation);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
