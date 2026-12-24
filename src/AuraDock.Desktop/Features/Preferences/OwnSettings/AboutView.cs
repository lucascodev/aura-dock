using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Features.Preferences.Layout;
using AuraDock.Desktop.Shell;
using AuraDock.UseCases.Computer.Machine;
using AuraDock.UseCases.Shell;

namespace AuraDock.Desktop.Features.Preferences.OwnSettings;

internal sealed class AboutView : CardSurface
{
    private static string CopyText => T("Copy information");
    private const double MarkSize = 92;
    private static readonly TimeSpan CopiedTime = TimeSpan.FromSeconds(2);

    private readonly IMachineInformationSource machine;
    private readonly DispatcherTimer copiedTimer = new() { Interval = CopiedTime };
    private readonly Button copy;

    public AboutView(IMachineInformationSource machine, Action openFolder)
    {
        this.machine = machine;
        copy = PillButton.Create(CopyText, Copy);
        copy.ToolTip = T("Versions of Aura Dock and Windows, to report a problem");
        copiedTimer.Tick += (_, _) => ShowCopied(false);
        Unloaded += (_, _) => ShowCopied(false);

        var actions = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
        actions.Children.Add(copy);
        actions.Children.Add(PillButton.Create(T("Settings folder"), openFolder));

        var layout = new StackPanel();
        layout.Children.Add(new Image { Source = BrandMark.Image, Width = MarkSize, Height = MarkSize, HorizontalAlignment = HorizontalAlignment.Center });
        layout.Children.Add(CreateText("Aura Dock", 22, 1, FontWeights.SemiBold, new Thickness(0, 10, 0, 0)));
        layout.Children.Add(CreateText(T("Windows, your way."), 13, 0.85, FontWeights.Normal, new Thickness(0, 2, 0, 0)));
        layout.Children.Add(CreateText(T($"Version {AppVersion.Current}"), 12, 0.65, FontWeights.Normal, new Thickness(0, 2, 0, 12)));
        layout.Children.Add(actions);
        Child = layout;
        Padding = new Thickness(16, 20, 16, 12);
    }

    private static TextBlock CreateText(string text, double size, double opacity, FontWeight weight, Thickness margin) =>
        new() { Text = text, FontSize = size, Opacity = opacity, FontWeight = weight, Margin = margin, HorizontalAlignment = HorizontalAlignment.Center };

    private async void Copy() => await PreferenceGuard.TryAsync(async () =>
    {
        var information = await Task.Run(machine.Read);
        Clipboard.SetText(ProblemReport.Create(AppVersion.Current, Environment.Version.ToString(), DescribeScreen(), information));
        ShowCopied(true);
    }, this);

    private void ShowCopied(bool isCopied)
    {
        copiedTimer.Stop();
        copy.Content = isCopied ? T("Copied") : CopyText;
        if (isCopied) copiedTimer.Start();
    }

    private string DescribeScreen()
    {
        var scale = VisualTreeHelper.GetDpi(this).DpiScaleX;
        return $"{SystemParameters.PrimaryScreenWidth * scale:0}x{SystemParameters.PrimaryScreenHeight * scale:0}, {scale:P0}, {RuntimeInformation.OSArchitecture}";
    }
}
