namespace AuraDock.UseCases.Terminal.Plugins;

internal static class CommonTools
{
    public static IReadOnlyList<string> Names { get; } =
        ["git", "npm", "npx", "node", "yarn", "pnpm", "docker", "dotnet", "python", "pip", "code", "ssh", "scp", "curl", "wget", "ls", "cat", "grep", "find", "sed", "awk", "tar", "sudo", "apt", "make", "vim", "nano", "htop", "clear", "chmod", "chown", "mkdir", "touch", "less", "head", "tail"];

    public static IReadOnlyDictionary<string, string[]> Subcommands { get; } = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
    {
        ["git"] = ["add", "bisect", "blame", "branch", "checkout", "cherry-pick", "clean", "clone", "commit", "config", "diff", "fetch", "init", "log", "merge", "mv", "pull", "push", "rebase", "reflog", "remote", "reset", "restore", "revert", "rm", "show", "stash", "status", "switch", "tag", "worktree"],
        ["npm"] = ["audit", "ci", "init", "install", "link", "list", "login", "outdated", "pack", "publish", "run", "start", "test", "uninstall", "update", "version", "view"],
        ["docker"] = ["build", "compose", "exec", "image", "images", "inspect", "kill", "logs", "network", "port", "ps", "pull", "push", "restart", "rm", "rmi", "run", "start", "stats", "stop", "system", "volume"],
        ["dotnet"] = ["add", "build", "clean", "new", "nuget", "pack", "publish", "restore", "run", "test", "tool", "watch"]
    };
}
