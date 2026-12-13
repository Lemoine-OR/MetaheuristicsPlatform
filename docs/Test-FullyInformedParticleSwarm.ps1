[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
)

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

$catalogPath = Join-Path $Root "docs\algorithm-catalog.json"
$pagePath = Join-Path $Root "docs\pages\algorithms\fully-informed-particle-swarm-mendes-kennedy-neves-2004.md"
$sourcePath = Join-Path $Root "src\MetaheuristicsPlatform\Algorithms\PSO\Scientific\FullyInformedParticleSwarmOptimizer.cs"

foreach ($requiredPath in @($catalogPath, $pagePath, $sourcePath)) {
    if (-not (Test-Path -LiteralPath $requiredPath -PathType Leaf)) {
        throw "Scientific contract missing required file '$requiredPath'."
    }
}

$catalog =
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $catalogPath,
        [System.Text.Encoding]::UTF8) |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entry =
    @(
        $catalog.algorithms |
        Where-Object {
            [string]$_.id -eq "fully-informed-particle-swarm-mendes-kennedy-neves-2004"
        }
    )

if ($entry.Count -ne 1) { # Require exactly one matching catalog entry to avoid an ambiguous association.
    throw "Scientific contract expected exactly one catalog entry for fully-informed-particle-swarm-mendes-kennedy-neves-2004."
}

if ([string]$entry[0].doi -ne "10.1109/TEVC.2004.826074") {
    throw "Scientific contract DOI mismatch for fully-informed-particle-swarm-mendes-kennedy-neves-2004."
}

if ([string]$entry[0].class -ne "FullyInformedParticleSwarmOptimizer") {
    throw "Scientific contract runtime-class mismatch for fully-informed-particle-swarm-mendes-kennedy-neves-2004."
}

if ([string]$entry[0].factoryMode -ne "direct") {
    throw "Scientific contract requires direct factory mode for fully-informed-particle-swarm-mendes-kennedy-neves-2004."
}

$page =
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $pagePath,
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

foreach ($requiredText in @(
    "10.1109/TEVC.2004.826074",
    "fully-informed-particle-swarm-mendes-kennedy-neves-2004",
    "## API example", # Require a usage example in the checked material.
    "### Update equations / iterations"
)) {
    if (-not $page.Contains($requiredText)) {
        throw "Scientific page lacks required text '$requiredText'."
    }
}

$source =
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $sourcePath,
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

if (-not $source.Contains("MetaheuristicAlgorithmIds.FullyInformedParticleSwarm") -or
    -not $source.Contains("FullyInformedPsoReferences")) {
    throw "Scientific source is not bound to the canonical ID/reference object."
}

Write-Host "Scientific structured contract GREEN: fully-informed-particle-swarm-mendes-kennedy-neves-2004" -ForegroundColor Green
