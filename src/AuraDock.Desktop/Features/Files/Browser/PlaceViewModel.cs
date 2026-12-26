using System.Windows.Media;
using AuraDock.Desktop.Features.Files.Tags;
using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Files.Tags;

namespace AuraDock.Desktop.Features.Files.Browser;

internal sealed class PlaceViewModel(Place place)
{
    public Place Place { get; } = place;
    public string Name => Place.Name;
    public string Section => PlaceSections.GetTitle(Place.Kind);

    // The other places have an icon, in the color of the folders.
    public Brush? TagBrush => TagLocation.Find(Place.Path) is { } tag ? TagPalette.GetBrush(tag) : null;

    public string Glyph => Place.Kind switch
    {
        PlaceKind.Recent => "\uE823",
        PlaceKind.Home => "\uE80F",
        PlaceKind.Desktop => "\uE7F4",
        PlaceKind.Documents => "\uE8A5",
        PlaceKind.Downloads => "\uE896",
        PlaceKind.Pictures => "\uEB9F",
        PlaceKind.Music => "\uE8D6",
        PlaceKind.Videos => "\uE8B2",
        PlaceKind.Cloud => "\uE753",
        PlaceKind.Computer => "\uE977",
        PlaceKind.Drive => "\uEDA2",
        PlaceKind.RemovableDrive => "\uE88E",
        PlaceKind.Network => "\uE968",
        PlaceKind.NetworkDrive => "\uE8CE",
        PlaceKind.Linux => "\uE756",
        PlaceKind.Tag => "",
        _ => "\uE8B7"
    };
}
