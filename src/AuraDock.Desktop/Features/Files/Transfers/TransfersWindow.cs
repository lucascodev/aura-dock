using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Domain.Theming;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Files.Progress;

namespace AuraDock.Desktop.Features.Files.Transfers;

internal sealed class TransfersWindow : GlassWindow
{
    private const double ScreenMargin = 14;
    private readonly StackPanel body = new() { Margin = new Thickness(20, 0, 14, 0) };
    private readonly Dictionary<string, TransferRow> rows = [];
    private readonly bool isAtBottom;

    public TransfersWindow(ShellTheme theme) : base(T("File transfers"), theme, false)
    {
        WindowIdentity.Set(this, OwnApp.Files);
        // Beside the bar, where each system shows what is in progress.
        isAtBottom = theme.HasPanel;
        Width = 440;
        SizeToContent = SizeToContent.Height;
        WindowStartupLocation = WindowStartupLocation.Manual;
        // The person keeps typing where they were.
        ShowActivated = false;
        var area = PrimaryScreen.WorkArea;
        Left = area.Right - Width - ScreenMargin;
        Top = isAtBottom ? area.Bottom - ScreenMargin : area.Top + ScreenMargin;
        SizeChanged += (_, change) =>
        {
            if (isAtBottom) Top -= change.NewSize.Height - change.PreviousSize.Height;
        };
        SetBody(body);
    }

    public event Action<string>? PauseRequested;
    public event Action<string>? CancelRequested;

    public void Show(IReadOnlyList<RunningTransfer> transfers)
    {
        foreach (var finished in rows.Keys.Where(id => transfers.All(transfer => transfer.Id != id)).ToList())
        {
            body.Children.Remove(rows[finished]);
            rows.Remove(finished);
        }
        foreach (var transfer in transfers) GetRow(transfer.Id).Show(transfer);
    }

    private TransferRow GetRow(string id)
    {
        if (rows.TryGetValue(id, out var row)) return row;
        row = new TransferRow(() => PauseRequested?.Invoke(id), () => CancelRequested?.Invoke(id));
        rows[id] = row;
        body.Children.Add(row);
        return row;
    }
}
