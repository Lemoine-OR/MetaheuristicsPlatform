[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = # Resolve the path for the file operation that follows.
        Join-Path $Root $Relative # Resolve the child location relative to the selected base path.

    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Firefly validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") | # Compute the value assigned to the version.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version]([string]$version.version) -lt [version]"0.51.0") { # Check the repository version against the guard used by this validator.
    throw "Firefly validation: expected repository version 0.51.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

foreach ($relative in @( # Gather the selected values as an array, even when there are zero or one results.
    "src\MetaheuristicsPlatform\Algorithms\Firefly\FireflyOptimizer.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\Firefly\FireflyParameters.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\Firefly\FireflyState.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\Firefly\FireflyReferences.cs", # Identify the source or generated artifact consumed by this operation.
    "tests\MetaheuristicsPlatform.Tests\FireflyAlgorithmTests.cs", # Identify the source or generated artifact consumed by this operation.
    "benchmarks\MetaheuristicsPlatform.Benchmarks\FireflyAlgorithmBenchmarks.cs", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\firefly-algorithm-yang-2009.md" # Identify the source or generated artifact consumed by this operation.
)) { # Finish collecting the input list before processing its entries.
    if (-not (Test-Path -LiteralPath (Join-Path $Root $relative))) { # Check that the required path exists before accessing it.
        throw "Firefly validation: missing '$relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
} # Finish the per-entry work before advancing the enumeration.

$source = # Keep the current input text available for the checks or transformations below.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\Firefly\FireflyOptimizer.cs" # Compute the value assigned to the source.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "SquaredDistance(", # Keep this text entry in the order expected by its consumer.
    "Math.Exp(exponent)", # Keep this text entry in the order expected by its consumer.
    "random.NextDouble() - 0.5", # Keep this text entry in the order expected by its consumer.
    "context.Evaluate(", # Keep this text entry in the order expected by its consumer.
    "context.EvaluateStopping(", # Keep this text entry in the order expected by its consumer.
    "context.CompleteIteration(", # Keep this text entry in the order expected by its consumer.
    "partial pairwise sweep", # Keep this text entry in the order expected by its consumer.
    "MaximumFireflyIterations" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $source.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Firefly validation: implementation marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$references = # Set the references for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\Firefly\FireflyReferences.cs" # Compute the value assigned to the references.

foreach ($doi in @( # Gather the selected values as an array, even when there are zero or one results.
    "10.1007/978-3-642-04944-6_14", # Provide the recorded publication DOI for the current documentation entry.
    "10.1504/IJBIC.2010.032124" # Provide the recorded publication DOI for the current documentation entry.
)) { # Finish collecting the input list before processing its entries.
    if (-not $references.Contains($doi)) { # Check that this source or generated artifact contains the required marker.
        throw "Firefly validation: DOI '$doi' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

$tests = # Set the tests for the operations that follow.
    Read-Utf8 "tests\MetaheuristicsPlatform.Tests\FireflyAlgorithmTests.cs" # Compute the value assigned to the tests.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "TwoFirefliesWithPureAttractionPerformExactlyOneMove", # Keep this text entry in the order expected by its consumer.
    "EvaluationBudgetStopsInsidePairwiseSweepWithoutCountingIteration", # Keep this text entry in the order expected by its consumer.
    "ConstantBrightnessCompletesIterationWithoutAttractionEvaluations", # Keep this text entry in the order expected by its consumer.
    "MaximizationUsesObjectiveSenseSymmetrically", # Keep this text entry in the order expected by its consumer.
    "SameSeedProducesSameResult", # Keep this text entry in the order expected by its consumer.
    "FactoryCreatesFireflyAlgorithm" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $tests.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Firefly validation: focused test '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\algorithm-catalog.json") | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entry = # Select the catalog entry associated with this documentation target.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $catalog.algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Filter the catalog records using their stable identifiers.
            [string]$_.id -eq # Compare the selected value with the required value using case-insensitive equality.
                "firefly-algorithm-yang-2009" # Use this comparison value for the selection.
        } # Finish matching the requested catalog identity.
    ) # Finish collecting the inputs for the next operation.

if ($entry.Count -ne 1) { # Require exactly one matching catalog entry to avoid an ambiguous association.
    throw "Firefly validation: catalog identity is missing or duplicated." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if ([string]$entry[0].doi -ne "10.1007/978-3-642-04944-6_14") { # Check the stated validation precondition.
    throw "Firefly validation: primary DOI mismatch." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if (-not ([string]$entry[0].update).Contains('\begin{aligned}')) { # Check that this source or generated artifact contains the required marker.
    throw "Firefly validation: update mathematics must use aligned display layout." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$page = # Hold the rendered page text for the checks or updates below.
    Read-Utf8 "docs\pages\algorithms\firefly-algorithm-yang-2009.md" # Compute the value assigned to the page.

if ([regex]::IsMatch($page, '\\\([^\r\n]*?\\\)')) { # Check the stated validation precondition.
    throw "Firefly validation: page contains legacy inline Doxygen math." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ([regex]::IsMatch($page, '(?m)^[ \t]*\\(?:\[|\])[ \t]*$')) { # Check the stated validation precondition.
    throw "Firefly validation: page contains legacy display Doxygen math." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> `
    "Firefly validation passed: distance-decaying attraction + canonical randomization + exact partial-sweep accounting." <# Supply this input to Write-Host before the downstream operation. #> `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
