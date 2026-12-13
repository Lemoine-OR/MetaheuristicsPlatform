[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = # Resolve the path for the file operation that follows.
        Join-Path $Root $Relative # Resolve the child location relative to the selected base path.

    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Release workflow topology: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

$build = # Set the build for the operations that follow.
    Read-Utf8 ".github\workflows\build.yml" # Compute the value assigned to the build.

$documentation = # Set the documentation for the operations that follow.
    Read-Utf8 ".github\workflows\documentation.yml" # Compute the value assigned to the documentation.

$release = # Set the release for the operations that follow.
    Read-Utf8 ".github\workflows\release.yml" # Compute the value assigned to the release.

$githubExpressionLiteral = # Set the github expression literal for the operations that follow.
    'ref: ${{ env.TARGET_SHA }}' # Compute the value assigned to the github expression literal.

if (-not $githubExpressionLiteral.Contains('${{')) { # Check that this source or generated artifact contains the required marker.
    throw "Release workflow topology self-test: GitHub expression literal was not preserved." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "workflow_run:", # Keep this text entry in the order expected by its consumer.
    "- Build and Test", # Keep this text entry in the order expected by its consumer.
    "branches:", # Keep this text entry in the order expected by its consumer.
    "- main", # Keep this text entry in the order expected by its consumer.
    "github.event.workflow_run.conclusion == 'success'", # Keep this text entry in the order expected by its consumer.
    'ref: ${{ env.TARGET_SHA }}', # Keep this text entry in the order expected by its consumer.
    "pull_request:", # Keep this text entry in the order expected by its consumer.
    "workflow_dispatch:" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $documentation.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Release workflow topology: documentation workflow is missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

if ([regex]::IsMatch( # Apply the following work only when this condition is satisfied.
    $documentation, # Pass this argument to IsMatch as part of the current transformation.
    '(?m)^  push:\s*$')) { # Pass this argument to IsMatch as part of the current transformation.
    throw "Release workflow topology: documentation must follow Build and Test." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "MetaheuristicsPlatform-Binaries", # Keep this text entry in the order expected by its consumer.
    "src/MetaheuristicsPlatform/bin/Release/net10.0", # Keep this text entry in the order expected by its consumer.
    "actions/upload-artifact@v7" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $build.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Release workflow topology: build workflow is missing validated-binary artifact marker '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "workflow_run:", # Keep this text entry in the order expected by its consumer.
    "- Build Documentation", # Keep this text entry in the order expected by its consumer.
    "branches:", # Keep this text entry in the order expected by its consumer.
    "- main", # Keep this text entry in the order expected by its consumer.
    "WORKFLOW_CONCLUSION:", # Keep this text entry in the order expected by its consumer.
    "Release trigger workflow did not succeed", # Keep this text entry in the order expected by its consumer.
    "workflow_dispatch:", # Keep this text entry in the order expected by its consumer.
    "build_run_id:", # Keep this text entry in the order expected by its consumer.
    "docs_run_id:", # Keep this text entry in the order expected by its consumer.
    "MetaheuristicsPlatform-Binaries", # Keep this text entry in the order expected by its consumer.
    "MetaheuristicsPlatform-Documentation", # Keep this text entry in the order expected by its consumer.
    "gh run download", # Keep this text entry in the order expected by its consumer.
    '-CommitId $env:TARGET_SHA' # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $release.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Release workflow topology: release workflow is missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

if ($release.Contains("Build-All.ps1") -or # Check the presence of the expected marker in the selected input.
    $release.Contains("Build-Validated.ps1") -or # Look for the expected text or key in the selected input.
    $release.Contains("build-documentation.ps1") -or # Look for the expected text or key in the selected input.
    $release.Contains("Install Doxygen") -or # Look for the expected text or key in the selected input.
    $release.Contains("Install Graphviz")) { # Look for the expected text or key in the selected input.

    throw "Release workflow topology: Create Release must consume exact-SHA validated artifacts and must not rebuild/retest/regenerate documentation." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

if ($release.Contains("- Build and Test")) { # Check that this source or generated artifact contains the required marker.
    throw "Release workflow topology: Create Release must not listen directly to Build and Test." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

foreach ($marker in @( # Check the required documentation markers one at a time.
    'select(.path==".github/workflows/build.yml")', # Keep this text entry in the order expected by its consumer.
    'select(.path==".github/workflows/documentation.yml")', # Keep this text entry in the order expected by its consumer.
    'docs_conclusion="$WORKFLOW_CONCLUSION"' # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $release.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Release workflow topology: stable workflow identity marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

if ($release.Contains('select(.name=="Build and Test")') -or # Check the presence of the expected marker in the selected input.
    $release.Contains('select(.name=="Build Documentation")')) { # Look for the expected text or key in the selected input.

    throw "Release workflow topology: workflow runs must be identified by stable path, not display/run name." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$automaticPrerequisiteMatches = # Set the automatic prerequisite matches for the operations that follow.
    [regex]::Matches( # Compute the value assigned to the automatic prerequisite matches.
        $release, # Pass this argument to Matches as part of the current transformation.
        '(?m)^\s+- Build Documentation\s*$') # Pass this argument to Matches as part of the current transformation.

if ($automaticPrerequisiteMatches.Count -ne 1) { # Check the number of matching entries before using the result.
    throw ( # Fail when the result count does not meet the contract.
        "Release workflow topology: expected exactly one automatic release prerequisite; " + # Append this part to the expression assembled on the following line.
        "found $($automaticPrerequisiteMatches.Count).") # Add this contribution to the accumulated value or output.
} # Continue only with the expected number of matches.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> `
    "Release workflow topology passed: Build -> Documentation -> artifact-only Release; no release-stage rebuild/retest/Doxygen." <# Supply this input to Write-Host before the downstream operation. #> `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
