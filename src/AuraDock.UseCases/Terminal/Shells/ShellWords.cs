namespace AuraDock.UseCases.Terminal.Shells;

// Commands that belong to the shell itself and do not exist as files.
public static class ShellWords
{
    private static readonly string[] PowerShell =
        ["cd", "ls", "dir", "cat", "cp", "mv", "rm", "del", "md", "mkdir", "rd", "rmdir", "pwd", "echo", "cls", "clear", "man", "help", "history", "h", "r", "ps", "kill", "sleep", "sort", "tee", "type", "where", "select", "foreach", "%", "?", "gc", "gci", "gi", "gm", "gp", "gps", "gsv", "gv", "iex", "irm", "iwr", "measure", "ni", "ri", "rni", "sal", "set", "sl", "start", "exit", "if", "for", "while", "do", "switch", "function", "return", "try", "throw", "param", "curl", "wget", "popd", "pushd", "ft", "fl", "group", "alias", "new", "refreshenv",
         "Get-ChildItem", "Get-Content", "Get-Command", "Get-Help", "Get-Process", "Get-Service", "Get-Item", "Get-ItemProperty", "Get-Location", "Get-Member", "Get-Date", "Get-History", "Get-Variable", "Get-FileHash", "Get-NetIPAddress", "Get-NetTCPConnection", "Get-ExecutionPolicy", "Set-Location", "Set-Content", "Set-Item", "Set-ItemProperty", "Set-ExecutionPolicy", "Set-Variable", "Set-Alias", "New-Item", "New-Object", "New-ItemProperty", "Remove-Item", "Remove-ItemProperty", "Copy-Item", "Move-Item", "Rename-Item", "Clear-Host", "Clear-Content", "Add-Content", "Select-Object", "Select-String", "Where-Object", "ForEach-Object", "Sort-Object", "Group-Object", "Measure-Object", "Measure-Command", "Out-File", "Out-Null", "Out-String", "Write-Host", "Write-Output", "Write-Error", "Start-Process", "Stop-Process", "Start-Service", "Stop-Service", "Restart-Service", "Start-Sleep", "Start-Job", "Receive-Job", "Test-Path", "Test-Connection", "Test-NetConnection", "Join-Path", "Split-Path", "Resolve-Path", "Invoke-WebRequest", "Invoke-RestMethod", "Invoke-Expression", "Invoke-Item", "Import-Module", "Install-Module", "Expand-Archive", "Compress-Archive", "ConvertTo-Json", "ConvertFrom-Json", "Import-Csv", "Export-Csv", "Format-Table", "Format-List", "Restart-Computer", "Stop-Computer"];

    private static readonly string[] Cmd =
        ["assoc", "break", "call", "cd", "chdir", "cls", "color", "copy", "date", "del", "dir", "echo", "endlocal", "erase", "exit", "for", "ftype", "goto", "if", "md", "mkdir", "mklink", "move", "path", "pause", "popd", "prompt", "pushd", "rd", "rem", "ren", "rename", "rmdir", "set", "setlocal", "shift", "start", "time", "title", "type", "ver", "verify", "vol"];

    private static readonly string[] Bash =
        ["alias", "bg", "bind", "break", "builtin", "case", "cd", "command", "continue", "declare", "dirs", "disown", "do", "done", "echo", "elif", "else", "enable", "esac", "eval", "exec", "exit", "export", "false", "fc", "fg", "fi", "for", "function", "getopts", "hash", "help", "history", "if", "in", "jobs", "kill", "let", "local", "logout", "popd", "printf", "pushd", "pwd", "read", "readonly", "return", "set", "shift", "shopt", "source", "suspend", "test", "then", "time", "times", "trap", "true", "type", "ulimit", "umask", "unalias", "unset", "until", "wait", "while", ".", "["];

    public static IReadOnlyList<string> Get(ShellKind shell) => shell switch
    {
        ShellKind.PowerShell => PowerShell,
        ShellKind.Cmd => Cmd,
        ShellKind.Bash => Bash,
        _ => []
    };
}
