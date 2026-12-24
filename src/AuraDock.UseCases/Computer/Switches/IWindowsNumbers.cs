namespace AuraDock.UseCases.Computer.Switches;

public interface IWindowsNumbers
{
    int Get(WindowsNumber option);
    void Set(WindowsNumber option, int value);
}
