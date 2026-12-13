[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = # Resolve the path for the file operation that follows.
        Join-Path $Root $Relative # Resolve the child location relative to the selected base path.

    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Adaptive Large Neighborhood Search validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version]([string]$version.version) -lt [version]"0.53.0") { # Check the repository version against the guard used by this validator.
    throw "Adaptive Large Neighborhood Search validation: expected repository version 0.53.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

foreach ($relative in @(
    "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodSearchOptimizer.cs",
    "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodSearchParameters.cs",
    "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodSearchOperators.cs",
    "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodAdaptation.cs",
    "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodSearchAcceptance.cs",
    "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodSearchState.cs",
    "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodSearchReferences.cs",
    "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodOperatorSelection.cs",
    "tests\MetaheuristicsPlatform.Tests\AdaptiveLargeNeighborhoodSearchTests.cs",
    "benchmarks\MetaheuristicsPlatform.Benchmarks\AdaptiveLargeNeighborhoodSearchBenchmarks.cs",
    "docs\adaptive-large-neighborhood-search-component-catalog.json",
    "docs\Build-AdaptiveLargeNeighborhoodSearchDocumentation.ps1",
    "docs\pages\components\adaptive-large-neighborhood-search-components.md",
    "docs\pages\algorithms\adaptive-large-neighborhood-search-ropke-pisinger-2006.md"
)) { # Finish collecting the input list before processing its entries.
    if (-not (Test-Path -LiteralPath (Join-Path $Root $relative))) { # Check that the required path exists before accessing it.
        throw "Adaptive Large Neighborhood Search validation: missing '$relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
} # Finish the per-entry work before advancing the enumeration.

$source = # Keep the current input text available for the checks or transformations below.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodSearchOptimizer.cs"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "IAdaptiveLargeNeighborhoodOperatorSelectionSession selectionSession",
    "selectionSession.Select(",
    "_destroyOperators[destroyIndex]",
    "_repairOperators[repairIndex]",
    "visited.Add(",
    "AdaptiveLargeNeighborhoodAdaptation.DetermineReward(",
    "selectionSession.RecordOutcome(",
    "selectionSession.CompleteIteration(",
    "selectionSession.GetCurrentSelectionMetrics(",
    "context.Evaluate(",
    "context.EvaluateStopping(",
    "context.CompleteIteration(",
    "MaximumAdaptiveLargeNeighborhoodSearchIterations"
)) {
    if (-not $source.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Adaptive Large Neighborhood Search validation: implementation marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$selection =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodOperatorSelection.cs"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "IndependentSegmentedRouletteOperatorSelectionStrategy",
    "AdaptiveLargeNeighborhoodAdaptation.SelectIndex(",
    "AdaptiveLargeNeighborhoodAdaptation.UpdateWeight(",
    "SegmentUpdateCount",
    "parameters.SegmentLength"
)) {
    if (-not $selection.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Adaptive Large Neighborhood Search validation: canonical selection marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$adaptation =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodAdaptation.cs"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "random.NextDouble()",
    "accumulatedScore /",
    "(1.0 - reactionFactor) * currentWeight",
    "parameters.GlobalBestReward",
    "parameters.ImprovingReward",
    "parameters.AcceptedReward"
)) {
    if (-not $adaptation.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Adaptive Large Neighborhood Search validation: adaptation marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$acceptance =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodSearchAcceptance.cs"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "TrajectoryObjectiveComparison.ComputeDegradation",
    "Math.Pow(",
    "Math.Exp(",
    "random.NextDouble()"
)) {
    if (-not $acceptance.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Adaptive Large Neighborhood Search validation: acceptance marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$references =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodSearchReferences.cs"

foreach ($doi in @(
    "10.1287/trsc.1050.0135",
    "10.1016/j.cor.2005.09.012"
)) { # Finish collecting the input list before processing its entries.
    if (-not $references.Contains($doi)) { # Check that this source or generated artifact contains the required marker.
        throw "Adaptive Large Neighborhood Search validation: DOI '$doi' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

$tests =
    Read-Utf8 "tests\MetaheuristicsPlatform.Tests\AdaptiveLargeNeighborhoodSearchTests.cs"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "RouletteSelectionUsesPublishedWeightProportions",
    "SegmentWeightUpdateMatchesRopkePisingerFormula",
    "NovelOutcomeRewardTiersAreCanonical",
    "GeometricMetropolisAcceptanceIsSenseSymmetric",
    "OneIterationUsesExactlyOneDestroyAndOneRepair",
    "EvaluationBudgetStopsBeforeIncompleteAdaptiveCycleIsCounted",
    "SameSeedProducesSameAdaptiveTrajectory",
    "StableIdCatalogAndTypedFactoryRegistrationAreAvailable",
    "private sealed class CountingRandomSource",
    "public ulong NextUInt64()",
    "public void Fill("
)) {
    if (-not $tests.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Adaptive Large Neighborhood Search validation: focused test marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

if ($tests.Contains("FixedRandomSource")) { # Check that this source or generated artifact contains the required marker.
    throw "Adaptive Large Neighborhood Search validation: tests reference undeclared helper 'FixedRandomSource'." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\algorithm-catalog.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entry = # Select the catalog entry associated with this documentation target.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $catalog.algorithms |
        Where-Object { # Filter the catalog records using their stable identifiers.
            [string]$_.id -eq
                "adaptive-large-neighborhood-search-ropke-pisinger-2006"
        } # Finish matching the requested catalog identity.
    ) # Finish collecting the inputs for the next operation.

if ($entry.Count -ne 1) { # Require exactly one matching catalog entry to avoid an ambiguous association.
    throw "Adaptive Large Neighborhood Search validation: public catalog identity is missing or duplicated." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if ([string]$entry[0].doi -ne "10.1287/trsc.1050.0135") { # Check the stated validation precondition.
    throw "Adaptive Large Neighborhood Search validation: primary DOI mismatch." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if (-not [bool]$entry[0].requiresComposition) { # Check the stated validation precondition.
    throw "Adaptive Large Neighborhood Search validation: typed composition must remain explicit." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if (-not ([string]$entry[0].update).Contains('\begin{aligned}')) { # Check that this source or generated artifact contains the required marker.
    throw "Adaptive Large Neighborhood Search validation: update mathematics must use aligned display layout." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$components =
    (Read-Utf8 "docs\adaptive-large-neighborhood-search-component-catalog.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([int]$components.implementedCount -ne 4 -or
    [int]$components.reviewedDeferredCount -ne 3) {
    throw "Adaptive Large Neighborhood Search validation: component counts are incorrect." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> `
    "Adaptive Large Neighborhood Search validation passed: independent roulette pools + novelty-aware sigma rewards + segmented reaction-factor learning + geometric Metropolis acceptance." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
