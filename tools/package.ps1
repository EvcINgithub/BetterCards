param()
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
$manifestPath=Join-Path $root 'src/BetterCards/BetterCards.json'
$manifest=Get-Content -LiteralPath $manifestPath -Raw|ConvertFrom-Json
$version=$manifest.version
if($version -notmatch '^\d+\.\d+\.\d+$'){throw 'Unexpected version format.'}
$dll=Join-Path $root 'src/BetterCards/bin/Release/net9.0/BetterCards.dll'
if(!(Test-Path -LiteralPath $dll)){throw 'Build BetterCards first.'}
$output=Join-Path $root "dist/BetterCards-v$version"
New-Item -ItemType Directory -Force (Join-Path $output 'BetterCards')|Out-Null
Copy-Item -LiteralPath $dll -Destination (Join-Path $output 'BetterCards/BetterCards.dll') -Force
Copy-Item -LiteralPath $manifestPath -Destination (Join-Path $output 'BetterCards/BetterCards.json') -Force
foreach($doc in '安装说明.md','历史版本方案说明.md','扩展动作接口概览.md','扩展动作Mod开发说明.md','NOTICE.md','THIRD_PARTY_FILES.md'){
    Copy-Item -LiteralPath (Join-Path $root $doc) -Destination $output -Force
}
if(Test-Path -LiteralPath (Join-Path $root 'LICENSE')){Copy-Item -LiteralPath (Join-Path $root 'LICENSE') -Destination $output -Force}
$archive=Join-Path $root "dist/BetterCards-v$version-STS2-v0.114.0.zip"
Compress-Archive -Path (Join-Path $output '*') -DestinationPath $archive -Force
$digest=(Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash
Set-Content -LiteralPath ($archive+'.sha256') -Value ($digest+'  '+[IO.Path]::GetFileName($archive)) -Encoding ascii
Write-Output $archive
