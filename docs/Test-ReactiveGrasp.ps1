[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
)

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.

    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Reactive GRASP validation: missing '$Relative'."
    }

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
}

function Require-Contains(
    [string]$Relative,
    [string[]]$Markers) {

    $text = Read-Utf8 $Relative # Read the requested source with explicit UTF-8 decoding.

    foreach ($marker in $Markers) {
        if (-not $text.Contains($marker)) {
            throw "Reactive GRASP validation: '$Relative' is missing '$marker'."
        }
    }
}

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version]([string]$version.version) -lt [version]"0.29.0") {
    throw "Reactive GRASP validation: expected repository version 0.29.0 or later."
}

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\Constructive\ReactiveGraspOptimizer.cs" @(
        'Id = "reactive-grasp-prais-ribeiro-2000"',
        "PraisRibeiroReactiveAlphaController",
        "MetaheuristicMechanism.Adaptive",
        "controller.Observe",
        "context.CompleteIteration",
        "MaximumReactiveGraspIterations"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\Constructive\PraisRibeiroReactiveAlphaController.cs" @(
        "_bestObjective / average",
        "average / _bestObjective",
        "_probabilities[i] *= inverse",
        "_distinctObserved == _alphas.Length",
        "strictly positive objective values"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\Constructive\ReactiveGraspParameters.cs" @(
        "AlphaValues",
        "ProbabilityUpdatePeriod",
        "MaximumConstructionSteps",
        "0.0, 0.1, 0.2"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\Constructive\GraspReferences.cs" @(
        "PraisRibeiro2000",
        "10.1287/ijoc.12.3.164.12639"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\Constructive\GraspOptimizer.cs" @(
        "context.CompleteIteration"
    )

Require-Contains `
    "tests\MetaheuristicsPlatform.Tests\ReactiveGraspTests.cs" @(
        "MinimizationRatioUpdateFavorsLowerAverageObjective",
        "MaximizationMirrorRatioFavorsHigherAverageObjective",
        "CanonicalRatioUpdateRejectsZeroOrNegativeObjectives",
        "ReactiveOptimizerUsesCommonIterationStoppingLifecycle",
        "CanonicalGraspNowUsesCommonIterationStoppingLifecycle",
        "StableIdAndRuntimeCatalogExposeReactiveGrasp"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Catalog\MetaheuristicAlgorithmIds.cs" @(
        '"reactive-grasp-prais-ribeiro-2000"'
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Catalog\MetaheuristicCatalog.cs" @(
        '"reactive-grasp-prais-ribeiro-2000"',
        '"constructive-methods"',
        '"10.1287/ijoc.12.3.164.12639"'
    )

Require-Contains `
    "docs\pages\algorithms\reactive-grasp-prais-ribeiro-2000.md" @(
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
        "reactive-grasp-prais-ribeiro-2000",
        "10.1287/ijoc.12.3.164.12639",
        "\f["
    )

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\grasp-catalog.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if (@($catalog.executable).Count -lt 2) {
    throw "Reactive GRASP validation: expected at least two executable GRASP algorithms."
}

$documentationCatalog =
    (Read-Utf8 "docs\algorithm-catalog.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$algorithms =
    @($documentationCatalog.algorithms)

$families =
    @($documentationCatalog.families)

if ($algorithms.Count -lt 21) {
    throw "Reactive GRASP validation: expected at least 21 public algorithms."
}

if ($families.Count -lt 5) {
    throw "Reactive GRASP validation: expected at least 5 family pages."
}

if (@($algorithms | Where-Object id -eq "reactive-grasp-prais-ribeiro-2000").Count -ne 1) {
    throw "Reactive GRASP validation: documentation catalog must expose exactly one Reactive GRASP entry."
}

Require-Contains `
    "README.md" @(
        "public algorithms",
        "### Constructive methods",
        "grasp-feo-resende-1995",
        "reactive-grasp-prais-ribeiro-2000"
    )

Write-Host `
    "Reactive GRASP validation passed: Prais-Ribeiro adaptive alpha probabilities + exact common iteration lifecycle." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
