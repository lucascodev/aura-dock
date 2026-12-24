using System.IO;
using System.Windows.Threading;

namespace AuraDock.Desktop.Features.Files.Previews;

// Going through a list with the arrows does not read every file on the way.
internal sealed class DelayedRead
{
    private static readonly TimeSpan Delay = TimeSpan.FromMilliseconds(150);

    private readonly DispatcherTimer timer = new() { Interval = Delay };
    private CancellationTokenSource cancellation = new();
    private Func<CancellationToken, Task>? next;

    public DelayedRead() => timer.Tick += OnTick;

    public CancellationToken Cancellation => cancellation.Token;

    public void Start(Func<CancellationToken, Task> read)
    {
        next = read;
        timer.Stop();
        timer.Start();
    }

    // Nothing that is still being read will be shown.
    public void Cancel()
    {
        timer.Stop();
        next = null;
        cancellation.Cancel();
        cancellation = new CancellationTokenSource();
    }

    private async void OnTick(object? sender, EventArgs arguments)
    {
        timer.Stop();
        if (next is not { } read) return;
        next = null;
        try
        {
            await read(cancellation.Token);
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or NotSupportedException or ArgumentException)
        {
            // What the list already knew stays on the screen when the item cannot be read.
        }
    }
}
