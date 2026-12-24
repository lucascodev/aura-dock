using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Layout;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Computer.Connectivity.Bluetooth;
using AuraDock.UseCases.Computer.Connectivity.Radios;

namespace AuraDock.Desktop.Features.Preferences.Connectivity.Bluetooth;

internal sealed class BluetoothView : StackPanel
{
    private static readonly TimeSpan SearchTime = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan RefreshInterval = TimeSpan.FromSeconds(3);

    private readonly IBluetoothDevices devices;
    private readonly IRadioControl radios;
    private readonly ShellTheme theme;
    private readonly Window owner;
    private readonly RowCard pairedCard = new();
    private readonly RowCard foundCard = new();
    private readonly SearchProgress progress = new();
    private readonly TextBlock hint = new() { FontSize = 12, Opacity = 0.7, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(2, 0, 0, 10) };
    private readonly StackPanel searchArea = new();
    private readonly ContentControl searchButton = new() { Focusable = false };
    private readonly DispatcherTimer refreshing = new() { Interval = RefreshInterval };
    private readonly DispatcherTimer searchEnd = new() { Interval = SearchTime };

    // What is happening with each device, or why the last attempt failed.
    private readonly Dictionary<string, string> busy = [];
    private readonly Dictionary<string, string> problems = [];
    private IReadOnlyList<BluetoothItem> paired = [];
    private IReadOnlyList<BluetoothItem> found = [];
    private IDisposable? search;
    private bool? isOn;
    private bool isReading;
    private bool hasRead;

    public BluetoothView(IBluetoothDevices devices, IRadioControl radios, ShellTheme theme, Window owner)
    {
        this.devices = devices;
        this.radios = radios;
        this.theme = theme;
        this.owner = owner;

        var header = new DockPanel { Margin = new Thickness(2, 10, 0, 8) };
        DockPanel.SetDock(searchButton, System.Windows.Controls.Dock.Right);
        header.Children.Add(searchButton);
        header.Children.Add(new TextBlock { Text = "Adicionar aparelho", FontWeight = FontWeights.Bold, FontSize = 15, VerticalAlignment = VerticalAlignment.Center });
        searchArea.Children.Add(header);
        searchArea.Children.Add(hint);
        searchArea.Children.Add(progress);
        searchArea.Children.Add(foundCard);

        Children.Add(pairedCard);
        Children.Add(searchArea);
        refreshing.Tick += async (_, _) => await ReadAsync();
        searchEnd.Tick += (_, _) => StopSearch();
        Loaded += async (_, _) =>
        {
            refreshing.Start();
            await ReadAsync();
        };
        Unloaded += (_, _) =>
        {
            refreshing.Stop();
            StopSearch();
        };
        Render();
    }

    // Repeated while the page is open, so that a device that is turned on shows up by itself.
    private async Task ReadAsync()
    {
        if (isReading) return;
        isReading = true;
        try
        {
            var state = (await radios.GetAsync()).FirstOrDefault(radio => radio.Type == RadioType.Bluetooth)?.IsOn;
            var current = state == true ? await devices.GetPairedAsync() : [];
            if (hasRead && state == isOn && current.SequenceEqual(paired)) return;
            hasRead = true;
            isOn = state;
            paired = current;
            foreach (var item in paired.Where(item => item.IsConnected)) problems.Remove(item.Name);
            if (isOn != true) StopSearch();
            Render();
        }
        finally
        {
            isReading = false;
        }
    }

    private void Render()
    {
        RenderPaired();
        RenderSearch();
    }

    private void RenderPaired()
    {
        pairedCard.Children.Clear();
        if (!hasRead) pairedCard.Children.Add(Spinner.CreateLine("Procurando aparelhos conectados e pareados…"));
        else if (isOn is null) pairedCard.Children.Add(CreateNote("Este PC não tem Bluetooth, ou o adaptador está desconectado."));
        else if (isOn == false) pairedCard.Children.Add(SettingRow.Create("O Bluetooth está desligado", "", CreateButton("Ligar", TurnOnAsync, true), null));
        else if (paired.Count == 0) pairedCard.Children.Add(CreateNote("Nenhum aparelho pareado. Procure um abaixo."));
        else foreach (var item in paired) pairedCard.Children.Add(CreatePaired(item));
    }

    private Border CreatePaired(BluetoothItem item)
    {
        if (busy.TryGetValue(item.Name, out var action)) return BluetoothRow.Create(item, action, new Spinner());
        var status = problems.TryGetValue(item.Name, out var problem) ? problem : Describe(item);
        var remove = new Button { Content = "\uE74D", ToolTip = $"Remover {item.Name}", Style = (Style)Application.Current.FindResource("ToolButton") };
        remove.Click += async (_, _) => await RemoveAsync(item);
        if (!item.CanConnect) return BluetoothRow.Create(item, status, remove);
        var link = item.IsConnected
            ? CreateButton("Desconectar", () => ChangeLinkAsync(item, false))
            : CreateButton("Conectar", () => ChangeLinkAsync(item, true), true);
        return BluetoothRow.Create(item, status, link, remove);
    }

    private static string Describe(BluetoothItem item)
    {
        if (item.IsConnected) return "Conectado";
        return item.CanConnect ? "Não conectado" : "Não conectado. Ligue o aparelho e ele conecta sozinho.";
    }

    private void RenderSearch()
    {
        searchArea.Visibility = isOn == true ? Visibility.Visible : Visibility.Collapsed;
        var isSearching = search is not null;
        searchButton.Content = isSearching ? CreateSearching() : CreateButton("Procurar", StartSearch, true);
        hint.Text = isSearching
            ? found.Count == 0 ? "Procurando… Os aparelhos aparecem aqui assim que respondem." : "Procurando mais…"
            : "Deixe o aparelho em modo de pareamento, normalmente segurando o botão de Bluetooth até a luz piscar.";

        foundCard.Children.Clear();
        foreach (var item in found.Where(item => paired.All(known => known.Name != item.Name))) foundCard.Children.Add(CreateFound(item));
    }

    private StackPanel CreateSearching()
    {
        var content = new StackPanel { Orientation = Orientation.Horizontal };
        content.Children.Add(new Spinner { Margin = new Thickness(0, 0, 10, 0) });
        content.Children.Add(CreateButton("Parar", StopSearch));
        return content;
    }

    private Border CreateFound(BluetoothItem item)
    {
        if (busy.TryGetValue(item.Name, out var action)) return BluetoothRow.Create(item, action, new Spinner());
        return BluetoothRow.Create(item, problems.GetValueOrDefault(item.Name, "Pronto para parear"), CreateButton("Parear", () => PairAsync(item), true));
    }

    private void StartSearch()
    {
        found = [];
        try
        {
            search = devices.Search(items => Dispatcher.BeginInvoke(() =>
            {
                if (search is null || items.SequenceEqual(found)) return;
                found = items;
                RenderSearch();
            }));
        }
        catch (Exception exception) when (PreferenceGuard.IsExpected(exception))
        {
            hint.Text = $"A busca não começou: {exception.Message}";
            return;
        }
        progress.Start(SearchTime);
        searchEnd.Start();
        RenderSearch();
    }

    // The devices found stay on screen, ready to pair.
    private void StopSearch()
    {
        if (search is null) return;
        search.Dispose();
        search = null;
        searchEnd.Stop();
        progress.Stop();
        RenderSearch();
        if (found.Count == 0) hint.Text = "Nenhum aparelho novo respondeu. Confira se ele está em modo de pareamento e procure de novo.";
    }

    private Task ChangeLinkAsync(BluetoothItem item, bool isConnected) => WorkAsync(item, isConnected ? "Conectando…" : "Desconectando…", async () =>
    {
        var isDone = isConnected ? await devices.ConnectAsync(item) : await devices.DisconnectAsync(item);
        if (isDone) return "";
        return isConnected ? "Não respondeu. Veja se está ligado, por perto e livre de outro aparelho." : "Não desconectou. Tente de novo.";
    });

    // Searching while pairing makes many devices fail.
    private Task PairAsync(BluetoothItem item)
    {
        StopSearch();
        return WorkAsync(item, "Pareando…", async () => await devices.PairAsync(item, AskAsync) ? "" : "Não aceitou. Deixe em modo de pareamento e tente de novo.");
    }

    private async Task RemoveAsync(BluetoothItem item)
    {
        var question = $"Remover {item.Name}? Para usar de novo, será preciso parear.";
        if (!Confirmation.Ask(owner, question, "Remover aparelho")) return;
        await WorkAsync(item, "Removendo…", async () =>
        {
            await devices.RemoveAsync(item);
            return "";
        });
    }

    private async Task WorkAsync(BluetoothItem item, string description, Func<Task<string>> work)
    {
        problems.Remove(item.Name);
        busy[item.Name] = description;
        Render();
        var problem = "";
        try
        {
            problem = await work();
        }
        catch (Exception exception) when (PreferenceGuard.IsExpected(exception))
        {
            problem = exception.Message;
        }
        busy.Remove(item.Name);
        if (problem.Length > 0) problems[item.Name] = problem;
        await ReadAsync();
        Render();
    }

    private async Task TurnOnAsync()
    {
        await radios.SetAsync(RadioType.Bluetooth, true);
        await ReadAsync();
    }

    // The question comes from a thread of Windows.
    private Task<string?> AskAsync(PairingQuestion question) => Dispatcher.InvokeAsync(() =>
    {
        if (question.AsksForCode)
        {
            var prompt = new TextPromptWindow($"Código de {question.DeviceName}", "", theme, "Código mostrado no aparelho") { Owner = owner };
            return prompt.ShowDialog() == true ? prompt.Value : null;
        }
        var message = $"O código {question.Code} aparece em {question.DeviceName}?\n\nSe for um teclado, digite este código nele.";
        return MessageBox.Show(owner, message, "Parear aparelho", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes ? "" : null;
    }).Task;

    private static Button CreateButton(string text, Func<Task> execute, bool isMain = false) => CreateButton(text, async void () => await execute(), isMain);

    private static Button CreateButton(string text, Action execute, bool isMain = false)
    {
        var button = PillButton.Create(text, execute, isMain);
        button.Margin = new Thickness(0);
        return button;
    }

    private static TextBlock CreateNote(string text) => new() { Text = text, Opacity = 0.7, TextWrapping = TextWrapping.Wrap };
}
