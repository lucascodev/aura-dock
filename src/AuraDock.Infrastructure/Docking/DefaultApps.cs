using AuraDock.Domain.Docking;

namespace AuraDock.Infrastructure.Docking;

internal static class DefaultApps
{
    public static IReadOnlyList<DockItemDefinition> All { get; } =
    [
        new() { Kind = DockEntryKind.Files, Name = "Arquivos" },
        new() { Kind = DockEntryKind.StartMenu, Name = "Apps" },
        new() { Name = "Edge", Process = "msedge", Path = @"%ProgramFiles(x86)%\Microsoft\Edge\Application\msedge.exe" },
        new() { Kind = DockEntryKind.Terminal, Name = "Terminal" },
        new() { Kind = DockEntryKind.Settings, Name = "Configurações" },
        new() { Kind = DockEntryKind.Separator },
        new() { Kind = DockEntryKind.RecycleBin, Name = "Lixeira" }
    ];
}
