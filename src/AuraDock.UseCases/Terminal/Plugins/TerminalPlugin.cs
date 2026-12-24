namespace AuraDock.UseCases.Terminal.Plugins;

public sealed record TerminalPlugin(string Id, string Name, string Description)
{
    public const string Syntax = "syntax";
    public const string Suggestions = "suggestions";
    public const string HistorySearch = "history";
    public const string Typos = "typos";
    public const string Danger = "danger";
    public const string Paste = "paste";
    public const string Marks = "marks";
    public const string Git = "git";
    public const string Links = "links";
    public const string LongCommands = "longCommands";

    public static IReadOnlyList<TerminalPlugin> All { get; } =
    [
        new(Syntax, "Cores no comando", "Comando, opções, textos e variáveis com cores diferentes enquanto você digita. Comando conhecido fica verde."),
        new(Suggestions, "Sugestões automáticas", "Mostra em cinza o resto de um comando já usado. Seta para a direita aceita tudo, Ctrl + seta aceita uma palavra."),
        new(HistorySearch, "Busca no histórico", "Ctrl+R abre uma lista dos comandos de todos os shells."),
        new(Typos, "Você quis dizer", "Sugere o comando certo quando o digitado não existe."),
        new(Danger, "Aviso de comando perigoso", "Pede confirmação antes de apagar tudo, formatar um disco ou forçar um push."),
        new(Paste, "Aviso ao colar várias linhas", "Mostra o texto antes, porque cada linha colada pode virar um comando."),
        new(Marks, "Marcas de resultado", "Um ponto verde ou vermelho ao lado de cada comando. Ctrl + seta para cima e para baixo pula entre eles."),
        new(Git, "Barra com pasta e Git", "Pasta atual, branch, mudanças e quanto tempo levou o último comando."),
        new(Links, "Links clicáveis", "Ctrl + clique abre endereços da web e arquivos."),
        new(LongCommands, "Aviso de comando demorado", "Avisa quando um comando longo termina e você está em outra janela.")
    ];
}
