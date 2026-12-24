namespace AuraDock.UseCases.Computer.Developer;

public interface IDeveloperOptions
{
    // Null when this version of Windows does not have it.
    bool? Get(DeveloperOption option);
    Task SetAsync(DeveloperOption option, bool isOn);
    void OpenEnvironmentVariables();
}
