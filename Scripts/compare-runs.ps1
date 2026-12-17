param([string]$A, [string]$B)
$ra = Get-Content $A -Raw | ConvertFrom-Json
$rb = Get-Content $B -Raw | ConvertFrom-Json
$ma = @{}; $ra.results | Where-Object { $_.TcId } | ForEach-Object { $ma[$_.TcId] = $_.Status }
$mb = @{}; $rb.results | Where-Object { $_.TcId } | ForEach-Object { $mb[$_.TcId] = $_.Status }
foreach ($id in ($mb.Keys | Sort-Object)) {
    if ($ma[$id] -ne $mb[$id]) { "{0,-18} {1} -> {2}" -f $id, $ma[$id], $mb[$id] }
}
