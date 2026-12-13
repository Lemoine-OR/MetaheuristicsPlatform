[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.

    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Advanced ALNS validation: missing '$Relative'."
    }

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version]([string]$version.version) -lt [version]"0.54.0") {
    throw "Advanced ALNS validation: expected repository version 0.54.0 or later."
}

foreach ($relative in @(
    "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodOperatorSelection.cs",
    "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdvancedAdaptiveLargeNeighborhoodSelection.cs",
    "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdvancedAdaptiveLargeNeighborhoodAcceptance.cs",
    "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdvancedAdaptiveLargeNeighborhoodSearchReferences.cs",
    "tests\MetaheuristicsPlatform.Tests\AdvancedAdaptiveLargeNeighborhoodSearchTests.cs",
    "benchmarks\MetaheuristicsPlatform.Benchmarks\AdvancedAdaptiveLargeNeighborhoodSearchBenchmarks.cs",
    "docs\advanced-adaptive-large-neighborhood-search-catalog.json",
    "docs\Build-AdvancedAdaptiveLargeNeighborhoodSearchDocumentation.ps1",
    "docs\pages\components\advanced-adaptive-large-neighborhood-search-components.md"
)) {
    if (-not (Test-Path -LiteralPath (Join-Path $Root $relative))) {
        throw "Advanced ALNS validation: missing '$relative'."
    }
}

$optimizer =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdaptiveLargeNeighborhoodSearchOptimizer.cs"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "IAdaptiveLargeNeighborhoodOperatorSelectionStrategy",
    "IndependentSegmentedRouletteOperatorSelectionStrategy.Instance",
    "selectionSession.Select(",
    "selectionSession.RecordOutcome(",
    "selectionSession.CompleteIteration("
)) {
    if (-not $optimizer.Contains($marker)) {
        throw "Advanced ALNS validation: optimizer extension marker '$marker' is missing."
    }
} # Finish checking this marker before advancing the required list.

$selection =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdvancedAdaptiveLargeNeighborhoodSelection.cs"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "PairCoupledSegmentedRouletteOperatorSelectionStrategy",
    "AlphaUcbOperatorPairSelectionStrategy",
    "Math.Sqrt(",
    "Math.Log(1.0 + iteration)",
    "AdaptiveLargeNeighborhoodAdaptation.UpdateWeight("
)) {
    if (-not $selection.Contains($marker)) {
        throw "Advanced ALNS validation: selection marker '$marker' is missing."
    }
} # Finish checking this marker before advancing the required list.

$acceptance =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdvancedAdaptiveLargeNeighborhoodAcceptance.cs"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "TrajectoryAcceptanceLargeNeighborhoodAdapter",
    "ThresholdAcceptancePolicy",
    "RecordToRecordTravelAcceptancePolicy",
    "TrajectoryAcceptanceContext"
)) {
    if (-not $acceptance.Contains($marker)) {
        throw "Advanced ALNS validation: acceptance marker '$marker' is missing."
    }
} # Finish checking this marker before advancing the required list.

$references =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AdaptiveLargeNeighborhoodSearch\AdvancedAdaptiveLargeNeighborhoodSearchReferences.cs"

foreach ($doi in @(
    "10.1002/net.21905",
    "10.1007/s12532-021-00209-7",
    "10.1007/s10732-018-9377-x"
)) {
    if (-not $references.Contains($doi)) {
        throw "Advanced ALNS validation: DOI '$doi' is missing."
    }
}

$tests =
    Read-Utf8 "tests\MetaheuristicsPlatform.Tests\AdvancedAdaptiveLargeNeighborhoodSearchTests.cs"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "PairCoupledSegmentedRouletteLearnsJointPairWeight",
    "AlphaUcbExploresAllPairsBeforeExploitation",
    "ThresholdAdapterUsesTrajectoryAcceptanceWithoutRandomDraw",
    "RecordToRecordAdapterUsesBestRecordDeviation",
    "private sealed class SequenceRandomSource",
    "public ulong NextUInt64()",
    "public void Fill("
)) {
    if (-not $tests.Contains($marker)) {
        throw "Advanced ALNS validation: focused test marker '$marker' is missing."
    }
} # Finish checking this marker before advancing the required list.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\advanced-adaptive-large-neighborhood-search-catalog.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([int]$catalog.implementedCount -ne 4 -or
    [int]$catalog.reviewedDeferredCount -ne 2) {
    throw "Advanced ALNS validation: component counts are incorrect."
}

foreach ($entry in @($catalog.entries | Where-Object formulaMode -eq "math")) {
    if (-not ([string]$entry.formula).StartsWith('\begin{aligned}')) {
        throw "Advanced ALNS validation: mathematical component '$($entry.id)' must use aligned layout."
    }
}

$publicCatalog =
    (Read-Utf8 "docs\algorithm-catalog.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if (@($publicCatalog.algorithms).Count -lt 44) {
    throw "Advanced ALNS validation: repositories at v0.54.0 or later must preserve at least the 44 public algorithms present when v0.54.0 was released."
}

if (@($publicCatalog.algorithms |
    Where-Object id -eq "adaptive-large-neighborhood-search-ropke-pisinger-2006").Count -ne 1) {
    throw "Advanced ALNS validation: canonical v0.53 ALNS identity must remain unique."
}

Write-Host `
    "Advanced ALNS validation passed: pair-coupled segmented roulette + alpha-UCB pair learning + Threshold/RTR acceptance composition; v0.54 public-algorithm floor preserved." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
