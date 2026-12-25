using AuraDock.Domain.Files;
using AuraDock.Domain.Files.Places;
using AuraDock.UseCases.Files.Details;

namespace AuraDock.Desktop.Features.Files.Browser;

// The sizes of the folders that the person asked for. The date of a folder does not tell whether they still hold, because Windows updates it late.
internal sealed class FolderSizes(MeasureFolders measure)
{
    private readonly Dictionary<string, long> known = new(StringComparer.OrdinalIgnoreCase);
    private CancellationTokenSource? running;

    public bool IsMeasuring => running is not null;

    public long? Get(FileItem folder) => known.TryGetValue(folder.FullPath, out var bytes) ? bytes : null;

    // Ends early, without failing, when it is stopped.
    public async Task MeasureAsync(IReadOnlyList<FileItem> folders, Action<FileItem, long> show, Action<string> report)
    {
        Stop();
        var current = running = new CancellationTokenSource();
        var done = 0;
        report(GetProgress(done, folders.Count));
        try
        {
            await foreach (var (folder, bytes) in measure.ExecuteAsync(folders, current.Token))
            {
                report(GetProgress(++done, folders.Count));
                if (bytes is not { } size) continue;
                known[folder.FullPath] = size;
                show(folder, size);
            }
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            if (running == current) running = null;
        }
    }

    public void Stop()
    {
        running?.Cancel();
        running = null;
    }

    public void Clear() => known.Clear();

    // What changed in a folder also changes the size of the ones that have it.
    public void Forget(string changed)
    {
        foreach (var folder in known.Keys.Where(folder => LocationPath.IsInside(changed, folder)).ToList()) known.Remove(folder);
    }

    private static string GetProgress(int done, int total) => T($"Calculating the folders… {done} of {total}");
}
