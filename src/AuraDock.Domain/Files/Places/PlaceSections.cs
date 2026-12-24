namespace AuraDock.Domain.Files.Places;

public static class PlaceSections
{
    public static string GetTitle(PlaceKind kind) => kind switch
    {
        PlaceKind.Computer or PlaceKind.Drive or PlaceKind.RemovableDrive => "Dispositivos",
        PlaceKind.Network or PlaceKind.NetworkDrive => "Rede",
        PlaceKind.Linux => "Linux",
        _ => "Favoritos"
    };
}
