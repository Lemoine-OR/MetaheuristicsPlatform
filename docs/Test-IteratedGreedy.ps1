[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
)

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.
    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Iterated Greedy validation: missing '$Relative'."
    }

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
}

function Require-Contains([string]$Relative,[string[]]$Markers) {
    $text = Read-Utf8 $Relative # Read the requested source with explicit UTF-8 decoding.
    foreach($marker in $Markers) {
        if(-not $text.Contains($marker)) {
            throw "Iterated Greedy validation: '$Relative' is missing '$marker'."
        }
    }
}

$version = (Read-Utf8 "version.json") | ConvertFrom-Json
if([version]([string]$version.version) -lt [version]"0.37.0") {
    throw "Iterated Greedy validation: expected version 0.37.0 or later."
}

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\IteratedGreedy\IteratedGreedyContracts.cs" @(
        "IIteratedGreedyDestruction",
        "IIteratedGreedyConstruction",
        "DelegateIteratedGreedyDestruction",
        "DelegateIteratedGreedyConstruction"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\IteratedGreedy\IteratedGreedyAcceptance.cs" @(
        "ImprovingOnlyIteratedGreedyAcceptancePolicy",
        "ConstantTemperatureIteratedGreedyAcceptancePolicy",
        "Math.Exp(-context.Degradation / Temperature)",
        "TrajectoryObjectiveComparison.ComputeDegradation"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\IteratedGreedy\IteratedGreedyOptimizer.cs" @(
        "iterated-greedy-ruiz-stutzle-2007",
        "IIteratedGreedyDestruction",
        "IIteratedGreedyConstruction",
        "ILocalSearchProcedure",
        "_destruction.Destroy",
        "_construction.Reconstruct",
        "context.Evaluate(",
        "candidate,",
        "_acceptance.ShouldAccept",
        "IteratedGreedyReferences.RuizStutzle2007",
        "IteratedGreedyReferences.StutzleRuiz2025"
    )

Require-Contains `
    "tests\MetaheuristicsPlatform.Tests\IteratedGreedyTests.cs" @(
        "DestructionPrecedesReconstructionAndImprovingCandidateIsAccepted",
        "PartialSolutionIsNeverEvaluatedBeforeReconstruction",
        "OptionalLocalSearchRunsOnInitialAndReconstructedSolutions",
        "ConstantTemperatureAcceptanceMirrorsMaximization",
        "StableIdAndCatalogExposeIteratedGreedy"
    )

Require-Contains `
    "docs\pages\algorithms\iterated-greedy-ruiz-stutzle-2007.md" @(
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
        "10.1016/j.ejor.2005.12.009",
        "10.1007/978-3-032-00385-0_10",
        "10.1016/j.omega.2018.03.004",
        "10.1016/j.cie.2017.06.025",
        "10.1016/j.asoc.2020.106629"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Catalog\MetaheuristicAlgorithmIds.cs" @(
        "iterated-greedy-ruiz-stutzle-2007"
    )

$catalog = (Read-Utf8 "docs\algorithm-catalog.json") | ConvertFrom-Json
$entry = @(
    $catalog.algorithms |
    Where-Object { [string]$_.id -eq "iterated-greedy-ruiz-stutzle-2007" }
)

if($entry.Count -ne 1) {
    throw "Iterated Greedy validation: the public catalog entry must be unique."
}

if([string]$entry[0].doi -ne "10.1016/j.ejor.2005.12.009") {
    throw "Iterated Greedy validation: incorrect principal DOI."
}

if(-not [bool]$entry[0].requiresComposition) {
    throw "Iterated Greedy validation: generic destruction/reconstruction requires typed composition."
}

Require-Contains "README.md" @(
    "iterated-greedy-ruiz-stutzle-2007"
)

Write-Host "Iterated Greedy validation passed: generic Ruiz-Stutzle destruction/reconstruction core executable; optional local search and constant-temperature acceptance supported; advanced components may be layered by later releases." -ForegroundColor Green
