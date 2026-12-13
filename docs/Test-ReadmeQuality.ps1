[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

$readmePath = # Resolve the input path used for the subsequent read or validation.
    Join-Path $Root "README.md" # Resolve the child location relative to the selected base path.

if (-not (Test-Path -LiteralPath $readmePath)) { # Check that the required path exists before accessing it.
    throw "README quality: README.md is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$readme = # Set the readme for the operations that follow.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $readmePath, # Pass this argument to ReadAllText as part of the current transformation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

if ($readme.Contains("## Documentation contract")) { # Check that this source or generated artifact contains the required marker.
    throw "README quality: the internal Documentation contract section must not be exposed in README.md." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

function Test-HasTrailingWhitespace([string]$Line) { # Keep the work and temporary values for Test-HasTrailingWhitespace local to this helper.
    if ($null -eq $Line -or $Line.Length -eq 0) { # Choose this path based on whether the optional input is available.
        return $false # Return the stated value or end the helper on this control path.
    } # Complete the actions selected by whether the optional input is available.

    $last = # Set the last for the operations that follow.
        $Line[$Line.Length - 1] # Compute the value assigned to the last.

    return ( # Return the stated value or end the helper on this control path.
        $last -eq ' ' -or # Allow the next condition as an alternative to the preceding check.
        $last -eq [char]9) # Allow this alternative to satisfy the check.
} # Return control to the caller after Test-HasTrailingWhitespace completes.

if (Test-HasTrailingWhitespace '```') { # Check the stated validation precondition.
    throw "README quality self-test: Markdown fence must not be treated as trailing whitespace." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if (-not (Test-HasTrailingWhitespace "x ")) { # Check the stated validation precondition.
    throw "README quality self-test: trailing space was not detected." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$tabSelfTest = # Set the tab self test for the operations that follow.
    "x" + [char]9 # Compute the value assigned to the tab self test.

if (-not (Test-HasTrailingWhitespace $tabSelfTest)) { # Check the stated validation precondition.
    throw "README quality self-test: trailing tab was not detected." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$readmeLines = # Set the readme lines for the operations that follow.
    $readme -split "`r?`n" # Compute the value assigned to the readme lines.

for ($index = 0; $index -lt $readmeLines.Count; $index++) { # Set the index for the operations that follow.
    if (Test-HasTrailingWhitespace $readmeLines[$index]) { # Check the stated validation precondition.
        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "README quality: trailing whitespace at line {0}." -f # Fill the placeholders using the values supplied on the following lines.
            ($index + 1)) # Finish evaluating the enclosed input before the next operation.
    } # Continue only if this validation guard passes.
} # Complete the work in this scope before continuing the enclosing operation.

if ([regex]::IsMatch( # Apply the following work only when this condition is satisfied.
    $readme, # Pass this argument to IsMatch as part of the current transformation.
    '(?is)<td\b[^>]*>\s*</td>')) { # Pass this argument to IsMatch as part of the current transformation.
    throw "README quality: empty table cells are forbidden; use balanced cards or colspan." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ([regex]::IsMatch( # Apply the following work only when this condition is satisfied.
    $readme, # Pass this argument to IsMatch as part of the current transformation.
    '(?is)<p>\s*<a\s+href="[^"]*/components/')) { # Pass this argument to IsMatch as part of the current transformation.
    throw "README quality: scientific component cards must live inside the Scientific components table." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$algorithmSection = # Set the algorithm section for the operations that follow.
    [regex]::Match( # Compute the value assigned to the algorithm section.
        $readme, # Pass this argument to Match as part of the current transformation.
        '(?ms)^## All algorithms\s*(?<body>.*?)(?=^## Scientific components\s*$)') # Pass this argument to Match as part of the current transformation.

if (-not $algorithmSection.Success) { # Check the stated validation precondition.
    throw "README quality: All algorithms section is missing or malformed." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

foreach ($cell in [regex]::Matches( # Provide the inputs within this expression before evaluating its result.
    $algorithmSection.Groups["body"].Value, # Pass this argument to Matches as part of the current transformation.
    '(?is)<td\b[^>]*>(?<body>.*?)</td>')) { # Pass this argument to Matches as part of the current transformation.

    if (-not $cell.Groups["body"].Value.Contains('<a href=')) { # Check that this source or generated artifact contains the required marker.
        throw "README quality: every algorithm card must have a clickable title." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

$componentSection = # Set the component section for the operations that follow.
    [regex]::Match( # Compute the value assigned to the component section.
        $readme, # Pass this argument to Match as part of the current transformation.
        '(?ms)^## Scientific components\s*(?<body>.*)\z') # Pass this argument to Match as part of the current transformation.

if (-not $componentSection.Success) { # Check the stated validation precondition.
    throw "README quality: Scientific components section is missing." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

foreach ($cell in [regex]::Matches( # Provide the inputs within this expression before evaluating its result.
    $componentSection.Groups["body"].Value, # Pass this argument to Matches as part of the current transformation.
    '(?is)<td\b[^>]*>(?<body>.*?)</td>')) { # Pass this argument to Matches as part of the current transformation.

    if (-not $cell.Groups["body"].Value.Contains('<a href=')) { # Check that this source or generated artifact contains the required marker.
        throw "README quality: every scientific component card must be clickable." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

foreach ($linkedTitle in @( # Gather the selected values as an array, even when there are zero or one results.
    "GRASP with Path Relinking", # Keep this text entry in the order expected by its consumer.
    "Evolutionary Path Relinking", # Keep this text entry in the order expected by its consumer.
    "CMA-ES Components", # Keep this text entry in the order expected by its consumer.
    "Advanced Ant Colony Optimization", # Keep this text entry in the order expected by its consumer.
    "Memetic Algorithm Components" # Keep this text entry in the order expected by its consumer.
)) { # Finish collecting the input list before processing its entries.
    $pattern = # Set the pattern for the operations that follow.
        '<a\s+href="[^"]+"><strong>' + # Compute the value assigned to the pattern.
        [regex]::Escape($linkedTitle) + # Run the Escape operation using the supplied arguments.
        '</strong></a>' # Supply this markup fragment to the generated document.

    if (-not [regex]::IsMatch( # Apply the following work only when this condition is satisfied.
        $readme, # Pass this argument to IsMatch as part of the current transformation.
        $pattern)) { # Pass this argument to IsMatch as part of the current transformation.
        throw "README quality: '$linkedTitle' is not presented as a clickable card." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.
} # Finish the per-entry work before advancing the enumeration.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "artificial-bee-colony-karaboga-basturk-2007" # Supply the text value, expanding the interpolated fields as required.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $readme.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "README quality: expected marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        (Join-Path $Root "docs\algorithm-catalog.json"), # Pass this argument to ReadAllText as part of the current transformation.
        [System.Text.Encoding]::UTF8) | # Pass this argument to ReadAllText as part of the current transformation.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$algorithms = # Collect the records to inspect or render in the next stage.
    @($catalog.algorithms) # Compute the value assigned to the algorithms.

$publicCountMarker = # Set the public count marker for the operations that follow.
    "$($algorithms.Count) public algorithms" # Compute the value assigned to the public count marker.

if (-not $readme.Contains($publicCountMarker)) { # Check that this source or generated artifact contains the required marker.
    throw "README quality: dynamic public-algorithm count marker '$publicCountMarker' is missing." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$swarmCount = # Keep the count for the later report or validation condition.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Keep only the entries matching the following predicate.
            [string]$_.category -eq "swarm-intelligence" # Supply the text value, expanding the interpolated fields as required.
        } # Complete the work in this scope before continuing the enclosing operation.
    ).Count # Read the resulting count to check or report the collected entries.

$swarmCountMarker = # Set the swarm count marker for the operations that follow.
    "$swarmCount swarm methods" # Compute the value assigned to the swarm count marker.

if (-not $readme.Contains($swarmCountMarker)) { # Check that this source or generated artifact contains the required marker.
    throw "README quality: dynamic swarm count marker '$swarmCountMarker' is missing." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$evolutionaryCount = # Keep the count for the later report or validation condition.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Keep only the entries matching the following predicate.
            [string]$_.category -eq "evolutionary-methods" # Supply the text value, expanding the interpolated fields as required.
        } # Complete the work in this scope before continuing the enclosing operation.
    ).Count # Read the resulting count to check or report the collected entries.

$evolutionaryCountMarker = # Set the evolutionary count marker for the operations that follow.
    "$evolutionaryCount evolutionary methods" # Compute the value assigned to the evolutionary count marker.

if (-not $readme.Contains($evolutionaryCountMarker)) { # Check that this source or generated artifact contains the required marker.
    throw "README quality: dynamic evolutionary count marker '$evolutionaryCountMarker' is missing." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$trajectoryCount = # Keep the count for the later report or validation condition.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Keep only the entries matching the following predicate.
            [string]$_.category -eq "trajectory-based-methods" # Supply the text value, expanding the interpolated fields as required.
        } # Complete the work in this scope before continuing the enclosing operation.
    ).Count # Read the resulting count to check or report the collected entries.

$trajectoryCountMarker = # Set the trajectory count marker for the operations that follow.
    "$trajectoryCount trajectory methods" # Compute the value assigned to the trajectory count marker.

if (-not $readme.Contains($trajectoryCountMarker)) { # Check that this source or generated artifact contains the required marker.
    throw "README quality: dynamic trajectory count marker '$trajectoryCountMarker' is missing." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

foreach ($algorithm in $algorithms) { # Process the current algorithm descriptor before advancing the input collection.
    $id = # Assign the result computed on the next line to the destination above.
        [string]$algorithm.id # Complete this operation using the specified value or member.

    if (-not $readme.Contains($id)) { # Check that this source or generated artifact contains the required marker.
        throw "README quality: stable ID '$id' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    $cardPattern = # Set the card pattern for the operations that follow.
        '(?is)<td\b[^>]*>' + # Compute the value assigned to the card pattern.
        '(?:(?!</td>).)*' + # Add this contribution to the accumulated value or output.
        '<a\s+href="[^"]+"><strong>[^<]+</strong></a>' + # Supply this markup fragment to the generated document.
        '(?:(?!</td>).)*' + # Add this contribution to the accumulated value or output.
        [regex]::Escape($id) + # Run the Escape operation using the supplied arguments.
        '(?:(?!</td>).)*' + # Add this contribution to the accumulated value or output.
        '</td>' # Supply this markup fragment to the generated document.

    if (-not [regex]::IsMatch( # Apply the following work only when this condition is satisfied.
            $readme, # Pass this argument to IsMatch as part of the current transformation.
            $cardPattern)) { # Pass this argument to IsMatch as part of the current transformation.
        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "README quality: stable ID '$id' is not contained " + # Append this part to the expression assembled on the following line.
            "in a table card with a clickable title.") # Add this contribution to the accumulated value or output.
    } # Continue only if this validation guard passes.
} # Complete the work for the current algorithm descriptor before moving to the next item.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> `
    "README quality validation passed: all cards clickable, tables balanced, components integrated and internal contract removed." <# Supply this input to Write-Host before the downstream operation. #> `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
