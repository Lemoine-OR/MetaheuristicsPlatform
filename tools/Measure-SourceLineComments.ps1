[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param() # Finish evaluating the enclosed input before the next operation.

$ErrorActionPreference = 'Stop' # Set the error action preference for the operations that follow.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

$root = Split-Path -Parent $PSScriptRoot # Resolve the root for the file operation that follows.
Push-Location $root # Use the selected checkout as the base for relative paths in this operation.
try { # Keep this operation under the cleanup that follows.
    $project = Join-Path $PSScriptRoot 'VerifySourceSyntax/VerifySourceSyntax.csproj' # Set the project for the operations that follow.
    & dotnet build $project --nologo -c Release -v:q | Out-Host # Run the requested SDK build, test, or library operation on this checkout.
    if ($LASTEXITCODE -ne 0) { throw 'Could not build the C# line audit.' } # Choose this case from the comparison with the expected value.

    $assembly = Join-Path $PSScriptRoot 'VerifySourceSyntax/bin/Release/net10.0/VerifySourceSyntax.dll' # Set the assembly for the operations that follow.
    $csharp = & dotnet $assembly --line-comments # Set the csharp for the operations that follow.
    if ($LASTEXITCODE -ne 0) { throw 'Could not measure C# line coverage.' } # Choose this case from the comparison with the expected value.

    $files = & git -c core.quotepath=false ls-files '*.ps1' '.github/workflows/*.yml' '.github/workflows/*.yaml' # Collect the files for the next processing step.
    if ($LASTEXITCODE -ne 0) { throw 'Could not enumerate tracked scripts and workflows.' } # Choose this case from the comparison with the expected value.

    $scripts = foreach ($path in $files | Where-Object { $_ -like '*.ps1' }) { # Process the current source or artifact path before advancing the input collection.
        $tokens = $null # Set the tokens for the operations that follow.
        $errors = $null # Set the errors for the operations that follow.
        $lines = [IO.File]::ReadAllLines((Join-Path $root $path)) # Set the lines for the operations that follow.
        [void][System.Management.Automation.Language.Parser]::ParseFile( # Provide the inputs within this expression before evaluating its result.
            (Join-Path $root $path), [ref]$tokens, [ref]$errors) # Pass this argument to ParseFile as part of the current transformation.
        if ($errors.Count -ne 0) { # Check the number of matching entries before using the result.
            throw "Could not parse '$path': $($errors[0].Message)" # Fail when the result count does not meet the contract.
        } # Continue only with the expected number of matches.

        $code = [Collections.Generic.HashSet[int]]::new() # Set the code for the operations that follow.
        $comments = [Collections.Generic.HashSet[int]]::new() # Set the comments for the operations that follow.
        foreach ($token in $tokens) { # Handle each entry in the supplied collection before moving to the next one.
            if ($token.Kind -in 'NewLine', 'EndOfInput') { continue } # Apply the following work only when this condition is satisfied.

            $startingLine = $token.Extent.StartLineNumber # Set the starting line for the operations that follow.
            $endingLine = $token.Extent.EndLineNumber # Set the ending line for the operations that follow.
            if ($token.Extent.EndColumnNumber -eq 1) { $endingLine-- } # Choose this case from the comparison with the expected value.
            for ($line = $startingLine; $line -le $endingLine; $line++) { # Set the line for the operations that follow.
                if ($line -le 0 -or $line -gt $lines.Count -or # Apply the following work only when this condition is satisfied.
                    [string]::IsNullOrWhiteSpace($lines[$line - 1])) { continue } # Run the IsNullOrWhiteSpace operation using the supplied arguments.

                if ($token.Kind -eq 'Comment') { # Apply this part of the workflow only when its input or state condition holds.
                    if ($token.Text.Trim('#', '<', '>', ' ', "`t", "`r", "`n").Length -ne 0) { # Apply this part of the workflow only when its input or state condition holds.
                        [void]$comments.Add($line) # Finish evaluating the enclosed input before the next operation.
                    } # Return to the common path after the condition-dependent work.
                } # Return to the common path after the condition-dependent work.
                else { # Use the fallback path when none of the preceding conditions holds.
                    [void]$code.Add($line) # Finish evaluating the enclosed input before the next operation.
                } # Finish the condition-dependent work before resuming the surrounding operation.
            } # Complete the work in this scope before continuing the enclosing operation.
        } # Finish the per-entry work before advancing the enumeration.

        $comments.IntersectWith($code) # Run the IntersectWith operation using the supplied arguments.
        [pscustomobject]@{ # Collect the named fields for the record or options supplied below.
            Path = $path # Supply the path field for the record or options passed downstream.
            CodeLines = $code.Count # Supply the code lines field for the record or options passed downstream.
            LinesWithInlineComment = $comments.Count # Supply the lines with inline comment field for the record or options passed downstream.
            InactiveLines = 0 # Supply the inactive lines field for the record or options passed downstream.
        } # Finish the mapping of field names to values before publishing this record or option set.
    } # Complete the work for the current source or artifact path before moving to the next item.

    [pscustomobject]@{ # Collect the named fields for the record or options supplied below.
        CSharp = @($csharp | ConvertFrom-Json) # Supply the csharp field for the record or options passed downstream.
        PowerShell = @($scripts) # Supply the power shell field for the record or options passed downstream.
        WorkflowsForManualReview = @($files | Where-Object { $_ -like '*.yml' -or $_ -like '*.yaml' }) # Supply the workflows for manual review field for the record or options passed downstream.
    } | ConvertTo-Json -Depth 4 # Serialize the complete measurement report for the caller.
} # Finish this protected step before applying the associated handlers.
finally { # Run cleanup after either success or failure.
    Pop-Location # Restore the calling location after the checkout-scoped operation.
} # Finish cleanup before control returns to the caller.
