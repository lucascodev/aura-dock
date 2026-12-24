using AuraDock.Domain.Launcher;

namespace AuraDock.UseCases.Launcher;

public interface ILauncherStateRepository
{
    LauncherState Load();
    void Save(LauncherState state);
}
