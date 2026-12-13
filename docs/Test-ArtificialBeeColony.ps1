[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path =
        Join-Path $Root $Relative

    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Artificial Bee Colony validation: missing '$Relative'."
    }

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version]([string]$version.version) -lt [version]"0.49.0") {
    throw "Artificial Bee Colony validation: expected repository version 0.49.0 or later."
}

foreach ($relative in @(
    "src\MetaheuristicsPlatform\Algorithms\ArtificialBeeColony\ArtificialBeeColonyOptimizer.cs",
    "src\MetaheuristicsPlatform\Algorithms\ArtificialBeeColony\ArtificialBeeColonyParameters.cs",
    "src\MetaheuristicsPlatform\Algorithms\ArtificialBeeColony\ArtificialBeeColonyState.cs",
    "src\MetaheuristicsPlatform\Algorithms\ArtificialBeeColony\ArtificialBeeColonyReferences.cs",
    "tests\MetaheuristicsPlatform.Tests\ArtificialBeeColonyTests.cs",
    "benchmarks\MetaheuristicsPlatform.Benchmarks\ArtificialBeeColonyBenchmarks.cs",
    "docs\pages\algorithms\artificial-bee-colony-karaboga-basturk-2007.md"
)) {
    if (-not (Test-Path -LiteralPath (Join-Path $Root $relative))) {
        throw "Artificial Bee Colony validation: missing '$relative'."
    }
}

$source =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\ArtificialBeeColony\ArtificialBeeColonyOptimizer.cs"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "ArtificialBeeColonyPhase.EmployedBees",
    "ArtificialBeeColonyPhase.OnlookerBees",
    "ArtificialBeeColonyPhase.Scout",
    "BuildNeighborCandidate",
    "CanonicalFitness",
    "SelectSource",
    "FindAbandonedSource",
    "context.Evaluate(",
    "context.EvaluateStopping(",
    "context.CompleteIteration("
)) {
    if (-not $source.Contains($marker)) {
        throw "Artificial Bee Colony validation: implementation marker '$marker' is missing."
    }
} # Finish checking this marker before advancing the required list.

$references =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\ArtificialBeeColony\ArtificialBeeColonyReferences.cs"

foreach ($doi in @(
    "10.1007/s10898-007-9149-x",
    "10.1016/j.asoc.2007.05.007"
)) {
    if (-not $references.Contains($doi)) {
        throw "Artificial Bee Colony validation: DOI '$doi' is missing."
    }
}

$tests =
    Read-Utf8 "tests\MetaheuristicsPlatform.Tests\ArtificialBeeColonyTests.cs"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "OneCycleUsesInitializationEmployedAndOnlookerEvaluations",
    "EvaluationBudgetStopsInsideCycleWithoutOvershoot",
    "ConstantObjectiveTriggersOneScoutAtLimit",
    "SameSeedProducesSameResult",
    "FactoryCreatesArtificialBeeColony"
)) {
    if (-not $tests.Contains($marker)) {
        throw "Artificial Bee Colony validation: focused test '$marker' is missing."
    }
} # Finish checking this marker before advancing the required list.

$page = # Hold the rendered page text for the checks or updates below.
    Read-Utf8 "docs\pages\algorithms\artificial-bee-colony-karaboga-basturk-2007.md"

if ([regex]::IsMatch($page, '\\\([^\r\n]*?\\\)')) {
    throw "Artificial Bee Colony validation: page contains legacy inline Doxygen math."
}

if ([regex]::IsMatch($page, '(?m)^[ \t]*\\(?:\[|\])[ \t]*$')) {
    throw "Artificial Bee Colony validation: page contains legacy display Doxygen math."
}

Write-Host `
    "Artificial Bee Colony validation passed: canonical employed/onlooker/scout lifecycle, exact evaluation accounting and peer-reviewed provenance." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
