namespace AuraDock.UseCases.Computer.Protection;

public interface ISystemProtection
{
    ProtectionHealth GetHealth(ProtectionArea area);
    // Takes a few minutes.
    Task<QuickScanResult> ScanAsync();
}
