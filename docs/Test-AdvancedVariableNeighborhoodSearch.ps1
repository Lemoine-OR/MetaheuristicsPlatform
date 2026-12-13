[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
)

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.

    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "v0.27 advanced VNS validation: missing '$Relative'."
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
            throw "v0.27 advanced VNS validation: '$Relative' is missing '$marker'."
        }
    }
}

$version = (Read-Utf8 "version.json") | ConvertFrom-Json
$versionText = [version]([string]$version.version)

if ($versionText -lt [version]"0.27.0") {
    throw "v0.27 advanced VNS validation: expected repository version 0.27.0 or later."
}

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\Neighborhood\AdvancedVariableNeighborhoodSearchContracts.cs" @(
        "ISolutionDistance",
        "AdvancedVariableNeighborhoodSearchState"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\Neighborhood\AdvancedVariableNeighborhoodSearchParameters.cs" @(
        "ReducedVariableNeighborhoodSearchParameters",
        "GeneralVariableNeighborhoodSearchParameters",
        "SkewedVariableNeighborhoodSearchParameters",
        "Alpha",
        "MaximumNeighborhoodRestarts"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\Neighborhood\AdvancedVariableNeighborhoodSearchReferences.cs" @(
        "HansenMladenovicTodosijevicHanafi2017",
        "10.1007/s13675-016-0075-x"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\Neighborhood\AdvancedVariableNeighborhoodSearchOptimizers.cs" @(
        "ReducedVariableNeighborhoodSearchOptimizer",
        "GeneralVariableNeighborhoodSearchOptimizer",
        "SkewedVariableNeighborhoodSearchOptimizer",
        'Id = "reduced-variable-neighborhood-search"',
        'Id = "general-variable-neighborhood-search"',
        'Id = "skewed-variable-neighborhood-search-hansen-mladenovic-2001"',
        "VariableNeighborhoodDescentProcedure",
        "ISolutionDistance"
    )

Require-Contains `
    "tests\MetaheuristicsPlatform.Tests\AdvancedVariableNeighborhoodSearchTests.cs" @(
        "RvnsFindsImprovementWithoutLocalSearch",
        "GvnsUsesVariableNeighborhoodDescentAsImprovementPhase",
        "SvnsAcceptsWorseDistantCandidateAndEscapesValley",
        "SvnsWithZeroAlphaRejectsStrictlyWorseRecentering",
        "AdvancedVnsDescriptorsCarryCanonicalReferences"
    )

foreach ($page in @(
    "docs\pages\algorithms\reduced-variable-neighborhood-search.md",
    "docs\pages\algorithms\general-variable-neighborhood-search.md",
    "docs\pages\algorithms\skewed-variable-neighborhood-search-hansen-mladenovic-2001.md"
)) {
    Require-Contains $page @(
        "## Mathematical details", # Require a section for the method's mathematical formulation.
        "10.1016/S0377-2217(00)00100-4",
        "10.1007/s13675-016-0075-x"
    )
}

Require-Contains `
    "docs\pages\components\advanced-variable-neighborhood-search-variants.md" @(
        "RVNS",
        "GVNS",
        "SVNS",
        "VNDS",
        "Reviewed / deferred"
    )

$variantCatalog =
    (Read-Utf8 "docs\advanced-variable-neighborhood-search-catalog.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if (@($variantCatalog.executable).Count -ne 3) {
    throw "v0.27 advanced VNS validation: expected exactly three executable variants."
}

if (@($variantCatalog.reviewedDeferred).Count -ne 1) {
    throw "v0.27 advanced VNS validation: expected exactly one reviewed/deferred variant."
}

if ([string]$variantCatalog.reviewedDeferred[0].id -ne
    "variable-neighborhood-decomposition-search") {
    throw "v0.27 advanced VNS validation: VNDS reviewed entry is missing."
}

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\algorithm-catalog.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$ids =
    @($catalog.algorithms |
      ForEach-Object { [string]$_.id })

foreach ($id in @(
    "reduced-variable-neighborhood-search",
    "general-variable-neighborhood-search",
    "skewed-variable-neighborhood-search-hansen-mladenovic-2001"
)) {
    if ($ids -notcontains $id) {
        throw "v0.27 advanced VNS validation: documentation catalog is missing '$id'."
    }
}

if (@($catalog.algorithms).Count -lt 19) {
    throw "v0.27 advanced VNS validation: expected at least nineteen public algorithms."
}

$readme = Read-Utf8 "README.md"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "reduced-variable-neighborhood-search",
    "general-variable-neighborhood-search",
    "skewed-variable-neighborhood-search-hansen-mladenovic-2001"
)) {
    if (-not $readme.Contains($marker)) {
        throw "v0.27 advanced VNS validation: README is missing '$marker'."
    }
}

Write-Host `
    "Advanced VNS validation passed: 3 executable variants (RVNS/GVNS/SVNS) + VNDS reviewed/deferred." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
