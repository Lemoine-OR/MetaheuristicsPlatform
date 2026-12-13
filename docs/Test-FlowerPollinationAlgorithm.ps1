[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
)

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

$catalogPath =
    Join-Path $Root "docs\algorithm-catalog.json"

$pagePath =
    Join-Path $Root "docs\pages\algorithms\flower-pollination-algorithm-yang-2012.md"

$sourcePath =
    Join-Path $Root "src\MetaheuristicsPlatform\Algorithms\FlowerPollination\FlowerPollinationOptimizer.cs"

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
            [string]$_.id -eq "flower-pollination-algorithm-yang-2012"
        }
    )

if ($entry.Count -ne 1) { # Require exactly one matching catalog entry to avoid an ambiguous association.
    throw "Scientific contract expected exactly one structured catalog entry for flower-pollination-algorithm-yang-2012."
}

if ([string]$entry[0].doi -ne "10.1007/978-3-642-32894-7_27") {
    throw "Scientific contract DOI mismatch for flower-pollination-algorithm-yang-2012."
}

if ([string]$entry[0].class -ne "FlowerPollinationOptimizer") {
    throw "Scientific contract runtime class mismatch for flower-pollination-algorithm-yang-2012."
}

if ([string]$entry[0].factoryMode -ne "direct") {
    throw "Scientific contract requires direct factory mode for flower-pollination-algorithm-yang-2012."
}

$page =
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $pagePath,
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

if (-not $page.Contains("10.1007/978-3-642-32894-7_27") -or
    -not $page.Contains("flower-pollination-algorithm-yang-2012") -or
    -not $page.Contains("### Update equations / iterations")) {
    throw "Scientific contract page lacks structured identity/equation sections."
}

$source =
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $sourcePath,
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

if (-not $source.Contains("MetaheuristicAlgorithmIds.FlowerPollinationAlgorithm") -or
    -not $source.Contains("FlowerPollinationReferences")) {
    throw "Scientific contract source is not bound to the canonical ID/reference object."
}

Write-Host "Scientific structured contract GREEN: flower-pollination-algorithm-yang-2012" -ForegroundColor Green
