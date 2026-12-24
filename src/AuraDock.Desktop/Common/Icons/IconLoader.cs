using System.Collections.Concurrent;
using System.Windows.Threading;
using AuraDock.Domain.Theming.Icons;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Common.Icons;

internal sealed class IconLoader : IDisposable
{
    private const int PixelSize = 128;

    private readonly record struct Request(string Target, AppearanceTheme Appearance, Action<IconArtwork> Loaded);

    private readonly BlockingCollection<Request> requests = [];
    private readonly ConcurrentDictionary<(string, IconStyle, string), IconArtwork> cache = new();
    private readonly IconArtworkSource artworks;
    private readonly Dispatcher dispatcher = Dispatcher.CurrentDispatcher;

    public IconLoader(IconArtworkSource artworks)
    {
        this.artworks = artworks;
        var worker = new Thread(Work) { IsBackground = true, Name = "Icon loader" };
        // Shell icon handlers require a single-threaded apartment.
        worker.SetApartmentState(ApartmentState.STA);
        worker.Start();
    }

    public void Load(string target, AppearanceTheme appearance, Action<IconArtwork> loaded)
    {
        if (cache.TryGetValue(GetKey(target, appearance), out var known)) loaded(known);
        else requests.Add(new Request(target, appearance, loaded));
    }

    public void Dispose() => requests.CompleteAdding();

    private void Work()
    {
        foreach (var request in requests.GetConsumingEnumerable())
        {
            var key = GetKey(request.Target, request.Appearance);
            var artwork = cache.GetValueOrDefault(key) ?? artworks.Load(request.Target, request.Appearance, PixelSize);
            if (artwork is null) continue;
            cache[key] = artwork;
            dispatcher.BeginInvoke(DispatcherPriority.Background, () => request.Loaded(artwork));
        }
    }

    private static (string, IconStyle, string) GetKey(string target, AppearanceTheme appearance) =>
        (target, appearance.IconStyle, appearance.IconColor);
}
