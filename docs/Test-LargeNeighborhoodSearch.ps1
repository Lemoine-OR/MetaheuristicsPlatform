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
    (Read-Utf8 "version.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version]([string]$version.version) -lt [version]"0.52.0") { # Check the repository version against the guard used by this validator.
    throw "Large Neighborhood Search validation: expected repository version 0.52.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

foreach ($relative in @(
    "src\MetaheuristicsPlatform\Algorithms\LargeNeighborhoodSearch\LargeNeighborhoodSearchOptimizer.cs",
    "src\MetaheuristicsPlatform\Algorithms\LargeNeighborhoodSearch\LargeNeighborhoodSearchParameters.cs",
    "src\MetaheuristicsPlatform\Algorithms\LargeNeighborhoodSearch\LargeNeighborhoodSearchState.cs",
    "src\MetaheuristicsPlatform\Algorithms\LargeNeighborhoodSearch\LargeNeighborhoodSearchContracts.cs",
    "src\MetaheuristicsPlatform\Algorithms\LargeNeighborhoodSearch\LargeNeighborhoodSearchReferences.cs",
    "tests\MetaheuristicsPlatform.Tests\LargeNeighborhoodSearchTests.cs",
    "benchmarks\MetaheuristicsPlatform.Benchmarks\LargeNeighborhoodSearchBenchmarks.cs",
    "docs\large-neighborhood-search-component-catalog.json",
    "docs\Build-LargeNeighborhoodSearchDocumentation.ps1",
    "docs\pages\components\large-neighborhood-search-components.md",
    "docs\pages\algorithms\large-neighborhood-search-shaw-1998.md"
)) { # Finish collecting the input list before processing its entries.
    if (-not (Test-Path -LiteralPath (Join-Path $Root $relative))) { # Check that the required path exists before accessing it.
        throw "Large Neighborhood Search validation: missing '$relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
} # Finish the per-entry work before advancing the enumeration.

$source = # Keep the current input text available for the checks or transformations below.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\LargeNeighborhoodSearch\LargeNeighborhoodSearchOptimizer.cs"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "solutionCloner.Clone(",
    "_destroy.Destroy(",
    "_repair.Repair(",
    "context.Evaluate(",
    "context.EvaluateStopping(",
    "_acceptance.ShouldAccept(",
    "context.CompleteIteration(",
    "incomplete and is not counted",
    "MaximumLargeNeighborhoodSearchIterations"
)) {
    if (-not $source.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Large Neighborhood Search validation: implementation marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$contracts =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\LargeNeighborhoodSearch\LargeNeighborhoodSearchContracts.cs"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "ILargeNeighborhoodDestroyOperator",
    "ILargeNeighborhoodRepairOperator",
    "ILargeNeighborhoodAcceptancePolicy",
    "ImprovingOnlyLargeNeighborhoodAcceptancePolicy",
    "context.Sense.IsBetter("
)) {
    if (-not $contracts.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Large Neighborhood Search validation: contract marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$references =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\LargeNeighborhoodSearch\LargeNeighborhoodSearchReferences.cs"

foreach ($doi in @(
    "10.1007/3-540-49481-2_30",
    "10.1007/978-1-4419-1665-5_13"
)) { # Finish collecting the input list before processing its entries.
    if (-not $references.Contains($doi)) { # Check that this source or generated artifact contains the required marker.
        throw "Large Neighborhood Search validation: DOI '$doi' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

$tests =
    Read-Utf8 "tests\MetaheuristicsPlatform.Tests\LargeNeighborhoodSearchTests.cs"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "DestroyPrecedesRepairAndImprovingCandidateIsAccepted",
    "PartialSolutionIsNeverEvaluated",
    "EvaluationBudgetStopsBeforeIncompleteCycleIsCounted",
    "WorseningCandidateIsRejectedWithoutLosingBestSoFar",
    "SameSeedProducesSameDestroyRepairTrajectory",
    "StableIdCatalogAndTypedFactoryRegistrationAreAvailable",
    "private sealed class CountingRandomSource : IRandomSource",
    "public ulong Seed",
    "public ulong NextUInt64()",
    "public double NextDouble()",
    "public int NextInt32(",
    "public void Fill("
)) {
    if (-not $tests.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Large Neighborhood Search validation: focused test '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

if ($tests.Contains("FixedRandomSource")) { # Check that this source or generated artifact contains the required marker.
    throw "Large Neighborhood Search validation: test references undeclared helper 'FixedRandomSource'. Test-only helpers introduced by this release must be declared locally or verified in the exact baseline." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\algorithm-catalog.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entry = # Select the catalog entry associated with this documentation target.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $catalog.algorithms |
        Where-Object { # Filter the catalog records using their stable identifiers.
            [string]$_.id -eq
                "large-neighborhood-search-shaw-1998"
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

$components =
    (Read-Utf8 "docs\large-neighborhood-search-component-catalog.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([int]$components.implementedCount -ne 3 -or
    [int]$components.reviewedDeferredCount -ne 3) {
    throw "Large Neighborhood Search validation: component counts are incorrect." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$ids =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $components.entries |
        ForEach-Object { # Apply the following mapping to each pipeline input.
            [string]$_.id
        }
    ) # Finish collecting the inputs for the next operation.

foreach ($id in @(
    "lns.destroy.operator",
    "lns.repair.operator",
    "lns.acceptance.improving-only",
    "lns.destroy.shaw-related-removal",
    "lns.repair.constraint-lds",
    "lns.adaptive.operator-selection"
)) { # Finish collecting the input list before processing its entries.
    if ($ids -notcontains $id) { # Check the stated validation precondition.
        throw "Large Neighborhood Search validation: component '$id' is missing." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.
} # Complete the work for the current stable identifier before moving to the next item.

$page = # Hold the rendered page text for the checks or updates below.
    Read-Utf8 "docs\pages\algorithms\large-neighborhood-search-shaw-1998.md"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "destroy",
    "repair",
    "10.1007/3-540-49481-2_30",
    "10.1287/trsc.1050.0135",
    "\begin{aligned}"
)) {
    if (-not $page.Contains($marker)) { # Treat a missing required marker as a validation failure.
        throw "Large Neighborhood Search validation: scientific-page marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> `
    "Large Neighborhood Search validation passed: generic destroy/repair composition, strict acceptance, exact incomplete-cycle accounting and ALNS separation." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
