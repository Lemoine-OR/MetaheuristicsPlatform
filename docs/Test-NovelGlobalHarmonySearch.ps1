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
        throw "NGHS validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version][string]$version.version -lt [version]"0.59.0") { # Check the repository version against the guard used by this validator.
    throw "NGHS validation requires repository version 0.59.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

$requiredFiles = # Collect the required files for the next processing step.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\NovelGlobalHarmonySearchOptimizer.cs",
        "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\NovelGlobalHarmonySearchParameters.cs",
        "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\NovelGlobalHarmonySearchState.cs",
        "tests\MetaheuristicsPlatform.Tests\NovelGlobalHarmonySearchTests.cs",
        "benchmarks\MetaheuristicsPlatform.Benchmarks\NovelGlobalHarmonySearchBenchmarks.cs",
        "docs\pages\algorithms\novel-global-harmony-search-zou-gao-wu-li-2010.md"
    ) # Finish collecting the inputs for the next operation.

foreach ($relative in $requiredFiles) { # Handle each entry in the supplied collection before moving to the next one.
    if (-not (Test-Path -LiteralPath (Join-Path $Root $relative) -PathType Leaf)) { # Check that the required path exists before accessing it.
        throw "NGHS validation: required file missing '$relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
} # Finish the per-entry work before advancing the enumeration.

$optimizer =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\NovelGlobalHarmonySearchOptimizer.cs"

$parameters =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\NovelGlobalHarmonySearchParameters.cs"

$tests =
    Read-Utf8 "tests\MetaheuristicsPlatform.Tests\NovelGlobalHarmonySearchTests.cs"

$page = # Hold the rendered page text for the checks or updates below.
    Read-Utf8 "docs\pages\algorithms\novel-global-harmony-search-zou-gao-wu-li-2010.md"

$references =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\HarmonySearchReferences.cs"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "MetaheuristicAlgorithmIds.NovelGlobalHarmonySearch",
    "HarmonySearchReferences.ZouGaoWuLi2010NovelGlobal",
    "2.0 * bestHarmony[coordinate]",
    "worstHarmony[coordinate]",
    "reflectedBest > upper",
    "reflectedBest < lower",
    "worstHarmony[coordinate] +",
    "mutationProbability",
    "random.NextDouble() <=",
    "improvisedHarmony.AsSpan().CopyTo(",
    "UnconditionallyReplacedWorstHarmony: true",
    "MaximumNovelGlobalHarmonySearchImprovisations"
)) {
    if (-not $optimizer.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "NGHS validation: implementation marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

if ($parameters.Contains("HarmonyMemoryConsiderationRate") -or
    $parameters.Contains("PitchAdjustmentRate") -or
    $parameters.Contains("Bandwidth")) {

    throw "NGHS validation: HMCR, PAR and BW must not reappear in canonical NGHS parameters." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

foreach ($parameterMarker in @(
    "HarmonyMemorySize { get; init; } = 5",
    "MutationProbability { get; init; } = 0.005"
)) { # Finish collecting the input list before processing its entries.
    if (-not $parameters.Contains($parameterMarker)) { # Check that this source or generated artifact contains the required marker.
        throw "NGHS validation: canonical parameter marker '$parameterMarker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

foreach ($testMarker in @(
    "DefaultsMatchCanonicalContinuousNghsSettings",
    "PublicParametersExcludeHmcrParAndBandwidth",
    "ReplacementIsUnconditionalEvenWithoutStrictImprovement",
    "MutationProbabilityOneMutatesEveryCoordinate",
    "OneImprovisationUsesOneEvaluationAfterHarmonyMemoryInitialization",
    "EvaluationBudgetMayStopDuringHarmonyMemoryInitialization",
    "MaximizationIsSupported",
    "SameSeedProducesSameResult",
    "FactoryCreatesFiveDistinctHarmonySearchIdentities",
    "OptimizationCallbackEvents.IterationCompleted"
)) { # Finish collecting the input list before processing its entries.
    if (-not $tests.Contains($testMarker)) { # Check that this source or generated artifact contains the required marker.
        throw "NGHS validation: focused test '$testMarker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

if (-not $references.Contains("10.1016/j.cie.2009.11.003") -or
    -not $references.Contains("10.1016/j.neucom.2010.07.010")) {

    throw "NGHS validation: original and supporting 2010 provenance are incomplete." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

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
        throw "NGHS validation: identity '$identity' must occur exactly once." # Fail when the result count does not meet the contract.
    } # Continue only with the expected number of matches.
} # Finish the per-entry work before advancing the enumeration.

$nghs =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $catalog.algorithms |
        Where-Object { # Filter the catalog records using their stable identifiers.
            [string]$_.id -eq
                "novel-global-harmony-search-zou-gao-wu-li-2010"
        } # Finish matching the requested catalog identity.
    )[0]

if ([string]$nghs.doi -ne "10.1016/j.cie.2009.11.003") { # Check the stated validation precondition.
    throw "NGHS validation: primary DOI mismatch." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ([string]$nghs.category -ne "other-metaheuristics") { # Check the stated validation precondition.
    throw "NGHS validation: documentary family mismatch." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if (-not ([string]$nghs.update).Contains("\begin{aligned}")) { # Check that this source or generated artifact contains the required marker.
    throw "NGHS validation: aligned mathematical update block is missing." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

if ($page.Contains('\\f') -or
    $page.Contains('\\begin') -or
    $page.Contains('\\end')) {

    throw "NGHS validation: doubled Doxygen/TeX command escaping detected." # Report the missing marker so the affected input can be identified.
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
    "10.1016/j.cie.2009.11.003",
    "10.1016/j.neucom.2010.07.010",
    "unconditionally",
    "no HMCR, PAR or BW",
    "2x_i^{best}-x_i^{worst}"
)) {
    if (-not $page.Contains($marker)) { # Treat a missing required marker as a validation failure.
        throw "NGHS validation: page marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> `
    "NGHS validation passed: Zou-Gao-Wu-Li 2010 bounded reflected-best position update, low-probability mutation and unconditional worst-harmony replacement executable." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
