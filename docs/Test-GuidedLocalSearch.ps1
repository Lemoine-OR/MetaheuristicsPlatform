[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.
    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "v0.26 GLS validation: missing '$Relative'." # Report the missing path as a validation failure.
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
            throw "v0.26 GLS validation: '$Relative' is missing '$marker'." # Report the missing marker so the affected input can be identified.
        } # Continue only after the expected content has been found.
    } # Finish checking this marker before advancing the required list.
} # Return successfully once every required marker has been checked.

$version = (Read-Utf8 "version.json") | ConvertFrom-Json # Set the version for the operations that follow.
$versionText = [version]([string]$version.version) # Retain the version text for rendering or validation.
if ($versionText -lt [version]"0.26.0") { # Check the repository version against the guard used by this validator.
    throw "v0.26 GLS validation: expected repository version 0.26.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Neighborhood\GuidedLocalSearchContracts.cs" @( # Resolve this input relative to the repository before testing its content.
        "IGuidedLocalSearchFeatureEnumerator", # Require this specific source or documentation marker in the checked file.
        "IGuidedLocalSearchFeatureModel", # Require this specific source or documentation marker in the checked file.
        "IGuidedLocalSearchPenaltyDeltaEvaluator", # Require this specific source or documentation marker in the checked file.
        "GuidedLocalSearchState" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Neighborhood\GuidedLocalSearchParameters.cs" @( # Resolve this input relative to the repository before testing its content.
        "GuidedLocalSearchParameters", # Require this specific source or documentation marker in the checked file.
        "PenaltyWeight", # Require this specific source or documentation marker in the checked file.
        "MaximumPenaltyUpdates", # Require this specific source or documentation marker in the checked file.
        "MaximumAcceptedMovesPerPenaltyPhase", # Require this specific source or documentation marker in the checked file.
        "SelectionPolicy" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Neighborhood\GuidedLocalSearchReferences.cs" @( # Resolve this input relative to the repository before testing its content.
        "TsangVoudouris1997", # Require this specific source or documentation marker in the checked file.
        "VoudourisTsang1999", # Require this specific source or documentation marker in the checked file.
        "10.1016/S0167-6377(96)00042-9", # Require the recorded publication DOI to remain present.
        "10.1016/S0377-2217(98)00099-X" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Neighborhood\GuidedLocalSearchOptimizer.cs" @( # Resolve this input relative to the repository before testing its content.
        "GuidedLocalSearchOptimizer", # Require this specific source or documentation marker in the checked file.
        'Id = "guided-local-search-voudouris-tsang-1999"', # Require this specific source or documentation marker in the checked file.
        "FindMaximumUtilityFeatures", # Require this specific source or documentation marker in the checked file.
        "TryEvaluateCandidatePenaltySum", # Require this specific source or documentation marker in the checked file.
        "RegisterExternalProbeEvaluation", # Require this specific source or documentation marker in the checked file.
        "PromoteOwnedExternalProbeSnapshot" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "tests\MetaheuristicsPlatform.Tests\GuidedLocalSearchTests.cs" @( # Resolve this input relative to the repository before testing its content.
        "GlsPenalizationEscapesOriginalLocalOptimum", # Require this specific source or documentation marker in the checked file.
        "GlsPenalizesAllMaximumUtilityTies", # Require this specific source or documentation marker in the checked file.
        "GlsGeneralizesPenaltyDirectionToMaximization", # Require this specific source or documentation marker in the checked file.
        "ExactObjectiveAndPenaltyDeltasAvoidFullCandidateEvaluation", # Require this specific source or documentation marker in the checked file.
        "DescriptorCarriesCanonicalGuidedLocalSearchReferences" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\algorithms\guided-local-search-voudouris-tsang-1999.md" @( # Resolve this input relative to the repository before testing its content.
        "## Mathematical details", # Require a section for the method's mathematical formulation.
        "u_i", # Require this specific source or documentation marker in the checked file.
        "10.1016/S0167-6377(96)00042-9", # Require the recorded publication DOI to remain present.
        "10.1016/S0377-2217(98)00099-X" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\guided-local-search-catalog.json" @( # Resolve this input relative to the repository before testing its content.
        '"guided-local-search-voudouris-tsang-1999"' # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Catalog\MetaheuristicAlgorithmIds.cs" @( # Resolve this input relative to the repository before testing its content.
        '"guided-local-search-voudouris-tsang-1999"' # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Catalog\MetaheuristicCatalog.cs" @( # Resolve this input relative to the repository before testing its content.
        '"guided-local-search-voudouris-tsang-1999"' # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\algorithm-catalog.json") | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$ids = # Set the ids for the operations that follow.
    @($catalog.algorithms | # Compute the value assigned to the ids.
      ForEach-Object { [string]$_.id }) # Apply the following mapping to each pipeline input.

if ($ids -notcontains
    "guided-local-search-voudouris-tsang-1999") {
    throw "v0.26 GLS validation: documentation catalog is missing GLS." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if (@($catalog.algorithms).Count -lt 16) { # Check the number of matching entries before using the result.
    throw "v0.26 GLS validation: expected at least sixteen public algorithms." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

$readme = Read-Utf8 "README.md" # Set the readme for the operations that follow.
foreach ($marker in @( # Check the required documentation markers one at a time.
    "guided-local-search-voudouris-tsang-1999"
)) {
    if (-not $readme.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "v0.26 GLS validation: README is missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> `
    "Guided Local Search validation passed: canonical feature penalties + exact-delta fast paths." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
