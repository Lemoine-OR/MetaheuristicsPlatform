[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.

    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Doxygen quality validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") | # Compute the value assigned to the version.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$versionText = [version]([string]$version.version) # Retain the version text for rendering or validation.

if ($versionText -lt [version]"0.27.1") { # Check the repository version against the guard used by this validator.
    throw "Doxygen quality validation: expected repository version 0.27.1 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

$doxyfile = Read-Utf8 "docs\Doxyfile" # Set the doxyfile for the operations that follow.

foreach ($marker in @( # Check the required documentation markers one at a time.
    'FILTER_PATTERNS', # Keep this text entry in the order expected by its consumer.
    'Doxygen-CSharpCompatibilityFilter.ps1', # Identify the source or generated artifact consumed by this operation.
    'WARN_AS_ERROR', # Keep this text entry in the order expected by its consumer.
    'FAIL_ON_WARNINGS', # Keep this text entry in the order expected by its consumer.
    'WARN_LOGFILE', # Keep this text entry in the order expected by its consumer.
    'MATHJAX_FORMAT', # Keep this text entry in the order expected by its consumer.
    'MATHJAX_RELPATH', # Keep this text entry in the order expected by its consumer.
    'mathjax@3.2.2', # Keep this text entry in the order expected by its consumer.
    'NUM_PROC_THREADS', # Keep this text entry in the order expected by its consumer.
    'CLASS_GRAPH', # Keep this text entry in the order expected by its consumer.
    'COLLABORATION_GRAPH', # Keep this text entry in the order expected by its consumer.
    'GROUP_GRAPHS', # Keep this text entry in the order expected by its consumer.
    'INCLUDE_GRAPH', # Keep this text entry in the order expected by its consumer.
    'INCLUDED_BY_GRAPH', # Keep this text entry in the order expected by its consumer.
    'DIRECTORY_GRAPH', # Keep this text entry in the order expected by its consumer.
    'GRAPHICAL_HIERARCHY', # Keep this text entry in the order expected by its consumer.
    'DOT_GRAPH_MAX_NODES', # Keep this text entry in the order expected by its consumer.
    'MAX_DOT_GRAPH_DEPTH' # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $doxyfile.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Doxygen quality validation: Doxyfile is missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

foreach ($graphPolicyMarker in @( # Gather the selected values as an array, even when there are zero or one results.
    'CLASS_GRAPH            = BUILTIN', # Keep this text entry in the order expected by its consumer.
    'COLLABORATION_GRAPH    = NO', # Keep this text entry in the order expected by its consumer.
    'GROUP_GRAPHS           = NO', # Keep this text entry in the order expected by its consumer.
    'INCLUDE_GRAPH          = NO', # Keep this text entry in the order expected by its consumer.
    'INCLUDED_BY_GRAPH      = NO', # Keep this text entry in the order expected by its consumer.
    'DIRECTORY_GRAPH        = NO', # Keep this text entry in the order expected by its consumer.
    'GRAPHICAL_HIERARCHY    = NO', # Keep this text entry in the order expected by its consumer.
    'CALL_GRAPH             = NO', # Keep this text entry in the order expected by its consumer.
    'CALLER_GRAPH           = NO', # Keep this text entry in the order expected by its consumer.
    'DOT_GRAPH_MAX_NODES    = 40', # Keep this text entry in the order expected by its consumer.
    'MAX_DOT_GRAPH_DEPTH    = 2' # Keep this text entry in the order expected by its consumer.
)) { # Finish collecting the input list before processing its entries.
    if (-not $doxyfile.Contains($graphPolicyMarker)) { # Check that this source or generated artifact contains the required marker.
        throw "Doxygen quality validation: scalable graph policy is missing '$graphPolicyMarker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.
if (-not $doxyfile.Contains('NUM_PROC_THREADS       = 0')) { # Check that this source or generated artifact contains the required marker.

    throw "Doxygen quality validation: parallel input processing policy is missing 'NUM_PROC_THREADS       = 0'." # Report the missing marker so the affected input can be identified.

} # Continue only after the expected content has been found.



# parallel input processing policy

$filter = # Set the filter for the operations that follow.
    Read-Utf8 "docs\Doxygen-CSharpCompatibilityFilter.ps1" # Compute the value assigned to the filter.

foreach ($marker in @( # Check the required documentation markers one at a time.
    'record(?!\s+struct\b)', # Keep this text entry in the order expected by its consumer.
    'required\s+', # Keep this text entry in the order expected by its consumer.
    'init\s*;', # Keep this text entry in the order expected by its consumer.
    'GuidedDescentResult' # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $filter.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Doxygen quality validation: C# compatibility filter is missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$build = # Set the build for the operations that follow.
    Read-Utf8 "docs\build-documentation.ps1" # Compute the value assigned to the build.

foreach ($marker in @( # Check the required documentation markers one at a time.
    'doxygen-build.log', # Keep this text entry in the order expected by its consumer.
    'Doxygen emitted diagnostics', # Keep this text entry in the order expected by its consumer.
    '(?i)(^|:\s)(warning|error):' # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $build.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Doxygen quality validation: documentation build is missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$markdownFiles = # Collect the markdown files for the next processing step.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        Get-ChildItem <# Collect the matching file-system entries before applying downstream filters. #> `
            -LiteralPath (Join-Path $Root "docs\pages") <# Resolve the path from the specified base and child location. #> <# Use this path literally so metacharacters do not change the selected input. #> `
            -Recurse <# Include nested directories when locating inputs. #> `
            -File <# Consider only regular files in this enumeration. #> `
            -Filter "*.md" # Limit the enumerated inputs to files matching this filter.
    ) # Finish collecting the inputs for the next operation.

$mainpage = # Retain the mainpage for rendering or validation.
    Join-Path $Root "docs\mainpage.md" # Resolve the child location relative to the selected base path.

if (Test-Path -LiteralPath $mainpage) { # Choose this path based on the path existence check.
    $markdownFiles += Get-Item -LiteralPath $mainpage # Collect the markdown files for the next processing step.
} # Complete the actions selected by the path existence check.

$bareDisplayOpen = # Set the bare display open for the operations that follow.
    [regex]'(?m)^[ \t]*\\\[[ \t]*$' # Compute the value assigned to the bare display open.

$bareDisplayClose = # Set the bare display close for the operations that follow.
    [regex]'(?m)^[ \t]*\\\][ \t]*$' # Compute the value assigned to the bare display close.

$legacyInline = # Set the legacy inline for the operations that follow.
    [regex]'\\\([^\r\n]*?\\\)' # Compute the value assigned to the legacy inline.

foreach ($file in $markdownFiles) { # Process the current file before advancing the input collection.
    $text = # Keep the current input text available for the checks or transformations below.
        [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
            $file.FullName, # Pass this argument to ReadAllText as part of the current transformation.
            [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

    if ($bareDisplayOpen.IsMatch($text) -or # Apply the following work only when this condition is satisfied.
        $bareDisplayClose.IsMatch($text)) { # Run the IsMatch operation using the supplied arguments.
        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "Doxygen quality validation: legacy display-math delimiter remains in '{0}'." -f # Fill the placeholders using the values supplied on the following lines.
            $file.FullName) # Finish evaluating the enclosed input before the next operation.
    } # Continue only if this validation guard passes.

    if ($legacyInline.IsMatch($text)) { # Check the stated validation precondition.
        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "Doxygen quality validation: legacy inline-math delimiter remains in '{0}'." -f # Fill the placeholders using the values supplied on the following lines.
            $file.FullName) # Finish evaluating the enclosed input before the next operation.
    } # Continue only if this validation guard passes.
} # Complete the work for the current file before moving to the next item.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> `
    "Doxygen quality validation passed: compatibility filter wired, strict diagnostics enabled, Markdown math normalized." <# Supply this input to Write-Host before the downstream operation. #> `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
