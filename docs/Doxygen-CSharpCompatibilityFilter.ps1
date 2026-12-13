[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [Parameter(Mandatory = $true, Position = 0)] # Accept the input file input used by this script or helper.
    [string]$InputFile # Receive the C# source path passed by the Doxygen filter.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

$text = # Keep the current input text available for the checks or transformations below.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $InputFile, # Pass this argument to ReadAllText as part of the current transformation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

# Doxygen 1.17 currently mis-scopes a small set of modern C# record/property
# constructs in this repository. This filter changes only Doxygen's input.
# The compiled C# source remains untouched.
$text = # Keep the current input text available for the checks or transformations below.
    [regex]::Replace( # Compute the value assigned to the text.
        $text, # Pass this argument to Replace as part of the current transformation.
        '\brecord(?!\s+struct\b)\b', # Pass this argument to Replace as part of the current transformation.
        'class') # Pass this argument to Replace as part of the current transformation.

$text = # Keep the current input text available for the checks or transformations below.
    [regex]::Replace( # Compute the value assigned to the text.
        $text, # Pass this argument to Replace as part of the current transformation.
        '\brequired\s+', # Pass this argument to Replace as part of the current transformation.
        '') # Pass this argument to Replace as part of the current transformation.

$text = # Keep the current input text available for the checks or transformations below.
    [regex]::Replace( # Compute the value assigned to the text.
        $text, # Pass this argument to Replace as part of the current transformation.
        '\binit\s*;', # Pass this argument to Replace as part of the current transformation.
        'set;') # Pass this argument to Replace as part of the current transformation.

# Doxygen 1.17 mis-associates members of the private nested GuidedDescentResult
# helper with the enclosing generic GLS optimizer. The helper is private,
# appears at the end of the source file, and is not part of the public API.
# Remove only this private helper from Doxygen's input stream while preserving
# the real compiled C# source unchanged.
if ($InputFile.EndsWith( # Apply the following work only when this condition is satisfied.
    "GuidedLocalSearchOptimizer.cs", # Identify the source or generated artifact consumed by this operation.
    [System.StringComparison]::OrdinalIgnoreCase)) { # Pass this argument to EndsWith as part of the current transformation.

    $nestedHelperPattern = # Set the nested helper pattern for the operations that follow.
        '(?s)\r?\n    private readonly struct GuidedDescentResult(?:[ \t]*//[^\r\n]*)?\s*\{.*?\r?\n    \}[ \t]*(?://[^\r\n]*)?\r?\n\}[ \t]*(?://[^\r\n]*)?\s*$' # Compute the value assigned to the nested helper pattern.

    $filtered = # Set the filtered for the operations that follow.
        [regex]::Replace( # Compute the value assigned to the filtered.
            $text, # Pass this argument to Replace as part of the current transformation.
            $nestedHelperPattern, # Pass this argument to Replace as part of the current transformation.
            "`n}") # Pass this argument to Replace as part of the current transformation.

    if ($filtered -eq $text) { # Check the stated validation precondition.
        throw "Doxygen C# filter could not isolate private GuidedDescentResult helper." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    $text = $filtered # Retain the text for rendering or validation.
} # Return to the common path after the condition-dependent work.

[Console]::OutputEncoding = # Encode the text sent back to Doxygen as UTF-8.
    [System.Text.UTF8Encoding]::new($false) # Run the new operation using the supplied arguments.

[Console]::Write($text) # Run the Write operation using the supplied arguments.
