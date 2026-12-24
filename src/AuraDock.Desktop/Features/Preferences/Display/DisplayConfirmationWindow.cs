using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.Preferences.Display;

internal sealed class DisplayConfirmationWindow : GlassWindow
{
    private readonly TextBlock countdown = new() { TextWrapping = TextWrapping.Wrap };
    private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromSeconds(1) };
    private int seconds = 15;

    public DisplayConfirmationWindow(ShellTheme theme) : base("Manter esta tela?", theme, false)
    {
        Width = 420;
        SizeToContent = SizeToContent.Height;
        Topmost = true;
        ShowInTaskbar = false;

        var actions = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 18, 0, 0) };
        actions.Children.Add(PillButton.Create("Voltar à anterior", () => DialogResult = false));
        actions.Children.Add(PillButton.Create("Manter", () => DialogResult = true, true));
        var body = new StackPanel { Margin = new Thickness(20, 0, 14, 14) };
        body.Children.Add(countdown);
        body.Children.Add(actions);
        SetBody(body);
        ShowCountdown();

        timer.Tick += (_, _) => Count();
        Loaded += (_, _) => timer.Start();
        Closed += (_, _) => timer.Stop();
    }

    private void Count()
    {
        seconds--;
        if (seconds == 0) DialogResult = false;
        else ShowCountdown();
    }

    private void ShowCountdown() => countdown.Text = $"Sem resposta, a configuração anterior volta em {seconds} s.";
}
