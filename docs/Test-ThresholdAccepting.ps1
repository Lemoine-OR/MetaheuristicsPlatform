[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.

    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Threshold Accepting validation: missing '$Relative'." # Report the missing path as a validation failure.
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
            throw "Threshold Accepting validation: '$Relative' is missing '$marker'." # Report the missing marker so the affected input can be identified.
        } # Continue only after the expected content has been found.
    } # Finish checking this marker before advancing the required list.
} # Return successfully once every required marker has been checked.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") | # Compute the value assigned to the version.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version]([string]$version.version) -lt [version]"0.33.0") { # Check the repository version against the guard used by this validator.
    throw "Threshold Accepting validation: expected repository version 0.33.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\TA\ThresholdAcceptancePolicy.cs" @( # Resolve this input relative to the repository before testing its content.
        "ITrajectoryAcceptancePolicy", # Require this specific source or documentation marker in the checked file.
        "TrajectoryTransitionQuality.Worsening", # Require this specific source or documentation marker in the checked file.
        "ComputeDegradation", # Require this specific source or documentation marker in the checked file.
        "degradation <=", # Require this specific source or documentation marker in the checked file.
        "Threshold" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\TA\ThresholdAcceptingSchedules.cs" @( # Resolve this input relative to the repository before testing its content.
        "LinearThresholdSchedule", # Require this specific source or documentation marker in the checked file.
        "GeometricThresholdSchedule", # Require this specific source or documentation marker in the checked file.
        "ExplicitThresholdSchedule", # Require this specific source or documentation marker in the checked file.
        "non-increasing", # Require this specific source or documentation marker in the checked file.
        "IThresholdAcceptingSchedule" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\TA\ThresholdAcceptingOptimizer.cs" @( # Resolve this input relative to the repository before testing its content.
        'Id =', # Require this specific source or documentation marker in the checked file.
        '"threshold-accepting-dueck-scheuer-1990"', # Require this specific source or documentation marker in the checked file.
        "ReversibleTrajectoryStepExecutor", # Require this specific source or documentation marker in the checked file.
        "TrajectoryStepEvaluationAccounting.RegisterVisitedStep", # Require this specific source or documentation marker in the checked file.
        "TransitionsPerThresholdLevel", # Require this specific source or documentation marker in the checked file.
        "MinimumThreshold", # Require this specific source or documentation marker in the checked file.
        "10.1016/0021-9991(90)90201-B" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Trajectory\TrajectoryStepEvaluationAccounting.cs" @( # Resolve this input relative to the repository before testing its content.
        "RegisterExternalProbeEvaluation", # Require this specific source or documentation marker in the checked file.
        "step.Accepted", # Require this specific source or documentation marker in the checked file.
        "WouldImprove", # Require this specific source or documentation marker in the checked file.
        "PromoteOwnedExternalProbeSnapshot" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.
Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Trajectory\TrajectoryObjectiveComparison.cs" @( # Resolve this input relative to the repository before testing its content.
        "ComputeDegradation", # Require this specific source or documentation marker in the checked file.
        "OptimizationSense.Minimize", # Require this specific source or documentation marker in the checked file.
        "OptimizationSense.Maximize" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "tests\MetaheuristicsPlatform.Tests\ThresholdAcceptingTests.cs" @( # Resolve this input relative to the repository before testing its content.
        "AcceptancePolicyUsesDeterministicWorseningThreshold", # Require this specific source or documentation marker in the checked file.
        "AcceptancePolicyMirrorsMaximizationSense", # Require this specific source or documentation marker in the checked file.
        "ZeroThresholdReducesAcceptanceToNonWorseningMoves", # Require this specific source or documentation marker in the checked file.
        "LinearScheduleReachesZeroExactly", # Require this specific source or documentation marker in the checked file.
        "ExplicitScheduleRequiresMonotoneThresholdSequence", # Require this specific source or documentation marker in the checked file.
        "OptimizerDeltaFastPathDoesNotApplyRejectedMove", # Require this specific source or documentation marker in the checked file.
        "OptimizerAdvancesThresholdLevelsAndStopsAtMinimum", # Require this specific source or documentation marker in the checked file.
        "StableIdCatalogAndDescriptorExposeThresholdAccepting" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Catalog\MetaheuristicAlgorithmIds.cs" @( # Resolve this input relative to the repository before testing its content.
        "ThresholdAccepting", # Require this specific source or documentation marker in the checked file.
        '"threshold-accepting-dueck-scheuer-1990"' # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Catalog\MetaheuristicCatalog.cs" @( # Resolve this input relative to the repository before testing its content.
        '"threshold-accepting-dueck-scheuer-1990"', # Require this specific source or documentation marker in the checked file.
        "ThresholdAcceptingOptimizer<TSolution,TMove,TUndo>", # Require this specific source or documentation marker in the checked file.
        "10.1016/0021-9991(90)90201-B" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\threshold-accepting-schedule-catalog.json") | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$implemented = # Set the implemented for the operations that follow.
    @($catalog.entries | # Compute the value assigned to the implemented.
      Where-Object status -eq "implemented") # Keep only the entries matching the following predicate.

$deferred = # Set the deferred for the operations that follow.
    @($catalog.entries | # Compute the value assigned to the deferred.
      Where-Object status -eq "reviewed-deferred") # Keep only the entries matching the following predicate.

if ($implemented.Count -ne 3) { # Check the number of matching entries before using the result.
    throw "Threshold Accepting validation: expected 3 executable monotone threshold schedules." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if ($deferred.Count -ne 1 -or
    [string]$deferred[0].id -ne "ta.acceptance.old-bachelor") {
    throw "Threshold Accepting validation: Old Bachelor Acceptance must remain the single reviewed/deferred non-monotone controller." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

foreach ($entry in $implemented) { # Process the current catalog entry before advancing the input collection.
    if ([string]$entry.formulaMode -ne "math" -or
        [string]::IsNullOrWhiteSpace([string]$entry.formula)) { # Run the IsNullOrWhiteSpace operation using the supplied arguments.
        throw "Threshold Accepting validation: implemented schedule '$($entry.id)' lacks mathematics." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.
} # Complete the work for the current catalog entry before moving to the next item.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\components\threshold-accepting-schedules.md" @( # Resolve this input relative to the repository before testing its content.
        "@page threshold_accepting_schedules", # Require this specific source or documentation marker in the checked file.
        "## Deterministic acceptance rule", # Require the named section in the checked documentation.
        "## Implemented monotone threshold schedules", # Require the named section in the checked documentation.
        "## Reviewed but intentionally deferred: Old Bachelor Acceptance", # Require the named section in the checked documentation.
        "10.1016/0021-9991(90)90201-B", # Require the recorded publication DOI to remain present.
        "10.1137/S0036142995286076", # Require the recorded publication DOI to remain present.
        "10.1287/ijoc.7.4.417", # Require the recorded publication DOI to remain present.
        "\f[" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\algorithms\threshold-accepting-dueck-scheuer-1990.md" @( # Resolve this input relative to the repository before testing its content.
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
        "@subpage threshold_accepting_schedules", # Require this specific source or documentation marker in the checked file.
        "threshold-accepting-dueck-scheuer-1990" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\Build-ThresholdAcceptingScheduleDocumentation.ps1" @( # Resolve this input relative to the repository before testing its content.
        "Threshold Accepting Schedules", # Require this specific source or documentation marker in the checked file.
        "threshold-accepting-schedules.html", # Require this specific source or documentation marker in the checked file.
        "formulaMode", # Require this specific source or documentation marker in the checked file.
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\build-documentation.ps1" @( # Resolve this input relative to the repository before testing its content.
        "Build-ThresholdAcceptingScheduleDocumentation.ps1" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "README.md" @( # Resolve this input relative to the repository before testing its content.
        "threshold-accepting-dueck-scheuer-1990", # Require this specific source or documentation marker in the checked file.
        "components/threshold-accepting-schedules.html" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> `
    "Threshold Accepting validation passed: canonical deterministic acceptance + 3 executable monotone threshold schedules + Old Bachelor Acceptance reviewed/deferred + shared visited-candidate accounting." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.