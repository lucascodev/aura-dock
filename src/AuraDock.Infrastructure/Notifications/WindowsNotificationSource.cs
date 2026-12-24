using System.Runtime.InteropServices;
using AuraDock.UseCases.Notifications;
using Windows.UI.Notifications.Management;
using Windows.UI.Notifications;

namespace AuraDock.Infrastructure.Notifications;

public sealed class WindowsNotificationSource(Action<string> log) : INotificationSource
{
    private const int NotFound = unchecked((int)0x80070490);
    private const string AppsFolder = @"shell:AppsFolder\";

    public async Task<NotificationAccess> RequestAccessAsync()
    {
        try
        {
            var status = await UserNotificationListener.Current.RequestAccessAsync();
            return status == UserNotificationListenerAccessStatus.Allowed ? NotificationAccess.Allowed : NotificationAccess.Denied;
        }
        catch (Exception exception) when (IsPlatformFailure(exception))
        {
            return NotificationAccess.Unavailable;
        }
    }

    public async Task<IReadOnlyList<AppNotification>> GetAsync()
    {
        try
        {
            var notifications = await UserNotificationListener.Current.GetNotificationsAsync(NotificationKinds.Toast);
            return notifications.Select(Convert).OfType<AppNotification>().ToList();
        }
        catch (Exception exception) when (IsPlatformFailure(exception))
        {
            return [];
        }
    }

    public Task RemoveAsync(IReadOnlyList<AppNotification> notifications) => Task.Run(() => RemoveEach(notifications));

    // Each route works for a different kind of app, so all of them are tried.
    public Task ClearAsync(IReadOnlyList<AppNotification> notifications) => Task.Run(() =>
    {
        Try("clear all", UserNotificationListener.Current.ClearNotifications);
        RemoveEach(notifications);
        foreach (var app in notifications.Where(notification => notification.AppTarget.Length > 0).DistinctBy(notification => notification.AppTarget))
        {
            Try($"clear the history of {app.AppName}", () => ToastNotificationManager.History.Clear(app.AppTarget[AppsFolder.Length..]));
        }
    });

    private void RemoveEach(IReadOnlyList<AppNotification> notifications)
    {
        foreach (var notification in notifications)
        {
            Try($"remove from {notification.AppName}", () => UserNotificationListener.Current.RemoveNotification(notification.Id));
        }
    }

    private static AppNotification? Convert(UserNotification notification)
    {
        try
        {
            var texts = notification.Notification.Visual.GetBinding(KnownNotificationBindings.ToastGeneric)?.GetTextElements();
            if (texts is null || texts.Count == 0) return null;
            var (name, id) = ReadApp(notification);
            return new AppNotification(
                notification.Id,
                name,
                id.Length > 0 ? AppsFolder + id : "",
                texts[0].Text,
                string.Join(Environment.NewLine, texts.Skip(1).Select(text => text.Text)),
                notification.CreationTime.LocalDateTime);
        }
        catch (Exception exception) when (IsPlatformFailure(exception))
        {
            return null;
        }
    }

    // Some desktop apps publish notifications without readable app information.
    private static (string Name, string Id) ReadApp(UserNotification notification)
    {
        try
        {
            return (notification.AppInfo.DisplayInfo.DisplayName, notification.AppInfo.AppUserModelId);
        }
        catch (Exception exception) when (IsPlatformFailure(exception) || exception is NullReferenceException)
        {
            return (T("Others"), "");
        }
    }

    private void Try(string operation, Action action)
    {
        try
        {
            action();
        }
        // It had already left, which is what was wanted.
        catch (Exception exception) when (exception.HResult == NotFound)
        {
        }
        catch (Exception exception) when (IsPlatformFailure(exception))
        {
            log($"Notifications, failed to {operation}: 0x{exception.HResult:X8} {exception.Message}");
        }
    }

    private static bool IsPlatformFailure(Exception exception) =>
        exception is COMException or UnauthorizedAccessException or InvalidOperationException or TypeLoadException or ArgumentException or NotImplementedException;
}
