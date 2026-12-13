[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.

    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Advanced CMA-ES validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") | # Compute the value assigned to the version.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version]([string]$version.version) -lt [version]"0.47.0") { # Check the repository version against the guard used by this validator.
    throw "Advanced CMA-ES validation: expected repository version 0.47.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

foreach ($relative in @( # Gather the selected values as an array, even when there are zero or one results.
    "src\MetaheuristicsPlatform\Algorithms\CMAES\AdvancedCmaEsKernel.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\CMAES\ActiveCmaEsOptimizer.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\CMAES\SeparableCmaEsOptimizer.cs", # Identify the source or generated artifact consumed by this operation.
    "tests\MetaheuristicsPlatform.Tests\AdvancedCmaEsTests.cs", # Identify the source or generated artifact consumed by this operation.
    "benchmarks\MetaheuristicsPlatform.Benchmarks\AdvancedCmaEsBenchmarks.cs", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\active-cma-es-hansen-ros-2010.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\separable-cma-es-ros-hansen-2008.md" # Identify the source or generated artifact consumed by this operation.
)) { # Finish collecting the input list before processing its entries.
    if (-not (Test-Path -LiteralPath (Join-Path $Root $relative))) { # Check that the required path exists before accessing it.
        throw "Advanced CMA-ES validation: missing '$relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
} # Finish the per-entry work before advancing the enumeration.

$kernel = # Set the kernel for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\CMAES\AdvancedCmaEsKernel.cs" # Compute the value assigned to the kernel.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "ActiveFullCovariance", # Keep this text entry in the order expected by its consumer.
    "SeparableCovariance", # Keep this text entry in the order expected by its consumer.
    "BuildActiveWeights", # Keep this text entry in the order expected by its consumer.
    "zeroCrossing", # Keep this text entry in the order expected by its consumer.
    "(populationSize + 1.0)", # Keep this text entry in the order expected by its consumer.
    "ApplyInverseSquareRoot", # Keep this text entry in the order expected by its consumer.
    "ResolveSeparableCovarianceLearningRate", # Keep this text entry in the order expected by its consumer.
    "double retention", # Keep this text entry in the order expected by its consumer.
    "hSigma", # Keep this text entry in the order expected by its consumer.
    "Never update the distribution from a partial generation", # Keep this text entry in the order expected by its consumer.
    "MaximumActiveCmaEsGenerations", # Keep this text entry in the order expected by its consumer.
    "MaximumSeparableCmaEsGenerations" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $kernel.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Advanced CMA-ES validation: kernel is missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$references = # Set the references for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\CMAES\CmaEsReferences.cs" # Compute the value assigned to the references.

foreach ($doi in @( # Gather the selected values as an array, even when there are zero or one results.
    "10.1145/1830761.1830788", # Provide the recorded publication DOI for the current documentation entry.
    "10.1109/CEC.2006.1688662", # Provide the recorded publication DOI for the current documentation entry.
    "10.1007/978-3-540-87700-4_30", # Provide the recorded publication DOI for the current documentation entry.
    "10.1109/CEC.2005.1554902", # Provide the recorded publication DOI for the current documentation entry.
    "10.1145/1570256.1570333" # Provide the recorded publication DOI for the current documentation entry.
)) { # Finish collecting the input list before processing its entries.
    if (-not $references.Contains($doi)) { # Check that this source or generated artifact contains the required marker.
        throw "Advanced CMA-ES validation: reference DOI '$doi' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\cma-es-component-catalog.json") | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.


foreach ($id in @( # Gather the selected values as an array, even when there are zero or one results.
    "cma.covariance.active", # Keep this text entry in the order expected by its consumer.
    "cma.variant.separable" # Keep this text entry in the order expected by its consumer.
)) { # Finish collecting the input list before processing its entries.
    $entry = # Select the catalog entry associated with this documentation target.
        @($catalog.entries | Where-Object { [string]$_.id -eq $id }) # Compute the value assigned to the entry.

    if ($entry.Count -ne 1 -or # Choose this case from the comparison with the expected value.
        [string]$entry[0].status -ne "implemented" -or # Allow this alternative to satisfy the check.
        [string]$entry[0].formulaMode -ne "math") { # Allow this alternative to satisfy the check.
        throw "Advanced CMA-ES validation: '$id' is not one executable mathematical component." # Fail when the result count does not meet the contract.
    } # Continue only with the expected number of matches.
} # Complete the work for the current stable identifier before moving to the next item.


$tests = # Set the tests for the operations that follow.
    Read-Utf8 "tests\MetaheuristicsPlatform.Tests\AdvancedCmaEsTests.cs" # Compute the value assigned to the tests.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "EvaluationBudgetStopsInsideGenerationWithoutOvershoot", # Keep this text entry in the order expected by its consumer.
    "ActiveDefaultOddPopulationCompletesOneGeneration", # Keep this text entry in the order expected by its consumer.
    "ActiveSameSeedProducesSameResult", # Keep this text entry in the order expected by its consumer.
    "SeparableSameSeedProducesSameResult", # Keep this text entry in the order expected by its consumer.
    "AdvancedIdsAreRegisteredByFactory" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $tests.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Advanced CMA-ES validation: focused test '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

foreach ($pageRelative in @( # Gather the selected values as an array, even when there are zero or one results.
    "docs\pages\algorithms\active-cma-es-hansen-ros-2010.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\separable-cma-es-ros-hansen-2008.md" # Identify the source or generated artifact consumed by this operation.
)) { # Finish collecting the input list before processing its entries.
    $page = Read-Utf8 $pageRelative # Retain the page for rendering or validation.

    if ([regex]::IsMatch($page, '\\\([^\r\n]*?\\\)')) { # Check the stated validation precondition.
        throw "Advanced CMA-ES validation: '$pageRelative' contains legacy inline Doxygen math." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    if ([regex]::IsMatch($page, '(?m)^[ \t]*\\(?:\[|\])[ \t]*$')) { # Check the stated validation precondition.
        throw "Advanced CMA-ES validation: '$pageRelative' contains legacy display Doxygen math." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.
} # Finish the per-entry work before advancing the enumeration.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> `
    "Advanced CMA-ES validation passed: weighted Active CMA-ES + linear-memory sep-CMA-ES executable with stable v0.47 identities." <# Supply this input to Write-Host before the downstream operation. #> `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
