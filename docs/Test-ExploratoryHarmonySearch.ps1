[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param([string]$Root = (Split-Path -Parent $PSScriptRoot)) # Default to the repository containing this script while allowing an explicit checkout.
$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8File([string]$Relative) { # Keep the work and temporary values for Read-Utf8File local to this helper.
    $p=Join-Path $Root $Relative # Supply the relative value to the operation.
    if(-not(Test-Path -LiteralPath $p -PathType Leaf)){throw "EHS validation: missing '$Relative'."} # Report the failure of this validation case and stop that path.
    return [System.IO.File]::ReadAllText($p,[System.Text.Encoding]::UTF8) # Return the stated value or end the helper on this control path.
} # Return control to the caller after Read-Utf8File completes.
$optimizer=Read-Utf8File "src\\MetaheuristicsPlatform\\Algorithms\\HarmonySearch\\ExploratoryHarmonySearchOptimizer.cs" # Set the optimizer for the operations that follow.
$parameters=Read-Utf8File "src\\MetaheuristicsPlatform\\Algorithms\\HarmonySearch\\ExploratoryHarmonySearchParameters.cs" # Set the parameters for the operations that follow.
$tests=Read-Utf8File "tests\\MetaheuristicsPlatform.Tests\\ExploratoryHarmonySearchTests.cs" # Set the tests for the operations that follow.
$page=Read-Utf8File "docs\\pages\\algorithms\\exploratory-harmony-search-das-mukhopadhyay-roy-abraham-panigrahi-2011.md" # Retain the page for rendering or validation.
$science=$optimizer+$parameters+$page # Set the science for the operations that follow.

foreach($marker in @( # Check each required content marker against the generated documentation.
    "exploratory-harmony-search-das-mukhopadhyay-roy-abraham-panigrahi-2011", # Keep this text entry in the order expected by its consumer.
    "10.1109/TSMCB.2010.2046035", # Provide the recorded publication DOI for the current documentation entry.
    "ExploratoryHarmonySearchOptimizer", # Keep this text entry in the order expected by its consumer.
    "StandardDeviationMultiplier", # Keep this text entry in the order expected by its consumer.
    "Math.Sqrt(variance)", # Keep this text entry in the order expected by its consumer.
    "1.17", # Keep this text entry in the order expected by its consumer.
    "0.99", # Keep this text entry in the order expected by its consumer.
    "0.33" # Keep this text entry in the order expected by its consumer.
)){ # Finish establishing the input list before visiting its entries.
    if(-not $science.Contains([string]$marker)){ # Check that this source or generated artifact contains the required marker.
        throw "EHS validation: scientific marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.
foreach($marker in @( # Check each required content marker against the generated documentation.
    "PublishedDefaultKIsOnePointOneSeven", # Keep this text entry in the order expected by its consumer.
    "FineTuningWidthUsesHarmonyMemoryStandardDeviation", # Keep this text entry in the order expected by its consumer.
    "FactoryCreatesScientificIdentity" # Keep this text entry in the order expected by its consumer.
)){ # Finish establishing the input list before visiting its entries.
    if(-not $tests.Contains([string]$marker)){ # Check that this source or generated artifact contains the required marker.
        throw "EHS validation: focused test '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.
foreach($marker in @( # Check each required content marker against the generated documentation.
    "## API example","### Problem formulation","### Update equations / iterations", # Use this heading to identify and organize the associated documentation section.
    "### Assumptions","### Convergence conditions","### Scientific references" # Use this heading to identify and organize the associated documentation section.
)){ # Finish establishing the input list before visiting its entries.
    if(-not $page.Contains($marker)){ # Check that this source or generated artifact contains the required marker.
        throw "EHS validation: page marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.
Write-Host "EHS scientific validation passed." -ForegroundColor Green # Emit the operation status to the runner log.
