using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Files.Details;

namespace AuraDock.Desktop.Features.Files.Previews;

internal sealed class FileInfoWindow : GlassWindow
{
    private readonly CancellationTokenSource cancellation = new();
    private readonly TextBlock size = new() { Text = T("Calculating…"), TextWrapping = TextWrapping.Wrap };

    public FileInfoWindow(string path, ImageSource? icon, IFileTools tools, ShellTheme theme) : base(T("Information"), theme, false)
    {
        Width = 420;
        SizeToContent = SizeToContent.Height;
        var details = tools.GetDetails(path);
        var body = new StackPanel { Margin = new Thickness(28, 0, 28, 26) };
        body.Children.Add(new Image { Source = icon, Width = 84, Height = 84, Margin = new Thickness(0, 0, 0, 10) });
        body.Children.Add(new TextBlock { Text = details.Name, FontSize = 17, FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 16) });
        AddRow(body, T("Type"), CreateText(details.Kind));
        AddRow(body, T("Size"), size);
        AddRow(body, T("Location"), CreateText(details.Folder));
        AddRow(body, T("Created on"), CreateText(RegionalDisplay.Current.FormatMoment(details.CreatedAt)));
        AddRow(body, T("Modified on"), CreateText(RegionalDisplay.Current.FormatMoment(details.ModifiedAt)));
        if (details.IsReadOnly) AddRow(body, T("Access"), CreateText(T("Read only")));
        SetBody(body);

        Loaded += async (_, _) => await MeasureAsync(path, details.IsFolder, tools);
        Closed += (_, _) => cancellation.Cancel();
    }

    private async Task MeasureAsync(string path, bool isFolder, IFileTools tools)
    {
        try
        {
            var measured = await tools.MeasureAsync(path, cancellation.Token);
            var total = FileSizeFormatter.Format(measured.Bytes);
            size.Text = isFolder ? T($"{total} ({measured.Files:N0} files, {measured.Folders:N0} folders)") : total;
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception exception) when (exception is System.IO.IOException or UnauthorizedAccessException)
        {
            size.Text = T("Could not be calculated");
        }
    }

    private static TextBlock CreateText(string text) => new() { Text = text, TextWrapping = TextWrapping.Wrap };

    private static void AddRow(StackPanel body, string label, TextBlock value)
    {
        var row = new Grid { Margin = new Thickness(0, 4, 0, 4) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(116) });
        row.ColumnDefinitions.Add(new ColumnDefinition());
        Grid.SetColumn(value, 1);
        row.Children.Add(new TextBlock { Text = label, FontWeight = FontWeights.SemiBold, TextAlignment = TextAlignment.Right, Margin = new Thickness(0, 0, 14, 0) });
        row.Children.Add(value);
        body.Children.Add(row);
    }
}
