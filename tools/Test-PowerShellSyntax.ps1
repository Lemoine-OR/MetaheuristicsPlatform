[CmdletBinding()] # Expose the standard advanced-script parameter behavior.
param( # Let callers choose the root to audit for PowerShell syntax.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this tool.
) # The parser will scan scripts under this root.

$ErrorActionPreference = "Stop" # Stop on unexpected tool failures.
Set-StrictMode -Version Latest # Surface unset variables and invalid script operations during the audit.

$errors = New-Object System.Collections.Generic.List[string] # Accumulate readable diagnostics across the scan.

foreach ($file in @(Get-ChildItem $Root -Recurse -File -Filter "*.ps1")) { # Visit every PowerShell script beneath the chosen root.
    $tokens = $null # Provide a fresh token output slot for each parse.
    $parseErrors = $null # Provide a separate parser-diagnostic slot for the current file.

    [System.Management.Automation.Language.Parser]::ParseFile( # Parse source without executing it.
        $file.FullName, # Identify the file whose source is parsed.
        [ref]$tokens, # Capture token output through a reference parameter.
        [ref]$parseErrors) | Out-Null # Capture syntax diagnostics while discarding the returned AST.

    foreach ($error in @($parseErrors)) { # Report all parser diagnostics from this file together.
        $errors.Add("$($file.FullName): $($error.Message)") # Attach the file path so the caller can locate each failure.
    } # Continue through the diagnostics for the current file.
} # Proceed to the next script after collecting this file's diagnostics.

if ($errors.Count -gt 0) { # Decide whether the whole scan can pass.
    throw ("PowerShell syntax validation failed:`n" + ($errors -join "`n")) # Fail with all collected syntax diagnostics after scanning the checkout.
} # Only an empty diagnostic list reaches the success message.

Write-Host "PowerShell syntax validation passed." -ForegroundColor Green # Report that every scanned script parsed successfully.
