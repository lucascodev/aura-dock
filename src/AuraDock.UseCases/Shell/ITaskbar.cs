namespace AuraDock.UseCases.Shell;

public interface ITaskbar
{
    void Hide();
    void Show();
    // The hidden taskbar would still keep its strip at the bottom of the screen.
    void FreeSpace();
    void RestoreSpace();
}
