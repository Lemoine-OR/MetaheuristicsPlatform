[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Require-Contains( # Declare the inputs for the Require-Contains helper.
    [string]$Path, # Provide this entry in the order expected by the consumer.
    [string[]]$Markers) { # Begin the work controlled by the preceding condition or operation.

    $fullPath = Join-Path $Root $Path # Resolve the full path for the file operation that follows.
    if (-not (Test-Path $fullPath)) { # Check that the required path exists before accessing it.
        throw "v0.24 validation: missing '$Path'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    $text = Get-Content $fullPath -Raw # Retain the text for rendering or validation.
    foreach ($marker in $Markers) { # Visit each required marker and report it precisely if absent.
        if (-not $text.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
            throw "v0.24 validation: '$Path' is missing '$marker'." # Report the missing marker so the affected input can be identified.
        } # Continue only after the expected content has been found.
    } # Finish checking this marker before advancing the required list.
} # Return successfully once every required marker has been checked.

$version = Get-Content (Join-Path $Root "version.json") -Raw | ConvertFrom-Json # Set the version for the operations that follow.
$versionText = [version]([string]$version.version) # Retain the version text for rendering or validation.
if ($versionText -lt [version]"0.24.0") { # Check the repository version against the guard used by this validator.
    throw "v0.24 validation: expected repository version 0.24.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

Require-Contains "src\MetaheuristicsPlatform\Algorithms\Neighborhood\NeighborhoodSearchContracts.cs" @( # Invoke Require-Contains with the inputs selected on this path.
    "ISolutionPerturbation", # Require this specific source or documentation marker in the checked file.
    "NeighborhoodAcceptanceKind", # Require this specific source or documentation marker in the checked file.
    "DelegateSolutionPerturbation" # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "src\MetaheuristicsPlatform\Algorithms\Neighborhood\NeighborhoodSearchParameters.cs" @( # Invoke Require-Contains with the inputs selected on this path.
    "MultiStartLocalSearchParameters", # Require this specific source or documentation marker in the checked file.
    "IteratedLocalSearchParameters", # Require this specific source or documentation marker in the checked file.
    "MaximumStarts", # Require this specific source or documentation marker in the checked file.
    "MaximumIterations" # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "src\MetaheuristicsPlatform\Algorithms\Neighborhood\RestartIteratedLocalSearchOptimizers.cs" @( # Invoke Require-Contains with the inputs selected on this path.
    "MultiStartLocalSearchOptimizer", # Require this specific source or documentation marker in the checked file.
    "IteratedLocalSearchOptimizer", # Require this specific source or documentation marker in the checked file.
    'Id = "multi-start-local-search"', # Require this specific source or documentation marker in the checked file.
    'Id = "iterated-local-search-lourenco-martin-stutzle"', # Require this specific source or documentation marker in the checked file.
    "LourencoMartinStutzle2003", # Require this specific source or documentation marker in the checked file.
    "Marti2003" # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "src\MetaheuristicsPlatform\Algorithms\Neighborhood\NeighborhoodSearchReferences.cs" @( # Invoke Require-Contains with the inputs selected on this path.
    "10.1007/0-306-48056-5_11", # Require the recorded publication DOI to remain present.
    "10.1007/0-306-48056-5_12" # Require the recorded publication DOI to remain present.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "src\MetaheuristicsPlatform\Catalog\MetaheuristicAlgorithmIds.cs" @( # Invoke Require-Contains with the inputs selected on this path.
    '"multi-start-local-search"', # Require this specific source or documentation marker in the checked file.
    '"iterated-local-search-lourenco-martin-stutzle"' # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "src\MetaheuristicsPlatform\Catalog\MetaheuristicCatalog.cs" @( # Invoke Require-Contains with the inputs selected on this path.
    '"multi-start-local-search"', # Require this specific source or documentation marker in the checked file.
    '"iterated-local-search-lourenco-martin-stutzle"' # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "tests\MetaheuristicsPlatform.Tests\RestartIteratedLocalSearchTests.cs" @( # Invoke Require-Contains with the inputs selected on this path.
    "MultiStartRetainsBestSolutionAcrossIndependentStarts", # Require this specific source or documentation marker in the checked file.
    "IlsPerturbationCanEscapeInitialBasin", # Require this specific source or documentation marker in the checked file.
    "IlsAlwaysAcceptanceNeverLosesBestSoFar" # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "docs\pages\algorithms\multi-start-local-search.md" @( # Invoke Require-Contains with the inputs selected on this path.
    "## Mathematical details", # Require a section for the method's mathematical formulation.
    "10.1007/0-306-48056-5_12" # Require the recorded publication DOI to remain present.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "docs\pages\algorithms\iterated-local-search-lourenco-martin-stutzle.md" @( # Invoke Require-Contains with the inputs selected on this path.
    "## Mathematical details", # Require a section for the method's mathematical formulation.
    "10.1007/0-306-48056-5_11" # Require the recorded publication DOI to remain present.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "docs\restart-iterated-local-search-catalog.json" @( # Invoke Require-Contains with the inputs selected on this path.
    '"multi-start-local-search"', # Require this specific source or documentation marker in the checked file.
    '"iterated-local-search-lourenco-martin-stutzle"' # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

$catalog = Get-Content (Join-Path $Root "docs\algorithm-catalog.json") -Raw | ConvertFrom-Json # Set the catalog for the operations that follow.
$ids = @($catalog.algorithms | ForEach-Object { [string]$_.id }) # Set the ids for the operations that follow.
foreach ($id in @("multi-start-local-search", "iterated-local-search-lourenco-martin-stutzle")) { # Process the current stable identifier before advancing the input collection.
    if ($ids -notcontains $id) { # Check the stated validation precondition.
        throw "v0.24 validation: docs/algorithm-catalog.json is missing '$id'." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.
} # Complete the work for the current stable identifier before moving to the next item.

# Keep the v0.24 scope exact. These belong to later neighborhood-search releases.
$futureTokens = @( # Set the future tokens for the operations that follow.


) # Finish collecting the inputs for the next operation.
$neighborhoodFiles = Get-ChildItem (Join-Path $Root "src\MetaheuristicsPlatform\Algorithms\Neighborhood") -Filter "*.cs" -File # Collect the neighborhood files for the next processing step.
foreach ($file in $neighborhoodFiles) { # Process the current file before advancing the input collection.
    $text = Get-Content $file.FullName -Raw # Retain the text for rendering or validation.
    foreach ($token in $futureTokens) { # Handle each entry in the supplied collection before moving to the next one.
        if ($text.Contains($token)) { # Check that this source or generated artifact contains the required marker.
            throw "v0.24 validation: future algorithm '$token' must not be preintroduced in this release." # Report the missing marker so the affected input can be identified.
        } # Continue only after the expected content has been found.
    } # Finish the per-entry work before advancing the enumeration.
} # Complete the work for the current file before moving to the next item.

Write-Host "v0.24 restart / ILS validation passed." -ForegroundColor Green # Emit the operation status to the runner log.
