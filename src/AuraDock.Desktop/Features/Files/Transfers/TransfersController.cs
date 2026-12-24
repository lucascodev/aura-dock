using System.Windows.Threading;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Files.Progress;

namespace AuraDock.Desktop.Features.Files.Transfers;

internal sealed class TransfersController : IDisposable
{
    private readonly ITransferMonitor monitor;
    // Only runs while there is a transfer.
    private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromMilliseconds(500) };
    private ShellTheme theme = new();
    private TransfersWindow? window;
    private bool isReading;
    private bool isDismissed;

    public TransfersController(ITransferMonitor monitor)
    {
        this.monitor = monitor;
        timer.Tick += async (_, _) => await UpdateAsync();
        monitor.Started += () =>
        {
            isDismissed = false;
            timer.Start();
        };
    }

    public void Apply(ShellTheme newTheme)
    {
        theme = newTheme;
        if (theme.Files.ShowTransfers)
        {
            monitor.Start();
            return;
        }
        monitor.Stop();
        Finish();
    }

    public void Dispose()
    {
        monitor.Stop();
        Finish();
    }

    private async Task UpdateAsync()
    {
        // A program that does not answer would pile up readings.
        if (isReading) return;
        isReading = true;
        var reading = await Task.Run(monitor.Read);
        isReading = false;
        if (!timer.IsEnabled) return;
        if (reading.IsOver) Finish();
        else Show(reading.Transfers);
    }

    private void Show(IReadOnlyList<RunningTransfer> transfers)
    {
        if (transfers.Count == 0) CloseWindow();
        else if (!isDismissed) GetWindow().Show(transfers);
    }

    private TransfersWindow GetWindow()
    {
        if (window is not null) return window;
        window = new TransfersWindow(theme);
        window.PauseRequested += id => _ = PressAsync(() => monitor.TogglePause(id));
        window.CancelRequested += id => _ = PressAsync(() => monitor.Cancel(id));
        window.Closed += (_, _) =>
        {
            // Closed by the person: the transfers continue, and the window comes back with the next one.
            if (window is not null) isDismissed = true;
            window = null;
        };
        window.Show();
        return window;
    }

    private async Task PressAsync(Action press)
    {
        await Task.Run(press);
        await UpdateAsync();
    }

    private void Finish()
    {
        timer.Stop();
        CloseWindow();
    }

    private void CloseWindow()
    {
        var closing = window;
        window = null;
        closing?.Close();
    }
}
