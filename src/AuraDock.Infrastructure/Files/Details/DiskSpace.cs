using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Files.Details;

namespace AuraDock.Infrastructure.Files.Details;

public sealed class DiskSpace : IDiskSpace
{
    // In another thread, because a folder of the network may take a while to answer. DriveInfo does not know those.
    public Task<long?> GetFreeAsync(string folder) => Task.Run(() =>
        Kernel32.GetDiskFreeSpaceExW(Path.TrimEndingDirectorySeparator(folder) + Path.DirectorySeparatorChar, out var available, out _, out _) ? available : (long?)null);
}
