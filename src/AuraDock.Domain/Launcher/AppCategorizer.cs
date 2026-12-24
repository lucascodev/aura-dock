namespace AuraDock.Domain.Launcher;

public static class AppCategorizer
{
    private static readonly (AppCategory Category, string[] Words)[] Rules =
    [
        (AppCategory.Documentation,
            ["help", "documentation", "documentação", "uninstall", "desinstalar", "faq", "release notes", "readme", "manual", "website", "web site", "getting started", "user guide", "sample", "what's new", "license"]),
        (AppCategory.Development,
            ["visual studio", "code", "terminal", "powershell", "prompt", "command", "git", "docker", "dbeaver", "postman", "insomnia", "python", "idle", "node", "android studio", "sdk", "debug", "developer", "dev home", "wsl", "ubuntu", "hyper-v", "caido", "burp", "wireshark", "nmap", "zenmap", "sql", "electron", "notepad++", "unity", "godot", "application verifier", "windbg", "claude", "cursor", "jetbrains", "rider", "intellij"]),
        (AppCategory.Creation,
            ["blender", "figma", "canva", "photoshop", "illustrator", "gimp", "inkscape", "aseprite", "capcut", "davinci", "obs", "premiere", "audacity", "paint", "clipchamp", "fotos", "câmera", "darktable", "ansel", "krita", "editor de vídeo", "gravador", "photos", "camera", "video editor", "sound recorder", "voice recorder"]),
        (AppCategory.Office,
            ["word", "excel", "powerpoint", "outlook", "onenote", "access", "publisher", "teams", "obsidian", "notion", "acrobat", "bloco de notas", "notas autoadesivas", "to do", "calendário", "libreoffice", "slack", "zoom", "miro", "trello", "notepad", "sticky notes", "calendar"]),
        (AppCategory.Internet,
            ["edge", "chrome", "firefox", "brave", "opera", "discord", "whatsapp", "telegram", "spotify", "vpn", "onedrive", "drive", "dropbox", "torrent", "área de trabalho remota", "anydesk", "teamviewer", "filezilla", "putty", "remote desktop"]),
        (AppCategory.Games,
            ["steam", "epic games", "battle.net", "xbox", "game", "counter-strike", "curseforge", "ea ", "ubisoft", "gog", "minecraft", "warcraft", "stardew", "league", "valorant", "riot", "wemod", "wand", "middle-earth", "geforce", "jogo"]),
        (AppCategory.System,
            ["configura", "gerenci", "painel de controle", "editor do registro", "ferramentas", "monitor de", "limpeza", "desfragmentar", "diagnóstico", "informações do sistema", "serviços", "visualizador de eventos", "agendador", "windows", "odbc", "iscsi", "backup", "segurança", "defender", "explorador", "executar", "lupa", "narrador", "teclado", "acesso de voz", "legendas", "nvidia", "realtek", "armoury", "aomei", "7-zip", "winrar", "calculadora", "relógio", "mapa de caracteres", "assistência", "obter ajuda", "hub de comentários", "firewall", "política", "recuperação", "impressão", "settings", "computer management", "print management", "control panel", "registry editor", "windows tools", "task manager", "resource monitor", "performance monitor", "disk cleanup", "defragment", "memory diagnostic", "system information", "system configuration", "services", "component services", "event viewer", "task scheduler", "security", "file explorer", "magnifier", "narrator", "on-screen keyboard", "voice access", "live captions", "calculator", "clock", "character map", "quick assist", "get help", "feedback hub", "local security policy", "recovery"])
    ];

    public static AppCategory Categorize(string name)
    {
        foreach (var (category, words) in Rules)
        {
            if (words.Any(word => ContainsWord(name, word))) return category;
        }
        return AppCategory.Other;
    }

    private static bool ContainsWord(string name, string word)
    {
        var index = name.IndexOf(word, StringComparison.CurrentCultureIgnoreCase);
        return index == 0 || (index > 0 && !char.IsLetterOrDigit(name[index - 1]));
    }
}
