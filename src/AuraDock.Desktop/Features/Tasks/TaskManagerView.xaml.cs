using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Common.Icons;
using AuraDock.Domain.Theming.Icons;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Tasks;

namespace AuraDock.Desktop.Features.Tasks;

public partial class TaskManagerView : UserControl
{
    private readonly TaskMonitor monitor;
    private readonly MachineLoadSources load;
    private readonly IconLoader icons;
    private readonly AppearanceTheme iconAppearance = new() { IconStyle = IconStyle.Original };
    private readonly ObservableCollection<TaskRowViewModel> rows = [];
    private readonly LoadGraphs graphs = new();
    private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromSeconds(2) };
    private IReadOnlyList<TaskGroup> groups = [];
    private TaskSort sort = TaskSort.Memory;
    private bool isDescending = true;
    private bool isSampling;
    private bool onlyApps = true;
    private string query = "";

    internal TaskManagerView(TaskMonitor monitor, MachineLoadSources load, IconLoader icons)
    {
        this.monitor = monitor;
        this.load = load;
        this.icons = icons;
        InitializeComponent();
        GraphsHost.Content = graphs;
        TasksList.ItemsSource = rows;

        NameColumn.Click += (_, _) => SortBy(TaskSort.Name);
        CpuColumn.Click += (_, _) => SortBy(TaskSort.Cpu);
        MemoryColumn.Click += (_, _) => SortBy(TaskSort.Memory);
        TasksList.SelectionChanged += (_, _) => UpdateEndButton();
        TasksList.PreviewKeyDown += OnListKeyDown;
        EndButton.Click += (_, _) => EndSelected();
        timer.Tick += async (_, _) => await SampleAsync();
        Loaded += async (_, _) =>
        {
            timer.Start();
            await SampleAsync();
        };
        Unloaded += (_, _) => timer.Stop();
        ShowColumns();
    }

    public void ShowOnlyApps(bool value)
    {
        onlyApps = value;
        Arrange();
    }

    public void Search(string text)
    {
        query = text;
        Arrange();
    }

    private async Task SampleAsync()
    {
        if (isSampling) return;
        isSampling = true;
        try
        {
            var (sampled, system, card, rate) = await Task.Run(() => (monitor.Sample(DateTime.Now), load.System.Read(), load.Graphics.Read(), load.Network.Read()));
            groups = sampled;
            graphs.Show(system, card, rate);
            Arrange();
        }
        finally
        {
            isSampling = false;
        }
    }

    private void Arrange()
    {
        var arranged = TaskMonitor.Arrange(groups, query, onlyApps, sort, isDescending);
        for (var i = 0; i < arranged.Count; i++) PlaceRow(arranged[i], i);
        while (rows.Count > arranged.Count) rows.RemoveAt(rows.Count - 1);
        Summary.Text = $"{arranged.Count} em exibição, {groups.Sum(group => group.ProcessIds.Count)} processos no total";
        UpdateEndButton();
    }

    // Rows are moved instead of rebuilt so selection and scroll survive each update.
    private void PlaceRow(TaskGroup group, int index)
    {
        for (var i = index; i < rows.Count; i++)
        {
            if (!rows[i].ProcessName.Equals(group.ProcessName, StringComparison.OrdinalIgnoreCase)) continue;
            if (i != index) rows.Move(i, index);
            rows[index].Update(group);
            return;
        }
        var row = new TaskRowViewModel(group);
        if (group.Path.Length > 0) icons.Load(group.Path, iconAppearance, artwork => row.Icon = artwork.Image);
        rows.Insert(index, row);
    }

    private void SortBy(TaskSort column)
    {
        isDescending = sort == column ? !isDescending : column != TaskSort.Name;
        sort = column;
        ShowColumns();
        Arrange();
    }

    private void ShowColumns()
    {
        NameColumn.Content = GetHeader("Nome", TaskSort.Name);
        CpuColumn.Content = GetHeader("CPU", TaskSort.Cpu);
        MemoryColumn.Content = GetHeader("Memória", TaskSort.Memory);
    }

    private string GetHeader(string text, TaskSort column) => sort == column ? $"{text} {(isDescending ? "↓" : "↑")}" : text;

    private void UpdateEndButton() => EndButton.IsEnabled = TasksList.SelectedItem is TaskRowViewModel { Group.IsProtected: false };

    private void OnListKeyDown(object sender, KeyEventArgs arguments)
    {
        if (arguments.Key != Key.Delete || !EndButton.IsEnabled) return;
        arguments.Handled = true;
        EndSelected();
    }

    private void EndSelected()
    {
        if (TasksList.SelectedItem is not TaskRowViewModel { Group: { IsProtected: false } group }) return;
        var owner = Window.GetWindow(this)!;
        var question = $"Encerrar {group.Title}? O que não foi salvo nesse app será perdido.";
        if (!Confirmation.Ask(owner, question, "Gerenciador de Tarefas", true)) return;
        try
        {
            monitor.End(group);
        }
        catch (UnauthorizedAccessException exception)
        {
            MessageBox.Show(owner, exception.Message, "Gerenciador de Tarefas");
        }
    }
}
