using System.Collections.Concurrent;
using AuraDock.UseCases.Terminal.Commands;
using AuraDock.UseCases.Terminal.Emulation;
using AuraDock.UseCases.Terminal.Shells;

namespace AuraDock.UseCases.Terminal.Sessions;

// One open tab. Everything here runs in the thread of the interface, except what the connection announces.
public sealed class TerminalSession : IDisposable
{
    private const int MaximumCharactersPerTurn = 200_000;
    private static readonly TimeSpan IntegrationTime = TimeSpan.FromSeconds(4);

    private readonly IShellLauncher launcher;
    private readonly TimeProvider clock;
    private readonly ConcurrentQueue<string> received = new();
    private ITerminalConnection? connection;
    private DateTime startedAt;
    private int? exitCode;
    private bool usesIntegration = true;

    public TerminalSession(TerminalProfile profile, string folder, int columns, int rows, IShellLauncher launcher, TimeProvider clock)
    {
        this.launcher = launcher;
        this.clock = clock;
        Profile = profile;
        Title = profile.Name;
        Columns = columns;
        Rows = rows;
        Emulator = new TerminalEmulator(columns, rows);
        Tracker = new CommandTracker(Emulator, clock) { Folder = folder };
        Emulator.Replied += Send;
        Emulator.TitleChanged += title => Title = title;
        Emulator.FolderChanged += path =>
        {
            if (FolderAddress.IsTrusted(path)) Tracker.Folder = NormalizeFolder(path);
        };
        Emulator.ShellMarked += Tracker.OnMark;
    }

    public TerminalProfile Profile { get; }
    public TerminalEmulator Emulator { get; }
    public CommandTracker Tracker { get; }
    public string Title { get; private set; }
    public int Columns { get; private set; }
    public int Rows { get; private set; }
    public bool HasEnded { get; private set; }

    // Something arrived and Process should be called. Comes from another thread.
    public event Action? Awaiting;
    public event Action<int>? Ended;

    public void Start()
    {
        exitCode = null;
        startedAt = Now;
        var current = launcher.Create(Profile, Tracker.Folder, Columns, Rows, usesIntegration);
        connection = current;
        current.Received += text =>
        {
            received.Enqueue(text);
            Awaiting?.Invoke();
        };
        current.Exited += code =>
        {
            if (current != connection) return;
            exitCode = code;
            Awaiting?.Invoke();
        };
        current.Start();
    }

    // Returns true when there is more to process, so a long output does not freeze the window.
    public bool Process()
    {
        var count = 0;
        while (count < MaximumCharactersPerTurn && received.TryDequeue(out var text))
        {
            Emulator.Write(text);
            count += text.Length;
        }
        if (!received.IsEmpty) return true;
        if (exitCode is { } code && !HasEnded) End(code);
        return false;
    }

    public void Send(string text)
    {
        if (!HasEnded) connection?.Send(text);
    }

    public void Resize(int columns, int rows)
    {
        if (columns == Columns && rows == Rows) return;
        Columns = columns;
        Rows = rows;
        Emulator.Resize(columns, rows);
        if (!HasEnded) connection?.Resize(columns, rows);
    }

    public void Dispose()
    {
        var closing = connection;
        connection = null;
        closing?.Dispose();
    }

    // Git Bash writes the folders of Windows with the bars of Linux.
    private static string NormalizeFolder(string path) => path.Length > 1 && path[1] == ':' ? path.Replace('/', '\\') : path;

    private DateTime Now => clock.GetUtcNow().UtcDateTime;

    private void End(int code)
    {
        // A shell with an unusual setup may refuse our preparation, and then it opens without the extras.
        if (code != 0 && usesIntegration && Now - startedAt < IntegrationTime)
        {
            usesIntegration = false;
            connection?.Dispose();
            Emulator.Write("\x1bc");
            Start();
            return;
        }
        HasEnded = true;
        Ended?.Invoke(code);
    }
}
