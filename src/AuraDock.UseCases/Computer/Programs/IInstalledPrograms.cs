namespace AuraDock.UseCases.Computer.Programs;

public interface IInstalledPrograms
{
    Task<IReadOnlyList<InstalledProgram>> GetAllAsync();
    Task UninstallAsync(InstalledProgram program);
}
