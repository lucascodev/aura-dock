using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.Desktop.Features.Preferences.Storage;
using AuraDock.UseCases.Computer.Graphics;
using AuraDock.UseCases.Computer.Switches;
using AuraDock.UseCases.Files.Locations;
using AuraDock.UseCases.Files.Transfer;

namespace AuraDock.Desktop.Features.Preferences.Games;

internal sealed class GamesPage(IGraphicsOptions options, IPersonalFolders personalFolders, IFileTransfer transfer, PageContext page) : IPreferencePage
{
    private readonly GraphicsRows graphics = new(options, page.Owner);
    private readonly FolderRows folders = new(personalFolders, transfer, page.Owner);

    public PreferencePage Create() => new("Jogos", "\uE7FC", "#30D158", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        page.CreateSwitch("Modo de Jogo", WindowsSwitch.GameMode, "Dá prioridade ao jogo aberto."),
        page.CreateSwitch("Botão do controle abre a Game Bar", WindowsSwitch.GameBarButton),
        CreateGraphics("Otimizar jogos em janela", GraphicsOption.WindowedGames, "Menos atraso. Vale depois de reabrir o jogo."),
        CreateGraphics("Taxa de atualização variável", GraphicsOption.VariableRefreshRate, "Só faz efeito em monitores compatíveis."),
        new HeadingRow("Gravação"),
        page.CreateSwitch("Permitir gravar jogos", WindowsSwitch.GameCapture, "Win+Alt+R grava."),
        page.CreateSwitch("Gravar sempre em segundo plano", WindowsSwitch.BackgroundRecording, "Guarda os últimos momentos do jogo e pesa no desempenho."),
        page.CreateSwitch("Gravar o som", WindowsSwitch.RecordingSound),
        page.CreateSwitch("Mostrar o ponteiro na gravação", WindowsSwitch.RecordingCursor),
        folders.CreateCaptures(),
        ..graphics.Create(),
        new HeadingRow("Mais opções"),
        page.Link("Qualidade das gravações", "gaming-gamedvr")
    ];

    private SwitchRow CreateGraphics(string label, GraphicsOption option, string note) =>
        SwitchRow.Create(label, () => options.Get(option), value => options.Set(option, value), note);
}
