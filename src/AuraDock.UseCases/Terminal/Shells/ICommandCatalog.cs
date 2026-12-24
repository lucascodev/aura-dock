namespace AuraDock.UseCases.Terminal.Shells;

public interface ICommandCatalog
{
    // Programs that can be called by name in Windows.
    IReadOnlySet<string> GetPrograms();
}
