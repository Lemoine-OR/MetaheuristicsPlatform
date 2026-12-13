[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.

    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { # Require the resolved input to exist as a file.
        throw "Object APSF-HS validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

$version = (Read-Utf8 "version.json") | ConvertFrom-Json # Set the version for the operations that follow.
if ([version][string]$version.version -lt [version]"0.62.0") { # Check the repository version against the guard used by this validator.
    throw "Object APSF-HS validation requires version 0.62.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

$optimizer = # Set the optimizer for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\AdvancedParameterSettingFreeHarmonySearchObjectOptimizer.cs" # Compute the value assigned to the optimizer.

$parameters = # Set the parameters for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\HarmonySearch\AdvancedParameterSettingFreeHarmonySearchObjectParameters.cs" # Compute the value assigned to the parameters.

$tests = # Set the tests for the operations that follow.
    Read-Utf8 "tests\MetaheuristicsPlatform.Tests\AdvancedParameterSettingFreeHarmonySearchObjectTests.cs" # Compute the value assigned to the tests.

$page = # Hold the rendered page text for the checks or updates below.
    Read-Utf8 "docs\pages\algorithms\advanced-parameter-setting-free-harmony-search-object-jeong-park-geem-sim-2020.md" # Compute the value assigned to the page.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "10.0 -", # Keep this text entry in the order expected by its consumer.
    "lossMean - TargetObjective", # Keep this text entry in the order expected by its consumer.
    "lossStart -", # Keep this text entry in the order expected by its consumer.
    "5.0 / Math.Log(dimension)", # Keep this text entry in the order expected by its consumer.
    "GetPitchAdjustmentRate(", # Keep this text entry in the order expected by its consumer.
    "GetAdaptiveBandwidthFraction(", # Keep this text entry in the order expected by its consumer.
    "candidate >= 0.0001", # Keep this text entry in the order expected by its consumer.
    "previousBlockMean -", # Keep this text entry in the order expected by its consumer.
    "currentBlockMean", # Keep this text entry in the order expected by its consumer.
    "0.1;", # Keep this text entry in the order expected by its consumer.
    "problem.Sense !=", # Keep this text entry in the order expected by its consumer.
    "OptimizationSense.Minimize", # Keep this text entry in the order expected by its consumer.
    "searchSpace.Clamp(", # Keep this text entry in the order expected by its consumer.
    "AdvancedParameterSettingFreeHarmonySearchObjectTarget" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $optimizer.Contains($marker) -and # Check the presence of the expected marker in the selected input.
        -not $parameters.Contains($marker)) { # Require this condition in addition to the preceding check.
        throw "Object APSF-HS validation: implementation marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

foreach ($forbidden in @( # Gather the selected values as an array, even when there are zero or one results.
    "operationTypeMemory", # Keep this text entry in the order expected by its consumer.
    "ParameterSettingFreeHarmonySearchOperationType", # Keep this text entry in the order expected by its consumer.
    "10.0 * improvisation /" # Keep this text entry in the order expected by its consumer.
)) { # Finish collecting the input list before processing its entries.
    if ($optimizer.Contains($forbidden) -or # Check the presence of the expected marker in the selected input.
        $parameters.Contains($forbidden)) { # Look for the expected text or key in the selected input.
        throw "Object APSF-HS validation: forbidden cross-scheme marker '$forbidden' detected." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

foreach ($testMarker in @( # Gather the selected values as an array, even when there are zero or one results.
    "PublishedObjectHmcrEquationIsMatched", # Keep this text entry in the order expected by its consumer.
    "PublishedParEquationIsMatched", # Keep this text entry in the order expected by its consumer.
    "EquationNineUsesImprovementBranchAtThreshold", # Keep this text entry in the order expected by its consumer.
    "EquationNineUsesFallbackWhenImprovementIsTooSmall", # Keep this text entry in the order expected by its consumer.
    "OneDimensionUsesDocumentedRightHandLimit", # Keep this text entry in the order expected by its consumer.
    "MaximizationIsRejectedBecausePublishedEquationIsForMinimum", # Keep this text entry in the order expected by its consumer.
    "TargetCanStopDuringInitialization", # Keep this text entry in the order expected by its consumer.
    "SameSeedProducesSameResult", # Keep this text entry in the order expected by its consumer.
    "FactoryCreatesEightDistinctHarmonySearchIdentities" # Keep this text entry in the order expected by its consumer.
)) { # Finish collecting the input list before processing its entries.
    if (-not $tests.Contains($testMarker)) { # Check that this source or generated artifact contains the required marker.
        throw "Object APSF-HS validation: focused test '$testMarker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

$catalog = (Read-Utf8 "docs\algorithm-catalog.json") | ConvertFrom-Json # Set the catalog for the operations that follow.
$ids = @( # Set the ids for the operations that follow.
    "harmony-search-geem-kim-loganathan-2001", # Keep this text entry in the order expected by its consumer.
    "improved-harmony-search-mahdavi-fesanghary-damangir-2007", # Keep this text entry in the order expected by its consumer.
    "global-best-harmony-search-omran-mahdavi-2008", # Keep this text entry in the order expected by its consumer.
    "self-adaptive-global-best-harmony-search-pan-suganthan-tasgetiren-liang-2010", # Keep this text entry in the order expected by its consumer.
    "novel-global-harmony-search-zou-gao-wu-li-2010", # Keep this text entry in the order expected by its consumer.
    "parameter-setting-free-harmony-search-geem-sim-2010", # Keep this text entry in the order expected by its consumer.
    "advanced-parameter-setting-free-harmony-search-iteration-jeong-park-geem-sim-2020", # Keep this text entry in the order expected by its consumer.
    "advanced-parameter-setting-free-harmony-search-object-jeong-park-geem-sim-2020" # Keep this text entry in the order expected by its consumer.
) # Finish collecting the inputs for the next operation.

foreach ($identity in $ids) { # Handle each entry in the supplied collection before moving to the next one.
    if (@($catalog.algorithms | Where-Object { # Check the number of matching entries before using the result.
        [string]$_.id -eq $identity # Declare the identity input and its type.
    }).Count -ne 1) { # Finish the condition before entering the selected case.
        throw "Object APSF-HS validation: identity '$identity' must occur exactly once." # Fail when the result count does not meet the contract.
    } # Continue only with the expected number of matches.
} # Finish the per-entry work before advancing the enumeration.

$entry = # Select the catalog entry associated with this documentation target.
    @($catalog.algorithms | Where-Object { # Compute the value assigned to the entry.
        [string]$_.id -eq # Compare the selected value with the required value using case-insensitive equality.
            "advanced-parameter-setting-free-harmony-search-object-jeong-park-geem-sim-2020" # Use this comparison value for the selection.
    })[0] # Complete the type, attribute, or index expression used here.

if ([string]$entry.doi -ne "10.3390/app10072586") { # Check the stated validation precondition.
    throw "Object APSF-HS validation: DOI mismatch." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "Equation (7)", # Keep this text entry in the order expected by its consumer.
    "Equation (8)", # Keep this text entry in the order expected by its consumer.
    "Equation (9)", # Keep this text entry in the order expected by its consumer.
    "minimization-only", # Keep this text entry in the order expected by its consumer.
    "Loss_{mean}", # Keep this text entry in the order expected by its consumer.
    "Loss_{start}", # Keep this text entry in the order expected by its consumer.
    "Loss_{obj}", # Keep this text entry in the order expected by its consumer.
    "0.0001", # Keep this text entry in the order expected by its consumer.
    "0.1", # Keep this text entry in the order expected by its consumer.
    "specific", # Keep this text entry in the order expected by its consumer.
    "0.1% full-range", # Keep this text entry in the order expected by its consumer.
    "coordinate-wise", # Keep this text entry in the order expected by its consumer.
    "10.3390/app10072586" # Provide the recorded publication DOI for the current documentation entry.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $page.Contains($marker)) { # Treat a missing required marker as a validation failure.
        throw "Object APSF-HS validation: page marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

if ($page.Contains('\\f') -or # Check the presence of the expected marker in the selected input.
    $page.Contains('\\begin') -or # Look for the expected text or key in the selected input.
    $page.Contains('\\end')) { # Look for the expected text or key in the selected input.
    throw "Object APSF-HS validation: doubled Doxygen/TeX escaping detected." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> `
    "Object APSF-HS validation passed: Jeong-Park-Geem-Sim 2020 Equations (7),(8),(9), minimization target semantics and object-only adaptive bandwidth executable." <# Supply this input to Write-Host before the downstream operation. #> `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
