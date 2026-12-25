using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Common.Icons;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Files.Trash;

namespace AuraDock.Desktop.Features.Files.Trash;

public partial class TrashView : UserControl
{
    private readonly ITrash trash;
    private readonly System.Windows.Media.ImageSource fileIcon = TrashArtwork.Create(true);
    private string folderColor;

    internal TrashView(ITrash trash, ShellTheme theme)
    {
        this.trash = trash;
        folderColor = theme.Files.FolderColor;
        InitializeComponent();
        RestoreButton.Click += (_, _) => RestoreSelected();
        EmptyButton.Click += (_, _) => EmptyTrash();
        ItemsList.SelectionChanged += (_, _) => UpdateButtons();
        Render();
    }

    internal void Apply(ShellTheme theme)
    {
        folderColor = theme.Files.FolderColor;
        Render();
    }

    public void Render()
    {
        var folderIcon = FolderArtwork.Create(folderColor);
        var items = trash.GetItems();
        ItemsList.ItemsSource = items.Select(item => new TrashRow(item, item.IsFolder ? folderIcon : fileIcon)).ToList();
        EmptyMessage.Visibility = items.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        var summary = trash.GetSummary();
        Summary.Text = summary.IsEmpty ? "" : $"{(items.Count == 1 ? T("1 item") : T($"{items.Count} items"))}, {FileSizeFormatter.Format(summary.Bytes)}";
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        RestoreButton.IsEnabled = ItemsList.SelectedItems.Count > 0;
        EmptyButton.IsEnabled = ItemsList.Items.Count > 0;
    }

    private void RestoreSelected()
    {
        foreach (var row in ItemsList.SelectedItems.Cast<TrashRow>().ToList()) trash.Restore(row.Item);
        Render();
    }

    private void EmptyTrash()
    {
        var question = T("Delete every item in the Trash forever? This cannot be undone.");
        if (!Confirmation.Ask(Window.GetWindow(this), question, T("Trash"), true)) return;
        trash.Empty();
        Render();
    }
}
