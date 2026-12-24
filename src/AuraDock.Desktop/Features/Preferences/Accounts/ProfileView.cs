using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Layout;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Computer.Accounts;

namespace AuraDock.Desktop.Features.Preferences.Accounts;

internal sealed class ProfileView : CardSurface
{
    private readonly IAccounts accounts;
    private readonly ShellTheme theme;
    private readonly Window owner;
    private readonly AccountAvatar avatar = new(92) { HorizontalAlignment = HorizontalAlignment.Center };
    private readonly TextBlock title = new() { FontSize = 22, FontWeight = FontWeights.SemiBold, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 10, 0, 0) };
    private readonly TextBlock detail = new() { Opacity = 0.7, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 2, 0, 12) };
    private readonly StackPanel actions = new() { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };

    public ProfileView(IAccounts accounts, ShellTheme theme, Window owner)
    {
        this.accounts = accounts;
        this.theme = theme;
        this.owner = owner;
        var layout = new StackPanel();
        layout.Children.Add(avatar);
        layout.Children.Add(title);
        layout.Children.Add(detail);
        layout.Children.Add(actions);
        Child = layout;
        Padding = new Thickness(16, 20, 16, 12);
        title.Text = Environment.UserName;
        Loaded += (_, _) =>
        {
            accounts.Changed += Update;
            Update();
        };
        Unloaded += (_, _) => accounts.Changed -= Update;
    }

    private async void Update()
    {
        AccountProfile? profile = null;
        await PreferenceGuard.TryAsync(async () => profile = await accounts.GetCurrentAsync(), this);
        if (profile is not null) Show(profile);
    }

    private void Show(AccountProfile profile)
    {
        avatar.Show(profile.DisplayName, profile.PhotoPath);
        title.Text = profile.DisplayName;
        detail.Text = $"{(profile.IsMicrosoftAccount ? profile.Email : T("Local account"))}  ·  {(profile.IsAdministrator ? T("Administrator") : T("Standard user"))}";
        actions.Children.Clear();
        actions.Children.Add(PillButton.Create(T("Change picture"), ChoosePhoto));
        if (profile.HasOwnPhoto) actions.Children.Add(PillButton.Create(T("Use the Windows picture"), () => Run(accounts.RemovePhoto)));
        // The name of a Microsoft account comes back from the internet.
        if (!profile.IsMicrosoftAccount) actions.Children.Add(PillButton.Create(T("Change name"), () => Rename(profile)));
    }

    private void ChoosePhoto()
    {
        if (FilePicker.ChooseImage(owner, T("Choose photo")) is { } photo) Run(() => accounts.SetPhoto(photo));
    }

    private async void Rename(AccountProfile profile)
    {
        var prompt = new TextPromptWindow(T("Change name"), profile.DisplayName, theme, T("Your name")) { Owner = owner };
        if (prompt.ShowDialog() != true || prompt.Value == profile.DisplayName) return;
        await PreferenceGuard.TryAsync(() => accounts.RenameAsync(prompt.Value), this);
    }

    private async void Run(Action action) => await PreferenceGuard.TryAsync(() =>
    {
        action();
        return Task.CompletedTask;
    }, this);
}
