using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Windowing;

namespace AuraDock.Tests.Windowing;

// A desktop where minimizing, closing and activating take effect at once.
internal sealed class FakeWindows : IWindowCatalog, IWindowCommands
{
    private readonly List<AppWindow> open = [];

    public nint Active { get; set; }
    public IReadOnlyList<nint> Visible => open.Where(window => !window.IsMinimized).Select(window => window.Handle).ToList();
    public IReadOnlyList<nint> All => open.Select(window => window.Handle).ToList();

    public void Add(nint handle, string process, bool isMinimized = false, bool isOverlay = false, WebApp? webApp = null) =>
        open.Add(new AppWindow(handle, process, "", false, isMinimized, false, default) { IsOverlay = isOverlay, WebApp = webApp });

    public IReadOnlyList<AppWindow> GetOpenWindows() => open.ToList();

    public bool Exists(nint handle) => open.Any(window => window.Handle == handle);

    public AppWindow? GetActiveWindow() => open.FirstOrDefault(window => window.Handle == Active);

    public AppWindow Describe(nint handle) => open.First(window => window.Handle == handle);

    public void Activate(AppWindow window)
    {
        open.RemoveAll(other => other.Handle == window.Handle);
        open.Insert(0, window with { IsMinimized = false });
        Active = window.Handle;
    }

    public void Bring(AppWindow window) => Activate(window);

    public void Minimize(AppWindow window) => Replace(window with { IsMinimized = true });

    public void ToggleMaximize(AppWindow window) => Replace(window with { IsMaximized = !window.IsMaximized });

    public void SnapLeft(AppWindow window) => throw new NotSupportedException();

    public void SnapRight(AppWindow window) => throw new NotSupportedException();

    public void Close(AppWindow window) => open.RemoveAll(other => other.Handle == window.Handle);

    private void Replace(AppWindow window) => open[open.FindIndex(other => other.Handle == window.Handle)] = window;
}
