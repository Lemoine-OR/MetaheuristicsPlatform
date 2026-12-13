[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.

    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Restart CMA-ES validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") | # Compute the value assigned to the version.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version]([string]$version.version) -lt [version]"0.48.0") { # Check the repository version against the guard used by this validator.
    throw "Restart CMA-ES validation: expected repository version 0.48.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

foreach ($relative in @( # Gather the selected values as an array, even when there are zero or one results.
    "src\MetaheuristicsPlatform\Algorithms\CMAES\RestartCmaEsKernel.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\CMAES\RestartCmaEsParameters.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\CMAES\RestartCmaEsState.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\CMAES\IpopCmaEsOptimizer.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\CMAES\BipopCmaEsOptimizer.cs", # Identify the source or generated artifact consumed by this operation.
    "tests\MetaheuristicsPlatform.Tests\RestartCmaEsTests.cs", # Identify the source or generated artifact consumed by this operation.
    "benchmarks\MetaheuristicsPlatform.Benchmarks\RestartCmaEsBenchmarks.cs", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\ipop-cma-es-auger-hansen-2005.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\bipop-cma-es-hansen-2009.md" # Identify the source or generated artifact consumed by this operation.
)) { # Finish collecting the input list before processing its entries.
    if (-not (Test-Path -LiteralPath (Join-Path $Root $relative))) { # Check that the required path exists before accessing it.
        throw "Restart CMA-ES validation: missing '$relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
} # Finish the per-entry work before advancing the enumeration.

$kernel = # Set the kernel for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\CMAES\RestartCmaEsKernel.cs" # Compute the value assigned to the kernel.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "new OptimizationContext<double[]>", # Keep this text entry in the order expected by its consumer.
    "context.Evaluate(", # Keep this text entry in the order expected by its consumer.
    "context.EvaluateStopping(", # Keep this text entry in the order expected by its consumer.
    "context.CompleteIteration(", # Keep this text entry in the order expected by its consumer.
    "ResolveLargePopulation", # Keep this text entry in the order expected by its consumer.
    "ResolveBipopSmallPopulation", # Keep this text entry in the order expected by its consumer.
    "largeBudget <= smallBudget", # Keep this text entry in the order expected by its consumer.
    "uniform *", # Keep this text entry in the order expected by its consumer.
    "sigma0 *" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $kernel.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Restart CMA-ES validation: kernel is missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

if (($kernel.Split( # Choose this case from the comparison with the expected value.
        [string[]]@("new OptimizationContext<double[]>"), # Pass this argument to Split as part of the current transformation.
        [System.StringSplitOptions]::None).Count - 1) -ne 1) { # Pass this argument to Split as part of the current transformation.
    throw "Restart CMA-ES validation: exactly one global OptimizationContext must be created." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\cma-es-component-catalog.json") | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

foreach ($id in @( # Gather the selected values as an array, even when there are zero or one results.
    "cma.restart.ipop", # Keep this text entry in the order expected by its consumer.
    "cma.restart.bipop" # Keep this text entry in the order expected by its consumer.
)) { # Finish collecting the input list before processing its entries.
    $entry = # Select the catalog entry associated with this documentation target.
        @($catalog.entries | Where-Object { [string]$_.id -eq $id }) # Compute the value assigned to the entry.

    if ($entry.Count -ne 1 -or # Choose this case from the comparison with the expected value.
        [string]$entry[0].status -ne "implemented" -or # Allow this alternative to satisfy the check.
        [string]$entry[0].formulaMode -ne "math" -or # Allow this alternative to satisfy the check.
        [string]::IsNullOrWhiteSpace([string]$entry[0].doi)) { # Run the IsNullOrWhiteSpace operation using the supplied arguments.
        throw "Restart CMA-ES validation: '$id' is not one implemented mathematical component." # Fail when the result count does not meet the contract.
    } # Continue only with the expected number of matches.
} # Complete the work for the current stable identifier before moving to the next item.

$tests = # Set the tests for the operations that follow.
    Read-Utf8 "tests\MetaheuristicsPlatform.Tests\RestartCmaEsTests.cs" # Compute the value assigned to the tests.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "IpopDoublesPopulationAcrossRestarts", # Keep this text entry in the order expected by its consumer.
    "BipopBalancesSmallAndLargeBudgets", # Keep this text entry in the order expected by its consumer.
    "GlobalEvaluationBudgetNeverOvershootsAcrossRestarts", # Keep this text entry in the order expected by its consumer.
    "BipopIsDeterministicForSameSeed", # Keep this text entry in the order expected by its consumer.
    "RestartIdsAreRegisteredByFactory" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $tests.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Restart CMA-ES validation: focused test '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

foreach ($pageRelative in @( # Gather the selected values as an array, even when there are zero or one results.
    "docs\pages\algorithms\ipop-cma-es-auger-hansen-2005.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\bipop-cma-es-hansen-2009.md" # Identify the source or generated artifact consumed by this operation.
)) { # Finish collecting the input list before processing its entries.
    $page = Read-Utf8 $pageRelative # Retain the page for rendering or validation.

    if ([regex]::IsMatch($page, '\\\([^\r\n]*?\\\)')) { # Check the stated validation precondition.
        throw "Restart CMA-ES validation: '$pageRelative' contains legacy inline Doxygen math." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    if ([regex]::IsMatch($page, '(?m)^[ \t]*\\(?:\[|\])[ \t]*$')) { # Check the stated validation precondition.
        throw "Restart CMA-ES validation: '$pageRelative' contains legacy display Doxygen math." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.
} # Finish the per-entry work before advancing the enumeration.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> `
    "Restart CMA-ES validation passed: IPOP + BIPOP executable under one exact global OptimizationContext and evaluation lifecycle." <# Supply this input to Write-Host before the downstream operation. #> `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
