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
    private static readonly (string Text, CursorShape Shape)[] Cursors = [("Barra", CursorShape.Bar), ("Bloco", CursorShape.Block), ("Sublinhado", CursorShape.Underline)];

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
        Add(new ChoiceRow("Abrir com", () => TerminalProfiles.GetAll(services).Select(profile => CreateItem(profile.Name, TerminalProfiles.GetDefault(services).Id == profile.Id, settings => settings with { DefaultProfile = profile.Id })).ToList(), "Os outros ficam na seta ao lado das abas."));
        foreach (var profile in Settings.CustomProfiles) Add(new ActionRow(profile.Name, "Remover", () => RemoveAsync(profile), $"{profile.Executable} {profile.Arguments}".TrimEnd()));
        Add(new ActionRow("Outro shell ou programa", "Adicionar…", AddProfileAsync, "Por exemplo: ssh usuario@servidor, node ou python."));

        Add(new HeadingRow("Aparência"));
        Add(new ChoiceRow("Cores", () => TerminalScheme.All.Select(scheme => CreateItem(scheme.Name, Settings.Scheme == scheme.Name, settings => settings with { Scheme = scheme.Name })).ToList()));
        Add(new ChoiceRow("Fonte", CreateFonts));
        Add(new SliderRow("Tamanho do texto", 8, 32, "px", () => Settings.FontSize, value => services.Preferences.Edit(settings => settings with { FontSize = value })));
        Add(new SliderRow("Opacidade da janela", 50, 100, "%", () => Math.Round(Settings.Opacity * 100), value => services.Preferences.Edit(settings => settings with { Opacity = value / 100 })));
        Add(new ChoiceRow("Cursor", () => Cursors.Select(cursor => CreateItem(cursor.Text, Settings.Cursor == cursor.Shape, settings => settings with { Cursor = cursor.Shape })).ToList()));
        Add(CreateSwitch("Cursor piscando", settings => settings.CursorBlinks, (settings, value) => settings with { CursorBlinks = value }));

        Add(new HeadingRow("Uso"));
        Add(CreateSwitch("Copiar ao selecionar", settings => settings.CopiesOnSelect, (settings, value) => settings with { CopiesOnSelect = value }));
        Add(CreateSwitch("Usar em \"Abrir no Terminal\"", settings => settings.OpensFromFiles, (settings, value) => settings with { OpensFromFiles = value }, "Desligado, Arquivos e área de trabalho abrem o Terminal do Windows."));
        Add(new ActionRow("Histórico de comandos", "Apagar…", ClearHistoryAsync, "Usado nas sugestões e na busca. Comandos com senha ou chave não são guardados."));
    }

    private IReadOnlyList<ChoiceItem> CreateFonts()
    {
        var installed = System.Windows.Media.Fonts.SystemFontFamilies.Select(family => family.Source).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var current = Settings.FontFamily.Split(',')[0].Trim();
        return FontFamilies.Append(current).Distinct().Where(installed.Contains).Select(name => CreateItem(name, name == current, settings => settings with { FontFamily = $"{name}, Consolas" })).ToList();
    }

    private Task AddProfileAsync()
    {
        var name = new TextPromptWindow("Nome do shell", "", theme, "Exemplo: Servidor") { Owner = owner };
        if (name.ShowDialog() != true || name.Value.Length == 0) return Task.CompletedTask;
        var command = new TextPromptWindow("Comando que abre", "", theme, "Exemplo: ssh usuario@servidor") { Owner = owner };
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
        var question = "Apagar o histórico do terminal do Aura Dock?\n\nO histórico do PowerShell e do Bash continua onde está.";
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
