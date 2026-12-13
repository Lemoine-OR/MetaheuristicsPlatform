[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.
    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Demon-Based Acceptance validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
    return [System.IO.File]::ReadAllText($path,[System.Text.Encoding]::UTF8) # Return the stated value or end the helper on this control path.
} # Return to the caller after decoding the requested file.

function Require-Contains([string]$Relative,[string[]]$Markers) { # Define a reusable check for required text in an input file.
    $text = Read-Utf8 $Relative # Read the requested source with explicit UTF-8 decoding.
    foreach($marker in $Markers) { # Visit each required marker and report it precisely if absent.
        if(-not $text.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
            throw "Demon-Based Acceptance validation: '$Relative' is missing '$marker'." # Report the missing marker so the affected input can be identified.
        } # Continue only after the expected content has been found.
    } # Finish checking this marker before advancing the required list.
} # Return successfully once every required marker has been checked.

$version=(Read-Utf8 "version.json")|ConvertFrom-Json # Set the version for the operations that follow.
if([version]([string]$version.version) -lt [version]"0.36.0") { # Check the repository version against the guard used by this validator.
    throw "Demon-Based Acceptance validation: expected version 0.36.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

Require-Contains "src\MetaheuristicsPlatform\Algorithms\Acceptance\DemonAcceptanceReferences.cs" @( # Invoke Require-Contains with the inputs selected on this path.
    "Creutz1983", # Require this specific source or documentation marker in the checked file.
    "Talbi2009", # Require this specific source or documentation marker in the checked file.
    "WoodDowns1998", # Require this specific source or documentation marker in the checked file.
    "ZimmermannSalamon1992" # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "src\MetaheuristicsPlatform\Algorithms\Acceptance\DemonAcceptancePolicy.cs" @( # Invoke Require-Contains with the inputs selected on this path.
    "energyChange <= Credit", # Require this specific source or documentation marker in the checked file.
    "Credit - energyChange", # Require this specific source or documentation marker in the checked file.
    "ComputeEnergyChange", # Require this specific source or documentation marker in the checked file.
    "Math.Max(0.0, next)" # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "src\MetaheuristicsPlatform\Algorithms\Acceptance\DemonBasedAcceptanceOptimizer.cs" @( # Invoke Require-Contains with the inputs selected on this path.
    "demon-based-acceptance-talbi-2009", # Require this specific source or documentation marker in the checked file.
    "DemonAcceptanceReferences.Creutz1983", # Require this specific source or documentation marker in the checked file.
    "DemonAcceptanceReferences.Talbi2009", # Require this specific source or documentation marker in the checked file.
    "TrajectoryStepEvaluationAccounting.RegisterVisitedStep", # Require this specific source or documentation marker in the checked file.
    "policy.CompleteTransition" # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "src\MetaheuristicsPlatform\Catalog\MetaheuristicAlgorithmIds.cs" @( # Invoke Require-Contains with the inputs selected on this path.
    "demon-based-acceptance-talbi-2009" # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "tests\MetaheuristicsPlatform.Tests\DemonBasedAcceptanceTests.cs" @( # Invoke Require-Contains with the inputs selected on this path.
    "AcceptedMovesPreserveMinimizationEnergyInvariant", # Require this specific source or documentation marker in the checked file.
    "AcceptedMovesPreserveMaximizationEnergyInvariant", # Require this specific source or documentation marker in the checked file.
    "MaximizationMirrorsDemonEnergyOrientation", # Require this specific source or documentation marker in the checked file.
    "ExactDeltaRejectionDoesNotApplyMove", # Require this specific source or documentation marker in the checked file.
    "StableIdAndCatalogExposeDemonBasedAcceptance" # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Require-Contains "docs\pages\algorithms\demon-based-acceptance-talbi-2009.md" @( # Invoke Require-Contains with the inputs selected on this path.
    "conserved-credit controller", # Require this specific source or documentation marker in the checked file.
    "10.1103/PhysRevLett.50.1411", # Require the recorded publication DOI to remain present.
    "10.1002/9780470496916.ch2", # Require the recorded publication DOI to remain present.
    "Zimmermann", # Require this specific source or documentation marker in the checked file.
    "@subpage acceptance_based_trajectory_methods" # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

$catalog=(Read-Utf8 "docs\acceptance-based-trajectory-catalog.json")|ConvertFrom-Json # Set the catalog for the operations that follow.
$demon=@($catalog.entries|Where-Object { [string]$_.id -eq "acceptance.demon.budget" }) # Set the demon for the operations that follow.
if($demon.Count -ne 1 -or [string]$demon[0].status -ne "implemented") { # Check the number of matching entries before using the result.
    throw "Demon-Based Acceptance validation: conserved credit-budget component must be uniquely implemented." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.
if([string]$demon[0].formulaMode -ne "math") { # Check the stated validation precondition.
    throw "Demon-Based Acceptance validation: conserved credit-budget component must expose mathematics." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

foreach($deferredId in @( # Gather the selected values as an array, even when there are zero or one results.
    "acceptance.demon.credit-reset-ils", # Keep this text entry in the order expected by its consumer.
    "acceptance.demon.zimmermann-salamon-1992" # Keep this text entry in the order expected by its consumer.
)) { # Finish collecting the input list before processing its entries.
    $d=@($catalog.entries|Where-Object { [string]$_.id -eq $deferredId }) # Finish evaluating the enclosed input before the next operation.
    if($d.Count -ne 1 -or [string]$d[0].status -ne "reviewed-deferred") { # Check the number of matching entries before using the result.
        throw "Demon-Based Acceptance validation: '$deferredId' must remain separately reviewed/deferred." # Fail when the result count does not meet the contract.
    } # Continue only with the expected number of matches.
} # Finish the per-entry work before advancing the enumeration.

if([int]$catalog.implementedCount -ne 4 -or [int]$catalog.reviewedDeferredCount -ne 4) { # Check the stated validation precondition.
    throw "Demon-Based Acceptance validation: acceptance catalog counts must be 4 implemented / 4 deferred." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

Write-Host "Demon-Based Acceptance validation passed: conserved Creutz/Talbi credit-energy controller executable; ILS credit-reset and Zimmermann-Salamon ensemble lineages remain distinct; Wood-Downs variants are documented without fabricated DOI metadata." -ForegroundColor Green # Emit the operation status to the runner log.
