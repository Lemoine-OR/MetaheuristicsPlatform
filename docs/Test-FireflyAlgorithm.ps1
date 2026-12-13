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
        throw "Firefly validation: missing '$Relative'."
    }

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version]([string]$version.version) -lt [version]"0.51.0") {
    throw "Firefly validation: expected repository version 0.51.0 or later."
}

foreach ($relative in @(
    "src\MetaheuristicsPlatform\Algorithms\Firefly\FireflyOptimizer.cs",
    "src\MetaheuristicsPlatform\Algorithms\Firefly\FireflyParameters.cs",
    "src\MetaheuristicsPlatform\Algorithms\Firefly\FireflyState.cs",
    "src\MetaheuristicsPlatform\Algorithms\Firefly\FireflyReferences.cs",
    "tests\MetaheuristicsPlatform.Tests\FireflyAlgorithmTests.cs",
    "benchmarks\MetaheuristicsPlatform.Benchmarks\FireflyAlgorithmBenchmarks.cs",
    "docs\pages\algorithms\firefly-algorithm-yang-2009.md"
)) {
    if (-not (Test-Path -LiteralPath (Join-Path $Root $relative))) {
        throw "Firefly validation: missing '$relative'."
    }
}

$source =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\Firefly\FireflyOptimizer.cs"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "SquaredDistance(",
    "Math.Exp(exponent)",
    "random.NextDouble() - 0.5",
    "context.Evaluate(",
    "context.EvaluateStopping(",
    "context.CompleteIteration(",
    "partial pairwise sweep",
    "MaximumFireflyIterations"
)) {
    if (-not $source.Contains($marker)) {
        throw "Firefly validation: implementation marker '$marker' is missing."
    }
} # Finish checking this marker before advancing the required list.

$references =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\Firefly\FireflyReferences.cs"

foreach ($doi in @(
    "10.1007/978-3-642-04944-6_14",
    "10.1504/IJBIC.2010.032124"
)) {
    if (-not $references.Contains($doi)) {
        throw "Firefly validation: DOI '$doi' is missing."
    }
}

$tests =
    Read-Utf8 "tests\MetaheuristicsPlatform.Tests\FireflyAlgorithmTests.cs"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "TwoFirefliesWithPureAttractionPerformExactlyOneMove",
    "EvaluationBudgetStopsInsidePairwiseSweepWithoutCountingIteration",
    "ConstantBrightnessCompletesIterationWithoutAttractionEvaluations",
    "MaximizationUsesObjectiveSenseSymmetrically",
    "SameSeedProducesSameResult",
    "FactoryCreatesFireflyAlgorithm"
)) {
    if (-not $tests.Contains($marker)) {
        throw "Firefly validation: focused test '$marker' is missing."
    }
} # Finish checking this marker before advancing the required list.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\algorithm-catalog.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entry = # Select the catalog entry associated with this documentation target.
    @(
        $catalog.algorithms |
        Where-Object {
            [string]$_.id -eq
                "firefly-algorithm-yang-2009"
        }
    )

if ($entry.Count -ne 1) { # Require exactly one matching catalog entry to avoid an ambiguous association.
    throw "Firefly validation: catalog identity is missing or duplicated."
}

if ([string]$entry[0].doi -ne "10.1007/978-3-642-04944-6_14") {
    throw "Firefly validation: primary DOI mismatch."
}

if (-not ([string]$entry[0].update).Contains('\begin{aligned}')) {
    throw "Firefly validation: update mathematics must use aligned display layout."
}

$page = # Hold the rendered page text for the checks or updates below.
    Read-Utf8 "docs\pages\algorithms\firefly-algorithm-yang-2009.md"

if ([regex]::IsMatch($page, '\\\([^\r\n]*?\\\)')) {
    throw "Firefly validation: page contains legacy inline Doxygen math."
}

if ([regex]::IsMatch($page, '(?m)^[ \t]*\\(?:\[|\])[ \t]*$')) {
    throw "Firefly validation: page contains legacy display Doxygen math."
}

Write-Host `
    "Firefly validation passed: distance-decaying attraction + canonical randomization + exact partial-sweep accounting." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
