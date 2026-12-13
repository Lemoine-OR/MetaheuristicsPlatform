[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Require-Contains(
    [string]$Path,
    [string[]]$Markers) {

    $fullPath = Join-Path $Root $Path
    if (-not (Test-Path $fullPath)) {
        throw "v0.24 validation: missing '$Path'."
    }

    $text = Get-Content $fullPath -Raw
    foreach ($marker in $Markers) { # Visit each required marker and report it precisely if absent.
        if (-not $text.Contains($marker)) {
            throw "v0.24 validation: '$Path' is missing '$marker'."
        }
    } # Finish checking this marker before advancing the required list.
} # Return successfully once every required marker has been checked.

$version = Get-Content (Join-Path $Root "version.json") -Raw | ConvertFrom-Json
$versionText = [version]([string]$version.version)
if ($versionText -lt [version]"0.24.0") {
    throw "v0.24 validation: expected repository version 0.24.0 or later."
}

Require-Contains "src\MetaheuristicsPlatform\Algorithms\Neighborhood\NeighborhoodSearchContracts.cs" @(
    "ISolutionPerturbation", # Require this specific source or documentation marker in the checked file.
    "NeighborhoodAcceptanceKind", # Require this specific source or documentation marker in the checked file.
    "DelegateSolutionPerturbation" # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "src\MetaheuristicsPlatform\Algorithms\Neighborhood\NeighborhoodSearchParameters.cs" @(
    "MultiStartLocalSearchParameters", # Require this specific source or documentation marker in the checked file.
    "IteratedLocalSearchParameters", # Require this specific source or documentation marker in the checked file.
    "MaximumStarts", # Require this specific source or documentation marker in the checked file.
    "MaximumIterations" # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "src\MetaheuristicsPlatform\Algorithms\Neighborhood\RestartIteratedLocalSearchOptimizers.cs" @(
    "MultiStartLocalSearchOptimizer", # Require this specific source or documentation marker in the checked file.
    "IteratedLocalSearchOptimizer", # Require this specific source or documentation marker in the checked file.
    'Id = "multi-start-local-search"', # Require this specific source or documentation marker in the checked file.
    'Id = "iterated-local-search-lourenco-martin-stutzle"', # Require this specific source or documentation marker in the checked file.
    "LourencoMartinStutzle2003", # Require this specific source or documentation marker in the checked file.
    "Marti2003" # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "src\MetaheuristicsPlatform\Algorithms\Neighborhood\NeighborhoodSearchReferences.cs" @(
    "10.1007/0-306-48056-5_11", # Require the recorded publication DOI to remain present.
    "10.1007/0-306-48056-5_12" # Require the recorded publication DOI to remain present.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "src\MetaheuristicsPlatform\Catalog\MetaheuristicAlgorithmIds.cs" @(
    '"multi-start-local-search"', # Require this specific source or documentation marker in the checked file.
    '"iterated-local-search-lourenco-martin-stutzle"' # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "src\MetaheuristicsPlatform\Catalog\MetaheuristicCatalog.cs" @(
    '"multi-start-local-search"', # Require this specific source or documentation marker in the checked file.
    '"iterated-local-search-lourenco-martin-stutzle"' # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "tests\MetaheuristicsPlatform.Tests\RestartIteratedLocalSearchTests.cs" @(
    "MultiStartRetainsBestSolutionAcrossIndependentStarts", # Require this specific source or documentation marker in the checked file.
    "IlsPerturbationCanEscapeInitialBasin", # Require this specific source or documentation marker in the checked file.
    "IlsAlwaysAcceptanceNeverLosesBestSoFar" # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "docs\pages\algorithms\multi-start-local-search.md" @(
    "## Mathematical details", # Require a section for the method's mathematical formulation.
    "10.1007/0-306-48056-5_12" # Require the recorded publication DOI to remain present.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "docs\pages\algorithms\iterated-local-search-lourenco-martin-stutzle.md" @(
    "## Mathematical details", # Require a section for the method's mathematical formulation.
    "10.1007/0-306-48056-5_11" # Require the recorded publication DOI to remain present.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "docs\restart-iterated-local-search-catalog.json" @(
    '"multi-start-local-search"', # Require this specific source or documentation marker in the checked file.
    '"iterated-local-search-lourenco-martin-stutzle"' # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

$catalog = Get-Content (Join-Path $Root "docs\algorithm-catalog.json") -Raw | ConvertFrom-Json
$ids = @($catalog.algorithms | ForEach-Object { [string]$_.id })
foreach ($id in @("multi-start-local-search", "iterated-local-search-lourenco-martin-stutzle")) {
    if ($ids -notcontains $id) {
        throw "v0.24 validation: docs/algorithm-catalog.json is missing '$id'."
    }
}

# Keep the v0.24 scope exact. These belong to later neighborhood-search releases.
$futureTokens = @(


)
$neighborhoodFiles = Get-ChildItem (Join-Path $Root "src\MetaheuristicsPlatform\Algorithms\Neighborhood") -Filter "*.cs" -File
foreach ($file in $neighborhoodFiles) {
    $text = Get-Content $file.FullName -Raw
    foreach ($token in $futureTokens) {
        if ($text.Contains($token)) {
            throw "v0.24 validation: future algorithm '$token' must not be preintroduced in this release."
        }
    }
}

Write-Host "v0.24 restart / ILS validation passed." -ForegroundColor Green
