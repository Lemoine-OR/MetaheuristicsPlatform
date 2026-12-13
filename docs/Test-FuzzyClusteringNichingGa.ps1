[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

$pagePath = # Resolve the documentation page in the configured checkout.
    Join-Path $Root <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> `
        "docs\pages\algorithms\fuzzy-clustering-niching-ga-imrani-bouroumi-zine-limouri-2000.md" # Identify the source or generated artifact consumed by this operation.

if (-not (Test-Path -LiteralPath $pagePath -PathType Leaf)) { # Require the expected rendered page before inspecting its contents.
    throw "Scientific page missing for fuzzy-clustering-niching-ga-imrani-bouroumi-zine-limouri-2000." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$page = # Hold the rendered page text for the checks or updates below.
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
    "fuzzy-clustering-niching-ga-imrani-bouroumi-zine-limouri-2000", # Keep this text entry in the order expected by its consumer.
    "10.1016/S1389-0417(99)00013-3" # Provide the recorded publication DOI for the current documentation entry.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $page.Contains($marker)) { # Treat a missing required marker as a validation failure.
        throw ( # Report the missing marker so the affected input can be identified.
            "Scientific page marker missing for fuzzy-clustering-niching-ga-imrani-bouroumi-zine-limouri-2000: {0}" -f # Fill the placeholders using the values supplied on the following lines.
            $marker) # Finish evaluating the enclosed input before the next operation.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        (Join-Path $Root "docs\algorithm-catalog.json"), # Pass this argument to ReadAllText as part of the current transformation.
        [System.Text.Encoding]::UTF8) | # Pass this argument to ReadAllText as part of the current transformation.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entries = # Collect the records to inspect or render in the next stage.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $catalog.algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Filter the catalog records using their stable identifiers.
            [string]$_.id -eq "fuzzy-clustering-niching-ga-imrani-bouroumi-zine-limouri-2000" # Supply the text value, expanding the interpolated fields as required.
        } # Finish matching the requested catalog identity.
    ) # Finish collecting the inputs for the next operation.

if ($entries.Count -ne 1) { # Check the number of matching entries before using the result.
    throw "Scientific catalog identity count mismatch for fuzzy-clustering-niching-ga-imrani-bouroumi-zine-limouri-2000." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if ([string]$entries[0].doi -ne "10.1016/S1389-0417(99)00013-3") { # Check the stated validation precondition.
    throw "Scientific catalog DOI mismatch for fuzzy-clustering-niching-ga-imrani-bouroumi-zine-limouri-2000." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

Write-Host "Scientific multimodal contract GREEN: fuzzy-clustering-niching-ga-imrani-bouroumi-zine-limouri-2000" -ForegroundColor Green # Emit the operation status to the runner log.
