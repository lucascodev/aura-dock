namespace AuraDock.UseCases.AppUpdates;

public interface IReleaseSource
{
    // Null when nothing was published yet. Throws UpdateFailedException when there is no answer.
    Task<AppRelease?> GetLatestAsync();
}
