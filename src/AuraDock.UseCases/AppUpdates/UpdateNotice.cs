using AuraDock.UseCases.Common.Reliability;

namespace AuraDock.UseCases.AppUpdates;

// Looks for a new version once a day, only when the person turned it on.
public sealed class UpdateNotice(UpdateSearch search, IUpdateNoticeRepository repository, IActivityLog log, TimeProvider clock) : IDisposable
{
    private static readonly TimeSpan FirstWait = TimeSpan.FromMinutes(1);
    private static readonly TimeSpan Interval = TimeSpan.FromHours(1);
    private static readonly TimeSpan SearchInterval = TimeSpan.FromDays(1);

    private readonly Lock access = new();
    private UpdateNoticeSettings settings = repository.Load();
    private ITimer? timer;

    // Raised from any thread.
    public event Action<AppRelease>? Found;

    public bool IsOn
    {
        get => settings.IsOn;
        set => Save(current => current with { IsOn = value });
    }

    public void Start() => timer = clock.CreateTimer(_ => _ = UpdateAsync(), null, FirstWait, Interval);

    public async Task UpdateAsync()
    {
        if (!IsOn || clock.GetUtcNow() - settings.LastSearch < SearchInterval) return;
        try
        {
            var release = await search.FindNewerAsync();
            Save(current => current with { LastSearch = clock.GetUtcNow() });
            // It may have been turned off while the answer was coming.
            if (release is null || !IsOn || release.Version.ToString() == settings.AnnouncedVersion) return;
            Save(current => current with { AnnouncedVersion = release.Version.ToString() });
            Found?.Invoke(release);
        }
        catch (UpdateFailedException exception)
        {
            log.Log($"Aviso de versão nova: {exception.InnerException?.Message ?? exception.Message}");
        }
    }

    public void Dispose() => timer?.Dispose();

    private void Save(Func<UpdateNoticeSettings, UpdateNoticeSettings> change)
    {
        lock (access)
        {
            settings = change(settings);
            repository.Save(settings);
        }
    }
}
