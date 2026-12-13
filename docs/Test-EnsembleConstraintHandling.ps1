[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param([string]$Root = (Split-Path -Parent $PSScriptRoot)) # Default to the repository containing this script while allowing an explicit checkout.
$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.
$pagePath = Join-Path $Root "docs\pages\algorithms\ensemble-constraint-handling-mallipeddi-suganthan-2010.md" # Resolve the input path used for the subsequent read or validation.
if (-not (Test-Path -LiteralPath $pagePath -PathType Leaf)) { throw "Scientific page is missing for ensemble-constraint-handling-mallipeddi-suganthan-2010." } # Check whether the selected path is available before using it.
$page = [System.IO.File]::ReadAllText($pagePath,[System.Text.Encoding]::UTF8) # Load the rendered page with explicit UTF-8 decoding.
foreach ($marker in @( # Check the required documentation markers one at a time.
        "## General description", # Require an overview of the algorithm.
        "## Technical specifications", # Require the implementation's technical details as a distinct section.
        "## Complexity", # Require an account of computational cost.
        "## Applicability", # Require a section that explains where the method applies.
        "## Detailed operation", # Require a section that explains the algorithm's main steps.
        "## Parameters", # Require the method's settings to be described.
        "## API example", # Require a usage example in the checked material.
        "## Stable factory ID", # Require the stable key used for catalog lookup.
        "## Mathematical details", # Require a section for the method's mathematical formulation.
        "### Problem formulation", # Require the problem formulation that defines the method's inputs and objective.
        "### Update equations / iterations", # Require the update rules or a description of the iteration.
        "### Assumptions", # Require explicit assumptions for applying the method.
        "### Convergence conditions", # Require a section covering convergence conditions and their limits.
        "### Scientific references", # Require a section that identifies the supporting scientific sources.
        "ensemble-constraint-handling-mallipeddi-suganthan-2010", # Keep this text entry in the order expected by its consumer.
        "10.1109/TEVC.2009.2033582" # Provide the recorded publication DOI for the current documentation entry.
)) { if (-not $page.Contains($marker)) { throw ("Scientific page marker missing for ensemble-constraint-handling-mallipeddi-suganthan-2010: {0}" -f $marker) } } # Report the failure of this validation case and stop that path.
$catalog=[System.IO.File]::ReadAllText((Join-Path $Root "docs\algorithm-catalog.json"),[System.Text.Encoding]::UTF8)|ConvertFrom-Json # Set the catalog for the operations that follow.
$entries=@($catalog.algorithms|Where-Object { [string]$_.id -eq "ensemble-constraint-handling-mallipeddi-suganthan-2010" }) # Collect the entries for the next processing step.
if ($entries.Count -ne 1) { throw "Scientific catalog identity count mismatch for ensemble-constraint-handling-mallipeddi-suganthan-2010." } # Choose this case from the comparison with the expected value.
if ([string]$entries[0].doi -ne "10.1109/TEVC.2009.2033582") { throw "Scientific catalog DOI mismatch for ensemble-constraint-handling-mallipeddi-suganthan-2010." } # Choose this case from the comparison with the expected value.
Write-Host "Scientific structured contract GREEN: ensemble-constraint-handling-mallipeddi-suganthan-2010" -ForegroundColor Green # Emit the operation status to the runner log.
