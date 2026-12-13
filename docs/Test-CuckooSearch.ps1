[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

$catalogPath = # Resolve the catalog path before reading its records.
    Join-Path $Root "docs\algorithm-catalog.json" # Resolve the catalog relative to this checkout.

$pagePath = # Resolve the documentation page in the configured checkout.
    Join-Path $Root "docs\pages\algorithms\cuckoo-search-yang-deb-2009.md"

$sourcePath =
    Join-Path $Root "src\MetaheuristicsPlatform\Algorithms\CuckooSearch\CuckooSearchOptimizer.cs"

foreach ($requiredPath in @(
    $catalogPath, # Supply the path to the catalog used by this check.
    $pagePath, # Select the rendered page whose content is read by this call.
    $sourcePath
)) {
    if (-not (Test-Path -LiteralPath $requiredPath -PathType Leaf)) { # Require this source artifact to exist as a file.
        throw "Scientific contract missing required file '$requiredPath'." # Report the specific required path that was absent.
    }
}

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $catalogPath, # Supply the path to the catalog used by this check.
        [System.Text.Encoding]::UTF8) |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entry = # Select the catalog entry associated with this documentation target.
    @(
        $catalog.algorithms |
        Where-Object {
            [string]$_.id -eq "cuckoo-search-yang-deb-2009"
        }
    )

if ($entry.Count -ne 1) { # Require exactly one matching catalog entry to avoid an ambiguous association.
    throw "Scientific contract expected exactly one structured catalog entry for cuckoo-search-yang-deb-2009."
}

if ([string]$entry[0].doi -ne "10.1109/NABIC.2009.5393690") {
    throw "Scientific contract DOI mismatch for cuckoo-search-yang-deb-2009."
}

if ([string]$entry[0].class -ne "CuckooSearchOptimizer") {
    throw "Scientific contract runtime class mismatch for cuckoo-search-yang-deb-2009."
}

if ([string]$entry[0].factoryMode -ne "direct") {
    throw "Scientific contract requires direct factory mode for cuckoo-search-yang-deb-2009."
}

$page = # Hold the rendered page text for the checks or updates below.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $pagePath, # Select the rendered page whose content is read by this call.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

if (-not $page.Contains("10.1109/NABIC.2009.5393690") -or
    -not $page.Contains("cuckoo-search-yang-deb-2009") -or
    -not $page.Contains("### Update equations / iterations")) {
    throw "Scientific contract page lacks structured identity/equation sections."
}

$source =
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $sourcePath,
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

if (-not $source.Contains("MetaheuristicAlgorithmIds.CuckooSearch") -or
    -not $source.Contains("CuckooSearchReferences")) {
    throw "Scientific contract source is not bound to the canonical ID/reference object."
}

Write-Host "Scientific structured contract GREEN: cuckoo-search-yang-deb-2009" -ForegroundColor Green
