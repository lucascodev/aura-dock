using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Menus;
using AuraDock.Domain.DesktopArea.Widgets;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.DesktopArea.Widgets;

internal sealed class WidgetBoard : IDisposable
{
    private readonly Canvas canvas;
    private readonly WidgetServices services;
    private readonly Action<IReadOnlyList<MenuEntry>, Point> showMenu;
    private readonly WidgetFactory factory;
    private readonly Dictionary<string, WidgetHost> hosts = [];
    private readonly DispatcherTimer updateTimer = new() { Interval = TimeSpan.FromSeconds(2) };
    private readonly DispatcherTimer saveTimer = new() { Interval = TimeSpan.FromMilliseconds(600) };
    private List<WidgetPlacement>? widgets;
    private ShellTheme theme = new();
    private Rect area;
    private bool isUpdating;

    public WidgetBoard(Canvas canvas, WidgetServices services, Action<IReadOnlyList<MenuEntry>, Point> showMenu)
    {
        this.canvas = canvas;
        this.services = services;
        this.showMenu = showMenu;
        factory = new WidgetFactory(services);
        updateTimer.Tick += async (_, _) => await UpdateAsync();
        saveTimer.Tick += (_, _) => Save();
    }

    public void Apply(ShellTheme newTheme, Rect newArea)
    {
        // Rebuilding takes the focus away from a note, so it happens only for changes that show here.
        if (widgets is not null && area == newArea && HasSameLook(theme, newTheme)) return;
        theme = newTheme;
        area = newArea;
        if (!theme.Desktop.ShowWidgets)
        {
            Clear();
            return;
        }
        widgets ??= [.. services.Repository.Load() ?? WidgetLayout.CreateDefault(area.Width, area.Height, theme.Desktop.Side)];
        Render();
    }

    public void SetPaused(bool isPaused) => updateTimer.IsEnabled = !isPaused && hosts.Count > 0;

    public void PaintGlass()
    {
        foreach (var host in hosts.Values) Paint(host);
    }

    public IReadOnlyList<MenuEntry> CreateMenu() => Enum.GetValues<WidgetKind>().Select(CreateMenuEntry).ToList();

    public void Dispose()
    {
        updateTimer.Stop();
        if (saveTimer.IsEnabled) Save();
    }

    private MenuEntry CreateMenuEntry(WidgetKind kind)
    {
        var name = WidgetFactory.GetName(kind);
        if (WidgetLayout.AllowsMany(kind)) return new MenuEntry($"Nova {name.ToLowerInvariant()}", () => Add(kind));
        var existing = widgets?.FirstOrDefault(widget => widget.Kind == kind);
        return existing is null ? new MenuEntry(name, () => Add(kind)) : new MenuEntry(name, () => Remove(existing.Id), "Ativo");
    }

    private void Add(WidgetKind kind)
    {
        widgets = [.. WidgetLayout.Add(widgets ?? [], kind, area.Width, area.Height, theme.Desktop.Side)];
        Save();
        Render();
    }

    private void Remove(string id)
    {
        widgets?.RemoveAll(widget => widget.Id == id);
        Save();
        Render();
    }

    private void Render()
    {
        Clear();
        foreach (var placement in widgets!) AddHost(placement);
        updateTimer.IsEnabled = hosts.Count > 0;
        _ = UpdateAsync();
    }

    private void AddHost(WidgetPlacement placement)
    {
        var id = placement.Id;
        var (width, height) = WidgetLayout.GetSize(placement.Kind);
        var content = factory.Create(placement, theme, height - (2 * WidgetHost.ContentPadding), text => Change(id, widget => widget with { Text = text }));
        var host = new WidgetHost(content, theme, width);
        // A smaller screen must not leave a widget out of reach.
        var visible = WidgetLayout.Move(placement, placement.Left, placement.Top, area.Width, area.Height);
        host.MoveTo(visible.Left, visible.Top);
        host.BoundsChanged += () => Paint(host);
        host.Dropped += position => Drop(id, host, position);
        host.MouseRightButtonUp += (_, arguments) => ShowWidgetMenu(id, arguments);
        hosts[id] = host;
        canvas.Children.Add(host);
    }

    private void Drop(string id, WidgetHost host, Point position)
    {
        Change(id, widget => WidgetLayout.Move(widget, position.X, position.Y, area.Width, area.Height));
        var moved = widgets!.First(widget => widget.Id == id);
        host.MoveTo(moved.Left, moved.Top);
        Paint(host);
    }

    private void Change(string id, Func<WidgetPlacement, WidgetPlacement> change)
    {
        var index = widgets!.FindIndex(widget => widget.Id == id);
        if (index < 0) return;
        widgets[index] = change(widgets[index]);
        saveTimer.Stop();
        saveTimer.Start();
    }

    private void Save()
    {
        saveTimer.Stop();
        if (widgets is not null) services.Repository.Save(widgets);
    }

    private void ShowWidgetMenu(string id, MouseButtonEventArgs arguments)
    {
        var widget = widgets!.First(candidate => candidate.Id == id);
        var point = arguments.GetPosition(Window.GetWindow(canvas));
        arguments.Handled = true;
        var entries = new List<MenuEntry>();
        if (widget.Kind == WidgetKind.Machine) entries.Add(new MenuEntry("Abrir Gerenciador de Tarefas", services.OpenTaskManager));
        entries.Add(new MenuEntry("Adicionar widget…", () => showMenu(CreateMenu(), point)));
        entries.Add(MenuEntry.Separator);
        entries.Add(new MenuEntry(widget.Kind == WidgetKind.Note ? "Apagar nota" : "Remover widget", () => ConfirmRemoval(widget)));
        showMenu(entries, point);
    }

    private void ConfirmRemoval(WidgetPlacement widget)
    {
        var current = widgets!.First(candidate => candidate.Id == widget.Id);
        var losesText = current.Text.Trim().Length > 0;
        if (losesText && !Confirmation.Ask(null, "Apagar esta nota? O texto dela será perdido.", "Aura Dock")) return;
        Remove(widget.Id);
    }

    private async Task UpdateAsync()
    {
        if (isUpdating) return;
        isUpdating = true;
        try
        {
            foreach (var widget in hosts.Values.Select(host => host.Content).OfType<IDesktopWidget>().ToList()) await widget.UpdateAsync();
        }
        finally
        {
            isUpdating = false;
        }
    }

    private void Paint(WidgetHost host)
    {
        var bounds = host.Bounds;
        if (bounds.Width <= 0 || bounds.Height <= 0) return;
        bounds.Offset(area.Left, area.Top);
        host.SetGlass(services.Glass.CreateBrush(bounds, theme.Dock.Blur));
    }

    private void Clear()
    {
        updateTimer.Stop();
        canvas.Children.Clear();
        hosts.Clear();
    }

    private static bool HasSameLook(ShellTheme first, ShellTheme second) =>
        first.Menu == second.Menu
        && first.Appearance == second.Appearance
        && first.Panels == second.Panels
        && first.Dock.Blur.Equals(second.Dock.Blur)
        && first.Desktop.ShowWidgets == second.Desktop.ShowWidgets;
}
