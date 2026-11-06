$ErrorActionPreference = 'Stop'
$colorTaskDir = $PSScriptRoot
$projectRoot = [IO.Path]::GetFullPath((Join-Path $colorTaskDir '../../..'))
$statistics = Get-Content -LiteralPath (Join-Path $colorTaskDir 'MaterialStatistics.json') -Raw | ConvertFrom-Json
$colorGains = [Collections.Generic.List[double]]::new()
foreach ($material in @('steel','ivory','blue','leather')) {
    for ($channel=0; $channel -lt 3; $channel++) {
        $colorGains.Add($statistics.reference.$material.rgbMedian[$channel] / $statistics.current.$material.rgbMedian[$channel])
    }
}
Add-Type -TypeDefinition (Get-Content -LiteralPath (Join-Path $colorTaskDir 'ColorRestore.cs') -Raw) -ReferencedAssemblies System.Drawing
$preparedDir = Join-Path $colorTaskDir 'Prepared'
New-Item -ItemType Directory -Path $preparedDir -Force | Out-Null
$targets = @(
    @{ Name='World'; Path='Assets/Art/World/Angular/States/Heroes/T_Sprite_Character_Warrior_Idle.png' },
    @{ Name='Combat'; Path='Assets/Art/Characters/Combat/Warrior/T_Sprite_Character_Warrior_Idle.png' }
)
$records = @()
foreach ($target in $targets) {
    $sourcePath = Join-Path $projectRoot $target.Path
    $backupPath = Join-Path $colorTaskDir ('Before/' + $target.Path)
    New-Item -ItemType Directory -Path (Split-Path -Parent $backupPath) -Force | Out-Null
    if (-not (Test-Path -LiteralPath $backupPath)) {
        Copy-Item -LiteralPath $sourcePath -Destination $backupPath
        Copy-Item -LiteralPath ($sourcePath+'.meta') -Destination ($backupPath+'.meta')
    }
    $outputPath = Join-Path $preparedDir ($target.Name+'.png')
    $result = [WarriorIdleColorRestore]::Apply($backupPath,$outputPath,$colorGains.ToArray())
    $records += @{ Target=$sourcePath; Backup=$backupPath; Prepared=$outputPath; ChangedRgbPixels=$result[0]; ProtectedInkPixels=$result[1]; Width=$result[2]; Height=$result[3] }
}
$masterPath = Join-Path $projectRoot 'Docs/Production/WarriorIdleLockedPose-2026-11-06/Generated-Idle.png'
$masterOutput = Join-Path $preparedDir 'Master.png'
$masterResult = [WarriorIdleColorRestore]::Apply($masterPath,$masterOutput,$colorGains.ToArray())
@{ Method='Deterministic pointwise RGB material grading; no regeneration'; GainOrder='steel RGB, ivory RGB, blue RGB, leather RGB'; Gains=$colorGains.ToArray(); Targets=$records; Master=$masterOutput } | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $colorTaskDir 'Prepared.json') -Encoding UTF8
$records | Select-Object ChangedRgbPixels,ProtectedInkPixels,Width,Height | Format-Table
