param([string[]]$Ids, [string[]]$Dirs)
foreach ($d in $Dirs) {
    $p = "TestReports/$d/results.json"
    if (-not (Test-Path $p)) { continue }
    $r = Get-Content $p -Raw | ConvertFrom-Json
    "== $d"
    foreach ($i in $Ids) {
        $x = $r.results | Where-Object { $_.TcId -eq $i } | Select-Object -First 1
        if ($x) { "{0,-18} {1}" -f $i, $x.Status }
    }
}
