[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.

    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Advanced ACO validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") | # Compute the value assigned to the version.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version]([string]$version.version) -lt [version]"0.45.0") { # Check the repository version against the guard used by this validator.
    throw "Advanced ACO validation: expected repository version 0.45.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

foreach ($relative in @( # Gather the selected values as an array, even when there are zero or one results.
    "src\MetaheuristicsPlatform\Algorithms\AntColony\AntColonySystemOptimizer.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\AntColony\MaxMinAntSystemOptimizer.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\AntColony\AdvancedAntColonyParameters.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\AntColony\AdvancedAntColonyState.cs", # Identify the source or generated artifact consumed by this operation.
    "tests\MetaheuristicsPlatform.Tests\AdvancedAntColonyTests.cs", # Identify the source or generated artifact consumed by this operation.
    "benchmarks\MetaheuristicsPlatform.Benchmarks\AdvancedAntColonyBenchmarks.cs", # Identify the source or generated artifact consumed by this operation.
    "docs\advanced-ant-colony-optimization-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-AdvancedAntColonyDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\components\advanced-ant-colony-optimization.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\ant-colony-system-dorigo-gambardella-1997.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\max-min-ant-system-stutzle-hoos-2000.md" # Identify the source or generated artifact consumed by this operation.
)) { # Finish collecting the input list before processing its entries.
    if (-not (Test-Path -LiteralPath (Join-Path $Root $relative))) { # Check that the required path exists before accessing it.
        throw "Advanced ACO validation: missing '$relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
} # Finish the per-entry work before advancing the enumeration.

$acs = # Set the acs for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AntColony\AntColonySystemOptimizer.cs" # Compute the value assigned to the acs.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "MetaheuristicAlgorithmIds.AntColonySystem", # Keep this text entry in the order expected by its consumer.
    "ExploitationProbability", # Keep this text entry in the order expected by its consumer.
    "LocalUpdateRate", # Keep this text entry in the order expected by its consumer.
    "GlobalEvaporationRate", # Keep this text entry in the order expected by its consumer.
    "selectedKeyUpdate", # Keep this text entry in the order expected by its consumer.
    "bestPath" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $acs.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Advanced ACO validation: ACS is missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$mmas = # Set the mmas for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AntColony\MaxMinAntSystemOptimizer.cs" # Compute the value assigned to the mmas.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "MetaheuristicAlgorithmIds.MaxMinAntSystem", # Keep this text entry in the order expected by its consumer.
    "MinimumPheromone", # Keep this text entry in the order expected by its consumer.
    "MaximumPheromone", # Keep this text entry in the order expected by its consumer.
    "BestSource", # Keep this text entry in the order expected by its consumer.
    "RestartAfterNonImprovingIterations", # Keep this text entry in the order expected by its consumer.
    "pheromones.Evaporate()" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $mmas.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Advanced ACO validation: MMAS is missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$engine = # Set the engine for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AntColony\AntSystemConstructionEngine.cs" # Compute the value assigned to the engine.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "exploitationProbability", # Keep this text entry in the order expected by its consumer.
    "Gumbel-max", # Keep this text entry in the order expected by its consumer.
    "selectedKeyUpdate", # Keep this text entry in the order expected by its consumer.
    "Math.Log(tau)", # Keep this text entry in the order expected by its consumer.
    "Math.Log(eta)" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $engine.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Advanced ACO validation: shared construction engine is missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$memory = # Set the memory for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AntColony\AntSystemPheromoneMemory.cs" # Compute the value assigned to the memory.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "minimum", # Keep this text entry in the order expected by its consumer.
    "maximum", # Keep this text entry in the order expected by its consumer.
    "public void Set", # Keep this text entry in the order expected by its consumer.
    "public void Reset", # Keep this text entry in the order expected by its consumer.
    "Evaporate()" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $memory.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Advanced ACO validation: shared pheromone memory is missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$tests = # Set the tests for the operations that follow.
    Read-Utf8 "tests\MetaheuristicsPlatform.Tests\AdvancedAntColonyTests.cs" # Compute the value assigned to the tests.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "AcsUsesExactlyOneObjectiveEvaluationPerConstructedAnt", # Keep this text entry in the order expected by its consumer.
    "MmasBudgetStopsInsideColonyWithoutOvershoot", # Keep this text entry in the order expected by its consumer.
    "SameSeedProducesSameAcsResult", # Keep this text entry in the order expected by its consumer.
    "StableIdsSupportTypedFactoryRegistration" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $tests.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Advanced ACO validation: focused test '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\advanced-ant-colony-optimization-catalog.json") | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entries = @($catalog.entries) # Collect the entries for the next processing step.
$implemented = @($entries | Where-Object status -eq "implemented") # Set the implemented for the operations that follow.
$deferred = @($entries | Where-Object status -eq "reviewed-deferred") # Set the deferred for the operations that follow.

if ($implemented.Count -ne 8 -or $deferred.Count -ne 2) { # Check the number of matching entries before using the result.
    throw "Advanced ACO validation: expected 8 implemented and 2 reviewed/deferred components." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

foreach ($entry in $entries) { # Process the current catalog entry before advancing the input collection.
    if ([string]::IsNullOrWhiteSpace([string]$entry.formulaMode) -or # Apply the following work only when this condition is satisfied.
        [string]::IsNullOrWhiteSpace([string]$entry.formula)) { # Run the IsNullOrWhiteSpace operation using the supplied arguments.
        throw "Advanced ACO validation: '$($entry.id)' lacks a scientific model." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.
} # Complete the work for the current catalog entry before moving to the next item.

foreach ($pageRelative in @( # Gather the selected values as an array, even when there are zero or one results.
    "docs\pages\algorithms\ant-colony-system-dorigo-gambardella-1997.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\max-min-ant-system-stutzle-hoos-2000.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\components\advanced-ant-colony-optimization.md" # Identify the source or generated artifact consumed by this operation.
)) { # Finish collecting the input list before processing its entries.
    $page = Read-Utf8 $pageRelative # Retain the page for rendering or validation.

    if ([regex]::IsMatch($page, '\\\([^\r\n]*?\\\)')) { # Check the stated validation precondition.
        throw "Advanced ACO validation: '$pageRelative' contains legacy inline Doxygen math." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    if ([regex]::IsMatch($page, '(?m)^[ \t]*\\(?:\[|\])[ \t]*$')) { # Check the stated validation precondition.
        throw "Advanced ACO validation: '$pageRelative' contains legacy display Doxygen math." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.
} # Finish the per-entry work before advancing the enumeration.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> `
    "Advanced ACO validation passed: ACS + MMAS public algorithms, shared construction engine/memory, 8 executable mechanisms, 2 reviewed/deferred variants." <# Supply this input to Write-Host before the downstream operation. #> `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
