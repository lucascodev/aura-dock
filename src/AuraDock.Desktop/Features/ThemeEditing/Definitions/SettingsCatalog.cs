using AuraDock.Domain.DesktopArea.Grid;
using AuraDock.Domain.Theming.Docking;
using AuraDock.Domain.Theming.Icons;
using AuraDock.Domain.Theming.Launcher;
using AuraDock.Domain.Theming.Panels;
using AuraDock.Domain.Theming.TopBar;
using AuraDock.Domain.Theming.Windowing;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.ThemeEditing.Definitions;

internal static class SettingsCatalog
{
    private const string HeadersTitle = "Header dos apps";

    private const string DesktopTitle = "Área de trabalho";

    public static SettingsSection Desktop => Sections.First(section => section.Title == DesktopTitle);

    public static SettingsSection Headers => Sections.First(section => section.Title == HeadersTitle);

    public static IReadOnlyList<SettingsSection> Sections { get; } =
    [
        new("Tema", "\uE790",
        [
            new ColorSetting("Cor de destaque", t => t.Appearance.AccentColor, (t, v) => t with { Appearance = t.Appearance with { AccentColor = v } }),
            new RangeSetting("Cantos de tudo", 0, 40, 1, "px", t => t.Dock.CornerRadius, (t, v) => t with { Dock = t.Dock with { CornerRadius = v }, Menu = t.Menu with { CornerRadius = Math.Round(v / 2) } }, "Ajusta o dock e os menus de uma vez."),
            ChoiceSetting.Create("Fonte", t => t.Appearance.FontFamily, (t, v) => t with { Appearance = t.Appearance with { FontFamily = v } },
                [("Segoe UI", "Segoe UI Variable Text, Segoe UI"), ("Bahnschrift", "Bahnschrift"), ("Georgia", "Georgia"), ("Consolas", "Consolas")]),
            ChoiceSetting.Create("Estilo dos ícones", t => t.Appearance.IconStyle, (t, v) => t with { Appearance = t.Appearance with { IconStyle = v } },
                [("Originais", IconStyle.Original), ("Coloridos", IconStyle.Vivid), ("Uma cor", IconStyle.SingleColor), ("Vidro", IconStyle.Glass), ("Cinza", IconStyle.Gray)]),
            new ColorSetting("Cor dos ícones", t => t.Appearance.IconColor, (t, v) => t with { Appearance = t.Appearance with { IconColor = v } }, false, "Vale para o estilo Uma cor."),
            new ColorSetting("Cor da borda", t => t.Appearance.BorderColor, (t, v) => t with { Appearance = t.Appearance with { BorderColor = v } }),
            new RangeSetting("Espessura da borda", 0, 6, 1, "px", t => t.Appearance.BorderThickness, (t, v) => t with { Appearance = t.Appearance with { BorderThickness = v } }),
            Percent("Opacidade da borda", t => t.Appearance.BorderOpacity, (t, v) => t with { Appearance = t.Appearance with { BorderOpacity = v } }),
            Percent("Sombra", t => t.Appearance.ShadowOpacity, (t, v) => t with { Appearance = t.Appearance with { ShadowOpacity = v } })
        ]),
        new("Dock", "\uE90E",
        [
            ChoiceSetting.Create("Posição", t => t.Dock.Position, (t, v) => t with { Dock = t.Dock with { Position = v } },
                [("Embaixo", DockPosition.Bottom), ("Esquerda", DockPosition.Left), ("Direita", DockPosition.Right)]),
            ChoiceSetting.Create("Formato na lateral", t => t.Dock.SideShape, (t, v) => t with { Dock = t.Dock with { SideShape = v } },
                [("Do estilo", DockSideShape.Automatic), ("Lateral inteira", DockSideShape.WholeSide), ("Flutuante", DockSideShape.Floating)], "No GNOME, o dock ocupa a lateral inteira."),
            new RangeSetting("Tamanho do ícone", 24, 96, 1, "px", t => t.Dock.IconSize, (t, v) => t with { Dock = t.Dock with { IconSize = v } }),
            new ToggleSetting("Ampliar ao passar o mouse", t => t.Dock.Magnify, (t, v) => t with { Dock = t.Dock with { Magnify = v } }),
            new RangeSetting("Tamanho ampliado", 30, 150, 1, "px", t => t.Dock.MagnifiedSize, (t, v) => t with { Dock = t.Dock with { MagnifiedSize = v } }),
            new RangeSetting("Alcance da ampliação", 60, 300, 5, "px", t => t.Dock.MagnifyRadius, (t, v) => t with { Dock = t.Dock with { MagnifyRadius = v } }),
            new RangeSetting("Espaço entre ícones", 0, 24, 1, "px", t => t.Dock.IconSpacing, (t, v) => t with { Dock = t.Dock with { IconSpacing = v } }),
            new RangeSetting("Cantos", 0, 50, 1, "px", t => t.Dock.CornerRadius, (t, v) => t with { Dock = t.Dock with { CornerRadius = v } }),
            new RangeSetting("Distância da borda", 0, 40, 1, "px", t => t.Dock.EdgeDistance, (t, v) => t with { Dock = t.Dock with { EdgeDistance = v } }),
            new RangeSetting("Desfoque", 0, 100, 1, "px", t => t.Dock.Blur, (t, v) => t with { Dock = t.Dock with { Blur = v } }),
            new ColorSetting("Cor do vidro", t => t.Dock.TintColor, (t, v) => t with { Dock = t.Dock with { TintColor = v } }),
            Percent("Intensidade da cor", t => t.Dock.TintOpacity, (t, v) => t with { Dock = t.Dock with { TintOpacity = v } }),
            ChoiceSetting.Create("Forma do ícone", t => t.Dock.IconShape, (t, v) => t with { Dock = t.Dock with { IconShape = v } },
                [("Arredondado", IconShape.Rounded), ("Círculo", IconShape.Circle), ("Sem fundo", IconShape.None)]),
            ChoiceSetting.Create("Indicador de app aberto", t => t.Dock.Indicator, (t, v) => t with { Dock = t.Dock with { Indicator = v } },
                [("Ponto", IndicatorStyle.Dot), ("Traço", IndicatorStyle.Line), ("Nenhum", IndicatorStyle.None)]),
            new ToggleSetting("Botão Apps no fim", t => t.Dock.LauncherAtEnd, (t, v) => t with { Dock = t.Dock with { LauncherAtEnd = v } }),
            new ToggleSetting("Nome acima do ícone", t => t.Dock.ShowLabels, (t, v) => t with { Dock = t.Dock with { ShowLabels = v } }),
            ChoiceSetting.Create("Clique em app com várias janelas", t => t.Dock.ManyWindows, (t, v) => t with { Dock = t.Dock with { ManyWindows = v } },
                [("Escolher a janela", ManyWindowsAction.Choose), ("Alternar entre elas", ManyWindowsAction.Cycle)]),
            new ToggleSetting("Mostrar apps abertos", t => t.Dock.ShowRunningApps, (t, v) => t with { Dock = t.Dock with { ShowRunningApps = v } }),
            new ToggleSetting("Mostrar janelas minimizadas", t => t.Dock.ShowMinimizedWindows, (t, v) => t with { Dock = t.Dock with { ShowMinimizedWindows = v } }),
            new ToggleSetting("Mostrar lixeira", t => t.Dock.ShowRecycleBin, (t, v) => t with { Dock = t.Dock with { ShowRecycleBin = v } }),
            new ToggleSetting("Ocultar automaticamente", t => t.Dock.AutoHide, (t, v) => t with { Dock = t.Dock with { AutoHide = v } })
        ]),
        new("Animações", "\uE768",
        [
            ChoiceSetting.Create("Ao abrir um app", t => t.Animation.Launch, (t, v) => t with { Animation = t.Animation with { Launch = v } },
                [("Quicar", LaunchAnimation.Bounce), ("Pulsar", LaunchAnimation.Pulse), ("Girar", LaunchAnimation.Spin), ("Nenhuma", LaunchAnimation.None)]),
            new RangeSetting("Altura do quique", 0, 80, 1, "px", t => t.Animation.BounceHeight, (t, v) => t with { Animation = t.Animation with { BounceHeight = v } }),
            new RangeSetting("Repetições", 1, 10, 1, "x", t => t.Animation.Repetitions, (t, v) => t with { Animation = t.Animation with { Repetitions = (int)v } }),
            new RangeSetting("Duração de cada repetição", 100, 1500, 20, "ms", t => t.Animation.RepetitionDurationMs, (t, v) => t with { Animation = t.Animation with { RepetitionDurationMs = (int)v } }),
            new RangeSetting("Suavidade da ampliação", 0, 300, 10, "ms", t => t.Animation.MagnifySmoothingMs, (t, v) => t with { Animation = t.Animation with { MagnifySmoothingMs = (int)v } }),
            ChoiceSetting.Create("Ao minimizar e trazer de volta", t => t.Animation.Minimize, (t, v) => t with { Animation = t.Animation with { Minimize = v } },
                [("Sucção", MinimizeAnimation.Genie), ("Encolher", MinimizeAnimation.Scale), ("Do Windows", MinimizeAnimation.None)], "Enquanto o dock está aberto, substitui a animação do Windows."),
            new RangeSetting("Duração ao minimizar", 150, 1500, 10, "ms", t => t.Animation.MinimizeDurationMs, (t, v) => t with { Animation = t.Animation with { MinimizeDurationMs = (int)v } }),
            new ToggleSetting("Animar ao ampliar e restaurar", t => t.Animation.AnimateZoom, (t, v) => t with { Animation = t.Animation with { AnimateZoom = v } }, "Vale para o botão verde e o menu da barra superior."),
            new RangeSetting("Duração ao ampliar", 80, 800, 10, "ms", t => t.Animation.ZoomDurationMs, (t, v) => t with { Animation = t.Animation with { ZoomDurationMs = (int)v } }),
            ChoiceSetting.Create("Entrada dos menus", t => t.Menu.Entrance, (t, v) => t with { Menu = t.Menu with { Entrance = v } },
                [("Crescer", PopupEntrance.Grow), ("Deslizar", PopupEntrance.Slide), ("Esmaecer", PopupEntrance.Fade), ("Nenhuma", PopupEntrance.None)]),
            new RangeSetting("Duração dos menus", 0, 800, 10, "ms", t => t.Menu.EntranceDurationMs, (t, v) => t with { Menu = t.Menu with { EntranceDurationMs = (int)v } })
        ]),
        new("Barra superior", "\uE75B",
        [
            new RangeSetting("Altura", 20, 50, 1, "px", t => t.TopBar.Height, (t, v) => t with { TopBar = t.TopBar with { Height = v } }),
            ChoiceSetting.Create("Fundo", t => t.TopBar.Background, (t, v) => t with { TopBar = t.TopBar with { Background = v } },
                [("Transparente", BarBackground.Transparent), ("Vidro", BarBackground.Glass), ("Sólido", BarBackground.Solid)]),
            new ColorSetting("Cor do fundo", t => t.TopBar.BackgroundColor, (t, v) => t with { TopBar = t.TopBar with { BackgroundColor = v } }, false, "Vale para o fundo sólido."),
            new ColorSetting("Cor do texto", t => t.TopBar.TextColor, (t, v) => t with { TopBar = t.TopBar with { TextColor = v } }, true),
            new RangeSetting("Tamanho do texto", 10, 20, 1, "px", t => t.TopBar.FontSize, (t, v) => t with { TopBar = t.TopBar with { FontSize = v } }),
            ChoiceSetting.Create("Canto esquerdo", t => t.TopBar.Menu, (t, v) => t with { TopBar = t.TopBar with { Menu = v } },
                [("Menu do sistema", BarMenu.System), ("Atividades", BarMenu.Activities)], "Atividades mostra todas as janelas abertas e a busca."),
            new ToggleSetting("Abrir Atividades ao encostar no canto da tela", t => t.TopBar.HotCorner, (t, v) => t with { TopBar = t.TopBar with { HotCorner = v } }),
            new ToggleSetting("Botões da janela ativa", t => t.TopBar.ShowWindowButtons, (t, v) => t with { TopBar = t.TopBar with { ShowWindowButtons = v } }, "Fechar, minimizar e ampliar a janela em uso."),
            new ToggleSetting("Nome do app ativo", t => t.TopBar.ShowActiveApp, (t, v) => t with { TopBar = t.TopBar with { ShowActiveApp = v } }),
            new ToggleSetting("Ícones dos apps abertos em segundo plano", t => t.TopBar.ShowTray, (t, v) => t with { TopBar = t.TopBar with { ShowTray = v } }, "A bandeja do Windows. Ctrl+clique em um ícone esconde aquele app."),
            new ListSetting("Ícones escondidos", t => t.TopBar.HiddenTrayApps, (t, v) => t with { TopBar = t.TopBar with { HiddenTrayApps = v } }, "Nenhum.", "Clique em um nome para mostrar de novo."),
            new ToggleSetting("Rede e som", t => t.TopBar.ShowNetworkAndSound, (t, v) => t with { TopBar = t.TopBar with { ShowNetworkAndSound = v } }),
            new ToggleSetting("Pesquisa", t => t.TopBar.ShowSearch, (t, v) => t with { TopBar = t.TopBar with { ShowSearch = v } }),
            new ToggleSetting("Ajustes rápidos", t => t.TopBar.ShowQuickSettings, (t, v) => t with { TopBar = t.TopBar with { ShowQuickSettings = v } }),
            new ToggleSetting("Data", t => t.TopBar.ShowDate, (t, v) => t with { TopBar = t.TopBar with { ShowDate = v } }),
            new ToggleSetting("Segundos", t => t.TopBar.ShowSeconds, (t, v) => t with { TopBar = t.TopBar with { ShowSeconds = v } }),
            ChoiceSetting.Create("Relógio", t => t.TopBar.Clock, (t, v) => t with { TopBar = t.TopBar with { Clock = v } },
                [("À direita", ClockPlacement.Right), ("No centro", ClockPlacement.Center)])
        ]),
        new(HeadersTitle, "\uE737",
        [
            new ToggleSetting("Usar o header do Aura Dock nos apps", t => t.Header.Enabled, (t, v) => t with { Header = t.Header with { Enabled = v } }, "Vale enquanto o dock está aberto."),
            ChoiceSetting.Create("Botões", t => t.Header.Buttons, (t, v) => t with { Header = t.Header with { Buttons = v } },
                [("Coloridos", WindowButtonStyle.Colors), ("Símbolos", WindowButtonStyle.Symbols)]),
            new ToggleSetting("Trocar os botões de apps com header próprio", t => t.Header.ReplaceAppButtons, (t, v) => t with { Header = t.Header with { ReplaceAppButtons = v } }, "Navegadores, VS Code, Terminal e outros. Os botões ficam à direita, no lugar dos originais."),
            new ColorSetting("Cor do fundo", t => t.Header.BackgroundColor, (t, v) => t with { Header = t.Header with { BackgroundColor = v } }, true, "Automática segue a aparência clara ou escura de Arquivos."),
            new ColorSetting("Cor do texto", t => t.Header.TextColor, (t, v) => t with { Header = t.Header with { TextColor = v } }, true),
            new RangeSetting("Tamanho do texto", 10, 18, 1, "px", t => t.Header.FontSize, (t, v) => t with { Header = t.Header with { FontSize = v } }),
            new ToggleSetting("Título da janela", t => t.Header.ShowTitle, (t, v) => t with { Header = t.Header with { ShowTitle = v } }),
            new ListSetting("Apps com o header do Windows", t => t.Header.ExcludedApps, (t, v) => t with { Header = t.Header with { ExcludedApps = v } }, "Nenhum.", "Para incluir um app, clique com o botão direito no header dele."),
            new ListSetting("Apps que não podem ficar presos na frente", t => t.Header.UnpinnedApps, (t, v) => t with { Header = t.Header with { UnpinnedApps = v } }, "Nenhum.", "O Aura Dock solta estes apps quando eles cobrem os outros sem você pedir.")
        ]),
        new("Encaixe de janelas", "\uE8A9",
        [
            new ToggleSetting("Usar a barra de encaixe do Aura Dock", t => t.Snap.Enabled, (t, v) => t with { Snap = t.Snap with { Enabled = v } }, "Arraste uma janela até o topo. A do Windows volta quando o dock fecha."),
            new ToggleSetting("Redimensionar janelas vizinhas juntas", t => t.Snap.ResizesTogether, (t, v) => t with { Snap = t.Snap with { ResizesTogether = v } }, "Arraste a borda entre duas janelas lado a lado: uma diminui e a outra cresce."),
            new ToggleSetting("Mostrar onde a janela vai ficar", t => t.Snap.ShowPreview, (t, v) => t with { Snap = t.Snap with { ShowPreview = v } }),
            new RangeSetting("Espaço entre as janelas", 0, 24, 2, "px", t => t.Snap.Gap, (t, v) => t with { Snap = t.Snap with { Gap = v } })
        ]),
        new(DesktopTitle, "\uE7F4",
        [
            new ToggleSetting("Usar a área de trabalho do Aura Dock", t => t.Desktop.Enabled, (t, v) => t with { Desktop = t.Desktop with { Enabled = v } }, "Desligada, os ícones do Windows voltam. Seus arquivos são os mesmos nas duas."),
            new ToggleSetting("Mostrar widgets", t => t.Desktop.ShowWidgets, (t, v) => t with { Desktop = t.Desktop with { ShowWidgets = v } }, "Para incluir ou tirar um, clique com o botão direito no fundo."),
            new ToggleSetting("Usar pilhas", t => t.Desktop.UseStacks, (t, v) => t with { Desktop = t.Desktop with { UseStacks = v } }, "Agrupa os arquivos por tipo. Clique em uma pilha para abrir."),
            ChoiceSetting.Create("Organizar por", t => t.Desktop.Order, (t, v) => t with { Desktop = t.Desktop with { Order = v } },
                [("Livre", DesktopOrder.Free), ("Nome", DesktopOrder.Name), ("Tipo", DesktopOrder.Type), ("Data", DesktopOrder.Modified), ("Tamanho", DesktopOrder.Size)], "Em Livre, cada ícone fica onde você soltar."),
            ChoiceSetting.Create("Começar pela", t => t.Desktop.Side, (t, v) => t with { Desktop = t.Desktop with { Side = v } },
                [("Direita", DesktopSide.Right), ("Esquerda", DesktopSide.Left)]),
            new RangeSetting("Tamanho do ícone", 32, 128, 2, "px", t => t.Desktop.IconSize, (t, v) => t with { Desktop = t.Desktop with { IconSize = v } }),
            new RangeSetting("Espaço entre ícones", 0, 60, 1, "px", t => t.Desktop.Spacing, (t, v) => t with { Desktop = t.Desktop with { Spacing = v } }),
            new RangeSetting("Tamanho do texto", 10, 20, 1, "px", t => t.Desktop.FontSize, (t, v) => t with { Desktop = t.Desktop with { FontSize = v } }),
            new ColorSetting("Cor do texto", t => t.Desktop.TextColor, (t, v) => t with { Desktop = t.Desktop with { TextColor = v } })
        ]),
        new("Menus e painéis", "\uE700",
        [
            new ColorSetting("Cor do fundo", t => t.Menu.BackgroundColor, (t, v) => t with { Menu = t.Menu with { BackgroundColor = v } }),
            Percent("Opacidade do fundo", t => t.Menu.BackgroundOpacity, (t, v) => t with { Menu = t.Menu with { BackgroundOpacity = v } }),
            new ColorSetting("Cor do texto", t => t.Menu.TextColor, (t, v) => t with { Menu = t.Menu with { TextColor = v } }),
            new RangeSetting("Cantos", 0, 30, 1, "px", t => t.Menu.CornerRadius, (t, v) => t with { Menu = t.Menu with { CornerRadius = v } }),
            new RangeSetting("Altura das linhas", 0, 20, 1, "px", t => t.Menu.RowPadding, (t, v) => t with { Menu = t.Menu with { RowPadding = v } }),
            new ToggleSetting("Usar calendário e ajustes do Aura Dock", t => t.Panels.Enabled, (t, v) => t with { Panels = t.Panels with { Enabled = v } }, "Desligado, abre os painéis do Windows."),
            ChoiceSetting.Create("Calendário e notificações", t => t.Panels.Layout, (t, v) => t with { Panels = t.Panels with { Layout = v } },
                [("Um sobre o outro", PanelLayout.Stacked), ("Lado a lado", PanelLayout.SideBySide)]),
            ChoiceSetting.Create("Ajustes rápidos", t => t.Panels.Tiles, (t, v) => t with { Panels = t.Panels with { Tiles = v } },
                [("Cartões", TileStyle.Cards), ("Pílulas", TileStyle.Pills)]),
            new RangeSetting("Largura dos painéis", 270, 500, 5, "px", t => t.Panels.Width, (t, v) => t with { Panels = t.Panels with { Width = v } }),
            ChoiceSetting.Create("Marca do dia atual", t => t.Panels.Today, (t, v) => t with { Panels = t.Panels with { Today = v } },
                [("Círculo", DayMarker.Circle), ("Quadrado", DayMarker.Square)]),
            new ToggleSetting("Notificações no calendário", t => t.Panels.ShowNotifications, (t, v) => t with { Panels = t.Panels with { ShowNotifications = v } }),
            new ToggleSetting("Controle de música", t => t.Panels.ShowMedia, (t, v) => t with { Panels = t.Panels with { ShowMedia = v } }),
            new ToggleSetting("Temporizador de foco", t => t.Panels.ShowFocusTimer, (t, v) => t with { Panels = t.Panels with { ShowFocusTimer = v } }),
            new RangeSetting("Colunas dos ajustes rápidos", 1, 4, 1, "", t => t.Panels.QuickSettingsColumns, (t, v) => t with { Panels = t.Panels with { QuickSettingsColumns = (int)v } })
        ]),
        new("Menu inicial", "\uE71D",
        [
            new ToggleSetting("Usar o menu inicial do Aura Dock", t => t.Launcher.Enabled, (t, v) => t with { Launcher = t.Launcher with { Enabled = v } }, "Desligado, o botão Apps abre o menu Iniciar do Windows."),
            ChoiceSetting.Create("Formato", t => t.Launcher.Layout, (t, v) => t with { Launcher = t.Launcher with { Layout = v } },
                [("Tela cheia", LauncherLayout.FullScreen), ("Painel", LauncherLayout.Panel), ("Lista", LauncherLayout.List)]),
            new RangeSetting("Colunas", 3, 12, 1, "", t => t.Launcher.Columns, (t, v) => t with { Launcher = t.Launcher with { Columns = (int)v } }),
            new RangeSetting("Tamanho do ícone", 32, 120, 2, "px", t => t.Launcher.IconSize, (t, v) => t with { Launcher = t.Launcher with { IconSize = v } }),
            new RangeSetting("Desfoque do fundo", 0, 100, 1, "px", t => t.Launcher.Blur, (t, v) => t with { Launcher = t.Launcher with { Blur = v } }),
            new ToggleSetting("Campo de busca", t => t.Launcher.ShowSearch, (t, v) => t with { Launcher = t.Launcher with { ShowSearch = v } }),
            new ToggleSetting("Botões de energia", t => t.Launcher.ShowPower, (t, v) => t with { Launcher = t.Launcher with { ShowPower = v } })
        ]),
        new("Atalhos", "\uE765",
        [
            new ToggleSetting("Usar a tecla Windows", t => t.Shortcuts.Launcher, (t, v) => t with { Shortcuts = t.Shortcuts with { Launcher = v } }, "Desligado, cada atalho volta a abrir o que o Windows abre."),
            ChoiceSetting.Create("O que a tecla Windows abre", t => t.Shortcuts.WindowsKeyOpens, (t, v) => t with { Shortcuts = t.Shortcuts with { WindowsKeyOpens = v } },
                [("Apps", LauncherTarget.Apps), ("Atividades", LauncherTarget.Overview)]),
            new ToggleSetting("Win+E abre o Arquivos", t => t.Shortcuts.Files, (t, v) => t with { Shortcuts = t.Shortcuts with { Files = v } }),
            new ToggleSetting("Win+I abre as Configurações", t => t.Shortcuts.Settings, (t, v) => t with { Shortcuts = t.Shortcuts with { Settings = v } }),
            new ToggleSetting("Win+A abre os ajustes rápidos", t => t.Shortcuts.QuickSettings, (t, v) => t with { Shortcuts = t.Shortcuts with { QuickSettings = v } }),
            new ToggleSetting("Win+N abre calendário e notificações", t => t.Shortcuts.Notifications, (t, v) => t with { Shortcuts = t.Shortcuts with { Notifications = v } }),
            new ToggleSetting("Win+S abre a busca", t => t.Shortcuts.Search, (t, v) => t with { Shortcuts = t.Shortcuts with { Search = v } }),
            new ToggleSetting("Ctrl+Shift+Esc abre o Gerenciador de Tarefas", t => t.Shortcuts.TaskManager, (t, v) => t with { Shortcuts = t.Shortcuts with { TaskManager = v } })
        ]),
        new("Arquivos", "\uE8B7",
        [
            ChoiceSetting.Create("Aparência", t => t.Files.Mode, (t, v) => t with { Files = t.Files with { Mode = v } },
                [("Escura", ColorMode.Dark), ("Clara", ColorMode.Light)], "Vale também para esta janela. Aparece ao reabrir."),
            new ColorSetting("Cor das pastas", t => t.Files.FolderColor, (t, v) => t with { Files = t.Files with { FolderColor = v } }),
            Percent("Opacidade da janela", t => t.Files.BackgroundOpacity, (t, v) => t with { Files = t.Files with { BackgroundOpacity = v } }),
            new RangeSetting("Tamanho do ícone", 32, 140, 2, "px", t => t.Files.IconSize, (t, v) => t with { Files = t.Files with { IconSize = v } }),
            new ToggleSetting("Mostrar arquivos ocultos", t => t.Files.ShowHidden, (t, v) => t with { Files = t.Files with { ShowHidden = v } })
        ])
    ];

    private static RangeSetting Percent(string label, Func<ShellTheme, double> get, Func<ShellTheme, double, ShellTheme> set) =>
        new(label, 0, 100, 1, "%", theme => Math.Round(get(theme) * 100), (theme, value) => set(theme, value / 100));
}
