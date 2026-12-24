using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Layout;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Shell;
using AuraDock.UseCases.Storage.Cleaning;

namespace AuraDock.Desktop.Features.Preferences.Storage;

internal sealed class StorageView : StackPanel
{
    private const double DriveBarHeight = 10;
    private const double TightShare = 0.85;
    private const double FullShare = 0.95;

    private readonly StorageServices services;
    private readonly ISystemActions system;
    private readonly PreferenceNavigation navigation;
    private readonly Window owner;
    private readonly RowCard drives = new();
    private readonly RowCard cleanupArea = new();

    public StorageView(StorageServices services, ISystemActions system, PreferenceNavigation navigation, Window owner)
    {
        this.services = services;
        this.system = system;
        this.navigation = navigation;
        this.owner = owner;
        Children.Add(StorageParts.CreateHeading("Discos"));
        Children.Add(drives);
        Children.Add(StorageParts.CreateHeading("Limpeza"));
        Children.Add(cleanupArea);
        Children.Add(new LeftoversView(services, owner));
        Children.Add(new DuplicatesView(services, navigation, owner));
        Children.Add(StorageParts.CreateHeading("O que ocupa espaço"));
        Children.Add(new StorageScanView(services, navigation, owner));
        ShowDrives();
        Loaded += async (_, _) => await ShowCleanupAsync("");
    }

    private void ShowDrives()
    {
        drives.Children.Clear();
        foreach (var drive in services.Analyzer.GetDrives())
        {
            var bar = new UsageBar(drive.UsedFraction, DriveBarHeight, GetBarColor(drive.UsedFraction)) { Margin = new Thickness(0, 8, 0, 0) };
            drives.Children.Add(SettingRow.Create($"Disco {drive.Name.TrimEnd('\\')}", $"{FileSizeFormatter.Format(drive.FreeBytes)} livres de {FileSizeFormatter.Format(drive.TotalBytes)}, {drive.UsedFraction:0%} em uso{DescribeRoom(drive.UsedFraction)}", StorageParts.CreatePill("Abrir", () => navigation.OpenFolder(drive.Name)), bar));
        }
    }

    private static string DescribeRoom(double used) => used switch
    {
        >= FullShare => ". Quase cheio, o Windows pode ficar lento",
        >= TightShare => ". Vale limpar em breve",
        _ => ""
    };

    private static string? GetBarColor(double used) => used switch
    {
        >= FullShare => "#FF453A",
        >= TightShare => "#FF9F0A",
        _ => null
    };

    private async Task ShowCleanupAsync(string result)
    {
        cleanupArea.Children.Clear();
        cleanupArea.Children.Add(Spinner.CreateLine("Calculando…"));
        IReadOnlyList<CleanupItem> items = [];
        await PreferenceGuard.TryAsync(async () => items = await services.Cleanup.MeasureAsync(), this);

        cleanupArea.Children.Clear();
        if (result.Length > 0) cleanupArea.Children.Add(StorageParts.CreateNote(result));
        if (items.Count == 0)
        {
            cleanupArea.Children.Add(StorageParts.CreateNote("Nada para limpar."));
            cleanupArea.Children.Add(CreateSystemRow());
            return;
        }

        var selected = items.Where(item => item.IsRecommended).Select(item => item.Id).ToHashSet();
        var button = StorageParts.CreatePill("", () => { }, true);
        foreach (var item in items) cleanupArea.Children.Add(CreateCleanupRow(item, selected, UpdateButton));
        button.Click += async (_, _) => await CleanAsync(items.Where(item => selected.Contains(item.Id)).ToList());
        cleanupArea.Children.Add(SettingRow.Create("Limpar os itens marcados", "", button, null));
        cleanupArea.Children.Add(CreateSystemRow());
        UpdateButton();

        void UpdateButton()
        {
            var total = items.Where(item => selected.Contains(item.Id)).Sum(item => item.Bytes);
            button.Content = $"Limpar {FileSizeFormatter.Format(total)}";
            button.IsEnabled = selected.Count > 0;
        }
    }

    private Border CreateSystemRow() => SettingRow.Create(
        "Arquivos do sistema",
        "Atualizações antigas e a versão anterior do Windows, que costumam ser as maiores. Exige administrador.",
        StorageParts.CreatePill("Limpeza de Disco ↗", async () => await PreferenceGuard.TryAsync(() =>
        {
            system.OpenDiskCleanup();
            return Task.CompletedTask;
        }, this)),
        null);

    private static Border CreateCleanupRow(CleanupItem item, HashSet<string> selected, Action changed)
    {
        var toggle = new CheckBox { Style = (Style)Application.Current.FindResource("Switch"), IsChecked = selected.Contains(item.Id), Margin = new Thickness(14, 0, 0, 0) };
        toggle.Click += (_, _) =>
        {
            if (toggle.IsChecked == true) selected.Add(item.Id);
            else selected.Remove(item.Id);
            changed();
        };
        var side = new StackPanel { Orientation = Orientation.Horizontal };
        side.Children.Add(new TextBlock { Text = FileSizeFormatter.Format(item.Bytes), FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center });
        side.Children.Add(toggle);
        return SettingRow.Create(item.Name, item.Note, side, null);
    }

    private async Task CleanAsync(IReadOnlyList<CleanupItem> items)
    {
        var list = string.Join("\n", items.Select(item => $"• {item.Name}: {FileSizeFormatter.Format(item.Bytes)}"));
        var question = $"Apagar estes itens de vez?\n\n{list}\n\nEles não vão para a Lixeira.";
        if (!Confirmation.Ask(owner, question, "Limpeza", true)) return;

        cleanupArea.Children.Clear();
        cleanupArea.Children.Add(Spinner.CreateLine("Limpando…"));
        CleanupResult? result = null;
        await PreferenceGuard.TryAsync(async () => result = await services.Cleanup.CleanAsync(items.Select(item => item.Id).ToList()), this);
        ShowDrives();
        await ShowCleanupAsync(result is null ? "" : Describe(result));
    }

    private static string Describe(CleanupResult result)
    {
        var freed = $"{FileSizeFormatter.Format(result.FreedBytes)} liberados.";
        return result.SkippedFiles == 0 ? freed : $"{freed} {result.SkippedFiles:N0} arquivos em uso ou protegidos ficaram.";
    }
}
