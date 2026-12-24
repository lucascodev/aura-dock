using System.Text.RegularExpressions;

namespace AuraDock.UseCases.Terminal.Plugins;

public static class DangerDetector
{
    private static readonly (Regex Pattern, string Warning)[] Rules =
    [
        Create(@"\brm\s+(-\w*\s+)*-\w*(r\w*f|f\w*r)\w*\s+(-\S+\s+)*([""']?(/|~|\*|\.|\$HOME|/mnt/\w|[a-z]:\\?)/?\*?[""']?)(\s|$)", "Apaga uma pasta inteira, sem Lixeira."),
        Create(@"\b(remove-item|ri|rm|del|rd|rmdir)\b(?=.*\s-r(ecurse)?\b)(?=.*\s([""']?([a-z]:\\?|\\|\*|\.|~|\$HOME|\$env:\w+)\*?[""']?)(\s|$))", "Apaga uma pasta inteira, sem Lixeira."),
        Create(@"\b(rd|rmdir|del|erase)\s+(/\w\s+)*/s\b", "Apaga a pasta e tudo o que há dentro, sem Lixeira."),
        Create(@"^\s*format(\.com)?\s+[a-z]:|\bformat-volume\b|\bclear-disk\b|\bmkfs(\.\w+)?\b", "Apaga todo o conteúdo do disco."),
        Create(@"\bdd\s+.*\bof=/dev/", "Grava direto no disco e pode apagar tudo nele."),
        Create(@"\bgit\s+push\b.*(\s--force(?!-with-lease)\b|\s-f\b)", "Substitui o histórico no servidor e pode apagar commits de outras pessoas. A opção --force-with-lease é mais segura."),
        Create(@"\bgit\s+reset\b.*\s--hard\b", "Descarta as mudanças que ainda não viraram commit."),
        Create(@"\bgit\s+clean\b.*\s-\w*f", "Apaga arquivos que ainda não estão no Git."),
        Create(@"\bdocker\s+(system|volume)\s+prune\b.*(\s-a\b|\s--all\b|\s--volumes\b)|\bdocker\s+volume\s+prune\b", "Apaga dados do Docker que não estão em uso agora."),
        Create(@"\bdrop\s+(database|table|schema)\b", "Apaga dados do banco."),
        Create(@"\bwsl(\.exe)?\s+--unregister\b", "Apaga a distribuição do Linux com todos os arquivos dela."),
        Create(@":\(\)\s*\{\s*:\|:&\s*\};:", "Trava o computador criando processos sem parar.")
    ];

    public static string? GetWarning(string command) => Rules.FirstOrDefault(rule => rule.Pattern.IsMatch(command)).Warning;

    private static (Regex, string) Create(string pattern, string warning) => (new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100)), warning);
}
