[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Get-DocumentationTextWithoutCodeFences( # Declare the inputs for the Get-DocumentationTextWithoutCodeFences helper.
    [string]$Path) { # Begin the work controlled by the preceding condition or operation.

    $text = # Keep the current input text available for the checks or transformations below.
        [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
            $Path, # Pass this argument to ReadAllText as part of the current transformation.
            [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

    return [regex]::Replace( # Return the stated value or end the helper on this control path.
        $text, # Pass this argument to Replace as part of the current transformation.
        '(?ms)```.*?```', # Pass this argument to Replace as part of the current transformation.
        '') # Pass this argument to Replace as part of the current transformation.
} # Return control to the caller after Get-DocumentationTextWithoutCodeFences completes.

function Get-InvalidDoxygenMathEscapes( # Declare the inputs for the Get-InvalidDoxygenMathEscapes helper.
    [string]$Text) { # Begin the work controlled by the preceding condition or operation.

    $patterns = # Set the patterns for the operations that follow.
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            # Doxygen inline/display math delimiters must be \f$, \f[, \f].
            '\\\\f(?:\$|\[|\])', # Keep this text entry in the order expected by its consumer.

            # TeX commands inside those formulas use one command backslash.
            # Two backslashes are reserved for TeX line breaks and are valid
            # only when they are not immediately starting another command.
            '\\\\(?:begin|end|min|max|argmin|argmax|mathcal|mathbb|operatorname|text|prod|sum|quad|qquad|sim|in|subseteq|supseteq|prec|ge|le|ldots|cdot|frac|sqrt)\b' # Keep this text entry in the order expected by its consumer.
        ) # Finish collecting the inputs for the next operation.

    $found = # Set the found for the operations that follow.
        New-Object System.Collections.Generic.List[string] # Compute the value assigned to the found.

    foreach ($pattern in $patterns) { # Handle each entry in the supplied collection before moving to the next one.
        foreach ($match in [regex]::Matches( # Provide the inputs within this expression before evaluating its result.
            $Text, # Pass this argument to Matches as part of the current transformation.
            $pattern)) { # Pass this argument to Matches as part of the current transformation.

            $found.Add( # Add the prepared entry to the accumulated results.
                [string]$match.Value) # Pass this argument to Add as part of the current transformation.
        } # Finish the per-entry work before advancing the enumeration.
    } # Finish the per-entry work before advancing the enumeration.

    return @($found) # Return the stated value or end the helper on this control path.
} # Return control to the caller after Get-InvalidDoxygenMathEscapes completes.

# Regression self-tests:
# single command backslashes + a genuine TeX line break are valid.
$validFixture = # Set the valid fixture for the operations that follow.
    '\f[\begin{aligned}x&=1,\\y&=2\end{aligned}\f]' # Compute the value assigned to the valid fixture.

if (@(Get-InvalidDoxygenMathEscapes $validFixture).Count -ne 0) { # Check the number of matching entries before using the result.
    throw "Doxygen markup safety self-test: valid Doxygen/TeX mathematics was rejected." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

$invalidFixture = # Set the invalid fixture for the operations that follow.
    '\\f[\\begin{aligned}x=1\\end{aligned}\\f]' # Compute the value assigned to the invalid fixture.

if (@(Get-InvalidDoxygenMathEscapes $invalidFixture).Count -lt 2) { # Check the number of matching entries before using the result.
    throw "Doxygen markup safety self-test: doubled Doxygen/TeX escaping was not detected." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

$files = # Collect the files for the next processing step.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        Join-Path $Root "docs\mainpage.md" # Resolve the child location relative to the selected base path.
    ) + # Append this part to the expression assembled on the following line.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        Get-ChildItem <# Collect the matching file-system entries before applying downstream filters. #> `
            -LiteralPath (Join-Path $Root "docs\pages") <# Resolve the path from the specified base and child location. #> <# Use this path literally so metacharacters do not change the selected input. #> `
            -Recurse <# Include nested directories when locating inputs. #> `
            -File <# Consider only regular files in this enumeration. #> `
            -Filter "*.md" | # Limit the enumerated inputs to files matching this filter.
        ForEach-Object { # Apply the following mapping to each pipeline input.
            $_.FullName # Complete this operation using the specified value or member.
        } # Complete the work in this scope before continuing the enclosing operation.
    ) # Finish collecting the inputs for the next operation.

foreach ($path in $files) { # Process the current source or artifact path before advancing the input collection.
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { # Require the resolved input to exist as a file.
        continue # Skip the remainder of this iteration and advance to the next entry.
    } # Complete the actions selected by the path existence check.

    $text = # Keep the current input text available for the checks or transformations below.
        Get-DocumentationTextWithoutCodeFences <# Compute the value assigned to the text. #> `
            -Path $path # Use this path as the location for the file operation.

    $invalid = # Set the invalid for the operations that follow.
        @(Get-InvalidDoxygenMathEscapes $text) # Compute the value assigned to the invalid.

    if ($invalid.Count -ne 0) { # Choose this path based on the number of matches.
        $relative = # Set the relative for the operations that follow.
            $path.Substring($Root.Length).TrimStart('\') # Compute the value assigned to the relative.

        throw ( # Provide the inputs within this expression before evaluating its result.
            ( # Provide the inputs within this expression before evaluating its result.
                "Doxygen markup safety: '{0}' contains doubled Doxygen/TeX command escaping: {1}. " + # Append this part to the expression assembled on the following line.
                "PowerShell here-strings preserve backslashes literally; use one backslash for commands " + # Add this contribution to the accumulated value or output.
                "and two only for TeX line breaks." # Add this contribution to the accumulated value or output.
            ) -f # Fill the placeholders using the values supplied on the following lines.
            $relative, # Provide this entry in the order expected by the consumer.
            (($invalid | Sort-Object -Unique) -join ", ")) # Finish evaluating the enclosed input before the next operation.
    } # Complete the actions selected by the number of matches.
} # Complete the work for the current source or artifact path before moving to the next item.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> `
    "Doxygen markup safety passed: command backslashes are canonical and TeX line breaks remain valid." <# Supply this input to Write-Host before the downstream operation. #> `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.