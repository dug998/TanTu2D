$ErrorActionPreference = 'Stop'
$manifest = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'BreezeQA/build.sha256')
$seen = @{}
foreach ($row in $manifest) {
    if ($row -notmatch '^([0-9a-f]{64})  (Breeze/[^:\\]+)$') { throw 'Invalid SHA-256 entry' }
    $expected = $Matches[1]
    $file = $Matches[2]
    if ($file.Split('/') -contains '..' -or $seen.ContainsKey($file)) { throw "Invalid path $file" }
    $seen[$file] = $true
    $actual = (Get-FileHash -Algorithm SHA256 -LiteralPath (Join-Path $PSScriptRoot $file)).Hash
    if ($actual -ne $expected) { throw "SHA-256 mismatch for $file. Check git lfs pull." }
}
if ($seen.Count -ne 141 -or !$seen.ContainsKey('Breeze/TanTu.exe')) { throw 'Incomplete build manifest' }
Write-Output "Verified $($seen.Count) Windows player files."
