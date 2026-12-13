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
        throw "SGHS validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") | # Compute the value assigned to the version.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version][string]$version.version -lt [version]"0.58.0") { # Check the repository version against the guard used by this validator.
    throw "SGHS validation requires repository version 0.58.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

$requiredFiles = # Collect the required files for the next processing step.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\SelfAdaptiveGlobalBestHarmonySearchOptimizer.cs", # Identify the source or generated artifact consumed by this operation.
        "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\SelfAdaptiveGlobalBestHarmonySearchParameters.cs", # Identify the source or generated artifact consumed by this operation.
        "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\SelfAdaptiveGlobalBestHarmonySearchState.cs", # Identify the source or generated artifact consumed by this operation.
        "tests\MetaheuristicsPlatform.Tests\SelfAdaptiveGlobalBestHarmonySearchTests.cs", # Identify the source or generated artifact consumed by this operation.
        "benchmarks\MetaheuristicsPlatform.Benchmarks\SelfAdaptiveGlobalBestHarmonySearchBenchmarks.cs", # Identify the source or generated artifact consumed by this operation.
        "docs\pages\algorithms\self-adaptive-global-best-harmony-search-pan-suganthan-tasgetiren-liang-2010.md" # Identify the source or generated artifact consumed by this operation.
    ) # Finish collecting the inputs for the next operation.

foreach ($relative in $requiredFiles) { # Handle each entry in the supplied collection before moving to the next one.
    if (-not (Test-Path -LiteralPath (Join-Path $Root $relative) -PathType Leaf)) { # Check that the required path exists before accessing it.
        throw "SGHS validation: required file missing '$relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
} # Finish the per-entry work before advancing the enumeration.

$optimizer = # Set the optimizer for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\SelfAdaptiveGlobalBestHarmonySearchOptimizer.cs" # Compute the value assigned to the optimizer.

$parameters = # Set the parameters for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\SelfAdaptiveGlobalBestHarmonySearchParameters.cs" # Compute the value assigned to the parameters.

$tests = # Set the tests for the operations that follow.
    Read-Utf8 "tests\MetaheuristicsPlatform.Tests\SelfAdaptiveGlobalBestHarmonySearchTests.cs" # Compute the value assigned to the tests.

$page = # Hold the rendered page text for the checks or updates below.
    Read-Utf8 "docs\pages\algorithms\self-adaptive-global-best-harmony-search-pan-suganthan-tasgetiren-liang-2010.md" # Compute the value assigned to the page.

$references = # Set the references for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\HarmonySearchReferences.cs" # Compute the value assigned to the references.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "MetaheuristicAlgorithmIds.SelfAdaptiveGlobalBestHarmonySearch", # Keep this text entry in the order expected by its consumer.
    "HarmonySearchReferences.PanSuganthanTasgetirenLiang2010", # Keep this text entry in the order expected by its consumer.
    "SampleTruncatedNormal(", # Keep this text entry in the order expected by its consumer.
    "HarmonyMemoryConsiderationRateStandardDeviation", # Keep this text entry in the order expected by its consumer.
    "PitchAdjustmentRateStandardDeviation", # Keep this text entry in the order expected by its consumer.
    "successfulHmcr.Add(", # Keep this text entry in the order expected by its consumer.
    "successfulPar.Add(", # Keep this text entry in the order expected by its consumer.
    "learningPeriodPosition ==", # Keep this text entry in the order expected by its consumer.
    "Average(", # Keep this text entry in the order expected by its consumer.
    "GetPitchAdjustmentBandwidth(", # Keep this text entry in the order expected by its consumer.
    "harmonyMemory[bestIndex][coordinate]", # Keep this text entry in the order expected by its consumer.
    "searchSpace.Clamp(", # Keep this text entry in the order expected by its consumer.
    "MaximumSelfAdaptiveGlobalBestHarmonySearchImprovisations" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $optimizer.Contains($marker) -and # Check the presence of the expected marker in the selected input.
        -not $parameters.Contains($marker)) { # Require this condition in addition to the preceding check.
        throw "SGHS validation: implementation marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

if ($optimizer.Contains("globalBestCoordinate") -or # Check the presence of the expected marker in the selected input.
    $optimizer.Contains("harmonyMemory[bestIndex][globalBestCoordinate]")) { # Look for the expected text or key in the selected input.
    throw "SGHS validation: GHS random cross-coordinate best assignment must not survive in SGHS." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

if ($optimizer.IndexOf("value +=") -lt 0 -or # Apply the following work only when this condition is satisfied.
    $optimizer.IndexOf("harmonyMemory[bestIndex][coordinate]") -lt 0 -or # Locate the marker used to anchor the next operation.
    $optimizer.IndexOf("value +=") -gt # Locate the marker used to anchor the next operation.
        $optimizer.IndexOf("harmonyMemory[bestIndex][coordinate]")) { # Locate the marker used to anchor the next operation.
    throw "SGHS validation: memory perturbation must precede the corresponding-coordinate best overwrite." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

foreach ($constantMarker in @( # Gather the selected values as an array, even when there are zero or one results.
    "HarmonyMemoryConsiderationRateMinimum = 0.9", # Keep this text entry in the order expected by its consumer.
    "HarmonyMemoryConsiderationRateMaximum = 1.0", # Keep this text entry in the order expected by its consumer.
    "PitchAdjustmentRateMinimum = 0.0", # Keep this text entry in the order expected by its consumer.
    "PitchAdjustmentRateMaximum = 1.0", # Keep this text entry in the order expected by its consumer.
    "HarmonyMemoryConsiderationRateStandardDeviation = 0.01", # Keep this text entry in the order expected by its consumer.
    "PitchAdjustmentRateStandardDeviation = 0.05", # Keep this text entry in the order expected by its consumer.
    "InitialMeanHarmonyMemoryConsiderationRate { get; init; } = 0.98", # Keep this text entry in the order expected by its consumer.
    "InitialMeanPitchAdjustmentRate { get; init; } = 0.9", # Keep this text entry in the order expected by its consumer.
    "LearningPeriod { get; init; } = 100", # Keep this text entry in the order expected by its consumer.
    "MinimumPitchAdjustmentBandwidth { get; init; } = 0.0005", # Keep this text entry in the order expected by its consumer.
    "MaximumPitchAdjustmentBandwidthFractionOfRange { get; init; } = 0.1" # Keep this text entry in the order expected by its consumer.
)) { # Finish collecting the input list before processing its entries.
    if (-not $parameters.Contains($constantMarker)) { # Check that this source or generated artifact contains the required marker.
        throw "SGHS validation: canonical setting marker '$constantMarker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

foreach ($testMarker in @( # Gather the selected values as an array, even when there are zero or one results.
    "DefaultsMatchPublishedSghsLearningSettings", # Keep this text entry in the order expected by its consumer.
    "BandwidthScheduleMatchesPublishedPiecewiseRule", # Keep this text entry in the order expected by its consumer.
    "SampledRatesRemainInsidePublishedRanges", # Keep this text entry in the order expected by its consumer.
    "EmptySuccessfulLearningPeriodPreservesMeans", # Keep this text entry in the order expected by its consumer.
    "OptimizationCallbackEvents Events", # Keep this text entry in the order expected by its consumer.
    "OptimizationCallbackEvents.IterationCompleted", # Keep this text entry in the order expected by its consumer.
    "OneImprovisationUsesOneEvaluationAfterHarmonyMemoryInitialization", # Keep this text entry in the order expected by its consumer.
    "EvaluationBudgetMayStopDuringHarmonyMemoryInitialization", # Keep this text entry in the order expected by its consumer.
    "SameSeedProducesSameResult", # Keep this text entry in the order expected by its consumer.
    "FactoryCreatesFourDistinctHarmonySearchIdentities" # Keep this text entry in the order expected by its consumer.
)) { # Finish collecting the input list before processing its entries.
    if (-not $tests.Contains($testMarker)) { # Check that this source or generated artifact contains the required marker.
        throw "SGHS validation: focused test '$testMarker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

if ($tests.Contains("OptimizationCallbackEvents.All") -or # Check the presence of the expected marker in the selected input.
    -not $tests.Contains( # Allow this alternative to satisfy the check.
        "OptimizationCallbackEvents.IterationCompleted")) { # Pass this argument to Contains as part of the current transformation.

    throw ( # Report the missing marker so the affected input can be identified.
        "SGHS validation: state-capture callback must subscribe only to " + # Append this part to the expression assembled on the following line.
        "IterationCompleted so the final Completed lifecycle event cannot " + # Add this contribution to the accumulated value or output.
        "duplicate the same algorithm state.") # Add this contribution to the accumulated value or output.
} # Continue only after the expected content has been found.

if (-not $references.Contains("10.1016/j.amc.2010.01.088")) { # Check that this source or generated artifact contains the required marker.
    throw "SGHS validation: Pan-Suganthan-Tasgetiren-Liang DOI is missing from source provenance." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\algorithm-catalog.json") | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

foreach ($identity in @( # Gather the selected values as an array, even when there are zero or one results.
    "harmony-search-geem-kim-loganathan-2001", # Keep this text entry in the order expected by its consumer.
    "improved-harmony-search-mahdavi-fesanghary-damangir-2007", # Keep this text entry in the order expected by its consumer.
    "global-best-harmony-search-omran-mahdavi-2008", # Keep this text entry in the order expected by its consumer.
    "self-adaptive-global-best-harmony-search-pan-suganthan-tasgetiren-liang-2010", # Keep this text entry in the order expected by its consumer.
    "novel-global-harmony-search-zou-gao-wu-li-2010" # Keep this text entry in the order expected by its consumer.
)) { # Finish collecting the input list before processing its entries.
    $matches = # Set the matches for the operations that follow.
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            $catalog.algorithms | # Pass the selected output into the pipeline ending in Where-Object.
            Where-Object { # Filter the catalog records using their stable identifiers.
                [string]$_.id -eq $identity # Declare the identity input and its type.
            } # Finish matching the requested catalog identity.
        ) # Finish collecting the inputs for the next operation.

    if ($matches.Count -ne 1) { # Check the number of matching entries before using the result.
        throw "SGHS validation: identity '$identity' must occur exactly once." # Fail when the result count does not meet the contract.
    } # Continue only with the expected number of matches.
} # Finish the per-entry work before advancing the enumeration.

$sghs = # Set the sghs for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $catalog.algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Filter the catalog records using their stable identifiers.
            [string]$_.id -eq # Compare the selected value with the required value using case-insensitive equality.
                "self-adaptive-global-best-harmony-search-pan-suganthan-tasgetiren-liang-2010" # Use this comparison value for the selection.
        } # Finish matching the requested catalog identity.
    )[0] # Complete the type, attribute, or index expression used here.

if ([string]$sghs.doi -ne "10.1016/j.amc.2010.01.088") { # Check the stated validation precondition.
    throw "SGHS validation: primary DOI mismatch." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ([string]$sghs.category -ne "other-metaheuristics") { # Check the stated validation precondition.
    throw "SGHS validation: documentary family mismatch." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if (-not ([string]$sghs.update).Contains("\begin{aligned}")) { # Check that this source or generated artifact contains the required marker.
    throw "SGHS validation: aligned mathematical update block is missing." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

if ($page.Contains('\\f') -or # Check the presence of the expected marker in the selected input.
    $page.Contains('\\begin') -or # Look for the expected text or key in the selected input.
    $page.Contains('\\end')) { # Look for the expected text or key in the selected input.
    throw "SGHS validation: doubled Doxygen/TeX command escaping detected." # Report the missing marker so the affected input can be identified.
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
    "10.1016/j.amc.2010.01.088", # Provide the recorded publication DOI for the current documentation entry.
    "HMCR_t", # Keep this text entry in the order expected by its consumer.
    "PAR_t", # Keep this text entry in the order expected by its consumer.
    "BW_i(t)", # Keep this text entry in the order expected by its consumer.
    "x_i^{new}=x_i^{best}", # Keep this text entry in the order expected by its consumer.
    "successful improvisations", # Keep this text entry in the order expected by its consumer.
    "rejection sampling", # Keep this text entry in the order expected by its consumer.
    "defensive completion" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $page.Contains($marker)) { # Treat a missing required marker as a validation failure.
        throw "SGHS validation: page marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> `
    "SGHS validation passed: Pan-Suganthan-Tasgetiren-Liang 2010 adaptive HMCR/PAR learning, piecewise BW and corresponding-coordinate global-best pitch executable." <# Supply this input to Write-Host before the downstream operation. #> `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
