[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot), # Default source lookup to the repository containing the script.
    [string]$Site = (Join-Path (Split-Path -Parent $PSScriptRoot) "Documentation\site") # Default generated site output to the repository's documentation directory.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8Path([string]$Path) { # Keep the work and temporary values for Read-Utf8Path local to this helper.
    if (-not (Test-Path -LiteralPath $Path)) { # Check that the required path exists before accessing it.
        throw "Rendered portal quality: missing '$Path'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $Path, # Pass this argument to ReadAllText as part of the current transformation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return control to the caller after Read-Utf8Path completes.

function Get-MarkdownApiExample([string]$RelativePage) { # Keep the work and temporary values for Get-MarkdownApiExample local to this helper.
    $path = Join-Path $Root $RelativePage # Resolve the path for the file operation that follows.
    $text = Read-Utf8Path $path # Retain the text for rendering or validation.

    $section = [regex]::Match( # Set the section for the operations that follow.
        $text, # Pass this argument to Match as part of the current transformation.
        '(?ms)^##[ \t]+API example[ \t]*\r?\n(?<body>.*?)(?=^##[ \t]+|\z)') # Pass this argument to Match as part of the current transformation.

    if (-not $section.Success) { # Check the stated validation precondition.
        throw "Rendered portal quality: '$RelativePage' has no API example section." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    $code = [regex]::Match( # Set the code for the operations that follow.
        $section.Groups["body"].Value, # Pass this argument to Match as part of the current transformation.
        '(?ms)```(?:csharp)?[ \t]*\r?\n(?<code>.*?)\r?\n```[ \t]*$') # Pass this argument to Match as part of the current transformation.

    if (-not $code.Success) { # Check the stated validation precondition.
        throw "Rendered portal quality: '$RelativePage' has no fenced C# API example." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    return $code.Groups["code"].Value.Trim() # Return the stated value or end the helper on this control path.
} # Return control to the caller after Get-MarkdownApiExample completes.

function Get-DoxygenPageFile([string]$RelativePage) { # Keep the work and temporary values for Get-DoxygenPageFile local to this helper.
    $path = Join-Path $Root $RelativePage # Resolve the path for the file operation that follows.
    $text = Read-Utf8Path $path # Retain the text for rendering or validation.

    $explicit = # Set the explicit for the operations that follow.
        [regex]::Match( # Compute the value assigned to the explicit.
            $text, # Pass this argument to Match as part of the current transformation.
            '(?m)^[ \t]*@page[ \t]+(?<id>[A-Za-z0-9_]+)\b') # Pass this argument to Match as part of the current transformation.

    if ($explicit.Success) { # Apply this part of the workflow only when its input or state condition holds.
        return $explicit.Groups["id"].Value + ".html" # Return the stated value or end the helper on this control path.
    } # Return to the common path after the condition-dependent work.

    $relative = # Set the relative for the operations that follow.
        $RelativePage.Replace('\','/') # Compute the value assigned to the relative.

    if ($relative.StartsWith('docs/', [System.StringComparison]::OrdinalIgnoreCase)) { # Apply this part of the workflow only when its input or state condition holds.
        $relative = $relative.Substring(5) # Set the relative for the operations that follow.
    } # Return to the common path after the condition-dependent work.

    if ($relative.EndsWith('.md', [System.StringComparison]::OrdinalIgnoreCase)) { # Apply this part of the workflow only when its input or state condition holds.
        $relative = $relative.Substring(0, $relative.Length - 3) # Set the relative for the operations that follow.
    } # Return to the common path after the condition-dependent work.

    return 'md_' + $relative.Replace('/', '_2') + '.html' # Return the stated value or end the helper on this control path.
} # Return control to the caller after Get-DoxygenPageFile completes.

$catalogPath = Join-Path $Root "docs\algorithm-catalog.json" # Read catalog metadata from the checked-out repository.
$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8Path $catalogPath) | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$checkedFormulaBlocks = 0 # Set the checked formula blocks for the operations that follow.
$checkedApiExamples = 0 # Set the checked api examples for the operations that follow.
$checkedScienceLinks = 0 # Set the checked science links for the operations that follow.

foreach ($algorithm in @($catalog.algorithms)) { # Process the current algorithm descriptor before advancing the input collection.
    $pagePath = # Resolve the documentation page in the configured checkout.
        Join-Path $Site ("algorithms\" + [string]$algorithm.id + ".html") # Resolve the child location relative to the selected base path.

    $html = Read-Utf8Path $pagePath # Retain the html for rendering or validation.

    if (-not $html.Contains('mathjax@3.2.2/es5/tex-chtml.js')) { # Check that this source or generated artifact contains the required marker.
        throw "Rendered portal quality: '$($algorithm.id)' is not using pinned MathJax 3.2.2." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    $expectedProblem = # Set the expected problem for the operations that follow.
        '<div class="math">\[' + # Compute the value assigned to the expected problem.
        [System.Net.WebUtility]::HtmlEncode([string]$algorithm.problem) + # Run the HtmlEncode operation using the supplied arguments.
        '\]</div>' # Add this contribution to the accumulated value or output.

    $expectedUpdate = # Set the expected update for the operations that follow.
        '<div class="math">\[' + # Compute the value assigned to the expected update.
        [System.Net.WebUtility]::HtmlEncode([string]$algorithm.update) + # Run the HtmlEncode operation using the supplied arguments.
        '\]</div>' # Add this contribution to the accumulated value or output.

    if (-not $html.Contains($expectedProblem)) { # Check that this source or generated artifact contains the required marker.
        throw "Rendered portal quality: '$($algorithm.id)' problem formula does not match the catalog." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    if (-not $html.Contains($expectedUpdate)) { # Check that this source or generated artifact contains the required marker.
        throw "Rendered portal quality: '$($algorithm.id)' update formula does not match the catalog." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    $blocks = # Set the blocks for the operations that follow.
        [regex]::Matches( # Compute the value assigned to the blocks.
            $html, # Pass this argument to Matches as part of the current transformation.
            '(?s)<div class="math">(?<math>.*?)</div>') # Pass this argument to Matches as part of the current transformation.

    if ($blocks.Count -ne 2) { # Check the number of matching entries before using the result.
        throw "Rendered portal quality: '$($algorithm.id)' must contain exactly two primary math blocks." # Fail when the result count does not meet the contract.
    } # Continue only with the expected number of matches.

    foreach ($block in $blocks) { # Handle each entry in the supplied collection before moving to the next one.
        $inner = $block.Groups["math"].Value # Set the inner for the operations that follow.

        if ($inner -match '<(?!/?(?:span|mjx))') { # Check the stated validation precondition.
            throw "Rendered portal quality: '$($algorithm.id)' contains raw HTML markup inside a math block." # Stop before proceeding with invalid or incomplete inputs.
        } # Continue only if this validation guard passes.

        $checkedFormulaBlocks++ # Record one more occurrence in the running count.
    } # Finish the per-entry work before advancing the enumeration.

    if ($html.Contains('MetaheuristicFactory.Create&lt;...&gt;')) { # Check that this source or generated artifact contains the required marker.
        throw "Rendered portal quality: '$($algorithm.id)' still exposes the invalid generic API placeholder." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    $canonicalApi = # Set the canonical api for the operations that follow.
        Get-MarkdownApiExample ([string]$algorithm.page) # Compute the value assigned to the canonical api.

    $encodedApi = # Set the encoded api for the operations that follow.
        [System.Net.WebUtility]::HtmlEncode($canonicalApi) # Compute the value assigned to the encoded api.

    $normalizedHtml = $html.Replace("`r`n", "`n") # Retain the normalized html for rendering or validation.
    $normalizedApi = $encodedApi.Replace("`r`n", "`n") # Set the normalized api for the operations that follow.

    if (-not $normalizedHtml.Contains("<pre><code>$normalizedApi</code></pre>")) { # Check that this source or generated artifact contains the required marker.
        throw "Rendered portal quality: '$($algorithm.id)' portal API example is not synchronized with its canonical Markdown page." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    $checkedApiExamples++ # Record one more occurrence in the running count.

    $doxygenFile = # Set the doxygen file for the operations that follow.
        Get-DoxygenPageFile ([string]$algorithm.page) # Compute the value assigned to the doxygen file.

    $expectedHref = # Set the expected href for the operations that follow.
        '../api/' + $doxygenFile # Compute the value assigned to the expected href.

    if (-not $html.Contains('class="science-link"') -or # Check the presence of the expected marker in the selected input.
        -not $html.Contains('href="' + $expectedHref + '"')) { # Allow this alternative to satisfy the check.
        throw "Rendered portal quality: '$($algorithm.id)' is missing its canonical scientific-documentation link." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    $target = # Set the target for the operations that follow.
        Join-Path $Site ("api\" + $doxygenFile) # Resolve the child location relative to the selected base path.

    if (-not (Test-Path -LiteralPath $target)) { # Check that the required path exists before accessing it.
        throw "Rendered portal quality: canonical Doxygen target is missing for '$($algorithm.id)': '$doxygenFile'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    $checkedScienceLinks++ # Record one more occurrence in the running count.
} # Complete the work for the current algorithm descriptor before moving to the next item.

$componentChecks = @( # Set the component checks for the operations that follow.
    @{ # Collect the named fields for the record or options supplied below.
        catalog = "docs\sa-cooling-catalog.json" # Supply the catalog field for the record or options passed downstream.
        page = "components\simulated-annealing-cooling-schedules.html" # Supply the page field for the record or options passed downstream.
    }, # Provide this entry in the order expected by the consumer.
    @{ # Collect the named fields for the record or options supplied below.
        catalog = "docs\threshold-accepting-schedule-catalog.json" # Supply the catalog field for the record or options passed downstream.
        page = "components\threshold-accepting-schedules.html" # Supply the page field for the record or options passed downstream.
    },    @{ # Collect the named fields for the record or options supplied below.
        catalog = "docs\acceptance-based-trajectory-catalog.json" # Supply the catalog field for the record or options passed downstream.
        page = "components\acceptance-based-trajectory-methods.html" # Supply the page field for the record or options passed downstream.
    },    @{ # Collect the named fields for the record or options supplied below.
        catalog = "docs\ts-memory-control-catalog.json" # Supply the catalog field for the record or options passed downstream.
        page = "components\tabu-search-memory-control-strategies.html" # Supply the page field for the record or options passed downstream.
    }, # Provide this entry in the order expected by the consumer.
    @{ # Collect the named fields for the record or options supplied below.
        catalog = "docs\advanced-iterated-greedy-catalog.json" # Supply the catalog field for the record or options passed downstream.
        page = "components\advanced-iterated-greedy-strategies.html" # Supply the page field for the record or options passed downstream.
    }, # Provide this entry in the order expected by the consumer.
    @{ # Collect the named fields for the record or options supplied below.
        catalog = "docs\advanced-scatter-search-catalog.json" # Supply the catalog field for the record or options passed downstream.
        page = "components\advanced-scatter-search-strategies.html" # Supply the page field for the record or options passed downstream.
    }, # Provide this entry in the order expected by the consumer.
    @{ # Collect the named fields for the record or options supplied below.
        catalog = "docs\advanced-genetic-algorithm-catalog.json" # Supply the catalog field for the record or options passed downstream.
        page = "components\advanced-genetic-algorithm-operators.html" # Supply the page field for the record or options passed downstream.
    }, # Provide this entry in the order expected by the consumer.
    @{ # Collect the named fields for the record or options supplied below.
        catalog = "docs\memetic-algorithm-catalog.json" # Supply the catalog field for the record or options passed downstream.
        page = "components\memetic-algorithm-components.html" # Supply the page field for the record or options passed downstream.
    }, # Provide this entry in the order expected by the consumer.
    @{ # Collect the named fields for the record or options supplied below.
        catalog = "docs\advanced-ant-colony-optimization-catalog.json" # Supply the catalog field for the record or options passed downstream.
        page = "components\advanced-ant-colony-optimization.html" # Supply the page field for the record or options passed downstream.
    }, # Provide this entry in the order expected by the consumer.
    @{ # Collect the named fields for the record or options supplied below.
        catalog = "docs\cma-es-component-catalog.json" # Supply the catalog field for the record or options passed downstream.
        page = "components\cma-es-components.html" # Supply the page field for the record or options passed downstream.
    } # Finish the mapping of field names to values before publishing this record or option set.
) # Finish collecting the inputs for the next operation.

$componentMathBlocks = 0 # Set the component math blocks for the operations that follow.
$componentProseModels = 0 # Set the component prose models for the operations that follow.

foreach ($check in $componentChecks) { # Handle each entry in the supplied collection before moving to the next one.
    $componentCatalog = # Set the component catalog for the operations that follow.
        (Read-Utf8Path (Join-Path $Root $check.catalog)) | # Compute the value assigned to the component catalog.
        ConvertFrom-Json # Decode the serialized input into objects for field-based access.

    $componentHtml = # Retain the component html for rendering or validation.
        Read-Utf8Path (Join-Path $Site $check.page) # Compute the value assigned to the component html.

    if (-not $componentHtml.Contains('mathjax@3.2.2/es5/tex-chtml.js')) { # Check that this source or generated artifact contains the required marker.
        throw "Rendered portal quality: '$($check.page)' is not using pinned MathJax 3.2.2." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    foreach ($entry in @($componentCatalog.entries)) { # Process the current catalog entry before advancing the input collection.
        $encoded = # Set the encoded for the operations that follow.
            [System.Net.WebUtility]::HtmlEncode([string]$entry.formula) # Compute the value assigned to the encoded.

        switch ([string]$entry.formulaMode) { # Begin the work controlled by the preceding condition or operation.
            "math" { # Select the commands for this explicit case.
                $expected = # Set the expected for the operations that follow.
                    '<div class="math">\[' + # Compute the value assigned to the expected.
                    $encoded + # Add this contribution to the accumulated value or output.
                    '\]</div>' # Add this contribution to the accumulated value or output.

                if (-not $componentHtml.Contains($expected)) { # Check that this source or generated artifact contains the required marker.
                    throw "Rendered portal quality: component '$($entry.id)' math formula is not rendered as display mathematics." # Report the missing marker so the affected input can be identified.
                } # Continue only after the expected content has been found.

                $componentMathBlocks++ # Record one more occurrence in the running count.
            } # Finish producing the outcome of this selected case.

            "prose" { # Select the commands for this explicit case.
                if (-not $componentHtml.Contains('<div class="formula-note">') -or # Check the presence of the expected marker in the selected input.
                    -not $componentHtml.Contains($encoded)) { # Allow this alternative to satisfy the check.
                    throw "Rendered portal quality: component '$($entry.id)' prose model is missing." # Report the missing marker so the affected input can be identified.
                } # Continue only after the expected content has been found.

                $mathWrapped = # Set the math wrapped for the operations that follow.
                    '<div class="math">\[' + # Compute the value assigned to the math wrapped.
                    $encoded + # Add this contribution to the accumulated value or output.
                    '\]</div>' # Add this contribution to the accumulated value or output.

                if ($componentHtml.Contains($mathWrapped)) { # Check that this source or generated artifact contains the required marker.
                    throw "Rendered portal quality: prose component '$($entry.id)' is incorrectly wrapped in MathJax." # Report the missing marker so the affected input can be identified.
                } # Continue only after the expected content has been found.

                $componentProseModels++ # Record one more occurrence in the running count.
            } # Finish producing the outcome of this selected case.

            default { # Begin the work controlled by the preceding condition or operation.
                throw "Rendered portal quality: unsupported formulaMode '$($entry.formulaMode)' for '$($entry.id)'." # Supply the text value, expanding the interpolated fields as required.
            } # Finish producing the outcome of this selected case.
        } # Complete the work in this scope before continuing the enclosing operation.
    } # Complete the work for the current catalog entry before moving to the next item.
} # Finish the per-entry work before advancing the enumeration.

$thresholdAcceptingPortal = # Set the threshold accepting portal for the operations that follow.
    Read-Utf8Path (Join-Path $Site "algorithms\threshold-accepting-dueck-scheuer-1990.html") # Compute the value assigned to the threshold accepting portal.

if (-not $thresholdAcceptingPortal.Contains( # Check the presence of the expected marker in the selected input.
    '../components/threshold-accepting-schedules.html')) { # Identify the source or generated artifact consumed by this operation.
    throw "Rendered portal quality: Threshold Accepting portal page is missing the schedule-catalog link." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$thresholdAcceptingDoxygen = # Set the threshold accepting doxygen for the operations that follow.
    Join-Path $Site "api\threshold_accepting_schedules.html" # Resolve the child location relative to the selected base path.

if (-not (Test-Path -LiteralPath $thresholdAcceptingDoxygen)) { # Check that the required path exists before accessing it.
    throw "Rendered portal quality: canonical Threshold Accepting schedule Doxygen page is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.
foreach ($dueckAlgorithm in @( # Gather the selected values as an array, even when there are zero or one results.
    "great-deluge-dueck-1993", # Keep this text entry in the order expected by its consumer.
    "record-to-record-travel-dueck-1993", # Keep this text entry in the order expected by its consumer.
    "late-acceptance-hill-climbing-burke-bykov-2017", # Keep this text entry in the order expected by its consumer.
    "demon-based-acceptance-talbi-2009" # Keep this text entry in the order expected by its consumer.
)) { # Finish collecting the input list before processing its entries.
    $dueckPortal = # Set the dueck portal for the operations that follow.
        Read-Utf8Path (Join-Path $Site ("algorithms\" + $dueckAlgorithm + ".html")) # Compute the value assigned to the dueck portal.

    if (-not $dueckPortal.Contains( # Check the presence of the expected marker in the selected input.
        '../components/acceptance-based-trajectory-methods.html')) { # Identify the source or generated artifact consumed by this operation.
        throw "Rendered portal quality: '$dueckAlgorithm' is missing its acceptance-family link." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

$acceptanceDoxygen = # Set the acceptance doxygen for the operations that follow.
    Join-Path $Site "api\acceptance_based_trajectory_methods.html" # Resolve the child location relative to the selected base path.

if (-not (Test-Path -LiteralPath $acceptanceDoxygen)) { # Check that the required path exists before accessing it.
    throw "Rendered portal quality: canonical acceptance-based trajectory Doxygen page is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.
$pathRelinkingCatalog = # Set the path relinking catalog for the operations that follow.
    (Read-Utf8Path (Join-Path $Root "docs\path-relinking-strategy-catalog.json")) | # Compute the value assigned to the path relinking catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$pathRelinkingHtml = # Retain the path relinking html for rendering or validation.
    Read-Utf8Path (Join-Path $Site "components\path-relinking-strategies.html") # Compute the value assigned to the path relinking html.

if (-not $pathRelinkingHtml.Contains('mathjax@3.2.2/es5/tex-chtml.js')) { # Check that this source or generated artifact contains the required marker.
    throw "Rendered portal quality: Path Relinking component is not using pinned MathJax 3.2.2." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

foreach ($entry in @($pathRelinkingCatalog.implemented)) { # Process the current catalog entry before advancing the input collection.
    $encoded = # Set the encoded for the operations that follow.
        [System.Net.WebUtility]::HtmlEncode([string]$entry.formula) # Compute the value assigned to the encoded.

    $expected = # Set the expected for the operations that follow.
        '<div class="math">\[' + # Compute the value assigned to the expected.
        $encoded + # Add this contribution to the accumulated value or output.
        '\]</div>' # Add this contribution to the accumulated value or output.

    if (-not $pathRelinkingHtml.Contains($expected)) { # Check that this source or generated artifact contains the required marker.
        throw "Rendered portal quality: Path Relinking component '$($entry.id)' math formula is not rendered as display mathematics." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    $componentMathBlocks++ # Record one more occurrence in the running count.
} # Complete the work for the current catalog entry before moving to the next item.

foreach ($entry in @($pathRelinkingCatalog.reviewedDeferred)) { # Process the current catalog entry before advancing the input collection.
    $encoded = # Set the encoded for the operations that follow.
        [System.Net.WebUtility]::HtmlEncode([string]$entry.formula) # Compute the value assigned to the encoded.

    if (-not $pathRelinkingHtml.Contains('<div class="formula-note">') -or # Check the presence of the expected marker in the selected input.
        -not $pathRelinkingHtml.Contains($encoded)) { # Allow this alternative to satisfy the check.
        throw "Rendered portal quality: Path Relinking component '$($entry.id)' prose model is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    $mathWrapped = # Set the math wrapped for the operations that follow.
        '<div class="math">\[' + # Compute the value assigned to the math wrapped.
        $encoded + # Add this contribution to the accumulated value or output.
        '\]</div>' # Add this contribution to the accumulated value or output.

    if ($pathRelinkingHtml.Contains($mathWrapped)) { # Check that this source or generated artifact contains the required marker.
        throw "Rendered portal quality: Path Relinking prose component '$($entry.id)' is incorrectly wrapped in MathJax." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    $componentProseModels++ # Record one more occurrence in the running count.
} # Complete the work for the current catalog entry before moving to the next item.

$graspPathRelinkingPortal = # Set the grasp path relinking portal for the operations that follow.
    Read-Utf8Path (Join-Path $Site "algorithms\grasp-path-relinking.html") # Compute the value assigned to the grasp path relinking portal.

if (-not $graspPathRelinkingPortal.Contains( # Check the presence of the expected marker in the selected input.
    '../components/path-relinking-strategies.html')) { # Identify the source or generated artifact consumed by this operation.
    throw "Rendered portal quality: GRASP-PR portal page is missing the Advanced Path Relinking component link." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$geneticAlgorithmPortal = # Set the genetic algorithm portal for the operations that follow.
    Read-Utf8Path (Join-Path $Site "algorithms\genetic-algorithm-generational.html") # Compute the value assigned to the genetic algorithm portal.

if (-not $geneticAlgorithmPortal.Contains( # Check the presence of the expected marker in the selected input.
    '../components/advanced-genetic-algorithm-operators.html')) { # Identify the source or generated artifact consumed by this operation.
    throw "Rendered portal quality: Generational GA portal page is missing the Advanced Genetic Algorithm operator link." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$advancedGeneticDoxygen = # Set the advanced genetic doxygen for the operations that follow.
    Join-Path $Site "api\advanced_genetic_algorithm_operators.html" # Resolve the child location relative to the selected base path.

if (-not (Test-Path -LiteralPath $advancedGeneticDoxygen)) { # Check that the required path exists before accessing it.
    throw "Rendered portal quality: canonical Advanced Genetic Algorithm Doxygen page is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$memeticAlgorithmPortal = # Set the memetic algorithm portal for the operations that follow.
    Read-Utf8Path (Join-Path $Site "algorithms\memetic-algorithm-moscato-1989.html") # Compute the value assigned to the memetic algorithm portal.

if (-not $memeticAlgorithmPortal.Contains( # Check the presence of the expected marker in the selected input.
    '../components/memetic-algorithm-components.html')) { # Identify the source or generated artifact consumed by this operation.
    throw "Rendered portal quality: Memetic Algorithm portal page is missing the Memetic components link." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$memeticDoxygen = # Set the memetic doxygen for the operations that follow.
    Join-Path $Site "api\memetic_algorithm_components.html" # Resolve the child location relative to the selected base path.

if (-not (Test-Path -LiteralPath $memeticDoxygen)) { # Check that the required path exists before accessing it.
    throw "Rendered portal quality: canonical Memetic Algorithm component Doxygen page is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.
$pathRelinkingDoxygen = # Set the path relinking doxygen for the operations that follow.
    Join-Path $Site "api\path_relinking_strategies.html" # Resolve the child location relative to the selected base path.

if (-not (Test-Path -LiteralPath $pathRelinkingDoxygen)) { # Check that the required path exists before accessing it.
    throw "Rendered portal quality: canonical Path Relinking Doxygen page is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.
$apiHtmlFiles = # Collect the api html files for the next processing step.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        Get-ChildItem <# Collect the matching file-system entries before applying downstream filters. #> `
            -LiteralPath (Join-Path $Site "api") <# Resolve the path from the specified base and child location. #> <# Use this path literally so metacharacters do not change the selected input. #> `
            -Recurse <# Include nested directories when locating inputs. #> `
            -File <# Consider only regular files in this enumeration. #> `
            -Filter "*.html" # Limit the enumerated inputs to files matching this filter.
    ) # Finish collecting the inputs for the next operation.

$mathJaxApiPages = 0 # Set the math jax api pages for the operations that follow.

foreach ($apiPage in $apiHtmlFiles) { # Handle each entry in the supplied collection before moving to the next one.
    $apiHtml = # Retain the api html for rendering or validation.
        [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
            $apiPage.FullName, # Pass this argument to ReadAllText as part of the current transformation.
            [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

    $mathJaxScriptMatches = # Set the math jax script matches for the operations that follow.
        [regex]::Matches( # Compute the value assigned to the math jax script matches.
            $apiHtml, # Pass this argument to Matches as part of the current transformation.
            '<script\b[^>]*\bsrc=["''](?<src>[^"'']*mathjax[^"'']*)["''][^>]*>', # Supply this markup fragment to the generated document.
            [System.Text.RegularExpressions.RegexOptions]::IgnoreCase) # Pass this argument to Matches as part of the current transformation.

    if ($mathJaxScriptMatches.Count -gt 0) { # Choose this path based on the number of matches.
        $mathJaxApiPages++ # Record one more occurrence in the running count.

        $validPinnedScript = $false # Set the valid pinned script for the operations that follow.
        $observedSources = # Set the observed sources for the operations that follow.
            New-Object System.Collections.Generic.List[string] # Compute the value assigned to the observed sources.

        foreach ($scriptMatch in $mathJaxScriptMatches) { # Handle each entry in the supplied collection before moving to the next one.
            $src = # Set the src for the operations that follow.
                [System.Net.WebUtility]::HtmlDecode( # Compute the value assigned to the src.
                    $scriptMatch.Groups["src"].Value) # Pass this argument to HtmlDecode as part of the current transformation.

            $observedSources.Add($src) # Add the prepared entry to the accumulated results.

            if ($src -match '(?i)/es5/es5/') { # Check the stated validation precondition.
                throw ( # Stop before proceeding with invalid or incomplete inputs.
                    "Rendered portal quality: Doxygen page '{0}' contains a duplicated MathJax /es5/es5/ path: {1}" -f # Fill the placeholders using the values supplied on the following lines.
                    $apiPage.Name, # Provide this entry in the order expected by the consumer.
                    $src) # Finish evaluating the enclosed input before the next operation.
            } # Continue only if this validation guard passes.

            if ($src -match '(?i)https://cdn\.jsdelivr\.net/npm/mathjax@3\.2\.2/es5/tex(?:-mml)?-chtml(?:-full)?\.js(?:[?#].*)?$') { # Apply this part of the workflow only when its input or state condition holds.
                $validPinnedScript = $true # Set the valid pinned script for the operations that follow.
                break # Leave this loop or selector after resolving its result.
            } # Return to the common path after the condition-dependent work.
        } # Finish the per-entry work before advancing the enumeration.

        if (-not $validPinnedScript) { # Check the stated validation precondition.
            throw ( # Stop before proceeding with invalid or incomplete inputs.
                "Rendered portal quality: Doxygen page '{0}' does not use an accepted pinned MathJax 3.2.2 CHTML bundle. Observed: {1}" -f # Fill the placeholders using the values supplied on the following lines.
                $apiPage.Name, # Provide this entry in the order expected by the consumer.
                ($observedSources -join ', ')) # Finish evaluating the enclosed input before the next operation.
        } # Continue only if this validation guard passes.
    } # Complete the actions selected by the number of matches.
} # Finish the per-entry work before advancing the enumeration.

if ($mathJaxApiPages -eq 0) { # Check the stated validation precondition.
    throw "Rendered portal quality: no MathJax-enabled Doxygen pages were found." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

Write-Host ( # Emit the operation status to the runner log.
    "Rendered portal quality validation passed: {0} algorithm pages, {1} algorithm formula blocks, {2} canonical API examples, {3} scientific links, {4} component math models, {5} prose composite models, {6} pinned-MathJax Doxygen pages." -f # Fill the placeholders using the values supplied on the following lines.
    @($catalog.algorithms).Count, # Provide this entry in the order expected by the consumer.
    $checkedFormulaBlocks, # Provide this entry in the order expected by the consumer.
    $checkedApiExamples, # Provide this entry in the order expected by the consumer.
    $checkedScienceLinks, # Provide this entry in the order expected by the consumer.
    $componentMathBlocks, # Provide this entry in the order expected by the consumer.
    $componentProseModels, # Provide this entry in the order expected by the consumer.
    $mathJaxApiPages # Supply the mathJaxApiPages value to the operation started above.
) -ForegroundColor Green # Format the status message for console output.
