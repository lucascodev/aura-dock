using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Features.Files.Selection;

namespace AuraDock.Desktop.Features.Files.Browser;

// Files left on a place of the sidebar go to its folder.
internal sealed class PlacesDrop
{
    private readonly ListBox places;
    private readonly Func<FolderCommands> getCommands;
    private ListBoxItem? target;

    public PlacesDrop(ListBox places, Func<FolderCommands> getCommands)
    {
        this.places = places;
        this.getCommands = getCommands;
        places.AllowDrop = true;
        places.DragOver += OnDragOver;
        places.DragLeave += (_, _) => Highlight(null);
        places.Drop += OnDropped;
    }

    private void OnDragOver(object sender, DragEventArgs arguments)
    {
        var row = FindRow(arguments);
        arguments.Effects = row?.DataContext is PlaceViewModel place ? FileDrop.GetEffect(arguments, place.Place.Path) : DragDropEffects.None;
        arguments.Handled = true;
        Highlight(arguments.Effects == DragDropEffects.None ? null : row);
    }

    private void OnDropped(object sender, DragEventArgs arguments)
    {
        Highlight(null);
        arguments.Handled = true;
        if (FindRow(arguments)?.DataContext is PlaceViewModel place) FileDrop.Run(arguments, place.Place.Path, getCommands());
    }

    private ListBoxItem? FindRow(DragEventArgs arguments) =>
        arguments.OriginalSource is DependencyObject source ? ItemsControl.ContainerFromElement(places, source) as ListBoxItem : null;

    private void Highlight(ListBoxItem? row)
    {
        if (row == target) return;
        if (target is not null) DropTarget.SetIsActive(target, false);
        if (row is not null) DropTarget.SetIsActive(row, true);
        target = row;
    }
}
