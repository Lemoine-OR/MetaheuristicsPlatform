[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.
    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "GRASP Path Relinking validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
    return [System.IO.File]::ReadAllText($path, [System.Text.Encoding]::UTF8) # Return the stated value or end the helper on this control path.
} # Return to the caller after decoding the requested file.

function Require-Contains([string]$Relative, [string[]]$Markers) { # Define a reusable check for required text in an input file.
    $text = Read-Utf8 $Relative # Read the requested source with explicit UTF-8 decoding.
    foreach ($marker in $Markers) { # Visit each required marker and report it precisely if absent.
        if (-not $text.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
            throw "GRASP Path Relinking validation: '$Relative' is missing '$marker'." # Report the missing marker so the affected input can be identified.
        } # Continue only after the expected content has been found.
    } # Finish checking this marker before advancing the required list.
} # Return successfully once every required marker has been checked.

$version = (Read-Utf8 "version.json") | ConvertFrom-Json # Set the version for the operations that follow.
if ([version]([string]$version.version) -lt [version]"0.32.0") { # Check the repository version against the guard used by this validator.
    throw "GRASP Path Relinking validation: expected repository version 0.32.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Constructive\AdvancedPathRelinkingProcedure.cs" @( # Resolve this input relative to the repository before testing its content.
        "IAdvancedPathRelinkingProcedure<TSolution>", # Require this specific source or documentation marker in the checked file.
        "PathRelinkingDirectionStrategy.Backward", # Require this specific source or documentation marker in the checked file.
        "PathRelinkingDirectionStrategy.BackAndForward", # Require this specific source or documentation marker in the checked file.
        "PathRelinkingDirectionStrategy.Mixed", # Require this specific source or documentation marker in the checked file.
        "PathRelinkingMoveSelectionStrategy.GreedyRandomizedAdaptive", # Require this specific source or documentation marker in the checked file.
        "ArrayPool<CandidateProbe>", # Require this specific source or documentation marker in the checked file.
        "RegisterExternalProbeEvaluation", # Require this specific source or documentation marker in the checked file.
        "PromoteOwnedExternalProbeSnapshot", # Require this specific source or documentation marker in the checked file.
        "PathRelinkingTruncatedFractionCompleted" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Constructive\EvolutionaryPathRelinkingProcedure.cs" @( # Resolve this input relative to the repository before testing its content.
        "EvolutionaryPathRelinkingResult<TSolution>", # Require this specific source or documentation marker in the checked file.
        "for (int firstIndex = 0;", # Require this specific source or documentation marker in the checked file.
        "for (int secondIndex = firstIndex + 1;", # Require this specific source or documentation marker in the checked file.
        "CreateEmptySibling", # Require this specific source or documentation marker in the checked file.
        "TryAddEvolutionary", # Require this specific source or documentation marker in the checked file.
        "_localSearch.Improve", # Require this specific source or documentation marker in the checked file.
        "EvolutionaryPathRelinkingConverged", # Require this specific source or documentation marker in the checked file.
        "MaximumEvolutionaryPathRelinkingGenerations" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Constructive\EliteSolutionPool.cs" @( # Resolve this input relative to the repository before testing its content.
        "TryAddEvolutionary", # Require this specific source or documentation marker in the checked file.
        "improvesBest", # Require this specific source or documentation marker in the checked file.
        "improvesWorst", # Require this specific source or documentation marker in the checked file.
        "replacementIndex", # Require this specific source or documentation marker in the checked file.
        "closestDistance", # Require this specific source or documentation marker in the checked file.
        "TryGetBest", # Require this specific source or documentation marker in the checked file.
        "GetAt", # Require this specific source or documentation marker in the checked file.
        "CreateEmptySibling" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Constructive\GraspPathRelinkingParameters.cs" @( # Resolve this input relative to the repository before testing its content.
        "EvolutionaryPathRelinkingEnabled", # Require this specific source or documentation marker in the checked file.
        "MaximumEvolutionaryGenerations", # Require this specific source or documentation marker in the checked file.
        "MaximumEvolutionaryPathSteps", # Require this specific source or documentation marker in the checked file.
        "ImproveEvolutionaryOffspring", # Require this specific source or documentation marker in the checked file.
        "EvolutionaryPathDirection", # Require this specific source or documentation marker in the checked file.
        "PathRelinkingDirectionStrategy.Mixed", # Require this specific source or documentation marker in the checked file.
        "EvolutionaryPathMoveSelection", # Require this specific source or documentation marker in the checked file.
        "PathRelinkingMoveSelectionStrategy.GreedyRandomizedAdaptive", # Require this specific source or documentation marker in the checked file.
        "CreateEvolutionaryPathRelinkingExecutionOptions" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Constructive\GraspPathRelinkingOptimizer.cs" @( # Resolve this input relative to the repository before testing its content.
        'Id = "grasp-path-relinking"', # Require this specific source or documentation marker in the checked file.
        "EvolutionaryPathRelinkingProcedure<TSolution>", # Require this specific source or documentation marker in the checked file.
        "EvolutionaryPathRelinkingEnabled", # Require this specific source or documentation marker in the checked file.
        "evolutionaryProcedure.Evolve", # Require this specific source or documentation marker in the checked file.
        "ResendeWerneck2004", # Require this specific source or documentation marker in the checked file.
        "ResendeMartiGallegoDuarte2010", # Require this specific source or documentation marker in the checked file.
        "EvolutionaryGenerationsCompleted" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Catalog\MetaheuristicCatalog.cs" @( # Resolve this input relative to the repository before testing its content.
        "optional EvPR adds O(E^2*C_PR)", # Require this specific source or documentation marker in the checked file.
        "Resende & Werneck (2004)", # Require this specific source or documentation marker in the checked file.
        "Resende, Marti, Gallego & Duarte (2010)", # Require this specific source or documentation marker in the checked file.
        "EvolutionaryPathRelinkingProcedure<TSolution>" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "tests\MetaheuristicsPlatform.Tests\GraspPathRelinkingTests.cs" @( # Resolve this input relative to the repository before testing its content.
        "EvolutionaryAdmissionReplacesClosestDominatedElite", # Require this specific source or documentation marker in the checked file.
        "EvolutionaryAllPairsFindsInteriorImprovement", # Require this specific source or documentation marker in the checked file.
        "OptimizerRunsEvolutionaryPathRelinkingPostOptimization", # Require this specific source or documentation marker in the checked file.
        "EvolutionaryParametersRejectInvalidGenerationAndPathLimits", # Require this specific source or documentation marker in the checked file.
        "DescriptorCarriesResendeWerneckEvolutionaryReference" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

$catalog = (Read-Utf8 "docs\path-relinking-strategy-catalog.json") | ConvertFrom-Json # Set the catalog for the operations that follow.

if (@($catalog.implemented).Count -ne 7) { # Check the number of matching entries before using the result.
    throw "GRASP Path Relinking validation: expected 7 implemented strategy entries." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if (@($catalog.reviewedDeferred).Count -ne 0) { # Check the number of matching entries before using the result.
    throw "GRASP Path Relinking validation: no Path Relinking strategy should remain deferred in v0.32.0." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

$evolutionary = # Set the evolutionary for the operations that follow.
    @($catalog.implemented | # Compute the value assigned to the evolutionary.
      Where-Object id -eq "pr.evolutionary") # Keep only the entries matching the following predicate.

if ($evolutionary.Count -ne 1 -or
    [string]$evolutionary[0].formulaMode -ne "math") {
    throw "GRASP Path Relinking validation: pr.evolutionary must be an implemented mathematical component." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

foreach ($entry in @($catalog.implemented)) { # Process the current catalog entry before advancing the input collection.
    if ([string]::IsNullOrWhiteSpace([string]$entry.formula) -or
        [string]$entry.formulaMode -ne "math") {
        throw "GRASP Path Relinking validation: implemented entry '$($entry.id)' lacks a mathematical model." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.
} # Complete the work for the current catalog entry before moving to the next item.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\components\path-relinking-strategies.md" @( # Resolve this input relative to the repository before testing its content.
        "@page path_relinking_strategies", # Require this specific source or documentation marker in the checked file.
        "## Evolutionary path relinking", # Require the named section in the checked documentation.
        "all unordered pairs", # Require this specific source or documentation marker in the checked file.
        "TryAddEvolutionary", # Require this specific source or documentation marker in the checked file.
        "10.1023/B:HEUR.0000019986.96257.50", # Require the recorded publication DOI to remain present.
        "10.1016/j.cor.2008.05.011", # Require the recorded publication DOI to remain present.
        "10.1007/s10732-011-9167-1", # Require the recorded publication DOI to remain present.
        "\f[" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\algorithms\grasp-path-relinking.md" @( # Resolve this input relative to the repository before testing its content.
        "EvolutionaryPathRelinkingProcedure", # Require this specific source or documentation marker in the checked file.
        "EvolutionaryPathRelinkingEnabled", # Require this specific source or documentation marker in the checked file.
        "MaximumEvolutionaryGenerations", # Require this specific source or documentation marker in the checked file.
        "EvolutionaryPathDirection", # Require this specific source or documentation marker in the checked file.
        "EvolutionaryPathMoveSelection", # Require this specific source or documentation marker in the checked file.
        "EvolutionaryGenerationsCompleted", # Require this specific source or documentation marker in the checked file.
        "@subpage path_relinking_strategies", # Require this specific source or documentation marker in the checked file.
        "10.1023/B:HEUR.0000019986.96257.50" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\Build-PathRelinkingStrategyDocumentation.ps1" @( # Resolve this input relative to the repository before testing its content.
        "Seven executable path-relinking strategies", # Require this specific source or documentation marker in the checked file.
        "generational evolutionary PR", # Require this specific source or documentation marker in the checked file.
        "formulaMode", # Require this specific source or documentation marker in the checked file.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "README.md" @( # Resolve this input relative to the repository before testing its content.
        "7 executable strategies", # Require this specific source or documentation marker in the checked file.
        "generational Evolutionary Path Relinking" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> `
    "GRASP Path Relinking validation passed: 6 pairwise/path policies + generational Evolutionary Path Relinking executable." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.