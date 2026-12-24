using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Layout;
using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.Desktop.Features.Terminal;
using AuraDock.Domain.Terminal.Screen;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Terminal.Options;
using AuraDock.UseCases.Terminal.Plugins;
using AuraDock.UseCases.Terminal.Shells;

namespace AuraDock.Desktop.Features.Preferences.Terminal;

internal sealed class TerminalPreferencesView : StackPanel
{
    private static readonly string[] FontFamilies = ["Cascadia Mono", "Cascadia Code", "Consolas", "JetBrains Mono", "Fira Code", "Lucida Console"];
    private static readonly (string Text, CursorShape Shape)[] Cursors = [(T("Bar"), CursorShape.Bar), (T("Block"), CursorShape.Block), (T("Underline"), CursorShape.Underline)];

    private readonly TerminalServices services;
    private readonly ShellTheme theme;
    private readonly Window owner;

    public TerminalPreferencesView(TerminalServices services, ShellTheme theme, Window owner)
    {
        this.services = services;
        this.theme = theme;
        this.owner = owner;
        Render();
    }

    private TerminalSettings Settings => services.Preferences.Settings;

    private void Render()
    {
        Children.Clear();
        Add(new HeadingRow("Plugins"));
        foreach (var plugin in TerminalPlugin.All) Add(CreateSwitch(plugin.Name, settings => settings.IsEnabled(plugin.Id), (settings, value) => settings.SetEnabled(plugin.Id, value), plugin.Description));

        Add(new HeadingRow("Shells"));
        Add(new ChoiceRow(T("Open with"), () => TerminalProfiles.GetAll(services).Select(profile => CreateItem(profile.Name, TerminalProfiles.GetDefault(services).Id == profile.Id, settings => settings with { DefaultProfile = profile.Id })).ToList(), T("The others are in the arrow beside the tabs.")));
        foreach (var profile in Settings.CustomProfiles) Add(new ActionRow(profile.Name, T("Remove"), () => RemoveAsync(profile), $"{profile.Executable} {profile.Arguments}".TrimEnd()));
        Add(new ActionRow(T("Another shell or program"), T("Add…"), AddProfileAsync, T("For example: ssh user@server, node or python.")));

        Add(new HeadingRow(T("Appearance")));
        Add(new ChoiceRow(T("Colors"), () => TerminalScheme.All.Select(scheme => CreateItem(scheme.Title, Settings.Scheme == scheme.Name, settings => settings with { Scheme = scheme.Name })).ToList()));
        Add(new ChoiceRow(T("Font"), CreateFonts));
        Add(new SliderRow(T("Text size"), 8, 32, "px", () => Settings.FontSize, value => services.Preferences.Edit(settings => settings with { FontSize = value })));
        Add(new SliderRow(T("Window opacity"), 50, 100, "%", () => Math.Round(Settings.Opacity * 100), value => services.Preferences.Edit(settings => settings with { Opacity = value / 100 })));
        Add(new ChoiceRow("Cursor", () => Cursors.Select(cursor => CreateItem(cursor.Text, Settings.Cursor == cursor.Shape, settings => settings with { Cursor = cursor.Shape })).ToList()));
        Add(CreateSwitch(T("Blinking cursor"), settings => settings.CursorBlinks, (settings, value) => settings with { CursorBlinks = value }));

        Add(new HeadingRow(T("Usage")));
        Add(CreateSwitch(T("Copy when selecting"), settings => settings.CopiesOnSelect, (settings, value) => settings with { CopiesOnSelect = value }));
        Add(CreateSwitch(T("Use in \"Open in Terminal\""), settings => settings.OpensFromFiles, (settings, value) => settings with { OpensFromFiles = value }, T("When off, Files and the desktop open Windows Terminal.")));
        Add(new ActionRow(T("Command history"), T("Delete…"), ClearHistoryAsync, T("Used in the suggestions and in the search. Commands with a password or key are not kept.")));
    }

    private IReadOnlyList<ChoiceItem> CreateFonts()
    {
        var installed = System.Windows.Media.Fonts.SystemFontFamilies.Select(family => family.Source).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var current = Settings.FontFamily.Split(',')[0].Trim();
        return FontFamilies.Append(current).Distinct().Where(installed.Contains).Select(name => CreateItem(name, name == current, settings => settings with { FontFamily = $"{name}, Consolas" })).ToList();
    }

    private Task AddProfileAsync()
    {
        var name = new TextPromptWindow(T("Name of the shell"), "", theme, T("Example: Server")) { Owner = owner };
        if (name.ShowDialog() != true || name.Value.Length == 0) return Task.CompletedTask;
        var command = new TextPromptWindow(T("Command that opens it"), "", theme, T("Example: ssh user@server")) { Owner = owner };
        if (command.ShowDialog() != true || command.Value.Length == 0) return Task.CompletedTask;
        var profile = TerminalProfile.FromCommand(name.Value, command.Value);
        services.Preferences.Edit(settings => settings with { CustomProfiles = [.. settings.CustomProfiles.Where(known => known.Id != profile.Id), profile] });
        RenderLater();
        return Task.CompletedTask;
    }

    private Task RemoveAsync(TerminalProfile profile)
    {
        services.Preferences.Edit(settings => settings with { CustomProfiles = settings.CustomProfiles.Where(known => known.Id != profile.Id).ToList() });
        RenderLater();
        return Task.CompletedTask;
    }

    private Task ClearHistoryAsync()
    {
        var question = T("Delete the history of the Aura Dock terminal?\n\nThe history of PowerShell and Bash stays where it is.");
        if (Confirmation.Ask(owner, question, "Terminal", true)) services.History.Clear();
        return Task.CompletedTask;
    }

    private SwitchRow CreateSwitch(string label, Func<TerminalSettings, bool> read, Func<TerminalSettings, bool, TerminalSettings> write, string note = "") =>
        SwitchRow.Create(label, () => read(Settings), value => services.Preferences.Edit(settings => write(settings, value)), note);

    private ChoiceItem CreateItem(string text, bool isSelected, Func<TerminalSettings, TerminalSettings> change) => new(text, isSelected, () =>
    {
        services.Preferences.Edit(change);
        return Task.CompletedTask;
    });

    // The button that was clicked still has work to do before it can leave the page.
    private void RenderLater() => Dispatcher.BeginInvoke(Render, DispatcherPriority.Background);

    private void Add(PreferenceRow row) => Children.Add(PreferenceRowFactory.Create(row));
}
