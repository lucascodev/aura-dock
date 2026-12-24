namespace AuraDock.UseCases.Notifications;

public interface INotifyingApps
{
    IReadOnlyList<NotifyingApp> GetAll();
    bool IsEnabled(string id);
    void SetEnabled(string id, bool isEnabled);
}
