[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
)

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.
    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Memetic Algorithm validation: missing '$Relative'."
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
            throw "Memetic Algorithm validation: '$Relative' is missing '$marker'."
        }
    }
}

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version]([string]$version.version) -lt [version]"0.43.0") {
    throw "Memetic Algorithm validation: expected repository version 0.43.0 or later."
}

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\GeneticAlgorithm\GenerationalGeneticAlgorithmOptimizer.cs" @(
        "IGeneticAlgorithmExecutionExtension<TSolution>",
        "ProcessCompletedGeneration",
        "CreateAlgorithmState",
        "improvementsBeforeGeneration"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\Memetic\MemeticAlgorithmOptimizer.cs" @(
        "MemeticAlgorithmOptimizer<TSolution>",
        "MetaheuristicAlgorithmIds.MemeticAlgorithm",
        "EveryOffspringMemeticLocalSearchPolicy",
        "LamarckianMemeticLearningPolicy",
        "MemeticGeneticExecutionExtension<TSolution>"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\Memetic\MemeticGeneticExecutionExtension.cs" @(
        "ILocalSearchProcedure<TSolution>",
        "ProcessCompletedGeneration",
        "state.EliteCount",
        "InheritImprovedPhenotype",
        "_successfulLocalSearches",
        "_cumulativeLocalSearchGain",
        "_consecutiveNonImprovingGenerations"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\Memetic\MemeticLocalSearchPolicies.cs" @(
        "EveryOffspringMemeticLocalSearchPolicy",
        "PeriodicMemeticLocalSearchPolicy",
        "ProbabilisticMemeticLocalSearchPolicy",
        "TopFractionMemeticLocalSearchPolicy",
        "StagnationAdaptiveMemeticLocalSearchPolicy",
        "RequiresRanking"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\Memetic\MemeticAlgorithmState.cs" @(
        "LocalSearchInvocations",
        "SuccessfulLocalSearches",
        "AcceptedLocalSearchMoves",
        "CumulativeLocalSearchGain",
        "ConsecutiveNonImprovingGenerations",
        "LocalSearchSuccessRate"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\Memetic\MemeticLearningPolicies.cs" @(
        "LamarckianMemeticLearningPolicy",
        "BaldwinianMemeticLearningPolicy",
        "InheritImprovedPhenotype",
        "SelectionObjective"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\Memetic\MemeticAlgorithmReferences.cs" @(
        "Moscato1989",
        "KrasnogorSmith2005",
        "10.1109/TEVC.2005.850260",
        "Report 826"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Catalog\MetaheuristicAlgorithmIds.cs" @(
        "MemeticAlgorithm",
        '"memetic-algorithm-moscato-1989"'
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Catalog\MetaheuristicCatalog.cs" @(
        '"memetic-algorithm-moscato-1989"',
        "MemeticAlgorithmOptimizer<TSolution>",
        "hybrid-methods",
        "10.1109/TEVC.2005.850260"
    )

Require-Contains `
    "tests\MetaheuristicsPlatform.Tests\MemeticAlgorithmTests.cs" @(
        "DisabledLocalSearchMatchesGaEvaluationAccounting",
        "EveryOffspringRunsLocalSearchOnAllGeneratedChildren",
        "PeriodicPolicyRunsOnlyOnMatchingGeneration",
        "TopFractionPolicyImprovesOnlyBestHalfOfOffspring",
        "LocalSearchEvaluationsConsumeGlobalBudget",
        "LamarckianLearningPassesImprovedGenotypeToNextGeneration",
        "BaldwinianLearningKeepsGenotypeWhileSelectionUsesLearnedFitness",
        "BaldwinianLearningDoesNotMutateInheritedArrayGenotype",
        "SameSeedProducesSameMemeticResult",
        "StableIdSupportsTypedFactoryRegistration"
    )

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\memetic-algorithm-catalog.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$implemented =
    @($catalog.entries |
      Where-Object status -eq "implemented")

$deferred =
    @($catalog.entries |
      Where-Object status -eq "reviewed-deferred")

if ($implemented.Count -ne 7) {
    throw "Memetic Algorithm validation: expected seven executable memetic components."
}

if ($deferred.Count -ne 2) {
    throw "Memetic Algorithm validation: expected two reviewed/deferred memetic extensions."
}

foreach ($entry in @($catalog.entries)) {
    if ([string]::IsNullOrWhiteSpace(
            [string]$entry.formulaMode) -or
        [string]::IsNullOrWhiteSpace(
            [string]$entry.formula)) {
        throw "Memetic Algorithm validation: '$($entry.id)' lacks a scientific model."
    }
}

Require-Contains `
    "docs\pages\components\memetic-algorithm-components.md" @(
        "@page memetic_algorithm_components",
        "## Executable local-improvement policies",
        "## Executable learning policies",
        "## Reviewed / deferred extensions",
        "ma.local-search.adaptive-stagnation",
        "ma.learning.lamarckian",
        "ma.learning.baldwinian",
        "10.1109/TEVC.2005.850260"
    )

Require-Contains `
    "docs\pages\algorithms\memetic-algorithm-moscato-1989.md" @(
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
        "@subpage memetic_algorithm_components",
        "memetic-algorithm-moscato-1989"
    )

Require-Contains `
    "docs\Build-MemeticAlgorithmDocumentation.ps1" @(
        "Memetic Algorithm Components",
        "memetic-algorithm-components.html",
        "memetic-algorithm-catalog.json",
        "formulaMode",
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    )

Require-Contains `
    "README.md" @(
        "Memetic Algorithm - Moscato",
        "memetic-algorithm-moscato-1989",
        "components/memetic-algorithm-components.html"
    )

# Memetic builder PowerShell-5.1 safety
$memeticBuilderSafety =
    Read-Utf8 "docs\Build-MemeticAlgorithmDocumentation.ps1"

if ([regex]::IsMatch(
        $memeticBuilderSafety,
        '(?<![A-Za-z0-9_])\$home(?![A-Za-z0-9_])')) {
    throw "Memetic Algorithm validation: builder must not use automatic `$HOME through `$home."
}

foreach ($character in $memeticBuilderSafety.ToCharArray()) {
    if ([int]$character -gt 127) {
        throw "Memetic Algorithm validation: builder source must remain ASCII-only for Windows PowerShell 5.1."
    }
}
Write-Host `
    "Memetic Algorithm validation passed: shared GA engine + 5 local-improvement policies + Lamarckian/Baldwinian learning + exact common evaluation accounting." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
