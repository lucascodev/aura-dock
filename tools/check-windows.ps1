param([string]$Release = "")

Add-Type -TypeDefinition @"
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

public static class WindowOrder
{
    private delegate bool WindowCallback(IntPtr window, IntPtr parameter);

    [DllImport("user32.dll")] private static extern bool EnumWindows(WindowCallback callback, IntPtr parameter);
    [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr window);
    [DllImport("user32.dll")] private static extern int GetWindowLongW(IntPtr window, int index);
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetWindowTextW(IntPtr window, StringBuilder text, int length);
    [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll", SetLastError = true)] private static extern bool SetWindowPos(IntPtr window, IntPtr order, int left, int top, int width, int height, uint flags);

    // Windows are listed from front to back.
    public static List<IntPtr> GetVisible()
    {
        var windows = new List<IntPtr>();
        EnumWindows(delegate(IntPtr window, IntPtr parameter)
        {
            if (IsWindowVisible(window)) windows.Add(window);
            return true;
        }, IntPtr.Zero);
        return windows;
    }

    public static bool IsTopmost(IntPtr window) { return (GetWindowLongW(window, -20) & 0x8) != 0; }

    public static bool IsActive(IntPtr window) { return GetForegroundWindow() == window; }

    public static int GetProcessId(IntPtr window)
    {
        uint id;
        GetWindowThreadProcessId(window, out id);
        return (int)id;
    }

    public static string GetTitle(IntPtr window)
    {
        var text = new StringBuilder(256);
        GetWindowTextW(window, text, text.Capacity);
        return text.ToString();
    }

    public static bool ClearTopmost(IntPtr window) { return SetWindowPos(window, new IntPtr(-2), 0, 0, 0, 0, 0x0013); }
}
"@

function Get-WindowReport {
    foreach ($window in [WindowOrder]::GetVisible()) {
        $process = Get-Process -Id ([WindowOrder]::GetProcessId($window)) -ErrorAction SilentlyContinue
        [pscustomobject]@{
            Handle  = $window
            Topo    = [WindowOrder]::IsTopmost($window)
            Foco    = [WindowOrder]::IsActive($window)
            App     = $process.ProcessName
            Janela  = [WindowOrder]::GetTitle($window)
        }
    }
}

$output = Join-Path (Split-Path $PSScriptRoot) "config\janelas.txt"
$before = @(Get-WindowReport)
"ANTES" | Out-File $output -Encoding utf8
$before | Format-Table -AutoSize | Out-String -Width 200 | Out-File $output -Append -Encoding utf8

$pinned = @($before | Where-Object { $_.Topo -and $_.Janela -and $_.App -eq $Release })
if ($Release -and $pinned.Count -eq 0) { Write-Host "$Release não está preso no topo." }
foreach ($item in $pinned) {
    $isReleased = [WindowOrder]::ClearTopmost($item.Handle) -and -not [WindowOrder]::IsTopmost($item.Handle)
    if ($isReleased) { Write-Host "$($item.App) estava preso no topo e foi solto." }
    else { Write-Host "$($item.App) está preso no topo e não aceitou soltar." }
}

"DEPOIS" | Out-File $output -Append -Encoding utf8
Get-WindowReport | Format-Table -AutoSize | Out-String -Width 200 | Out-File $output -Append -Encoding utf8
Write-Host "Relatório salvo em $output"
