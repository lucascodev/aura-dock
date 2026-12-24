namespace AuraDock.UseCases.Launcher;

public interface IInstalledApps
{
    IReadOnlyList<InstalledApp> GetAll();
    string GetProcessName(InstalledApp app);
}
