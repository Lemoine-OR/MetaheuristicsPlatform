[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
)

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.

    if(-not (Test-Path -LiteralPath $path)) {
        throw "Scatter Search validation: missing '$Relative'."
    }

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
}

function Require-Contains([string]$Relative,[string[]]$Markers) {
    $text = Read-Utf8 $Relative # Read the requested source with explicit UTF-8 decoding.

    foreach($marker in $Markers) {
        if(-not $text.Contains($marker)) {
            throw "Scatter Search validation: '$Relative' is missing '$marker'."
        }
    }
}

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if([version]([string]$version.version) -lt [version]"0.39.0") {
    throw "Scatter Search validation: expected version 0.39.0 or later."
}

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\ScatterSearch\ScatterSearchContracts.cs" @(
        "IScatterSearchDiversificationGenerationMethod",
        "IScatterSearchImprovementMethod",
        "IScatterSearchReferenceSetUpdateMethod",
        "IScatterSearchSubsetGenerationMethod",
        "IScatterSearchSolutionCombinationMethod",
        "IScatterSearchDistance"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\ScatterSearch\ClassicalScatterSearchReferenceSetUpdateMethod.cs" @(
        "qualityReferenceSetSize",
        "MinimumDistance",
        "DuplicateDistanceTolerance",
        "sense.IsBetter",
        "solutionCloner.Clone"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\ScatterSearch\PairwiseNewScatterSearchSubsetGenerationMethod.cs" @(
        "referenceSet[i].IsNew",
        "referenceSet[j].IsNew",
        "ScatterSearchSubset"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\ScatterSearch\ScatterSearchOptimizer.cs" @(
        "scatter-search-marti-laguna-glover-2006",
        "MetaheuristicSolutionModel.Population",
        "MetaheuristicFamily.Evolutionary",
        "MetaheuristicMechanism.MemoryBased",
        "_diversification.Generate",
        "_referenceSetUpdate.Initialize",
        "_subsetGeneration.Generate",
        "_combination.Combine",
        "_referenceSetUpdate.TryUpdate",
        "ReferenceSetStable"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\ScatterSearch\ScatterSearchReferences.cs" @(
        "Rafael Martí; Manuel Laguna; Fred Glover",
        "10.1016/j.ejor.2004.08.004",
        "10.1007/978-1-4615-0337-8",
        "10.1007/978-3-540-39930-8_4"
    )

Require-Contains `
    "tests\MetaheuristicsPlatform.Tests\ScatterSearchTests.cs" @(
        "InitialReferenceSetBlendsQualityAndMaxMinDiversity",
        "PairwiseSubsetGenerationUsesAtLeastOneNewReferencePoint",
        "StrictlyBetterDistinctCandidateReplacesWorstReferencePoint",
        "ReferenceSetUpdateMirrorsMaximization",
        "StableReferenceSetTerminatesWithoutBurningMaximumIterations",
        "NonFiniteDistanceIsRejected",
        "CombinationAliasingCannotMutateReferenceSetThroughImprovement"
    )

Require-Contains `
    "docs\pages\algorithms\scatter-search-marti-laguna-glover-2006.md" @(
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
        "scatter-search-marti-laguna-glover-2006",
        "10.1016/j.ejor.2004.08.004",
        "Advanced Scatter Search"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Catalog\MetaheuristicAlgorithmIds.cs" @(
        'ScatterSearch =',
        '"scatter-search-marti-laguna-glover-2006"'
    )

Require-Contains `
    "README.md" @(
        "Scatter Search",
        "scatter-search-marti-laguna-glover-2006"
    )

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\algorithm-catalog.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entry = # Select the catalog entry associated with this documentation target.
    @($catalog.algorithms |
        Where-Object {
            [string]$_.id -eq "scatter-search-marti-laguna-glover-2006"
        })

if($entry.Count -ne 1) {
    throw "Scatter Search validation: expected exactly one algorithm-catalog entry."
}

if([string]$entry[0].category -ne "evolutionary-methods" -or
   [string]$entry[0].factoryMode -ne "registration" -or
   -not [bool]$entry[0].requiresComposition) {
    throw "Scatter Search validation: catalog classification/factory mode is incorrect."
}

Write-Host "Scatter Search validation passed: five-method foundation + quality/diversity RefSet + pairwise-new subset generation + stable composition ID." -ForegroundColor Green
