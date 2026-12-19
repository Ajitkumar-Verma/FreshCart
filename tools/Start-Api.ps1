param(
    [string] $DotnetExecutable = '',
    [switch] $BuildOnly,
    [switch] $NoBuild,
    [ValidateRange(1024, 65535)] [int] $Port = 5089
)
$ErrorActionPreference = 'Stop'
if ($BuildOnly -and $NoBuild) { throw 'Choose either -BuildOnly or -NoBuild.' }
$freshCartRoot = Split-Path $PSScriptRoot
$freshCartSource = Join-Path $freshCartRoot 'FreshCart-API'
. (Join-Path $PSScriptRoot 'Resolve-Dotnet.ps1')
$freshCartDotnet = Resolve-FreshCartDotnet -SourceRoot $freshCartSource -Executable $DotnetExecutable
$freshCartApiDirectory = Join-Path $freshCartSource 'API/FreshCart.Api'
$freshCartOutput = Join-Path $freshCartApiDirectory 'obj/LocalApiBuild'
$freshCartAssembly = Join-Path $freshCartOutput 'FreshCart.Api.dll'
$freshCartOriginalPath = $env:PATH
$freshCartEnvironment = $env:ASPNETCORE_ENVIRONMENT
$freshCartUrls = $env:ASPNETCORE_URLS
try {
    $env:PATH = (Split-Path $freshCartDotnet) + [IO.Path]::PathSeparator + $freshCartOriginalPath
    if (-not $NoBuild) {
        Write-Host 'Building the API with the standalone SDK, outside Visual Studio.'
        & $freshCartDotnet build (Join-Path $freshCartApiDirectory 'FreshCart.Api.csproj') -m:1 /nr:false -o $freshCartOutput /p:UseSharedCompilation=false
        if ($LASTEXITCODE -ne 0) { throw 'API build failed.' }
    }
    if (-not (Test-Path -LiteralPath $freshCartAssembly)) { throw 'Build the API before using -NoBuild.' }
    if ($BuildOnly) { Write-Host 'PASS: standalone API build completed.'; return }

    $env:ASPNETCORE_ENVIRONMENT = 'Development'
    $env:ASPNETCORE_URLS = "http://localhost:$Port"
    Write-Host "Starting the development API. Swagger: http://localhost:$Port/swagger. Press Ctrl+C to stop."
    Push-Location $freshCartApiDirectory
    try {
        & $freshCartDotnet $freshCartAssembly
        if ($LASTEXITCODE -ne 0) { throw 'API exited unsuccessfully. Check the configuration and whether the selected port is already in use.' }
    } finally { Pop-Location }
} finally {
    $env:PATH = $freshCartOriginalPath
    $env:ASPNETCORE_ENVIRONMENT = $freshCartEnvironment
    $env:ASPNETCORE_URLS = $freshCartUrls
}
