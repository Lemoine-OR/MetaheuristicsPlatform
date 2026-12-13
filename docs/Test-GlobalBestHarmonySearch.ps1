[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = # Resolve the path for the file operation that follows.
        Join-Path $Root $Relative # Resolve the child location relative to the selected base path.

    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { # Require the resolved input to exist as a file.
        throw "Global-best Harmony Search validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version][string]$version.version -lt [version]"0.57.0") { # Check the repository version against the guard used by this validator.
    throw "Global-best Harmony Search validation requires repository version 0.57.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

$requiredFiles = # Collect the required files for the next processing step.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\GlobalBestHarmonySearchOptimizer.cs",
        "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\GlobalBestHarmonySearchParameters.cs",
        "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\GlobalBestHarmonySearchState.cs",
        "tests\MetaheuristicsPlatform.Tests\GlobalBestHarmonySearchTests.cs",
        "benchmarks\MetaheuristicsPlatform.Benchmarks\GlobalBestHarmonySearchBenchmarks.cs",
        "docs\pages\algorithms\global-best-harmony-search-omran-mahdavi-2008.md"
    ) # Finish collecting the inputs for the next operation.

foreach ($relative in $requiredFiles) { # Handle each entry in the supplied collection before moving to the next one.
    if (-not (Test-Path -LiteralPath (Join-Path $Root $relative) -PathType Leaf)) { # Check that the required path exists before accessing it.
        throw "Global-best Harmony Search validation: required file missing '$relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
} # Finish the per-entry work before advancing the enumeration.

$optimizer =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\GlobalBestHarmonySearchOptimizer.cs"

$parameters =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\GlobalBestHarmonySearchParameters.cs"

$state =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\GlobalBestHarmonySearchState.cs"

$tests =
    Read-Utf8 "tests\MetaheuristicsPlatform.Tests\GlobalBestHarmonySearchTests.cs"

$page = # Hold the rendered page text for the checks or updates below.
    Read-Utf8 "docs\pages\algorithms\global-best-harmony-search-omran-mahdavi-2008.md"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "MetaheuristicAlgorithmIds.GlobalBestHarmonySearch",
    "HarmonySearchReferences.OmranMahdavi2008",
    "GetPitchAdjustmentRate(",
    "FindBestIndex(",
    "globalBestCoordinate",
    "random.NextInt32(",
    "destination.Length",
    "harmonyMemory[bestIndex][globalBestCoordinate]",
    "searchSpace.Clamp(",
    "MaximumGlobalBestHarmonySearchImprovisations"
)) {
    if (-not $optimizer.Contains($marker) -and
        -not $parameters.Contains($marker)) {

        throw "Global-best Harmony Search validation: implementation marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

if ($parameters.Contains("Bandwidth") -or
    $optimizer.Contains("PitchAdjustmentBandwidth") -or
    $state.Contains("Bandwidth")) {

    throw "Global-best Harmony Search validation: GHS must not reintroduce a bandwidth parameter/state." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

foreach ($testMarker in @(
    "DynamicParScheduleMatchesPublishedEquation",
    "PublicParametersContainNoBandwidth",
    "OneImprovisationUsesOneEvaluationAfterHarmonyMemoryInitialization",
    "EvaluationBudgetMayStopDuringHarmonyMemoryInitialization",
    "MaximizationUsesObjectiveSenseSymmetrically",
    "SameSeedProducesSameResult",
    "FactoryCreatesThreeDistinctHarmonySearchIdentities"
)) { # Finish collecting the input list before processing its entries.
    if (-not $tests.Contains($testMarker)) { # Check that this source or generated artifact contains the required marker.
        throw "Global-best Harmony Search validation: focused test '$testMarker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\algorithm-catalog.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

foreach ($identity in @(
    "harmony-search-geem-kim-loganathan-2001",
    "improved-harmony-search-mahdavi-fesanghary-damangir-2007",
    "global-best-harmony-search-omran-mahdavi-2008",
    "self-adaptive-global-best-harmony-search-pan-suganthan-tasgetiren-liang-2010",
    "novel-global-harmony-search-zou-gao-wu-li-2010"
)) { # Finish collecting the input list before processing its entries.
    $matches =
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            $catalog.algorithms |
            Where-Object { # Filter the catalog records using their stable identifiers.
                [string]$_.id -eq $identity
            } # Finish matching the requested catalog identity.
        ) # Finish collecting the inputs for the next operation.

    if ($matches.Count -ne 1) { # Check the number of matching entries before using the result.
        throw "Global-best Harmony Search validation: identity '$identity' must occur exactly once." # Fail when the result count does not meet the contract.
    } # Continue only with the expected number of matches.
} # Finish the per-entry work before advancing the enumeration.

$ghs =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $catalog.algorithms |
        Where-Object { # Filter the catalog records using their stable identifiers.
            [string]$_.id -eq
                "global-best-harmony-search-omran-mahdavi-2008"
        } # Finish matching the requested catalog identity.
    )[0]

if ([string]$ghs.doi -ne "10.1016/j.amc.2007.09.004") { # Check the stated validation precondition.
    throw "Global-best Harmony Search validation: primary DOI mismatch." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ([string]$ghs.category -ne "other-metaheuristics") { # Check the stated validation precondition.
    throw "Global-best Harmony Search validation: documentary family mismatch." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if (-not ([string]$ghs.update).Contains("\begin{aligned}")) { # Check that this source or generated artifact contains the required marker.
    throw "Global-best Harmony Search validation: aligned mathematical update block is missing." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

if ($page.Contains('\\f') -or
    $page.Contains('\\begin') -or
    $page.Contains('\\end')) {

    throw "Global-best Harmony Search validation: doubled Doxygen/TeX command escaping detected." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "## General description", # Require an overview of the algorithm.
    "## Technical specifications", # Require the implementation's technical details as a distinct section.
    "## Complexity", # Require an account of computational cost.
    "## Applicability", # Require a section that explains where the method applies.
    "## Detailed operation", # Require a section that explains the algorithm's main steps.
    "## Parameters", # Require the method's settings to be described.
    "## API example", # Require a usage example in the checked material.
    "## Stable factory ID", # Require the stable key used for catalog lookup.
    "## Mathematical details", # Require a section for the method's mathematical formulation.
    "### Problem formulation", # Require the problem formulation that defines the method's inputs and objective.
    "### Update equations / iterations", # Require the update rules or a description of the iteration.
    "### Assumptions", # Require explicit assumptions for applying the method.
    "### Convergence conditions", # Require a section covering convergence conditions and their limits.
    "### Scientific references", # Require a section that identifies the supporting scientific sources.
    "10.1016/j.amc.2007.09.004",
    "x_i^{new}=x_k^{best}",
    "randomly selected decision-variable index",
    "no bandwidth parameter",
    "platform boundary repair"
)) {
    if (-not $page.Contains($marker)) { # Treat a missing required marker as a validation failure.
        throw "Global-best Harmony Search validation: page marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> `
    "Global-best Harmony Search validation passed: Omran-Mahdavi 2008 dynamic PAR + bandwidth-free cross-coordinate pitch preserved; SGHS remains a separate catalog identity." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
