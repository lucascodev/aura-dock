namespace AuraDock.UseCases.Notifications;

public interface IDismissedNotificationRepository
{
    IReadOnlySet<DismissedNotification> Load();
    void Save(IReadOnlySet<DismissedNotification> dismissed);
}
