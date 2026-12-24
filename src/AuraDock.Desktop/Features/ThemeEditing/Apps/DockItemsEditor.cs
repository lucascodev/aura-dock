using System.IO;
using AuraDock.Domain.Docking;
using AuraDock.UseCases.Docking;
using AuraDock.UseCases.Launcher;
using AuraDock.UseCases.Theming;

namespace AuraDock.Desktop.Features.ThemeEditing.Apps;

internal sealed class DockItemsEditor(IDockEntryRepository repository, IInstalledApps installedApps, PinToDock pin)
{
    private readonly EditHistory<IReadOnlyList<DockItemDefinition>> history = new(repository.LoadDefinitions());

    public event Action? Changed;

    public IReadOnlyList<DockItemDefinition> Items => history.Current;
    public bool CanUndo => history.CanUndo;

    public DockEntry? Resolve(DockItemDefinition item) => repository.Resolve(item);

    public IReadOnlyList<InstalledApp> FindInstalled(string query) => InstalledAppSearch.Find(installedApps.GetAll(), query);

    public void AddInstalled(InstalledApp app) => Add(pin.CreateItem(app));

    public void AddExecutable(string path)
    {
        var name = Path.GetFileNameWithoutExtension(path);
        Add(new DockItemDefinition { Name = name, Process = name, Path = path });
    }

    public void AddSeparator() => Add(new DockItemDefinition { Kind = DockEntryKind.Separator });

    public void AddSpecial(DockEntryKind kind, string name) => Add(new DockItemDefinition { Kind = kind, Name = name });

    public bool Contains(DockEntryKind kind) => Items.Any(item => item.Kind == kind);

    public void RemoveAt(int index) => Apply(items => items.RemoveAt(index));

    public void Replace(int index, DockItemDefinition item, object group) => Apply(items => items[index] = item, group);

    public void Move(int from, int to)
    {
        if (from == to || from < 0 || to < 0 || from >= Items.Count || to >= Items.Count) return;
        Apply(items =>
        {
            var item = items[from];
            items.RemoveAt(from);
            items.Insert(to, item);
        });
    }

    public void Undo()
    {
        history.Undo();
        Publish();
    }

    private void Add(DockItemDefinition item)
    {
        history.Apply(DockItemList.Insert(Items, item));
        Publish();
    }

    private void Apply(Action<List<DockItemDefinition>> change, object? group = null)
    {
        var items = Items.ToList();
        change(items);
        history.Apply(items, group);
        Publish();
    }

    private void Publish()
    {
        repository.Save(Items);
        Changed?.Invoke();
    }
}
