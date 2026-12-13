[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.

    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Advanced ACO validation: missing '$Relative'."
    }

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version]([string]$version.version) -lt [version]"0.45.0") {
    throw "Advanced ACO validation: expected repository version 0.45.0 or later."
}

foreach ($relative in @(
    "src\MetaheuristicsPlatform\Algorithms\AntColony\AntColonySystemOptimizer.cs",
    "src\MetaheuristicsPlatform\Algorithms\AntColony\MaxMinAntSystemOptimizer.cs",
    "src\MetaheuristicsPlatform\Algorithms\AntColony\AdvancedAntColonyParameters.cs",
    "src\MetaheuristicsPlatform\Algorithms\AntColony\AdvancedAntColonyState.cs",
    "tests\MetaheuristicsPlatform.Tests\AdvancedAntColonyTests.cs",
    "benchmarks\MetaheuristicsPlatform.Benchmarks\AdvancedAntColonyBenchmarks.cs",
    "docs\advanced-ant-colony-optimization-catalog.json",
    "docs\Build-AdvancedAntColonyDocumentation.ps1",
    "docs\pages\components\advanced-ant-colony-optimization.md",
    "docs\pages\algorithms\ant-colony-system-dorigo-gambardella-1997.md",
    "docs\pages\algorithms\max-min-ant-system-stutzle-hoos-2000.md"
)) {
    if (-not (Test-Path -LiteralPath (Join-Path $Root $relative))) {
        throw "Advanced ACO validation: missing '$relative'."
    }
}

$acs =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AntColony\AntColonySystemOptimizer.cs"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "MetaheuristicAlgorithmIds.AntColonySystem",
    "ExploitationProbability",
    "LocalUpdateRate",
    "GlobalEvaporationRate",
    "selectedKeyUpdate",
    "bestPath"
)) {
    if (-not $acs.Contains($marker)) {
        throw "Advanced ACO validation: ACS is missing '$marker'."
    }
} # Finish checking this marker before advancing the required list.

$mmas =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AntColony\MaxMinAntSystemOptimizer.cs"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "MetaheuristicAlgorithmIds.MaxMinAntSystem",
    "MinimumPheromone",
    "MaximumPheromone",
    "BestSource",
    "RestartAfterNonImprovingIterations",
    "pheromones.Evaporate()"
)) {
    if (-not $mmas.Contains($marker)) {
        throw "Advanced ACO validation: MMAS is missing '$marker'."
    }
} # Finish checking this marker before advancing the required list.

$engine =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AntColony\AntSystemConstructionEngine.cs"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "exploitationProbability",
    "Gumbel-max",
    "selectedKeyUpdate",
    "Math.Log(tau)",
    "Math.Log(eta)"
)) {
    if (-not $engine.Contains($marker)) {
        throw "Advanced ACO validation: shared construction engine is missing '$marker'."
    }
} # Finish checking this marker before advancing the required list.

$memory =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\AntColony\AntSystemPheromoneMemory.cs"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "minimum",
    "maximum",
    "public void Set",
    "public void Reset",
    "Evaporate()"
)) {
    if (-not $memory.Contains($marker)) {
        throw "Advanced ACO validation: shared pheromone memory is missing '$marker'."
    }
} # Finish checking this marker before advancing the required list.

$tests =
    Read-Utf8 "tests\MetaheuristicsPlatform.Tests\AdvancedAntColonyTests.cs"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "AcsUsesExactlyOneObjectiveEvaluationPerConstructedAnt",
    "MmasBudgetStopsInsideColonyWithoutOvershoot",
    "SameSeedProducesSameAcsResult",
    "StableIdsSupportTypedFactoryRegistration"
)) {
    if (-not $tests.Contains($marker)) {
        throw "Advanced ACO validation: focused test '$marker' is missing."
    }
} # Finish checking this marker before advancing the required list.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\advanced-ant-colony-optimization-catalog.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entries = @($catalog.entries)
$implemented = @($entries | Where-Object status -eq "implemented")
$deferred = @($entries | Where-Object status -eq "reviewed-deferred")

if ($implemented.Count -ne 8 -or $deferred.Count -ne 2) {
    throw "Advanced ACO validation: expected 8 implemented and 2 reviewed/deferred components."
}

foreach ($entry in $entries) {
    if ([string]::IsNullOrWhiteSpace([string]$entry.formulaMode) -or
        [string]::IsNullOrWhiteSpace([string]$entry.formula)) {
        throw "Advanced ACO validation: '$($entry.id)' lacks a scientific model."
    }
}

foreach ($pageRelative in @(
    "docs\pages\algorithms\ant-colony-system-dorigo-gambardella-1997.md",
    "docs\pages\algorithms\max-min-ant-system-stutzle-hoos-2000.md",
    "docs\pages\components\advanced-ant-colony-optimization.md"
)) {
    $page = Read-Utf8 $pageRelative

    if ([regex]::IsMatch($page, '\\\([^\r\n]*?\\\)')) {
        throw "Advanced ACO validation: '$pageRelative' contains legacy inline Doxygen math."
    }

    if ([regex]::IsMatch($page, '(?m)^[ \t]*\\(?:\[|\])[ \t]*$')) {
        throw "Advanced ACO validation: '$pageRelative' contains legacy display Doxygen math."
    }
}

Write-Host `
    "Advanced ACO validation passed: ACS + MMAS public algorithms, shared construction engine/memory, 8 executable mechanisms, 2 reviewed/deferred variants." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
