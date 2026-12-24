namespace AuraDock.UseCases.Theming;

public interface IConfigurationWatcher : IDisposable
{
    event Action? Changed;
}
