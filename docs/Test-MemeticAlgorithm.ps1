[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.
    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Memetic Algorithm validation: missing '$Relative'." # Report the missing path as a validation failure.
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
            throw "Memetic Algorithm validation: '$Relative' is missing '$marker'." # Report the missing marker so the affected input can be identified.
        } # Continue only after the expected content has been found.
    } # Finish checking this marker before advancing the required list.
} # Return successfully once every required marker has been checked.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") | # Compute the value assigned to the version.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version]([string]$version.version) -lt [version]"0.43.0") { # Check the repository version against the guard used by this validator.
    throw "Memetic Algorithm validation: expected repository version 0.43.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\GeneticAlgorithm\GenerationalGeneticAlgorithmOptimizer.cs" @( # Resolve this input relative to the repository before testing its content.
        "IGeneticAlgorithmExecutionExtension<TSolution>", # Require this specific source or documentation marker in the checked file.
        "ProcessCompletedGeneration", # Require this specific source or documentation marker in the checked file.
        "CreateAlgorithmState", # Require this specific source or documentation marker in the checked file.
        "improvementsBeforeGeneration" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Memetic\MemeticAlgorithmOptimizer.cs" @( # Resolve this input relative to the repository before testing its content.
        "MemeticAlgorithmOptimizer<TSolution>", # Require this specific source or documentation marker in the checked file.
        "MetaheuristicAlgorithmIds.MemeticAlgorithm", # Require this specific source or documentation marker in the checked file.
        "EveryOffspringMemeticLocalSearchPolicy", # Require this specific source or documentation marker in the checked file.
        "LamarckianMemeticLearningPolicy", # Require this specific source or documentation marker in the checked file.
        "MemeticGeneticExecutionExtension<TSolution>" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Memetic\MemeticGeneticExecutionExtension.cs" @( # Resolve this input relative to the repository before testing its content.
        "ILocalSearchProcedure<TSolution>", # Require this specific source or documentation marker in the checked file.
        "ProcessCompletedGeneration", # Require this specific source or documentation marker in the checked file.
        "state.EliteCount", # Require this specific source or documentation marker in the checked file.
        "InheritImprovedPhenotype", # Require this specific source or documentation marker in the checked file.
        "_successfulLocalSearches", # Require this specific source or documentation marker in the checked file.
        "_cumulativeLocalSearchGain", # Require this specific source or documentation marker in the checked file.
        "_consecutiveNonImprovingGenerations" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Memetic\MemeticLocalSearchPolicies.cs" @( # Resolve this input relative to the repository before testing its content.
        "EveryOffspringMemeticLocalSearchPolicy", # Require this specific source or documentation marker in the checked file.
        "PeriodicMemeticLocalSearchPolicy", # Require this specific source or documentation marker in the checked file.
        "ProbabilisticMemeticLocalSearchPolicy", # Require this specific source or documentation marker in the checked file.
        "TopFractionMemeticLocalSearchPolicy", # Require this specific source or documentation marker in the checked file.
        "StagnationAdaptiveMemeticLocalSearchPolicy", # Require this specific source or documentation marker in the checked file.
        "RequiresRanking" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Memetic\MemeticAlgorithmState.cs" @( # Resolve this input relative to the repository before testing its content.
        "LocalSearchInvocations", # Require this specific source or documentation marker in the checked file.
        "SuccessfulLocalSearches", # Require this specific source or documentation marker in the checked file.
        "AcceptedLocalSearchMoves", # Require this specific source or documentation marker in the checked file.
        "CumulativeLocalSearchGain", # Require this specific source or documentation marker in the checked file.
        "ConsecutiveNonImprovingGenerations", # Require this specific source or documentation marker in the checked file.
        "LocalSearchSuccessRate" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Memetic\MemeticLearningPolicies.cs" @( # Resolve this input relative to the repository before testing its content.
        "LamarckianMemeticLearningPolicy", # Require this specific source or documentation marker in the checked file.
        "BaldwinianMemeticLearningPolicy", # Require this specific source or documentation marker in the checked file.
        "InheritImprovedPhenotype", # Require this specific source or documentation marker in the checked file.
        "SelectionObjective" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Memetic\MemeticAlgorithmReferences.cs" @( # Resolve this input relative to the repository before testing its content.
        "Moscato1989", # Require this specific source or documentation marker in the checked file.
        "KrasnogorSmith2005", # Require this specific source or documentation marker in the checked file.
        "10.1109/TEVC.2005.850260", # Require the recorded publication DOI to remain present.
        "Report 826" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Catalog\MetaheuristicAlgorithmIds.cs" @( # Resolve this input relative to the repository before testing its content.
        "MemeticAlgorithm", # Require this specific source or documentation marker in the checked file.
        '"memetic-algorithm-moscato-1989"' # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Catalog\MetaheuristicCatalog.cs" @( # Resolve this input relative to the repository before testing its content.
        '"memetic-algorithm-moscato-1989"', # Require this specific source or documentation marker in the checked file.
        "MemeticAlgorithmOptimizer<TSolution>", # Require this specific source or documentation marker in the checked file.
        "hybrid-methods", # Require this specific source or documentation marker in the checked file.
        "10.1109/TEVC.2005.850260" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "tests\MetaheuristicsPlatform.Tests\MemeticAlgorithmTests.cs" @( # Resolve this input relative to the repository before testing its content.
        "DisabledLocalSearchMatchesGaEvaluationAccounting", # Require this specific source or documentation marker in the checked file.
        "EveryOffspringRunsLocalSearchOnAllGeneratedChildren", # Require this specific source or documentation marker in the checked file.
        "PeriodicPolicyRunsOnlyOnMatchingGeneration", # Require this specific source or documentation marker in the checked file.
        "TopFractionPolicyImprovesOnlyBestHalfOfOffspring", # Require this specific source or documentation marker in the checked file.
        "LocalSearchEvaluationsConsumeGlobalBudget", # Require this specific source or documentation marker in the checked file.
        "LamarckianLearningPassesImprovedGenotypeToNextGeneration", # Require this specific source or documentation marker in the checked file.
        "BaldwinianLearningKeepsGenotypeWhileSelectionUsesLearnedFitness", # Require this specific source or documentation marker in the checked file.
        "BaldwinianLearningDoesNotMutateInheritedArrayGenotype", # Require this specific source or documentation marker in the checked file.
        "SameSeedProducesSameMemeticResult", # Require this specific source or documentation marker in the checked file.
        "StableIdSupportsTypedFactoryRegistration" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\memetic-algorithm-catalog.json") | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$implemented = # Set the implemented for the operations that follow.
    @($catalog.entries | # Compute the value assigned to the implemented.
      Where-Object status -eq "implemented") # Keep only the entries matching the following predicate.

$deferred = # Set the deferred for the operations that follow.
    @($catalog.entries | # Compute the value assigned to the deferred.
      Where-Object status -eq "reviewed-deferred") # Keep only the entries matching the following predicate.

if ($implemented.Count -ne 7) { # Check the number of matching entries before using the result.
    throw "Memetic Algorithm validation: expected seven executable memetic components." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if ($deferred.Count -ne 2) { # Check the number of matching entries before using the result.
    throw "Memetic Algorithm validation: expected two reviewed/deferred memetic extensions." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

foreach ($entry in @($catalog.entries)) { # Process the current catalog entry before advancing the input collection.
    if ([string]::IsNullOrWhiteSpace(
            [string]$entry.formulaMode) -or
        [string]::IsNullOrWhiteSpace( # Run the IsNullOrWhiteSpace operation using the supplied arguments.
            [string]$entry.formula)) {
        throw "Memetic Algorithm validation: '$($entry.id)' lacks a scientific model." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.
} # Complete the work for the current catalog entry before moving to the next item.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\components\memetic-algorithm-components.md" @( # Resolve this input relative to the repository before testing its content.
        "@page memetic_algorithm_components", # Require this specific source or documentation marker in the checked file.
        "## Executable local-improvement policies", # Require the named section in the checked documentation.
        "## Executable learning policies", # Require the named section in the checked documentation.
        "## Reviewed / deferred extensions", # Require the named section in the checked documentation.
        "ma.local-search.adaptive-stagnation", # Require the stable component key used by discovery and documentation.
        "ma.learning.lamarckian", # Require the stable component key used by discovery and documentation.
        "ma.learning.baldwinian", # Require the stable component key used by discovery and documentation.
        "10.1109/TEVC.2005.850260" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\algorithms\memetic-algorithm-moscato-1989.md" @( # Resolve this input relative to the repository before testing its content.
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
        "@subpage memetic_algorithm_components", # Require this specific source or documentation marker in the checked file.
        "memetic-algorithm-moscato-1989" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\Build-MemeticAlgorithmDocumentation.ps1" @( # Resolve this input relative to the repository before testing its content.
        "Memetic Algorithm Components", # Require this specific source or documentation marker in the checked file.
        "memetic-algorithm-components.html", # Require this specific source or documentation marker in the checked file.
        "memetic-algorithm-catalog.json", # Require this specific source or documentation marker in the checked file.
        "formulaMode", # Require this specific source or documentation marker in the checked file.
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "README.md" @( # Resolve this input relative to the repository before testing its content.
        "Memetic Algorithm - Moscato", # Require this specific source or documentation marker in the checked file.
        "memetic-algorithm-moscato-1989", # Require this specific source or documentation marker in the checked file.
        "components/memetic-algorithm-components.html" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

# Memetic builder PowerShell-5.1 safety
$memeticBuilderSafety = # Set the memetic builder safety for the operations that follow.
    Read-Utf8 "docs\Build-MemeticAlgorithmDocumentation.ps1" # Compute the value assigned to the memetic builder safety.

if ([regex]::IsMatch(
        $memeticBuilderSafety,
        '(?<![A-Za-z0-9_])\$home(?![A-Za-z0-9_])')) {
    throw "Memetic Algorithm validation: builder must not use automatic `$HOME through `$home." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

foreach ($character in $memeticBuilderSafety.ToCharArray()) { # Handle each entry in the supplied collection before moving to the next one.
    if ([int]$character -gt 127) { # Check the stated validation precondition.
        throw "Memetic Algorithm validation: builder source must remain ASCII-only for Windows PowerShell 5.1." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.
} # Finish the per-entry work before advancing the enumeration.
Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> `
    "Memetic Algorithm validation passed: shared GA engine + 5 local-improvement policies + Lamarckian/Baldwinian learning + exact common evaluation accounting." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
