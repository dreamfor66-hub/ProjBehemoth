$ErrorActionPreference='Stop'
$o=$PSScriptRoot
Add-Type -Path "$o/PreserveNative.cs" -ReferencedAssemblies System.Drawing
Add-Type -Path "$o/../WarriorIdleColorRestore-2026-11-06/ColorRestore.cs" -ReferencedAssemblies System.Drawing
$source='C:/Users/user/.codex/generated_images/01a1a7ac-acf5-7472-ad38-882419eee974/exec-a13c8ab6-4bc7-41ef-b560-22910f6dc529.png'
# Cloth/leather ratios come from MaterialStatistics.json; the steel aggregate
# includes dark cloth, so its luminance is deliberately not used as a gain.
$gains=[double[]]@(1,1.04,1.05, 1.12209,1.15789,1.14894, 1.03226,1.09677,1.11429, 1.16912,1.20225,1.12121)
[WarriorIdleColorRestore]::Apply($source,"$o/Prepared/BodyGraded.png",$gains) | Out-Null
[PreserveWarriorNative]::Prepare(
 "$o/Prepared/BodyGraded.png",
 "$o/BeforeAssets/World.png",
 "$o/../WarriorIdleRelaxed-2026-11-06/Before/Art/World/Angular/States/Heroes/T_Sprite_Character_Warrior_Idle.png",
 "$o/Prepared/World.png","$o/Prepared/Combat.png","$o/Prepared/Review.png")
Write-Output 'Prepared native helmet restoration and uniformly framed PNGs.'
