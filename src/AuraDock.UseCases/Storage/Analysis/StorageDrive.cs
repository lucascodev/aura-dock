namespace AuraDock.UseCases.Storage.Analysis;

public sealed record StorageDrive(string Name, long TotalBytes, long FreeBytes)
{
    public double UsedFraction => TotalBytes == 0 ? 0 : 1 - ((double)FreeBytes / TotalBytes);
}
