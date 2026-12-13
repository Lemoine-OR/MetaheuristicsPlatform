[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param([string]$Root = (Split-Path -Parent $PSScriptRoot)) # Default to the repository containing this script while allowing an explicit checkout.
$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

$catalogPath = Join-Path $Root "docs\algorithm-catalog.json" # Read catalog metadata from the checked-out repository.
$catalog = [System.IO.File]::ReadAllText($catalogPath,[System.Text.Encoding]::UTF8) | ConvertFrom-Json # Set the catalog for the operations that follow.
$entry = @($catalog.algorithms | Where-Object { [string]$_.id -eq "nsga-ii-deb-pratap-agarwal-meyarivan-2002" }) # Set the entry for the operations that follow.

if ($entry.Count -ne 1) { # Require exactly one matching catalog entry to avoid an ambiguous association.
    throw "Scientific contract: expected exactly one nsga-ii-deb-pratap-agarwal-meyarivan-2002 catalog entry." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if ([string]$entry[0].doi -ne "10.1109/4235.996017") { # Check the stated validation precondition.
    throw "Scientific contract: DOI mismatch for nsga-ii-deb-pratap-agarwal-meyarivan-2002." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if (-not ([string]$entry[0].update).Contains('\begin{aligned}')) { # Check that this source or generated artifact contains the required marker.
    throw "Scientific contract: aligned update formula missing for nsga-ii-deb-pratap-agarwal-meyarivan-2002." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$pagePath = Join-Path $Root "docs\\pages\\algorithms\\nsga-ii-deb-pratap-agarwal-meyarivan-2002.md" # Resolve the input path used for the subsequent read or validation.
if (-not (Test-Path -LiteralPath $pagePath -PathType Leaf)) { # Require the expected rendered page before inspecting its contents.
    throw "Scientific contract: page missing for nsga-ii-deb-pratap-agarwal-meyarivan-2002." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$pageText = [System.IO.File]::ReadAllText($pagePath,[System.Text.Encoding]::UTF8) # Retain the page text for rendering or validation.
if (-not $pageText.Contains("## API example") -or # Check the presence of the expected marker in the selected input.
    -not $pageText.Contains("10.1109/4235.996017")) { # Allow this alternative to satisfy the check.
    throw "Scientific contract: page contract incomplete for nsga-ii-deb-pratap-agarwal-meyarivan-2002." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

Write-Host "Scientific structured contract GREEN: nsga-ii-deb-pratap-agarwal-meyarivan-2002" # Emit the operation status to the runner log.
