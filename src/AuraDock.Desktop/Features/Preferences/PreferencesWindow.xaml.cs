using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Desktop.Features.Preferences.Accounts;
using AuraDock.Desktop.Features.Preferences.Layout;
using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Common.Text;

namespace AuraDock.Desktop.Features.Preferences;

public partial class PreferencesWindow : Window, IThemedWindow
{
    private readonly PreferenceServices services;
    private readonly PreferenceNavigation navigation;
    private readonly SidebarButtons buttons;
    private IReadOnlyList<PreferencePage> pages = [];
    private PreferencesLook look;
    private ShellTheme theme;

    internal PreferencesWindow(PreferenceServices services, PreferenceNavigation navigation, ShellTheme theme)
    {
        this.services = services;
        this.navigation = navigation;
        this.theme = theme;
        look = PreferencesLook.For(theme);
        InitializeComponent();
        buttons = new SidebarButtons(this, SidebarHandle, Toolbar);
        ApplyLook();
        CreatePages();

        SourceInitialized += (_, _) => WindowGlass.Apply(this, this.theme.Files.Mode == ColorMode.Dark);
        PagesList.SelectionChanged += (_, _) => ShowSelectedPage();
        SearchInput.TextChanged += (_, _) => Search();
        CloseButton.Click += (_, _) => Close();
        MinimizeButton.Click += (_, _) => WindowState = WindowState.Minimized;
        SidebarHandle.MouseLeftButtonDown += (_, _) => DragMove();
        Toolbar.MouseLeftButtonDown += (_, _) => DragMove();
        PreviewKeyDown += OnKeyDown;
        PagesList.SelectedIndex = 0;
    }

    public void Apply(ShellTheme updated)
    {
        if (WindowLook.IsSame(theme, updated)) return;
        var hasNewStyle = updated.Style != theme.Style;
        theme = updated;
        ApplyLook();
        // The colors change by themselves, and starting a page again would lose what the person is doing in it.
        if (hasNewStyle) ShowPagesAgain();
    }

    private void ShowPagesAgain()
    {
        var title = (PagesList.SelectedItem as PreferencePage)?.Title;
        CreatePages();
        if (title is null) Search();
        else Open(title);
    }

    private void CreatePages()
    {
        pages = PreferenceCatalog.CreatePages(services, navigation, theme, this);
        PagesList.ItemsSource = pages;
    }

    private void ApplyLook()
    {
        WindowLook.Apply(this, theme);
        look = PreferencesLook.For(theme);
        look.Apply(Resources, theme);
        buttons.Apply(theme);
        PagesList.ItemTemplate = (DataTemplate)Resources[look.HasColoredIcons ? "ColoredPage" : "SymbolPage"];
        PageTitle.HorizontalAlignment = look.CentersTitle ? HorizontalAlignment.Center : HorizontalAlignment.Stretch;
        if (!look.HasAccount) AccountHost.Content = null;
        else AccountHost.Content ??= new AccountCard(services.Accounts.Accounts, () => Open(AccountsPage.Title));
    }

    internal void Open(string title) => PagesList.SelectedItem = pages.FirstOrDefault(page => page.Title == title) ?? PagesList.SelectedItem;

    private void ShowSelectedPage()
    {
        if (PagesList.SelectedItem is not PreferencePage page) return;
        SearchInput.Text = "";
        PageTitle.Text = page.Title;
        PageHost.Content = CreateContent(page);
    }

    private FrameworkElement CreateContent(PreferencePage page)
    {
        var view = page.CreateView?.Invoke();
        if (view is not null && page.ScrollsItself) return view;
        var content = CreateColumn();
        if (view is not null) content.Children.Add(view);
        RowCards.Fill(content, page.CreateRows());
        return CreateScroll(content);
    }

    private void Search()
    {
        var query = SearchInput.Text.Trim();
        if (query.Length == 0)
        {
            if (PagesList.SelectedItem is null) PagesList.SelectedIndex = 0;
            return;
        }

        PagesList.SelectedItem = null;
        PageTitle.Text = T($"Results for \"{query}\"");
        var content = CreateColumn();
        foreach (var page in pages)
        {
            var matchesPage = TextMatch.Contains(page.Title, query);
            var rows = page.CreateRows().Where(row => row is not (HeadingRow or InformationRow) && (matchesPage || TextMatch.Contains(row.Label, query) || TextMatch.Contains(row.Note, query))).ToList();
            if (page.CreateView is not null && matchesPage) rows.Insert(0, ActionRow.Open(T($"Open {page.Title}"), () => PagesList.SelectedItem = page));
            if (rows.Count == 0) continue;
            RowCards.Fill(content, rows.Prepend(new HeadingRow(page.Title)));
        }
        if (content.Children.Count == 0) content.Children.Add(new TextBlock { Text = T("No settings found."), Opacity = 0.7, Margin = new Thickness(0, 20, 0, 0) });
        PageHost.Content = CreateScroll(content);
    }

    private StackPanel CreateColumn() => new() { Margin = new Thickness(24, 12, 24, 24), MaxWidth = look.ContentWidth };

    private static ScrollViewer CreateScroll(StackPanel content) => new() { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = content };


    private void OnKeyDown(object sender, KeyEventArgs arguments)
    {
        if (Keyboard.Modifiers != ModifierKeys.Control) return;
        switch (arguments.Key)
        {
            case Key.F: SearchInput.Focus(); break;
            case Key.W: Close(); break;
            default: return;
        }
        arguments.Handled = true;
    }
}
