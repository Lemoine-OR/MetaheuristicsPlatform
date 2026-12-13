[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param([string]$Root = (Split-Path -Parent $PSScriptRoot)) # Default to the repository containing this script while allowing an explicit checkout.
$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

$catalogPath = # Resolve the catalog path before reading its records.
    Join-Path $Root "docs\algorithm-catalog.json" # Resolve the catalog relative to this checkout.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $catalogPath, # Supply the path to the catalog used by this check.
        [System.Text.Encoding]::UTF8) | # Pass this argument to ReadAllText as part of the current transformation.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entry = # Select the catalog entry associated with this documentation target.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $catalog.algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Filter the catalog records using their stable identifiers.
            [string]$_.id -eq # Compare the selected value with the required value using case-insensitive equality.
                "strength-pareto-evolutionary-algorithm-zitzler-thiele-1999" # Use this comparison value for the selection.
        } # Finish matching the requested catalog identity.
    ) # Finish collecting the inputs for the next operation.

if ($entry.Count -ne 1) { # Require exactly one matching catalog entry to avoid an ambiguous association.
    throw "Scientific contract: expected exactly one strength-pareto-evolutionary-algorithm-zitzler-thiele-1999 entry." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if ([string]$entry[0].doi -ne "10.1109/4235.797969") { # Check the stated validation precondition.
    throw "Scientific contract: DOI mismatch for strength-pareto-evolutionary-algorithm-zitzler-thiele-1999." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if (-not ([string]$entry[0].problem).Contains("ParetoMin") -or # Check the presence of the expected marker in the selected input.
    -not ([string]$entry[0].update).Contains('\begin{aligned}')) { # Allow this alternative to satisfy the check.
    throw "Scientific contract: native Pareto/aligned mathematics missing for strength-pareto-evolutionary-algorithm-zitzler-thiele-1999." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$pagePath = # Resolve the documentation page in the configured checkout.
    Join-Path $Root "docs\\pages\\algorithms\\strength-pareto-evolutionary-algorithm-zitzler-thiele-1999.md" # Resolve the child location relative to the selected base path.

if (-not (Test-Path -LiteralPath $pagePath -PathType Leaf)) { # Require the expected rendered page before inspecting its contents.
    throw "Scientific contract: page missing for strength-pareto-evolutionary-algorithm-zitzler-thiele-1999." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$pageText = # Retain the page text for rendering or validation.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $pagePath, # Select the rendered page whose content is read by this call.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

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
    "10.1109/4235.797969" # Provide the recorded publication DOI for the current documentation entry.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $pageText.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Scientific contract: page marker missing for strength-pareto-evolutionary-algorithm-zitzler-thiele-1999: $marker" # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

Write-Host "Scientific structured contract GREEN: strength-pareto-evolutionary-algorithm-zitzler-thiele-1999" # Emit the operation status to the runner log.
