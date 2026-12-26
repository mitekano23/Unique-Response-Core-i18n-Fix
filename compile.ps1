$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
$g=$env:SDV_GAME_PATH
if(!$g){throw "Set SDV_GAME_PATH to your Stardew Valley directory."}
$sdk=dotnet --list-sdks | Select-Object -Last 1
$compiler=Join-Path ($sdk -split "[\[\]]")[1] (($sdk -split " ")[0]+"/Roslyn/bincore/csc.dll")
$refs=foreach($file in 'StardewModdingAPI','smapi-internal/SMAPI.Toolkit.CoreInterfaces','System.Runtime','System.Private.CoreLib','System.Collections','System.Text.Json','System.Memory','netstandard','Stardew Valley','System.Runtime.Extensions','System.Reflection','System.IO.FileSystem'){"/r:$g/$file.dll"}
dotnet $compiler /nologo /nostdlib /target:library /optimize+ /out:UniqueResponseCoreI18nFix/UniqueResponseCoreI18nFix.dll @refs ModEntry.cs



