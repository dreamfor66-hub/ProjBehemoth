$ErrorActionPreference='Stop'
$colorTaskDir=$PSScriptRoot
$proof=Get-Content -LiteralPath (Join-Path $colorTaskDir 'Verification.json') -Raw | ConvertFrom-Json
$prepared=Get-Content -LiteralPath (Join-Path $colorTaskDir 'Prepared.json') -Raw | ConvertFrom-Json
if (-not $proof.ok) { throw 'Pixel preservation proof required' }
$installed=@()
foreach($target in $proof.targets) {
    if((Get-FileHash -LiteralPath $target.target -Algorithm SHA256).Hash.ToLower() -ne $target.beforeSha256) { throw 'Source changed since verification' }
    $entry=$prepared.Targets | Where-Object Target -eq $target.target
    Copy-Item -LiteralPath $entry.Prepared -Destination $target.target -Force
    if((Get-FileHash -LiteralPath $target.target -Algorithm SHA256).Hash.ToLower() -ne $target.preparedSha256) { throw 'Installed byte verification failed' }
    if((Get-FileHash -LiteralPath ($target.target+'.meta') -Algorithm SHA256).Hash.ToLower() -ne $target.metaSha256) { throw 'Importer changed' }
    $installed+=@{Path=$target.target;Sha256=$target.preparedSha256}
}
Copy-Item -LiteralPath $prepared.Master -Destination (Join-Path $colorTaskDir 'Master.png') -Force
@{Method='Deterministic RGB-only correction; no image regeneration';Outputs=$installed;PixelProof='Verification.json'} | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $colorTaskDir 'Installed.json') -Encoding UTF8
Add-Type -TypeDefinition (Get-Content -LiteralPath (Join-Path $colorTaskDir 'ColorRestore.cs') -Raw) -ReferencedAssemblies System.Drawing
[WarriorIdleColorRestore]::Comparison(
    (Join-Path $colorTaskDir '../WarriorIdleRelaxed-2026-11-06/Before/Idle-Tight.png'),
    (Join-Path $colorTaskDir '../WarriorIdleLockedPose-2026-11-06/Generated-Idle.png'),
    (Join-Path $colorTaskDir 'Master.png'),
    (Join-Path $colorTaskDir 'Color-Comparison.png'))
Write-Output 'Installed RGB grade: both PNGs, alpha/ink/dimensions/metas preserved.'
