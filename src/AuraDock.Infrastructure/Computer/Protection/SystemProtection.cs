using AuraDock.Infrastructure.Common.Processes;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Computer.Protection;

namespace AuraDock.Infrastructure.Computer.Protection;

public sealed class SystemProtection : ISystemProtection
{
    private const string Scanner = @"Windows Defender\MpCmdRun.exe";

    private static readonly Dictionary<ProtectionArea, uint> Providers = new()
    {
        [ProtectionArea.Firewall] = 0x1,
        [ProtectionArea.Updates] = 0x2,
        [ProtectionArea.Antivirus] = 0x4,
        [ProtectionArea.AccountControl] = 0x20
    };

    public ProtectionHealth GetHealth(ProtectionArea area) =>
        WscApi.WscGetSecurityProviderHealth(Providers[area], out var health) == 0 && health is >= 0 and <= 3 ? (ProtectionHealth)health : ProtectionHealth.Unknown;

    public async Task<QuickScanResult> ScanAsync()
    {
        var program = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), Scanner);
        if (!File.Exists(program)) throw new InvalidOperationException(T("Microsoft Defender is not installed on this PC."));
        var result = await SystemProgram.RunAsync(program, "-Scan", "-ScanType", "1") ?? throw new InvalidOperationException(T("The scan did not start."));
        return result == 0 ? QuickScanResult.Clean : QuickScanResult.NeedsAttention;
    }
}
