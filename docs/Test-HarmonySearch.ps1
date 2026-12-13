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
        throw "Harmony Search validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version][string]$version.version -lt [version]"0.55.0") { # Check the repository version against the guard used by this validator.
    throw "Harmony Search validation requires repository version 0.55.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

$requiredFiles = # Collect the required files for the next processing step.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\HarmonySearchOptimizer.cs",
        "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\HarmonySearchParameters.cs",
        "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\HarmonySearchState.cs",
        "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\HarmonySearchReferences.cs",
        "tests\MetaheuristicsPlatform.Tests\HarmonySearchTests.cs",
        "benchmarks\MetaheuristicsPlatform.Benchmarks\HarmonySearchBenchmarks.cs",
        "docs\pages\algorithms\harmony-search-geem-kim-loganathan-2001.md",
        "docs\pages\families\other-metaheuristics.md"
    ) # Finish collecting the inputs for the next operation.

foreach ($relative in $requiredFiles) { # Handle each entry in the supplied collection before moving to the next one.
    if (-not (Test-Path -LiteralPath (Join-Path $Root $relative) -PathType Leaf)) { # Check that the required path exists before accessing it.
        throw "Harmony Search validation: required file missing '$relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
} # Finish the per-entry work before advancing the enumeration.

$optimizer =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\HarmonySearchOptimizer.cs"

$parameters =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\HarmonySearchParameters.cs"

$references =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\HarmonySearchReferences.cs"

$tests =
    Read-Utf8 "tests\MetaheuristicsPlatform.Tests\HarmonySearchTests.cs"

$page = # Hold the rendered page text for the checks or updates below.
    Read-Utf8 "docs\pages\algorithms\harmony-search-geem-kim-loganathan-2001.md"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "MetaheuristicAlgorithmIds.HarmonySearch",
    "MetaheuristicFamily.Other",
    "MetaheuristicMechanism.MemoryBased",
    "HarmonyMemoryConsiderationRate",
    "PitchAdjustmentRate",
    "PitchAdjustmentBandwidth",
    "FindWorstIndex",
    "ReplacedWorstHarmony",
    "MaximumHarmonySearchImprovisations"
)) {
    if (-not $optimizer.Contains($marker) -and
        -not $parameters.Contains($marker)) {

        throw "Harmony Search validation: implementation marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

foreach ($doi in @(
    "10.1177/003754970107600201",
    "10.1016/j.amc.2006.11.033",
    "10.1016/j.amc.2007.09.004"
)) { # Finish collecting the input list before processing its entries.
    if (-not $references.Contains($doi)) { # Check that this source or generated artifact contains the required marker.
        throw "Harmony Search validation: scientific DOI '$doi' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

if (-not $tests.Contains("SameSeedProducesSameResult") -or
    -not $tests.Contains("MaximizationUsesObjectiveSenseSymmetrically") -or
    -not $tests.Contains("EvaluationBudgetMayStopDuringHarmonyMemoryInitialization") -or
    -not $tests.Contains("FactoryCreatesHarmonySearch")) {

    throw "Harmony Search validation: focused regression tests are incomplete." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\algorithm-catalog.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$matchItems =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $catalog.algorithms |
        Where-Object { # Filter the catalog records using their stable identifiers.
            [string]$_.id -eq
            "harmony-search-geem-kim-loganathan-2001"
        } # Finish matching the requested catalog identity.
    ) # Finish collecting the inputs for the next operation.

if ($matchItems.Count -ne 1) { # Check the number of matching entries before using the result.
    throw "Harmony Search validation: canonical catalog identity must occur exactly once." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

$entry = # Select the catalog entry associated with this documentation target.
    $matchItems[0]

if ([string]$entry.doi -ne
    "10.1177/003754970107600201") {

    throw "Harmony Search validation: primary DOI mismatch." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ([string]$entry.category -ne
    "other-metaheuristics") {

    throw "Harmony Search validation: documentary family classification mismatch." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if (-not ([string]$entry.update).Contains("\begin{aligned}")) { # Check that this source or generated artifact contains the required marker.
    throw "Harmony Search validation: aligned mathematical update block is missing." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

if ($page.Contains('\\f') -or
    $page.Contains('\\begin') -or
    $page.Contains('\\end')) {

    throw ( # Report the missing marker so the affected input can be identified.
        "Harmony Search validation: scientific page contains doubled Doxygen/TeX " +
        "command escaping. PowerShell here-strings preserve backslashes literally.")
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
    "10.1177/003754970107600201",
    "10.1016/j.amc.2006.11.033",
    "10.1016/j.amc.2007.09.004",
    "absolute bandwidth",
    "separate public identity since v0.56.0",
    "separate public identity since v0.57.0"
)) {
    if (-not $page.Contains($marker)) { # Treat a missing required marker as a validation failure.
        throw "Harmony Search validation: algorithm page is missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> `
    "Harmony Search validation passed: canonical 2001 HS unchanged; IHS 2007 and GHS 2008 remain separate public identities." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.