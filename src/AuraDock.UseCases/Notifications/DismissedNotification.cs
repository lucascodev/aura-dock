namespace AuraDock.UseCases.Notifications;

// Windows can reuse an id after a restart, so the arrival time is part of the identity.
public sealed record DismissedNotification(uint Id, DateTime ReceivedAt)
{
    public static DismissedNotification From(AppNotification notification) => new(notification.Id, notification.ReceivedAt);
}
