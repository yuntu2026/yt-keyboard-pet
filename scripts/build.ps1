param([Parameter(Mandatory=$true)][string]$Project,[Parameter(Mandatory=$true)][string]$Output)
$ErrorActionPreference='Stop'
$src=(Resolve-Path -LiteralPath $Project).Path
$dest=$ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Output)
$log=& "$PSScriptRoot\make.cmd" $src $dest --single 2>&1
if($LASTEXITCODE -ne 0){throw "编译失败。$log"}
Write-Output $dest
