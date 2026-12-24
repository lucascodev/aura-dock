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

public partial class PreferencesWindow : Window
{
    private readonly IReadOnlyList<PreferencePage> pages;
    private readonly PreferencesLook look;

    internal PreferencesWindow(PreferenceServices services, PreferenceNavigation navigation, ShellTheme theme)
    {
        InitializeComponent();
        WindowPalette.Apply(Resources, theme);
        look = PreferencesLook.For(theme);
        look.Apply(Resources, theme);
        ApplyLook(services);
        FontFamily = new FontFamily(theme.Appearance.FontFamily);
        pages = PreferenceCatalog.CreatePages(services, navigation, theme, this);
        PagesList.ItemsSource = pages;

        SourceInitialized += (_, _) => WindowGlass.Apply(this, theme.Files.Mode == ColorMode.Dark);
        PagesList.SelectionChanged += (_, _) => ShowSelectedPage();
        SearchInput.TextChanged += (_, _) => Search();
        CloseButton.Click += (_, _) => Close();
        MinimizeButton.Click += (_, _) => WindowState = WindowState.Minimized;
        SidebarHandle.MouseLeftButtonDown += (_, _) => DragMove();
        Toolbar.MouseLeftButtonDown += (_, _) => DragMove();
        PreviewKeyDown += OnKeyDown;
        PagesList.SelectedIndex = 0;
        WindowControls.MoveFromSidebar(this, theme, SidebarHandle, Toolbar);
    }

    private void ApplyLook(PreferenceServices services)
    {
        PagesList.ItemTemplate = (DataTemplate)Resources[look.HasColoredIcons ? "ColoredPage" : "SymbolPage"];
        if (look.CentersTitle) PageTitle.HorizontalAlignment = HorizontalAlignment.Center;
        if (look.HasAccount) AccountHost.Content = new AccountCard(services.Accounts.Accounts, () => Open(AccountsPage.Title));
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
        PageTitle.Text = $"Resultados para \"{query}\"";
        var content = CreateColumn();
        foreach (var page in pages)
        {
            var matchesPage = TextMatch.Contains(page.Title, query);
            var rows = page.CreateRows().Where(row => row is not (HeadingRow or InformationRow) && (matchesPage || TextMatch.Contains(row.Label, query) || TextMatch.Contains(row.Note, query))).ToList();
            if (page.CreateView is not null && matchesPage) rows.Insert(0, ActionRow.Open($"Abrir {page.Title}", () => PagesList.SelectedItem = page));
            if (rows.Count == 0) continue;
            RowCards.Fill(content, rows.Prepend(new HeadingRow(page.Title)));
        }
        if (content.Children.Count == 0) content.Children.Add(new TextBlock { Text = "Nenhuma configuração encontrada.", Opacity = 0.7, Margin = new Thickness(0, 20, 0, 0) });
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
