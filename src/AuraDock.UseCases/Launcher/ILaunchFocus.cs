namespace AuraDock.UseCases.Launcher;

// Brings forward the window of an app that was just opened.
public interface ILaunchFocus
{
    void Begin();
    void Check();
}
