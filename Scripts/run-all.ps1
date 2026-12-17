[CmdletBinding()]
param(
    [switch]$Show,
    [int[]]$Phases
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root

function Write-Step([string]$Message) {
    Write-Host "`n=== $Message ===" -ForegroundColor Cyan
}

function Wait-AppReady {
    param([int]$TimeoutSeconds = 60)
    $url = 'http://localhost:5027/Login/Login'
    $deadline = (Get-Date).AddSeconds($TimeoutSeconds)
    while ((Get-Date) -lt $deadline) {
        try {
            $response = Invoke-WebRequest -Uri $url -UseBasicParsing -TimeoutSec 5
            if ($response.StatusCode -eq 200) { return $true }
        } catch {
            Start-Sleep -Seconds 2
        }
    }
    return $false
}

Write-Step 'Reset CSDL test'
& sqlcmd -S '(localdb)\MSSQLLocalDB' -E -b -i "$root\Scripts\ResetTestDb.sql"
if ($LASTEXITCODE -ne 0) { throw "ResetTestDb.sql that bai (exit $LASTEXITCODE)" }

Write-Step 'Kiem tra ung dung http://localhost:5027'
if (-not (Wait-AppReady)) {
    throw 'Ung dung chua san sang tai http://localhost:5027/Login/Login. Hay chay CoffeeApp truoc.'
}

Write-Step 'Build solution'
dotnet build "$root\CoffeeShop.sln" --nologo
if ($LASTEXITCODE -ne 0) { throw "dotnet build that bai (exit $LASTEXITCODE)" }

if ($Show) {
    $env:TestSettings__Headless = 'false'
} else {
    $env:TestSettings__Headless = 'true'
}

$filter = $null
if ($Phases -and $Phases.Count -gt 0) {
    $parts = $Phases | ForEach-Object { "TestCategory=Phase$_" }
    $filter = $parts -join '|'
}

Write-Step 'Chay test'
$sw = [System.Diagnostics.Stopwatch]::StartNew()
$testArgs = @('test', "$root\src\CoffeeShop.Tests\CoffeeShop.Tests.csproj", '--no-build', '--logger', 'console;verbosity=normal')
if ($filter) { $testArgs += @('--filter', $filter) }
& dotnet @testArgs
$exitCode = $LASTEXITCODE
$sw.Stop()

$latestReport = Get-ChildItem "$root\TestReports\Run_*" -Directory -ErrorAction SilentlyContinue |
    Sort-Object Name -Descending | Select-Object -First 1

Write-Host "`n=== KET QUA ===" -ForegroundColor Green
Write-Host ("Thoi gian chay test: {0:N1} giay" -f $sw.Elapsed.TotalSeconds)
Write-Host ("Exit code: {0}" -f $exitCode)
if ($latestReport) {
    Write-Host ("Bao cao: {0}" -f $latestReport.FullName)
}
exit $exitCode
