namespace AuraDock.UseCases.Terminal.Options;

public interface ITerminalSettingsRepository
{
    TerminalSettings Load();
    void Save(TerminalSettings settings);
}
