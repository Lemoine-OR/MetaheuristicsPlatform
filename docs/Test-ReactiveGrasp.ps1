[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.

    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Reactive GRASP validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

function Require-Contains(
    [string]$Relative,
    [string[]]$Markers) {

    $text = Read-Utf8 $Relative # Read the requested source with explicit UTF-8 decoding.

    foreach ($marker in $Markers) { # Visit each required marker and report it precisely if absent.
        if (-not $text.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
            throw "Reactive GRASP validation: '$Relative' is missing '$marker'." # Report the missing marker so the affected input can be identified.
        } # Continue only after the expected content has been found.
    } # Finish checking this marker before advancing the required list.
} # Return successfully once every required marker has been checked.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") | # Compute the value assigned to the version.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version]([string]$version.version) -lt [version]"0.29.0") { # Check the repository version against the guard used by this validator.
    throw "Reactive GRASP validation: expected repository version 0.29.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Constructive\ReactiveGraspOptimizer.cs" @( # Resolve this input relative to the repository before testing its content.
        'Id = "reactive-grasp-prais-ribeiro-2000"', # Require this specific source or documentation marker in the checked file.
        "PraisRibeiroReactiveAlphaController", # Require this specific source or documentation marker in the checked file.
        "MetaheuristicMechanism.Adaptive", # Require this specific source or documentation marker in the checked file.
        "controller.Observe", # Require this specific source or documentation marker in the checked file.
        "context.CompleteIteration", # Require this specific source or documentation marker in the checked file.
        "MaximumReactiveGraspIterations" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Constructive\PraisRibeiroReactiveAlphaController.cs" @( # Resolve this input relative to the repository before testing its content.
        "_bestObjective / average", # Require this specific source or documentation marker in the checked file.
        "average / _bestObjective", # Require this specific source or documentation marker in the checked file.
        "_probabilities[i] *= inverse", # Require this specific source or documentation marker in the checked file.
        "_distinctObserved == _alphas.Length", # Require this specific source or documentation marker in the checked file.
        "strictly positive objective values" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Constructive\ReactiveGraspParameters.cs" @( # Resolve this input relative to the repository before testing its content.
        "AlphaValues", # Require this specific source or documentation marker in the checked file.
        "ProbabilityUpdatePeriod", # Require this specific source or documentation marker in the checked file.
        "MaximumConstructionSteps", # Require this specific source or documentation marker in the checked file.
        "0.0, 0.1, 0.2" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Constructive\GraspReferences.cs" @( # Resolve this input relative to the repository before testing its content.
        "PraisRibeiro2000", # Require this specific source or documentation marker in the checked file.
        "10.1287/ijoc.12.3.164.12639" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Constructive\GraspOptimizer.cs" @( # Resolve this input relative to the repository before testing its content.
        "context.CompleteIteration" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "tests\MetaheuristicsPlatform.Tests\ReactiveGraspTests.cs" @( # Resolve this input relative to the repository before testing its content.
        "MinimizationRatioUpdateFavorsLowerAverageObjective", # Require this specific source or documentation marker in the checked file.
        "MaximizationMirrorRatioFavorsHigherAverageObjective", # Require this specific source or documentation marker in the checked file.
        "CanonicalRatioUpdateRejectsZeroOrNegativeObjectives", # Require this specific source or documentation marker in the checked file.
        "ReactiveOptimizerUsesCommonIterationStoppingLifecycle", # Require this specific source or documentation marker in the checked file.
        "CanonicalGraspNowUsesCommonIterationStoppingLifecycle", # Require this specific source or documentation marker in the checked file.
        "StableIdAndRuntimeCatalogExposeReactiveGrasp" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Catalog\MetaheuristicAlgorithmIds.cs" @( # Resolve this input relative to the repository before testing its content.
        '"reactive-grasp-prais-ribeiro-2000"' # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Catalog\MetaheuristicCatalog.cs" @( # Resolve this input relative to the repository before testing its content.
        '"reactive-grasp-prais-ribeiro-2000"', # Require this specific source or documentation marker in the checked file.
        '"constructive-methods"', # Require this specific source or documentation marker in the checked file.
        '"10.1287/ijoc.12.3.164.12639"' # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\algorithms\reactive-grasp-prais-ribeiro-2000.md" @( # Resolve this input relative to the repository before testing its content.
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
        "reactive-grasp-prais-ribeiro-2000", # Require this specific source or documentation marker in the checked file.
        "10.1287/ijoc.12.3.164.12639", # Require the recorded publication DOI to remain present.
        "\f[" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\grasp-catalog.json") | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if (@($catalog.executable).Count -lt 2) { # Check the number of matching entries before using the result.
    throw "Reactive GRASP validation: expected at least two executable GRASP algorithms." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

$documentationCatalog = # Set the documentation catalog for the operations that follow.
    (Read-Utf8 "docs\algorithm-catalog.json") | # Compute the value assigned to the documentation catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$algorithms = # Collect the records to inspect or render in the next stage.
    @($documentationCatalog.algorithms) # Compute the value assigned to the algorithms.

$families = # Collect the records to inspect or render in the next stage.
    @($documentationCatalog.families) # Compute the value assigned to the families.

if ($algorithms.Count -lt 21) { # Check the number of matching entries before using the result.
    throw "Reactive GRASP validation: expected at least 21 public algorithms." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if ($families.Count -lt 5) { # Check the number of matching entries before using the result.
    throw "Reactive GRASP validation: expected at least 5 family pages." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if (@($algorithms | Where-Object id -eq "reactive-grasp-prais-ribeiro-2000").Count -ne 1) { # Check the number of matching entries before using the result.
    throw "Reactive GRASP validation: documentation catalog must expose exactly one Reactive GRASP entry." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "README.md" @( # Resolve this input relative to the repository before testing its content.
        "public algorithms", # Require this specific source or documentation marker in the checked file.
        "### Constructive methods", # Require the named section in the checked documentation.
        "grasp-feo-resende-1995", # Require this specific source or documentation marker in the checked file.
        "reactive-grasp-prais-ribeiro-2000" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> `
    "Reactive GRASP validation passed: Prais-Ribeiro adaptive alpha probabilities + exact common iteration lifecycle." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
