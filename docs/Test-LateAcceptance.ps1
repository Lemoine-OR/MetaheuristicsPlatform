[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.
    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Late Acceptance validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
    return [System.IO.File]::ReadAllText($path,[System.Text.Encoding]::UTF8) # Return the stated value or end the helper on this control path.
} # Return to the caller after decoding the requested file.

function Require-Contains([string]$Relative,[string[]]$Markers) { # Define a reusable check for required text in an input file.
    $text = Read-Utf8 $Relative # Read the requested source with explicit UTF-8 decoding.
    foreach($marker in $Markers) { # Visit each required marker and report it precisely if absent.
        if(-not $text.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
            throw "Late Acceptance validation: '$Relative' is missing '$marker'." # Report the missing marker so the affected input can be identified.
        } # Continue only after the expected content has been found.
    } # Finish checking this marker before advancing the required list.
} # Return successfully once every required marker has been checked.

$version=(Read-Utf8 "version.json")|ConvertFrom-Json # Set the version for the operations that follow.
if([version]([string]$version.version) -lt [version]"0.35.0") { # Check the repository version against the guard used by this validator.
    throw "Late Acceptance validation: expected version 0.35.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

Require-Contains "src\MetaheuristicsPlatform\Algorithms\Acceptance\LateAcceptancePolicy.cs" @( # Invoke Require-Contains with the inputs selected on this path.
    "CurrentReference", # Require this specific source or documentation marker in the checked file.
    "CompleteTransition", # Require this specific source or documentation marker in the checked file.
    "IsNoWorse", # Require this specific source or documentation marker in the checked file.
    "TrajectoryObjectiveComparison.IsBetter" # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "src\MetaheuristicsPlatform\Algorithms\Acceptance\LateAcceptanceHillClimbingOptimizer.cs" @( # Invoke Require-Contains with the inputs selected on this path.
    "late-acceptance-hill-climbing-burke-bykov-2017", # Require this specific source or documentation marker in the checked file.
    "LateAcceptanceReferences.BurkeBykov2017", # Require this specific source or documentation marker in the checked file.
    "TrajectoryStepEvaluationAccounting.RegisterVisitedStep", # Require this specific source or documentation marker in the checked file.
    "policy.CompleteTransition" # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "src\MetaheuristicsPlatform\Catalog\MetaheuristicAlgorithmIds.cs" @( # Invoke Require-Contains with the inputs selected on this path.
    "late-acceptance-hill-climbing-burke-bykov-2017" # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "docs\pages\algorithms\late-acceptance-hill-climbing-burke-bykov-2017.md" @( # Invoke Require-Contains with the inputs selected on this path.
    "final Burke-Bykov formulation", # Require this specific source or documentation marker in the checked file.
    "10.1016/j.ejor.2016.07.012", # Require the recorded publication DOI to remain present.
    "HistoryLength = 1", # Require this specific source or documentation marker in the checked file.
    "@subpage acceptance_based_trajectory_methods" # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

$catalog=(Read-Utf8 "docs\acceptance-based-trajectory-catalog.json")|ConvertFrom-Json # Set the catalog for the operations that follow.
$lahc=@($catalog.entries|Where-Object { [string]$_.id -eq "acceptance.lahc.burke-bykov-2017" }) # Set the lahc for the operations that follow.
if($lahc.Count -ne 1 -or [string]$lahc[0].status -ne "implemented") { # Check the number of matching entries before using the result.
    throw "Late Acceptance validation: LAHC component entry must be uniquely implemented." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.
if([string]$lahc[0].doi -ne "10.1016/j.ejor.2016.07.012") { # Check the stated validation precondition.
    throw "Late Acceptance validation: incorrect LAHC DOI." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

foreach($demonId in @( # Gather the selected values as an array, even when there are zero or one results.
    "acceptance.demon.budget", # Keep this text entry in the order expected by its consumer.
    "acceptance.demon.zimmermann-salamon-1992" # Keep this text entry in the order expected by its consumer.
)) { # Finish collecting the input list before processing its entries.
    $d=@($catalog.entries|Where-Object { [string]$_.id -eq $demonId }) # Finish evaluating the enclosed input before the next operation.
    if($d.Count -ne 1) { # Check the number of matching entries before using the result.
        throw "Late Acceptance validation: distinct Demon entry '$demonId' must remain cataloged." # Fail when the result count does not meet the contract.
    } # Continue only with the expected number of matches.
} # Finish the per-entry work before advancing the enumeration.

Write-Host "Late Acceptance validation passed: final Burke-Bykov LAHC executable; distinct Demon identities remain separately cataloged." -ForegroundColor Green # Emit the operation status to the runner log.
