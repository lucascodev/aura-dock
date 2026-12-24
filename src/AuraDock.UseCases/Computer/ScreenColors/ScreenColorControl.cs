namespace AuraDock.UseCases.Computer.ScreenColors;

public sealed class ScreenColorControl(IScreenColorEffect effect, IScreenColorSettingsRepository repository, TimeProvider clock) : IDisposable
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);
    private readonly Lock access = new();
    private ScreenColorSettings settings = repository.Load();
    private (ColorFilter Filter, int Warmth) applied;
    private ITimer? timer;

    public ScreenColorSettings Settings => settings;
    public bool IsNight => settings.IsNight(clock.GetLocalNow().Hour);

    public void Start() => timer = clock.CreateTimer(_ => Update(), null, TimeSpan.Zero, Interval);

    public void Edit(Func<ScreenColorSettings, ScreenColorSettings> change)
    {
        lock (access)
        {
            settings = change(settings);
            repository.Save(settings);
        }
        if (!Update()) throw new InvalidOperationException(T("The colors of the screen could not be changed."));
    }

    // A refused change is only tried again when something else changes.
    public bool Update()
    {
        lock (access)
        {
            var wanted = (settings.Filter, settings.IsNight(clock.GetLocalNow().Hour) ? settings.Warmth : 0);
            if (wanted == applied) return true;
            applied = wanted;
            return effect.Apply(ColorMatrix.Create(wanted.Filter, wanted.Item2));
        }
    }

    public void Dispose() => timer?.Dispose();
}
