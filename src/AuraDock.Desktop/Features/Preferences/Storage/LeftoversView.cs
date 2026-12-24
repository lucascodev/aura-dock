using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Layout;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Storage.Cleaning;

namespace AuraDock.Desktop.Features.Preferences.Storage;

internal sealed class LeftoversView : StackPanel
{
    private const int MaximumRows = 40;
    private static readonly TimeSpan Idle = TimeSpan.FromDays(60);

    private readonly StorageServices services;
    private readonly Window owner;
    private readonly RowCard card = new();
    private readonly HashSet<string> selected = new(StringComparer.OrdinalIgnoreCase);
    private IReadOnlyList<ProjectLeftover> found = [];
    private CancellationTokenSource? searching;

    public LeftoversView(StorageServices services, Window owner)
    {
        this.services = services;
        this.owner = owner;
        Children.Add(card);
        ShowStart("node_modules, .next, bin, obj, .venv e outras pastas que os comandos do projeto criam de novo. O código não é tocado.");
        Unloaded += (_, _) => searching?.Cancel();
    }

    private void ShowStart(string note)
    {
        var usual = services.Leftovers.GetUsualFolders();
        var buttons = new WrapPanel { Margin = new Thickness(0, 10, 0, -6) };
        if (usual.Count > 0) buttons.Children.Add(PillButton.Create($"Procurar em {string.Join(", ", usual.Take(3))}", () => _ = SearchAsync(usual), true));
        buttons.Children.Add(PillButton.Create("Escolher pasta", ChooseFolder));
        card.Children.Clear();
        card.Children.Add(SettingRow.Create("Pastas de projetos que dá para recriar", note, null, buttons));
    }

    private void ChooseFolder()
    {
        if (FilePicker.ChooseFolder(owner, "Pasta dos projetos") is { } folder) _ = SearchAsync([folder]);
    }

    private async Task SearchAsync(IReadOnlyList<string> roots)
    {
        searching?.Cancel();
        var current = searching = new CancellationTokenSource();
        card.Children.Clear();
        card.Children.Add(Spinner.CreateLine("Procurando nos projetos…"));
        try
        {
            if (!await PreferenceGuard.TryAsync(async () => found = await services.Leftovers.FindAsync(roots, current.Token), this)) found = [];
        }
        catch (OperationCanceledException)
        {
            return;
        }
        if (current != searching) return;
        // Projects still in use would only have to be built again.
        selected.Clear();
        selected.UnionWith(found.Where(item => DateTime.Now - item.LastChange > Idle).Select(item => item.Path));
        if (found.Count == 0) ShowStart("Nada encontrado nessas pastas.");
        else ShowFound();
    }

    private void ShowFound()
    {
        card.Children.Clear();
        var clean = StorageParts.CreatePill("", () => _ = CleanAsync(), true);
        var header = SettingRow.Create(
            $"{FileSizeFormatter.Format(found.Sum(item => item.Bytes))} em {found.Count} pastas",
            "Já vêm marcadas as de projetos parados há mais de 60 dias.",
            StorageParts.CreateSide(StorageParts.CreatePill("Fechar", () => ShowStart("O código não é tocado.")), clean),
            null);
        card.Children.Add(header);
        foreach (var item in found.Take(MaximumRows)) card.Children.Add(CreateRow(item, UpdateButton));
        if (found.Count > MaximumRows) card.Children.Add(StorageParts.CreateNote($"Mais {found.Count - MaximumRows} pastas menores."));
        UpdateButton();

        void UpdateButton()
        {
            clean.Content = $"Apagar {FileSizeFormatter.Format(GetSelected().Sum(item => item.Bytes))}";
            clean.IsEnabled = GetSelected().Any();
        }
    }

    // Only what is on screen may be deleted.
    private IEnumerable<ProjectLeftover> GetSelected() => found.Take(MaximumRows).Where(item => selected.Contains(item.Path));

    private Border CreateRow(ProjectLeftover item, Action changed)
    {
        var toggle = new CheckBox { Style = (Style)Application.Current.FindResource("Switch"), IsChecked = selected.Contains(item.Path) };
        toggle.Click += (_, _) =>
        {
            if (toggle.IsChecked == true) selected.Add(item.Path);
            else selected.Remove(item.Path);
            changed();
        };
        var size = new TextBlock { Text = FileSizeFormatter.Format(item.Bytes), FontWeight = FontWeights.SemiBold };
        return SettingRow.Create($"{item.Project} / {item.Name}", $"Projeto mexido em {RegionalDisplay.Current.FormatDate(item.LastChange)}\n{item.Path}", StorageParts.CreateSide(size, toggle), null);
    }

    private async Task CleanAsync()
    {
        var items = GetSelected().ToList();
        var list = string.Join("\n", items.Take(12).Select(item => $"• {item.Path}"));
        var more = items.Count > 12 ? $"\n• e mais {items.Count - 12}" : "";
        var question = $"Apagar de vez {items.Count} pastas, {FileSizeFormatter.Format(items.Sum(item => item.Bytes))}?\n\n{list}{more}\n\nNão passam pela Lixeira. Feche os projetos abertos antes. Para voltar a usar um, rode a instalação ou o build dele.";
        if (!Confirmation.Ask(owner, question, "Pastas de projetos", true)) return;

        long freed = 0;
        var incomplete = 0;
        foreach (var item in items)
        {
            card.Children.Clear();
            card.Children.Add(Spinner.CreateLine($"Apagando {item.Project} / {item.Name}…"));
            var kept = 0;
            if (!await PreferenceGuard.TryAsync(async () => kept = await services.Leftovers.DeleteAsync(item), this) || kept > 0) incomplete++;
            else freed += item.Bytes;
        }
        ShowStart(incomplete == 0
            ? $"{FileSizeFormatter.Format(freed)} liberados."
            : $"{FileSizeFormatter.Format(freed)} liberados. {incomplete} pastas tinham arquivos em uso e ficaram em parte: feche o editor e o servidor delas e procure de novo.");
    }
}
