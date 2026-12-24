using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Features.Preferences.Rows;

namespace AuraDock.Desktop.Features.Preferences.Layout;

internal static class PreferenceRowFactory
{
    private static readonly TimeSpan SpinnerDelay = TimeSpan.FromMilliseconds(200);
    private static readonly TimeSpan SliderDelay = TimeSpan.FromMilliseconds(120);

    public static FrameworkElement Create(PreferenceRow row) => row switch
    {
        HeadingRow heading => new TextBlock { Text = heading.Label, FontWeight = FontWeights.Bold, FontSize = 15, Margin = new Thickness(2, 14, 0, 8) },
        InformationRow information => SettingRow.Create(information.Label, "", CreateValue(information.Value), null),
        ActionRow action => CreateAction(action),
        SwitchRow option => CreateSwitch(option),
        SliderRow slider => CreateSlider(slider),
        ChoiceRow choice => CreateChoice(choice),
        LiveRows live => CreateLive(live),
        ViewRow view => view.Create(),
        _ => throw new NotSupportedException(row.GetType().Name)
    };

    private static StackPanel CreateLive(LiveRows rows)
    {
        var view = new StackPanel();
        view.Loaded += async (_, _) => await ShowAsync();
        return view;

        async Task ShowAsync()
        {
            if (view.Children.Count == 0)
            {
                var card = new RowCard();
                card.Children.Add(Spinner.CreateLine(rows.Waiting ?? T("Loading…")));
                view.Children.Add(card);
            }
            IReadOnlyList<PreferenceRow> current = [];
            await PreferenceGuard.TryAsync(async () => current = await rows.Read(() => view.Dispatcher.BeginInvoke(ShowAsync)), view);
            view.Children.Clear();
            RowCards.Fill(view, current);
        }
    }

    private static TextBox CreateValue(string value)
    {
        // A borderless text box allows selecting and copying an address or version.
        var text = new TextBox
        {
            Text = value,
            IsReadOnly = true,
            TextAlignment = TextAlignment.Right,
            TextWrapping = TextWrapping.Wrap,
            MaxWidth = 380,
            Background = System.Windows.Media.Brushes.Transparent,
            BorderThickness = new Thickness(0),
            Opacity = 0.75
        };
        text.SetResourceReference(Control.ForegroundProperty, "Ink");
        return text;
    }

    private static Border CreateAction(ActionRow row)
    {
        var spinner = new Spinner { Margin = new Thickness(0, 0, 10, 0), Visibility = Visibility.Collapsed };
        Button? button = null;
        button = PillButton.Create(row.ButtonText, async () =>
        {
            button!.IsEnabled = false;
            // A quick action would only make the spinner blink.
            var delay = new DispatcherTimer { Interval = SpinnerDelay };
            delay.Tick += (_, _) =>
            {
                delay.Stop();
                spinner.Visibility = Visibility.Visible;
            };
            delay.Start();
            await PreferenceGuard.TryAsync(row.Execute, button);
            delay.Stop();
            spinner.Visibility = Visibility.Collapsed;
            button.IsEnabled = true;
        });
        button.Margin = new Thickness(0);
        var side = new StackPanel { Orientation = Orientation.Horizontal };
        side.Children.Add(spinner);
        side.Children.Add(button);
        return SettingRow.Create(row.Label, row.Note, side, null);
    }

    private static Border CreateSwitch(SwitchRow row)
    {
        var toggle = new CheckBox { Style = (Style)Application.Current.FindResource("Switch"), IsEnabled = false };
        var view = SettingRow.Create(row.Label, row.Note, toggle, null);
        toggle.Click += async (_, _) =>
        {
            var wanted = toggle.IsChecked == true;
            toggle.IsEnabled = false;
            await PreferenceGuard.TryAsync(() => row.Write(wanted), toggle);
            await ShowAsync();
        };
        view.Loaded += async (_, _) => await ShowAsync();
        return view;

        // Reading again after a change shows what Windows really accepted.
        async Task ShowAsync()
        {
            bool? value = null;
            await PreferenceGuard.TryAsync(async () => value = await row.Read(), toggle);
            view.Visibility = value is null ? Visibility.Collapsed : Visibility.Visible;
            toggle.IsChecked = value;
            toggle.IsEnabled = value is not null;
        }
    }

    private static Border CreateSlider(SliderRow row)
    {
        var output = new TextBlock { FontWeight = FontWeights.SemiBold };
        var slider = new Slider { Minimum = row.Minimum, Maximum = row.Maximum, TickFrequency = 1, SmallChange = 1, LargeChange = 5, IsSnapToTickEnabled = true, IsMoveToPointEnabled = true, IsEnabled = false, Margin = new Thickness(0, 6, 0, 0) };
        var view = SettingRow.Create(row.Label, row.Note, output, slider);
        var timer = new DispatcherTimer { Interval = SliderDelay };
        var isReady = false;
        var isWriting = false;

        slider.ValueChanged += (_, arguments) =>
        {
            output.Text = $"{arguments.NewValue:0}{row.Unit}";
            if (isReady && !timer.IsEnabled) timer.Start();
        };
        // Some monitors take a while to accept each value, so only the latest one is sent.
        timer.Tick += async (_, _) =>
        {
            if (isWriting) return;
            timer.Stop();
            isWriting = true;
            var value = slider.Value;
            await PreferenceGuard.TryAsync(() => Task.Run(() => row.Write(value)), slider);
            isWriting = false;
        };
        view.Loaded += async (_, _) =>
        {
            isReady = false;
            double? value = null;
            await PreferenceGuard.TryAsync(async () => value = await Task.Run(row.Read), slider);
            view.Visibility = value is null ? Visibility.Collapsed : Visibility.Visible;
            if (value is null) return;
            slider.Value = value.Value;
            output.Text = $"{slider.Value:0}{row.Unit}";
            slider.IsEnabled = true;
            isReady = true;
        };
        return view;
    }

    private static Border CreateChoice(ChoiceRow row)
    {
        var options = new WrapPanel { Margin = new Thickness(0, 8, 0, -6) };
        var view = SettingRow.Create(row.Label, row.Note, null, options);
        view.Loaded += async (_, _) => await ShowAsync();
        return view;

        async Task ShowAsync()
        {
            IReadOnlyList<ChoiceItem> items = [];
            await PreferenceGuard.TryAsync(async () => items = await Task.Run(row.Read), options);
            view.Visibility = items.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
            options.Children.Clear();
            foreach (var item in items)
            {
                options.Children.Add(PillButton.Create(item.Text, async () =>
                {
                    await PreferenceGuard.TryAsync(item.Select, options);
                    await ShowAsync();
                }, item.IsSelected));
            }
        }
    }
}
