using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Shell;

public sealed record ShellSnapshot(
    string ActiveAppTitle,
    bool IsFullscreen,
    AppWindow? ActiveWindow,
    IReadOnlyList<AppWindow> OpenWindows,
    IReadOnlySet<string> OpenProcesses);
