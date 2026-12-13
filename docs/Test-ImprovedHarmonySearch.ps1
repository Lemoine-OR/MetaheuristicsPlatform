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
        throw "Improved Harmony Search validation: missing '$Relative'."
    }

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version][string]$version.version -lt [version]"0.56.0") {
    throw "Improved Harmony Search validation requires repository version 0.56.0 or later."
}

$requiredFiles =
    @(
        "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\ImprovedHarmonySearchOptimizer.cs",
        "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\ImprovedHarmonySearchParameters.cs",
        "tests\MetaheuristicsPlatform.Tests\ImprovedHarmonySearchTests.cs",
        "benchmarks\MetaheuristicsPlatform.Benchmarks\ImprovedHarmonySearchBenchmarks.cs",
        "docs\pages\algorithms\improved-harmony-search-mahdavi-fesanghary-damangir-2007.md"
    )

foreach ($relative in $requiredFiles) {
    if (-not (Test-Path -LiteralPath (Join-Path $Root $relative) -PathType Leaf)) {
        throw "Improved Harmony Search validation: required file missing '$relative'."
    }
}

$optimizer =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\ImprovedHarmonySearchOptimizer.cs"

$parameters =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\ImprovedHarmonySearchParameters.cs"

$tests =
    Read-Utf8 "tests\MetaheuristicsPlatform.Tests\ImprovedHarmonySearchTests.cs"

$page = # Hold the rendered page text for the checks or updates below.
    Read-Utf8 "docs\pages\algorithms\improved-harmony-search-mahdavi-fesanghary-damangir-2007.md"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "MetaheuristicAlgorithmIds.ImprovedHarmonySearch",
    "HarmonySearchReferences.MahdaviFesangharyDamangir2007",
    "MinimumPitchAdjustmentRate",
    "MaximumPitchAdjustmentRate",
    "MinimumPitchAdjustmentBandwidth",
    "MaximumPitchAdjustmentBandwidth",
    "GetPitchAdjustmentRate(",
    "GetPitchAdjustmentBandwidth(",
    "MaximumImprovedHarmonySearchImprovisations",
    "FindWorstIndex("
)) {
    if (-not $optimizer.Contains($marker) -and
        -not $parameters.Contains($marker)) {

        throw "Improved Harmony Search validation: implementation marker '$marker' is missing."
    }
} # Finish checking this marker before advancing the required list.

foreach ($formulaMarker in @(
    "MinimumPitchAdjustmentRate +",
    "MaximumPitchAdjustmentRate -",
    "Math.Exp(",
    "Math.Log(",
    "MinimumPitchAdjustmentBandwidth /",
    "MaximumPitchAdjustmentBandwidth"
)) {
    if (-not $parameters.Contains($formulaMarker)) {
        throw "Improved Harmony Search validation: schedule marker '$formulaMarker' is missing."
    }
}

foreach ($testMarker in @(
    "DynamicSchedulesMatchPublishedEquations",
    "OneImprovisationUsesOneEvaluationAfterHarmonyMemoryInitialization",
    "EvaluationBudgetMayStopDuringHarmonyMemoryInitialization",
    "MaximizationUsesObjectiveSenseSymmetrically",
    "SameSeedProducesSameResult",
    "FactoryCreatesImprovedHarmonySearchAndCanonicalHsRemainsDistinct"
)) {
    if (-not $tests.Contains($testMarker)) {
        throw "Improved Harmony Search validation: focused test '$testMarker' is missing."
    }
}

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\algorithm-catalog.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$ihs =
    @(
        $catalog.algorithms |
        Where-Object {
            [string]$_.id -eq
                "improved-harmony-search-mahdavi-fesanghary-damangir-2007"
        }
    )

if ($ihs.Count -ne 1) {
    throw "Improved Harmony Search validation: public catalog identity must occur exactly once."
}

if ([string]$ihs[0].doi -ne "10.1016/j.amc.2006.11.033") {
    throw "Improved Harmony Search validation: primary DOI mismatch."
}

if ([string]$ihs[0].category -ne "other-metaheuristics") {
    throw "Improved Harmony Search validation: documentary family mismatch."
}

if (-not ([string]$ihs[0].update).Contains("\begin{aligned}")) {
    throw "Improved Harmony Search validation: aligned mathematical update block is missing."
}

$canonical =
    @(
        $catalog.algorithms |
        Where-Object {
            [string]$_.id -eq
                "harmony-search-geem-kim-loganathan-2001"
        }
    )

if ($canonical.Count -ne 1) {
    throw "Improved Harmony Search validation: canonical 2001 HS identity must remain exactly once."
}

$ghs =
    @(
        $catalog.algorithms |
        Where-Object {
            [string]$_.id -eq
                "global-best-harmony-search-omran-mahdavi-2008"
        }
    )

if ($ghs.Count -ne 1) {
    throw "Improved Harmony Search validation: GHS must remain a separate public identity."
}

if ($optimizer.Contains("GlobalBest") -or
    $parameters.Contains("GlobalBest")) {
    throw "Improved Harmony Search validation: IHS must not absorb GHS global-best mechanics."
}

if ($page.Contains('\\f') -or
    $page.Contains('\\begin') -or
    $page.Contains('\\end')) {

    throw "Improved Harmony Search validation: doubled Doxygen/TeX command escaping detected."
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
    "10.1016/j.amc.2006.11.033",
    "PAR_{\min}",
    "PAR_{\max}",
    "bw_{\min}",
    "bw_{\max}",
    "fixed HMCR",
    "GHS is a separate public identity since v0.57.0"
)) {
    if (-not $page.Contains($marker)) { # Treat a missing required marker as a validation failure.
        throw "Improved Harmony Search validation: page marker '$marker' is missing."
    }
} # Finish checking this marker before advancing the required list.

Write-Host `
    "Improved Harmony Search validation passed: Mahdavi-Fesanghary-Damangir 2007 PAR/bw schedules executable; HS and GHS remain separate identities." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
