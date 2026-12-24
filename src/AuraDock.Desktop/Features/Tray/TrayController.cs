using System.Windows.Threading;
using AuraDock.Domain.Theming.TopBar;
using AuraDock.UseCases.Tray;

namespace AuraDock.Desktop.Features.Tray;

internal sealed class TrayController : IDisposable
{
    private readonly ITrayIcons icons;
    // Some apps animate their icon, so changes are grouped before redrawing.
    private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromMilliseconds(150) };
    private TrayStrip? strip;
    private TopBarTheme theme = new();

    public TrayController(ITrayIcons icons)
    {
        this.icons = icons;
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            Render();
        };
        icons.Changed += () => timer.Dispatcher.BeginInvoke(timer.Start);
    }

    public event Action<string>? HideRequested;

    public void Start(TrayStrip target)
    {
        strip = target;
        strip.Clicked += (icon, click) => icons.Click(icon.Key, click);
        strip.HideRequested += icon => HideRequested?.Invoke(icon.ProcessName);
        icons.Start();
    }

    public void Apply(TopBarTheme newTheme)
    {
        theme = newTheme;
        Render();
    }

    public void Dispose()
    {
        timer.Stop();
        icons.Dispose();
    }

    private void Render() => strip?.Show(theme.ShowTray
        ? icons.GetAll().Where(icon => !theme.HiddenTrayApps.Contains(icon.ProcessName, StringComparer.OrdinalIgnoreCase)).ToList()
        : []);
}
