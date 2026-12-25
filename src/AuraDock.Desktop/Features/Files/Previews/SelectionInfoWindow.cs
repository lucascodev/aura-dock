using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Domain.Files;
using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Files.Details;

namespace AuraDock.Desktop.Features.Files.Previews;

// How much several items take together, and which of them take the most.
internal sealed class SelectionInfoWindow : GlassWindow
{
    private readonly CancellationTokenSource cancellation = new();
    private readonly TextBlock size = new() { Text = T("Calculating…"), TextWrapping = TextWrapping.Wrap };
    private readonly InformationRows body;

    public SelectionInfoWindow(IReadOnlyList<FileItem> items, ImageSource icon, IFileTools tools, ShellTheme theme) : base(T("Information"), theme, false)
    {
        Width = 420;
        SizeToContent = SizeToContent.Height;
        body = new InformationRows(icon, T($"{items.Count} items"));
        var folders = items.Count(item => item.IsFolder);
        if (folders > 0) body.Add(T("Folders"), $"{folders:N0}");
        if (folders < items.Count) body.Add(T("Files"), $"{items.Count - folders:N0}");
        body.Add(T("Size"), size);
        body.Add(T("Location"), GetLocation(items));
        SetBody(body);

        Loaded += async (_, _) => await MeasureAsync(items, tools);
        Closed += (_, _) => cancellation.Cancel();
    }

    private async Task MeasureAsync(IReadOnlyList<FileItem> items, IFileTools tools)
    {
        var isOver = false;
        // A report may arrive after the end.
        var progress = new Progress<long>(bytes =>
        {
            if (!isOver) size.Text = T($"Calculating… {FileSizeFormatter.Format(bytes)}");
        });
        try
        {
            var measured = await new MeasureSelection(tools).ExecuteAsync(items, progress, cancellation.Token);
            isOver = true;
            size.Text = SelectionSizeText.Format(measured);
            ShowLargest(measured.Largest);
        }
        catch (OperationCanceledException)
        {
        }
    }

    private void ShowLargest(IReadOnlyList<MeasuredItem> largest)
    {
        var rows = new StackPanel();
        foreach (var item in largest.Where(item => item.Bytes > 0)) rows.Children.Add(CreateItem(item));
        if (rows.Children.Count > 0) body.Add(T("Largest"), rows);
    }

    private static DockPanel CreateItem(MeasuredItem item)
    {
        var bytes = new TextBlock { Text = FileSizeFormatter.Format(item.Bytes), Opacity = 0.7, Margin = new Thickness(12, 0, 0, 0) };
        DockPanel.SetDock(bytes, System.Windows.Controls.Dock.Right);
        var row = new DockPanel { Margin = new Thickness(0, 0, 0, 5) };
        row.Children.Add(bytes);
        row.Children.Add(new TextBlock { Text = item.Name, ToolTip = item.Name, TextTrimming = TextTrimming.CharacterEllipsis });
        return row;
    }

    private static string GetLocation(IReadOnlyList<FileItem> items)
    {
        var parents = items.Select(item => LocationPath.GetParent(item.FullPath)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        return parents is [{ } only] ? only : T("Several folders");
    }
}
