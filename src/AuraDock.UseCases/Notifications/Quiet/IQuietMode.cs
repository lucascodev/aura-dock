namespace AuraDock.UseCases.Notifications.Quiet;

public interface IQuietMode
{
    // Null when this version of Windows does not answer.
    bool? IsOn();
    void Set(bool isOn);
}
