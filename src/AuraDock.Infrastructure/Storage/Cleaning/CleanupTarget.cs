namespace AuraDock.Infrastructure.Storage.Cleaning;

public sealed record CleanupTarget(string Id, string Name, string Note, string Folder, TimeSpan MinimumAge, bool IsRecommended)
{
    // Folders shared by many programs are judged one by one, and any of them still in use is left whole.
    public bool ChecksEachFolder => MinimumAge > TimeSpan.Zero;
}
