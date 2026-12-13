[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.

    if(-not (Test-Path -LiteralPath $path)) { # Check that the required path exists before accessing it.
        throw "Advanced Genetic Algorithm validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

function Require-Contains([string]$Relative,[string[]]$Markers) { # Define a reusable check for required text in an input file.
    $text = Read-Utf8 $Relative # Read the requested source with explicit UTF-8 decoding.

    foreach($marker in $Markers) { # Visit each required marker and report it precisely if absent.
        if(-not $text.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
            throw "Advanced Genetic Algorithm validation: '$Relative' is missing '$marker'." # Report the missing marker so the affected input can be identified.
        } # Continue only after the expected content has been found.
    } # Finish checking this marker before advancing the required list.
} # Return successfully once every required marker has been checked.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") | # Compute the value assigned to the version.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if([version]([string]$version.version) -lt [version]"0.42.0") { # Check the repository version against the guard used by this validator.
    throw "Advanced Genetic Algorithm validation: expected version 0.42.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\GeneticAlgorithm\GeneticAlgorithmComponentIds.cs" @( # Resolve this input relative to the repository before testing its content.
        "ga.selection.tournament", # Require the stable component key used by discovery and documentation.
        "ga.selection.truncation", # Require the stable component key used by discovery and documentation.
        "ga.selection.linear-ranking", # Require the stable component key used by discovery and documentation.
        "ga.selection.exponential-ranking", # Require the stable component key used by discovery and documentation.
        "ga.selection.fitness-proportionate-explicit-weights", # Require the stable component key used by discovery and documentation.
        "ga.crossover.one-point", # Require the stable component key used by discovery and documentation.
        "ga.crossover.two-point", # Require the stable component key used by discovery and documentation.
        "ga.crossover.uniform", # Require the stable component key used by discovery and documentation.
        "ga.crossover.pmx", # Require the stable component key used by discovery and documentation.
        "ga.crossover.ox1", # Require the stable component key used by discovery and documentation.
        "ga.crossover.sbx-bounded", # Require the stable component key used by discovery and documentation.
        "ga.mutation.bit-flip", # Require the stable component key used by discovery and documentation.
        "ga.mutation.integer-random-reset", # Require the stable component key used by discovery and documentation.
        "ga.mutation.swap", # Require the stable component key used by discovery and documentation.
        "ga.mutation.inversion", # Require the stable component key used by discovery and documentation.
        "ga.mutation.gaussian-bounded", # Require the stable component key used by discovery and documentation.
        "ga.mutation.polynomial-bounded", # Require the stable component key used by discovery and documentation.
        "ga.replacement.generational-elitist", # Require the stable component key used by discovery and documentation.
        "ga.replacement.steady-state" # Require the stable component key used by discovery and documentation.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\GeneticAlgorithm\AdvancedGeneticSelectionMethods.cs" @( # Resolve this input relative to the repository before testing its content.
        "TruncationGeneticParentSelectionMethod", # Require this specific source or documentation marker in the checked file.
        "LinearRankingGeneticParentSelectionMethod", # Require this specific source or documentation marker in the checked file.
        "ExponentialRankingGeneticParentSelectionMethod", # Require this specific source or documentation marker in the checked file.
        "ExplicitFitnessProportionateGeneticParentSelectionMethod", # Require this specific source or documentation marker in the checked file.
        "RankBestFirst", # Require this specific source or documentation marker in the checked file.
        "SampleWeights" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\GeneticAlgorithm\SequenceGeneticCrossoverMethods.cs" @( # Resolve this input relative to the repository before testing its content.
        "OnePointGeneticCrossoverMethod", # Require this specific source or documentation marker in the checked file.
        "TwoPointGeneticCrossoverMethod", # Require this specific source or documentation marker in the checked file.
        "UniformGeneticCrossoverMethod", # Require this specific source or documentation marker in the checked file.
        "ExchangeProbability" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\GeneticAlgorithm\PermutationGeneticCrossoverMethods.cs" @( # Resolve this input relative to the repository before testing its content.
        "PartiallyMappedGeneticCrossoverMethod", # Require this specific source or documentation marker in the checked file.
        "OrderGeneticCrossoverMethod", # Require this specific source or documentation marker in the checked file.
        "unique alleles", # Require this specific source or documentation marker in the checked file.
        "SetEquals" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\GeneticAlgorithm\RealGeneticCrossoverMethods.cs" @( # Resolve this input relative to the repository before testing its content.
        "BoundedSimulatedBinaryGeneticCrossoverMethod", # Require this specific source or documentation marker in the checked file.
        "DistributionIndex", # Require this specific source or documentation marker in the checked file.
        "PerVariableCrossoverProbability", # Require this specific source or documentation marker in the checked file.
        "Math.Clamp" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\GeneticAlgorithm\GeneticMutationMethods.cs" @( # Resolve this input relative to the repository before testing its content.
        "BitFlipGeneticMutationMethod", # Require this specific source or documentation marker in the checked file.
        "IntegerRandomResetGeneticMutationMethod", # Require this specific source or documentation marker in the checked file.
        "SwapGeneticMutationMethod", # Require this specific source or documentation marker in the checked file.
        "InversionGeneticMutationMethod", # Require this specific source or documentation marker in the checked file.
        "BoundedGaussianGeneticMutationMethod", # Require this specific source or documentation marker in the checked file.
        "BoundedPolynomialGeneticMutationMethod", # Require this specific source or documentation marker in the checked file.
        "NextStandardNormal" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\GeneticAlgorithm\AdvancedGeneticAlgorithmReferences.cs" @( # Resolve this input relative to the repository before testing its content.
        "10.1016/B978-0-08-050684-5.50008-2", # Require the recorded publication DOI to remain present.
        "Uniform Crossover in Genetic Algorithms", # Require this specific source or documentation marker in the checked file.
        "10.5555/645512.657265", # Require the recorded publication DOI to remain present.
        "A Study of Reproduction in Generational and Steady-State Genetic Algorithms", # Require this specific source or documentation marker in the checked file.
        "10.1016/B978-0-08-050684-5.50009-4", # Require the recorded publication DOI to remain present.
        "10.5555/645511.657095", # Require the recorded publication DOI to remain present.
        "10.5555/1625135.1625164", # Require the recorded publication DOI to remain present.
        "Simulated Binary Crossover for Continuous Search Space", # Require this specific source or documentation marker in the checked file.
        "10.1109/4235.996017", # Require the recorded publication DOI to remain present.
        "10.1504/IJAISC.2014.059280" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "tests\MetaheuristicsPlatform.Tests\AdvancedGeneticAlgorithmTests.cs" @( # Resolve this input relative to the repository before testing its content.
        "ComponentIdsAreStableAndDistinct", # Require this specific source or documentation marker in the checked file.
        "TruncationSelectionHonorsMinimization", # Require this specific source or documentation marker in the checked file.
        "LinearRankingSupportsMaximization", # Require this specific source or documentation marker in the checked file.
        "ExplicitFitnessProportionateRejectsInvalidWeights", # Require this specific source or documentation marker in the checked file.
        "PmxPreservesPermutationAndCopiedSegment", # Require this specific source or documentation marker in the checked file.
        "OrderCrossoverPreservesPermutationAndSegment", # Require this specific source or documentation marker in the checked file.
        "BoundedSbxKeepsChildrenInsideBounds", # Require the named verification or contract marker in the checked file.
        "IntegerRandomResetStaysInsideBoundsAndChangesSelectedGene", # Require this specific source or documentation marker in the checked file.
        "IntegerRandomResetRejectsIntervalWiderThanRandomContract", # Require this specific source or documentation marker in the checked file.
        "BoundedGaussianMutationProjectsToBounds", # Require the named verification or contract marker in the checked file.
        "BoundedPolynomialMutationStaysInsideBounds", # Require the named verification or contract marker in the checked file.
        "AdvancedReferencesKeepVerifiedDoisAndExplicitNulls" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\advanced-genetic-algorithm-catalog.json") | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entries = @($catalog.entries) # Collect the entries for the next processing step.
$implemented = @($entries | Where-Object status -eq "implemented") # Set the implemented for the operations that follow.
$deferred = @($entries | Where-Object status -eq "reviewed/deferred") # Set the deferred for the operations that follow.

if($implemented.Count -ne 18) { # Check the number of matching entries before using the result.
    throw "Advanced Genetic Algorithm validation: expected exactly 18 implemented component entries." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if($deferred.Count -ne 1 -or
   [string]$deferred[0].id -ne "ga.replacement.steady-state") {
    throw "Advanced Genetic Algorithm validation: steady-state must be the unique reviewed/deferred entry." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if([string]$catalog.algorithmId -ne "genetic-algorithm-generational" -or
   [int]$catalog.publicAlgorithmCountDelta -ne 0) {
    throw "Advanced Genetic Algorithm validation: canonical public GA identity changed." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$ids = @($entries | ForEach-Object { [string]$_.id }) # Set the ids for the operations that follow.

if(@($ids | Select-Object -Unique).Count -ne $ids.Count) { # Check the number of matching entries before using the result.
    throw "Advanced Genetic Algorithm validation: duplicate component ID." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

foreach($id in $ids) { # Process the current stable identifier before advancing the input collection.
    if(-not $id.StartsWith("ga.")) { # Check the stated validation precondition.
        throw "Advanced Genetic Algorithm validation: non-ga component ID '$id'." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.
} # Complete the work for the current stable identifier before moving to the next item.

$fitnessProportionate = # Set the fitness proportionate for the operations that follow.
    @($entries | Where-Object id -eq "ga.selection.fitness-proportionate-explicit-weights") # Compute the value assigned to the fitness proportionate.

if($fitnessProportionate.Count -ne 1 -or
   [string]$fitnessProportionate[0].reference -ne "Goldberg & Deb (1991)" -or
   [string]$fitnessProportionate[0].doi -ne "10.1016/B978-0-08-050684-5.50008-2") {
    throw "Advanced Genetic Algorithm validation: fitness-proportionate selection provenance mismatch." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

$steadyState = # Set the steady state for the operations that follow.
    @($entries | Where-Object id -eq "ga.replacement.steady-state") # Compute the value assigned to the steady state.

if($steadyState.Count -ne 1 -or
   [string]$steadyState[0].reference -ne "Syswerda (1991)" -or
   [string]$steadyState[0].doi -ne "10.1016/B978-0-08-050684-5.50009-4") {
    throw "Advanced Genetic Algorithm validation: steady-state lifecycle provenance mismatch." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\components\advanced-genetic-algorithm-operators.md" @( # Resolve this input relative to the repository before testing its content.
        "@page advanced_genetic_algorithm_operators", # Require this specific source or documentation marker in the checked file.
        "ga.selection.linear-ranking", # Require the stable component key used by discovery and documentation.
        "ga.crossover.pmx", # Require the stable component key used by discovery and documentation.
        "ga.crossover.ox1", # Require the stable component key used by discovery and documentation.
        "ga.crossover.sbx-bounded", # Require the stable component key used by discovery and documentation.
        "ga.mutation.polynomial-bounded", # Require the stable component key used by discovery and documentation.
        "ga.replacement.steady-state", # Require the stable component key used by discovery and documentation.
        "10.1162/EVCO.1996.4.4.361", # Require the recorded publication DOI to remain present.
        "10.5555/645512.657265", # Require the recorded publication DOI to remain present.
        "10.1016/B978-0-08-050684-5.50009-4", # Require the recorded publication DOI to remain present.
        "10.1109/4235.996017", # Require the recorded publication DOI to remain present.
        "10.1504/IJAISC.2014.059280", # Require the recorded publication DOI to remain present.
        "No DOI is asserted" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\Build-AdvancedGeneticAlgorithmDocumentation.ps1" @( # Resolve this input relative to the repository before testing its content.
        "Advanced Genetic Algorithm Operators", # Require this specific source or documentation marker in the checked file.
        "advanced-genetic-algorithm-operators.html", # Require this specific source or documentation marker in the checked file.
        "advanced-genetic-algorithm-catalog.json", # Require this specific source or documentation marker in the checked file.
        "formulaMode", # Require this specific source or documentation marker in the checked file.
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\algorithms\genetic-algorithm-generational.md" @( # Resolve this input relative to the repository before testing its content.
        "@subpage advanced_genetic_algorithm_operators" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

$algorithmCatalog = # Set the algorithm catalog for the operations that follow.
    (Read-Utf8 "docs\algorithm-catalog.json") | # Compute the value assigned to the algorithm catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$gaEntries = # Collect the ga entries for the next processing step.
    @($algorithmCatalog.algorithms | # Compute the value assigned to the ga entries.
      Where-Object id -eq "genetic-algorithm-generational") # Keep only the entries matching the following predicate.

if($gaEntries.Count -ne 1) { # Check the number of matching entries before using the result.
    throw "Advanced Genetic Algorithm validation: canonical GA public catalog entry count changed." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> `
    "Advanced Genetic Algorithm validation passed: 18 executable ga.* components + steady-state replacement reviewed/deferred; canonical public GA ID unchanged." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
