[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param([string]$Root = (Split-Path -Parent $PSScriptRoot)) # Default to the repository containing this script while allowing an explicit checkout.
$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8File([string]$Relative) { # Keep the work and temporary values for Read-Utf8File local to this helper.
    $p=Join-Path $Root $Relative # Supply the relative value to the operation.
    if(-not(Test-Path -LiteralPath $p -PathType Leaf)){throw "aHSDE validation: missing '$Relative'."} # Report the failure of this validation case and stop that path.
    return [System.IO.File]::ReadAllText($p,[System.Text.Encoding]::UTF8) # Return the stated value or end the helper on this control path.
} # Return control to the caller after Read-Utf8File completes.
$optimizer=Read-Utf8File "src\\MetaheuristicsPlatform\\Algorithms\\HarmonySearch\\AdaptiveHarmonySearchDifferentialEvolutionOptimizer.cs" # Set the optimizer for the operations that follow.
$parameters=Read-Utf8File "src\\MetaheuristicsPlatform\\Algorithms\\HarmonySearch\\AdaptiveHarmonySearchDifferentialEvolutionParameters.cs" # Set the parameters for the operations that follow.
$tests=Read-Utf8File "tests\\MetaheuristicsPlatform.Tests\\AdaptiveHarmonySearchDifferentialEvolutionTests.cs" # Set the tests for the operations that follow.
$page=Read-Utf8File "docs\\pages\\algorithms\\adaptive-harmony-search-differential-evolution-zhao-li-hao-liu-yuan-2020.md" # Retain the page for rendering or validation.
$science=$optimizer+$parameters+$page # Set the science for the operations that follow.

foreach($marker in @( # Check each required content marker against the generated documentation.
    "adaptive-harmony-search-differential-evolution-zhao-li-hao-liu-yuan-2020", # Keep this text entry in the order expected by its consumer.
    "10.3390/app10082916", # Provide the recorded publication DOI for the current documentation entry.
    "AdaptiveHarmonySearchDifferentialEvolutionOptimizer", # Keep this text entry in the order expected by its consumer.
    "DE/best/2", # Keep this text entry in the order expected by its consumer.
    "WeightedLehmerMean", # Keep this text entry in the order expected by its consumer.
    "MinimumHarmonyMemorySize", # Keep this text entry in the order expected by its consumer.
    "MaximumHarmonyMemorySizePerDimension", # Keep this text entry in the order expected by its consumer.
    "LearningPeriod", # Keep this text entry in the order expected by its consumer.
    "0.99" # Keep this text entry in the order expected by its consumer.
)){ # Finish establishing the input list before visiting its entries.
    if(-not $science.Contains([string]$marker)){ # Check that this source or generated artifact contains the required marker.
        throw "aHSDE validation: scientific marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.
foreach($marker in @( # Check each required content marker against the generated documentation.
    "AdaptiveSampleIsClampedToPublishedRange", # Keep this text entry in the order expected by its consumer.
    "LinearHarmonyMemoryReductionIsDocumented", # Keep this text entry in the order expected by its consumer.
    "MaximizationIsRejected", # Keep this text entry in the order expected by its consumer.
    "FactoryCreatesScientificIdentity" # Keep this text entry in the order expected by its consumer.
)){ # Finish establishing the input list before visiting its entries.
    if(-not $tests.Contains([string]$marker)){ # Check that this source or generated artifact contains the required marker.
        throw "aHSDE validation: focused test '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.
foreach($marker in @( # Check each required content marker against the generated documentation.
    "## API example","### Problem formulation","### Update equations / iterations", # Use this heading to identify and organize the associated documentation section.
    "### Assumptions","### Convergence conditions","### Scientific references" # Use this heading to identify and organize the associated documentation section.
)){ # Finish establishing the input list before visiting its entries.
    if(-not $page.Contains($marker)){ # Check that this source or generated artifact contains the required marker.
        throw "aHSDE validation: page marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.
Write-Host "aHSDE scientific validation passed." -ForegroundColor Green # Emit the operation status to the runner log.
