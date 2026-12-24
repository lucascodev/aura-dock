# Tells Aura Dock where each prompt and command begins and ends. Nothing is saved in the profile of the user.
$global:AuraDockIntegration = @{
    Prompt = $function:prompt
    LastHistoryId = -1
    Escape = [char]27
    Bell = [char]7
}

function global:prompt {
    $succeeded = $?
    $exitCode = $global:LASTEXITCODE
    $state = $global:AuraDockIntegration
    $begin = "$($state.Escape)]"
    $end = $state.Bell
    $output = ''

    $last = Get-History -Count 1
    if ($last -and $last.Id -ne $state.LastHistoryId) {
        $code = 0
        if (-not $succeeded) {
            $code = 1
            if ($exitCode) { $code = $exitCode }
            if ($global:Error.Count -gt 0 -and $global:Error[0].FullyQualifiedErrorId -eq 'CommandNotFoundException') { $code = 127 }
        }
        $output += "${begin}133;D;$code$end"
        $state.LastHistoryId = $last.Id
    }
    if ($pwd.Provider.Name -eq 'FileSystem') { $output += "${begin}9;9;$($pwd.ProviderPath)$end" }

    $text = & $state.Prompt
    $global:LASTEXITCODE = $exitCode
    "$output${begin}133;A$end$text${begin}133;B$end"
}

if (Get-Command PSConsoleHostReadLine -ErrorAction Ignore) {
    $global:AuraDockIntegration.ReadLine = $function:PSConsoleHostReadLine
    function global:PSConsoleHostReadLine {
        $line = & $global:AuraDockIntegration.ReadLine
        $state = $global:AuraDockIntegration
        [Console]::Write("$($state.Escape)]133;C$($state.Bell)")
        $line
    }
}

# Aura Dock shows its own suggestions, and two at once would overlap.
if ($env:AURADOCK_SUGGESTIONS -eq '1' -and (Get-Command Set-PSReadLineOption -ErrorAction Ignore)) {
    if ((Get-Command Set-PSReadLineOption).Parameters.ContainsKey('PredictionSource')) { Set-PSReadLineOption -PredictionSource None }
}
