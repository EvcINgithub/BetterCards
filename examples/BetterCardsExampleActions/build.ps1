param(
    [Parameter(Mandatory=$true)][string]$GameDirectory,
    [string]$BetterCardsDll='',
    [string]$Dotnet='dotnet'
)
$ErrorActionPreference='Stop'
if(!$BetterCardsDll){
    $localReference=Join-Path $PSScriptRoot 'lib/BetterCards.dll'
    $BetterCardsDll=if(Test-Path -LiteralPath $localReference){$localReference}else{Join-Path $PSScriptRoot '../../src/BetterCards/bin/Release/net9.0/BetterCards.dll'}
}
& $Dotnet build (Join-Path $PSScriptRoot 'BetterCardsExampleActions.csproj') -c Release "-p:Sts2InstallDir=$GameDirectory" "-p:BetterCardsDll=$BetterCardsDll"
if($LASTEXITCODE -ne 0){throw '编译失败'}
$destination=Join-Path $PSScriptRoot 'package/BetterCardsExampleActions'
New-Item -ItemType Directory -Force -Path $destination | Out-Null
foreach($name in @('BetterCardsExampleActions.dll','BetterCardsExampleActions.json')){
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot "bin/Release/net9.0/$name") -Destination $destination -Force
}
Write-Output "已生成 $destination；仅将这个文件夹安装到游戏 mods 目录。"
