[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.
    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "v0.25 VNS validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
    return [System.IO.File]::ReadAllText($path, [System.Text.Encoding]::UTF8) # Return the stated value or end the helper on this control path.
} # Return to the caller after decoding the requested file.

function Require-Contains([string]$Relative, [string[]]$Markers) { # Define a reusable check for required text in an input file.
    $text = Read-Utf8 $Relative # Read the requested source with explicit UTF-8 decoding.
    foreach ($marker in $Markers) { # Visit each required marker and report it precisely if absent.
        if (-not $text.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
            throw "v0.25 VNS validation: '$Relative' is missing '$marker'." # Report the missing marker so the affected input can be identified.
        } # Continue only after the expected content has been found.
    } # Finish checking this marker before advancing the required list.
} # Return successfully once every required marker has been checked.

$version = (Read-Utf8 "version.json") | ConvertFrom-Json # Set the version for the operations that follow.
$versionText = [version]([string]$version.version) # Retain the version text for rendering or validation.
if ($versionText -lt [version]"0.25.0") { # Check the repository version against the guard used by this validator.
    throw "v0.25 VNS validation: expected repository version 0.25.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

Require-Contains "src\MetaheuristicsPlatform\Algorithms\Neighborhood\VariableNeighborhoodSearchReferences.cs" @( # Invoke Require-Contains with the inputs selected on this path.
    "MladenovicHansen1997", # Require this specific source or documentation marker in the checked file.
    "HansenMladenovic2001", # Require this specific source or documentation marker in the checked file.
    "10.1016/S0305-0548(97)00031-2", # Require the recorded publication DOI to remain present.
    "10.1016/S0377-2217(00)00100-4" # Require the recorded publication DOI to remain present.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "src\MetaheuristicsPlatform\Algorithms\Neighborhood\VariableNeighborhoodSearchParameters.cs" @( # Invoke Require-Contains with the inputs selected on this path.
    "VariableNeighborhoodDescentParameters", # Require this specific source or documentation marker in the checked file.
    "VariableNeighborhoodSearchParameters", # Require this specific source or documentation marker in the checked file.
    "MaximumNeighborhoodRestarts", # Require this specific source or documentation marker in the checked file.
    "MaximumCycles" # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "src\MetaheuristicsPlatform\Algorithms\Neighborhood\VariableNeighborhoodDescentProcedure.cs" @( # Invoke Require-Contains with the inputs selected on this path.
    "VariableNeighborhoodDescentProcedure", # Require this specific source or documentation marker in the checked file.
    "ILocalSearchProcedure", # Require this specific source or documentation marker in the checked file.
    "NeighborhoodRestarts", # Require this specific source or documentation marker in the checked file.
    "VariableNeighborhoodDescentState" # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "src\MetaheuristicsPlatform\Algorithms\Neighborhood\VariableNeighborhoodSearchOptimizers.cs" @( # Invoke Require-Contains with the inputs selected on this path.
    "VariableNeighborhoodDescentOptimizer", # Require this specific source or documentation marker in the checked file.
    "VariableNeighborhoodSearchOptimizer", # Require this specific source or documentation marker in the checked file.
    'Id = "variable-neighborhood-descent"', # Require this specific source or documentation marker in the checked file.
    'Id = "variable-neighborhood-search-mladenovic-hansen"', # Require this specific source or documentation marker in the checked file.
    "MaximumVnsCycles" # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "tests\MetaheuristicsPlatform.Tests\VariableNeighborhoodSearchTests.cs" @( # Invoke Require-Contains with the inputs selected on this path.
    "VndRestartsAtFirstNeighborhoodAfterImprovement", # Require this specific source or documentation marker in the checked file.
    "ReusableVndProcedureCanBeComposedInsideVns", # Require this specific source or documentation marker in the checked file.
    "VnsResetsShakingNeighborhoodAfterStrictImprovement", # Require this specific source or documentation marker in the checked file.
    "VnsNeverLosesBestSoFarWhenLaterShakesAreWorse", # Require this specific source or documentation marker in the checked file.
    "VnsDescriptorCarriesOriginalScientificReference" # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "docs\pages\algorithms\variable-neighborhood-descent.md" @( # Invoke Require-Contains with the inputs selected on this path.
    "## Mathematical details", # Require a section for the method's mathematical formulation.
    "10.1016/S0377-2217(00)00100-4" # Require the recorded publication DOI to remain present.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "docs\pages\algorithms\variable-neighborhood-search-mladenovic-hansen.md" @( # Invoke Require-Contains with the inputs selected on this path.
    "## Mathematical details", # Require a section for the method's mathematical formulation.
    "10.1016/S0305-0548(97)00031-2" # Require the recorded publication DOI to remain present.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "docs\variable-neighborhood-search-catalog.json" @( # Invoke Require-Contains with the inputs selected on this path.
    '"variable-neighborhood-descent"', # Require this specific source or documentation marker in the checked file.
    '"variable-neighborhood-search-mladenovic-hansen"' # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "src\MetaheuristicsPlatform\Catalog\MetaheuristicAlgorithmIds.cs" @( # Invoke Require-Contains with the inputs selected on this path.
    '"variable-neighborhood-descent"', # Require this specific source or documentation marker in the checked file.
    '"variable-neighborhood-search-mladenovic-hansen"' # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "src\MetaheuristicsPlatform\Catalog\MetaheuristicCatalog.cs" @( # Invoke Require-Contains with the inputs selected on this path.
    '"variable-neighborhood-descent"', # Require this specific source or documentation marker in the checked file.
    '"variable-neighborhood-search-mladenovic-hansen"' # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

$catalog = (Read-Utf8 "docs\algorithm-catalog.json") | ConvertFrom-Json # Set the catalog for the operations that follow.
$ids = @($catalog.algorithms | ForEach-Object { [string]$_.id }) # Set the ids for the operations that follow.
foreach ($id in @(
    "variable-neighborhood-descent",
    "variable-neighborhood-search-mladenovic-hansen"
)) { # Finish collecting the input list before processing its entries.
    if ($ids -notcontains $id) { # Check the stated validation precondition.
        throw "v0.25 VNS validation: docs/algorithm-catalog.json is missing '$id'." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.
} # Complete the work for the current stable identifier before moving to the next item.

if (@($catalog.algorithms).Count -lt 15) { # Check the number of matching entries before using the result.
    throw "v0.25 VNS validation: expected at least fifteen public algorithms." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

$readme = Read-Utf8 "README.md" # Set the readme for the operations that follow.
foreach ($marker in @( # Check the required documentation markers one at a time.
    "variable-neighborhood-descent",
    "variable-neighborhood-search-mladenovic-hansen"
)) {
    if (-not $readme.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "v0.25 VNS validation: README is missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$futureTokens = @( # Set the future tokens for the operations that follow.

) # Finish collecting the inputs for the next operation.
$neighborhoodFiles = Get-ChildItem <# Collect the neighborhood files for the next processing step. #> <# Collect the neighborhood files for the next processing step. #> <# Collect the neighborhood files for the next processing step. #> `
    (Join-Path $Root "src\MetaheuristicsPlatform\Algorithms\Neighborhood") <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> `
    -Filter "*.cs" -File # Limit the enumerated inputs to files matching this filter.

foreach ($file in $neighborhoodFiles) { # Process the current file before advancing the input collection.
    $text = [System.IO.File]::ReadAllText($file.FullName, [System.Text.Encoding]::UTF8) # Retain the text for rendering or validation.
    foreach ($token in $futureTokens) { # Handle each entry in the supplied collection before moving to the next one.
        if ($text.Contains($token)) { # Check that this source or generated artifact contains the required marker.
            throw "v0.25 VNS validation: future algorithm '$token' must not be preintroduced." # Report the missing marker so the affected input can be identified.
        } # Continue only after the expected content has been found.
    } # Finish the per-entry work before advancing the enumeration.
} # Complete the work for the current file before moving to the next item.

Write-Host "Variable Neighborhood Search validation passed: VND + canonical basic VNS." -ForegroundColor Green # Emit the operation status to the runner log.
