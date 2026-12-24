namespace AuraDock.UseCases.Computer.Programs;

public interface IStartupApps
{
    bool StartsAuraDock { get; set; }
    IReadOnlyList<StartupApp> GetAll();
    void SetEnabled(StartupApp app, bool isEnabled);
}
