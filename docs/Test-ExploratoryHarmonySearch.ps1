[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param([string]$Root = (Split-Path -Parent $PSScriptRoot)) # Default to the repository containing this script while allowing an explicit checkout.
$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8File([string]$Relative) { # Keep the work and temporary values for Read-Utf8File local to this helper.
    $p=Join-Path $Root $Relative
    if(-not(Test-Path -LiteralPath $p -PathType Leaf)){throw "EHS validation: missing '$Relative'."}
    return [System.IO.File]::ReadAllText($p,[System.Text.Encoding]::UTF8) # Return the stated value or end the helper on this control path.
} # Return control to the caller after Read-Utf8File completes.
$optimizer=Read-Utf8File "src\\MetaheuristicsPlatform\\Algorithms\\HarmonySearch\\ExploratoryHarmonySearchOptimizer.cs"
$parameters=Read-Utf8File "src\\MetaheuristicsPlatform\\Algorithms\\HarmonySearch\\ExploratoryHarmonySearchParameters.cs"
$tests=Read-Utf8File "tests\\MetaheuristicsPlatform.Tests\\ExploratoryHarmonySearchTests.cs"
$page=Read-Utf8File "docs\\pages\\algorithms\\exploratory-harmony-search-das-mukhopadhyay-roy-abraham-panigrahi-2011.md" # Retain the page for rendering or validation.
$science=$optimizer+$parameters+$page

foreach($marker in @( # Check each required content marker against the generated documentation.
    "exploratory-harmony-search-das-mukhopadhyay-roy-abraham-panigrahi-2011",
    "10.1109/TSMCB.2010.2046035",
    "ExploratoryHarmonySearchOptimizer",
    "StandardDeviationMultiplier",
    "Math.Sqrt(variance)",
    "1.17",
    "0.99",
    "0.33"
)){
    if(-not $science.Contains([string]$marker)){ # Check that this source or generated artifact contains the required marker.
        throw "EHS validation: scientific marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.
foreach($marker in @( # Check each required content marker against the generated documentation.
    "PublishedDefaultKIsOnePointOneSeven",
    "FineTuningWidthUsesHarmonyMemoryStandardDeviation",
    "FactoryCreatesScientificIdentity"
)){
    if(-not $tests.Contains([string]$marker)){ # Check that this source or generated artifact contains the required marker.
        throw "EHS validation: focused test '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.
foreach($marker in @( # Check each required content marker against the generated documentation.
    "## API example","### Problem formulation","### Update equations / iterations",
    "### Assumptions","### Convergence conditions","### Scientific references"
)){
    if(-not $page.Contains($marker)){ # Check that this source or generated artifact contains the required marker.
        throw "EHS validation: page marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.
Write-Host "EHS scientific validation passed." -ForegroundColor Green # Emit the operation status to the runner log.
