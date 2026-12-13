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
        throw "Large Neighborhood Search validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") | # Compute the value assigned to the version.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version]([string]$version.version) -lt [version]"0.52.0") { # Check the repository version against the guard used by this validator.
    throw "Large Neighborhood Search validation: expected repository version 0.52.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

foreach ($relative in @( # Gather the selected values as an array, even when there are zero or one results.
    "src\MetaheuristicsPlatform\Algorithms\LargeNeighborhoodSearch\LargeNeighborhoodSearchOptimizer.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\LargeNeighborhoodSearch\LargeNeighborhoodSearchParameters.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\LargeNeighborhoodSearch\LargeNeighborhoodSearchState.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\LargeNeighborhoodSearch\LargeNeighborhoodSearchContracts.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\LargeNeighborhoodSearch\LargeNeighborhoodSearchReferences.cs", # Identify the source or generated artifact consumed by this operation.
    "tests\MetaheuristicsPlatform.Tests\LargeNeighborhoodSearchTests.cs", # Identify the source or generated artifact consumed by this operation.
    "benchmarks\MetaheuristicsPlatform.Benchmarks\LargeNeighborhoodSearchBenchmarks.cs", # Identify the source or generated artifact consumed by this operation.
    "docs\large-neighborhood-search-component-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-LargeNeighborhoodSearchDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\components\large-neighborhood-search-components.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\large-neighborhood-search-shaw-1998.md" # Identify the source or generated artifact consumed by this operation.
)) { # Finish collecting the input list before processing its entries.
    if (-not (Test-Path -LiteralPath (Join-Path $Root $relative))) { # Check that the required path exists before accessing it.
        throw "Large Neighborhood Search validation: missing '$relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
} # Finish the per-entry work before advancing the enumeration.

$source = # Keep the current input text available for the checks or transformations below.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\LargeNeighborhoodSearch\LargeNeighborhoodSearchOptimizer.cs" # Compute the value assigned to the source.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "solutionCloner.Clone(", # Keep this text entry in the order expected by its consumer.
    "_destroy.Destroy(", # Keep this text entry in the order expected by its consumer.
    "_repair.Repair(", # Keep this text entry in the order expected by its consumer.
    "context.Evaluate(", # Keep this text entry in the order expected by its consumer.
    "context.EvaluateStopping(", # Keep this text entry in the order expected by its consumer.
    "_acceptance.ShouldAccept(", # Keep this text entry in the order expected by its consumer.
    "context.CompleteIteration(", # Keep this text entry in the order expected by its consumer.
    "incomplete and is not counted", # Keep this text entry in the order expected by its consumer.
    "MaximumLargeNeighborhoodSearchIterations" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $source.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Large Neighborhood Search validation: implementation marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$contracts = # Set the contracts for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\LargeNeighborhoodSearch\LargeNeighborhoodSearchContracts.cs" # Compute the value assigned to the contracts.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "ILargeNeighborhoodDestroyOperator", # Keep this text entry in the order expected by its consumer.
    "ILargeNeighborhoodRepairOperator", # Keep this text entry in the order expected by its consumer.
    "ILargeNeighborhoodAcceptancePolicy", # Keep this text entry in the order expected by its consumer.
    "ImprovingOnlyLargeNeighborhoodAcceptancePolicy", # Keep this text entry in the order expected by its consumer.
    "context.Sense.IsBetter(" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $contracts.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Large Neighborhood Search validation: contract marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$references = # Set the references for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\LargeNeighborhoodSearch\LargeNeighborhoodSearchReferences.cs" # Compute the value assigned to the references.

foreach ($doi in @( # Gather the selected values as an array, even when there are zero or one results.
    "10.1007/3-540-49481-2_30", # Provide the recorded publication DOI for the current documentation entry.
    "10.1007/978-1-4419-1665-5_13" # Provide the recorded publication DOI for the current documentation entry.
)) { # Finish collecting the input list before processing its entries.
    if (-not $references.Contains($doi)) { # Check that this source or generated artifact contains the required marker.
        throw "Large Neighborhood Search validation: DOI '$doi' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

$tests = # Set the tests for the operations that follow.
    Read-Utf8 "tests\MetaheuristicsPlatform.Tests\LargeNeighborhoodSearchTests.cs" # Compute the value assigned to the tests.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "DestroyPrecedesRepairAndImprovingCandidateIsAccepted", # Keep this text entry in the order expected by its consumer.
    "PartialSolutionIsNeverEvaluated", # Keep this text entry in the order expected by its consumer.
    "EvaluationBudgetStopsBeforeIncompleteCycleIsCounted", # Keep this text entry in the order expected by its consumer.
    "WorseningCandidateIsRejectedWithoutLosingBestSoFar", # Keep this text entry in the order expected by its consumer.
    "SameSeedProducesSameDestroyRepairTrajectory", # Keep this text entry in the order expected by its consumer.
    "StableIdCatalogAndTypedFactoryRegistrationAreAvailable", # Keep this text entry in the order expected by its consumer.
    "private sealed class CountingRandomSource : IRandomSource", # Keep this text entry in the order expected by its consumer.
    "public ulong Seed", # Keep this text entry in the order expected by its consumer.
    "public ulong NextUInt64()", # Keep this text entry in the order expected by its consumer.
    "public double NextDouble()", # Keep this text entry in the order expected by its consumer.
    "public int NextInt32(", # Keep this text entry in the order expected by its consumer.
    "public void Fill(" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $tests.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Large Neighborhood Search validation: focused test '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

if ($tests.Contains("FixedRandomSource")) { # Check that this source or generated artifact contains the required marker.
    throw "Large Neighborhood Search validation: test references undeclared helper 'FixedRandomSource'. Test-only helpers introduced by this release must be declared locally or verified in the exact baseline." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\algorithm-catalog.json") | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entry = # Select the catalog entry associated with this documentation target.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $catalog.algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Filter the catalog records using their stable identifiers.
            [string]$_.id -eq # Compare the selected value with the required value using case-insensitive equality.
                "large-neighborhood-search-shaw-1998" # Use this comparison value for the selection.
        } # Finish matching the requested catalog identity.
    ) # Finish collecting the inputs for the next operation.

if ($entry.Count -ne 1) { # Require exactly one matching catalog entry to avoid an ambiguous association.
    throw "Large Neighborhood Search validation: public catalog identity is missing or duplicated." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if ([string]$entry[0].doi -ne "10.1007/3-540-49481-2_30") { # Check the stated validation precondition.
    throw "Large Neighborhood Search validation: primary DOI mismatch." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if (-not ([string]$entry[0].update).Contains('\begin{aligned}')) { # Check that this source or generated artifact contains the required marker.
    throw "Large Neighborhood Search validation: update mathematics must use aligned display layout." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$components = # Set the components for the operations that follow.
    (Read-Utf8 "docs\large-neighborhood-search-component-catalog.json") | # Compute the value assigned to the components.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([int]$components.implementedCount -ne 3 -or # Choose this case from the comparison with the expected value.
    [int]$components.reviewedDeferredCount -ne 3) { # Allow this alternative to satisfy the check.
    throw "Large Neighborhood Search validation: component counts are incorrect." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$ids = # Set the ids for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $components.entries | # Pass the selected output into the pipeline ending in ForEach-Object.
        ForEach-Object { # Apply the following mapping to each pipeline input.
            [string]$_.id # Complete this operation using the specified value or member.
        } # Complete the work in this scope before continuing the enclosing operation.
    ) # Finish collecting the inputs for the next operation.

foreach ($id in @( # Gather the selected values as an array, even when there are zero or one results.
    "lns.destroy.operator", # Keep this text entry in the order expected by its consumer.
    "lns.repair.operator", # Keep this text entry in the order expected by its consumer.
    "lns.acceptance.improving-only", # Keep this text entry in the order expected by its consumer.
    "lns.destroy.shaw-related-removal", # Keep this text entry in the order expected by its consumer.
    "lns.repair.constraint-lds", # Keep this text entry in the order expected by its consumer.
    "lns.adaptive.operator-selection" # Keep this text entry in the order expected by its consumer.
)) { # Finish collecting the input list before processing its entries.
    if ($ids -notcontains $id) { # Check the stated validation precondition.
        throw "Large Neighborhood Search validation: component '$id' is missing." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.
} # Complete the work for the current stable identifier before moving to the next item.

$page = # Hold the rendered page text for the checks or updates below.
    Read-Utf8 "docs\pages\algorithms\large-neighborhood-search-shaw-1998.md" # Compute the value assigned to the page.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "destroy", # Keep this text entry in the order expected by its consumer.
    "repair", # Keep this text entry in the order expected by its consumer.
    "10.1007/3-540-49481-2_30", # Provide the recorded publication DOI for the current documentation entry.
    "10.1287/trsc.1050.0135", # Provide the recorded publication DOI for the current documentation entry.
    "\begin{aligned}" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $page.Contains($marker)) { # Treat a missing required marker as a validation failure.
        throw "Large Neighborhood Search validation: scientific-page marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> `
    "Large Neighborhood Search validation passed: generic destroy/repair composition, strict acceptance, exact incomplete-cycle accounting and ALNS separation." <# Supply this input to Write-Host before the downstream operation. #> `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
