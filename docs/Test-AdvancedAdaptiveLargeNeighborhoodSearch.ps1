[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.

    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Advanced ALNS validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") | # Compute the value assigned to the version.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version]([string]$version.version) -lt [version]"0.54.0") { # Check the repository version against the guard used by this validator.
    throw "Advanced ALNS validation: expected repository version 0.54.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

foreach ($relative in @( # Gather the selected values as an array, even when there are zero or one results.
    "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodOperatorSelection.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdvancedAdaptiveLargeNeighborhoodSelection.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdvancedAdaptiveLargeNeighborhoodAcceptance.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdvancedAdaptiveLargeNeighborhoodSearchReferences.cs", # Identify the source or generated artifact consumed by this operation.
    "tests\MetaheuristicsPlatform.Tests\AdvancedAdaptiveLargeNeighborhoodSearchTests.cs", # Identify the source or generated artifact consumed by this operation.
    "benchmarks\MetaheuristicsPlatform.Benchmarks\AdvancedAdaptiveLargeNeighborhoodSearchBenchmarks.cs", # Identify the source or generated artifact consumed by this operation.
    "docs\advanced-adaptive-large-neighborhood-search-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-AdvancedAdaptiveLargeNeighborhoodSearchDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\components\advanced-adaptive-large-neighborhood-search-components.md" # Identify the source or generated artifact consumed by this operation.
)) { # Finish collecting the input list before processing its entries.
    if (-not (Test-Path -LiteralPath (Join-Path $Root $relative))) { # Check that the required path exists before accessing it.
        throw "Advanced ALNS validation: missing '$relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
} # Finish the per-entry work before advancing the enumeration.

$optimizer = # Set the optimizer for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodSearchOptimizer.cs" # Compute the value assigned to the optimizer.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "IAdaptiveLargeNeighborhoodOperatorSelectionStrategy", # Keep this text entry in the order expected by its consumer.
    "IndependentSegmentedRouletteOperatorSelectionStrategy.Instance", # Keep this text entry in the order expected by its consumer.
    "selectionSession.Select(", # Keep this text entry in the order expected by its consumer.
    "selectionSession.RecordOutcome(", # Keep this text entry in the order expected by its consumer.
    "selectionSession.CompleteIteration(" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $optimizer.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Advanced ALNS validation: optimizer extension marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$selection = # Set the selection for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdvancedAdaptiveLargeNeighborhoodSelection.cs" # Compute the value assigned to the selection.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "PairCoupledSegmentedRouletteOperatorSelectionStrategy", # Keep this text entry in the order expected by its consumer.
    "AlphaUcbOperatorPairSelectionStrategy", # Keep this text entry in the order expected by its consumer.
    "Math.Sqrt(", # Keep this text entry in the order expected by its consumer.
    "Math.Log(1.0 + iteration)", # Keep this text entry in the order expected by its consumer.
    "AdaptiveLargeNeighborhoodAdaptation.UpdateWeight(" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $selection.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Advanced ALNS validation: selection marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$acceptance = # Set the acceptance for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdvancedAdaptiveLargeNeighborhoodAcceptance.cs" # Compute the value assigned to the acceptance.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "TrajectoryAcceptanceLargeNeighborhoodAdapter", # Keep this text entry in the order expected by its consumer.
    "ThresholdAcceptancePolicy", # Keep this text entry in the order expected by its consumer.
    "RecordToRecordTravelAcceptancePolicy", # Keep this text entry in the order expected by its consumer.
    "TrajectoryAcceptanceContext" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $acceptance.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Advanced ALNS validation: acceptance marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$references = # Set the references for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdvancedAdaptiveLargeNeighborhoodSearchReferences.cs" # Compute the value assigned to the references.

foreach ($doi in @( # Gather the selected values as an array, even when there are zero or one results.
    "10.1002/net.21905", # Provide the recorded publication DOI for the current documentation entry.
    "10.1007/s12532-021-00209-7", # Provide the recorded publication DOI for the current documentation entry.
    "10.1007/s10732-018-9377-x" # Provide the recorded publication DOI for the current documentation entry.
)) { # Finish collecting the input list before processing its entries.
    if (-not $references.Contains($doi)) { # Check that this source or generated artifact contains the required marker.
        throw "Advanced ALNS validation: DOI '$doi' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

$tests = # Set the tests for the operations that follow.
    Read-Utf8 "tests\MetaheuristicsPlatform.Tests\AdvancedAdaptiveLargeNeighborhoodSearchTests.cs" # Compute the value assigned to the tests.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "PairCoupledSegmentedRouletteLearnsJointPairWeight", # Keep this text entry in the order expected by its consumer.
    "AlphaUcbExploresAllPairsBeforeExploitation", # Keep this text entry in the order expected by its consumer.
    "ThresholdAdapterUsesTrajectoryAcceptanceWithoutRandomDraw", # Keep this text entry in the order expected by its consumer.
    "RecordToRecordAdapterUsesBestRecordDeviation", # Keep this text entry in the order expected by its consumer.
    "private sealed class SequenceRandomSource", # Keep this text entry in the order expected by its consumer.
    "public ulong NextUInt64()", # Keep this text entry in the order expected by its consumer.
    "public void Fill(" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $tests.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Advanced ALNS validation: focused test marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\advanced-adaptive-large-neighborhood-search-catalog.json") | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([int]$catalog.implementedCount -ne 4 -or # Choose this case from the comparison with the expected value.
    [int]$catalog.reviewedDeferredCount -ne 2) { # Allow this alternative to satisfy the check.
    throw "Advanced ALNS validation: component counts are incorrect." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

foreach ($entry in @($catalog.entries | Where-Object formulaMode -eq "math")) { # Process the current catalog entry before advancing the input collection.
    if (-not ([string]$entry.formula).StartsWith('\begin{aligned}')) { # Check the stated validation precondition.
        throw "Advanced ALNS validation: mathematical component '$($entry.id)' must use aligned layout." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.
} # Complete the work for the current catalog entry before moving to the next item.

$publicCatalog = # Set the public catalog for the operations that follow.
    (Read-Utf8 "docs\algorithm-catalog.json") | # Compute the value assigned to the public catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if (@($publicCatalog.algorithms).Count -lt 44) { # Check the number of matching entries before using the result.
    throw "Advanced ALNS validation: repositories at v0.54.0 or later must preserve at least the 44 public algorithms present when v0.54.0 was released." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if (@($publicCatalog.algorithms | # Pass the selected output into the pipeline ending in Where-Object.
    Where-Object id -eq "adaptive-large-neighborhood-search-ropke-pisinger-2006").Count -ne 1) { # Keep only the entries matching the following predicate.
    throw "Advanced ALNS validation: canonical v0.53 ALNS identity must remain unique." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> `
    "Advanced ALNS validation passed: pair-coupled segmented roulette + alpha-UCB pair learning + Threshold/RTR acceptance composition; v0.54 public-algorithm floor preserved." <# Supply this input to Write-Host before the downstream operation. #> `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
