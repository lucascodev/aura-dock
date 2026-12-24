using System.Windows.Automation;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Windowing.Catalog;
using AuraDock.UseCases.Files.Progress;

namespace AuraDock.Infrastructure.Files.Progress;

// The window where Windows shows its transfers. It stays invisible while it only shows progress.
internal sealed class TransferWindow(nint handle)
{
    private const int ConcealedStyle = User32.LayeredStyle | User32.ClickThroughStyle | User32.ToolWindowStyle;
    private const byte Invisible = 0;
    private const byte Opaque = 255;
    private static readonly TimeSpan EmptyTolerance = TimeSpan.FromSeconds(2);

    private readonly Dictionary<string, AutomationElement> tiles = [];
    private readonly Dictionary<string, string> pauseTexts = [];
    private DateTime? emptySince;
    private bool isConcealed;
    private volatile bool isReleased;
    private nint lastActive = User32.GetForegroundWindow();

    public nint Handle { get; } = handle;

    public bool Exists => User32.IsWindow(Handle);

    // A hidden window stops describing what it shows, so it only becomes transparent.
    public void Conceal()
    {
        if (isConcealed || isReleased) return;
        isConcealed = true;
        User32.SetWindowLongW(Handle, User32.ExtendedStyleIndex, User32.GetWindowLongW(Handle, User32.ExtendedStyleIndex) | ConcealedStyle);
        User32.SetLayeredWindowAttributes(Handle, 0, Invisible, User32.LayerOpacityFlag);
    }

    public void Reveal()
    {
        isConcealed = false;
        User32.SetLayeredWindowAttributes(Handle, 0, Opaque, User32.LayerOpacityFlag);
        User32.SetWindowLongW(Handle, User32.ExtendedStyleIndex, User32.GetWindowLongW(Handle, User32.ExtendedStyleIndex) & ~ConcealedStyle);
    }

    // For good, even if a reading is still in progress.
    public void Release()
    {
        isReleased = true;
        Reveal();
    }

    public IReadOnlyList<RunningTransfer> Read()
    {
        // Windows creates it at once, but only shows it when the transfer takes long.
        if (!User32.IsWindowVisible(Handle)) return [];
        var found = ReadTiles();
        if (found.Count == 0 ? HasBeenEmptyForLong() : !found.All(tile => tile.IsOnlyProgress))
        {
            Ask();
            return [];
        }
        if (found.Count == 0) return [];
        emptySince = null;
        Conceal();
        KeepFocusAway();
        return found.Select(Describe).ToList();
    }

    public bool TryPress(string id, string button)
    {
        if (!tiles.TryGetValue(id, out var tile)) return false;
        var part = tile.FindFirst(TreeScope.Descendants, new PropertyCondition(AutomationElement.AutomationIdProperty, button));
        if (part?.GetCurrentPattern(InvokePattern.Pattern) is not InvokePattern pattern) return false;
        KeepFocusAway();
        // Pressing a button from outside also brings its window to the front.
        pattern.Invoke();
        KeepFocusAway();
        return true;
    }

    private void Ask()
    {
        if (!isConcealed) return;
        Reveal();
        ForegroundWindow.Activate(Handle);
    }

    private bool HasBeenEmptyForLong()
    {
        emptySince ??= DateTime.UtcNow;
        return DateTime.UtcNow - emptySince > EmptyTolerance;
    }

    // Otherwise the next key would go to a window that nobody sees, where Esc cancels the transfer.
    private void KeepFocusAway()
    {
        var active = User32.GetForegroundWindow();
        if (active != Handle) lastActive = active;
        else if (lastActive != 0) ForegroundWindow.Activate(lastActive);
    }

    private RunningTransfer Describe(TransferTile tile)
    {
        pauseTexts.TryAdd(tile.Id, tile.PauseText);
        return tile.Describe(tile.PauseText != pauseTexts[tile.Id]);
    }

    private List<TransferTile> ReadTiles()
    {
        // Everything comes in one request, because each one interrupts the program that is copying.
        var request = new CacheRequest { TreeScope = TreeScope.Element | TreeScope.Descendants };
        request.Add(AutomationElement.AutomationIdProperty);
        request.Add(AutomationElement.NameProperty);
        using var active = request.Activate();
        tiles.Clear();
        var result = new List<TransferTile>();
        foreach (AutomationElement tile in AutomationElement.FromHandle(Handle).FindAll(TreeScope.Children, new PropertyCondition(AutomationElement.ClassNameProperty, TransferParts.TileClass)))
        {
            var id = string.Join('.', tile.GetRuntimeId());
            tiles[id] = tile;
            result.Add(new TransferTile(id, [.. tile.CachedChildren.Cast<AutomationElement>().Select(part => (part.Cached.AutomationId, part.Cached.Name))]));
        }
        return result;
    }
}
