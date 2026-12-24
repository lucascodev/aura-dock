using System.IO;
using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Layout;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Storage.Analysis;

namespace AuraDock.Desktop.Features.Preferences.Storage;

internal sealed class StorageScanView : StackPanel
{
    private const int MaximumFolders = 15;
    private const double BarHeight = 6;

    private readonly StorageServices services;
    private readonly PreferenceNavigation navigation;
    private readonly Window owner;
    private readonly WrapPanel trail = new() { Margin = new Thickness(0, 0, 0, 6) };
    private readonly RowCard summary = new();
    private readonly RowCard folders = new();
    private readonly StackPanel filesArea = new();
    private readonly Dictionary<string, StorageScan> known = new(StringComparer.OrdinalIgnoreCase);
    private readonly Stack<string> path = new();
    private CancellationTokenSource? scanning;

    public StorageScanView(StorageServices services, PreferenceNavigation navigation, Window owner)
    {
        this.services = services;
        this.navigation = navigation;
        this.owner = owner;
        Children.Add(trail);
        Children.Add(summary);
        Children.Add(folders);
        Children.Add(filesArea);
        ShowStart();
        Unloaded += (_, _) => scanning?.Cancel();
    }

    private void ShowStart()
    {
        trail.Children.Clear();
        foreach (var drive in services.Analyzer.GetDrives()) trail.Children.Add(PillButton.Create($"Analisar disco {drive.Name.TrimEnd('\\')}", () => Start(drive.Name)));
        trail.Children.Add(PillButton.Create("Analisar minha pasta", () => Start(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile))));
    }

    private void Start(string root)
    {
        known.Clear();
        path.Clear();
        Enter(root);
    }

    private void Enter(string folder)
    {
        path.Push(folder);
        _ = ShowAsync();
    }

    private void ReturnTo(string folder)
    {
        while (path.Peek() != folder) path.Pop();
        _ = ShowAsync();
    }

    private void Close()
    {
        scanning?.Cancel();
        path.Clear();
        ClearResults();
        ShowStart();
    }

    private async Task ShowAsync()
    {
        scanning?.Cancel();
        var current = scanning = new CancellationTokenSource();
        var folder = path.Peek();
        ShowTrail();
        ClearResults();
        if (!known.TryGetValue(folder, out var scan))
        {
            summary.Children.Add(Spinner.CreateLine(path.Count == 1 ? "Analisando… Um disco inteiro pode levar alguns minutos." : "Analisando…"));
            try
            {
                await PreferenceGuard.TryAsync(async () => scan = await services.Analyzer.ScanAsync(folder, current.Token), this);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            if (current != scanning || current.IsCancellationRequested) return;
            summary.Children.Clear();
            if (scan is null) return;
            known[folder] = scan;
        }
        Show(scan);
    }

    private void ClearResults()
    {
        summary.Children.Clear();
        folders.Children.Clear();
        filesArea.Children.Clear();
    }

    private void ShowTrail()
    {
        trail.Children.Clear();
        foreach (var folder in path.Reverse())
        {
            var isCurrent = folder == path.Peek();
            var name = Path.GetFileName(folder.TrimEnd('\\'));
            trail.Children.Add(PillButton.Create(name.Length > 0 ? name : folder.TrimEnd('\\'), () => ReturnTo(folder), isCurrent));
        }
        trail.Children.Add(PillButton.Create("Fechar análise", Close));
    }

    private void Show(StorageScan scan)
    {
        var overview = new StackPanel();
        overview.Children.Add(new TextBlock { Text = $"{FileSizeFormatter.Format(scan.TotalBytes)} por tipo de arquivo", FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 10) });
        overview.Children.Add(new CategoryBar(scan.Categories));
        overview.Children.Add(new TextBlock { Text = "Pastas protegidas e arquivos que estão só na nuvem não entram na conta.", FontSize = 12, Opacity = 0.6, Margin = new Thickness(0, 6, 0, 0) });
        summary.Children.Add(new Border { Child = overview });

        var largest = Math.Max(1, scan.Folders.Count == 0 ? 1 : scan.Folders[0].Bytes);
        foreach (var folder in scan.Folders.Take(MaximumFolders)) folders.Children.Add(CreateFolder(folder, largest));
        ShowFiles(scan);
    }

    private Border CreateFolder(FolderUsage folder, long largest)
    {
        var size = new TextBlock { Text = FileSizeFormatter.Format(folder.Bytes), FontWeight = FontWeights.SemiBold };
        var open = StorageParts.CreateTool("\uE838", "Abrir em Arquivos", () => navigation.OpenFolder(folder.Path));
        var side = folder.HasInside
            ? StorageParts.CreateSide(size, open, StorageParts.CreatePill("Ver dentro", () => Enter(folder.Path)))
            : StorageParts.CreateSide(size, open);
        return SettingRow.Create(folder.Name, "", side, new UsageBar((double)folder.Bytes / largest, BarHeight) { Margin = new Thickness(0, 6, 0, 0) });
    }

    private void ShowFiles(StorageScan scan)
    {
        filesArea.Children.Clear();
        if (scan.LargeFiles.Count == 0) return;
        filesArea.Children.Add(StorageParts.CreateHeading("Arquivos com mais de 200 MB"));
        var card = new RowCard();
        foreach (var file in scan.LargeFiles)
        {
            var folder = Path.GetDirectoryName(file.Path) ?? file.Path;
            var note = $"{folder}\nModificado em {RegionalDisplay.Current.FormatDate(file.ModifiedAt)}";
            var row = SettingRow.Create(file.Name, note, StorageParts.CreateSide(
                new TextBlock { Text = FileSizeFormatter.Format(file.Bytes), FontWeight = FontWeights.SemiBold },
                StorageParts.CreateTool("\uE838", "Mostrar em Arquivos", () => navigation.OpenFolder(folder)),
                StorageParts.CreateTool("\uE74D", "Mover para a Lixeira", () => _ = DiscardAsync(file))), null);
            card.Children.Add(row);
        }
        filesArea.Children.Add(card);
    }

    private async Task DiscardAsync(LargeFile file)
    {
        if (!Confirmation.Ask(owner, $"Mover {file.Name} para a Lixeira?\n\nO espaço só é liberado quando a Lixeira for esvaziada.", "Mover para a Lixeira")) return;
        if (!await PreferenceGuard.TryAsync(() => Task.Run(() => services.Trash.MoveToTrash(file.Path)), this) || path.Count == 0) return;
        // The sizes of the folders are only measured again in a new analysis.
        foreach (var folder in known.Keys.ToList()) known[folder] = known[folder] with { LargeFiles = known[folder].LargeFiles.Where(other => other.Path != file.Path).ToList() };
        if (known.TryGetValue(path.Peek(), out var scan)) ShowFiles(scan);
    }
}
