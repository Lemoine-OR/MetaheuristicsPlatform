[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param([string]$Root = (Split-Path -Parent $PSScriptRoot)) # Default to the repository containing this script while allowing an explicit checkout.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

$pagePath = # Resolve the documentation page in the configured checkout.
    Join-Path $Root <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> `
        "docs\pages\algorithms\general-mip-feasibility-pump-bertacco-fischetti-lodi-2007.md" # Identify the source or generated artifact consumed by this operation.

if (-not (Test-Path -LiteralPath $pagePath -PathType Leaf)) { # Require the expected rendered page before inspecting its contents.
    throw "Matheuristic page missing for general-mip-feasibility-pump-bertacco-fischetti-lodi-2007." # Report the missing path as a validation failure.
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
        "general-mip-feasibility-pump-bertacco-fischetti-lodi-2007", # Keep this text entry in the order expected by its consumer.
        "10.1016/j.disopt.2006.10.001", # Provide the recorded publication DOI for the current documentation entry.
        "## Reproduction mode", # Require the documentation to state how the result can be reproduced.
        "mechanism-preserving-platform-adaptation", # Keep this text entry in the order expected by its consumer.
        "IExactRepairMatheuristicDomain", # Keep this text entry in the order expected by its consumer.
        "ExactRepairRequest", # Keep this text entry in the order expected by its consumer.
        "MatheuristicOptimizationResult" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $page.Contains($marker)) { # Treat a missing required marker as a validation failure.
        throw ( # Report the missing marker so the affected input can be identified.
            "Matheuristic page marker missing for general-mip-feasibility-pump-bertacco-fischetti-lodi-2007: {0}" -f # Fill the placeholders using the values supplied on the following lines.
            $marker) # Finish evaluating the enclosed input before the next operation.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

Write-Host "Matheuristic scientific contract GREEN: general-mip-feasibility-pump-bertacco-fischetti-lodi-2007" -ForegroundColor Green # Emit the operation status to the runner log.
