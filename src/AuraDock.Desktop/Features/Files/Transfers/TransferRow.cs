using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Controls;
using AuraDock.UseCases.Files.Progress;

namespace AuraDock.Desktop.Features.Files.Transfers;

internal sealed class TransferRow : StackPanel
{
    private const string PauseGlyph = "\uE769";
    private const string ContinueGlyph = "\uE768";
    private const string CancelGlyph = "\uE711";
    private const double BarHeight = 6;
    private const double SmallSize = 12;
    private const double SecondaryOpacity = 0.7;

    private readonly TextBlock description = new() { FontWeight = FontWeights.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis };
    private readonly TextBlock itemName = CreateSecondary();
    private readonly TextBlock progress = CreateSecondary();
    private readonly TextBlock itemsLeft = CreateSecondary();
    private readonly UsageBar bar = new(0, BarHeight) { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) };
    private readonly Button pause;

    public TransferRow(Action togglePause, Action cancel)
    {
        Margin = new Thickness(0, 0, 0, 16);
        pause = CreateButton(PauseGlyph, togglePause);
        var stop = CreateButton(CancelGlyph, cancel);
        stop.ToolTip = T("Cancel");

        var middle = new DockPanel();
        DockPanel.SetDock(stop, System.Windows.Controls.Dock.Right);
        DockPanel.SetDock(pause, System.Windows.Controls.Dock.Right);
        middle.Children.Add(stop);
        middle.Children.Add(pause);
        middle.Children.Add(bar);

        var bottom = new DockPanel();
        DockPanel.SetDock(itemsLeft, System.Windows.Controls.Dock.Right);
        bottom.Children.Add(itemsLeft);
        bottom.Children.Add(progress);

        Children.Add(description);
        Children.Add(itemName);
        Children.Add(middle);
        Children.Add(bottom);
    }

    public void Show(RunningTransfer transfer)
    {
        description.Text = transfer.Description;
        description.ToolTip = transfer.Description;
        itemName.Text = transfer.ItemName;
        itemsLeft.Text = transfer.ItemsLeft.Length > 0 ? T($"{transfer.ItemsLeft} left") : "";
        progress.Text = DescribeProgress(transfer);
        bar.Show(transfer.Fraction ?? 0);
        pause.Content = transfer.IsPaused ? ContinueGlyph : PauseGlyph;
        pause.ToolTip = transfer.IsPaused ? T("Continue") : T("Pause");
    }

    private static string DescribeProgress(RunningTransfer transfer)
    {
        if (transfer.Fraction is not { } fraction) return T("Calculating…");
        var state = transfer.IsPaused ? T("Paused") : transfer.TimeLeft;
        return state.Length > 0 ? $"{fraction:P0} · {state}" : $"{fraction:P0}";
    }

    private static TextBlock CreateSecondary() => new() { FontSize = SmallSize, Opacity = SecondaryOpacity, TextTrimming = TextTrimming.CharacterEllipsis };

    private static Button CreateButton(string glyph, Action execute)
    {
        var button = new Button { Style = (Style)Application.Current.FindResource("ToolButton"), Content = glyph };
        button.Click += (_, _) => execute();
        return button;
    }
}
