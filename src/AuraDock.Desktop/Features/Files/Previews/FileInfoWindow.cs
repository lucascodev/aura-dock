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
        var body = new InformationRows(icon, details.Name);
        body.Add(T("Type"), details.Kind);
        body.Add(T("Size"), size);
        body.Add(T("Location"), details.Folder);
        body.Add(T("Created on"), RegionalDisplay.Current.FormatMoment(details.CreatedAt));
        body.Add(T("Modified on"), RegionalDisplay.Current.FormatMoment(details.ModifiedAt));
        if (details.IsReadOnly) body.Add(T("Access"), T("Read only"));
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
}
