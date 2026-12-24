namespace AuraDock.UseCases.Notifications;

// Windows may refuse to remove another app's notification, so dismissed ones are also hidden here.
public sealed class NotificationInbox(INotificationSource source, IDismissedNotificationRepository repository)
{
    private readonly HashSet<DismissedNotification> dismissed = [.. repository.Load()];

    public IReadOnlyList<AppNotification> Notifications { get; private set; } = [];

    public Task<NotificationAccess> RequestAccessAsync() => source.RequestAccessAsync();

    public async Task ReadAsync()
    {
        var current = await source.GetAsync();
        Notifications = current.Where(notification => !dismissed.Contains(DismissedNotification.From(notification))).ToList();

        // An empty answer can be a failed read, which must not bring dismissed notifications back later.
        if (current.Count == 0) return;
        var existing = current.Select(DismissedNotification.From).ToHashSet();
        if (dismissed.RemoveWhere(notification => !existing.Contains(notification)) > 0) repository.Save(dismissed);
    }

    public Task RemoveAsync(IReadOnlyList<AppNotification> notifications)
    {
        Dismiss(notifications);
        return source.RemoveAsync(notifications);
    }

    public Task ClearAsync()
    {
        var all = Notifications;
        Dismiss(all);
        return source.ClearAsync(all);
    }

    private void Dismiss(IReadOnlyList<AppNotification> notifications)
    {
        var removed = notifications.Select(DismissedNotification.From).ToHashSet();
        dismissed.UnionWith(removed);
        Notifications = Notifications.Where(notification => !removed.Contains(DismissedNotification.From(notification))).ToList();
        repository.Save(dismissed);
    }
}
