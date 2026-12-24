using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Common.Icons;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Tasks;

namespace AuraDock.Desktop.Features.Tasks;

internal sealed class TaskManagerWindow : GlassWindow
{
    private readonly TaskManagerView view;
    private readonly StackPanel scope = new() { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 6, 8, 0) };

    public TaskManagerWindow(TaskMonitor monitor, MachineLoadSources load, IconLoader icons, ShellTheme theme) : base(T("Task Manager"), theme, true)
    {
        Width = 900;
        Height = 640;
        MinWidth = 720;
        MinHeight = 420;
        view = new TaskManagerView(monitor, load, icons);
        SetBody(view);

        var search = new TextBox { Width = 170, Style = (Style)Application.Current.FindResource("Field") }.WithPlaceholder(T("Search process"));
        search.TextChanged += (_, _) => view.Search(search.Text);
        AddTool(scope);
        AddTool(search);
        ShowScope(true);
    }

    private void ShowScope(bool onlyApps)
    {
        view.ShowOnlyApps(onlyApps);
        scope.Children.Clear();
        scope.Children.Add(PillButton.Create(T("Open apps"), () => ShowScope(true), onlyApps));
        scope.Children.Add(PillButton.Create(T("Everything"), () => ShowScope(false), !onlyApps));
    }
}
