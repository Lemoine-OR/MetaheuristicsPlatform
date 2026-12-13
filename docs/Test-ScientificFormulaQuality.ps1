[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.
    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Scientific formula quality: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

function Assert-BalancedBraces( # Declare the inputs for the Assert-BalancedBraces helper.
    [string]$Id, # Provide this entry in the order expected by the consumer.
    [string]$Field, # Provide this entry in the order expected by the consumer.
    [string]$Formula) { # Begin the work controlled by the preceding condition or operation.

    $depth = 0 # Set the depth for the operations that follow.

    foreach ($character in $Formula.ToCharArray()) { # Handle each entry in the supplied collection before moving to the next one.
        if ($character -eq '{') { # Apply this part of the workflow only when its input or state condition holds.
            $depth++ # Record one more occurrence in the running count.
        } # Return to the common path after the condition-dependent work.
        elseif ($character -eq '}') { # Apply this part of the workflow only when its input or state condition holds.
            $depth-- # Reduce the tracked depth when leaving the current nested scope.
            if ($depth -lt 0) { # Check the stated validation precondition.
                throw "Scientific formula quality: '$Id/$Field' has an unmatched closing brace." # Stop before proceeding with invalid or incomplete inputs.
            } # Continue only if this validation guard passes.
        } # Return to the common path after the condition-dependent work.
    } # Finish the per-entry work before advancing the enumeration.

    if ($depth -ne 0) { # Check the stated validation precondition.
        throw "Scientific formula quality: '$Id/$Field' has unbalanced braces." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.
} # Return control to the caller after Assert-BalancedBraces completes.

function Assert-TeXContent( # Declare the inputs for the Assert-TeXContent helper.
    [string]$Id, # Provide this entry in the order expected by the consumer.
    [string]$Field, # Provide this entry in the order expected by the consumer.
    [string]$Formula) { # Begin the work controlled by the preceding condition or operation.

    if ([string]::IsNullOrWhiteSpace($Formula)) { # Check the stated validation precondition.
        throw "Scientific formula quality: '$Id' has empty '$Field' mathematics." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    if ($Formula.Contains('\[') -or # Check the presence of the expected marker in the selected input.
        $Formula.Contains('\]') -or # Look for the expected text or key in the selected input.
        $Formula.Contains('\f[') -or # Look for the expected text or key in the selected input.
        $Formula.Contains('\f]') -or # Look for the expected text or key in the selected input.
        $Formula.Contains('$$')) { # Look for the expected text or key in the selected input.
        throw "Scientific formula quality: '$Id/$Field' must contain TeX content only, without outer delimiters." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    Assert-BalancedBraces -Id $Id -Field $Field -Formula $Formula # Invoke Assert-BalancedBraces with the inputs selected on this path.

    foreach ($rule in @( # Gather the selected values as an array, even when there are zero or one results.
        '(?i)\bmin\s+f\s*\(', # Keep this text entry in the order expected by its consumer.
        '(?i)(?<!\\)\bx\s+in\s+x\b', # Keep this text entry in the order expected by its consumer.
        '(?i)\bShake\b', # Keep this text entry in the order expected by its consumer.
        '(?i)\bcompute\b', # Keep this text entry in the order expected by its consumer.
        '(?i)\baccept\s+strict\b', # Keep this text entry in the order expected by its consumer.
        '(?i)\breset\s+k\b', # Keep this text entry in the order expected by its consumer.
        '(?i)\botherwise\s+increment\b', # Keep this text entry in the order expected by its consumer.
        '(?i)\bargbest\b', # Keep this text entry in the order expected by its consumer.
        '(?i)\brequire\b', # Keep this text entry in the order expected by its consumer.
        '(?i)(?<!\\)\bsum_j\b', # Keep this text entry in the order expected by its consumer.
        '(?i)(?<!\\)\bc_min\b', # Keep this text entry in the order expected by its consumer.
        '(?i)(?<!\\)\bc_max\b', # Keep this text entry in the order expected by its consumer.
        '(?i)(?<!\\)\balpha\b', # Keep this text entry in the order expected by its consumer.
        '(?i)(?<!\\)\bbeta\b', # Keep this text entry in the order expected by its consumer.
        '(?i)(?<!\\)\blambda\b', # Keep this text entry in the order expected by its consumer.
        '(?i)(?<!\\)\brho\b', # Keep this text entry in the order expected by its consumer.
        '(?i)(?<!\\)\bln\s*\(', # Keep this text entry in the order expected by its consumer.
        '(?i)(?<!\\)\bexp\s*\(' # Keep this text entry in the order expected by its consumer.
    )) { # Finish collecting the input list before processing its entries.
        if ([regex]::IsMatch($Formula, $rule)) { # Check the stated validation precondition.
            throw "Scientific formula quality: '$Id/$Field' contains pseudo-mathematics: $Formula" # Stop before proceeding with invalid or incomplete inputs.
        } # Continue only if this validation guard passes.
    } # Finish the per-entry work before advancing the enumeration.
} # Return control to the caller after Assert-TeXContent completes.

function Get-MarkdownApiExample([string]$RelativePage) { # Keep the work and temporary values for Get-MarkdownApiExample local to this helper.
    $text = Read-Utf8 $RelativePage # Retain the text for rendering or validation.

    $section = [regex]::Match( # Set the section for the operations that follow.
        $text, # Pass this argument to Match as part of the current transformation.
        '(?ms)^##[ \t]+API example[ \t]*\r?\n(?<body>.*?)(?=^##[ \t]+|\z)') # Pass this argument to Match as part of the current transformation.

    if (-not $section.Success) { # Check the stated validation precondition.
        throw "Scientific formula quality: '$RelativePage' has no API example section." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    $code = [regex]::Match( # Set the code for the operations that follow.
        $section.Groups["body"].Value, # Pass this argument to Match as part of the current transformation.
        '(?ms)```(?:csharp)?[ \t]*\r?\n(?<code>.*?)\r?\n```[ \t]*$') # Pass this argument to Match as part of the current transformation.

    if (-not $code.Success) { # Check the stated validation precondition.
        throw "Scientific formula quality: '$RelativePage' has no fenced C# API example." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    return $code.Groups["code"].Value.Trim() # Return the stated value or end the helper on this control path.
} # Return control to the caller after Get-MarkdownApiExample completes.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\algorithm-catalog.json") | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$algorithms = @($catalog.algorithms) # Set the algorithms for the operations that follow.

if ($algorithms.Count -lt 44) { # Check the number of matching entries before using the result.
    throw "Scientific formula quality: expected at least 44 public algorithms." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

foreach ($algorithm in $algorithms) { # Process the current algorithm descriptor before advancing the input collection.
    Assert-TeXContent <# Invoke Assert-TeXContent with the inputs selected on this path. #> `
        -Id ([string]$algorithm.id) <# Supply the id option for this command. #> `
        -Field "problem" <# Supply the field option for this command. #> `
        -Formula ([string]$algorithm.problem) # Supply the formula option for this command.

    Assert-TeXContent <# Invoke Assert-TeXContent with the inputs selected on this path. #> `
        -Id ([string]$algorithm.id) <# Supply the id option for this command. #> `
        -Field "update" <# Supply the field option for this command. #> `
        -Formula ([string]$algorithm.update) # Supply the formula option for this command.

    if (-not ([string]$algorithm.update).Contains('\begin{aligned}')) { # Check that this source or generated artifact contains the required marker.
        throw "Scientific formula quality: '$($algorithm.id)' update mathematics must use an aligned display layout." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    $apiExample = Get-MarkdownApiExample ([string]$algorithm.page) # Set the api example for the operations that follow.

    if ($apiExample.Contains('MetaheuristicFactory.Create<...>')) { # Check that this source or generated artifact contains the required marker.
        throw "Scientific formula quality: '$($algorithm.id)' canonical API example still contains the generic placeholder." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Complete the work for the current algorithm descriptor before moving to the next item.

$componentMathCount = 0 # Record the component math count for later validation or reporting.
$componentProseCount = 0 # Record the component prose count for later validation or reporting.

foreach ($catalogRelative in @( # Gather the selected values as an array, even when there are zero or one results.
    "docs\sa-cooling-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\threshold-accepting-schedule-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\acceptance-based-trajectory-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\ts-memory-control-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\advanced-iterated-greedy-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\advanced-scatter-search-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\advanced-genetic-algorithm-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\memetic-algorithm-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\advanced-ant-colony-optimization-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\cma-es-component-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\large-neighborhood-search-component-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\adaptive-large-neighborhood-search-component-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\advanced-adaptive-large-neighborhood-search-catalog.json" # Identify the source or generated artifact consumed by this operation.
)) { # Finish collecting the input list before processing its entries.
    $componentCatalog = # Set the component catalog for the operations that follow.
        (Read-Utf8 $catalogRelative) | # Compute the value assigned to the component catalog.
        ConvertFrom-Json # Decode the serialized input into objects for field-based access.

    foreach ($entry in @($componentCatalog.entries)) { # Process the current catalog entry before advancing the input collection.
        $modeProperty = # Set the mode property for the operations that follow.
            $entry.PSObject.Properties["formulaMode"] # Compute the value assigned to the mode property.

        if ($null -eq $modeProperty) { # Check the stated validation precondition.
            throw "Scientific formula quality: '$($entry.id)' is missing formulaMode." # Stop before proceeding with invalid or incomplete inputs.
        } # Continue only if this validation guard passes.

        $mode = [string]$modeProperty.Value # Set the mode for the operations that follow.
        $formula = [string]$entry.formula # Set the formula for the operations that follow.

        switch ($mode) { # Begin the work controlled by the preceding condition or operation.
            "math" { # Select the commands for this explicit case.
                Assert-TeXContent <# Invoke Assert-TeXContent with the inputs selected on this path. #> `
                    -Id ([string]$entry.id) <# Supply the id option for this command. #> `
                    -Field "formula" <# Supply the field option for this command. #> `
                    -Formula $formula # Supply the formula option for this command.
                $componentMathCount++ # Record one more occurrence in the running count.
            } # Finish producing the outcome of this selected case.

            "prose" { # Select the commands for this explicit case.
                if ([string]::IsNullOrWhiteSpace($formula)) { # Check the stated validation precondition.
                    throw "Scientific formula quality: '$($entry.id)' has empty prose model description." # Stop before proceeding with invalid or incomplete inputs.
                } # Continue only if this validation guard passes.

                if ($formula.Contains('\begin') -or # Check the presence of the expected marker in the selected input.
                    $formula.Contains('\frac') -or # Look for the expected text or key in the selected input.
                    $formula.Contains('\sum')) { # Look for the expected text or key in the selected input.
                    throw "Scientific formula quality: '$($entry.id)' is marked prose but still contains TeX mathematics." # Report the missing marker so the affected input can be identified.
                } # Continue only after the expected content has been found.

                $componentProseCount++ # Record one more occurrence in the running count.
            } # Finish producing the outcome of this selected case.

            default { # Begin the work controlled by the preceding condition or operation.
                throw "Scientific formula quality: '$($entry.id)' has unsupported formulaMode '$mode'." # Supply the text value, expanding the interpolated fields as required.
            } # Finish producing the outcome of this selected case.
        } # Complete the work in this scope before continuing the enclosing operation.
    } # Complete the work for the current catalog entry before moving to the next item.
} # Finish the per-entry work before advancing the enumeration.

$pathRelinkingCatalog = # Set the path relinking catalog for the operations that follow.
    (Read-Utf8 "docs\path-relinking-strategy-catalog.json") | # Compute the value assigned to the path relinking catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$pathRelinkingEntries = # Collect the path relinking entries for the next processing step.
    @($pathRelinkingCatalog.implemented) + # Compute the value assigned to the path relinking entries.
    @($pathRelinkingCatalog.reviewedDeferred) # Add this contribution to the accumulated value or output.

foreach ($entry in $pathRelinkingEntries) { # Process the current catalog entry before advancing the input collection.
    $mode = [string]$entry.formulaMode # Set the mode for the operations that follow.
    $formula = [string]$entry.formula # Set the formula for the operations that follow.

    switch ($mode) { # Begin the work controlled by the preceding condition or operation.
        "math" { # Select the commands for this explicit case.
            Assert-TeXContent <# Invoke Assert-TeXContent with the inputs selected on this path. #> `
                -Id ([string]$entry.id) <# Supply the id option for this command. #> `
                -Field "formula" <# Supply the field option for this command. #> `
                -Formula $formula # Supply the formula option for this command.
            $componentMathCount++ # Record one more occurrence in the running count.
        } # Finish producing the outcome of this selected case.

        "prose" { # Select the commands for this explicit case.
            if ([string]::IsNullOrWhiteSpace($formula)) { # Check the stated validation precondition.
                throw "Scientific formula quality: '$($entry.id)' has empty prose model description." # Stop before proceeding with invalid or incomplete inputs.
            } # Continue only if this validation guard passes.

            if ($formula.Contains('\begin') -or # Check the presence of the expected marker in the selected input.
                $formula.Contains('\frac') -or # Look for the expected text or key in the selected input.
                $formula.Contains('\sum')) { # Look for the expected text or key in the selected input.
                throw "Scientific formula quality: '$($entry.id)' is marked prose but still contains TeX mathematics." # Report the missing marker so the affected input can be identified.
            } # Continue only after the expected content has been found.

            $componentProseCount++ # Record one more occurrence in the running count.
        } # Finish producing the outcome of this selected case.

        default { # Begin the work controlled by the preceding condition or operation.
            throw "Scientific formula quality: '$($entry.id)' has unsupported formulaMode '$mode'." # Supply the text value, expanding the interpolated fields as required.
        } # Finish producing the outcome of this selected case.
    } # Complete the work in this scope before continuing the enclosing operation.
} # Complete the work for the current catalog entry before moving to the next item.
$builder = Read-Utf8 "docs\build-documentation.ps1" # Set the builder for the operations that follow.

foreach ($marker in @( # Check the required documentation markers one at a time.
    'Get-MarkdownApiExample', # Keep this text entry in the order expected by its consumer.
    'Get-DoxygenPageFile', # Keep this text entry in the order expected by its consumer.
    'Html ([string]$algorithm.problem)', # Keep this text entry in the order expected by its consumer.
    'Html ([string]$algorithm.update)', # Keep this text entry in the order expected by its consumer.
    '$apiExampleHtml', # Keep this text entry in the order expected by its consumer.
    'science-link', # Keep this text entry in the order expected by its consumer.
    'mathjax@3.2.2/es5/tex-chtml.js' # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $builder.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Scientific formula quality: documentation builder is missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$implementationCount = # Keep the count for the later report or validation condition.
    [regex]::Matches( # Compute the value assigned to the implementation count.
        $builder, # Pass this argument to Matches as part of the current transformation.
        '\$algorithm\.implementation').Count # Pass this argument to Matches as part of the current transformation.

if ($implementationCount -ne 1) { # Check the stated validation precondition.
    throw "Scientific formula quality: portal builder must render the catalog implementation summary exactly once; found $implementationCount occurrences." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

foreach ($specialBuilder in @( # Gather the selected values as an array, even when there are zero or one results.
    "docs\Build-SimulatedAnnealingCoolingDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-ThresholdAcceptingScheduleDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-AcceptanceBasedTrajectoryDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-TabuSearchAdvancedDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-PathRelinkingStrategyDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-AdvancedIteratedGreedyDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-AdvancedScatterSearchDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-AdvancedGeneticAlgorithmDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-MemeticAlgorithmDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-AdvancedAntColonyDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-CmaEsDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-AdaptiveLargeNeighborhoodSearchDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-AdvancedAdaptiveLargeNeighborhoodSearchDocumentation.ps1" # Identify the source or generated artifact consumed by this operation.
)) { # Finish collecting the input list before processing its entries.
    $specialSource = Read-Utf8 $specialBuilder # Set the special source for the operations that follow.

    foreach ($marker in @( # Check the required documentation markers one at a time.
        'formulaMode', # Keep this text entry in the order expected by its consumer.
        'formula-note', # Keep this text entry in the order expected by its consumer.
        'mathjax@3.2.2/es5/tex-chtml.js' # Keep this text entry in the order expected by its consumer.
    )) { # Finish establishing the input list before visiting its entries.
        if (-not $specialSource.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
            throw "Scientific formula quality: '$specialBuilder' is missing '$marker'." # Report the missing marker so the affected input can be identified.
        } # Continue only after the expected content has been found.
    } # Finish checking this marker before advancing the required list.
} # Finish the per-entry work before advancing the enumeration.

$doxyfile = Read-Utf8 "docs\Doxyfile" # Set the doxyfile for the operations that follow.

foreach ($marker in @( # Check the required documentation markers one at a time.
    'MATHJAX_VERSION        = MathJax_3', # Keep this text entry in the order expected by its consumer.
    'MATHJAX_FORMAT         = chtml', # Keep this text entry in the order expected by its consumer.
    'MATHJAX_RELPATH        = https://cdn.jsdelivr.net/npm/mathjax@3.2.2' # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $doxyfile.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Scientific formula quality: Doxyfile is missing pinned MathJax marker '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

Write-Host ( # Emit the operation status to the runner log.
    "Scientific formula quality validation passed: {0} algorithms, {1} aligned update blocks, {2} component math models, {3} prose-only composite models." -f # Fill the placeholders using the values supplied on the following lines.
    $algorithms.Count, # Provide this entry in the order expected by the consumer.
    $algorithms.Count, # Provide this entry in the order expected by the consumer.
    $componentMathCount, # Provide this entry in the order expected by the consumer.
    $componentProseCount # Supply the componentProseCount value to the operation started above.
) -ForegroundColor Green # Format the status message for console output.
