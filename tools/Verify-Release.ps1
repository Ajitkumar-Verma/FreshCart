param(
    [string] $DotnetExecutable = '',
    [string] $MSBuild = '',
    [string] $FrontendPath = '',
    [string] $SqlPackage = '',
    [switch] $Integration,
    [switch] $AuditPackages,
    [switch] $StrictRepository
)
$ErrorActionPreference = 'Stop'
$freshCartRoot = Split-Path $PSScriptRoot
$freshCartSource = Join-Path $freshCartRoot 'FreshCart-API'
$freshCartOutput = Join-Path $freshCartSource 'API/FreshCart.Api/obj/ReleaseChecks'
New-Item -ItemType Directory -Path $freshCartOutput -Force | Out-Null
# Remove only a stale private-config copy from this script's own previous build output.
$freshCartStaleConfig = Join-Path $freshCartOutput 'appsettings.Local.json'
if (Test-Path -LiteralPath $freshCartStaleConfig) { Remove-Item -LiteralPath $freshCartStaleConfig }
if (-not $FrontendPath) { $FrontendPath = Join-Path $freshCartRoot 'FreshCart-UI' }
. (Join-Path $PSScriptRoot 'Resolve-Dotnet.ps1')
$freshCartDotnet = Resolve-FreshCartDotnet -SourceRoot $freshCartSource -Executable $DotnetExecutable
$freshCartOriginalPath = $env:PATH

function Assert-ReleaseExit([string] $Step) {
    if ($LASTEXITCODE -ne 0) { throw "$Step failed. Exit code: $LASTEXITCODE" }
}

try {
    # Existing smoke scripts inherit this executable without replacing a system SDK.
    $env:PATH = (Split-Path $freshCartDotnet) + [IO.Path]::PathSeparator + $freshCartOriginalPath
    $freshCartSdk = & $freshCartDotnet --version
    Assert-ReleaseExit 'SDK check'
    if ([version]($freshCartSdk -replace '-.*$', '') -lt [version]'8.0') { throw 'Install the .NET 8 SDK or supply -DotnetExecutable.' }
    if ([Environment]::Version.Major -lt 8) { throw 'Use PowerShell 7.4 or newer for the reflection-based standards check.' }

    Write-Host 'Checking repository hygiene without reading credential values.'
    $freshCartTracked = & git -C $freshCartRoot ls-files -- 'work' 'FreshCart-UI/.env.local' ':(glob)**/appsettings.Local.json'
    Assert-ReleaseExit 'Tracked-file inventory'
    $freshCartTrackedCount = @($freshCartTracked).Count
    if ($freshCartTrackedCount -gt 0) {
        Write-Warning "$freshCartTrackedCount generated or local-configuration files remain tracked. Review privately and remove from tracking before a public release."
        if ($StrictRepository) { throw 'Repository hygiene failed. See the deployment guide; no local files have been removed.' }
    }

    Write-Host 'Building the API and all application layers.'
    & $freshCartDotnet build (Join-Path $freshCartSource 'API/FreshCart.Api/FreshCart.Api.csproj') -c Release -m:1 /nr:false -o $freshCartOutput /p:UseSharedCompilation=false
    Assert-ReleaseExit 'API build'

    if (-not $MSBuild) {
        $freshCartVsWhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
        if (Test-Path -LiteralPath $freshCartVsWhere) {
            $MSBuild = & $freshCartVsWhere -latest -products '*' -requires Microsoft.Component.MSBuild -find 'MSBuild/**/Bin/MSBuild.exe' | Select-Object -First 1
        }
    }
    if (-not $MSBuild) { throw 'Install Visual Studio MSBuild with SQL Server Data Tools, or supply -MSBuild.' }
    Write-Host 'Building the SQL database project.'
    & $MSBuild (Join-Path $freshCartSource 'Database/FreshCart.Database/FreshCart.Database.sqlproj') /t:Build /p:Configuration=Debug /nologo /verbosity:minimal
    Assert-ReleaseExit 'SQL build'

    Write-Host 'Building the frontend.'
    & node (Join-Path $freshCartRoot 'tools/Build-Frontend.mjs') $FrontendPath
    Assert-ReleaseExit 'Frontend build'
    & (Join-Path $freshCartRoot 'tools/Test-CodingStandards.ps1') -CommonAssembly (Join-Path $freshCartOutput 'FreshCart.Common.dll')

    if ($AuditPackages) {
        Write-Host 'Auditing restored backend dependencies.'
        $freshCartAudit = & $freshCartDotnet list (Join-Path $freshCartSource 'API/FreshCart.Api/FreshCart.Api.csproj') package --vulnerable --include-transitive --format json
        Assert-ReleaseExit 'Package advisory lookup'
        $freshCartAudit | Set-Content -LiteralPath (Join-Path $freshCartOutput 'package-audit.json')
        $freshCartAuditData = ($freshCartAudit -join [Environment]::NewLine) | ConvertFrom-Json
        $freshCartVulnerable = @($freshCartAuditData.projects | ForEach-Object { $_.frameworks } | ForEach-Object { @($_.topLevelPackages) + @($_.transitivePackages) } | Where-Object { $_.vulnerabilities.Count -gt 0 })
        if ($freshCartVulnerable.Count -gt 0) { throw 'Known vulnerable packages remain. Review the local package-audit.json report.' }
    }

    if ($Integration) {
        if (-not $SqlPackage) {
            $freshCartSqlPackageCommand = Get-Command SqlPackage -ErrorAction SilentlyContinue
            if ($freshCartSqlPackageCommand) { $SqlPackage = $freshCartSqlPackageCommand.Source }
            else {
                $freshCartVsPath = & $freshCartVsWhere -latest -products '*' -property installationPath
                $SqlPackage = Join-Path $freshCartVsPath 'Common7/IDE/Extensions/Microsoft/SQLDB/DAC/SqlPackage.exe'
            }
        }
        if (-not (Test-Path -LiteralPath $SqlPackage)) { throw 'Supply -SqlPackage with the installed SqlPackage executable path.' }
        Write-Host 'Running existing disposable database and email regressions.'
        $freshCartApiAssembly = Join-Path $freshCartOutput 'FreshCart.Api.dll'
        & (Join-Path $freshCartRoot 'tools/Test-Passwords.ps1') -ApiAssembly $freshCartApiAssembly -SqlPackage $SqlPackage
        & (Join-Path $freshCartRoot 'tools/Test-OrderDocuments.ps1') -ApiAssembly $freshCartApiAssembly -SqlPackage $SqlPackage
    }
    Write-Host 'PASS: selected release checks completed.'
}
finally { $env:PATH = $freshCartOriginalPath }
