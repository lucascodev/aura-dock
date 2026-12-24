namespace AuraDock.UseCases.Files.Browsing;

public interface IFolderWatcher : IDisposable
{
    event Action? Changed;
    void Watch(IReadOnlyList<string> folders);
}
