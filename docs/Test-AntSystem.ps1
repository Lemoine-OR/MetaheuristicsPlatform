[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.

    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Ant System validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

$requiredFiles = @( # Collect the required files for the next processing step.
    "src\MetaheuristicsPlatform\Algorithms\AntColony\AntColonyContracts.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\AntColony\AntSystemConstructionEngine.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\AntColony\AntSystemPheromoneMemory.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\AntColony\AntSystemDepositPolicies.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\AntColony\AntSystemOptimizer.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\AntColony\AntSystemParameters.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\AntColony\AntSystemState.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\AntColony\AntSystemReferences.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\AntColony\AntColonyComponentIds.cs", # Identify the source or generated artifact consumed by this operation.
    "tests\MetaheuristicsPlatform.Tests\AntSystemTests.cs", # Identify the source or generated artifact consumed by this operation.
    "benchmarks\MetaheuristicsPlatform.Benchmarks\AntSystemBenchmarks.cs", # Identify the source or generated artifact consumed by this operation.
    "docs\ant-colony-optimization-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\ant-system-dorigo-maniezzo-colorni-1996.md" # Identify the source or generated artifact consumed by this operation.
) # Finish collecting the inputs for the next operation.

foreach ($relative in $requiredFiles) { # Handle each entry in the supplied collection before moving to the next one.
    if (-not (Test-Path -LiteralPath (Join-Path $Root $relative))) { # Check that the required path exists before accessing it.
        throw "Ant System validation: missing '$relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
} # Finish the per-entry work before advancing the enumeration.

$optimizer = # Set the optimizer for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AntColony\AntSystemOptimizer.cs" # Compute the value assigned to the optimizer.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "MetaheuristicAlgorithmIds.AntSystem", # Keep this text entry in the order expected by its consumer.
    "MetaheuristicFamily.SwarmIntelligence", # Keep this text entry in the order expected by its consumer.
    "MetaheuristicFamily.Constructive", # Keep this text entry in the order expected by its consumer.
    "pheromones.Evaporate()", # Keep this text entry in the order expected by its consumer.
    "_depositPolicy.GetDeposit", # Keep this text entry in the order expected by its consumer.
    "context.Evaluate(", # Keep this text entry in the order expected by its consumer.
    "context.EvaluateStopping", # Keep this text entry in the order expected by its consumer.
    "MaximumAntSystemIterations" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $optimizer.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Ant System validation: optimizer is missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$engine = # Set the engine for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AntColony\AntSystemConstructionEngine.cs" # Compute the value assigned to the engine.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "Gumbel-max", # Keep this text entry in the order expected by its consumer.
    "Math.Log(tau)", # Keep this text entry in the order expected by its consumer.
    "Math.Log(eta)", # Keep this text entry in the order expected by its consumer.
    "GetPheromoneKey", # Keep this text entry in the order expected by its consumer.
    "EvaluateHeuristic", # Keep this text entry in the order expected by its consumer.
    "MaximumConstructionSteps" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $engine.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Ant System validation: construction engine is missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$memory = # Set the memory for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AntColony\AntSystemPheromoneMemory.cs" # Compute the value assigned to the memory.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "Evaporate()", # Keep this text entry in the order expected by its consumer.
    "_evaporationRounds++", # Keep this text entry in the order expected by its consumer.
    "Math.Pow(_retention, rounds)", # Keep this text entry in the order expected by its consumer.
    "double.Epsilon" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $memory.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Ant System validation: pheromone memory is missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$deposit = # Set the deposit for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AntColony\AntSystemDepositPolicies.cs" # Compute the value assigned to the deposit.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "ConstantAntSystemDepositPolicy", # Keep this text entry in the order expected by its consumer.
    "PositiveInverseObjectiveAntSystemDepositPolicy", # Keep this text entry in the order expected by its consumer.
    "OptimizationSense.Minimize", # Keep this text entry in the order expected by its consumer.
    "_q / objective" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $deposit.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Ant System validation: deposit policies are missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$tests = # Set the tests for the operations that follow.
    Read-Utf8 "tests\MetaheuristicsPlatform.Tests\AntSystemTests.cs" # Compute the value assigned to the tests.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "FullIterationsUseExactlyOneObjectiveEvaluationPerAnt", # Keep this text entry in the order expected by its consumer.
    "GlobalEvaluationBudgetStopsInsideColonyWithoutOvershoot", # Keep this text entry in the order expected by its consumer.
    "SameSeedProducesSameResult", # Keep this text entry in the order expected by its consumer.
    "PositiveInverseDepositRejectsUnsupportedObjectiveScales", # Keep this text entry in the order expected by its consumer.
    "StableIdSupportsTypedFactoryRegistration" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $tests.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Ant System validation: focused test '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\ant-colony-optimization-catalog.json") | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entries = @($catalog.entries) # Collect the entries for the next processing step.

# Historical validators validate their own foundation identities only.
# They must not freeze future family-wide entry counts or statuses.
foreach ($foundationId in @( # Gather the selected values as an array, even when there are zero or one results.
    "aco.transition.ant-system-proportional", # Keep this text entry in the order expected by its consumer.
    "aco.update.all-ants", # Keep this text entry in the order expected by its consumer.
    "aco.deposit.constant", # Keep this text entry in the order expected by its consumer.
    "aco.deposit.inverse-positive-objective" # Keep this text entry in the order expected by its consumer.
)) { # Finish collecting the input list before processing its entries.
    $foundation = # Set the foundation for the operations that follow.
        @($entries | Where-Object { [string]$_.id -eq $foundationId }) # Compute the value assigned to the foundation.

    if ($foundation.Count -ne 1 -or # Choose this case from the comparison with the expected value.
        [string]$foundation[0].status -ne "implemented") { # Allow this alternative to satisfy the check.
        throw "Ant System validation: foundation identity '$foundationId' is missing, duplicated or not implemented." # Fail when the result count does not meet the contract.
    } # Continue only with the expected number of matches.
} # Finish the per-entry work before advancing the enumeration.

foreach ($id in @( # Gather the selected values as an array, even when there are zero or one results.
    "aco.transition.ant-system-proportional", # Keep this text entry in the order expected by its consumer.
    "aco.update.all-ants", # Keep this text entry in the order expected by its consumer.
    "aco.deposit.constant", # Keep this text entry in the order expected by its consumer.
    "aco.deposit.inverse-positive-objective", # Keep this text entry in the order expected by its consumer.
    "aco.variant.ant-colony-system", # Keep this text entry in the order expected by its consumer.
    "aco.variant.max-min-ant-system" # Keep this text entry in the order expected by its consumer.
)) { # Finish collecting the input list before processing its entries.
    if (@($entries | Where-Object { [string]$_.id -eq $id }).Count -ne 1) { # Check the number of matching entries before using the result.
        throw "Ant System validation: catalog identity '$id' is missing or duplicated." # Fail when the result count does not meet the contract.
    } # Continue only with the expected number of matches.
} # Complete the work for the current stable identifier before moving to the next item.

$page = # Hold the rendered page text for the checks or updates below.
    Read-Utf8 "docs\pages\algorithms\ant-system-dorigo-maniezzo-colorni-1996.md" # Compute the value assigned to the page.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "@page ant_system_dorigo_maniezzo_colorni_1996", # Keep this text entry in the order expected by its consumer.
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
    "10.1109/3477.484436", # Provide the recorded publication DOI for the current documentation entry.
    "10.1109/4235.585892", # Provide the recorded publication DOI for the current documentation entry.
    "10.1016/S0167-739X(00)00043-1" # Provide the recorded publication DOI for the current documentation entry.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $page.Contains($marker)) { # Treat a missing required marker as a validation failure.
        throw "Ant System validation: scientific page is missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.


# ACO Markdown/Doxygen delimiter regression guard
if ([regex]::IsMatch( # Apply the following work only when this condition is satisfied.
        $page, # Pass this argument to IsMatch as part of the current transformation.
        '\\\([^\r\n]*?\\\)')) { # Pass this argument to IsMatch as part of the current transformation.
    throw "Ant System validation: scientific page contains legacy inline Doxygen math delimiters." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ([regex]::IsMatch( # Apply the following work only when this condition is satisfied.
        $page, # Pass this argument to IsMatch as part of the current transformation.
        '(?m)^[ \t]*\\\[[ \t]*$') -or # Pass this argument to IsMatch as part of the current transformation.
    [regex]::IsMatch( # Run the IsMatch operation using the supplied arguments.
        $page, # Pass this argument to IsMatch as part of the current transformation.
        '(?m)^[ \t]*\\\][ \t]*$')) { # Pass this argument to IsMatch as part of the current transformation.
    throw "Ant System validation: scientific page contains legacy display Doxygen math delimiters." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> `
    "Ant System validation passed: generic proportional construction + lazy exact evaporation + all-ant reinforcement + stable v0.44 foundation identities." <# Supply this input to Write-Host before the downstream operation. #> `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
