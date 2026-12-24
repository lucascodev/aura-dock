using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Common.Dialogs;

// A small question over another window, with a way out and a confirmation.
internal abstract class PromptWindow : GlassWindow
{
    private Button? confirmButton;

    protected PromptWindow(string title, ShellTheme theme, double width) : base(title, theme, false)
    {
        Width = width;
        SizeToContent = SizeToContent.Height;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        ShowInTaskbar = false;
    }

    protected bool CanConfirm
    {
        get => confirmButton?.IsEnabled ?? false;
        set => confirmButton!.IsEnabled = value;
    }

    protected void SetContent(string confirmText, params UIElement[] parts)
    {
        var actions = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 16, 0, 0) };
        actions.Children.Add(PillButton.Create(T("Cancel"), () => DialogResult = false));
        confirmButton = PillButton.Create(confirmText, Confirm, true);
        actions.Children.Add(confirmButton);

        var body = new StackPanel { Margin = new Thickness(20, 4, 14, 14) };
        foreach (var part in parts) body.Children.Add(part);
        body.Children.Add(actions);
        SetBody(body);
        PreviewKeyDown += OnPromptKeyDown;
    }

    protected virtual void Confirm() => DialogResult = true;

    private void OnPromptKeyDown(object sender, KeyEventArgs arguments)
    {
        // On a button, Enter presses that button.
        var isAnswer = arguments.Key == Key.Escape || (arguments.Key == Key.Enter && arguments.OriginalSource is not Button);
        if (!isAnswer) return;
        arguments.Handled = true;
        if (arguments.Key == Key.Enter) Confirm();
        else DialogResult = false;
    }
}
