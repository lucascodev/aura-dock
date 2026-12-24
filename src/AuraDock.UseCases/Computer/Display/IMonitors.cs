namespace AuraDock.UseCases.Computer.Display;

public interface IMonitors
{
    IReadOnlyList<DisplayMonitor> GetAll();
    void Arrange(IReadOnlyList<DisplayMonitor> monitors);
    void SetHdr(string device, bool isOn);
    // Null when Windows does not tell the scale.
    DisplayScale? GetScale(string device);
    void SetScale(string device, int percent);
}
