param(
    [Parameter(Mandatory=$true)][string]$Exe,
    [Parameter(Mandatory=$true)][string]$Sha256
)
$ErrorActionPreference = 'Stop'
if (-not (Test-Path -LiteralPath $Exe -PathType Leaf)) { throw "EXE not found: $Exe" }
$expectedHash = $Sha256.Trim()
$actualHash = (Get-FileHash -LiteralPath $Exe -Algorithm SHA256).Hash
if ($actualHash -ne $expectedHash) { throw "SHA256 mismatch: expected $expectedHash, got $actualHash" }

$expected = @(
    'hen.jpg'; 'hen.mask'
    for ($i = 0; $i -le 11; $i++) { "mud${i}.png"; "food${i}.png" }
    for ($i = 0; $i -le 20; $i++) { "land${i}.png" }
)
$fullPath = (Resolve-Path -LiteralPath $Exe).Path
$bytes = [IO.File]::ReadAllBytes($fullPath)
$assembly = [Reflection.Assembly]::ReflectionOnlyLoad($bytes)
$resources = @($assembly.GetManifestResourceNames())
$missing = @($expected | Where-Object {
    $wanted = $_
    -not ($resources | Where-Object { $_ -eq $wanted -or $_.EndsWith(".$wanted") })
})
if ($missing.Count -gt 0) { throw "Missing embedded resources: $($missing -join ', ')" }
"OK: SHA256 verified; all $($expected.Count) required resources found in $(Split-Path -Leaf $fullPath)"