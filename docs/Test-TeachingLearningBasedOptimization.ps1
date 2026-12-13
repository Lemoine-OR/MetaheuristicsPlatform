[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

$catalogPath = Join-Path $Root "docs\algorithm-catalog.json" # Read catalog metadata from the checked-out repository.
$pagePath = Join-Path $Root "docs\pages\algorithms\teaching-learning-based-optimization-rao-savsani-vakharia-2011.md" # Resolve the input path used for the subsequent read or validation.
$sourcePath = Join-Path $Root "src\MetaheuristicsPlatform\Algorithms\TeachingLearningBasedOptimization\TeachingLearningBasedOptimizationOptimizer.cs" # Resolve the input path used for the subsequent read or validation.

foreach ($requiredPath in @($catalogPath, $pagePath, $sourcePath)) { # Check that the catalog, rendered page and implementation source are all available.
    if (-not (Test-Path -LiteralPath $requiredPath -PathType Leaf)) { # Require this source artifact to exist as a file.
        throw "Scientific contract missing required file '$requiredPath'." # Report the specific required path that was absent.
    } # Continue only after the required path has been found.
} # Finish the per-entry work before advancing the enumeration.

$catalog = [System.IO.File]::ReadAllText($catalogPath, [System.Text.Encoding]::UTF8) | ConvertFrom-Json # Set the catalog for the operations that follow.
$entry = @($catalog.algorithms | Where-Object { [string]$_.id -eq "teaching-learning-based-optimization-rao-savsani-vakharia-2011" }) # Set the entry for the operations that follow.

if ($entry.Count -ne 1) { throw "Scientific contract expected exactly one structured catalog entry for teaching-learning-based-optimization-rao-savsani-vakharia-2011." } # Choose this case from the comparison with the expected value.
if ([string]$entry[0].doi -ne "10.1016/j.cad.2010.12.015") { throw "Scientific contract DOI mismatch for teaching-learning-based-optimization-rao-savsani-vakharia-2011." } # Choose this case from the comparison with the expected value.
if ([string]$entry[0].class -ne "TeachingLearningBasedOptimizationOptimizer") { throw "Scientific contract runtime class mismatch for teaching-learning-based-optimization-rao-savsani-vakharia-2011." } # Choose this case from the comparison with the expected value.
if ([string]$entry[0].factoryMode -ne "direct") { throw "Scientific contract requires direct factory mode for teaching-learning-based-optimization-rao-savsani-vakharia-2011." } # Choose this case from the comparison with the expected value.

$page = [System.IO.File]::ReadAllText($pagePath, [System.Text.Encoding]::UTF8) # Retain the page for rendering or validation.
if (-not $page.Contains("10.1016/j.cad.2010.12.015") -or -not $page.Contains("teaching-learning-based-optimization-rao-savsani-vakharia-2011") -or -not $page.Contains("### Update equations / iterations")) { # Check that this source or generated artifact contains the required marker.
    throw "Scientific contract page lacks structured identity/equation sections." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$source = [System.IO.File]::ReadAllText($sourcePath, [System.Text.Encoding]::UTF8) # Set the source for the operations that follow.
if (-not $source.Contains("MetaheuristicAlgorithmIds.TeachingLearningBasedOptimization") -or -not $source.Contains("TeachingLearningBasedOptimizationReferences")) { # Check that this source or generated artifact contains the required marker.
    throw "Scientific contract source is not bound to the canonical ID/reference object." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

Write-Host "Scientific structured contract GREEN: teaching-learning-based-optimization-rao-savsani-vakharia-2011" -ForegroundColor Green # Emit the operation status to the runner log.
