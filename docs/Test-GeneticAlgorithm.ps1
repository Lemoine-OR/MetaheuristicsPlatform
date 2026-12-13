[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.

    if(-not (Test-Path -LiteralPath $path)) { # Check that the required path exists before accessing it.
        throw "Genetic Algorithm validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

function Require-Contains(
    [string]$Relative,
    [string[]]$Markers) {

    $text = Read-Utf8 $Relative # Read the requested source with explicit UTF-8 decoding.

    foreach($marker in $Markers) { # Visit each required marker and report it precisely if absent.
        if(-not $text.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
            throw "Genetic Algorithm validation: '$Relative' is missing '$marker'." # Report the missing marker so the affected input can be identified.
        } # Continue only after the expected content has been found.
    } # Finish checking this marker before advancing the required list.
} # Return successfully once every required marker has been checked.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") | # Compute the value assigned to the version.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if([version]([string]$version.version) -lt [version]"0.41.0") { # Check the repository version against the guard used by this validator.
    throw "Genetic Algorithm validation: expected version 0.41.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Catalog\MetaheuristicAlgorithmIds.cs" @( # Resolve this input relative to the repository before testing its content.
        "genetic-algorithm-generational" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Catalog\MetaheuristicCatalog.cs" @( # Resolve this input relative to the repository before testing its content.
        "genetic-algorithm-generational", # Require this specific source or documentation marker in the checked file.
        "GenerationalGeneticAlgorithmOptimizer<TSolution>", # Require this specific source or documentation marker in the checked file.
        "10.1007/978-3-662-05094-1_3" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\GeneticAlgorithm\GeneticAlgorithmContracts.cs" @( # Resolve this input relative to the repository before testing its content.
        "IGeneticPopulationInitializer", # Require this specific source or documentation marker in the checked file.
        "IGeneticParentSelectionMethod", # Require this specific source or documentation marker in the checked file.
        "IGeneticCrossoverMethod", # Require this specific source or documentation marker in the checked file.
        "IGeneticMutationMethod", # Require this specific source or documentation marker in the checked file.
        "GeneticOffspringPair", # Require this specific source or documentation marker in the checked file.
        "DelegateGeneticPopulationInitializer", # Require this specific source or documentation marker in the checked file.
        "DelegateGeneticCrossoverMethod", # Require this specific source or documentation marker in the checked file.
        "DelegateGeneticMutationMethod" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\GeneticAlgorithm\TournamentGeneticParentSelectionMethod.cs" @( # Resolve this input relative to the repository before testing its content.
        "TournamentSize", # Require this specific source or documentation marker in the checked file.
        "sampling with replacement", # Require this specific source or documentation marker in the checked file.
        "sense.IsBetter" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\GeneticAlgorithm\GenerationalGeneticAlgorithmOptimizer.cs" @( # Resolve this input relative to the repository before testing its content.
        "MetaheuristicAlgorithmIds.GeneticAlgorithm", # Require this specific source or documentation marker in the checked file.
        "CopyElites", # Require this specific source or documentation marker in the checked file.
        "ShouldApply", # Require this specific source or documentation marker in the checked file.
        "CrossoverProbability", # Require this specific source or documentation marker in the checked file.
        "MutationProbability", # Require this specific source or documentation marker in the checked file.
        "MaximumGenerations", # Require this specific source or documentation marker in the checked file.
        "solutionCloner.Clone", # Require this specific source or documentation marker in the checked file.
        "context.CompleteIteration" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\GeneticAlgorithm\GeneticAlgorithmReferences.cs" @( # Resolve this input relative to the repository before testing its content.
        "10.1007/978-3-662-05094-1_3", # Require the recorded publication DOI to remain present.
        "10.1007/BF00175354", # Require the recorded publication DOI to remain present.
        "10.1162/EVCO.1996.4.4.361" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "tests\MetaheuristicsPlatform.Tests\GeneticAlgorithmTests.cs" @( # Resolve this input relative to the repository before testing its content.
        "TournamentSelectionHonorsMinimization", # Require this specific source or documentation marker in the checked file.
        "TournamentSelectionHonorsMaximization", # Require this specific source or documentation marker in the checked file.
        "InitializationStopsAtEvaluationBudgetAndReturnsBest", # Require this specific source or documentation marker in the checked file.
        "ElitismCopiesMembersWithoutReevaluation", # Require this specific source or documentation marker in the checked file.
        "OddPopulationSizeIsFilledExactly", # Require this specific source or documentation marker in the checked file.
        "ZeroCrossoverProbabilitySkipsCrossover", # Require this specific source or documentation marker in the checked file.
        "ZeroMutationProbabilitySkipsMutation", # Require this specific source or documentation marker in the checked file.
        "UnitProbabilitiesInvokeExpectedVariationCounts", # Require this specific source or documentation marker in the checked file.
        "SameSeedProducesSameResult", # Require this specific source or documentation marker in the checked file.
        "PopulationOwnsInitializerSnapshots", # Require this specific source or documentation marker in the checked file.
        "StableIdSupportsTypedFactoryRegistration" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\algorithm-catalog.json") | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$ga =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $catalog.algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object id -eq "genetic-algorithm-generational" # Keep only the entries matching the following predicate.
    ) # Finish collecting the inputs for the next operation.

if($ga.Count -ne 1) { # Check the number of matching entries before using the result.
    throw "Genetic Algorithm validation: expected exactly one canonical catalog entry." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if([string]$ga[0].factoryMode -ne "registration") { # Check the catalog registration mode expected by this validator.
    throw "Genetic Algorithm validation: composed GA must use registration factory mode." # Report an implementation registration mode that differs from the expected contract.
} # Continue only with the expected catalog registration mode.

if([string]$ga[0].doi -ne "10.1007/978-3-662-05094-1_3") { # Check the stated validation precondition.
    throw "Genetic Algorithm validation: principal DOI mismatch." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\algorithms\genetic-algorithm-generational.md" @( # Resolve this input relative to the repository before testing its content.
        "@page genetic_algorithm_generational", # Require this specific source or documentation marker in the checked file.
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
        "genetic-algorithm-generational", # Require this specific source or documentation marker in the checked file.
        "10.1007/978-3-662-05094-1_3", # Require the recorded publication DOI to remain present.
        "10.1007/BF00175354", # Require the recorded publication DOI to remain present.
        "10.1162/EVCO.1996.4.4.361" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> `
    "Genetic Algorithm validation passed: generic fixed-size generational GA + tournament selection + representation-specific crossover/mutation + optional elitism + stable registration ID." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
