using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using AuraDock.UseCases.Computer.Accounts;

namespace AuraDock.Desktop.Features.Preferences.Accounts;

internal sealed class AccountCard : Border
{
    private readonly IAccounts accounts;
    private readonly AccountAvatar avatar = new(38) { Margin = new Thickness(0, 0, 10, 0) };
    private readonly TextBlock title = new() { Text = Environment.UserName, FontWeight = FontWeights.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis };
    private readonly TextBlock detail = new() { Text = T("Account on this PC"), FontSize = 12, Opacity = 0.65, TextTrimming = TextTrimming.CharacterEllipsis };

    public AccountCard(IAccounts accounts, Action open)
    {
        this.accounts = accounts;
        var texts = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        texts.Children.Add(title);
        texts.Children.Add(detail);
        var layout = new DockPanel();
        layout.Children.Add(avatar);
        layout.Children.Add(texts);
        Child = layout;
        Background = Brushes.Transparent;
        Cursor = Cursors.Hand;
        Padding = new Thickness(6);
        Margin = new Thickness(10, 0, 10, 8);
        MouseLeftButtonUp += (_, _) => open();
        Loaded += (_, _) =>
        {
            accounts.Changed += Update;
            Update();
        };
        Unloaded += (_, _) => accounts.Changed -= Update;
    }

    private async void Update()
    {
        await PreferenceGuard.TryAsync(async () =>
        {
            var profile = await accounts.GetCurrentAsync();
            avatar.Show(profile.DisplayName, profile.PhotoPath);
            title.Text = profile.DisplayName;
            detail.Text = profile.IsMicrosoftAccount ? T("Microsoft account") : T("Account on this PC");
        }, this);
    }
}
