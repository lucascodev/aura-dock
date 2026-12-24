using System.Security.Cryptography;
using AuraDock.UseCases.AppUpdates;

namespace AuraDock.Infrastructure.AppUpdates;

public sealed class UpdateDownload(HttpClient client, string folder)
{
    private const int BufferSize = 81920;
    private const string FileName = "AuraDock-setup.exe";
    private static readonly TimeSpan Timeout = TimeSpan.FromMinutes(15);

    // The file comes open, so that nothing can change it between the check and the use.
    public async Task<FileStream> GetAsync(ReleaseFile file)
    {
        if (!file.IsTrusted) throw new UpdateFailedException(T("The file of the new version did not come from the expected address."));
        using var limit = new CancellationTokenSource(Timeout);
        try
        {
            var path = PrepareFile();
            await SaveAsync(file, path, limit.Token).ConfigureAwait(false);
            return await OpenCheckedAsync(file, path, limit.Token).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is HttpRequestException or OperationCanceledException or IOException or UnauthorizedAccessException)
        {
            throw new UpdateFailedException(T("The new version could not be downloaded. Check the internet and try again."), exception);
        }
    }

    // What was left by the previous update goes away here, because the installer was still open when this app closed.
    private string PrepareFile()
    {
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
        Directory.CreateDirectory(folder);
        return Path.Combine(folder, FileName);
    }

    private async Task SaveAsync(ReleaseFile file, string path, CancellationToken limit)
    {
        using var response = await client.GetAsync(file.Address, HttpCompletionOption.ResponseHeadersRead, limit).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        await using var source = await response.Content.ReadAsStreamAsync(limit).ConfigureAwait(false);
        await using var target = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        var buffer = new byte[BufferSize];
        while (await source.ReadAsync(buffer, limit).ConfigureAwait(false) is var count and > 0)
        {
            // An answer without an end would fill the disk.
            if (target.Length + count > file.Size) throw new IOException("The file is bigger than announced.");
            await target.WriteAsync(buffer.AsMemory(0, count), limit).ConfigureAwait(false);
        }
    }

    private static async Task<FileStream> OpenCheckedAsync(ReleaseFile file, string path, CancellationToken limit)
    {
        var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        try
        {
            var hash = Convert.ToHexString(await SHA256.HashDataAsync(stream, limit).ConfigureAwait(false));
            if (hash.Equals(file.Sha256, StringComparison.OrdinalIgnoreCase)) return stream;
        }
        catch
        {
            await stream.DisposeAsync().ConfigureAwait(false);
            throw;
        }
        await stream.DisposeAsync().ConfigureAwait(false);
        File.Delete(path);
        throw new UpdateFailedException(T("The downloaded file does not match the published one and was deleted. Try again."));
    }
}
