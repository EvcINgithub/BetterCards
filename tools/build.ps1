param(
    [Parameter(Mandatory)][string]$GameDirectory,
    [string]$Dotnet='dotnet',
    [string]$NuGetSource='',
    [switch]$SkipExample
)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
$game=(Resolve-Path -LiteralPath $GameDirectory).Path
$data=Join-Path $game 'data_sts2_windows_x86_64'
foreach($file in 'sts2.dll','GodotSharp.dll','0Harmony.dll'){
    if(!(Test-Path -LiteralPath (Join-Path $data $file))){throw "Missing game assembly: $file"}
}
$extra=@();if($NuGetSource){$extra+=@('--source',$NuGetSource)}
& $Dotnet build (Join-Path $root 'src/BetterCards/BetterCards.csproj') -c Release "-p:Sts2DataDir=$data" @extra
if($LASTEXITCODE -ne 0){throw 'BetterCards build failed.'}
if(!$SkipExample){
    & $Dotnet build (Join-Path $root 'examples/BetterCardsExampleActions/BetterCardsExampleActions.csproj') -c Release "-p:Sts2DataDir=$data" @extra
    if($LASTEXITCODE -ne 0){throw 'Example extension build failed.'}
}
Write-Output 'Built successfully. Nothing was installed into the game.'
