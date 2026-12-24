namespace AuraDock.UseCases.Terminal.Options;

public sealed class TerminalPreferences(ITerminalSettingsRepository repository)
{
    public TerminalSettings Settings { get; private set; } = repository.Load();

    // May come from another thread.
    public event Action? Changed;

    public void Edit(Func<TerminalSettings, TerminalSettings> change)
    {
        Settings = change(Settings);
        repository.Save(Settings);
        Changed?.Invoke();
    }
}
