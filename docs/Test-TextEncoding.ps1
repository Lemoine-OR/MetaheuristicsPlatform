[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot), # Default source lookup to the repository containing the script.
    [string[]]$AdditionalPath = @() # Accept the additional path input used by this script or helper.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Join-Chars([int[]]$Codes) { # Keep the work and temporary values for Join-Chars local to this helper.
    $builder = New-Object System.Text.StringBuilder # Set the builder for the operations that follow.
    foreach ($code in $Codes) { [void]$builder.Append([char]$code) } # Complete this case before rejoining the enclosing operation.
    return $builder.ToString() # Return the stated value or end the helper on this control path.
} # Return control to the caller after Join-Chars completes.

$badPatterns = @( # Set the bad patterns for the operations that follow.
    (Join-Chars @(0x00C2,0x00B7)), # Provide this entry in the order expected by the consumer.
    (Join-Chars @(0x00E2,0x20AC,0x201D)), # Provide this entry in the order expected by the consumer.
    (Join-Chars @(0x00E2,0x20AC,0x201C)), # Provide this entry in the order expected by the consumer.
    (Join-Chars @(0x00E2,0x20AC,0x2122)), # Provide this entry in the order expected by the consumer.
    (Join-Chars @(0x00C3,0x00A7)), # Provide this entry in the order expected by the consumer.
    (Join-Chars @(0x00C3,0x00BC)), # Provide this entry in the order expected by the consumer.
    (Join-Chars @(0x00C3,0x00AD)), # Provide this entry in the order expected by the consumer.
    (Join-Chars @(0x00C3,0x00A9)), # Provide this entry in the order expected by the consumer.
    (Join-Chars @(0x00C3,0x00A8)), # Provide this entry in the order expected by the consumer.
    (Join-Chars @(0x00C3,0x00A0)) # Finish evaluating the enclosed input before the next operation.
) # Finish collecting the inputs for the next operation.

$extensions = @( # Set the extensions for the operations that follow.
    ".md", ".json", ".ps1", ".cs", ".yml", ".yaml", ".cff", ".props", # Identify the source or generated artifact consumed by this operation.
    ".targets", ".sln", ".csproj", ".svg", ".css", ".html", ".txt" # Keep this text entry in the order expected by its consumer.
) # Finish collecting the inputs for the next operation.

$roots = @( # Set the roots for the operations that follow.
    (Join-Path $Root "README.md"), # Provide this entry in the order expected by the consumer.
    (Join-Path $Root "CHANGELOG.md"), # Provide this entry in the order expected by the consumer.
    (Join-Path $Root "CITATION.cff"), # Provide this entry in the order expected by the consumer.
    (Join-Path $Root "docs"), # Provide this entry in the order expected by the consumer.
    (Join-Path $Root "src"), # Provide this entry in the order expected by the consumer.
    (Join-Path $Root "tests"), # Provide this entry in the order expected by the consumer.
    (Join-Path $Root "build"), # Provide this entry in the order expected by the consumer.
    (Join-Path $Root "tools"), # Provide this entry in the order expected by the consumer.
    (Join-Path $Root ".github") # Finish evaluating the enclosed input before the next operation.
) + $AdditionalPath # Supply the additional path value to the operation.

$files = New-Object System.Collections.Generic.List[System.IO.FileInfo] # Collect the files for the next processing step.
foreach ($candidate in $roots) { # Handle each entry in the supplied collection before moving to the next one.
    if (-not (Test-Path -LiteralPath $candidate)) { continue } # Check whether the selected path is available before using it.
    $item = Get-Item -LiteralPath $candidate # Set the item for the operations that follow.
    if ($item.PSIsContainer) { # Apply this part of the workflow only when its input or state condition holds.
        Get-ChildItem -LiteralPath $candidate -Recurse -File | ForEach-Object { # Collect the matching file-system entries before applying downstream filters.
            if ($extensions -contains $_.Extension.ToLowerInvariant()) { $files.Add($_) } # Apply the following work only when this condition is satisfied.
        } # Complete the work in this scope before continuing the enclosing operation.
    } # Return to the common path after the condition-dependent work.
    elseif ($extensions -contains $item.Extension.ToLowerInvariant()) { # Apply this part of the workflow only when its input or state condition holds.
        $files.Add($item) # Add the prepared entry to the accumulated results.
    } # Return to the common path after the condition-dependent work.
} # Finish the per-entry work before advancing the enumeration.

$failures = New-Object System.Collections.Generic.List[string] # Set the failures for the operations that follow.
foreach ($file in $files) { # Process the current file before advancing the input collection.
    $text = [System.IO.File]::ReadAllText($file.FullName, [System.Text.Encoding]::UTF8) # Retain the text for rendering or validation.
    foreach ($bad in $badPatterns) { # Handle each entry in the supplied collection before moving to the next one.
        if ($text.Contains($bad)) { # Choose this path based on the expected content check.
            $failures.Add($file.FullName) # Add the prepared entry to the accumulated results.
            break # Leave this loop or selector after resolving its result.
        } # Complete the actions selected by the expected content check.
    } # Finish the per-entry work before advancing the enumeration.
} # Complete the work for the current file before moving to the next item.

if ($failures.Count -gt 0) { # Choose this path based on the number of matches.
    $unique = @($failures | Sort-Object -Unique) # Set the unique for the operations that follow.
    throw "Text encoding validation failed; common mojibake markers found in: $($unique -join '; ')" # Supply the text value, expanding the interpolated fields as required.
} # Complete the actions selected by the number of matches.

Write-Host "Text encoding validation passed: no common UTF-8 mojibake markers found." -ForegroundColor Green # Emit the operation status to the runner log.
