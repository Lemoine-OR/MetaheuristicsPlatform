[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot), # Default source lookup to the repository containing the script.
    [string]$Version, # Accept the version input used by this script or helper.
    [Parameter(Mandatory=$true)][string]$OutputPath # Accept the output path input used by this script or helper.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

if ([string]::IsNullOrWhiteSpace($Version)) { # Choose this path based on whether the required text is present.
    $versionObject = [System.IO.File]::ReadAllText((Join-Path $Root "version.json"), [System.Text.Encoding]::UTF8) | ConvertFrom-Json # Set the version object for the operations that follow.
    $Version = [string]$versionObject.version # Set the version for the operations that follow.
} # Complete the actions selected by whether the required text is present.

$changelog = [System.IO.File]::ReadAllText((Join-Path $Root "CHANGELOG.md"), [System.Text.Encoding]::UTF8) # Set the changelog for the operations that follow.
$startMarker = "## [$Version]" # Set the start marker for the operations that follow.
$start = $changelog.IndexOf($startMarker, [System.StringComparison]::Ordinal) # Set the start for the operations that follow.
if ($start -lt 0) { throw "CHANGELOG section not found for version $Version." } # Apply the following work only when this condition is satisfied.

$bodyStart = $start + $startMarker.Length # Set the body start for the operations that follow.
$next = $changelog.IndexOf("## [", $bodyStart, [System.StringComparison]::Ordinal) # Set the next for the operations that follow.
if ($next -lt 0) { $next = $changelog.Length } # Set the next for the operations that follow.

$body = $changelog.Substring($bodyStart, $next - $bodyStart).Trim() # Set the body for the operations that follow.
if ([string]::IsNullOrWhiteSpace($body)) { throw "CHANGELOG section for $Version is empty." } # Apply the following work only when this condition is satisfied.

$notes = "# MetaheuristicsPlatform $Version`r`n`r`n$body`r`n" # Set the notes for the operations that follow.
$parent = Split-Path -Parent $OutputPath # Set the parent for the operations that follow.
if ($parent -and -not (Test-Path -LiteralPath $parent)) { New-Item -ItemType Directory -Force -Path $parent | Out-Null } # Check whether the selected path is available before using it.
[System.IO.File]::WriteAllText($OutputPath, $notes, [System.Text.UTF8Encoding]::new($false)) # Write the entire prepared artifact using the supplied encoding.
Write-Output $OutputPath # Pass the selected value to the pipeline consumer.
