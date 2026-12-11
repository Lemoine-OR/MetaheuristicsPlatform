[CmdletBinding()] # Give the preflight the standard advanced-script parameter behavior.
param( # Allow the caller to choose which checkout is validated.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Use the checkout containing this tool by default.
) # Both checks below receive the same resolved repository root.

$ErrorActionPreference = "Stop" # Stop on a validation error so automation cannot report a false pass.

& (Join-Path $Root "tools\Test-PowerShellSyntax.ps1") -Root $Root # Parse the maintained PowerShell scripts before running further validations.
& (Join-Path $Root "docs\Test-DocumentationParity.ps1") -Root $Root # Check catalog and documentation parity against that same checkout.

Write-Host "Automation preflight passed." -ForegroundColor Green # Report success after both prerequisite checks have returned.
