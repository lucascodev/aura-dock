using System.Windows.Threading;
using AuraDock.UseCases.Notifications;

namespace AuraDock.Desktop.Features.Panels.Notifications;

internal sealed class NotificationFeed
{
    private readonly NotificationInbox inbox;
    private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromSeconds(4) };
    private IReadOnlyList<AppNotification> published = [];
    private bool isReading;

    public NotificationFeed(NotificationInbox inbox)
    {
        this.inbox = inbox;
        timer.Tick += async (_, _) => await ReadAsync();
    }

    public event Action? Changed;

    public NotificationAccess Access { get; private set; } = NotificationAccess.Unknown;
    public IReadOnlyList<AppNotification> Notifications => inbox.Notifications;

    public async Task StartAsync()
    {
        Access = await inbox.RequestAccessAsync();
        if (Access == NotificationAccess.Allowed)
        {
            timer.Start();
            await ReadAsync();
        }
        Changed?.Invoke();
    }

    public void Stop() => timer.Stop();

    public async void Remove(IReadOnlyList<AppNotification> removed)
    {
        var removal = inbox.RemoveAsync(removed);
        Publish();
        await removal;
    }

    public async void Clear()
    {
        var clearing = inbox.ClearAsync();
        Publish();
        await clearing;
    }

    private async Task ReadAsync()
    {
        if (isReading) return;
        isReading = true;
        try
        {
            await inbox.ReadAsync();
            Publish();
        }
        finally
        {
            isReading = false;
        }
    }

    private void Publish()
    {
        if (published.SequenceEqual(Notifications)) return;
        published = Notifications;
        Changed?.Invoke();
    }
}
