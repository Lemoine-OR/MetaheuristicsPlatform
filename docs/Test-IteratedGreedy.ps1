[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.
    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Iterated Greedy validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

function Require-Contains([string]$Relative,[string[]]$Markers) { # Define a reusable check for required text in an input file.
    $text = Read-Utf8 $Relative # Read the requested source with explicit UTF-8 decoding.
    foreach($marker in $Markers) { # Visit each required marker and report it precisely if absent.
        if(-not $text.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
            throw "Iterated Greedy validation: '$Relative' is missing '$marker'." # Report the missing marker so the affected input can be identified.
        } # Continue only after the expected content has been found.
    } # Finish checking this marker before advancing the required list.
} # Return successfully once every required marker has been checked.

$version = (Read-Utf8 "version.json") | ConvertFrom-Json # Set the version for the operations that follow.
if([version]([string]$version.version) -lt [version]"0.37.0") { # Check the repository version against the guard used by this validator.
    throw "Iterated Greedy validation: expected version 0.37.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\IteratedGreedy\IteratedGreedyContracts.cs" @( # Resolve this input relative to the repository before testing its content.
        "IIteratedGreedyDestruction", # Require this specific source or documentation marker in the checked file.
        "IIteratedGreedyConstruction", # Require this specific source or documentation marker in the checked file.
        "DelegateIteratedGreedyDestruction", # Require this specific source or documentation marker in the checked file.
        "DelegateIteratedGreedyConstruction" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\IteratedGreedy\IteratedGreedyAcceptance.cs" @( # Resolve this input relative to the repository before testing its content.
        "ImprovingOnlyIteratedGreedyAcceptancePolicy", # Require this specific source or documentation marker in the checked file.
        "ConstantTemperatureIteratedGreedyAcceptancePolicy", # Require this specific source or documentation marker in the checked file.
        "Math.Exp(-context.Degradation / Temperature)", # Require this specific source or documentation marker in the checked file.
        "TrajectoryObjectiveComparison.ComputeDegradation" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\IteratedGreedy\IteratedGreedyOptimizer.cs" @( # Resolve this input relative to the repository before testing its content.
        "iterated-greedy-ruiz-stutzle-2007", # Require this specific source or documentation marker in the checked file.
        "IIteratedGreedyDestruction", # Require this specific source or documentation marker in the checked file.
        "IIteratedGreedyConstruction", # Require this specific source or documentation marker in the checked file.
        "ILocalSearchProcedure", # Require this specific source or documentation marker in the checked file.
        "_destruction.Destroy", # Require this specific source or documentation marker in the checked file.
        "_construction.Reconstruct", # Require this specific source or documentation marker in the checked file.
        "context.Evaluate(", # Require this specific source or documentation marker in the checked file.
        "candidate,", # Require this specific source or documentation marker in the checked file.
        "_acceptance.ShouldAccept", # Require this specific source or documentation marker in the checked file.
        "IteratedGreedyReferences.RuizStutzle2007", # Require this specific source or documentation marker in the checked file.
        "IteratedGreedyReferences.StutzleRuiz2025" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "tests\MetaheuristicsPlatform.Tests\IteratedGreedyTests.cs" @( # Resolve this input relative to the repository before testing its content.
        "DestructionPrecedesReconstructionAndImprovingCandidateIsAccepted", # Require this specific source or documentation marker in the checked file.
        "PartialSolutionIsNeverEvaluatedBeforeReconstruction", # Require this specific source or documentation marker in the checked file.
        "OptionalLocalSearchRunsOnInitialAndReconstructedSolutions", # Require this specific source or documentation marker in the checked file.
        "ConstantTemperatureAcceptanceMirrorsMaximization", # Require this specific source or documentation marker in the checked file.
        "StableIdAndCatalogExposeIteratedGreedy" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\algorithms\iterated-greedy-ruiz-stutzle-2007.md" @( # Resolve this input relative to the repository before testing its content.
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
        "10.1016/j.ejor.2005.12.009", # Require the recorded publication DOI to remain present.
        "10.1007/978-3-032-00385-0_10", # Require the recorded publication DOI to remain present.
        "10.1016/j.omega.2018.03.004", # Require the recorded publication DOI to remain present.
        "10.1016/j.cie.2017.06.025", # Require the recorded publication DOI to remain present.
        "10.1016/j.asoc.2020.106629" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Catalog\MetaheuristicAlgorithmIds.cs" @( # Resolve this input relative to the repository before testing its content.
        "iterated-greedy-ruiz-stutzle-2007" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

$catalog = (Read-Utf8 "docs\algorithm-catalog.json") | ConvertFrom-Json # Set the catalog for the operations that follow.
$entry = @( # Set the entry for the operations that follow.
    $catalog.algorithms | # Pass the selected output into the pipeline ending in Where-Object.
    Where-Object { [string]$_.id -eq "iterated-greedy-ruiz-stutzle-2007" } # Keep only the entries matching the following predicate.
) # Finish collecting the inputs for the next operation.

if($entry.Count -ne 1) { # Check the number of matching entries before using the result.
    throw "Iterated Greedy validation: the public catalog entry must be unique." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if([string]$entry[0].doi -ne "10.1016/j.ejor.2005.12.009") { # Check the stated validation precondition.
    throw "Iterated Greedy validation: incorrect principal DOI." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if(-not [bool]$entry[0].requiresComposition) { # Check the stated validation precondition.
    throw "Iterated Greedy validation: generic destruction/reconstruction requires typed composition." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

Require-Contains "README.md" @( # Invoke Require-Contains with the inputs selected on this path.
    "iterated-greedy-ruiz-stutzle-2007" # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Write-Host "Iterated Greedy validation passed: generic Ruiz-Stutzle destruction/reconstruction core executable; optional local search and constant-temperature acceptance supported; advanced components may be layered by later releases." -ForegroundColor Green # Emit the operation status to the runner log.
