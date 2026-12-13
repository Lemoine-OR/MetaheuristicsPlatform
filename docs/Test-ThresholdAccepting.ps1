[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
)

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.

    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Threshold Accepting validation: missing '$Relative'."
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
            throw "Threshold Accepting validation: '$Relative' is missing '$marker'."
        }
    }
}

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version]([string]$version.version) -lt [version]"0.33.0") {
    throw "Threshold Accepting validation: expected repository version 0.33.0 or later."
}

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\TA\ThresholdAcceptancePolicy.cs" @(
        "ITrajectoryAcceptancePolicy",
        "TrajectoryTransitionQuality.Worsening",
        "ComputeDegradation",
        "degradation <=",
        "Threshold"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\TA\ThresholdAcceptingSchedules.cs" @(
        "LinearThresholdSchedule",
        "GeometricThresholdSchedule",
        "ExplicitThresholdSchedule",
        "non-increasing",
        "IThresholdAcceptingSchedule"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\TA\ThresholdAcceptingOptimizer.cs" @(
        'Id =',
        '"threshold-accepting-dueck-scheuer-1990"',
        "ReversibleTrajectoryStepExecutor",
        "TrajectoryStepEvaluationAccounting.RegisterVisitedStep",
        "TransitionsPerThresholdLevel",
        "MinimumThreshold",
        "10.1016/0021-9991(90)90201-B"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Trajectory\TrajectoryStepEvaluationAccounting.cs" @(
        "RegisterExternalProbeEvaluation",
        "step.Accepted",
        "WouldImprove",
        "PromoteOwnedExternalProbeSnapshot"
    )
Require-Contains `
    "src\MetaheuristicsPlatform\Trajectory\TrajectoryObjectiveComparison.cs" @(
        "ComputeDegradation",
        "OptimizationSense.Minimize",
        "OptimizationSense.Maximize"
    )

Require-Contains `
    "tests\MetaheuristicsPlatform.Tests\ThresholdAcceptingTests.cs" @(
        "AcceptancePolicyUsesDeterministicWorseningThreshold",
        "AcceptancePolicyMirrorsMaximizationSense",
        "ZeroThresholdReducesAcceptanceToNonWorseningMoves",
        "LinearScheduleReachesZeroExactly",
        "ExplicitScheduleRequiresMonotoneThresholdSequence",
        "OptimizerDeltaFastPathDoesNotApplyRejectedMove",
        "OptimizerAdvancesThresholdLevelsAndStopsAtMinimum",
        "StableIdCatalogAndDescriptorExposeThresholdAccepting"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Catalog\MetaheuristicAlgorithmIds.cs" @(
        "ThresholdAccepting",
        '"threshold-accepting-dueck-scheuer-1990"'
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Catalog\MetaheuristicCatalog.cs" @(
        '"threshold-accepting-dueck-scheuer-1990"',
        "ThresholdAcceptingOptimizer<TSolution,TMove,TUndo>",
        "10.1016/0021-9991(90)90201-B"
    )

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\threshold-accepting-schedule-catalog.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$implemented =
    @($catalog.entries |
      Where-Object status -eq "implemented")

$deferred =
    @($catalog.entries |
      Where-Object status -eq "reviewed-deferred")

if ($implemented.Count -ne 3) {
    throw "Threshold Accepting validation: expected 3 executable monotone threshold schedules."
}

if ($deferred.Count -ne 1 -or
    [string]$deferred[0].id -ne "ta.acceptance.old-bachelor") {
    throw "Threshold Accepting validation: Old Bachelor Acceptance must remain the single reviewed/deferred non-monotone controller."
}

foreach ($entry in $implemented) {
    if ([string]$entry.formulaMode -ne "math" -or
        [string]::IsNullOrWhiteSpace([string]$entry.formula)) {
        throw "Threshold Accepting validation: implemented schedule '$($entry.id)' lacks mathematics."
    }
}

Require-Contains `
    "docs\pages\components\threshold-accepting-schedules.md" @(
        "@page threshold_accepting_schedules",
        "## Deterministic acceptance rule",
        "## Implemented monotone threshold schedules",
        "## Reviewed but intentionally deferred: Old Bachelor Acceptance",
        "10.1016/0021-9991(90)90201-B",
        "10.1137/S0036142995286076",
        "10.1287/ijoc.7.4.417",
        "\f["
    )

Require-Contains `
    "docs\pages\algorithms\threshold-accepting-dueck-scheuer-1990.md" @(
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
        "@subpage threshold_accepting_schedules",
        "threshold-accepting-dueck-scheuer-1990"
    )

Require-Contains `
    "docs\Build-ThresholdAcceptingScheduleDocumentation.ps1" @(
        "Threshold Accepting Schedules",
        "threshold-accepting-schedules.html",
        "formulaMode",
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    )

Require-Contains `
    "docs\build-documentation.ps1" @(
        "Build-ThresholdAcceptingScheduleDocumentation.ps1"
    )

Require-Contains `
    "README.md" @(
        "threshold-accepting-dueck-scheuer-1990",
        "components/threshold-accepting-schedules.html"
    )

Write-Host `
    "Threshold Accepting validation passed: canonical deterministic acceptance + 3 executable monotone threshold schedules + Old Bachelor Acceptance reviewed/deferred + shared visited-candidate accounting." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.