[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param()

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

$root = Split-Path -Parent $PSScriptRoot # Resolve the root for the file operation that follows.
Push-Location $root # Use the selected checkout as the base for relative paths in this operation.
try { # Keep this operation under the cleanup that follows.
    $project = Join-Path $PSScriptRoot 'VerifySourceSyntax/VerifySourceSyntax.csproj'
    & dotnet build $project --nologo -c Release -v:q | Out-Host
    if ($LASTEXITCODE -ne 0) { throw 'Could not build the C# line audit.' }

    $assembly = Join-Path $PSScriptRoot 'VerifySourceSyntax/bin/Release/net10.0/VerifySourceSyntax.dll'
    $csharp = & dotnet $assembly --line-comments
    if ($LASTEXITCODE -ne 0) { throw 'Could not measure C# line coverage.' }

    $files = & git -c core.quotepath=false ls-files '*.ps1' '.github/workflows/*.yml' '.github/workflows/*.yaml' # Collect the files for the next processing step.
    if ($LASTEXITCODE -ne 0) { throw 'Could not enumerate tracked scripts and workflows.' }

    $scripts = foreach ($path in $files | Where-Object { $_ -like '*.ps1' }) { # Process the current source or artifact path before advancing the input collection.
        $tokens = $null
        $errors = $null
        $lines = [IO.File]::ReadAllLines((Join-Path $root $path))
        [void][System.Management.Automation.Language.Parser]::ParseFile(
            (Join-Path $root $path), [ref]$tokens, [ref]$errors)
        if ($errors.Count -ne 0) { # Check the number of matching entries before using the result.
            throw "Could not parse '$path': $($errors[0].Message)" # Fail when the result count does not meet the contract.
        } # Continue only with the expected number of matches.

        $code = [Collections.Generic.HashSet[int]]::new()
        $comments = [Collections.Generic.HashSet[int]]::new()
        foreach ($token in $tokens) { # Handle each entry in the supplied collection before moving to the next one.
            if ($token.Kind -in 'NewLine', 'EndOfInput') { continue }

            $startingLine = $token.Extent.StartLineNumber
            $endingLine = $token.Extent.EndLineNumber
            if ($token.Extent.EndColumnNumber -eq 1) { $endingLine-- }
            for ($line = $startingLine; $line -le $endingLine; $line++) {
                if ($line -le 0 -or $line -gt $lines.Count -or
                    [string]::IsNullOrWhiteSpace($lines[$line - 1])) { continue }

                if ($token.Kind -eq 'Comment') { # Apply this part of the workflow only when its input or state condition holds.
                    if ($token.Text.Trim('#', '<', '>', ' ', "`t", "`r", "`n").Length -ne 0) { # Apply this part of the workflow only when its input or state condition holds.
                        [void]$comments.Add($line)
                    } # Return to the common path after the condition-dependent work.
                } # Return to the common path after the condition-dependent work.
                else {
                    [void]$code.Add($line)
                }
            }
        } # Finish the per-entry work before advancing the enumeration.

        $comments.IntersectWith($code)
        [pscustomobject]@{
            Path = $path
            CodeLines = $code.Count
            LinesWithInlineComment = $comments.Count
            InactiveLines = 0
        } # Finish the mapping of field names to values before publishing this record or option set.
    } # Complete the work for the current source or artifact path before moving to the next item.

    [pscustomobject]@{
        CSharp = @($csharp | ConvertFrom-Json)
        PowerShell = @($scripts)
        WorkflowsForManualReview = @($files | Where-Object { $_ -like '*.yml' -or $_ -like '*.yaml' })
    } | ConvertTo-Json -Depth 4
}
finally {
    Pop-Location # Restore the calling location after the checkout-scoped operation.
} # Finish cleanup before control returns to the caller.
