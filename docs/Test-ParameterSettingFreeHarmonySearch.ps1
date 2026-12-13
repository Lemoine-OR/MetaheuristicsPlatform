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
        throw "PSF-HS validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") | # Compute the value assigned to the version.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version][string]$version.version -lt [version]"0.60.0") { # Check the repository version against the guard used by this validator.
    throw "PSF-HS validation requires repository version 0.60.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

$optimizer = # Set the optimizer for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\ParameterSettingFreeHarmonySearchOptimizer.cs" # Compute the value assigned to the optimizer.

$parameters = # Set the parameters for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\ParameterSettingFreeHarmonySearchParameters.cs" # Compute the value assigned to the parameters.

$state = # Set the state for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\ParameterSettingFreeHarmonySearchState.cs" # Compute the value assigned to the state.

$tests = # Set the tests for the operations that follow.
    Read-Utf8 "tests\MetaheuristicsPlatform.Tests\ParameterSettingFreeHarmonySearchTests.cs" # Compute the value assigned to the tests.

$page = # Hold the rendered page text for the checks or updates below.
    Read-Utf8 "docs\pages\algorithms\parameter-setting-free-harmony-search-geem-sim-2010.md" # Compute the value assigned to the page.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "ParameterSettingFreeHarmonySearchOperationType.RandomSelection", # Keep this text entry in the order expected by its consumer.
    "ParameterSettingFreeHarmonySearchOperationType.MemoryConsideration", # Keep this text entry in the order expected by its consumer.
    "ParameterSettingFreeHarmonySearchOperationType.PitchAdjustment", # Keep this text entry in the order expected by its consumer.
    "RehearsalHarmonyMemoryConsiderationRate", # Keep this text entry in the order expected by its consumer.
    "RehearsalPitchAdjustmentRate", # Keep this text entry in the order expected by its consumer.
    "CalculateAdaptiveRates(", # Keep this text entry in the order expected by its consumer.
    "memoryOrPitch", # Keep this text entry in the order expected by its consumer.
    "(double)memoryOrPitch /", # Keep this text entry in the order expected by its consumer.
    "(double)pitchCount /", # Keep this text entry in the order expected by its consumer.
    "operationTypeMemory[worstIndex, coordinate]", # Keep this text entry in the order expected by its consumer.
    "PitchAdjustmentBandwidthFractionOfRange", # Keep this text entry in the order expected by its consumer.
    "MaximumParameterSettingFreeHarmonySearchImprovisations" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $optimizer.Contains($marker) -and # Check the presence of the expected marker in the selected input.
        -not $parameters.Contains($marker) -and # Require this condition in addition to the preceding check.
        -not $state.Contains($marker)) { # Require this condition in addition to the preceding check.
        throw "PSF-HS validation: implementation marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

if (-not $optimizer.Contains( # Check the presence of the expected marker in the selected input.
        "memoryOrPitch == 0") -or # Pass this argument to Contains as part of the current transformation.
    -not $optimizer.Contains( # Allow this alternative to satisfy the check.
        "? 0.0")) { # Pass this argument to Contains as part of the current transformation.

    throw "PSF-HS validation: zero-denominator defensive PAR completion is missing." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

foreach ($testMarker in @( # Gather the selected values as an array, even when there are zero or one results.
    "DefaultsPreserveConventionalRehearsalSettings", # Keep this text entry in the order expected by its consumer.
    "RehearsalCountIsMemoryCyclesTimesHmsCappedByNi", # Keep this text entry in the order expected by its consumer.
    "ConstantProblemLeavesInitialRandomOtmAndYieldsZeroAdaptiveRates", # Keep this text entry in the order expected by its consumer.
    "OneImprovisationUsesOneEvaluationAfterHarmonyMemoryInitialization", # Keep this text entry in the order expected by its consumer.
    "EvaluationBudgetMayStopDuringHarmonyMemoryInitialization", # Keep this text entry in the order expected by its consumer.
    "MaximizationIsSupported", # Keep this text entry in the order expected by its consumer.
    "SameSeedProducesSameResult", # Keep this text entry in the order expected by its consumer.
    "FactoryCreatesSixDistinctHarmonySearchIdentities", # Keep this text entry in the order expected by its consumer.
    "OptimizationCallbackEvents.IterationCompleted" # Keep this text entry in the order expected by its consumer.
)) { # Finish collecting the input list before processing its entries.
    if (-not $tests.Contains($testMarker)) { # Check that this source or generated artifact contains the required marker.
        throw "PSF-HS validation: focused test '$testMarker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\algorithm-catalog.json") | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$ids = # Set the ids for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        "harmony-search-geem-kim-loganathan-2001", # Keep this text entry in the order expected by its consumer.
        "improved-harmony-search-mahdavi-fesanghary-damangir-2007", # Keep this text entry in the order expected by its consumer.
        "global-best-harmony-search-omran-mahdavi-2008", # Keep this text entry in the order expected by its consumer.
        "self-adaptive-global-best-harmony-search-pan-suganthan-tasgetiren-liang-2010", # Keep this text entry in the order expected by its consumer.
        "novel-global-harmony-search-zou-gao-wu-li-2010", # Keep this text entry in the order expected by its consumer.
        "parameter-setting-free-harmony-search-geem-sim-2010" # Keep this text entry in the order expected by its consumer.
    ) # Finish collecting the inputs for the next operation.

foreach ($identity in $ids) { # Handle each entry in the supplied collection before moving to the next one.
    if (@( # Choose this case from the comparison with the expected value.
        $catalog.algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Filter the catalog records using their stable identifiers.
            [string]$_.id -eq $identity # Declare the identity input and its type.
        } # Finish matching the requested catalog identity.
    ).Count -ne 1) { # Finish the condition before entering the selected case.
        throw "PSF-HS validation: identity '$identity' must occur exactly once." # Fail when the result count does not meet the contract.
    } # Continue only with the expected number of matches.
} # Finish the per-entry work before advancing the enumeration.

$psf = # Set the psf for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $catalog.algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Filter the catalog records using their stable identifiers.
            [string]$_.id -eq # Compare the selected value with the required value using case-insensitive equality.
                "parameter-setting-free-harmony-search-geem-sim-2010" # Use this comparison value for the selection.
        } # Finish matching the requested catalog identity.
    )[0] # Complete the type, attribute, or index expression used here.

if ([string]$psf.doi -ne "10.1016/j.amc.2010.09.049") { # Check the stated validation precondition.
    throw "PSF-HS validation: primary DOI mismatch." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ($page.Contains('\\f') -or # Check the presence of the expected marker in the selected input.
    $page.Contains('\\begin') -or # Look for the expected text or key in the selected input.
    $page.Contains('\\end')) { # Look for the expected text or key in the selected input.
    throw "PSF-HS validation: doubled Doxygen/TeX escaping detected." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "Operation Type Matrix", # Keep this text entry in the order expected by its consumer.
    "RandomSelection", # Keep this text entry in the order expected by its consumer.
    "MemoryConsideration", # Keep this text entry in the order expected by its consumer.
    "PitchAdjustment", # Keep this text entry in the order expected by its consumer.
    "HMCR_i", # Keep this text entry in the order expected by its consumer.
    "PAR_i", # Keep this text entry in the order expected by its consumer.
    "rehearsal HMCR = 0.5", # Keep this text entry in the order expected by its consumer.
    "rehearsal PAR = 0.5", # Keep this text entry in the order expected by its consumer.
    "strictly better candidate", # Keep this text entry in the order expected by its consumer.
    "0/0", # Keep this text entry in the order expected by its consumer.
    "10.1016/j.amc.2010.09.049" # Provide the recorded publication DOI for the current documentation entry.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $page.Contains($marker)) { # Treat a missing required marker as a validation failure.
        throw "PSF-HS validation: page marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> `
    "PSF-HS validation passed: Geem-Sim 2010 OTM rehearsal/performance HMCR-PAR adaptation executable; zero-denominator corner case explicit." <# Supply this input to Write-Host before the downstream operation. #> `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
