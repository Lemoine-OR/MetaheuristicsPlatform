[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param([string]$Root = (Split-Path -Parent $PSScriptRoot)) # Default to the repository containing this script while allowing an explicit checkout.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

$pagePath = Join-Path $Root "docs\pages\reference-grade\scientific-reference-integrity.md" # Resolve the input path used for the subsequent read or validation.
$sourcePath = Join-Path $Root "src\MetaheuristicsPlatform\ReferenceGrade\ScientificReferenceIntegrity.cs" # Resolve the input path used for the subsequent read or validation.

foreach ($path in @($pagePath,$sourcePath)) { # Process the current source or artifact path before advancing the input collection.
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { # Require the resolved input to exist as a file.
        throw "Reference-grade consolidation file missing: $path" # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
} # Complete the work for the current source or artifact path before moving to the next item.

$page = [System.IO.File]::ReadAllText($pagePath,[System.Text.Encoding]::UTF8) # Load the rendered page with explicit UTF-8 decoding.
$source = [System.IO.File]::ReadAllText($sourcePath,[System.Text.Encoding]::UTF8) # Set the source for the operations that follow.

foreach ($marker in @( # Check the required documentation markers one at a time.
        "## Purpose", # Use this heading to identify and organize the associated documentation section.
        "## Contract", # Use this heading to identify and organize the associated documentation section.
        "## Invariants", # Use this heading to identify and organize the associated documentation section.
        "## API example", # Require a usage example in the checked material.
        "## Failure modes", # Use this heading to identify and organize the associated documentation section.
        "## Stability guarantee", # Use this heading to identify and organize the associated documentation section.
        "## Versioning rule", # Use this heading to identify and organize the associated documentation section.
        "## Validation",        "reference-grade-scientific-reference-integrity", # Use this heading to identify and organize the associated documentation section.
        "v0.172.0" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $page.Contains($marker)) { # Treat a missing required marker as a validation failure.
        throw "Reference-grade page marker missing: $marker" # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

foreach ($marker in @( # Check the required documentation markers one at a time.
        "public static class ScientificReferenceIntegrity", # Keep this text entry in the order expected by its consumer.
        "NormalizeDoi" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $source.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Reference-grade source marker missing: $marker" # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

Write-Host "Reference-grade contract GREEN: reference-grade-scientific-reference-integrity" -ForegroundColor Green # Emit the operation status to the runner log.
