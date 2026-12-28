param([string]$Name=(Get-Date -Format 'yyyyMMdd-HHmmss'),[string]$Build)
$ErrorActionPreference='Stop'
$folder=Split-Path $PSScriptRoot
if(!$Build){$Build=Join-Path (Split-Path (Split-Path $folder)) 'Builds/Windows'}
if($Name -notmatch '^[a-zA-Z0-9_-]+$'){throw 'Invalid run name'}
$exe=(Get-Item -LiteralPath (Join-Path $Build 'ForgeAndLegacy.exe')).FullName
$run=Join-Path $folder "Olcum/$Name"
if(Test-Path -LiteralPath $run){throw 'Choose a new run name'}
New-Item -ItemType Directory -Path $run|Out-Null
Copy-Item -LiteralPath "$folder/Kayitlar" -Destination "$run/Fixtures" -Recurse
$opts=@('-cadiaCheck','-baseline','-force-d3d11','-screen-fullscreen','0','-screen-width','1280','-screen-height','720','-logFile',('"{0}"' -f "$run/player.log"))
$p=Start-Process -FilePath $exe -WorkingDirectory $run -ArgumentList $opts -WindowStyle Hidden -PassThru
$p.WaitForExit()
if($p.ExitCode -ne 0 -or !(Select-String -Path "$run/player.log" -SimpleMatch 'BASELINE DONE True' -Quiet)){throw "Check $run/player.log"}
Get-Content "$run/system.txt"
