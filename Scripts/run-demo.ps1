[CmdletBinding()]
param(
    [int[]]$Phases = @(3),
    [switch]$Show
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot

function Get-RequiredPhases([int]$Phase) {
    switch ($Phase) {
        1 { return @(2) }
        4 { return @(2, 3) }
        5 { return @(2, 3, 4) }
        6 { return @(2, 3, 4, 5) }
        7 { return @(2, 3, 4, 5, 6) }
        8 { return @(1, 2, 3, 4, 5, 6, 7) }
        default { return @() }
    }
}

$resolved = New-Object System.Collections.Generic.HashSet[int]
foreach ($phase in $Phases) {
    if ($phase -lt 1 -or $phase -gt 8) { throw "Phase khong hop le: $phase (chi ho tro 1-8)" }
    [void]$resolved.Add($phase)
    foreach ($required in (Get-RequiredPhases $phase)) { [void]$resolved.Add($required) }
}
$resolvedPhases = @($resolved | Sort-Object)

Write-Host "Demo chay cac phase: $($resolvedPhases -join ', ')" -ForegroundColor Cyan
& "$root\Scripts\run-all.ps1" -Phases $resolvedPhases -Show:$Show
exit $LASTEXITCODE
