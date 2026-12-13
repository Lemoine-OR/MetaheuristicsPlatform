[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
)

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.

    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "GRASP validation: missing '$Relative'."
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
            throw "GRASP validation: '$Relative' is missing '$marker'."
        }
    }
}

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$versionText = [version]([string]$version.version)

if ($versionText -lt [version]"0.28.0") {
    throw "GRASP validation: expected repository version 0.28.0 or later."
}

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\Constructive\GraspOptimizer.cs" @(
        'Id = "grasp-feo-resende-1995"',
        "IGraspConstructionProcedure<TSolution>",
        "ILocalSearchProcedure<TSolution>",
        "MetaheuristicFamily.Constructive",
        "MetaheuristicMechanism.Constructive",
        "GraspReferences.FeoResende1995",
        "MaximumGraspIterations"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\Constructive\CanonicalGraspConstructionProcedure.cs" @(
        "ComputeThreshold",
        "restrictedCandidateCount",
        "random.NextInt32(restrictedCandidateCount)",
        "best + alpha * (worst - best)",
        "best - alpha * (best - worst)",
        "GRASP greedy scores must be finite"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\Constructive\GraspContracts.cs" @(
        "IGraspCandidateEnumerator",
        "IGraspConstructionModel",
        "IGraspConstructionProcedure",
        "GraspGreedyScoreSense"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\Constructive\GraspReferences.cs" @(
        "10.1016/0167-6377(89)90002-3",
        "10.1007/BF01096763"
    )

Require-Contains `
    "tests\MetaheuristicsPlatform.Tests\GraspTests.cs" @(
        "AlphaZeroKeepsOnlyGreedyBestCandidateForMinimizationScore",
        "AlphaOneAdmitsEntireCandidateListAndUsesUniformReservoirSelection",
        "ConstructionIsAdaptiveAndRecomputesCandidateScoresAfterEachSelection",
        "GraspOptimizerComposesConstructionAndReusableLocalSearch",
        "StableIdAndRuntimeCatalogExposeCanonicalGrasp"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Catalog\MetaheuristicAlgorithmIds.cs" @(
        '"grasp-feo-resende-1995"'
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Catalog\MetaheuristicCatalog.cs" @(
        '"grasp-feo-resende-1995"',
        '"constructive-methods"',
        '"10.1007/BF01096763"'
    )

Require-Contains `
    "docs\pages\algorithms\grasp-feo-resende-1995.md" @(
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
        "grasp-feo-resende-1995",
        "10.1007/BF01096763",
        "\f["
    )

Require-Contains `
    "docs\pages\families\constructive-methods.md" @(
        "@page family_constructive_methods",
        "grasp_feo_resende_1995"
    )

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\grasp-catalog.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if (@($catalog.executable).Count -lt 1) {
    throw "GRASP validation: expected one executable core GRASP entry."
}

# Path Relinking is executable from v0.30.0; no deferred-entry requirement remains.

$documentationCatalog =
    (Read-Utf8 "docs\algorithm-catalog.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$algorithms =
    @($documentationCatalog.algorithms)

$families =
    @($documentationCatalog.families)

if ($algorithms.Count -lt 20) {
    throw "GRASP validation: expected at least 20 public algorithms."
}

if ($families.Count -lt 5) {
    throw "GRASP validation: expected at least 5 family pages."
}

if (@($algorithms | Where-Object id -eq "grasp-feo-resende-1995").Count -ne 1) {
    throw "GRASP validation: documentation catalog must expose exactly one canonical GRASP entry."
}

if (@($families | Where-Object id -eq "constructive-methods").Count -ne 1) {
    throw "GRASP validation: documentation catalog must expose the constructive family."
}

Require-Contains `
    "README.md" @(
        "public algorithms",
        "### Constructive methods",
        "grasp-feo-resende-1995"
    )

Write-Host `
    "GRASP core validation passed: canonical adaptive threshold-RCL construction + reusable local search." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
