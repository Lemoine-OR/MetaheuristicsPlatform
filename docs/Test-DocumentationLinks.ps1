[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

$errors = New-Object System.Collections.Generic.List[string]

$markdownFiles = @( # Collect the markdown files for the next processing step.
    Get-ChildItem <# Collect the matching file-system entries before applying downstream filters. #> <# Collect the matching file-system entries before applying downstream filters. #> `
        -Path (Join-Path $Root "docs") <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Use this path as the location for the file operation. #> <# Use this path as the location for the file operation. #> <# Use this path as the location for the file operation. #> `
        -Recurse <# Include nested directories when locating inputs. #> <# Include nested directories when locating inputs. #> <# Include nested directories when locating inputs. #> `
        -File <# Consider only regular files in this enumeration. #> <# Consider only regular files in this enumeration. #> <# Consider only regular files in this enumeration. #> `
        -Filter "*.md" # Limit the enumerated inputs to files matching this filter.
) # Finish collecting the inputs for the next operation.

foreach ($file in $markdownFiles) { # Process the current file before advancing the input collection.
    $content = Get-Content $file.FullName -Raw # Retain the content for rendering or validation.
    $matches = [regex]::Matches(
        $content,
        '\[[^\]]+\]\((?!https?://|mailto:|#)([^)]+)\)')

    foreach ($match in $matches) { # Handle each entry in the supplied collection before moving to the next one.
        $target = $match.Groups[1].Value.Split('#')[0]

        if ([string]::IsNullOrWhiteSpace($target)) { # Choose this path based on whether the required text is present.
            continue
        } # Complete the actions selected by whether the required text is present.

        $resolved =
            [System.IO.Path]::GetFullPath(
                (Join-Path $file.DirectoryName $target))

        if (-not (Test-Path $resolved)) { # Choose this path based on the path existence check.
            $errors.Add("$($file.FullName): broken local link '$target'")
        } # Complete the actions selected by the path existence check.
    } # Finish the per-entry work before advancing the enumeration.
} # Complete the work for the current file before moving to the next item.

$site =
    Join-Path $Root "Documentation\site" # Resolve the child location relative to the selected base path.

if (Test-Path $site) { # Choose this path based on the path existence check.
    $htmlFiles = @( # Collect the html files for the next processing step.
        Get-ChildItem $site -Recurse -File -Filter "*.html" # Collect the matching file-system entries before applying downstream filters.
    ) # Finish collecting the inputs for the next operation.

    foreach ($file in $htmlFiles) { # Process the current file before advancing the input collection.
        $content = Get-Content $file.FullName -Raw # Retain the content for rendering or validation.
        $matches = [regex]::Matches(
            $content,
            '(?:href|src)="(?!https?://|mailto:|#|javascript:)([^"]+)"')

        foreach ($match in $matches) { # Handle each entry in the supplied collection before moving to the next one.
            $target = $match.Groups[1].Value.Split('#')[0].Split('?')[0]

            if ([string]::IsNullOrWhiteSpace($target)) { # Choose this path based on whether the required text is present.
                continue
            } # Complete the actions selected by whether the required text is present.

            $resolved =
                [System.IO.Path]::GetFullPath(
                    (Join-Path $file.DirectoryName $target))

            if (-not (Test-Path $resolved)) { # Choose this path based on the path existence check.
                $errors.Add("$($file.FullName): broken generated link '$target'")
            } # Complete the actions selected by the path existence check.
        } # Finish the per-entry work before advancing the enumeration.
    } # Complete the work for the current file before moving to the next item.
} # Complete the actions selected by the path existence check.

if ($errors.Count -gt 0) { # Check the number of matching entries before using the result.
    throw ("Documentation link validation failed:`n" + ($errors -join "`n")) # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

Write-Host "Documentation link validation passed: no broken local href/src targets found." -ForegroundColor Green # Emit the operation status to the runner log.
