namespace AuraDock.UseCases.Storage.Analysis;

public interface IStorageAnalyzer
{
    IReadOnlyList<StorageDrive> GetDrives();
    Task<StorageScan> ScanAsync(string root, CancellationToken cancellation);
}
