namespace AuraDock.Domain.Files.Drives;

// What can be done to a whole drive, besides opening it.
public sealed record DriveOptions(bool CanRename, bool CanFormat, bool CanEject)
{
    public static DriveOptions None { get; } = new(false, false, false);

    public bool HasAny => CanRename || CanFormat || CanEject;

    // The drive of Windows is never offered for formatting.
    public static DriveOptions For(DriveKind kind, bool hasWindows) => kind switch
    {
        DriveKind.Fixed => new(true, !hasWindows, false),
        DriveKind.Removable => new(true, !hasWindows, true),
        DriveKind.Disc => new(false, false, true),
        _ => None
    };
}
