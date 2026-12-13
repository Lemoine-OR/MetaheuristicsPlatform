[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.

    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "CMA-ES validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") | # Compute the value assigned to the version.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version]([string]$version.version) -lt [version]"0.46.0") { # Check the repository version against the guard used by this validator.
    throw "CMA-ES validation: expected repository version 0.46.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

$required = @( # Set the required for the operations that follow.
    "src\MetaheuristicsPlatform\Algorithms\CMAES\CmaEsComponentIds.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\CMAES\CmaEsReferences.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\CMAES\CmaEsParameters.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\CMAES\CmaEsState.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\CMAES\CmaEsGaussianSampler.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\CMAES\CmaEsSymmetricEigenSolver.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\CMAES\CmaEsOptimizer.cs", # Identify the source or generated artifact consumed by this operation.
    "tests\MetaheuristicsPlatform.Tests\CmaEsTests.cs", # Identify the source or generated artifact consumed by this operation.
    "benchmarks\MetaheuristicsPlatform.Benchmarks\CmaEsBenchmarks.cs", # Identify the source or generated artifact consumed by this operation.
    "docs\cma-es-component-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-CmaEsDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\components\cma-es-components.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\cma-es-hansen-ostermeier-2001.md" # Identify the source or generated artifact consumed by this operation.
) # Finish collecting the inputs for the next operation.

foreach ($relative in $required) { # Handle each entry in the supplied collection before moving to the next one.
    if (-not (Test-Path -LiteralPath (Join-Path $Root $relative))) { # Check that the required path exists before accessing it.
        throw "CMA-ES validation: missing '$relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
} # Finish the per-entry work before advancing the enumeration.

$optimizer = # Set the optimizer for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\CMAES\CmaEsOptimizer.cs" # Compute the value assigned to the optimizer.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "MetaheuristicAlgorithmIds.CmaEs", # Keep this text entry in the order expected by its consumer.
    "ISpanContinuousOptimizationProblem", # Keep this text entry in the order expected by its consumer.
    "BuildPositiveWeights", # Keep this text entry in the order expected by its consumer.
    "muEffective", # Keep this text entry in the order expected by its consumer.
    "pSigma", # Keep this text entry in the order expected by its consumer.
    "pC", # Keep this text entry in the order expected by its consumer.
    "cSigma", # Keep this text entry in the order expected by its consumer.
    "cMu", # Keep this text entry in the order expected by its consumer.
    "CmaEsSymmetricEigenSolver.Decompose", # Keep this text entry in the order expected by its consumer.
    "CmaEsSymmetricEigenSolver.ReconstructPositiveDefinite", # Keep this text entry in the order expected by its consumer.
    "CMA-ES requires finite objective values.", # Keep this text entry in the order expected by its consumer.
    "context.Evaluate(", # Keep this text entry in the order expected by its consumer.
    "context.EvaluateStopping", # Keep this text entry in the order expected by its consumer.
    "MaximumCmaEsGenerations" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $optimizer.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "CMA-ES validation: optimizer is missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$eigen = # Set the eigen for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\CMAES\CmaEsSymmetricEigenSolver.cs" # Compute the value assigned to the eigen.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "Jacobi", # Keep this text entry in the order expected by its consumer.
    "ApplyInverseSquareRoot", # Keep this text entry in the order expected by its consumer.
    "minimumEigenvalue", # Keep this text entry in the order expected by its consumer.
    "axisScales" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $eigen.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "CMA-ES validation: eigensolver is missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$tests = # Set the tests for the operations that follow.
    Read-Utf8 "tests\MetaheuristicsPlatform.Tests\CmaEsTests.cs" # Compute the value assigned to the tests.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "CompleteGenerationsUseExactlyLambdaEvaluations", # Keep this text entry in the order expected by its consumer.
    "EvaluationBudgetStopsInsideGenerationWithoutOvershoot", # Keep this text entry in the order expected by its consumer.
    "SameSeedProducesSameResult", # Keep this text entry in the order expected by its consumer.
    "CanonicalIdIsRegisteredByFactory", # Keep this text entry in the order expected by its consumer.
    "InitialMeanMustBelongToBoundedSearchSpace" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $tests.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "CMA-ES validation: focused test '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\cma-es-component-catalog.json") | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entries = @($catalog.entries) # Collect the entries for the next processing step.

foreach ($foundationId in @( # Gather the selected values as an array, even when there are zero or one results.
    "cma.sampling.multivariate-normal", # Keep this text entry in the order expected by its consumer.
    "cma.recombination.logarithmic-positive", # Keep this text entry in the order expected by its consumer.
    "cma.path.cumulation", # Keep this text entry in the order expected by its consumer.
    "cma.step-size.csa", # Keep this text entry in the order expected by its consumer.
    "cma.covariance.rank-one", # Keep this text entry in the order expected by its consumer.
    "cma.covariance.rank-mu" # Keep this text entry in the order expected by its consumer.
)) { # Finish collecting the input list before processing its entries.
    $foundation = # Set the foundation for the operations that follow.
        @($entries | Where-Object { [string]$_.id -eq $foundationId }) # Compute the value assigned to the foundation.

    if ($foundation.Count -ne 1 -or # Choose this case from the comparison with the expected value.
        [string]$foundation[0].status -ne "implemented") { # Allow this alternative to satisfy the check.
        throw "CMA-ES validation: foundation identity '$foundationId' is missing, duplicated or not implemented." # Fail when the result count does not meet the contract.
    } # Continue only with the expected number of matches.
} # Finish the per-entry work before advancing the enumeration.

foreach ($id in @( # Gather the selected values as an array, even when there are zero or one results.
    "cma.sampling.multivariate-normal", # Keep this text entry in the order expected by its consumer.
    "cma.recombination.logarithmic-positive", # Keep this text entry in the order expected by its consumer.
    "cma.path.cumulation", # Keep this text entry in the order expected by its consumer.
    "cma.step-size.csa", # Keep this text entry in the order expected by its consumer.
    "cma.covariance.rank-one", # Keep this text entry in the order expected by its consumer.
    "cma.covariance.rank-mu", # Keep this text entry in the order expected by its consumer.
    "cma.covariance.active", # Keep this text entry in the order expected by its consumer.
    "cma.variant.separable", # Keep this text entry in the order expected by its consumer.
    "cma.restart.ipop", # Keep this text entry in the order expected by its consumer.
    "cma.restart.bipop" # Keep this text entry in the order expected by its consumer.
)) { # Finish collecting the input list before processing its entries.
    if (@($entries | Where-Object { [string]$_.id -eq $id }).Count -ne 1) { # Check the number of matching entries before using the result.
        throw "CMA-ES validation: catalog identity '$id' is missing or duplicated." # Fail when the result count does not meet the contract.
    } # Continue only with the expected number of matches.
} # Complete the work for the current stable identifier before moving to the next item.

$page = # Hold the rendered page text for the checks or updates below.
    Read-Utf8 "docs\pages\algorithms\cma-es-hansen-ostermeier-2001.md" # Compute the value assigned to the page.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "@page cma_es_hansen_ostermeier_2001", # Keep this text entry in the order expected by its consumer.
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
    "10.1162/106365601750190398", # Provide the recorded publication DOI for the current documentation entry.
    "10.1162/106365603321828970" # Provide the recorded publication DOI for the current documentation entry.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $page.Contains($marker)) { # Treat a missing required marker as a validation failure.
        throw "CMA-ES validation: scientific page is missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

foreach ($pageRelative in @( # Gather the selected values as an array, even when there are zero or one results.
    "docs\pages\algorithms\cma-es-hansen-ostermeier-2001.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\components\cma-es-components.md" # Identify the source or generated artifact consumed by this operation.
)) { # Finish collecting the input list before processing its entries.
    $text = Read-Utf8 $pageRelative # Retain the text for rendering or validation.

    if ([regex]::IsMatch($text, '\\\([^\r\n]*?\\\)')) { # Check the stated validation precondition.
        throw "CMA-ES validation: '$pageRelative' contains legacy inline Doxygen math." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    if ([regex]::IsMatch($text, '(?m)^[ \t]*\\(?:\[|\])[ \t]*$')) { # Check the stated validation precondition.
        throw "CMA-ES validation: '$pageRelative' contains legacy display Doxygen math." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.
} # Finish the per-entry work before advancing the enumeration.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> `
    "CMA-ES validation passed: canonical full covariance + positive logarithmic recombination + CSA + rank-one/rank-mu adaptation + stable v0.46 foundation identities." <# Supply this input to Write-Host before the downstream operation. #> `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
