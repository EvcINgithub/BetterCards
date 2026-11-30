param(
    [Parameter(Mandatory)][string]$GameDirectory,
    [string]$Dotnet='dotnet',
    [string]$NuGetSource=''
)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
$game=(Resolve-Path -LiteralPath $GameDirectory).Path
$data=Join-Path $game 'data_sts2_windows_x86_64'
$saved=$env:STS2_INSTALL_DIR
try{
    $env:STS2_INSTALL_DIR=$game
    $extra=@();if($NuGetSource){$extra+=@('--source',$NuGetSource)}
    foreach($project in 'Checks/BetterCards.CoreChecks.csproj','GameChecks/BetterCards.GameChecks.csproj'){
        & $Dotnet build (Join-Path $root $project) -c Release "-p:Sts2DataDir=$data" "-p:GameData=$data" @extra
        if($LASTEXITCODE -ne 0){throw "Build failed: $project"}
        & $Dotnet run --project (Join-Path $root $project) -c Release --no-build
        if($LASTEXITCODE -ne 0){throw "Checks failed: $project"}
    }
}finally{$env:STS2_INSTALL_DIR=$saved}
