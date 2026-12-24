using System.Windows.Threading;
using AuraDock.Domain.Focus;

namespace AuraDock.Desktop.Features.Panels.Focus;

internal sealed class FocusSession
{
    private readonly FocusTimer timer = new();
    private readonly DispatcherTimer clock = new() { Interval = TimeSpan.FromSeconds(1) };

    public FocusSession() => clock.Tick += (_, _) => OnTick();

    public event Action? Changed;
    public event Action? Completed;

    public bool IsRunning => timer.IsRunning;

    public TimeSpan Remaining => timer.GetRemaining(DateTime.Now);

    public int Minutes => timer.Minutes;

    public void Adjust(int steps)
    {
        timer.Adjust(steps);
        Changed?.Invoke();
    }

    public void Toggle()
    {
        if (timer.IsRunning)
        {
            timer.Stop();
            clock.Stop();
        }
        else
        {
            timer.Start(DateTime.Now);
            clock.Start();
        }
        Changed?.Invoke();
    }

    private void OnTick()
    {
        if (timer.TryComplete(DateTime.Now))
        {
            clock.Stop();
            Completed?.Invoke();
        }
        Changed?.Invoke();
    }
}
