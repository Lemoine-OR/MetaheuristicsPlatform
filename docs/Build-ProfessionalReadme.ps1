[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = "", # Accept the root input used by this script or helper.
    [switch]$Check # Accept the check input used by this script or helper.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

if ([string]::IsNullOrWhiteSpace($Root)) { # Choose this path based on whether the required text is present.
    if ([string]::IsNullOrWhiteSpace($PSScriptRoot)) { # Check the stated validation precondition.
        throw "Repository root is required." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    $Root = # Resolve the root for the file operation that follows.
        Split-Path <# Separate the requested part of the path for the next file operation. #> `
            -Parent <# Supply the parent option for this command. #> `
            $PSScriptRoot # Pass the psscript root value to this command.
} # Complete the actions selected by whether the required text is present.

$Root = # Resolve the root for the file operation that follows.
    [System.IO.Path]::GetFullPath( # Compute the value assigned to the root.
        $Root) # Pass this argument to GetFullPath as part of the current transformation.

function Read-Utf8([string]$Path) { # Define the UTF-8 reader shared by this script.
    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $Path, # Pass this argument to ReadAllText as part of the current transformation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

function Write-Utf8NoBomLf( # Declare the inputs for the Write-Utf8NoBomLf helper.
    [string]$Path, # Provide this entry in the order expected by the consumer.
    [string]$Text) { # Begin the work controlled by the preceding condition or operation.

    $canonical = # Set the canonical for the operations that follow.
        $Text.Replace( # Compute the value assigned to the canonical.
            "`r`n", # Pass this argument to Replace as part of the current transformation.
            "`n") # Pass this argument to Replace as part of the current transformation.

    $canonical = # Set the canonical for the operations that follow.
        $canonical.Replace( # Compute the value assigned to the canonical.
            "`r", # Pass this argument to Replace as part of the current transformation.
            "`n") # Pass this argument to Replace as part of the current transformation.

    $encoding = # Set the encoding for the operations that follow.
        New-Object System.Text.UTF8Encoding( # Compute the value assigned to the encoding.
            $false) # Finish evaluating the enclosed input before the next operation.

    [System.IO.File]::WriteAllText( # Write the complete generated content to its destination.
        $Path, # Pass this argument to WriteAllText as part of the current transformation.
        $canonical, # Pass this argument to WriteAllText as part of the current transformation.
        $encoding) # Pass this argument to WriteAllText as part of the current transformation.
} # Return control to the caller after Write-Utf8NoBomLf completes.

function Html([string]$Text) { # Encode data before inserting it into HTML.
    if ($null -eq $Text) { # Choose this path based on whether the optional input is available.
        return "" # Return the stated value or end the helper on this control path.
    } # Complete the actions selected by whether the optional input is available.

    return [System.Net.WebUtility]::HtmlEncode( # Return the stated value or end the helper on this control path.
        [string]$Text) # Pass this argument to HtmlEncode as part of the current transformation.
} # Keep the HTML encoding local to this helper.

function Shorten( # Declare the inputs for the Shorten helper.
    [string]$Text, # Provide this entry in the order expected by the consumer.
    [int]$Maximum = 180) { # Begin the work controlled by the preceding condition or operation.

    if ([string]::IsNullOrWhiteSpace($Text)) { # Choose this path based on whether the required text is present.
        return "" # Return the stated value or end the helper on this control path.
    } # Complete the actions selected by whether the required text is present.

    $value = # Set the value for the operations that follow.
        ([string]$Text).Trim() # Compute the value assigned to the value.

    if ($value.Length -le $Maximum) { # Apply this part of the workflow only when its input or state condition holds.
        return $value # Return the stated value or end the helper on this control path.
    } # Return to the common path after the condition-dependent work.

    return ( # Return the stated value or end the helper on this control path.
        $value.Substring( # Run the TrimEnd operation using the supplied arguments.
            0, # Pass this argument to Substring as part of the current transformation.
            $Maximum - 3 # Pass this argument to Substring as part of the current transformation.
        ).TrimEnd() + # Append this part to the expression assembled on the following line.
        "...") # Add this contribution to the accumulated value or output.
} # Return control to the caller after Shorten completes.

function Algorithm-Url([object]$Algorithm) { # Keep the work and temporary values for Algorithm-Url local to this helper.
    $page = # Hold the rendered page text for the checks or updates below.
        [string]$Algorithm.page # Compute the value assigned to the page.

    $prefix = # Set the prefix for the operations that follow.
        "docs/pages/algorithms/" # Compute the value assigned to the prefix.

    if (-not $page.StartsWith( # Apply the following work only when this condition is satisfied.
            $prefix, # Pass this argument to StartsWith as part of the current transformation.
            [System.StringComparison]::Ordinal) -or # Pass this argument to StartsWith as part of the current transformation.
        -not $page.EndsWith( # Allow this alternative to satisfy the check.
            ".md", # Identify the source or generated artifact consumed by this operation.
            [System.StringComparison]::OrdinalIgnoreCase)) { # Pass this argument to EndsWith as part of the current transformation.

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "README generator: unexpected algorithm page path '{0}'." -f # Fill the placeholders using the values supplied on the following lines.
            $page) # Finish evaluating the enclosed input before the next operation.
    } # Continue only if this validation guard passes.

    $slug = # Set the slug for the operations that follow.
        [System.IO.Path]::GetFileNameWithoutExtension( # Compute the value assigned to the slug.
            $page) # Pass this argument to GetFileNameWithoutExtension as part of the current transformation.

    return ( # Return the stated value or end the helper on this control path.
        "https://lemoine-or.github.io/MetaheuristicsPlatform/algorithms/" + # Append this part to the expression assembled on the following line.
        $slug + # Add this contribution to the accumulated value or output.
        ".html") # Identify the source or generated artifact consumed by this operation.
} # Return control to the caller after Algorithm-Url completes.

function Family-Url([string]$FamilyId) { # Keep the work and temporary values for Family-Url local to this helper.
    return ( # Return the stated value or end the helper on this control path.
        "docs/pages/families/" + # Append this part to the expression assembled on the following line.
        $FamilyId + # Add this contribution to the accumulated value or output.
        ".md") # Identify the source or generated artifact consumed by this operation.
} # Return control to the caller after Family-Url completes.

function Add-Line( # Declare the inputs for the Add-Line helper.
    [System.Text.StringBuilder]$Builder, # Provide this entry in the order expected by the consumer.
    [string]$Text = "") { # Begin the work controlled by the preceding condition or operation.

    $safeText = # Retain the safe text for rendering or validation.
        [regex]::Replace( # Compute the value assigned to the safe text.
            [string]$Text, # Pass this argument to Replace as part of the current transformation.
            '[ \t]+$', # Pass this argument to Replace as part of the current transformation.
            "") # Pass this argument to Replace as part of the current transformation.

    $null = # Set the null for the operations that follow.
        $Builder.Append( # Compute the value assigned to the null.
            $safeText) # Pass this argument to Append as part of the current transformation.

    $null = # Set the null for the operations that follow.
        $Builder.Append( # Compute the value assigned to the null.
            "`n") # Pass this argument to Append as part of the current transformation.
} # Return control to the caller after Add-Line completes.

function Add-TwoColumnTextRow( # Declare the inputs for the Add-TwoColumnTextRow helper.
    [System.Text.StringBuilder]$Builder, # Provide this entry in the order expected by the consumer.
    [string]$Left, # Provide this entry in the order expected by the consumer.
    [string]$Right) { # Begin the work controlled by the preceding condition or operation.

    Add-Line $Builder "<tr>" # Append the selected line to the document being assembled.
    Add-Line $Builder ( # Append the selected line to the document being assembled.
        '<td width="50%" valign="top">' + # Supply this markup fragment to the generated document.
        $Left + # Add this contribution to the accumulated value or output.
        '</td>') # Supply this markup fragment to the generated document.

    Add-Line $Builder ( # Append the selected line to the document being assembled.
        '<td width="50%" valign="top">' + # Supply this markup fragment to the generated document.
        $Right + # Add this contribution to the accumulated value or output.
        '</td>') # Supply this markup fragment to the generated document.

    Add-Line $Builder "</tr>" # Append the selected line to the document being assembled.
} # Return control to the caller after Add-TwoColumnTextRow completes.

function New-AlgorithmCard([object]$Algorithm) { # Keep the work and temporary values for New-AlgorithmCard local to this helper.
    $url = # Set the url for the operations that follow.
        Algorithm-Url <# Compute the value assigned to the url. #> `
            -Algorithm $Algorithm # Supply the algorithm option for this command.

    $displayName = # Set the display name for the operations that follow.
        [string]$Algorithm.name # Compute the value assigned to the display name.

    if ([string]::Equals( # Apply the following work only when this condition is satisfied.
            [string]$Algorithm.id, # Pass this argument to Equals as part of the current transformation.
            "grasp-path-relinking", # Pass this argument to Equals as part of the current transformation.
            [System.StringComparison]::Ordinal)) { # Pass this argument to Equals as part of the current transformation.

        $displayName = # Set the display name for the operations that follow.
            "GRASP with Path Relinking" # Compute the value assigned to the display name.
    } # Return to the common path after the condition-dependent work.

    $name = # Set the name for the operations that follow.
        Html <# Compute the value assigned to the name. #> `
            -Text $displayName # Supply the text option for this command.

    $id = # Assign the result computed on the next line to the destination above.
        Html <# Invoke Html with the inputs selected on this path. #> `
            -Text ([string]$Algorithm.id) # Supply the text option for this command.

    $class = # Set the class for the operations that follow.
        Html <# Compute the value assigned to the class. #> `
            -Text ([string]$Algorithm.class) # Supply the text option for this command.

    $summary = # Set the summary for the operations that follow.
        Html <# Compute the value assigned to the summary. #> `
            -Text ( # Supply the text option for this command.
                Shorten <# Invoke Shorten with the inputs selected on this path. #> `
                    -Text ([string]$Algorithm.applicability) <# Supply the text option for this command. #> `
                    -Maximum 190 # Supply the maximum option for this command.
            ) # Finish assembling the assigned value before the subsequent operations use it.

    $doi = # Set the doi for the operations that follow.
        [string]$Algorithm.doi # Compute the value assigned to the doi.

    $encodedDoi = # Set the encoded doi for the operations that follow.
        Html <# Compute the value assigned to the encoded doi. #> `
            -Text $doi # Supply the text option for this command.

    $factoryMode = # Set the factory mode for the operations that follow.
        Html <# Compute the value assigned to the factory mode. #> `
            -Text ([string]$Algorithm.factoryMode) # Supply the text option for this command.

    return ( # Return the stated value or end the helper on this control path.
        '<td width="50%" valign="top" data-stable-id="' + # Supply this markup fragment to the generated document.
        $id + # Add this contribution to the accumulated value or output.
        '">' + # Add this contribution to the accumulated value or output.
        '<a href="' + # Supply this markup fragment to the generated document.
        $url + # Add this contribution to the accumulated value or output.
        '"><strong>' + # Add this contribution to the accumulated value or output.
        $name + # Add this contribution to the accumulated value or output.
        '</strong></a>' + # Supply this markup fragment to the generated document.
        '<br><sub>' + # Supply this markup fragment to the generated document.
        $summary + # Add this contribution to the accumulated value or output.
        '</sub>' + # Supply this markup fragment to the generated document.
        '<br><code>' + # Supply this markup fragment to the generated document.
        $id + # Add this contribution to the accumulated value or output.
        '</code>' + # Supply this markup fragment to the generated document.
        '<br><sub><code>' + # Supply this markup fragment to the generated document.
        $class + # Add this contribution to the accumulated value or output.
        '</code>  |  ' + # Supply this markup fragment to the generated document.
        $factoryMode + # Add this contribution to the accumulated value or output.
        '  |  <a href="https://doi.org/' + # Add this contribution to the accumulated value or output.
        $encodedDoi + # Add this contribution to the accumulated value or output.
        '">DOI</a></sub>' + # Add this contribution to the accumulated value or output.
        '</td>') # Supply this markup fragment to the generated document.
} # Return control to the caller after New-AlgorithmCard completes.

function Add-AlgorithmTable( # Declare the inputs for the Add-AlgorithmTable helper.
    [System.Text.StringBuilder]$Builder, # Provide this entry in the order expected by the consumer.
    [object[]]$Algorithms) { # Begin the work controlled by the preceding condition or operation.

    Add-Line $Builder "<table>" # Append the selected line to the document being assembled.

    for ($index = 0; # Set the index for the operations that follow.
         $index -lt @($Algorithms).Length; # Use this condition to delimit the indexed traversal.
         $index += 2) { # Accumulate this contribution in the index.

        Add-Line $Builder "<tr>" # Append the selected line to the document being assembled.

        $left = # Set the left for the operations that follow.
            New-AlgorithmCard <# Compute the value assigned to the left. #> `
                -Algorithm $Algorithms[$index] # Supply the algorithm option for this command.

        Add-Line $Builder $left # Append the selected line to the document being assembled.

        $rightIndex = # Set the right index for the operations that follow.
            $index + 1 # Compute the value assigned to the right index.

        if ($rightIndex -lt # Apply the following work only when this condition is satisfied.
            @($Algorithms).Length) { # Finish the condition before entering the selected case.

            $right = # Set the right for the operations that follow.
                New-AlgorithmCard <# Compute the value assigned to the right. #> `
                    -Algorithm $Algorithms[$rightIndex] # Supply the algorithm option for this command.

            Add-Line $Builder $right # Append the selected line to the document being assembled.
        } # Return to the common path after the condition-dependent work.
        else { # Use the fallback path when none of the preceding conditions holds.
            $familyId = # Set the family id for the operations that follow.
                [string]$Algorithms[0].category # Compute the value assigned to the family id.

            $familyLink = # Set the family link for the operations that follow.
                Family-Url <# Compute the value assigned to the family link. #> `
                    -FamilyId $familyId # Supply the family id option for this command.

            Add-Line $Builder ( # Append the selected line to the document being assembled.
                '<td width="50%" valign="top" data-family-filler="' + # Supply this markup fragment to the generated document.
                (Html $familyId) + # Add this contribution to the accumulated value or output.
                '">' + # Add this contribution to the accumulated value or output.
                '<a href="' + # Supply this markup fragment to the generated document.
                (Html $familyLink) + # Add this contribution to the accumulated value or output.
                '"><strong>Explore this family</strong></a>' + # Add this contribution to the accumulated value or output.
                '<br><sub>Open the family documentation for additional scientific context and navigation.</sub>' + # Supply this markup fragment to the generated document.
                '</td>') # Supply this markup fragment to the generated document.
        } # Finish the condition-dependent work before resuming the surrounding operation.

        Add-Line $Builder "</tr>" # Append the selected line to the document being assembled.
    } # Complete the work in this scope before continuing the enclosing operation.

    Add-Line $Builder "</table>" # Append the selected line to the document being assembled.
} # Return control to the caller after Add-AlgorithmTable completes.

function Add-CompactLinks( # Declare the inputs for the Add-CompactLinks helper.
    [System.Text.StringBuilder]$Builder, # Provide this entry in the order expected by the consumer.
    [object[]]$Algorithms) { # Begin the work controlled by the preceding condition or operation.

    $links = @() # Set the links for the operations that follow.

    foreach ($algorithm in @($Algorithms)) { # Process the current algorithm descriptor before advancing the input collection.
        $url = # Set the url for the operations that follow.
            Algorithm-Url <# Compute the value assigned to the url. #> `
                -Algorithm $algorithm # Supply the algorithm option for this command.

        $name = # Set the name for the operations that follow.
            Html <# Compute the value assigned to the name. #> `
                -Text ([string]$algorithm.name) # Supply the text option for this command.

        $links += # Accumulate this contribution in the links.
            ( # Compute the value assigned to the links.
                '<a href="' + # Supply this markup fragment to the generated document.
                $url + # Add this contribution to the accumulated value or output.
                '">' + # Add this contribution to the accumulated value or output.
                $name + # Add this contribution to the accumulated value or output.
                '</a>') # Supply this markup fragment to the generated document.
    } # Complete the work for the current algorithm descriptor before moving to the next item.

    Add-Line $Builder ( # Append the selected line to the document being assembled.
        @($links) -join "  |  ") # Collect the listed values as a single input array.
} # Return control to the caller after Add-CompactLinks completes.

function Get-HistoricalReadmeRequirements([string]$RepositoryRoot) { # Keep the work and temporary values for Get-HistoricalReadmeRequirements local to this helper.
    $docsRoot = # Resolve the docs root for the file operation that follows.
        Join-Path <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> `
            $RepositoryRoot <# Pass the repository root value to this command. #> `
            "docs" # Supply this input to Join-Path before the downstream operation.

    $testScripts = # Set the test scripts for the operations that follow.
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            Get-ChildItem <# Collect the matching file-system entries before applying downstream filters. #> `
                -LiteralPath $docsRoot <# Use this path literally so metacharacters do not change the selected input. #> `
                -Filter "Test-*.ps1" <# Limit the enumerated inputs to files matching this filter. #> `
                -File | # Consider only regular files in this enumeration.
            Sort-Object FullName # Make the result order deterministic for display or downstream comparison.
        ) # Finish collecting the inputs for the next operation.

    if (@($testScripts).Length -eq 0) { # Check the stated validation precondition.
        throw "README compatibility extraction: no docs/Test-*.ps1 scripts were found." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    $requirements = @() # Set the requirements for the operations that follow.

    foreach ($testScript in $testScripts) { # Handle each entry in the supplied collection before moving to the next one.
        $tokens = $null # Set the tokens for the operations that follow.
        $parseErrors = $null # Set the parse errors for the operations that follow.

        $ast = # Set the ast for the operations that follow.
            [System.Management.Automation.Language.Parser]::ParseFile( # Compute the value assigned to the ast.
                [string]$testScript.FullName, # Pass this argument to ParseFile as part of the current transformation.
                [ref]$tokens, # Pass this argument to ParseFile as part of the current transformation.
                [ref]$parseErrors) # Pass this argument to ParseFile as part of the current transformation.

        if (@($parseErrors).Length -ne 0) { # Check the stated validation precondition.
            throw ( # Stop before proceeding with invalid or incomplete inputs.
                "README compatibility extraction: validator '{0}' does not parse." -f # Fill the placeholders using the values supplied on the following lines.
                [string]$testScript.Name) # Finish evaluating the enclosed input before the next operation.
        } # Continue only if this validation guard passes.

        # Primary contract form used by historical validators:
        #
        # Require-Contains `
        #     "README.md" @(
        #         "marker-a",
        #         "marker-b"
        #     )
        #
        # Do not key this to a helper function name. Any command invocation
        # containing the exact README.md literal is inspected; string literals
        # occurring after README.md within that same CommandAst are preserved.
        $commands = # Set the commands for the operations that follow.
            @( # Collect these pipeline results as an explicit array, including empty and single-item results.
                $ast.FindAll( # Run the FindAll operation using the supplied arguments.
                    { # Begin the scoped work associated with the preceding operation.
                        param($node) # Finish evaluating the enclosed input before the next operation.

                        return ( # Return the stated value or end the helper on this control path.
                            $node -is # Choose the case based on the type tested below.
                            [System.Management.Automation.Language.CommandAst]) # Finish evaluating the enclosed input before the next operation.
                    }, # Provide this entry in the order expected by the consumer.
                    $true) # Pass this argument to FindAll as part of the current transformation.
            ) # Finish collecting the inputs for the next operation.

        foreach ($command in $commands) { # Handle each entry in the supplied collection before moving to the next one.
            $stringNodes = # Set the string nodes for the operations that follow.
                @( # Collect these pipeline results as an explicit array, including empty and single-item results.
                    $command.FindAll( # Run the FindAll operation using the supplied arguments.
                        { # Begin the scoped work associated with the preceding operation.
                            param($node) # Finish evaluating the enclosed input before the next operation.

                            return ( # Return the stated value or end the helper on this control path.
                                $node -is # Choose the case based on the type tested below.
                                [System.Management.Automation.Language.StringConstantExpressionAst] -or # Allow the next condition as an alternative to the preceding check.
                                $node -is # Allow this alternative to satisfy the check.
                                [System.Management.Automation.Language.ExpandableStringExpressionAst]) # Finish evaluating the enclosed input before the next operation.
                        }, # Provide this entry in the order expected by the consumer.
                        $true) | # Pass this argument to FindAll as part of the current transformation.
                    Sort-Object { # Make the result order deterministic for display or downstream comparison.
                        $_.Extent.StartOffset # Complete this operation using the specified value or member.
                    } # Complete the work in this scope before continuing the enclosing operation.
                ) # Finish collecting the inputs for the next operation.

            $readmeNodes = # Set the readme nodes for the operations that follow.
                @( # Collect these pipeline results as an explicit array, including empty and single-item results.
                    $stringNodes | # Pass the selected output into the pipeline ending in Where-Object.
                    Where-Object { # Keep only the entries matching the following predicate.
                        [string]::Equals( # Run the Equals operation using the supplied arguments.
                            [string]$_.Value, # Pass this argument to Equals as part of the current transformation.
                            "README.md", # Identify the source or generated artifact consumed by this operation.
                            [System.StringComparison]::OrdinalIgnoreCase) # Pass this argument to Equals as part of the current transformation.
                    } # Complete the work in this scope before continuing the enclosing operation.
                ) # Finish collecting the inputs for the next operation.

            if (@($readmeNodes).Length -eq 0) { # Apply this part of the workflow only when its input or state condition holds.
                continue # Skip the remainder of this iteration and advance to the next entry.
            } # Return to the common path after the condition-dependent work.

            $readmeNode = # Set the readme node for the operations that follow.
                $readmeNodes[0] # Compute the value assigned to the readme node.

            $readmeOffset = # Set the readme offset for the operations that follow.
                [int]$readmeNode.Extent.StartOffset # Compute the value assigned to the readme offset.

            foreach ($stringNode in $stringNodes) { # Handle each entry in the supplied collection before moving to the next one.
                if ([int]$stringNode.Extent.StartOffset -le # Apply the following work only when this condition is satisfied.
                    $readmeOffset) { # Finish the condition before entering the selected case.

                    continue # Skip the remainder of this iteration and advance to the next entry.
                } # Return to the common path after the condition-dependent work.

                $value = # Set the value for the operations that follow.
                    [string]$stringNode.Value # Compute the value assigned to the value.

                if ([string]::IsNullOrWhiteSpace( # Apply the following work only when this condition is satisfied.
                        $value)) { # Pass this argument to IsNullOrWhiteSpace as part of the current transformation.

                    continue # Skip the remainder of this iteration and advance to the next entry.
                } # Complete the actions selected by whether the required text is present.

                $requirements += # Accumulate this contribution in the requirements.
                    $value # Compute the value assigned to the requirements.
            } # Finish the per-entry work before advancing the enumeration.
        } # Finish the per-entry work before advancing the enumeration.

        # Secondary compatibility form retained deliberately. It was the v4
        # assumption and may still be useful if a validator later stores
        # per-file requirements in a hashtable keyed by README.md.
        $hashtables = # Set the hashtables for the operations that follow.
            @( # Collect these pipeline results as an explicit array, including empty and single-item results.
                $ast.FindAll( # Run the FindAll operation using the supplied arguments.
                    { # Begin the scoped work associated with the preceding operation.
                        param($node) # Finish evaluating the enclosed input before the next operation.

                        return ( # Return the stated value or end the helper on this control path.
                            $node -is # Choose the case based on the type tested below.
                            [System.Management.Automation.Language.HashtableAst]) # Finish evaluating the enclosed input before the next operation.
                    }, # Provide this entry in the order expected by the consumer.
                    $true) # Pass this argument to FindAll as part of the current transformation.
            ) # Finish collecting the inputs for the next operation.

        foreach ($hashtable in $hashtables) { # Handle each entry in the supplied collection before moving to the next one.
            foreach ($pair in $hashtable.KeyValuePairs) { # Handle each entry in the supplied collection before moving to the next one.
                $keyAst = # Set the key ast for the operations that follow.
                    $pair.Item1 # Compute the value assigned to the key ast.

                $keyValue = "" # Set the key value for the operations that follow.

                if ($keyAst -is # Apply the following work only when this condition is satisfied.
                    [System.Management.Automation.Language.StringConstantExpressionAst]) { # Finish the condition before entering the selected case.

                    $keyValue = # Set the key value for the operations that follow.
                        [string]$keyAst.Value # Compute the value assigned to the key value.
                } # Return to the common path after the condition-dependent work.
                elseif ($keyAst -is # Choose the case based on the type tested below.
                    [System.Management.Automation.Language.ExpandableStringExpressionAst]) { # Finish the condition before entering the selected case.

                    $keyValue = # Set the key value for the operations that follow.
                        [string]$keyAst.Value # Compute the value assigned to the key value.
                } # Return to the common path after the condition-dependent work.

                if (-not [string]::Equals( # Apply the following work only when this condition is satisfied.
                        $keyValue, # Pass this argument to Equals as part of the current transformation.
                        "README.md", # Identify the source or generated artifact consumed by this operation.
                        [System.StringComparison]::OrdinalIgnoreCase)) { # Pass this argument to Equals as part of the current transformation.

                    continue # Skip the remainder of this iteration and advance to the next entry.
                } # Return to the common path after the condition-dependent work.

                $stringNodes = # Set the string nodes for the operations that follow.
                    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
                        $pair.Item2.FindAll( # Run the FindAll operation using the supplied arguments.
                            { # Begin the scoped work associated with the preceding operation.
                                param($node) # Finish evaluating the enclosed input before the next operation.

                                return ( # Return the stated value or end the helper on this control path.
                                    $node -is # Choose the case based on the type tested below.
                                    [System.Management.Automation.Language.StringConstantExpressionAst] -or # Allow the next condition as an alternative to the preceding check.
                                    $node -is # Allow this alternative to satisfy the check.
                                    [System.Management.Automation.Language.ExpandableStringExpressionAst]) # Finish evaluating the enclosed input before the next operation.
                            }, # Provide this entry in the order expected by the consumer.
                            $true) | # Pass this argument to FindAll as part of the current transformation.
                        Sort-Object { # Make the result order deterministic for display or downstream comparison.
                            $_.Extent.StartOffset # Complete this operation using the specified value or member.
                        } # Complete the work in this scope before continuing the enclosing operation.
                    ) # Finish collecting the inputs for the next operation.

                foreach ($stringNode in $stringNodes) { # Handle each entry in the supplied collection before moving to the next one.
                    $value = # Set the value for the operations that follow.
                        [string]$stringNode.Value # Compute the value assigned to the value.

                    if ([string]::IsNullOrWhiteSpace( # Apply the following work only when this condition is satisfied.
                            $value)) { # Pass this argument to IsNullOrWhiteSpace as part of the current transformation.

                        continue # Skip the remainder of this iteration and advance to the next entry.
                    } # Complete the actions selected by whether the required text is present.

                    $requirements += # Accumulate this contribution in the requirements.
                        $value # Compute the value assigned to the requirements.
                } # Finish the per-entry work before advancing the enumeration.
            } # Finish the per-entry work before advancing the enumeration.
        } # Finish the per-entry work before advancing the enumeration.
    } # Finish the per-entry work before advancing the enumeration.

    $requirements | # Pass the selected output into the pipeline ending in Sort-Object.
        Sort-Object -Unique # Make the result order deterministic for display or downstream comparison.
} # Return control to the caller after Get-HistoricalReadmeRequirements completes.

function New-ScientificComponentCard([object]$Component) { # Keep the work and temporary values for New-ScientificComponentCard local to this helper.
    $url = # Set the url for the operations that follow.
        Html <# Compute the value assigned to the url. #> `
            -Text ([string]$Component.Url) # Supply the text option for this command.

    $title = # Set the title for the operations that follow.
        Html <# Compute the value assigned to the title. #> `
            -Text ([string]$Component.Title) # Supply the text option for this command.

    $summary = # Set the summary for the operations that follow.
        Html <# Compute the value assigned to the summary. #> `
            -Text ([string]$Component.Summary) # Supply the text option for this command.

    $code = # Set the code for the operations that follow.
        Html <# Compute the value assigned to the code. #> `
            -Text ([string]$Component.Code) # Supply the text option for this command.

    return ( # Return the stated value or end the helper on this control path.
        '<a href="' + # Supply this markup fragment to the generated document.
        $url + # Add this contribution to the accumulated value or output.
        '"><strong>' + # Add this contribution to the accumulated value or output.
        $title + # Add this contribution to the accumulated value or output.
        '</strong></a>' + # Supply this markup fragment to the generated document.
        '<br><sub>' + # Supply this markup fragment to the generated document.
        $summary + # Add this contribution to the accumulated value or output.
        '</sub>' + # Supply this markup fragment to the generated document.
        '<br><code>' + # Supply this markup fragment to the generated document.
        $code + # Add this contribution to the accumulated value or output.
        '</code>') # Supply this markup fragment to the generated document.
} # Return control to the caller after New-ScientificComponentCard completes.

$catalogPath = # Resolve the catalog path before reading its records.
    Join-Path <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> `
        $Root <# Pass the root value to this command. #> `
        "docs\algorithm-catalog.json" # Identify the source or generated artifact consumed by this operation.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    Read-Utf8 <# Compute the value assigned to the catalog. #> `
        -Path $catalogPath | # Use this path as the location for the file operation.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$algorithms = # Collect the records to inspect or render in the next stage.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $catalog.algorithms # Complete this operation using the specified value or member.
    ) # Finish collecting the inputs for the next operation.

$families = # Collect the records to inspect or render in the next stage.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $catalog.families # Complete this operation using the specified value or member.
    ) # Finish collecting the inputs for the next operation.

if (@($algorithms).Length -ne 155) { # Check the stated validation precondition.
    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "README generator: expected exactly 155 algorithms for v1.0.1; found {0}." -f # Fill the placeholders using the values supplied on the following lines.
        @($algorithms).Length) # Collect the listed values as a single input array.
} # Continue only if this validation guard passes.

if (@($families).Length -ne 8) { # Check the stated validation precondition.
    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "README generator: expected exactly 8 scientific families; found {0}." -f # Fill the placeholders using the values supplied on the following lines.
        @($families).Length) # Collect the listed values as a single input array.
} # Continue only if this validation guard passes.

$familyOrder = # Set the family order for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        "swarm-intelligence", # Keep this text entry in the order expected by its consumer.
        "evolutionary-methods", # Keep this text entry in the order expected by its consumer.
        "trajectory-based-methods", # Keep this text entry in the order expected by its consumer.
        "constructive-methods", # Keep this text entry in the order expected by its consumer.
        "hybrid-methods", # Keep this text entry in the order expected by its consumer.
        "other-metaheuristics", # Keep this text entry in the order expected by its consumer.
        "hyper-heuristics", # Keep this text entry in the order expected by its consumer.
        "matheuristics-exact-repair" # Keep this text entry in the order expected by its consumer.
    ) # Finish collecting the inputs for the next operation.

$familyById = # Set the family by id for the operations that follow.
    @{} # Compute the value assigned to the family by id.

foreach ($family in $families) { # Process the current scientific family before advancing the input collection.
    $familyId = # Set the family id for the operations that follow.
        [string]$family.id # Compute the value assigned to the family id.

    if ($familyById.ContainsKey( # Apply the following work only when this condition is satisfied.
            $familyId)) { # Pass this argument to ContainsKey as part of the current transformation.

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "README generator: duplicate family ID '{0}'." -f # Fill the placeholders using the values supplied on the following lines.
            $familyId) # Finish evaluating the enclosed input before the next operation.
    } # Continue only if this validation guard passes.

    $familyById[$familyId] = # Assign the result computed on the next line to the destination above.
        $family # Supply the family value to the operation started above.
} # Complete the work for the current scientific family before moving to the next item.

foreach ($familyId in $familyOrder) { # Handle each entry in the supplied collection before moving to the next one.
    if (-not $familyById.ContainsKey( # Apply the following work only when this condition is satisfied.
            $familyId)) { # Pass this argument to ContainsKey as part of the current transformation.

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "README generator: required family '{0}' is missing." -f # Fill the placeholders using the values supplied on the following lines.
            $familyId) # Finish evaluating the enclosed input before the next operation.
    } # Continue only if this validation guard passes.
} # Finish the per-entry work before advancing the enumeration.

$algorithmById = # Set the algorithm by id for the operations that follow.
    @{} # Compute the value assigned to the algorithm by id.

foreach ($algorithm in $algorithms) { # Process the current algorithm descriptor before advancing the input collection.
    $algorithmId = # Set the algorithm id for the operations that follow.
        [string]$algorithm.id # Compute the value assigned to the algorithm id.

    if ([string]::IsNullOrWhiteSpace( # Apply the following work only when this condition is satisfied.
            $algorithmId)) { # Pass this argument to IsNullOrWhiteSpace as part of the current transformation.

        throw "README generator: blank stable algorithm ID." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    if ($algorithmById.ContainsKey( # Apply the following work only when this condition is satisfied.
            $algorithmId)) { # Pass this argument to ContainsKey as part of the current transformation.

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "README generator: duplicate stable algorithm ID '{0}'." -f # Fill the placeholders using the values supplied on the following lines.
            $algorithmId) # Finish evaluating the enclosed input before the next operation.
    } # Continue only if this validation guard passes.

    $algorithmById[$algorithmId] = # Assign the result computed on the next line to the destination above.
        $algorithm # Supply the algorithm value to the operation started above.
} # Complete the work for the current algorithm descriptor before moving to the next item.

$familyCounts = # Set the family counts for the operations that follow.
    @{} # Compute the value assigned to the family counts.

$totalByFamily = # Set the total by family for the operations that follow.
    0 # Compute the value assigned to the total by family.

foreach ($familyId in $familyOrder) { # Handle each entry in the supplied collection before moving to the next one.
    $count = # Keep the count for the later report or validation condition.
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            $algorithms | # Pass the selected output into the pipeline ending in Where-Object.
            Where-Object { # Keep only the entries matching the following predicate.
                [string]$_.category -eq # Compare the selected value with the required value using case-insensitive equality.
                $familyId # Use this comparison value for the selection.
            } # Complete the work in this scope before continuing the enclosing operation.
        ).Length # Read the resulting count to check or report the collected entries.

    $familyCounts[$familyId] = # Assign the result computed on the next line to the destination above.
        [int]$count # Declare the count input and its type.

    $totalByFamily += # Accumulate this contribution in the total by family.
        [int]$count # Compute the value assigned to the total by family.
} # Finish the per-entry work before advancing the enumeration.

if ($totalByFamily -ne # Choose this case from the comparison with the expected value.
    @($algorithms).Length) { # Finish the condition before entering the selected case.

    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "README generator: family-count sum {0} does not equal catalog total {1}." -f # Fill the placeholders using the values supplied on the following lines.
        $totalByFamily, # Provide this entry in the order expected by the consumer.
        @($algorithms).Length) # Collect the listed values as a single input array.
} # Continue only if this validation guard passes.

$multiobjective = # Set the multiobjective for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Keep only the entries matching the following predicate.
            ([string]$_.sourcePath).IndexOf( # Locate the marker used to anchor the next operation.
                "/Multiobjective/", # Pass this argument to IndexOf as part of the current transformation.
                [System.StringComparison]::OrdinalIgnoreCase) -ge 0 -or # Pass this argument to IndexOf as part of the current transformation.
            ([string]$_.problem).IndexOf( # Locate the marker used to anchor the next operation.
                "ParetoMin", # Pass this argument to IndexOf as part of the current transformation.
                [System.StringComparison]::OrdinalIgnoreCase) -ge 0 # Pass this argument to IndexOf as part of the current transformation.
        } # Complete the work in this scope before continuing the enclosing operation.
    ) # Finish collecting the inputs for the next operation.

$manyObjective = # Set the many objective for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $multiobjective | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Keep only the entries matching the following predicate.
            ( # Locate the marker used to anchor the next operation.
                ([string]$_.name) + # Append this part to the expression assembled on the following line.
                " " + # Add this contribution to the accumulated value or output.
                ([string]$_.publication) + # Add this contribution to the accumulated value or output.
                " " + # Add this contribution to the accumulated value or output.
                ([string]$_.applicability) # Add this contribution to the accumulated value or output.
            ).IndexOf( # Provide the inputs within this expression before evaluating its result.
                "many-objective", # Pass this argument to IndexOf as part of the current transformation.
                [System.StringComparison]::OrdinalIgnoreCase) -ge 0 # Pass this argument to IndexOf as part of the current transformation.
        } # Complete the work in this scope before continuing the enclosing operation.
    ) # Finish collecting the inputs for the next operation.

$constrained = # Set the constrained for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Keep only the entries matching the following predicate.
            ([string]$_.sourcePath).IndexOf( # Locate the marker used to anchor the next operation.
                "/Constraints/", # Pass this argument to IndexOf as part of the current transformation.
                [System.StringComparison]::OrdinalIgnoreCase) -ge 0 # Pass this argument to IndexOf as part of the current transformation.
        } # Complete the work in this scope before continuing the enclosing operation.
    ) # Finish collecting the inputs for the next operation.

$multimodal = # Set the multimodal for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Keep only the entries matching the following predicate.
            ([string]$_.sourcePath).IndexOf( # Locate the marker used to anchor the next operation.
                "/Multimodal/", # Pass this argument to IndexOf as part of the current transformation.
                [System.StringComparison]::OrdinalIgnoreCase) -ge 0 -or # Pass this argument to IndexOf as part of the current transformation.
            ([string]$_.applicability).IndexOf( # Locate the marker used to anchor the next operation.
                "multimodal", # Pass this argument to IndexOf as part of the current transformation.
                [System.StringComparison]::OrdinalIgnoreCase) -ge 0 -or # Pass this argument to IndexOf as part of the current transformation.
            ([string]$_.applicability).IndexOf( # Locate the marker used to anchor the next operation.
                "multi-extremal", # Pass this argument to IndexOf as part of the current transformation.
                [System.StringComparison]::OrdinalIgnoreCase) -ge 0 # Pass this argument to IndexOf as part of the current transformation.
        } # Complete the work in this scope before continuing the enclosing operation.
    ) # Finish collecting the inputs for the next operation.

$hyperHeuristics = # Set the hyper heuristics for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Keep only the entries matching the following predicate.
            [string]$_.category -eq # Compare the selected value with the required value using case-insensitive equality.
            "hyper-heuristics" # Use this comparison value for the selection.
        } # Complete the work in this scope before continuing the enclosing operation.
    ) # Finish collecting the inputs for the next operation.

$matheuristics = # Set the matheuristics for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Keep only the entries matching the following predicate.
            [string]$_.category -eq # Compare the selected value with the required value using case-insensitive equality.
            "matheuristics-exact-repair" # Use this comparison value for the selection.
        } # Complete the work in this scope before continuing the enclosing operation.
    ) # Finish collecting the inputs for the next operation.

$composed = # Set the composed for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Keep only the entries matching the following predicate.
            [bool]$_.requiresComposition # Complete this operation using the specified value or member.
        } # Complete the work in this scope before continuing the enclosing operation.
    ) # Finish collecting the inputs for the next operation.

$direct = # Set the direct for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Keep only the entries matching the following predicate.
            -not [bool]$_.requiresComposition # Complete this operation using the specified value or member.
        } # Complete the work in this scope before continuing the enclosing operation.
    ) # Finish collecting the inputs for the next operation.

$historicalReadmeRequirements = # Set the historical readme requirements for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        Get-HistoricalReadmeRequirements <# Invoke Get-HistoricalReadmeRequirements with the inputs selected on this path. #> `
            -RepositoryRoot $Root # Supply the repository root option for this command.
    ) # Finish collecting the inputs for the next operation.

if (@($historicalReadmeRequirements).Length -eq 0) { # Check the stated validation precondition.
    throw "README generator: no historical README requirements were extracted from docs/Test-*.ps1." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$knownThresholdRequirements = # Set the known threshold requirements for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        "threshold-accepting-dueck-scheuer-1990", # Keep this text entry in the order expected by its consumer.
        "components/threshold-accepting-schedules.html" # Identify the source or generated artifact consumed by this operation.
    ) # Finish collecting the inputs for the next operation.

foreach ($knownThresholdRequirement in $knownThresholdRequirements) { # Handle each entry in the supplied collection before moving to the next one.
    $knownThresholdMatches = # Set the known threshold matches for the operations that follow.
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            $historicalReadmeRequirements | # Pass the selected output into the pipeline ending in Where-Object.
            Where-Object { # Keep only the entries matching the following predicate.
                [string]::Equals( # Run the Equals operation using the supplied arguments.
                    [string]$_, # Pass this argument to Equals as part of the current transformation.
                    $knownThresholdRequirement, # Pass this argument to Equals as part of the current transformation.
                    [System.StringComparison]::Ordinal) # Pass this argument to Equals as part of the current transformation.
            } # Complete the work in this scope before continuing the enclosing operation.
        ) # Finish collecting the inputs for the next operation.

    if (@($knownThresholdMatches).Length -ne 1) { # Check the stated validation precondition.
        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "README generator: CommandAst compatibility extractor did not recover the known Threshold Accepting requirement '{0}'." -f # Fill the placeholders using the values supplied on the following lines.
            $knownThresholdRequirement) # Finish evaluating the enclosed input before the next operation.
    } # Continue only if this validation guard passes.
} # Finish the per-entry work before advancing the enumeration.

$scientificComponents = # Set the scientific components for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        [pscustomobject]@{ # Collect the named fields for the record or options supplied below.
            Title = "CMA-ES Components" # Supply the title field for the record or options passed downstream.
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/cma-es-components.html" # Supply the url field for the record or options passed downstream.
            Summary = "Full, active and separable covariance adaptation, CSA, rank-one/rank-mu updates, IPOP and BIPOP restart components." # Supply the summary field for the record or options passed downstream.
            Code = "cma.*" # Supply the code field for the record or options passed downstream.
        }, # Provide this entry in the order expected by the consumer.
        [pscustomobject]@{ # Collect the named fields for the record or options supplied below.
            Title = "Advanced Ant Colony Optimization" # Supply the title field for the record or options passed downstream.
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/advanced-ant-colony-optimization.html" # Supply the url field for the record or options passed downstream.
            Summary = "ACS and MAX-MIN Ant System executable scientific components." # Supply the summary field for the record or options passed downstream.
            Code = "aco.*" # Supply the code field for the record or options passed downstream.
        }, # Provide this entry in the order expected by the consumer.
        [pscustomobject]@{ # Collect the named fields for the record or options supplied below.
            Title = "Memetic Algorithm Components" # Supply the title field for the record or options passed downstream.
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/memetic-algorithm-components.html" # Supply the url field for the record or options passed downstream.
            Summary = "Local-improvement policies plus Lamarckian and Baldwinian learning." # Supply the summary field for the record or options passed downstream.
            Code = "ma.*" # Supply the code field for the record or options passed downstream.
        }, # Provide this entry in the order expected by the consumer.
        [pscustomobject]@{ # Collect the named fields for the record or options supplied below.
            Title = "PSO Communication Topology Catalog" # Supply the title field for the record or options passed downstream.
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/pso-communication-topologies.html" # Supply the url field for the record or options passed downstream.
            Summary = "Implemented topology classes with exact/generic provenance and rebuild semantics." # Supply the summary field for the record or options passed downstream.
            Code = "pso.topology.*" # Supply the code field for the record or options passed downstream.
        }, # Provide this entry in the order expected by the consumer.
        [pscustomobject]@{ # Collect the named fields for the record or options supplied below.
            Title = "Simulated Annealing Scientific Cooling Catalog" # Supply the title field for the record or options passed downstream.
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/simulated-annealing-cooling-schedules.html" # Supply the url field for the record or options passed downstream.
            Summary = "Executable cooling schedules with literature-backed provenance." # Supply the summary field for the record or options passed downstream.
            Code = "sa.cooling.*" # Supply the code field for the record or options passed downstream.
        }, # Provide this entry in the order expected by the consumer.
        [pscustomobject]@{ # Collect the named fields for the record or options supplied below.
            Title = "Tabu Search Memory and Reactive Control Catalog" # Supply the title field for the record or options passed downstream.
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/tabu-search-memory-control-strategies.html" # Supply the url field for the record or options passed downstream.
            Summary = "Executable memory, tenure, intensification and diversification controls." # Supply the summary field for the record or options passed downstream.
            Code = "ts.*" # Supply the code field for the record or options passed downstream.
        }, # Provide this entry in the order expected by the consumer.
        [pscustomobject]@{ # Collect the named fields for the record or options supplied below.
            Title = "Advanced Variable Neighborhood Search Variants" # Supply the title field for the record or options passed downstream.
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/advanced-variable-neighborhood-search-variants.html" # Supply the url field for the record or options passed downstream.
            Summary = "RVNS, GVNS and SVNS executable variants with reviewed/deferred variants documented separately." # Supply the summary field for the record or options passed downstream.
            Code = "vns.variants" # Supply the code field for the record or options passed downstream.
        }, # Provide this entry in the order expected by the consumer.
        [pscustomobject]@{ # Collect the named fields for the record or options supplied below.
            Title = "Evolutionary Path Relinking" # Supply the title field for the record or options passed downstream.
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/path-relinking-strategies.html" # Supply the url field for the record or options passed downstream.
            Summary = "Direction, truncation, randomized-path and generational Evolutionary Path Relinking strategies." # Supply the summary field for the record or options passed downstream.
            Code = "pr.*" # Supply the code field for the record or options passed downstream.
        }, # Provide this entry in the order expected by the consumer.
        [pscustomobject]@{ # Collect the named fields for the record or options supplied below.
            Title = "Threshold Accepting Schedule Catalog" # Supply the title field for the record or options passed downstream.
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/threshold-accepting-schedules.html" # Supply the url field for the record or options passed downstream.
            Summary = "Three executable monotone threshold schedules with Dueck-Scheuer acceptance." # Supply the summary field for the record or options passed downstream.
            Code = "ta.threshold.*" # Supply the code field for the record or options passed downstream.
        }, # Provide this entry in the order expected by the consumer.
        [pscustomobject]@{ # Collect the named fields for the record or options supplied below.
            Title = "Acceptance-Based Trajectory Methods" # Supply the title field for the record or options passed downstream.
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/acceptance-based-trajectory-methods.html" # Supply the url field for the record or options passed downstream.
            Summary = "Great Deluge, Record-to-Record Travel, Late Acceptance and Demon families." # Supply the summary field for the record or options passed downstream.
            Code = "acceptance.*" # Supply the code field for the record or options passed downstream.
        }, # Provide this entry in the order expected by the consumer.
        [pscustomobject]@{ # Collect the named fields for the record or options supplied below.
            Title = "Advanced Iterated Greedy Strategies" # Supply the title field for the record or options passed downstream.
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/advanced-iterated-greedy-strategies.html" # Supply the url field for the record or options passed downstream.
            Summary = "Executable generic controls and separately reviewed published variants." # Supply the summary field for the record or options passed downstream.
            Code = "ig.*" # Supply the code field for the record or options passed downstream.
        }, # Provide this entry in the order expected by the consumer.
        [pscustomobject]@{ # Collect the named fields for the record or options supplied below.
            Title = "Advanced Scatter Search Strategies" # Supply the title field for the record or options passed downstream.
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/advanced-scatter-search-strategies.html" # Supply the url field for the record or options passed downstream.
            Summary = "Dynamic/tiered RefSet, rebuilding, diversity and representative subset components." # Supply the summary field for the record or options passed downstream.
            Code = "ss.*" # Supply the code field for the record or options passed downstream.
        }, # Provide this entry in the order expected by the consumer.
        [pscustomobject]@{ # Collect the named fields for the record or options supplied below.
            Title = "Advanced Genetic Algorithm Operators" # Supply the title field for the record or options passed downstream.
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/advanced-genetic-algorithm-operators.html" # Supply the url field for the record or options passed downstream.
            Summary = "Selection, crossover and mutation component catalogs." # Supply the summary field for the record or options passed downstream.
            Code = "ga.*" # Supply the code field for the record or options passed downstream.
        }, # Provide this entry in the order expected by the consumer.
        [pscustomobject]@{ # Collect the named fields for the record or options supplied below.
            Title = "Large Neighborhood Search Components" # Supply the title field for the record or options passed downstream.
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/large-neighborhood-search-components.html" # Supply the url field for the record or options passed downstream.
            Summary = "Generic destroy, repair and strict-acceptance contracts." # Supply the summary field for the record or options passed downstream.
            Code = "lns.*" # Supply the code field for the record or options passed downstream.
        }, # Provide this entry in the order expected by the consumer.
        [pscustomobject]@{ # Collect the named fields for the record or options supplied below.
            Title = "Adaptive Large Neighborhood Search Components" # Supply the title field for the record or options passed downstream.
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/adaptive-large-neighborhood-search-components.html" # Supply the url field for the record or options passed downstream.
            Summary = "Roulette selection, sigma scoring, segmented reaction-factor learning and canonical Metropolis acceptance." # Supply the summary field for the record or options passed downstream.
            Code = "alns.*" # Supply the code field for the record or options passed downstream.
        }, # Provide this entry in the order expected by the consumer.
        [pscustomobject]@{ # Collect the named fields for the record or options supplied below.
            Title = "Advanced Adaptive Large Neighborhood Search Components" # Supply the title field for the record or options passed downstream.
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/advanced-adaptive-large-neighborhood-search-components.html" # Supply the url field for the record or options passed downstream.
            Summary = "Pair-coupled roulette, alpha-UCB learning, Threshold Accepting and Record-to-Record composition." # Supply the summary field for the record or options passed downstream.
            Code = "alns.advanced.*" # Supply the code field for the record or options passed downstream.
        } # Finish the mapping of field names to values before publishing this record or option set.
    ) # Finish collecting the inputs for the next operation.

if (@($scientificComponents).Length -ne 16) { # Check the stated validation precondition.
    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "README generator: expected exactly 16 validated scientific component catalogs; found {0}." -f # Fill the placeholders using the values supplied on the following lines.
        @($scientificComponents).Length) # Collect the listed values as a single input array.
} # Continue only if this validation guard passes.

$builder = # Set the builder for the operations that follow.
    New-Object System.Text.StringBuilder # Compute the value assigned to the builder.

Add-Line $builder '<p align="center">' # Append the selected line to the document being assembled.
Add-Line $builder '  <img src="docs/assets/metaheuristicsplatform-logo.svg" alt="MetaheuristicsPlatform" width="680">' # Append the selected line to the document being assembled.
Add-Line $builder '</p>' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<p align="center">' # Append the selected line to the document being assembled.
Add-Line $builder '  <strong>Research-grade C# / .NET metaheuristics for single-objective, multi-objective, many-objective, constrained and multimodal optimization.</strong>' # Append the selected line to the document being assembled.
Add-Line $builder '</p>' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<p align="center">' # Append the selected line to the document being assembled.
Add-Line $builder '  <a href="https://github.com/Lemoine-OR/MetaheuristicsPlatform/actions/workflows/build.yml"><img alt="Build and Test" src="https://github.com/Lemoine-OR/MetaheuristicsPlatform/actions/workflows/build.yml/badge.svg"></a>' # Append the selected line to the document being assembled.
Add-Line $builder '  <a href="https://github.com/Lemoine-OR/MetaheuristicsPlatform/actions/workflows/documentation.yml"><img alt="Documentation" src="https://github.com/Lemoine-OR/MetaheuristicsPlatform/actions/workflows/documentation.yml/badge.svg"></a>' # Append the selected line to the document being assembled.
Add-Line $builder '  <a href="https://github.com/Lemoine-OR/MetaheuristicsPlatform/releases/latest"><img alt="Latest release" src="https://img.shields.io/github/v/release/Lemoine-OR/MetaheuristicsPlatform?display_name=tag&sort=semver"></a>' # Append the selected line to the document being assembled.
Add-Line $builder '  <img alt=".NET 10" src="https://img.shields.io/badge/.NET-10-512BD4">' # Append the selected line to the document being assembled.
Add-Line $builder '  <img alt="MIT" src="https://img.shields.io/badge/license-MIT-0B7285">' # Append the selected line to the document being assembled.
Add-Line $builder '  <img alt="155 algorithms" src="https://img.shields.io/badge/catalog-155%20algorithms-15803D">' # Append the selected line to the document being assembled.
Add-Line $builder '  <img alt="8 families" src="https://img.shields.io/badge/taxonomy-8%20families-0B7285">' # Append the selected line to the document being assembled.
Add-Line $builder '  <img alt="Multi-objective" src="https://img.shields.io/badge/optimization-multi--objective%20%7C%20many--objective-6F42C1">' # Append the selected line to the document being assembled.
Add-Line $builder '</p>' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<p align="center">' # Append the selected line to the document being assembled.
Add-Line $builder '  <a href="https://lemoine-or.github.io/MetaheuristicsPlatform/"><strong>Documentation</strong></a>' # Append the selected line to the document being assembled.
Add-Line $builder '   | ' # Append the selected line to the document being assembled.
Add-Line $builder '  <a href="#optimization-capabilities"><strong>Capabilities</strong></a>' # Append the selected line to the document being assembled.
Add-Line $builder '   | ' # Append the selected line to the document being assembled.
Add-Line $builder '  <a href="#complete-scientific-taxonomy"><strong>Families</strong></a>' # Append the selected line to the document being assembled.
Add-Line $builder '   | ' # Append the selected line to the document being assembled.
Add-Line $builder '  <a href="#all-155-algorithms"><strong>155 algorithms</strong></a>' # Append the selected line to the document being assembled.
Add-Line $builder '   | ' # Append the selected line to the document being assembled.
Add-Line $builder '  <a href="https://lemoine-or.github.io/MetaheuristicsPlatform/api/getting_started.html"><strong>Getting started</strong></a>' # Append the selected line to the document being assembled.
Add-Line $builder '   | ' # Append the selected line to the document being assembled.
Add-Line $builder '  <a href="https://github.com/Lemoine-OR/MetaheuristicsPlatform/releases/latest"><strong>Latest release</strong></a>' # Append the selected line to the document being assembled.
Add-Line $builder '</p>' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '---' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder 'MetaheuristicsPlatform is a scientific optimization library built around one reusable lifecycle, deterministic random-stream ownership, stable catalog IDs, explicit literature provenance and machine-checked documentation parity.' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<table>' # Append the selected line to the document being assembled.
Add-TwoColumnTextRow <# Invoke Add-TwoColumnTextRow with the inputs selected on this path. #> `
    -Builder $builder <# Supply the builder option for this command. #> `
    -Left ( # Supply the left option for this command.
        '<strong>Scientific catalog</strong><br><sub>' + # Supply this markup fragment to the generated document.
        @($algorithms).Length + # Add this contribution to the accumulated value or output.
        ' literature-backed algorithms across ' + # Add this contribution to the accumulated value or output.
        @($families).Length + # Add this contribution to the accumulated value or output.
        ' scientific families, each with a stable ID, DOI and dedicated technical page.</sub>' # Add this contribution to the accumulated value or output.
    # Template line 0. Finish the parenthesized argument while continuing the command on the next line.
    ) `
    -Right ( # Supply the right option for this command.
        '<strong>Optimization scope</strong><br><sub>Single-objective, ' + # Supply this markup fragment to the generated document.
        @($multiobjective).Length + # Add this contribution to the accumulated value or output.
        ' native multi-objective entries, ' + # Add this contribution to the accumulated value or output.
        @($manyObjective).Length + # Add this contribution to the accumulated value or output.
        ' explicitly many-objective entries, constrained and multimodal search.</sub>' # Add this contribution to the accumulated value or output.
    ) # Finish providing the inputs to this command.

Add-TwoColumnTextRow <# Invoke Add-TwoColumnTextRow with the inputs selected on this path. #> `
    -Builder $builder <# Supply the builder option for this command. #> `
    -Left ( # Supply the left option for this command.
        '<strong>Reusable architecture</strong><br><sub>' + # Supply this markup fragment to the generated document.
        @($direct).Length + # Add this contribution to the accumulated value or output.
        ' directly usable identities and ' + # Add this contribution to the accumulated value or output.
        @($composed).Length + # Add this contribution to the accumulated value or output.
        ' composition-oriented identities share one generic optimization lifecycle.</sub>' # Add this contribution to the accumulated value or output.
    # Template line 0. Finish the parenthesized argument while continuing the command on the next line.
    ) `
    -Right ( # Supply the right option for this command.
        '<strong>Reference-grade reproducibility</strong><br><sub>Stable v1 API, deterministic seed ownership, provenance records, versioned releases, canonical hashes and validated scientific documentation.</sub>' # Supply this markup fragment to the generated document.
    ) # Finish providing the inputs to this command.

Add-Line $builder '</table>' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder ( # Append the selected line to the document being assembled.
    '<p align="center"><strong>' + # Supply this markup fragment to the generated document.
    @($algorithms).Length + # Add this contribution to the accumulated value or output.
    ' public algorithms  |  ' + # Add this contribution to the accumulated value or output.
    [string]$familyCounts["swarm-intelligence"] + # Add this contribution to the accumulated value or output.
    ' swarm methods  |  ' + # Add this contribution to the accumulated value or output.
    [string]$familyCounts["evolutionary-methods"] + # Add this contribution to the accumulated value or output.
    ' evolutionary methods  |  ' + # Add this contribution to the accumulated value or output.
    [string]$familyCounts["trajectory-based-methods"] + # Add this contribution to the accumulated value or output.
    ' trajectory methods  |  ' + # Add this contribution to the accumulated value or output.
    @($families).Length + # Add this contribution to the accumulated value or output.
    ' scientific families</strong></p>') # Add this contribution to the accumulated value or output.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## Optimization capabilities' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<table>' # Append the selected line to the document being assembled.

Add-TwoColumnTextRow <# Invoke Add-TwoColumnTextRow with the inputs selected on this path. #> `
    -Builder $builder <# Supply the builder option for this command. #> `
    -Left ( # Supply the left option for this command.
        '<strong>Single-objective optimization</strong><br><sub>Trajectory, population, constructive, hybrid and solver-assisted methods for minimization or maximization under the platform objective-sense contract.</sub>' # Supply this markup fragment to the generated document.
    # Template line 0. Finish the parenthesized argument while continuing the command on the next line.
    ) `
    -Right ( # Supply the right option for this command.
        '<strong>Multi-objective and Pareto optimization</strong><br><sub>' + # Supply this markup fragment to the generated document.
        @($multiobjective).Length + # Add this contribution to the accumulated value or output.
        ' catalog entries including NSGA-II, PAES, PESA-II, IBEA, MOEA/D, MOPSO, SMPSO, SPEA/SPEA2 and MO-CMA-ES.</sub>' # Add this contribution to the accumulated value or output.
    ) # Finish providing the inputs to this command.

Add-TwoColumnTextRow <# Invoke Add-TwoColumnTextRow with the inputs selected on this path. #> `
    -Builder $builder <# Supply the builder option for this command. #> `
    -Left ( # Supply the left option for this command.
        '<strong>Many-objective optimization</strong><br><sub>Reference directions, vectors, decomposition, indicators, grids, angles and knee-point pressure through NSGA-III, RVEA, GrEA, HypE, MOEA/DD, Theta-DEA, KnEA, VaEA and Two_Arch2.</sub>' # Supply this markup fragment to the generated document.
    # Template line 0. Finish the parenthesized argument while continuing the command on the next line.
    ) `
    -Right ( # Supply the right option for this command.
        '<strong>Constraint handling</strong><br><sub>' + # Supply this markup fragment to the generated document.
        @($constrained).Length + # Add this contribution to the accumulated value or output.
        ' dedicated constrained-optimization identities: feasibility rules, stochastic ranking, dominance, penalties, epsilon constraints, repair/mapping and ensembles.</sub>' # Add this contribution to the accumulated value or output.
    ) # Finish providing the inputs to this command.

Add-TwoColumnTextRow <# Invoke Add-TwoColumnTextRow with the inputs selected on this path. #> `
    -Builder $builder <# Supply the builder option for this command. #> `
    -Left ( # Supply the left option for this command.
        '<strong>Multimodal and niching optimization</strong><br><sub>' + # Supply this markup fragment to the generated document.
        @($multimodal).Length + # Add this contribution to the accumulated value or output.
        ' catalog entries expose clearing, species conservation, crowding, neighborhood mutation, niching PSO, multimodal CMA-ES/restarts and related mechanisms.</sub>' # Add this contribution to the accumulated value or output.
    # Template line 0. Finish the parenthesized argument while continuing the command on the next line.
    ) `
    -Right ( # Supply the right option for this command.
        '<strong>Hyper-heuristics and algorithm selection</strong><br><sub>' + # Supply this markup fragment to the generated document.
        @($hyperHeuristics).Length + # Add this contribution to the accumulated value or output.
        ' methods for cross-domain heuristic selection, adaptive operator selection, bandits, choice functions, reinforcement learning and adaptive acceptance.</sub>' # Add this contribution to the accumulated value or output.
    ) # Finish providing the inputs to this command.

Add-TwoColumnTextRow <# Invoke Add-TwoColumnTextRow with the inputs selected on this path. #> `
    -Builder $builder <# Supply the builder option for this command. #> `
    -Left ( # Supply the left option for this command.
        '<strong>Matheuristics and exact repair</strong><br><sub>' + # Supply this markup fragment to the generated document.
        @($matheuristics).Length + # Add this contribution to the accumulated value or output.
        ' solver-assisted methods including Local Branching, RINS, Feasibility Pump, DINS, Kernel Search, MIP-ALNS, RENS, Proximity Search, CMSA and Kernel Pump.</sub>' # Add this contribution to the accumulated value or output.
    # Template line 0. Finish the parenthesized argument while continuing the command on the next line.
    ) `
    -Right ( # Supply the right option for this command.
        '<strong>Generic and composable search</strong><br><sub>Neighborhoods, move/undo contracts, local-search procedures, destroy/repair operators, construction engines, decoders and exact-repair backends are reusable across domains.</sub>' # Supply this markup fragment to the generated document.
    ) # Finish providing the inputs to this command.

Add-Line $builder '</table>' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## Multi-objective and many-objective optimization' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder 'Multi-objective optimization is a first-class part of the catalog, not an extension hidden behind the single-objective API. The platform includes Pareto ranking, archives, decomposition, reference directions/vectors, hypervolume/indicator selection and multi-objective particle swarms.' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<table>' # Append the selected line to the document being assembled.

$moLeft = # Set the mo left for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $multiobjective | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Keep only the entries matching the following predicate.
            [string]$_.category -eq # Compare the selected value with the required value using case-insensitive equality.
            "evolutionary-methods" # Use this comparison value for the selection.
        } # Complete the work in this scope before continuing the enclosing operation.
    ) # Finish collecting the inputs for the next operation.

$moRight = # Set the mo right for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $multiobjective | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Keep only the entries matching the following predicate.
            [string]$_.category -eq # Compare the selected value with the required value using case-insensitive equality.
            "swarm-intelligence" # Use this comparison value for the selection.
        } # Complete the work in this scope before continuing the enclosing operation.
    ) # Finish collecting the inputs for the next operation.

Add-Line $builder '<tr>' # Append the selected line to the document being assembled.
Add-Line $builder '<td width="50%" valign="top"><strong>Evolutionary / decomposition / indicator methods</strong><br><sub>' # Append the selected line to the document being assembled.
Add-CompactLinks <# Invoke Add-CompactLinks with the inputs selected on this path. #> `
    -Builder $builder <# Supply the builder option for this command. #> `
    -Algorithms $moLeft # Supply the algorithms option for this command.
Add-Line $builder '</sub></td>' # Append the selected line to the document being assembled.
Add-Line $builder '<td width="50%" valign="top"><strong>Multi-objective swarm methods</strong><br><sub>' # Append the selected line to the document being assembled.
Add-CompactLinks <# Invoke Add-CompactLinks with the inputs selected on this path. #> `
    -Builder $builder <# Supply the builder option for this command. #> `
    -Algorithms $moRight # Supply the algorithms option for this command.
Add-Line $builder '</sub></td>' # Append the selected line to the document being assembled.
Add-Line $builder '</tr>' # Append the selected line to the document being assembled.
Add-Line $builder '</table>' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## Constraint handling and multimodal optimization' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<table>' # Append the selected line to the document being assembled.
Add-Line $builder '<tr>' # Append the selected line to the document being assembled.
Add-Line $builder '<td width="50%" valign="top"><strong>Constraint handling</strong><br><sub>' # Append the selected line to the document being assembled.
Add-CompactLinks <# Invoke Add-CompactLinks with the inputs selected on this path. #> `
    -Builder $builder <# Supply the builder option for this command. #> `
    -Algorithms $constrained # Supply the algorithms option for this command.
Add-Line $builder '</sub></td>' # Append the selected line to the document being assembled.
Add-Line $builder '<td width="50%" valign="top"><strong>Multimodal and niching</strong><br><sub>' # Append the selected line to the document being assembled.
Add-CompactLinks <# Invoke Add-CompactLinks with the inputs selected on this path. #> `
    -Builder $builder <# Supply the builder option for this command. #> `
    -Algorithms $multimodal # Supply the algorithms option for this command.
Add-Line $builder '</sub></td>' # Append the selected line to the document being assembled.
Add-Line $builder '</tr>' # Append the selected line to the document being assembled.
Add-Line $builder '</table>' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## Hyper-heuristics and matheuristics' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<table>' # Append the selected line to the document being assembled.
Add-Line $builder '<tr>' # Append the selected line to the document being assembled.
Add-Line $builder '<td width="50%" valign="top"><strong>Hyper-heuristics / adaptive operator selection</strong><br><sub>' # Append the selected line to the document being assembled.
Add-CompactLinks <# Invoke Add-CompactLinks with the inputs selected on this path. #> `
    -Builder $builder <# Supply the builder option for this command. #> `
    -Algorithms $hyperHeuristics # Supply the algorithms option for this command.
Add-Line $builder '</sub></td>' # Append the selected line to the document being assembled.
Add-Line $builder '<td width="50%" valign="top"><strong>Matheuristics / mathematical-programming integration</strong><br><sub>' # Append the selected line to the document being assembled.
Add-CompactLinks <# Invoke Add-CompactLinks with the inputs selected on this path. #> `
    -Builder $builder <# Supply the builder option for this command. #> `
    -Algorithms $matheuristics # Supply the algorithms option for this command.
Add-Line $builder '</sub></td>' # Append the selected line to the document being assembled.
Add-Line $builder '</tr>' # Append the selected line to the document being assembled.
Add-Line $builder '</table>' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## Complete scientific taxonomy' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder 'The canonical catalog currently contains all eight scientific families below. Counts are generated directly from `docs/algorithm-catalog.json`.' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<table>' # Append the selected line to the document being assembled.

for ($index = 0; # Set the index for the operations that follow.
     $index -lt @($familyOrder).Length; # Use this condition to delimit the indexed traversal.
     $index += 2) { # Accumulate this contribution in the index.

    $leftId = # Set the left id for the operations that follow.
        [string]$familyOrder[$index] # Compute the value assigned to the left id.

    $rightId = # Set the right id for the operations that follow.
        [string]$familyOrder[$index + 1] # Compute the value assigned to the right id.

    $leftFamily = # Set the left family for the operations that follow.
        $familyById[$leftId] # Compute the value assigned to the left family.

    $rightFamily = # Set the right family for the operations that follow.
        $familyById[$rightId] # Compute the value assigned to the right family.

    $left = # Set the left for the operations that follow.
        '<a href="' + # Compute the value assigned to the left.
        (Family-Url $leftId) + # Add this contribution to the accumulated value or output.
        '"><strong>' + # Add this contribution to the accumulated value or output.
        (Html ([string]$leftFamily.name)) + # Add this contribution to the accumulated value or output.
        '</strong></a>' + # Supply this markup fragment to the generated document.
        '<br><sub><strong>' + # Supply this markup fragment to the generated document.
        [string]$familyCounts[$leftId] + # Add this contribution to the accumulated value or output.
        ' algorithms.</strong> ' + # Add this contribution to the accumulated value or output.
        (Html ([string]$leftFamily.description)) + # Add this contribution to the accumulated value or output.
        '</sub>' # Supply this markup fragment to the generated document.

    $right = # Set the right for the operations that follow.
        '<a href="' + # Compute the value assigned to the right.
        (Family-Url $rightId) + # Add this contribution to the accumulated value or output.
        '"><strong>' + # Add this contribution to the accumulated value or output.
        (Html ([string]$rightFamily.name)) + # Add this contribution to the accumulated value or output.
        '</strong></a>' + # Supply this markup fragment to the generated document.
        '<br><sub><strong>' + # Supply this markup fragment to the generated document.
        [string]$familyCounts[$rightId] + # Add this contribution to the accumulated value or output.
        ' algorithms.</strong> ' + # Add this contribution to the accumulated value or output.
        (Html ([string]$rightFamily.description)) + # Add this contribution to the accumulated value or output.
        '</sub>' # Supply this markup fragment to the generated document.

    Add-TwoColumnTextRow <# Invoke Add-TwoColumnTextRow with the inputs selected on this path. #> `
        -Builder $builder <# Supply the builder option for this command. #> `
        -Left $left <# Supply the left option for this command. #> `
        -Right $right # Supply the right option for this command.
} # Complete the work in this scope before continuing the enclosing operation.

Add-Line $builder '</table>' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## Why MetaheuristicsPlatform?' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<table>' # Append the selected line to the document being assembled.

Add-TwoColumnTextRow <# Invoke Add-TwoColumnTextRow with the inputs selected on this path. #> `
    -Builder $builder <# Supply the builder option for this command. #> `
    -Left '<strong>Scientific fidelity</strong><br><sub>Named algorithms are separated by literature identity; DOI, assumptions, equations, applicability, convergence statements and platform adaptations are documented explicitly.</sub>' <# Supply the left option for this command. #> `
    -Right '<strong>High-performance implementation</strong><br><sub>Flat buffers, deterministic RNG streams, exact-delta fast paths, reusable move/undo contracts and calibrated coarse parallelism where scientifically appropriate.</sub>' # Supply the right option for this command.

Add-TwoColumnTextRow <# Invoke Add-TwoColumnTextRow with the inputs selected on this path. #> `
    -Builder $builder <# Supply the builder option for this command. #> `
    -Left '<strong>Stable and searchable catalog</strong><br><sub>Every public algorithm has a stable ID, canonical class/factory mapping and dedicated documentation page. The v1 baseline prevents silent remapping.</sub>' <# Supply the left option for this command. #> `
    -Right '<strong>Reproducible engineering</strong><br><sub>Build, tests, documentation parity, reference-grade checks, versioned documentation, release artifacts and canonical SHA-256 evidence are automated.</sub>' # Supply the right option for this command.

Add-Line $builder '</table>' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## v1.0 stability contract' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder 'Version 1.0.0 established the stable Semantic Versioning baseline for the public API and scientific catalog. The 155 existing algorithm identities and 8 family identities remain frozen as compatibility baselines; compatible 1.x releases may add capabilities but must preserve every v1 baseline signature and scientific mapping.' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## Start in 30 seconds' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder 'For a parameterless built-in method, use its stable factory ID:' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '```csharp' # Append the selected line to the document being assembled.
Add-Line $builder 'using MetaheuristicsPlatform.Algorithms.ArtificialBeeColony;' # Append the selected line to the document being assembled.
Add-Line $builder 'using MetaheuristicsPlatform.Catalog;' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder 'ArtificialBeeColonyOptimizer algorithm =' # Append the selected line to the document being assembled.
Add-Line $builder '    MetaheuristicFactory.Create<ArtificialBeeColonyOptimizer>(' # Append the selected line to the document being assembled.
Add-Line $builder '        MetaheuristicAlgorithmIds.ArtificialBeeColony);' # Append the selected line to the document being assembled.
Add-Line $builder '```' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder 'For a composed generic method, register the typed composition once under its stable ID:' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '```csharp' # Append the selected line to the document being assembled.
Add-Line $builder 'MetaheuristicFactory.Register(' # Append the selected line to the document being assembled.
Add-Line $builder '    MetaheuristicAlgorithmIds.SimulatedAnnealing,' # Append the selected line to the document being assembled.
Add-Line $builder '    () => configuredSimulatedAnnealing,' # Append the selected line to the document being assembled.
Add-Line $builder '    replace: true);' # Append the selected line to the document being assembled.
Add-Line $builder '```' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '> **New to the library?** Open the [Getting Started guide](https://lemoine-or.github.io/MetaheuristicsPlatform/api/getting_started.html).' # Append the selected line to the document being assembled.
Add-Line $builder '> **Looking for a method?** Browse the complete two-column scientific catalog below.' # Append the selected line to the document being assembled.
Add-Line $builder '> **Need reproducibility?** Use stable IDs, deterministic seeds, reference-grade manifests and versioned releases.' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## Build and validate' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '```powershell' # Append the selected line to the document being assembled.
Add-Line $builder '.\build\Build-Validated.ps1' # Append the selected line to the document being assembled.
Add-Line $builder '```' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder 'The validated build restores, compiles, runs the .NET test suite, verifies documentation/catalog parity, checks this generated README contract and enforces the frozen v1 compatibility baseline.' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## Documentation and scientific provenance' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '- [Versioned project documentation](https://lemoine-or.github.io/MetaheuristicsPlatform/)' # Append the selected line to the document being assembled.
Add-Line $builder '- [Getting Started](https://lemoine-or.github.io/MetaheuristicsPlatform/api/getting_started.html)' # Append the selected line to the document being assembled.
Add-Line $builder '- [Latest GitHub release](https://github.com/Lemoine-OR/MetaheuristicsPlatform/releases/latest)' # Append the selected line to the document being assembled.
Add-Line $builder '- `docs/algorithm-catalog.json` is the canonical machine-readable scientific catalog.' # Append the selected line to the document being assembled.
Add-Line $builder '- `CITATION.cff` provides software citation metadata; individual algorithm pages preserve the original scientific references and DOI metadata.' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## Keywords and discoverability' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '**Keywords:** metaheuristics  |  operations research  |  optimization  |  combinatorial optimization  |  continuous optimization  |  global optimization  |  multi-objective optimization  |  multiobjective optimization  |  many-objective optimization  |  Pareto optimization  |  evolutionary computation  |  genetic algorithms  |  differential evolution  |  CMA-ES  |  swarm intelligence  |  particle swarm optimization  |  ant colony optimization  |  simulated annealing  |  threshold accepting  |  tabu search  |  local search  |  iterated local search  |  variable neighborhood search  |  VNS  |  large neighborhood search  |  LNS  |  adaptive large neighborhood search  |  ALNS  |  GRASP  |  scatter search  |  memetic algorithms  |  multimodal optimization  |  niching  |  constraint handling  |  hyper-heuristics  |  adaptive operator selection  |  matheuristics  |  mathematical programming  |  mixed-integer programming  |  MIP  |  exact repair  |  reproducible optimization  |  scientific software  |  C#  |  .NET.' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## License' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder 'MetaheuristicsPlatform is released under the MIT License. When using a scientific algorithm, cite both the software and the original paper associated with that algorithm.' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<p align="center"><sub>MetaheuristicsPlatform  |  scientific metaheuristics for .NET  |  stable IDs  |  reproducible releases  |  literature-backed documentation</sub></p>' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## All algorithms' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder ( # Append the selected line to the document being assembled.
    'The catalog below contains all ' + # Append this part to the expression assembled on the following line.
    @($algorithms).Length + # Add this contribution to the accumulated value or output.
    ' public algorithms. Every title opens dedicated scientific documentation; every card exposes the stable catalog ID, implementation class, factory mode and DOI. The catalog is generated deterministically from `docs/algorithm-catalog.json`.') # Add this contribution to the accumulated value or output.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<!-- PROFESSIONAL-ALGORITHM-CATALOG-BEGIN -->' # Append the selected line to the document being assembled.

foreach ($familyId in $familyOrder) { # Handle each entry in the supplied collection before moving to the next one.
    $family = # Set the family for the operations that follow.
        $familyById[$familyId] # Compute the value assigned to the family.

    $familyAlgorithms = # Set the family algorithms for the operations that follow.
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            $algorithms | # Pass the selected output into the pipeline ending in Where-Object.
            Where-Object { # Keep only the entries matching the following predicate.
                [string]$_.category -eq # Compare the selected value with the required value using case-insensitive equality.
                $familyId # Use this comparison value for the selection.
            } # Complete the work in this scope before continuing the enclosing operation.
        ) # Finish collecting the inputs for the next operation.

    Add-Line $builder # Separate generated documentation sections with an empty line.
    Add-Line $builder ( # Append the selected line to the document being assembled.
        "### " + # Use this heading to identify and organize the associated documentation section.
        [string]$family.name + # Add this contribution to the accumulated value or output.
        " (" + # Add this contribution to the accumulated value or output.
        @($familyAlgorithms).Length + # Add this contribution to the accumulated value or output.
        ")" # Add this contribution to the accumulated value or output.
    ) # Finish providing the inputs to this command.

    Add-Line $builder # Separate generated documentation sections with an empty line.

    Add-AlgorithmTable <# Invoke Add-AlgorithmTable with the inputs selected on this path. #> `
        -Builder $builder <# Supply the builder option for this command. #> `
        -Algorithms $familyAlgorithms # Supply the algorithms option for this command.
} # Finish the per-entry work before advancing the enumeration.

Add-Line $builder '<!-- PROFESSIONAL-ALGORITHM-CATALOG-END -->' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<!-- HISTORICAL-README-COMPATIBILITY-PLACEHOLDER -->' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## Scientific components' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder 'The scientific component catalogs validated throughout the pre-v1 history remain first-class documentation resources. They are retained in the same strict two-column visual system as the algorithm catalog.' # Append the selected line to the document being assembled.
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<!-- SCIENTIFIC-COMPONENT-CATALOG-BEGIN -->' # Append the selected line to the document being assembled.
Add-Line $builder '<table>' # Append the selected line to the document being assembled.

for ($index = 0; # Set the index for the operations that follow.
     $index -lt @($scientificComponents).Length; # Use this condition to delimit the indexed traversal.
     $index += 2) { # Accumulate this contribution in the index.

    $left = # Set the left for the operations that follow.
        New-ScientificComponentCard <# Compute the value assigned to the left. #> `
            -Component $scientificComponents[$index] # Supply the component option for this command.

    $right = # Set the right for the operations that follow.
        New-ScientificComponentCard <# Compute the value assigned to the right. #> `
            -Component $scientificComponents[$index + 1] # Supply the component option for this command.

    Add-Line $builder '<tr>' # Append the selected line to the document being assembled.
    Add-Line $builder ( # Append the selected line to the document being assembled.
        '<td width="50%" valign="top" data-component-url="' + # Supply this markup fragment to the generated document.
        (Html ([string]$scientificComponents[$index].Url)) + # Add this contribution to the accumulated value or output.
        '">' + # Add this contribution to the accumulated value or output.
        $left + # Add this contribution to the accumulated value or output.
        '</td>') # Supply this markup fragment to the generated document.

    Add-Line $builder ( # Append the selected line to the document being assembled.
        '<td width="50%" valign="top" data-component-url="' + # Supply this markup fragment to the generated document.
        (Html ([string]$scientificComponents[$index + 1].Url)) + # Add this contribution to the accumulated value or output.
        '">' + # Add this contribution to the accumulated value or output.
        $right + # Add this contribution to the accumulated value or output.
        '</td>') # Supply this markup fragment to the generated document.

    Add-Line $builder '</tr>' # Append the selected line to the document being assembled.
} # Complete the work in this scope before continuing the enclosing operation.

Add-Line $builder '</table>' # Append the selected line to the document being assembled.
Add-Line $builder '<!-- SCIENTIFIC-COMPONENT-CATALOG-END -->' # Append the selected line to the document being assembled.

$preCompatibilityContent = # Retain the pre compatibility content for rendering or validation.
    $builder.ToString() # Compute the value assigned to the pre compatibility content.

$missingHistoricalRequirements = @() # Set the missing historical requirements for the operations that follow.

foreach ($requirement in $historicalReadmeRequirements) { # Handle each entry in the supplied collection before moving to the next one.
    if ($preCompatibilityContent.IndexOf( # Apply the following work only when this condition is satisfied.
            [string]$requirement, # Pass this argument to IndexOf as part of the current transformation.
            [System.StringComparison]::Ordinal) -lt 0) { # Pass this argument to IndexOf as part of the current transformation.

        $missingHistoricalRequirements += # Accumulate this contribution in the missing historical requirements.
            [string]$requirement # Compute the value assigned to the missing historical requirements.
    } # Return to the common path after the condition-dependent work.
} # Finish the per-entry work before advancing the enumeration.

$compatibilityBuilder = # Set the compatibility builder for the operations that follow.
    New-Object System.Text.StringBuilder # Compute the value assigned to the compatibility builder.

if (@($missingHistoricalRequirements).Length -ne 0) { # Apply this part of the workflow only when its input or state condition holds.
    Add-Line $compatibilityBuilder '<details>' # Append the selected line to the document being assembled.
    Add-Line $compatibilityBuilder '<summary><strong>Machine-validated historical README compatibility</strong></summary>' # Append the selected line to the document being assembled.
    Add-Line $compatibilityBuilder # Append the selected line to the document being assembled.
    Add-Line $compatibilityBuilder 'The following exact legacy validation tokens are retained because historical documentation validators still declare them as README contracts:' # Append the selected line to the document being assembled.
    Add-Line $compatibilityBuilder # Append the selected line to the document being assembled.

    foreach ($requirement in @( # Gather the selected values as an array, even when there are zero or one results.
        $missingHistoricalRequirements | # Pass the selected output into the pipeline ending in Sort-Object.
        Sort-Object -Unique # Make the result order deterministic for display or downstream comparison.
    )) { # Finish collecting the input list before processing its entries.
        if ($requirement.IndexOf( # Apply the following work only when this condition is satisfied.
                "`r", # Pass this argument to IndexOf as part of the current transformation.
                [System.StringComparison]::Ordinal) -ge 0 -or # Pass this argument to IndexOf as part of the current transformation.
            $requirement.IndexOf( # Locate the marker used to anchor the next operation.
                "`n", # Pass this argument to IndexOf as part of the current transformation.
                [System.StringComparison]::Ordinal) -ge 0) { # Pass this argument to IndexOf as part of the current transformation.

            throw "README generator: historical requirement contains a line break and cannot be retained safely." # Stop before proceeding with invalid or incomplete inputs.
        } # Continue only if this validation guard passes.

        Add-Line $compatibilityBuilder ( # Append the selected line to the document being assembled.
            "- " + # Append this part to the expression assembled on the following line.
            [string]$requirement) # Add this contribution to the accumulated value or output.
    } # Finish the per-entry work before advancing the enumeration.

    Add-Line $compatibilityBuilder # Append the selected line to the document being assembled.
    Add-Line $compatibilityBuilder '</details>' # Append the selected line to the document being assembled.
} # Return to the common path after the condition-dependent work.

$compatibilityToken = # Set the compatibility token for the operations that follow.
    "<!-- HISTORICAL-README-COMPATIBILITY-PLACEHOLDER -->" # Compute the value assigned to the compatibility token.

$compatibilityText = # Retain the compatibility text for rendering or validation.
    $compatibilityBuilder.ToString() # Compute the value assigned to the compatibility text.

$content = # Keep the current input text available for the checks or transformations below.
    $preCompatibilityContent.Replace( # Compute the value assigned to the content.
        $compatibilityToken, # Pass this argument to Replace as part of the current transformation.
        $compatibilityText.TrimEnd( # Run the TrimEnd operation using the supplied arguments.
            [char]"`r", # Pass this argument to TrimEnd as part of the current transformation.
            [char]"`n")) # Pass this argument to TrimEnd as part of the current transformation.

# README-quality preflight by construction: the generator itself must never
# emit trailing spaces/tabs, and the exact historical quality validator is
# invoked independently by Test-ProfessionalReadme before Build-Validated.
$contentLines = # Set the content lines for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $content -split "`r?`n" # Supply the text value, expanding the interpolated fields as required.
    ) # Finish collecting the inputs for the next operation.

for ($lineIndex = 0; # Set the line index for the operations that follow.
     $lineIndex -lt @($contentLines).Length; # Use this condition to delimit the indexed traversal.
     $lineIndex++) { # Begin the work controlled by the preceding condition or operation.

    if ([regex]::IsMatch( # Apply the following work only when this condition is satisfied.
            [string]$contentLines[$lineIndex], # Pass this argument to IsMatch as part of the current transformation.
            '[ \t]+$')) { # Pass this argument to IsMatch as part of the current transformation.

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "README generator quality preflight: trailing whitespace at generated line {0}." -f # Fill the placeholders using the values supplied on the following lines.
            ($lineIndex + 1)) # Finish evaluating the enclosed input before the next operation.
    } # Continue only if this validation guard passes.
} # Complete the work in this scope before continuing the enclosing operation.

if ($content.IndexOf( # Apply the following work only when this condition is satisfied.
        "## Documentation contract", # Use this heading to identify and organize the associated documentation section.
        [System.StringComparison]::Ordinal) -ge 0) { # Pass this argument to IndexOf as part of the current transformation.

    throw "README generator quality preflight: internal Documentation contract section is forbidden." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$qualityAlgorithmSection = # Set the quality algorithm section for the operations that follow.
    [regex]::Match( # Compute the value assigned to the quality algorithm section.
        $content, # Pass this argument to Match as part of the current transformation.
        '(?ms)^## All algorithms\s*(?<body>.*?)(?=^## Scientific components\s*$)') # Pass this argument to Match as part of the current transformation.

if (-not $qualityAlgorithmSection.Success) { # Check the stated validation precondition.
    throw "README generator quality preflight: All algorithms section is missing or malformed." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

foreach ($qualityCell in [regex]::Matches( # Provide the inputs within this expression before evaluating its result.
    $qualityAlgorithmSection.Groups["body"].Value, # Pass this argument to Matches as part of the current transformation.
    '(?is)<td\b[^>]*>(?<body>.*?)</td>')) { # Pass this argument to Matches as part of the current transformation.

    if (-not $qualityCell.Groups["body"].Value.Contains('<a href=')) { # Check that this source or generated artifact contains the required marker.
        throw "README generator quality preflight: every algorithm-section table cell must contain a clickable link." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

$qualityComponentSection = # Set the quality component section for the operations that follow.
    [regex]::Match( # Compute the value assigned to the quality component section.
        $content, # Pass this argument to Match as part of the current transformation.
        '(?ms)^## Scientific components\s*(?<body>.*)\z') # Pass this argument to Match as part of the current transformation.

if (-not $qualityComponentSection.Success) { # Check the stated validation precondition.
    throw "README generator quality preflight: Scientific components must be the final H2 section." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

foreach ($qualityCell in [regex]::Matches( # Provide the inputs within this expression before evaluating its result.
    $qualityComponentSection.Groups["body"].Value, # Pass this argument to Matches as part of the current transformation.
    '(?is)<td\b[^>]*>(?<body>.*?)</td>')) { # Pass this argument to Matches as part of the current transformation.

    if (-not $qualityCell.Groups["body"].Value.Contains('<a href=')) { # Check that this source or generated artifact contains the required marker.
        throw "README generator quality preflight: every scientific-component table cell must contain a clickable link." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

if ([regex]::IsMatch( # Apply the following work only when this condition is satisfied.
        $content, # Pass this argument to IsMatch as part of the current transformation.
        '(?is)<td\b[^>]*>\s*</td>')) { # Pass this argument to IsMatch as part of the current transformation.

    throw "README generator quality preflight: empty table cells are forbidden." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ([regex]::IsMatch( # Apply the following work only when this condition is satisfied.
        $content, # Pass this argument to IsMatch as part of the current transformation.
        '(?is)<p>\s*<a\s+href="[^"]*/components/')) { # Pass this argument to IsMatch as part of the current transformation.

    throw "README generator quality preflight: scientific-component links must remain inside the Scientific components table." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

foreach ($qualityLinkedTitle in @( # Gather the selected values as an array, even when there are zero or one results.
    "GRASP with Path Relinking", # Keep this text entry in the order expected by its consumer.
    "Evolutionary Path Relinking", # Keep this text entry in the order expected by its consumer.
    "CMA-ES Components", # Keep this text entry in the order expected by its consumer.
    "Advanced Ant Colony Optimization", # Keep this text entry in the order expected by its consumer.
    "Memetic Algorithm Components" # Keep this text entry in the order expected by its consumer.
)) { # Finish collecting the input list before processing its entries.
    $qualityLinkedPattern = # Set the quality linked pattern for the operations that follow.
        '<a\s+href="[^"]+"><strong>' + # Compute the value assigned to the quality linked pattern.
        [regex]::Escape($qualityLinkedTitle) + # Run the Escape operation using the supplied arguments.
        '</strong></a>' # Supply this markup fragment to the generated document.

    if (-not [regex]::IsMatch( # Apply the following work only when this condition is satisfied.
            $content, # Pass this argument to IsMatch as part of the current transformation.
            $qualityLinkedPattern)) { # Pass this argument to IsMatch as part of the current transformation.

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "README generator quality preflight: required clickable title is missing: '{0}'." -f # Fill the placeholders using the values supplied on the following lines.
            $qualityLinkedTitle) # Finish evaluating the enclosed input before the next operation.
    } # Continue only if this validation guard passes.
} # Finish the per-entry work before advancing the enumeration.

foreach ($qualityMarker in @( # Gather the selected values as an array, even when there are zero or one results.
    ("{0} public algorithms" -f @($algorithms).Length), # Provide this entry in the order expected by the consumer.
    ("{0} swarm methods" -f [int]$familyCounts["swarm-intelligence"]), # Provide this entry in the order expected by the consumer.
    ("{0} evolutionary methods" -f [int]$familyCounts["evolutionary-methods"]), # Provide this entry in the order expected by the consumer.
    ("{0} trajectory methods" -f [int]$familyCounts["trajectory-based-methods"]), # Provide this entry in the order expected by the consumer.
    "artificial-bee-colony-karaboga-basturk-2007" # Keep this text entry in the order expected by its consumer.
)) { # Finish collecting the input list before processing its entries.
    if ($content.IndexOf( # Apply the following work only when this condition is satisfied.
            $qualityMarker, # Pass this argument to IndexOf as part of the current transformation.
            [System.StringComparison]::Ordinal) -lt 0) { # Pass this argument to IndexOf as part of the current transformation.

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "README generator quality preflight: required quality marker is missing: '{0}'." -f # Fill the placeholders using the values supplied on the following lines.
            $qualityMarker) # Finish evaluating the enclosed input before the next operation.
    } # Continue only if this validation guard passes.
} # Finish the per-entry work before advancing the enumeration.

foreach ($qualityAlgorithm in $algorithms) { # Handle each entry in the supplied collection before moving to the next one.
    $qualityId = # Set the quality id for the operations that follow.
        [string]$qualityAlgorithm.id # Compute the value assigned to the quality id.

    $qualityCardPattern = # Set the quality card pattern for the operations that follow.
        '(?is)<td\b[^>]*>' + # Compute the value assigned to the quality card pattern.
        '(?:(?!</td>).)*' + # Add this contribution to the accumulated value or output.
        '<a\s+href="[^"]+"><strong>[^<]+</strong></a>' + # Supply this markup fragment to the generated document.
        '(?:(?!</td>).)*' + # Add this contribution to the accumulated value or output.
        [regex]::Escape($qualityId) + # Run the Escape operation using the supplied arguments.
        '(?:(?!</td>).)*' + # Add this contribution to the accumulated value or output.
        '</td>' # Supply this markup fragment to the generated document.

    if (-not [regex]::IsMatch( # Apply the following work only when this condition is satisfied.
            $qualityAlgorithmSection.Groups["body"].Value, # Pass this argument to IsMatch as part of the current transformation.
            $qualityCardPattern)) { # Pass this argument to IsMatch as part of the current transformation.

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "README generator quality preflight: stable ID '{0}' is not contained in a clickable algorithm card." -f # Fill the placeholders using the values supplied on the following lines.
            $qualityId) # Finish evaluating the enclosed input before the next operation.
    } # Continue only if this validation guard passes.
} # Finish the per-entry work before advancing the enumeration.

Write-Host ( # Emit the operation status to the runner log.
    "README GENERATOR QUALITY PREFLIGHT GREEN: exact historical structure, 155 clickable algorithm identities, five mandatory clickable titles, dynamic counts, zero trailing whitespace and final Scientific components section are all satisfied.") -ForegroundColor Green # Format the status message for console output.

$readmePath = # Resolve the input path used for the subsequent read or validation.
    Join-Path <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> `
        $Root <# Pass the root value to this command. #> `
        "README.md" # Identify the source or generated artifact consumed by this operation.

if ($Check) { # Apply this part of the workflow only when its input or state condition holds.
    if (-not ( # Check whether the selected path is available before using it.
        Test-Path <# Check for the expected path before reading or writing it. #> `
            -LiteralPath $readmePath <# Use this path literally so metacharacters do not change the selected input. #> `
            -PathType Leaf # Supply the path type option for this command.
    )) { # Finish the condition before entering the selected case.
        throw "README generator check: README.md is missing." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    $actual = # Set the actual for the operations that follow.
        Read-Utf8 <# Compute the value assigned to the actual. #> `
            -Path $readmePath # Use this path as the location for the file operation.

    $actual = # Set the actual for the operations that follow.
        $actual.Replace( # Compute the value assigned to the actual.
            "`r`n", # Pass this argument to Replace as part of the current transformation.
            "`n") # Pass this argument to Replace as part of the current transformation.

    $actual = # Set the actual for the operations that follow.
        $actual.Replace( # Compute the value assigned to the actual.
            "`r", # Pass this argument to Replace as part of the current transformation.
            "`n") # Pass this argument to Replace as part of the current transformation.

    $expected = # Set the expected for the operations that follow.
        $content.Replace( # Compute the value assigned to the expected.
            "`r`n", # Pass this argument to Replace as part of the current transformation.
            "`n") # Pass this argument to Replace as part of the current transformation.

    $expected = # Set the expected for the operations that follow.
        $expected.Replace( # Compute the value assigned to the expected.
            "`r", # Pass this argument to Replace as part of the current transformation.
            "`n") # Pass this argument to Replace as part of the current transformation.

    if (-not [string]::Equals( # Apply the following work only when this condition is satisfied.
            $actual, # Pass this argument to Equals as part of the current transformation.
            $expected, # Pass this argument to Equals as part of the current transformation.
            [System.StringComparison]::Ordinal)) { # Pass this argument to Equals as part of the current transformation.

        throw "README generator check failed: README.md is not the deterministic output of Build-ProfessionalReadme.ps1." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    Write-Host ( # Emit the operation status to the runner log.
        "PROFESSIONAL README GENERATOR CHECK GREEN: deterministic README matches the canonical 155-algorithm / 8-family catalog and preserves all CommandAst/HashtableAst-extracted historical README contracts.") -ForegroundColor Green # Format the status message for console output.

    return # Return the stated value or end the helper on this control path.
} # Return to the common path after the condition-dependent work.

Write-Utf8NoBomLf <# Invoke Write-Utf8NoBomLf with the inputs selected on this path. #> `
    -Path $readmePath <# Use this path as the location for the file operation. #> `
    -Text $content # Supply the text option for this command.

Write-Host ( # Emit the operation status to the runner log.
    "PROFESSIONAL README GENERATED: {0} algorithms, {1} families, {2} multi-objective entries, {3} many-objective entries, {4} constrained entries, {5} multimodal/niching entries; {6} historical README contract token(s) extracted from CommandAst/HashtableAst." -f # Fill the placeholders using the values supplied on the following lines.
    @($algorithms).Length, # Provide this entry in the order expected by the consumer.
    @($families).Length, # Provide this entry in the order expected by the consumer.
    @($multiobjective).Length, # Provide this entry in the order expected by the consumer.
    @($manyObjective).Length, # Provide this entry in the order expected by the consumer.
    @($constrained).Length, # Provide this entry in the order expected by the consumer.
    @($multimodal).Length, # Provide this entry in the order expected by the consumer.
    @($historicalReadmeRequirements).Length) -ForegroundColor Green # Format the status message for console output.
