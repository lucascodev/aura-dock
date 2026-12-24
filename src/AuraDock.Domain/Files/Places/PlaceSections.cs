namespace AuraDock.Domain.Files.Places;

public static class PlaceSections
{
    public static string GetTitle(PlaceKind kind) => kind switch
    {
        PlaceKind.Computer or PlaceKind.Drive or PlaceKind.RemovableDrive => T("Devices"),
        PlaceKind.Network or PlaceKind.NetworkDrive => T("Network"),
        PlaceKind.Linux => "Linux",
        PlaceKind.Tag => T("Tags"),
        _ => T("Favorites")
    };
}
