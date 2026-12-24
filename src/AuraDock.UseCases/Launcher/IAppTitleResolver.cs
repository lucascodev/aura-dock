namespace AuraDock.UseCases.Launcher;

public interface IAppTitleResolver
{
    string Resolve(string processPath);
}
