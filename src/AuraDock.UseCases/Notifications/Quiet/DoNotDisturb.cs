namespace AuraDock.UseCases.Notifications.Quiet;

public sealed class DoNotDisturb(IQuietMode mode, IQuietSettingsRepository repository, TimeProvider clock) : IDisposable
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(20);
    private readonly Lock access = new();
    private QuietSettings settings = repository.Load();
    private ITimer? timer;
    private bool? known;

    // Raised from any thread.
    public event Action? Changed;

    public QuietSettings Settings => settings;
    public bool IsOn => known == true;
    public bool IsAvailable => known is not null;

    public void Start() => timer = clock.CreateTimer(_ => Update(), null, TimeSpan.Zero, Interval);

    public void TurnOn(DateTime? until = null) => Change(settings with { Until = until }, true);

    public void TurnOff() => Change(settings with { Until = null }, false);

    public void EditSchedule(Func<QuietSettings, QuietSettings> change)
    {
        // The update that follows notices if now is inside the new schedule.
        lock (access) Save(change(settings));
        Update();
    }

    public void Update()
    {
        lock (access)
        {
            var now = clock.GetLocalNow().DateTime;
            if (settings.Until is { } end && now >= end)
            {
                mode.Set(false);
                Save(settings with { Until = null });
            }
            var isInside = settings.IsInside(now.Hour);
            if (isInside != settings.WasInside)
            {
                mode.Set(isInside);
                Save(settings with { WasInside = isInside });
            }
        }
        Publish();
    }

    public void Dispose() => timer?.Dispose();

    private void Change(QuietSettings changed, bool isOn)
    {
        lock (access)
        {
            mode.Set(isOn);
            Save(changed);
        }
        Publish();
    }

    private void Save(QuietSettings changed)
    {
        settings = changed;
        repository.Save(changed);
    }

    private void Publish()
    {
        var current = mode.IsOn();
        if (current == known) return;
        known = current;
        Changed?.Invoke();
    }
}
