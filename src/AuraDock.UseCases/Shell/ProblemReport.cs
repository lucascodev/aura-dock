using AuraDock.UseCases.Computer.Machine;

namespace AuraDock.UseCases.Shell;

// What helps to find a problem, and nothing that identifies the person: no name of the computer, of the account or of a folder.
public static class ProblemReport
{
    public static string Create(string version, string runtime, string screen, MachineInformation machine) => string.Join(Environment.NewLine,
    [
        $"Aura Dock: {version}",
        $"Windows: {machine.WindowsName}, {machine.WindowsVersion}",
        $".NET: {runtime}",
        T($"Display: {screen}"),
        T($"Processor: {machine.Processor}"),
        T($"Graphics: {string.Join(", ", machine.Graphics)}")
    ]);
}
