[CmdletBinding()] # Give the orchestration script the standard advanced-script parameter behavior.
param( # Allow callers to select the checkout to build.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Both build phases below share the same root.

$ErrorActionPreference = "Stop" # Treat a failed phase as a terminating error.

& (Join-Path $Root "build\Build-Validated.ps1") -Root $Root # Build and validate the library and tests before generating the site.
& (Join-Path $Root "docs\build-documentation.ps1") -Root $Root # Generate and validate the documentation from the same checkout.

Write-Host "Full build completed." -ForegroundColor Green # Report success after both phases have completed.
