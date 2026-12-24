namespace AuraDock.UseCases.Notifications;

public interface INotificationSource
{
    Task<NotificationAccess> RequestAccessAsync();
    Task<IReadOnlyList<AppNotification>> GetAsync();
    Task RemoveAsync(IReadOnlyList<AppNotification> notifications);
    Task ClearAsync(IReadOnlyList<AppNotification> notifications);
}
