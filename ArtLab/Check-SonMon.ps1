$ErrorActionPreference = 'Stop'
$manifest = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'SonMon/QA/build.sha256')
$seen = @{}
foreach ($row in $manifest) {
    if ($row -notmatch '^([0-9a-f]{64})  (Play/[^:\\]+)$') { throw 'Invalid SHA-256 entry' }
    $expected = $Matches[1]
    $file = $Matches[2]
    if ($file.Split('/') -contains '..' -or $seen.ContainsKey($file)) { throw "Invalid path $file" }
    $seen[$file] = $true
    $actual = (Get-FileHash -Algorithm SHA256 -LiteralPath (Join-Path "$PSScriptRoot/SonMon" $file)).Hash
    if ($actual -ne $expected) { throw "SHA-256 mismatch for $file. Check git lfs pull." }
}
if ($seen.Count -ne 141 -or !$seen.ContainsKey('Play/TanTu.exe')) { throw 'Incomplete build manifest' }
Write-Output "Verified $($seen.Count) Windows player files."
