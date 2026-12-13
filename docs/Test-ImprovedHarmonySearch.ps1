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
        throw "Improved Harmony Search validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") | # Compute the value assigned to the version.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version][string]$version.version -lt [version]"0.56.0") { # Check the repository version against the guard used by this validator.
    throw "Improved Harmony Search validation requires repository version 0.56.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

$requiredFiles = # Collect the required files for the next processing step.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\ImprovedHarmonySearchOptimizer.cs", # Identify the source or generated artifact consumed by this operation.
        "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\ImprovedHarmonySearchParameters.cs", # Identify the source or generated artifact consumed by this operation.
        "tests\MetaheuristicsPlatform.Tests\ImprovedHarmonySearchTests.cs", # Identify the source or generated artifact consumed by this operation.
        "benchmarks\MetaheuristicsPlatform.Benchmarks\ImprovedHarmonySearchBenchmarks.cs", # Identify the source or generated artifact consumed by this operation.
        "docs\pages\algorithms\improved-harmony-search-mahdavi-fesanghary-damangir-2007.md" # Identify the source or generated artifact consumed by this operation.
    ) # Finish collecting the inputs for the next operation.

foreach ($relative in $requiredFiles) { # Handle each entry in the supplied collection before moving to the next one.
    if (-not (Test-Path -LiteralPath (Join-Path $Root $relative) -PathType Leaf)) { # Check that the required path exists before accessing it.
        throw "Improved Harmony Search validation: required file missing '$relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
} # Finish the per-entry work before advancing the enumeration.

$optimizer = # Set the optimizer for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\ImprovedHarmonySearchOptimizer.cs" # Compute the value assigned to the optimizer.

$parameters = # Set the parameters for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\ImprovedHarmonySearchParameters.cs" # Compute the value assigned to the parameters.

$tests = # Set the tests for the operations that follow.
    Read-Utf8 "tests\MetaheuristicsPlatform.Tests\ImprovedHarmonySearchTests.cs" # Compute the value assigned to the tests.

$page = # Hold the rendered page text for the checks or updates below.
    Read-Utf8 "docs\pages\algorithms\improved-harmony-search-mahdavi-fesanghary-damangir-2007.md" # Compute the value assigned to the page.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "MetaheuristicAlgorithmIds.ImprovedHarmonySearch", # Keep this text entry in the order expected by its consumer.
    "HarmonySearchReferences.MahdaviFesangharyDamangir2007", # Keep this text entry in the order expected by its consumer.
    "MinimumPitchAdjustmentRate", # Keep this text entry in the order expected by its consumer.
    "MaximumPitchAdjustmentRate", # Keep this text entry in the order expected by its consumer.
    "MinimumPitchAdjustmentBandwidth", # Keep this text entry in the order expected by its consumer.
    "MaximumPitchAdjustmentBandwidth", # Keep this text entry in the order expected by its consumer.
    "GetPitchAdjustmentRate(", # Keep this text entry in the order expected by its consumer.
    "GetPitchAdjustmentBandwidth(", # Keep this text entry in the order expected by its consumer.
    "MaximumImprovedHarmonySearchImprovisations", # Keep this text entry in the order expected by its consumer.
    "FindWorstIndex(" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $optimizer.Contains($marker) -and # Check the presence of the expected marker in the selected input.
        -not $parameters.Contains($marker)) { # Require this condition in addition to the preceding check.

        throw "Improved Harmony Search validation: implementation marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

foreach ($formulaMarker in @( # Gather the selected values as an array, even when there are zero or one results.
    "MinimumPitchAdjustmentRate +", # Keep this text entry in the order expected by its consumer.
    "MaximumPitchAdjustmentRate -", # Keep this text entry in the order expected by its consumer.
    "Math.Exp(", # Keep this text entry in the order expected by its consumer.
    "Math.Log(", # Keep this text entry in the order expected by its consumer.
    "MinimumPitchAdjustmentBandwidth /", # Keep this text entry in the order expected by its consumer.
    "MaximumPitchAdjustmentBandwidth" # Keep this text entry in the order expected by its consumer.
)) { # Finish collecting the input list before processing its entries.
    if (-not $parameters.Contains($formulaMarker)) { # Check that this source or generated artifact contains the required marker.
        throw "Improved Harmony Search validation: schedule marker '$formulaMarker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

foreach ($testMarker in @( # Gather the selected values as an array, even when there are zero or one results.
    "DynamicSchedulesMatchPublishedEquations", # Keep this text entry in the order expected by its consumer.
    "OneImprovisationUsesOneEvaluationAfterHarmonyMemoryInitialization", # Keep this text entry in the order expected by its consumer.
    "EvaluationBudgetMayStopDuringHarmonyMemoryInitialization", # Keep this text entry in the order expected by its consumer.
    "MaximizationUsesObjectiveSenseSymmetrically", # Keep this text entry in the order expected by its consumer.
    "SameSeedProducesSameResult", # Keep this text entry in the order expected by its consumer.
    "FactoryCreatesImprovedHarmonySearchAndCanonicalHsRemainsDistinct" # Keep this text entry in the order expected by its consumer.
)) { # Finish collecting the input list before processing its entries.
    if (-not $tests.Contains($testMarker)) { # Check that this source or generated artifact contains the required marker.
        throw "Improved Harmony Search validation: focused test '$testMarker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\algorithm-catalog.json") | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$ihs = # Set the ihs for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $catalog.algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Filter the catalog records using their stable identifiers.
            [string]$_.id -eq # Compare the selected value with the required value using case-insensitive equality.
                "improved-harmony-search-mahdavi-fesanghary-damangir-2007" # Use this comparison value for the selection.
        } # Finish matching the requested catalog identity.
    ) # Finish collecting the inputs for the next operation.

if ($ihs.Count -ne 1) { # Check the number of matching entries before using the result.
    throw "Improved Harmony Search validation: public catalog identity must occur exactly once." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if ([string]$ihs[0].doi -ne "10.1016/j.amc.2006.11.033") { # Check the stated validation precondition.
    throw "Improved Harmony Search validation: primary DOI mismatch." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ([string]$ihs[0].category -ne "other-metaheuristics") { # Check the stated validation precondition.
    throw "Improved Harmony Search validation: documentary family mismatch." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if (-not ([string]$ihs[0].update).Contains("\begin{aligned}")) { # Check that this source or generated artifact contains the required marker.
    throw "Improved Harmony Search validation: aligned mathematical update block is missing." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$canonical = # Set the canonical for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $catalog.algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Filter the catalog records using their stable identifiers.
            [string]$_.id -eq # Compare the selected value with the required value using case-insensitive equality.
                "harmony-search-geem-kim-loganathan-2001" # Use this comparison value for the selection.
        } # Finish matching the requested catalog identity.
    ) # Finish collecting the inputs for the next operation.

if ($canonical.Count -ne 1) { # Check the number of matching entries before using the result.
    throw "Improved Harmony Search validation: canonical 2001 HS identity must remain exactly once." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

$ghs = # Set the ghs for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $catalog.algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Filter the catalog records using their stable identifiers.
            [string]$_.id -eq # Compare the selected value with the required value using case-insensitive equality.
                "global-best-harmony-search-omran-mahdavi-2008" # Use this comparison value for the selection.
        } # Finish matching the requested catalog identity.
    ) # Finish collecting the inputs for the next operation.

if ($ghs.Count -ne 1) { # Check the number of matching entries before using the result.
    throw "Improved Harmony Search validation: GHS must remain a separate public identity." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if ($optimizer.Contains("GlobalBest") -or # Check the presence of the expected marker in the selected input.
    $parameters.Contains("GlobalBest")) { # Look for the expected text or key in the selected input.
    throw "Improved Harmony Search validation: IHS must not absorb GHS global-best mechanics." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

if ($page.Contains('\\f') -or # Check the presence of the expected marker in the selected input.
    $page.Contains('\\begin') -or # Look for the expected text or key in the selected input.
    $page.Contains('\\end')) { # Look for the expected text or key in the selected input.

    throw "Improved Harmony Search validation: doubled Doxygen/TeX command escaping detected." # Report the missing marker so the affected input can be identified.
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
    "10.1016/j.amc.2006.11.033", # Provide the recorded publication DOI for the current documentation entry.
    "PAR_{\min}", # Keep this text entry in the order expected by its consumer.
    "PAR_{\max}", # Keep this text entry in the order expected by its consumer.
    "bw_{\min}", # Keep this text entry in the order expected by its consumer.
    "bw_{\max}", # Keep this text entry in the order expected by its consumer.
    "fixed HMCR", # Keep this text entry in the order expected by its consumer.
    "GHS is a separate public identity since v0.57.0" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $page.Contains($marker)) { # Treat a missing required marker as a validation failure.
        throw "Improved Harmony Search validation: page marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> `
    "Improved Harmony Search validation passed: Mahdavi-Fesanghary-Damangir 2007 PAR/bw schedules executable; HS and GHS remain separate identities." <# Supply this input to Write-Host before the downstream operation. #> `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
