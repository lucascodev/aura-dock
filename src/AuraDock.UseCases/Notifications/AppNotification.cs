namespace AuraDock.UseCases.Notifications;

public sealed record AppNotification(uint Id, string AppName, string AppTarget, string Title, string Body, DateTime ReceivedAt);
