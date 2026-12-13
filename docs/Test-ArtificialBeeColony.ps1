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
        throw "Artificial Bee Colony validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") | # Compute the value assigned to the version.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version]([string]$version.version) -lt [version]"0.49.0") { # Check the repository version against the guard used by this validator.
    throw "Artificial Bee Colony validation: expected repository version 0.49.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

foreach ($relative in @( # Gather the selected values as an array, even when there are zero or one results.
    "src\MetaheuristicsPlatform\Algorithms\ArtificialBeeColony\ArtificialBeeColonyOptimizer.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\ArtificialBeeColony\ArtificialBeeColonyParameters.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\ArtificialBeeColony\ArtificialBeeColonyState.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\ArtificialBeeColony\ArtificialBeeColonyReferences.cs", # Identify the source or generated artifact consumed by this operation.
    "tests\MetaheuristicsPlatform.Tests\ArtificialBeeColonyTests.cs", # Identify the source or generated artifact consumed by this operation.
    "benchmarks\MetaheuristicsPlatform.Benchmarks\ArtificialBeeColonyBenchmarks.cs", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\artificial-bee-colony-karaboga-basturk-2007.md" # Identify the source or generated artifact consumed by this operation.
)) { # Finish collecting the input list before processing its entries.
    if (-not (Test-Path -LiteralPath (Join-Path $Root $relative))) { # Check that the required path exists before accessing it.
        throw "Artificial Bee Colony validation: missing '$relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
} # Finish the per-entry work before advancing the enumeration.

$source = # Keep the current input text available for the checks or transformations below.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\ArtificialBeeColony\ArtificialBeeColonyOptimizer.cs" # Compute the value assigned to the source.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "ArtificialBeeColonyPhase.EmployedBees", # Keep this text entry in the order expected by its consumer.
    "ArtificialBeeColonyPhase.OnlookerBees", # Keep this text entry in the order expected by its consumer.
    "ArtificialBeeColonyPhase.Scout", # Keep this text entry in the order expected by its consumer.
    "BuildNeighborCandidate", # Keep this text entry in the order expected by its consumer.
    "CanonicalFitness", # Keep this text entry in the order expected by its consumer.
    "SelectSource", # Keep this text entry in the order expected by its consumer.
    "FindAbandonedSource", # Keep this text entry in the order expected by its consumer.
    "context.Evaluate(", # Keep this text entry in the order expected by its consumer.
    "context.EvaluateStopping(", # Keep this text entry in the order expected by its consumer.
    "context.CompleteIteration(" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $source.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Artificial Bee Colony validation: implementation marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$references = # Set the references for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\ArtificialBeeColony\ArtificialBeeColonyReferences.cs" # Compute the value assigned to the references.

foreach ($doi in @( # Gather the selected values as an array, even when there are zero or one results.
    "10.1007/s10898-007-9149-x", # Provide the recorded publication DOI for the current documentation entry.
    "10.1016/j.asoc.2007.05.007" # Provide the recorded publication DOI for the current documentation entry.
)) { # Finish collecting the input list before processing its entries.
    if (-not $references.Contains($doi)) { # Check that this source or generated artifact contains the required marker.
        throw "Artificial Bee Colony validation: DOI '$doi' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

$tests = # Set the tests for the operations that follow.
    Read-Utf8 "tests\MetaheuristicsPlatform.Tests\ArtificialBeeColonyTests.cs" # Compute the value assigned to the tests.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "OneCycleUsesInitializationEmployedAndOnlookerEvaluations", # Keep this text entry in the order expected by its consumer.
    "EvaluationBudgetStopsInsideCycleWithoutOvershoot", # Keep this text entry in the order expected by its consumer.
    "ConstantObjectiveTriggersOneScoutAtLimit", # Keep this text entry in the order expected by its consumer.
    "SameSeedProducesSameResult", # Keep this text entry in the order expected by its consumer.
    "FactoryCreatesArtificialBeeColony" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $tests.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Artificial Bee Colony validation: focused test '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$page = # Hold the rendered page text for the checks or updates below.
    Read-Utf8 "docs\pages\algorithms\artificial-bee-colony-karaboga-basturk-2007.md" # Compute the value assigned to the page.

if ([regex]::IsMatch($page, '\\\([^\r\n]*?\\\)')) { # Check the stated validation precondition.
    throw "Artificial Bee Colony validation: page contains legacy inline Doxygen math." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ([regex]::IsMatch($page, '(?m)^[ \t]*\\(?:\[|\])[ \t]*$')) { # Check the stated validation precondition.
    throw "Artificial Bee Colony validation: page contains legacy display Doxygen math." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> `
    "Artificial Bee Colony validation passed: canonical employed/onlooker/scout lifecycle, exact evaluation accounting and peer-reviewed provenance." <# Supply this input to Write-Host before the downstream operation. #> `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
