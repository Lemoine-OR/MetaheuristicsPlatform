[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
)

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

$catalogPath =
    Join-Path $Root "docs\algorithm-catalog.json"

$pagePath =
    Join-Path $Root "docs\pages\algorithms\grey-wolf-optimizer-mirjalili-mirjalili-lewis-2014.md"

$sourcePath =
    Join-Path $Root "src\MetaheuristicsPlatform\Algorithms\GreyWolf\GreyWolfOptimizer.cs"

foreach ($requiredPath in @(
    $catalogPath,
    $pagePath,
    $sourcePath
)) {
    if (-not (Test-Path -LiteralPath $requiredPath -PathType Leaf)) {
        throw "Scientific contract missing required file '$requiredPath'."
    }
}

$catalog =
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $catalogPath,
        [System.Text.Encoding]::UTF8) |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entry =
    @(
        $catalog.algorithms |
        Where-Object {
            [string]$_.id -eq "grey-wolf-optimizer-mirjalili-mirjalili-lewis-2014"
        }
    )

if ($entry.Count -ne 1) { # Require exactly one matching catalog entry to avoid an ambiguous association.
    throw "Scientific contract expected exactly one structured catalog entry for grey-wolf-optimizer-mirjalili-mirjalili-lewis-2014."
}

if ([string]$entry[0].doi -ne "10.1016/j.advengsoft.2013.12.007") {
    throw "Scientific contract DOI mismatch for grey-wolf-optimizer-mirjalili-mirjalili-lewis-2014."
}

if ([string]$entry[0].class -ne "GreyWolfOptimizer") {
    throw "Scientific contract runtime class mismatch for grey-wolf-optimizer-mirjalili-mirjalili-lewis-2014."
}

if ([string]$entry[0].factoryMode -ne "direct") {
    throw "Scientific contract requires direct factory mode for grey-wolf-optimizer-mirjalili-mirjalili-lewis-2014."
}

$page =
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $pagePath,
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

if (-not $page.Contains("10.1016/j.advengsoft.2013.12.007") -or
    -not $page.Contains("grey-wolf-optimizer-mirjalili-mirjalili-lewis-2014") -or
    -not $page.Contains("### Update equations / iterations")) {
    throw "Scientific contract page lacks structured identity/equation sections."
}

$source =
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $sourcePath,
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

if (-not $source.Contains("MetaheuristicAlgorithmIds.GreyWolfOptimizer") -or
    -not $source.Contains("GreyWolfOptimizerReferences")) {
    throw "Scientific contract source is not bound to the canonical ID/reference object."
}

Write-Host "Scientific structured contract GREEN: grey-wolf-optimizer-mirjalili-mirjalili-lewis-2014" -ForegroundColor Green
