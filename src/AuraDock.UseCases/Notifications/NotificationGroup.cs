namespace AuraDock.UseCases.Notifications;

public sealed record NotificationGroup(string AppName, string AppTarget, IReadOnlyList<AppNotification> Notifications)
{
    public static IReadOnlyList<NotificationGroup> Create(IEnumerable<AppNotification> notifications) => notifications
        .OrderByDescending(notification => notification.ReceivedAt)
        .GroupBy(notification => notification.AppName)
        .Select(group => new NotificationGroup(group.Key, group.First().AppTarget, group.ToList()))
        .ToList();
}
