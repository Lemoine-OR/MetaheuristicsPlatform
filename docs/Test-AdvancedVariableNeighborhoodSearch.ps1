[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.

    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "v0.27 advanced VNS validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

function Require-Contains(
    [string]$Relative,
    [string[]]$Markers) {

    $text = Read-Utf8 $Relative # Read the requested source with explicit UTF-8 decoding.

    foreach ($marker in $Markers) { # Visit each required marker and report it precisely if absent.
        if (-not $text.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
            throw "v0.27 advanced VNS validation: '$Relative' is missing '$marker'." # Report the missing marker so the affected input can be identified.
        } # Continue only after the expected content has been found.
    } # Finish checking this marker before advancing the required list.
} # Return successfully once every required marker has been checked.

$version = (Read-Utf8 "version.json") | ConvertFrom-Json # Set the version for the operations that follow.
$versionText = [version]([string]$version.version) # Retain the version text for rendering or validation.

if ($versionText -lt [version]"0.27.0") { # Check the repository version against the guard used by this validator.
    throw "v0.27 advanced VNS validation: expected repository version 0.27.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Neighborhood\AdvancedVariableNeighborhoodSearchContracts.cs" @( # Resolve this input relative to the repository before testing its content.
        "ISolutionDistance", # Require this specific source or documentation marker in the checked file.
        "AdvancedVariableNeighborhoodSearchState" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Neighborhood\AdvancedVariableNeighborhoodSearchParameters.cs" @( # Resolve this input relative to the repository before testing its content.
        "ReducedVariableNeighborhoodSearchParameters", # Require this specific source or documentation marker in the checked file.
        "GeneralVariableNeighborhoodSearchParameters", # Require this specific source or documentation marker in the checked file.
        "SkewedVariableNeighborhoodSearchParameters", # Require this specific source or documentation marker in the checked file.
        "Alpha", # Require this specific source or documentation marker in the checked file.
        "MaximumNeighborhoodRestarts" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Neighborhood\AdvancedVariableNeighborhoodSearchReferences.cs" @( # Resolve this input relative to the repository before testing its content.
        "HansenMladenovicTodosijevicHanafi2017", # Require this specific source or documentation marker in the checked file.
        "10.1007/s13675-016-0075-x" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Neighborhood\AdvancedVariableNeighborhoodSearchOptimizers.cs" @( # Resolve this input relative to the repository before testing its content.
        "ReducedVariableNeighborhoodSearchOptimizer", # Require this specific source or documentation marker in the checked file.
        "GeneralVariableNeighborhoodSearchOptimizer", # Require this specific source or documentation marker in the checked file.
        "SkewedVariableNeighborhoodSearchOptimizer", # Require this specific source or documentation marker in the checked file.
        'Id = "reduced-variable-neighborhood-search"', # Require this specific source or documentation marker in the checked file.
        'Id = "general-variable-neighborhood-search"', # Require this specific source or documentation marker in the checked file.
        'Id = "skewed-variable-neighborhood-search-hansen-mladenovic-2001"', # Require this specific source or documentation marker in the checked file.
        "VariableNeighborhoodDescentProcedure", # Require this specific source or documentation marker in the checked file.
        "ISolutionDistance" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "tests\MetaheuristicsPlatform.Tests\AdvancedVariableNeighborhoodSearchTests.cs" @( # Resolve this input relative to the repository before testing its content.
        "RvnsFindsImprovementWithoutLocalSearch", # Require this specific source or documentation marker in the checked file.
        "GvnsUsesVariableNeighborhoodDescentAsImprovementPhase", # Require this specific source or documentation marker in the checked file.
        "SvnsAcceptsWorseDistantCandidateAndEscapesValley", # Require this specific source or documentation marker in the checked file.
        "SvnsWithZeroAlphaRejectsStrictlyWorseRecentering", # Require this specific source or documentation marker in the checked file.
        "AdvancedVnsDescriptorsCarryCanonicalReferences" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

foreach ($page in @(
    "docs\pages\algorithms\reduced-variable-neighborhood-search.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\general-variable-neighborhood-search.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\skewed-variable-neighborhood-search-hansen-mladenovic-2001.md" # Identify the source or generated artifact consumed by this operation.
)) { # Finish collecting the input list before processing its entries.
    Require-Contains $page @( # Invoke Require-Contains with the inputs selected on this path.
        "## Mathematical details", # Require a section for the method's mathematical formulation.
        "10.1016/S0377-2217(00)00100-4", # Require the recorded publication DOI to remain present.
        "10.1007/s13675-016-0075-x" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.
} # Finish the per-entry work before advancing the enumeration.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\components\advanced-variable-neighborhood-search-variants.md" @( # Resolve this input relative to the repository before testing its content.
        "RVNS", # Require this specific source or documentation marker in the checked file.
        "GVNS", # Require this specific source or documentation marker in the checked file.
        "SVNS", # Require this specific source or documentation marker in the checked file.
        "VNDS", # Require this specific source or documentation marker in the checked file.
        "Reviewed / deferred" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

$variantCatalog = # Set the variant catalog for the operations that follow.
    (Read-Utf8 "docs\advanced-variable-neighborhood-search-catalog.json") | # Compute the value assigned to the variant catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if (@($variantCatalog.executable).Count -ne 3) { # Check the number of matching entries before using the result.
    throw "v0.27 advanced VNS validation: expected exactly three executable variants." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if (@($variantCatalog.reviewedDeferred).Count -ne 1) { # Check the number of matching entries before using the result.
    throw "v0.27 advanced VNS validation: expected exactly one reviewed/deferred variant." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if ([string]$variantCatalog.reviewedDeferred[0].id -ne
    "variable-neighborhood-decomposition-search") {
    throw "v0.27 advanced VNS validation: VNDS reviewed entry is missing." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\algorithm-catalog.json") | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$ids = # Set the ids for the operations that follow.
    @($catalog.algorithms | # Compute the value assigned to the ids.
      ForEach-Object { [string]$_.id }) # Apply the following mapping to each pipeline input.

foreach ($id in @(
    "reduced-variable-neighborhood-search",
    "general-variable-neighborhood-search",
    "skewed-variable-neighborhood-search-hansen-mladenovic-2001"
)) { # Finish collecting the input list before processing its entries.
    if ($ids -notcontains $id) { # Check the stated validation precondition.
        throw "v0.27 advanced VNS validation: documentation catalog is missing '$id'." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.
} # Complete the work for the current stable identifier before moving to the next item.

if (@($catalog.algorithms).Count -lt 19) { # Check the number of matching entries before using the result.
    throw "v0.27 advanced VNS validation: expected at least nineteen public algorithms." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

$readme = Read-Utf8 "README.md" # Set the readme for the operations that follow.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "reduced-variable-neighborhood-search",
    "general-variable-neighborhood-search",
    "skewed-variable-neighborhood-search-hansen-mladenovic-2001"
)) {
    if (-not $readme.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "v0.27 advanced VNS validation: README is missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> `
    "Advanced VNS validation passed: 3 executable variants (RVNS/GVNS/SVNS) + VNDS reviewed/deferred." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
