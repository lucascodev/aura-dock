using AuraDock.UseCases.Terminal.Sessions;

namespace AuraDock.UseCases.Terminal.Shells;

public interface IShellLauncher
{
    IReadOnlyList<TerminalProfile> FindInstalled();
    ITerminalConnection Create(TerminalProfile profile, string folder, int columns, int rows, bool usesIntegration);
}
