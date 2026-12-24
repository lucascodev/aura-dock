namespace AuraDock.UseCases.Storage.Cleaning;

public interface ICleanup
{
    Task<IReadOnlyList<CleanupItem>> MeasureAsync();
    Task<CleanupResult> CleanAsync(IReadOnlyList<string> ids);
}
