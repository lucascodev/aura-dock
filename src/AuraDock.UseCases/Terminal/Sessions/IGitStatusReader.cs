namespace AuraDock.UseCases.Terminal.Sessions;

public interface IGitStatusReader
{
    Task<GitStatus?> ReadAsync(string folder, string distribution);
}
