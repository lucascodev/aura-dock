namespace AuraDock.Desktop.Composition;

internal sealed class SingleInstance : IDisposable
{
    private const string InstanceName = @"Local\AuraDock.Instance";
    private const string QuitName = @"Local\AuraDock.Quit";

    private readonly Mutex mutex;
    private readonly EventWaitHandle quitSignal;
    private readonly RegisteredWaitHandle registration;
    private readonly bool ownsMutex;

    public SingleInstance(Action onQuitRequested)
    {
        mutex = new Mutex(true, InstanceName, out ownsMutex);
        quitSignal = new EventWaitHandle(false, EventResetMode.AutoReset, QuitName);
        IsFirst = ownsMutex;
        registration = ThreadPool.RegisterWaitForSingleObject(
            IsFirst ? quitSignal : new ManualResetEvent(false), (_, _) => onQuitRequested(), null, Timeout.Infinite, true);
    }

    public bool IsFirst { get; }

    public static void RequestQuit()
    {
        if (!EventWaitHandle.TryOpenExisting(QuitName, out var signal)) return;
        using (signal) signal.Set();
    }

    public void Dispose()
    {
        registration.Unregister(null);
        quitSignal.Dispose();
        if (ownsMutex) mutex.ReleaseMutex();
        mutex.Dispose();
    }
}
