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
    (Read-Utf8 "version.json") | # Compute the value assigned to the version.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version]([string]$version.version) -lt [version]"0.53.0") { # Check the repository version against the guard used by this validator.
    throw "Adaptive Large Neighborhood Search validation: expected repository version 0.53.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

foreach ($relative in @( # Gather the selected values as an array, even when there are zero or one results.
    "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodSearchOptimizer.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodSearchParameters.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodSearchOperators.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodAdaptation.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodSearchAcceptance.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodSearchState.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodSearchReferences.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodOperatorSelection.cs", # Identify the source or generated artifact consumed by this operation.
    "tests\MetaheuristicsPlatform.Tests\AdaptiveLargeNeighborhoodSearchTests.cs", # Identify the source or generated artifact consumed by this operation.
    "benchmarks\MetaheuristicsPlatform.Benchmarks\AdaptiveLargeNeighborhoodSearchBenchmarks.cs", # Identify the source or generated artifact consumed by this operation.
    "docs\adaptive-large-neighborhood-search-component-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-AdaptiveLargeNeighborhoodSearchDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\components\adaptive-large-neighborhood-search-components.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\adaptive-large-neighborhood-search-ropke-pisinger-2006.md" # Identify the source or generated artifact consumed by this operation.
)) { # Finish collecting the input list before processing its entries.
    if (-not (Test-Path -LiteralPath (Join-Path $Root $relative))) { # Check that the required path exists before accessing it.
        throw "Adaptive Large Neighborhood Search validation: missing '$relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
} # Finish the per-entry work before advancing the enumeration.

$source = # Keep the current input text available for the checks or transformations below.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodSearchOptimizer.cs" # Compute the value assigned to the source.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "IAdaptiveLargeNeighborhoodOperatorSelectionSession selectionSession", # Keep this text entry in the order expected by its consumer.
    "selectionSession.Select(", # Keep this text entry in the order expected by its consumer.
    "_destroyOperators[destroyIndex]", # Keep this text entry in the order expected by its consumer.
    "_repairOperators[repairIndex]", # Keep this text entry in the order expected by its consumer.
    "visited.Add(", # Keep this text entry in the order expected by its consumer.
    "AdaptiveLargeNeighborhoodAdaptation.DetermineReward(", # Keep this text entry in the order expected by its consumer.
    "selectionSession.RecordOutcome(", # Keep this text entry in the order expected by its consumer.
    "selectionSession.CompleteIteration(", # Keep this text entry in the order expected by its consumer.
    "selectionSession.GetCurrentSelectionMetrics(", # Keep this text entry in the order expected by its consumer.
    "context.Evaluate(", # Keep this text entry in the order expected by its consumer.
    "context.EvaluateStopping(", # Keep this text entry in the order expected by its consumer.
    "context.CompleteIteration(", # Keep this text entry in the order expected by its consumer.
    "MaximumAdaptiveLargeNeighborhoodSearchIterations" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $source.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Adaptive Large Neighborhood Search validation: implementation marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$selection = # Set the selection for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodOperatorSelection.cs" # Compute the value assigned to the selection.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "IndependentSegmentedRouletteOperatorSelectionStrategy", # Keep this text entry in the order expected by its consumer.
    "AdaptiveLargeNeighborhoodAdaptation.SelectIndex(", # Keep this text entry in the order expected by its consumer.
    "AdaptiveLargeNeighborhoodAdaptation.UpdateWeight(", # Keep this text entry in the order expected by its consumer.
    "SegmentUpdateCount", # Keep this text entry in the order expected by its consumer.
    "parameters.SegmentLength" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $selection.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Adaptive Large Neighborhood Search validation: canonical selection marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$adaptation = # Set the adaptation for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodAdaptation.cs" # Compute the value assigned to the adaptation.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "random.NextDouble()", # Keep this text entry in the order expected by its consumer.
    "accumulatedScore /", # Keep this text entry in the order expected by its consumer.
    "(1.0 - reactionFactor) * currentWeight", # Keep this text entry in the order expected by its consumer.
    "parameters.GlobalBestReward", # Keep this text entry in the order expected by its consumer.
    "parameters.ImprovingReward", # Keep this text entry in the order expected by its consumer.
    "parameters.AcceptedReward" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $adaptation.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Adaptive Large Neighborhood Search validation: adaptation marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$acceptance = # Set the acceptance for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodSearchAcceptance.cs" # Compute the value assigned to the acceptance.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "TrajectoryObjectiveComparison.ComputeDegradation", # Keep this text entry in the order expected by its consumer.
    "Math.Pow(", # Keep this text entry in the order expected by its consumer.
    "Math.Exp(", # Keep this text entry in the order expected by its consumer.
    "random.NextDouble()" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $acceptance.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Adaptive Large Neighborhood Search validation: acceptance marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$references = # Set the references for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodSearchReferences.cs" # Compute the value assigned to the references.

foreach ($doi in @( # Gather the selected values as an array, even when there are zero or one results.
    "10.1287/trsc.1050.0135", # Provide the recorded publication DOI for the current documentation entry.
    "10.1016/j.cor.2005.09.012" # Provide the recorded publication DOI for the current documentation entry.
)) { # Finish collecting the input list before processing its entries.
    if (-not $references.Contains($doi)) { # Check that this source or generated artifact contains the required marker.
        throw "Adaptive Large Neighborhood Search validation: DOI '$doi' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

$tests = # Set the tests for the operations that follow.
    Read-Utf8 "tests\MetaheuristicsPlatform.Tests\AdaptiveLargeNeighborhoodSearchTests.cs" # Compute the value assigned to the tests.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "RouletteSelectionUsesPublishedWeightProportions", # Keep this text entry in the order expected by its consumer.
    "SegmentWeightUpdateMatchesRopkePisingerFormula", # Keep this text entry in the order expected by its consumer.
    "NovelOutcomeRewardTiersAreCanonical", # Keep this text entry in the order expected by its consumer.
    "GeometricMetropolisAcceptanceIsSenseSymmetric", # Keep this text entry in the order expected by its consumer.
    "OneIterationUsesExactlyOneDestroyAndOneRepair", # Keep this text entry in the order expected by its consumer.
    "EvaluationBudgetStopsBeforeIncompleteAdaptiveCycleIsCounted", # Keep this text entry in the order expected by its consumer.
    "SameSeedProducesSameAdaptiveTrajectory", # Keep this text entry in the order expected by its consumer.
    "StableIdCatalogAndTypedFactoryRegistrationAreAvailable", # Keep this text entry in the order expected by its consumer.
    "private sealed class CountingRandomSource", # Keep this text entry in the order expected by its consumer.
    "public ulong NextUInt64()", # Keep this text entry in the order expected by its consumer.
    "public void Fill(" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $tests.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Adaptive Large Neighborhood Search validation: focused test marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

if ($tests.Contains("FixedRandomSource")) { # Check that this source or generated artifact contains the required marker.
    throw "Adaptive Large Neighborhood Search validation: tests reference undeclared helper 'FixedRandomSource'." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\algorithm-catalog.json") | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entry = # Select the catalog entry associated with this documentation target.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $catalog.algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Filter the catalog records using their stable identifiers.
            [string]$_.id -eq # Compare the selected value with the required value using case-insensitive equality.
                "adaptive-large-neighborhood-search-ropke-pisinger-2006" # Use this comparison value for the selection.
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

$components = # Set the components for the operations that follow.
    (Read-Utf8 "docs\adaptive-large-neighborhood-search-component-catalog.json") | # Compute the value assigned to the components.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([int]$components.implementedCount -ne 4 -or # Choose this case from the comparison with the expected value.
    [int]$components.reviewedDeferredCount -ne 3) { # Allow this alternative to satisfy the check.
    throw "Adaptive Large Neighborhood Search validation: component counts are incorrect." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> `
    "Adaptive Large Neighborhood Search validation passed: independent roulette pools + novelty-aware sigma rewards + segmented reaction-factor learning + geometric Metropolis acceptance." <# Supply this input to Write-Host before the downstream operation. #> `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
