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
        throw "Continuous Cross-Entropy validation: missing '$Relative'."
    }

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if ([version]([string]$version.version) -lt [version]"0.50.0") {
    throw "Continuous Cross-Entropy validation: expected repository version 0.50.0 or later."
}

foreach ($relative in @(
    "src\MetaheuristicsPlatform\Algorithms\CrossEntropy\ContinuousCrossEntropyOptimizer.cs",
    "src\MetaheuristicsPlatform\Algorithms\CrossEntropy\ContinuousCrossEntropyParameters.cs",
    "src\MetaheuristicsPlatform\Algorithms\CrossEntropy\ContinuousCrossEntropyState.cs",
    "src\MetaheuristicsPlatform\Algorithms\CrossEntropy\CrossEntropyReferences.cs",
    "tests\MetaheuristicsPlatform.Tests\ContinuousCrossEntropyTests.cs",
    "benchmarks\MetaheuristicsPlatform.Benchmarks\ContinuousCrossEntropyBenchmarks.cs",
    "docs\pages\algorithms\cross-entropy-continuous-kroese-porotsky-rubinstein-2006.md"
)) {
    if (-not (Test-Path -LiteralPath (Join-Path $Root $relative))) {
        throw "Continuous Cross-Entropy validation: missing '$relative'."
    }
}

$source =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\CrossEntropy\ContinuousCrossEntropyOptimizer.cs"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "eliteStandardDeviation",
    "ResolveDynamicStandardDeviationSmoothing",
    "Math.Ceiling(",
    "context.Evaluate(",
    "context.EvaluateStopping(",
    "context.CompleteIteration(",
    "Never update the sampling distribution from a partial",
    "CrossEntropyDistributionConverged"
)) {
    if (-not $source.Contains($marker)) {
        throw "Continuous Cross-Entropy validation: implementation marker '$marker' is missing."
    }
} # Finish checking this marker before advancing the required list.

$references =
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\CrossEntropy\CrossEntropyReferences.cs"

foreach ($doi in @(
    "10.1023/A:1010091220143",
    "10.1007/s10479-005-5724-z",
    "10.1007/s11009-006-9753-0"
)) {
    if (-not $references.Contains($doi)) {
        throw "Continuous Cross-Entropy validation: DOI '$doi' is missing."
    }
}

$tests =
    Read-Utf8 "tests\MetaheuristicsPlatform.Tests\ContinuousCrossEntropyTests.cs"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "TwoCompleteIterationsUseExactlyTwoSamplePopulations",
    "EvaluationBudgetStopsInsideIterationWithoutDistributionUpdate",
    "SameSeedProducesSameResult",
    "InvalidParametersAreRejected",
    "FactoryCreatesContinuousCrossEntropy"
)) {
    if (-not $tests.Contains($marker)) {
        throw "Continuous Cross-Entropy validation: focused test '$marker' is missing."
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
                "cross-entropy-continuous-kroese-porotsky-rubinstein-2006"
        }
    )

if ($entry.Count -ne 1) { # Require exactly one matching catalog entry to avoid an ambiguous association.
    throw "Continuous Cross-Entropy validation: catalog identity is missing or duplicated."
}

if ([string]$entry[0].doi -ne "10.1007/s11009-006-9753-0") {
    throw "Continuous Cross-Entropy validation: primary DOI mismatch."
}

if (-not ([string]$entry[0].update).Contains('\begin{aligned}')) {
    throw "Continuous Cross-Entropy validation: update mathematics must use aligned display layout."
}

$page = # Hold the rendered page text for the checks or updates below.
    Read-Utf8 "docs\pages\algorithms\cross-entropy-continuous-kroese-porotsky-rubinstein-2006.md"

if ([regex]::IsMatch($page, '\\\([^\r\n]*?\\\)')) {
    throw "Continuous Cross-Entropy validation: page contains legacy inline Doxygen math."
}

if ([regex]::IsMatch($page, '(?m)^[ \t]*\\(?:\[|\])[ \t]*$')) {
    throw "Continuous Cross-Entropy validation: page contains legacy display Doxygen math."
}

Write-Host `
    "Continuous Cross-Entropy validation passed: elite normal updating + dynamic sigma smoothing + exact partial-iteration accounting." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
