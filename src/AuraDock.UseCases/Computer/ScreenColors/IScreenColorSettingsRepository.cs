namespace AuraDock.UseCases.Computer.ScreenColors;

public interface IScreenColorSettingsRepository
{
    ScreenColorSettings Load();
    void Save(ScreenColorSettings settings);
}
