namespace AuraDock.UseCases.Notifications.Quiet;

public interface IQuietSettingsRepository
{
    QuietSettings Load();
    void Save(QuietSettings settings);
}
