using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using AuraDock.Desktop.Common.Controls;
using AuraDock.UseCases.Terminal.Commands;
using AuraDock.UseCases.Terminal.Sessions;

namespace AuraDock.Desktop.Features.Terminal.Assistance;

internal sealed class TerminalStatusBar : DockPanel
{
    private const double TextOpacity = 0.7;

    private readonly TextBlock folder = CreateText();
    private readonly TextBlock git = CreateText();
    private readonly TextBlock result = CreateText();

    public TerminalStatusBar(Action openFolder)
    {
        Height = 28;
        LastChildFill = true;
        SetResourceReference(BackgroundProperty, "SidebarFill");
        SetDock(result, System.Windows.Controls.Dock.Right);
        result.Margin = new Thickness(12, 0, 14, 0);
        Children.Add(result);

        var left = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(14, 0, 0, 0) };
        left.Children.Add(new TextBlock { Text = "\uE8B7", FontFamily = GlyphText.Family, FontSize = 12, Opacity = TextOpacity, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) });
        left.Children.Add(folder);
        left.Children.Add(git);
        git.Margin = new Thickness(18, 0, 0, 0);
        folder.Cursor = Cursors.Hand;
        folder.ToolTip = T("Open in Files");
        folder.MouseLeftButtonUp += (_, _) => openFolder();
        Children.Add(left);
    }

    public void ShowFolder(string path) => folder.Text = path;

    public void ShowGit(GitStatus? status)
    {
        if (status is null)
        {
            git.Text = "";
            return;
        }
        var text = $"⎇ {status.Branch}";
        if (status.Changes > 0) text += status.Changes == 1 ? T("  •  1 change") : T($"  •  {status.Changes} changes");
        if (status.Ahead > 0) text += $"  ↑{status.Ahead}";
        if (status.Behind > 0) text += $"  ↓{status.Behind}";
        git.Text = text;
    }

    public void ShowResult(CommandRecord? record)
    {
        result.Text = record switch
        {
            null => "",
            { IsRunning: true } => T("running…"),
            { HasFailed: true } => T($"✗ code {record.ExitCode}  •  {Format(record.Duration!.Value)}"),
            _ => $"✓ {Format(record.Duration!.Value)}"
        };
    }

    internal static string Format(TimeSpan duration) => duration switch
    {
        { TotalSeconds: < 1 } => $"{duration.TotalMilliseconds:0} ms",
        { TotalMinutes: < 1 } => $"{duration.TotalSeconds:0.0} s",
        { TotalHours: < 1 } => $"{duration.Minutes} min {duration.Seconds} s",
        _ => $"{(int)duration.TotalHours} h {duration.Minutes} min"
    };

    private static TextBlock CreateText() => new() { FontSize = 12, Opacity = TextOpacity, VerticalAlignment = VerticalAlignment.Center };
}
