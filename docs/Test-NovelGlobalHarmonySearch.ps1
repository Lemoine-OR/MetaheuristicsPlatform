[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path =
        Join-Path $Root $Relative

    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { # Require the resolved input to exist as a file.
        throw "NGHS validation: missing '$Relative'."
    }

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version][string]$version.version -lt [version]"0.59.0") {
    throw "NGHS validation requires repository version 0.59.0 or later."
}

$requiredFiles =
    @(
        "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\NovelGlobalHarmonySearchOptimizer.cs",
        "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\NovelGlobalHarmonySearchParameters.cs",
        "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\NovelGlobalHarmonySearchState.cs",
        "tests\MetaheuristicsPlatform.Tests\NovelGlobalHarmonySearchTests.cs",
        "benchmarks\MetaheuristicsPlatform.Benchmarks\NovelGlobalHarmonySearchBenchmarks.cs",
        "docs\pages\algorithms\novel-global-harmony-search-zou-gao-wu-li-2010.md"
    )

foreach ($relative in $requiredFiles) {
    if (-not (Test-Path -LiteralPath (Join-Path $Root $relative) -PathType Leaf)) {
        throw "NGHS validation: required file missing '$relative'."
    }
}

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
    if (-not $optimizer.Contains($marker)) {
        throw "NGHS validation: implementation marker '$marker' is missing."
    }
} # Finish checking this marker before advancing the required list.

if ($parameters.Contains("HarmonyMemoryConsiderationRate") -or
    $parameters.Contains("PitchAdjustmentRate") -or
    $parameters.Contains("Bandwidth")) {

    throw "NGHS validation: HMCR, PAR and BW must not reappear in canonical NGHS parameters."
}

foreach ($parameterMarker in @(
    "HarmonyMemorySize { get; init; } = 5",
    "MutationProbability { get; init; } = 0.005"
)) {
    if (-not $parameters.Contains($parameterMarker)) {
        throw "NGHS validation: canonical parameter marker '$parameterMarker' is missing."
    }
}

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
)) {
    if (-not $tests.Contains($testMarker)) {
        throw "NGHS validation: focused test '$testMarker' is missing."
    }
}

if (-not $references.Contains("10.1016/j.cie.2009.11.003") -or
    -not $references.Contains("10.1016/j.neucom.2010.07.010")) {

    throw "NGHS validation: original and supporting 2010 provenance are incomplete."
}

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\algorithm-catalog.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

foreach ($identity in @(
    "harmony-search-geem-kim-loganathan-2001",
    "improved-harmony-search-mahdavi-fesanghary-damangir-2007",
    "global-best-harmony-search-omran-mahdavi-2008",
    "self-adaptive-global-best-harmony-search-pan-suganthan-tasgetiren-liang-2010",
    "novel-global-harmony-search-zou-gao-wu-li-2010"
)) {
    $matches =
        @(
            $catalog.algorithms |
            Where-Object {
                [string]$_.id -eq $identity
            }
        )

    if ($matches.Count -ne 1) {
        throw "NGHS validation: identity '$identity' must occur exactly once."
    }
}

$nghs =
    @(
        $catalog.algorithms |
        Where-Object {
            [string]$_.id -eq
                "novel-global-harmony-search-zou-gao-wu-li-2010"
        }
    )[0]

if ([string]$nghs.doi -ne "10.1016/j.cie.2009.11.003") {
    throw "NGHS validation: primary DOI mismatch."
}

if ([string]$nghs.category -ne "other-metaheuristics") {
    throw "NGHS validation: documentary family mismatch."
}

if (-not ([string]$nghs.update).Contains("\begin{aligned}")) {
    throw "NGHS validation: aligned mathematical update block is missing."
}

if ($page.Contains('\\f') -or
    $page.Contains('\\begin') -or
    $page.Contains('\\end')) {

    throw "NGHS validation: doubled Doxygen/TeX command escaping detected."
}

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
        throw "NGHS validation: page marker '$marker' is missing."
    }
} # Finish checking this marker before advancing the required list.

Write-Host `
    "NGHS validation passed: Zou-Gao-Wu-Li 2010 bounded reflected-best position update, low-probability mutation and unconditional worst-harmony replacement executable." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
