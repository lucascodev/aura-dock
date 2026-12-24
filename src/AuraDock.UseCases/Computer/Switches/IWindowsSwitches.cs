namespace AuraDock.UseCases.Computer.Switches;

public interface IWindowsSwitches
{
    bool Get(WindowsSwitch option);
    void Set(WindowsSwitch option, bool isOn);
}
