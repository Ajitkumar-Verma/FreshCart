function Resolve-FreshCartDotnet {
    param(
        [Parameter(Mandatory)] [string] $SourceRoot,
        [string] $Executable = ''
    )

    [xml] $freshCartProject = Get-Content -LiteralPath (Join-Path $SourceRoot 'API/FreshCart.Api/FreshCart.Api.csproj') -Raw
    $freshCartTarget = $freshCartProject.SelectSingleNode("//*[local-name()='TargetFramework']").InnerText
    if ($freshCartTarget -notmatch '^net(\d+)\.\d+$') { throw "Unsupported API target: $freshCartTarget" }
    $freshCartRequiredMajor = [int] $Matches[1]
    $freshCartCandidates = @()
    if ($Executable) {
        $freshCartCandidates += (Get-Command $Executable -ErrorAction Stop).Source
    } else {
        $freshCartInstalled = Get-Command dotnet -CommandType Application -ErrorAction SilentlyContinue
        if ($freshCartInstalled) { $freshCartCandidates += $freshCartInstalled.Source }
        $freshCartCandidates += Join-Path $SourceRoot "API/FreshCart.Api/obj/Dotnet$freshCartRequiredMajor/dotnet.exe"
    }

    foreach ($freshCartCandidate in ($freshCartCandidates | Select-Object -Unique)) {
        if (-not (Test-Path -LiteralPath $freshCartCandidate -PathType Leaf)) { continue }
        $freshCartVersion = & $freshCartCandidate --version 2>$null
        if ($LASTEXITCODE -eq 0 -and "$freshCartVersion" -match '^(\d+)\.\d+\.\d+$' -and
            [int] $Matches[1] -ge $freshCartRequiredMajor) {
            return $freshCartCandidate
        }
    }
    throw "A stable .NET $freshCartRequiredMajor SDK or later is required for $freshCartTarget. Install it, or supply -DotnetExecutable with a compatible dotnet.exe path. Older Visual Studio versions cannot target this framework; use a supported IDE or these standalone scripts."
}
