using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Common.Json;
using AuraDock.UseCases.Notifications;

namespace AuraDock.Infrastructure.Notifications;

public sealed class JsonDismissedNotificationRepository(ConfigurationFolder folder) : IDismissedNotificationRepository
{
    private readonly JsonStore store = new(folder, folder.DismissedNotificationsFile);

    public IReadOnlySet<DismissedNotification> Load() => store.Read<HashSet<DismissedNotification>>() ?? [];

    public void Save(IReadOnlySet<DismissedNotification> dismissed) => store.Write(dismissed);
}
