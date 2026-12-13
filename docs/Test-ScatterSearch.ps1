[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.

    if(-not (Test-Path -LiteralPath $path)) { # Check that the required path exists before accessing it.
        throw "Scatter Search validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

function Require-Contains([string]$Relative,[string[]]$Markers) { # Define a reusable check for required text in an input file.
    $text = Read-Utf8 $Relative # Read the requested source with explicit UTF-8 decoding.

    foreach($marker in $Markers) { # Visit each required marker and report it precisely if absent.
        if(-not $text.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
            throw "Scatter Search validation: '$Relative' is missing '$marker'." # Report the missing marker so the affected input can be identified.
        } # Continue only after the expected content has been found.
    } # Finish checking this marker before advancing the required list.
} # Return successfully once every required marker has been checked.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") | # Compute the value assigned to the version.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if([version]([string]$version.version) -lt [version]"0.39.0") { # Check the repository version against the guard used by this validator.
    throw "Scatter Search validation: expected version 0.39.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\ScatterSearch\ScatterSearchContracts.cs" @( # Resolve this input relative to the repository before testing its content.
        "IScatterSearchDiversificationGenerationMethod", # Require this specific source or documentation marker in the checked file.
        "IScatterSearchImprovementMethod", # Require this specific source or documentation marker in the checked file.
        "IScatterSearchReferenceSetUpdateMethod", # Require this specific source or documentation marker in the checked file.
        "IScatterSearchSubsetGenerationMethod", # Require this specific source or documentation marker in the checked file.
        "IScatterSearchSolutionCombinationMethod", # Require this specific source or documentation marker in the checked file.
        "IScatterSearchDistance" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\ScatterSearch\ClassicalScatterSearchReferenceSetUpdateMethod.cs" @( # Resolve this input relative to the repository before testing its content.
        "qualityReferenceSetSize", # Require this specific source or documentation marker in the checked file.
        "MinimumDistance", # Require this specific source or documentation marker in the checked file.
        "DuplicateDistanceTolerance", # Require this specific source or documentation marker in the checked file.
        "sense.IsBetter", # Require this specific source or documentation marker in the checked file.
        "solutionCloner.Clone" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\ScatterSearch\PairwiseNewScatterSearchSubsetGenerationMethod.cs" @( # Resolve this input relative to the repository before testing its content.
        "referenceSet[i].IsNew", # Require this specific source or documentation marker in the checked file.
        "referenceSet[j].IsNew", # Require this specific source or documentation marker in the checked file.
        "ScatterSearchSubset" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\ScatterSearch\ScatterSearchOptimizer.cs" @( # Resolve this input relative to the repository before testing its content.
        "scatter-search-marti-laguna-glover-2006", # Require this specific source or documentation marker in the checked file.
        "MetaheuristicSolutionModel.Population", # Require this specific source or documentation marker in the checked file.
        "MetaheuristicFamily.Evolutionary", # Require this specific source or documentation marker in the checked file.
        "MetaheuristicMechanism.MemoryBased", # Require this specific source or documentation marker in the checked file.
        "_diversification.Generate", # Require this specific source or documentation marker in the checked file.
        "_referenceSetUpdate.Initialize", # Require this specific source or documentation marker in the checked file.
        "_subsetGeneration.Generate", # Require this specific source or documentation marker in the checked file.
        "_combination.Combine", # Require this specific source or documentation marker in the checked file.
        "_referenceSetUpdate.TryUpdate", # Require this specific source or documentation marker in the checked file.
        "ReferenceSetStable" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\ScatterSearch\ScatterSearchReferences.cs" @( # Resolve this input relative to the repository before testing its content.
        "Rafael Martí; Manuel Laguna; Fred Glover", # Require this specific source or documentation marker in the checked file.
        "10.1016/j.ejor.2004.08.004", # Require the recorded publication DOI to remain present.
        "10.1007/978-1-4615-0337-8", # Require the recorded publication DOI to remain present.
        "10.1007/978-3-540-39930-8_4" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "tests\MetaheuristicsPlatform.Tests\ScatterSearchTests.cs" @( # Resolve this input relative to the repository before testing its content.
        "InitialReferenceSetBlendsQualityAndMaxMinDiversity", # Require this specific source or documentation marker in the checked file.
        "PairwiseSubsetGenerationUsesAtLeastOneNewReferencePoint", # Require this specific source or documentation marker in the checked file.
        "StrictlyBetterDistinctCandidateReplacesWorstReferencePoint", # Require this specific source or documentation marker in the checked file.
        "ReferenceSetUpdateMirrorsMaximization", # Require this specific source or documentation marker in the checked file.
        "StableReferenceSetTerminatesWithoutBurningMaximumIterations", # Require this specific source or documentation marker in the checked file.
        "NonFiniteDistanceIsRejected", # Require this specific source or documentation marker in the checked file.
        "CombinationAliasingCannotMutateReferenceSetThroughImprovement" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\algorithms\scatter-search-marti-laguna-glover-2006.md" @( # Resolve this input relative to the repository before testing its content.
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
        "scatter-search-marti-laguna-glover-2006", # Require this specific source or documentation marker in the checked file.
        "10.1016/j.ejor.2004.08.004", # Require the recorded publication DOI to remain present.
        "Advanced Scatter Search" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Catalog\MetaheuristicAlgorithmIds.cs" @( # Resolve this input relative to the repository before testing its content.
        'ScatterSearch =', # Require this specific source or documentation marker in the checked file.
        '"scatter-search-marti-laguna-glover-2006"' # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "README.md" @( # Resolve this input relative to the repository before testing its content.
        "Scatter Search", # Require this specific source or documentation marker in the checked file.
        "scatter-search-marti-laguna-glover-2006" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\algorithm-catalog.json") | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entry = # Select the catalog entry associated with this documentation target.
    @($catalog.algorithms | # Compute the value assigned to the entry.
        Where-Object { # Filter the catalog records using their stable identifiers.
            [string]$_.id -eq "scatter-search-marti-laguna-glover-2006"
        }) # Finish assembling the assigned value before the subsequent operations use it.

if($entry.Count -ne 1) { # Check the number of matching entries before using the result.
    throw "Scatter Search validation: expected exactly one algorithm-catalog entry." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if([string]$entry[0].category -ne "evolutionary-methods" -or
   [string]$entry[0].factoryMode -ne "registration" -or
   -not [bool]$entry[0].requiresComposition) {
    throw "Scatter Search validation: catalog classification/factory mode is incorrect." # Report an implementation registration mode that differs from the expected contract.
} # Continue only with the expected catalog registration mode.

Write-Host "Scatter Search validation passed: five-method foundation + quality/diversity RefSet + pairwise-new subset generation + stable composition ID." -ForegroundColor Green # Emit the operation status to the runner log.
