[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param([string]$Root = (Split-Path -Parent $PSScriptRoot)) # Default to the repository containing this script while allowing an explicit checkout.
$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8File([string]$Relative) { # Keep the work and temporary values for Read-Utf8File local to this helper.
    $p=Join-Path $Root $Relative
    if(-not(Test-Path -LiteralPath $p -PathType Leaf)){throw "NSHS validation: missing '$Relative'."}
    return [System.IO.File]::ReadAllText($p,[System.Text.Encoding]::UTF8) # Return the stated value or end the helper on this control path.
} # Return control to the caller after Read-Utf8File completes.
$optimizer=Read-Utf8File "src\\MetaheuristicsPlatform\\Algorithms\\HarmonySearch\\NovelSelfAdaptiveHarmonySearchOptimizer.cs"
$parameters=Read-Utf8File "src\\MetaheuristicsPlatform\\Algorithms\\HarmonySearch\\NovelSelfAdaptiveHarmonySearchParameters.cs"
$tests=Read-Utf8File "tests\\MetaheuristicsPlatform.Tests\\NovelSelfAdaptiveHarmonySearchTests.cs"
$page=Read-Utf8File "docs\\pages\\algorithms\\novel-self-adaptive-harmony-search-luo-2013.md" # Retain the page for rendering or validation.
$science=$optimizer+$parameters+$page

foreach($marker in @( # Check each required content marker against the generated documentation.
    "novel-self-adaptive-harmony-search-luo-2013",
    "10.1155/2013/653749",
    "NovelSelfAdaptiveHarmonySearchOptimizer",
    "1.0 - (1.0 / (dimension + 1.0))",
    "0.0001",
    "ReportedPitchAdjustmentRate => 0.0",
    "fstd"
)){
    if(-not $science.Contains([string]$marker)){ # Check that this source or generated artifact contains the required marker.
        throw "NSHS validation: scientific marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.
foreach($marker in @( # Check each required content marker against the generated documentation.
    "HmcrIsDimensionDerived",
    "ParIsRemoved",
    "MaximizationIsRejected",
    "FactoryCreatesScientificIdentity"
)){
    if(-not $tests.Contains([string]$marker)){ # Check that this source or generated artifact contains the required marker.
        throw "NSHS validation: focused test '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.
foreach($marker in @( # Check each required content marker against the generated documentation.
    "## API example","### Problem formulation","### Update equations / iterations",
    "### Assumptions","### Convergence conditions","### Scientific references"
)){
    if(-not $page.Contains($marker)){ # Check that this source or generated artifact contains the required marker.
        throw "NSHS validation: page marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.
Write-Host "NSHS scientific validation passed." -ForegroundColor Green # Emit the operation status to the runner log.
