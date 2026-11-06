# Inspection/input contact sheets only. Original paintings stay byte-for-byte
# unchanged; this does not author any production pixels or alter a pose.
Add-Type -AssemblyName System.Drawing
$taskFolder='E:\Github\Proj_Behemoth\Docs\Production\MonsterSkills-2026-11-05'
$poseFolders=Get-ChildItem -LiteralPath (Join-Path $taskFolder 'PoseOriginals') -Directory
foreach($speciesFolder in $poseFolders){
 $canvas=[System.Drawing.Bitmap]::new(1800,1200,[System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
 $graphics=[System.Drawing.Graphics]::FromImage($canvas)
 $graphics.Clear([System.Drawing.Color]::Transparent)
 $graphics.InterpolationMode=[System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
 $states=@('Idle','Ready','Attack','Stunned','Dead')
 for($i=0;$i -lt $states.Count;$i++){
  $sourcePath=Join-Path $speciesFolder.FullName ($states[$i]+'.png')
  if(!(Test-Path -LiteralPath $sourcePath)){continue}
  $source=[System.Drawing.Image]::FromFile($sourcePath)
  $factor=[Math]::Min(560.0/$source.Width,560.0/$source.Height)
  $width=[int]($source.Width*$factor);$height=[int]($source.Height*$factor)
  $column=$i%3;$row=[int][Math]::Floor($i/3)
  $left=$column*600+[int]((600-$width)/2);$top=$row*600+[int]((600-$height)/2)
  $graphics.DrawImage($source,$left,$top,$width,$height)
  $source.Dispose()
 }
 $graphics.Dispose()
 $canvas.Save((Join-Path $speciesFolder.FullName 'OriginalStates.png'),[System.Drawing.Imaging.ImageFormat]::Png)
 $canvas.Dispose()
}
Write-Output ('Original-state reference contact sheets: '+$poseFolders.Count)
