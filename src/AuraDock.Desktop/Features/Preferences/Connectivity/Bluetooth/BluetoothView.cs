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
        header.Children.Add(new TextBlock { Text = T("Add device"), FontWeight = FontWeights.Bold, FontSize = 15, VerticalAlignment = VerticalAlignment.Center });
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
        if (!hasRead) pairedCard.Children.Add(Spinner.CreateLine(T("Looking for connected and paired devices…")));
        else if (isOn is null) pairedCard.Children.Add(CreateNote(T("This PC has no Bluetooth, or the adapter is disconnected.")));
        else if (isOn == false) pairedCard.Children.Add(SettingRow.Create(T("Bluetooth is off"), "", CreateButton(T("Turn on"), TurnOnAsync, true), null));
        else if (paired.Count == 0) pairedCard.Children.Add(CreateNote(T("No paired devices. Look for one below.")));
        else foreach (var item in paired) pairedCard.Children.Add(CreatePaired(item));
    }

    private Border CreatePaired(BluetoothItem item)
    {
        if (busy.TryGetValue(item.Name, out var action)) return BluetoothRow.Create(item, action, new Spinner());
        var status = problems.TryGetValue(item.Name, out var problem) ? problem : Describe(item);
        var remove = new Button { Content = "\uE74D", ToolTip = T($"Remove {item.Name}"), Style = (Style)Application.Current.FindResource("ToolButton") };
        remove.Click += async (_, _) => await RemoveAsync(item);
        if (!item.CanConnect) return BluetoothRow.Create(item, status, remove);
        var link = item.IsConnected
            ? CreateButton(T("Disconnect"), () => ChangeLinkAsync(item, false))
            : CreateButton(T("Connect"), () => ChangeLinkAsync(item, true), true);
        return BluetoothRow.Create(item, status, link, remove);
    }

    private static string Describe(BluetoothItem item)
    {
        if (item.IsConnected) return T("Connected");
        return item.CanConnect ? T("Not connected") : T("Not connected. Turn on the device and it connects by itself.");
    }

    private void RenderSearch()
    {
        searchArea.Visibility = isOn == true ? Visibility.Visible : Visibility.Collapsed;
        var isSearching = search is not null;
        searchButton.Content = isSearching ? CreateSearching() : CreateButton(T("Find"), StartSearch, true);
        hint.Text = isSearching
            ? found.Count == 0 ? T("Searching… The devices appear here as soon as they answer.") : T("Searching for more…")
            : T("Put the device in pairing mode, usually by holding the Bluetooth button until the light blinks.");

        foundCard.Children.Clear();
        foreach (var item in found.Where(item => paired.All(known => known.Name != item.Name))) foundCard.Children.Add(CreateFound(item));
    }

    private StackPanel CreateSearching()
    {
        var content = new StackPanel { Orientation = Orientation.Horizontal };
        content.Children.Add(new Spinner { Margin = new Thickness(0, 0, 10, 0) });
        content.Children.Add(CreateButton(T("Stop"), StopSearch));
        return content;
    }

    private Border CreateFound(BluetoothItem item)
    {
        if (busy.TryGetValue(item.Name, out var action)) return BluetoothRow.Create(item, action, new Spinner());
        return BluetoothRow.Create(item, problems.GetValueOrDefault(item.Name, T("Ready to pair")), CreateButton(T("Pair"), () => PairAsync(item), true));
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
            hint.Text = T($"The search did not start: {exception.Message}");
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
        if (found.Count == 0) hint.Text = T("No new device answered. Check that it is in pairing mode and search again.");
    }

    private Task ChangeLinkAsync(BluetoothItem item, bool isConnected) => WorkAsync(item, isConnected ? T("Connecting…") : T("Disconnecting…"), async () =>
    {
        var isDone = isConnected ? await devices.ConnectAsync(item) : await devices.DisconnectAsync(item);
        if (isDone) return "";
        return isConnected ? T("It did not answer. Check that it is on, nearby and not in use by another device.") : T("It did not disconnect. Try again.");
    });

    // Searching while pairing makes many devices fail.
    private Task PairAsync(BluetoothItem item)
    {
        StopSearch();
        return WorkAsync(item, T("Pairing…"), async () => await devices.PairAsync(item, AskAsync) ? "" : T("It did not accept. Put it in pairing mode and try again."));
    }

    private async Task RemoveAsync(BluetoothItem item)
    {
        var question = T($"Remove {item.Name}? To use it again, you will have to pair it.");
        if (!Confirmation.Ask(owner, question, T("Remove device"))) return;
        await WorkAsync(item, T("Removing…"), async () =>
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
            var prompt = new TextPromptWindow(T($"Code of {question.DeviceName}"), "", theme, T("Code shown on the device")) { Owner = owner };
            return prompt.ShowDialog() == true ? prompt.Value : null;
        }
        var message = T($"Does the code {question.Code} appear on {question.DeviceName}?\n\nIf it is a keyboard, type this code on it.");
        return MessageBox.Show(owner, message, T("Pair device"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes ? "" : null;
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
