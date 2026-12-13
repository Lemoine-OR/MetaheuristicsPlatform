[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

$errors = New-Object System.Collections.Generic.List[string]

$markdownFiles = @(
    Get-ChildItem `
        -Path (Join-Path $Root "docs") `
        -Recurse `
        -File `
        -Filter "*.md"
)

foreach ($file in $markdownFiles) {
    $content = Get-Content $file.FullName -Raw
    $matches = [regex]::Matches(
        $content,
        '\[[^\]]+\]\((?!https?://|mailto:|#)([^)]+)\)')

    foreach ($match in $matches) {
        $target = $match.Groups[1].Value.Split('#')[0]

        if ([string]::IsNullOrWhiteSpace($target)) {
            continue
        }

        $resolved =
            [System.IO.Path]::GetFullPath(
                (Join-Path $file.DirectoryName $target))

        if (-not (Test-Path $resolved)) {
            $errors.Add("$($file.FullName): broken local link '$target'")
        }
    }
}

$site =
    Join-Path $Root "Documentation\site"

if (Test-Path $site) {
    $htmlFiles = @(
        Get-ChildItem $site -Recurse -File -Filter "*.html"
    )

    foreach ($file in $htmlFiles) {
        $content = Get-Content $file.FullName -Raw
        $matches = [regex]::Matches(
            $content,
            '(?:href|src)="(?!https?://|mailto:|#|javascript:)([^"]+)"')

        foreach ($match in $matches) {
            $target = $match.Groups[1].Value.Split('#')[0].Split('?')[0]

            if ([string]::IsNullOrWhiteSpace($target)) {
                continue
            }

            $resolved =
                [System.IO.Path]::GetFullPath(
                    (Join-Path $file.DirectoryName $target))

            if (-not (Test-Path $resolved)) {
                $errors.Add("$($file.FullName): broken generated link '$target'")
            }
        }
    }
}

if ($errors.Count -gt 0) { # Check the number of matching entries before using the result.
    throw ("Documentation link validation failed:`n" + ($errors -join "`n")) # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

Write-Host "Documentation link validation passed: no broken local href/src targets found." -ForegroundColor Green
