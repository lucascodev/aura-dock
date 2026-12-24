using AuraDock.Domain.Docking;

namespace AuraDock.UseCases.Launcher;

public interface IAppLauncher
{
    void Launch(DockEntry entry);
    void LaunchElevated(string target);
}
