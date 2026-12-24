using AuraDock.Domain.Windowing;
using AuraDock.Infrastructure.Tray.Messages;
using AuraDock.UseCases.Icons.Processing;
using AuraDock.UseCases.Tray;

namespace AuraDock.Infrastructure.Tray;

public sealed class TrayRegistry(Func<uint, IconPixels?> readIcon, Func<uint, string> getProcessName)
{
    // The identifiers Explorer gives to its own icons.
    private static readonly Guid Sound = new("7820ae73-23e3-4229-82c1-e41cb67d5b9c");
    private static readonly Guid Network = new("7820ae74-23e3-4229-82c1-e41cb67d5b9c");

    private readonly Lock access = new();
    private readonly List<TrayEntry> entries = [];

    public IReadOnlyList<TrayIcon> GetVisible()
    {
        lock (access) return entries.Where(entry => !entry.IsHidden && entry.Image is not null).Select(Describe).ToList();
    }

    public (uint Window, uint Id, uint Callback, uint Version)? FindTarget(string key)
    {
        lock (access) return entries.Find(entry => entry.Key == key) is { } entry ? (entry.Window, entry.Id, entry.Callback, entry.Version) : null;
    }

    public void SetPlace(string key, ScreenRect place)
    {
        lock (access)
        {
            if (entries.Find(entry => entry.Key == key) is { } entry) entry.Place = place;
        }
    }

    public ScreenRect? FindPlace(TrayPlaceRequest request)
    {
        lock (access) return Find(request.Window, request.Id, request.Identifier)?.Place;
    }

    // Returns whether the request was understood. The caller answers the app with it.
    public bool Apply(TrayMessage message)
    {
        lock (access)
        {
            var entry = Find(message);
            switch (message.Action)
            {
                case TrayAction.Delete:
                    return entry is not null && entries.Remove(entry);
                case TrayAction.SetVersion when entry is not null:
                    entry.Version = message.Version;
                    return true;
                // An app that started before Aura Dock may only send changes.
                case TrayAction.Add or TrayAction.Modify when entry is not null || message.HasIcon:
                    Update(entry ?? Add(message), message);
                    return true;
                default:
                    return false;
            }
        }
    }

    public bool RemoveWhere(Predicate<uint> isGone)
    {
        lock (access) return entries.RemoveAll(entry => isGone(entry.Window)) > 0;
    }

    private static TrayIcon Describe(TrayEntry entry) =>
        new(entry.Key, entry.ProcessName, entry.ToolTip, entry.Image) { IsNetworkOrSound = entry.Identifier == Sound || entry.Identifier == Network };

    private TrayEntry? Find(TrayMessage message) => Find(message.Window, message.Id, message.HasIdentifier ? message.Identifier : Guid.Empty);

    private TrayEntry? Find(uint window, uint id, Guid identifier) => entries.Find(entry =>
        identifier != Guid.Empty ? entry.Identifier == identifier : entry.Window == window && entry.Id == id);

    private TrayEntry Add(TrayMessage message)
    {
        var identifier = message.HasIdentifier ? message.Identifier : Guid.Empty;
        var entry = new TrayEntry
        {
            Key = identifier == Guid.Empty ? $"{message.Window}:{message.Id}" : identifier.ToString("N"),
            Window = message.Window,
            Id = message.Id,
            Identifier = identifier,
            ProcessName = getProcessName(message.Window)
        };
        entries.Add(entry);
        return entry;
    }

    private void Update(TrayEntry entry, TrayMessage message)
    {
        if (message.Window != 0) entry.Window = message.Window;
        if (message.HasCallback) entry.Callback = message.Callback;
        if (message.HasToolTip) entry.ToolTip = message.ToolTip;
        if (message.HasState) entry.IsHidden = message.IsHidden;
        // The icon belongs to the app, which may destroy it right after this request.
        if (message.HasIcon && message.Icon != 0) entry.Image = readIcon(message.Icon) ?? entry.Image;
    }
}
