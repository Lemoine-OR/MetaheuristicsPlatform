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
        $Path,
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return control to the caller after Read-Utf8Path completes.

function Get-MarkdownApiExample([string]$RelativePage) { # Keep the work and temporary values for Get-MarkdownApiExample local to this helper.
    $path = Join-Path $Root $RelativePage # Resolve the path for the file operation that follows.
    $text = Read-Utf8Path $path # Retain the text for rendering or validation.

    $section = [regex]::Match(
        $text,
        '(?ms)^##[ \t]+API example[ \t]*\r?\n(?<body>.*?)(?=^##[ \t]+|\z)')

    if (-not $section.Success) { # Check the stated validation precondition.
        throw "Rendered portal quality: '$RelativePage' has no API example section." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    $code = [regex]::Match(
        $section.Groups["body"].Value,
        '(?ms)```(?:csharp)?[ \t]*\r?\n(?<code>.*?)\r?\n```[ \t]*$')

    if (-not $code.Success) { # Check the stated validation precondition.
        throw "Rendered portal quality: '$RelativePage' has no fenced C# API example." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    return $code.Groups["code"].Value.Trim() # Return the stated value or end the helper on this control path.
} # Return control to the caller after Get-MarkdownApiExample completes.

function Get-DoxygenPageFile([string]$RelativePage) { # Keep the work and temporary values for Get-DoxygenPageFile local to this helper.
    $path = Join-Path $Root $RelativePage # Resolve the path for the file operation that follows.
    $text = Read-Utf8Path $path # Retain the text for rendering or validation.

    $explicit =
        [regex]::Match(
            $text,
            '(?m)^[ \t]*@page[ \t]+(?<id>[A-Za-z0-9_]+)\b')

    if ($explicit.Success) { # Apply this part of the workflow only when its input or state condition holds.
        return $explicit.Groups["id"].Value + ".html" # Return the stated value or end the helper on this control path.
    } # Return to the common path after the condition-dependent work.

    $relative =
        $RelativePage.Replace('\','/')

    if ($relative.StartsWith('docs/', [System.StringComparison]::OrdinalIgnoreCase)) { # Apply this part of the workflow only when its input or state condition holds.
        $relative = $relative.Substring(5)
    } # Return to the common path after the condition-dependent work.

    if ($relative.EndsWith('.md', [System.StringComparison]::OrdinalIgnoreCase)) { # Apply this part of the workflow only when its input or state condition holds.
        $relative = $relative.Substring(0, $relative.Length - 3)
    } # Return to the common path after the condition-dependent work.

    return 'md_' + $relative.Replace('/', '_2') + '.html' # Return the stated value or end the helper on this control path.
} # Return control to the caller after Get-DoxygenPageFile completes.

$catalogPath = Join-Path $Root "docs\algorithm-catalog.json" # Read catalog metadata from the checked-out repository.
$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8Path $catalogPath) |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$checkedFormulaBlocks = 0
$checkedApiExamples = 0
$checkedScienceLinks = 0

foreach ($algorithm in @($catalog.algorithms)) { # Process the current algorithm descriptor before advancing the input collection.
    $pagePath = # Resolve the documentation page in the configured checkout.
        Join-Path $Site ("algorithms\" + [string]$algorithm.id + ".html") # Resolve the child location relative to the selected base path.

    $html = Read-Utf8Path $pagePath # Retain the html for rendering or validation.

    if (-not $html.Contains('mathjax@3.2.2/es5/tex-chtml.js')) { # Check that this source or generated artifact contains the required marker.
        throw "Rendered portal quality: '$($algorithm.id)' is not using pinned MathJax 3.2.2." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    $expectedProblem =
        '<div class="math">\[' +
        [System.Net.WebUtility]::HtmlEncode([string]$algorithm.problem) +
        '\]</div>'

    $expectedUpdate =
        '<div class="math">\[' +
        [System.Net.WebUtility]::HtmlEncode([string]$algorithm.update) +
        '\]</div>'

    if (-not $html.Contains($expectedProblem)) { # Check that this source or generated artifact contains the required marker.
        throw "Rendered portal quality: '$($algorithm.id)' problem formula does not match the catalog." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    if (-not $html.Contains($expectedUpdate)) { # Check that this source or generated artifact contains the required marker.
        throw "Rendered portal quality: '$($algorithm.id)' update formula does not match the catalog." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    $blocks =
        [regex]::Matches(
            $html,
            '(?s)<div class="math">(?<math>.*?)</div>')

    if ($blocks.Count -ne 2) { # Check the number of matching entries before using the result.
        throw "Rendered portal quality: '$($algorithm.id)' must contain exactly two primary math blocks." # Fail when the result count does not meet the contract.
    } # Continue only with the expected number of matches.

    foreach ($block in $blocks) { # Handle each entry in the supplied collection before moving to the next one.
        $inner = $block.Groups["math"].Value

        if ($inner -match '<(?!/?(?:span|mjx))') { # Check the stated validation precondition.
            throw "Rendered portal quality: '$($algorithm.id)' contains raw HTML markup inside a math block." # Stop before proceeding with invalid or incomplete inputs.
        } # Continue only if this validation guard passes.

        $checkedFormulaBlocks++
    } # Finish the per-entry work before advancing the enumeration.

    if ($html.Contains('MetaheuristicFactory.Create&lt;...&gt;')) { # Check that this source or generated artifact contains the required marker.
        throw "Rendered portal quality: '$($algorithm.id)' still exposes the invalid generic API placeholder." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    $canonicalApi =
        Get-MarkdownApiExample ([string]$algorithm.page)

    $encodedApi =
        [System.Net.WebUtility]::HtmlEncode($canonicalApi)

    $normalizedHtml = $html.Replace("`r`n", "`n") # Retain the normalized html for rendering or validation.
    $normalizedApi = $encodedApi.Replace("`r`n", "`n")

    if (-not $normalizedHtml.Contains("<pre><code>$normalizedApi</code></pre>")) { # Check that this source or generated artifact contains the required marker.
        throw "Rendered portal quality: '$($algorithm.id)' portal API example is not synchronized with its canonical Markdown page." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    $checkedApiExamples++

    $doxygenFile =
        Get-DoxygenPageFile ([string]$algorithm.page)

    $expectedHref =
        '../api/' + $doxygenFile

    if (-not $html.Contains('class="science-link"') -or
        -not $html.Contains('href="' + $expectedHref + '"')) {
        throw "Rendered portal quality: '$($algorithm.id)' is missing its canonical scientific-documentation link." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    $target =
        Join-Path $Site ("api\" + $doxygenFile) # Resolve the child location relative to the selected base path.

    if (-not (Test-Path -LiteralPath $target)) { # Check that the required path exists before accessing it.
        throw "Rendered portal quality: canonical Doxygen target is missing for '$($algorithm.id)': '$doxygenFile'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    $checkedScienceLinks++
} # Complete the work for the current algorithm descriptor before moving to the next item.

$componentChecks = @(
    @{
        catalog = "docs\sa-cooling-catalog.json"
        page = "components\simulated-annealing-cooling-schedules.html"
    },
    @{
        catalog = "docs\threshold-accepting-schedule-catalog.json"
        page = "components\threshold-accepting-schedules.html"
    },    @{
        catalog = "docs\acceptance-based-trajectory-catalog.json"
        page = "components\acceptance-based-trajectory-methods.html"
    },    @{
        catalog = "docs\ts-memory-control-catalog.json"
        page = "components\tabu-search-memory-control-strategies.html"
    },
    @{
        catalog = "docs\advanced-iterated-greedy-catalog.json"
        page = "components\advanced-iterated-greedy-strategies.html"
    },
    @{
        catalog = "docs\advanced-scatter-search-catalog.json"
        page = "components\advanced-scatter-search-strategies.html"
    },
    @{
        catalog = "docs\advanced-genetic-algorithm-catalog.json"
        page = "components\advanced-genetic-algorithm-operators.html"
    },
    @{
        catalog = "docs\memetic-algorithm-catalog.json"
        page = "components\memetic-algorithm-components.html"
    },
    @{
        catalog = "docs\advanced-ant-colony-optimization-catalog.json"
        page = "components\advanced-ant-colony-optimization.html"
    },
    @{
        catalog = "docs\cma-es-component-catalog.json"
        page = "components\cma-es-components.html"
    } # Finish the mapping of field names to values before publishing this record or option set.
) # Finish collecting the inputs for the next operation.

$componentMathBlocks = 0
$componentProseModels = 0

foreach ($check in $componentChecks) { # Handle each entry in the supplied collection before moving to the next one.
    $componentCatalog =
        (Read-Utf8Path (Join-Path $Root $check.catalog)) |
        ConvertFrom-Json # Decode the serialized input into objects for field-based access.

    $componentHtml = # Retain the component html for rendering or validation.
        Read-Utf8Path (Join-Path $Site $check.page)

    if (-not $componentHtml.Contains('mathjax@3.2.2/es5/tex-chtml.js')) { # Check that this source or generated artifact contains the required marker.
        throw "Rendered portal quality: '$($check.page)' is not using pinned MathJax 3.2.2." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    foreach ($entry in @($componentCatalog.entries)) { # Process the current catalog entry before advancing the input collection.
        $encoded =
            [System.Net.WebUtility]::HtmlEncode([string]$entry.formula)

        switch ([string]$entry.formulaMode) {
            "math" {
                $expected =
                    '<div class="math">\[' +
                    $encoded +
                    '\]</div>'

                if (-not $componentHtml.Contains($expected)) { # Check that this source or generated artifact contains the required marker.
                    throw "Rendered portal quality: component '$($entry.id)' math formula is not rendered as display mathematics." # Report the missing marker so the affected input can be identified.
                } # Continue only after the expected content has been found.

                $componentMathBlocks++
            }

            "prose" {
                if (-not $componentHtml.Contains('<div class="formula-note">') -or
                    -not $componentHtml.Contains($encoded)) {
                    throw "Rendered portal quality: component '$($entry.id)' prose model is missing." # Report the missing marker so the affected input can be identified.
                } # Continue only after the expected content has been found.

                $mathWrapped =
                    '<div class="math">\[' +
                    $encoded +
                    '\]</div>'

                if ($componentHtml.Contains($mathWrapped)) { # Check that this source or generated artifact contains the required marker.
                    throw "Rendered portal quality: prose component '$($entry.id)' is incorrectly wrapped in MathJax." # Report the missing marker so the affected input can be identified.
                } # Continue only after the expected content has been found.

                $componentProseModels++
            }

            default {
                throw "Rendered portal quality: unsupported formulaMode '$($entry.formulaMode)' for '$($entry.id)'."
            }
        }
    } # Complete the work for the current catalog entry before moving to the next item.
} # Finish the per-entry work before advancing the enumeration.

$thresholdAcceptingPortal =
    Read-Utf8Path (Join-Path $Site "algorithms\threshold-accepting-dueck-scheuer-1990.html")

if (-not $thresholdAcceptingPortal.Contains(
    '../components/threshold-accepting-schedules.html')) {
    throw "Rendered portal quality: Threshold Accepting portal page is missing the schedule-catalog link." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$thresholdAcceptingDoxygen =
    Join-Path $Site "api\threshold_accepting_schedules.html" # Resolve the child location relative to the selected base path.

if (-not (Test-Path -LiteralPath $thresholdAcceptingDoxygen)) { # Check that the required path exists before accessing it.
    throw "Rendered portal quality: canonical Threshold Accepting schedule Doxygen page is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.
foreach ($dueckAlgorithm in @(
    "great-deluge-dueck-1993",
    "record-to-record-travel-dueck-1993",
    "late-acceptance-hill-climbing-burke-bykov-2017",
    "demon-based-acceptance-talbi-2009"
)) { # Finish collecting the input list before processing its entries.
    $dueckPortal =
        Read-Utf8Path (Join-Path $Site ("algorithms\" + $dueckAlgorithm + ".html"))

    if (-not $dueckPortal.Contains(
        '../components/acceptance-based-trajectory-methods.html')) {
        throw "Rendered portal quality: '$dueckAlgorithm' is missing its acceptance-family link." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

$acceptanceDoxygen =
    Join-Path $Site "api\acceptance_based_trajectory_methods.html" # Resolve the child location relative to the selected base path.

if (-not (Test-Path -LiteralPath $acceptanceDoxygen)) { # Check that the required path exists before accessing it.
    throw "Rendered portal quality: canonical acceptance-based trajectory Doxygen page is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.
$pathRelinkingCatalog =
    (Read-Utf8Path (Join-Path $Root "docs\path-relinking-strategy-catalog.json")) |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$pathRelinkingHtml = # Retain the path relinking html for rendering or validation.
    Read-Utf8Path (Join-Path $Site "components\path-relinking-strategies.html")

if (-not $pathRelinkingHtml.Contains('mathjax@3.2.2/es5/tex-chtml.js')) { # Check that this source or generated artifact contains the required marker.
    throw "Rendered portal quality: Path Relinking component is not using pinned MathJax 3.2.2." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

foreach ($entry in @($pathRelinkingCatalog.implemented)) { # Process the current catalog entry before advancing the input collection.
    $encoded =
        [System.Net.WebUtility]::HtmlEncode([string]$entry.formula)

    $expected =
        '<div class="math">\[' +
        $encoded +
        '\]</div>'

    if (-not $pathRelinkingHtml.Contains($expected)) { # Check that this source or generated artifact contains the required marker.
        throw "Rendered portal quality: Path Relinking component '$($entry.id)' math formula is not rendered as display mathematics." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    $componentMathBlocks++
} # Complete the work for the current catalog entry before moving to the next item.

foreach ($entry in @($pathRelinkingCatalog.reviewedDeferred)) { # Process the current catalog entry before advancing the input collection.
    $encoded =
        [System.Net.WebUtility]::HtmlEncode([string]$entry.formula)

    if (-not $pathRelinkingHtml.Contains('<div class="formula-note">') -or
        -not $pathRelinkingHtml.Contains($encoded)) {
        throw "Rendered portal quality: Path Relinking component '$($entry.id)' prose model is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    $mathWrapped =
        '<div class="math">\[' +
        $encoded +
        '\]</div>'

    if ($pathRelinkingHtml.Contains($mathWrapped)) { # Check that this source or generated artifact contains the required marker.
        throw "Rendered portal quality: Path Relinking prose component '$($entry.id)' is incorrectly wrapped in MathJax." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    $componentProseModels++
} # Complete the work for the current catalog entry before moving to the next item.

$graspPathRelinkingPortal =
    Read-Utf8Path (Join-Path $Site "algorithms\grasp-path-relinking.html")

if (-not $graspPathRelinkingPortal.Contains(
    '../components/path-relinking-strategies.html')) {
    throw "Rendered portal quality: GRASP-PR portal page is missing the Advanced Path Relinking component link." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$geneticAlgorithmPortal =
    Read-Utf8Path (Join-Path $Site "algorithms\genetic-algorithm-generational.html")

if (-not $geneticAlgorithmPortal.Contains(
    '../components/advanced-genetic-algorithm-operators.html')) {
    throw "Rendered portal quality: Generational GA portal page is missing the Advanced Genetic Algorithm operator link." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$advancedGeneticDoxygen =
    Join-Path $Site "api\advanced_genetic_algorithm_operators.html" # Resolve the child location relative to the selected base path.

if (-not (Test-Path -LiteralPath $advancedGeneticDoxygen)) { # Check that the required path exists before accessing it.
    throw "Rendered portal quality: canonical Advanced Genetic Algorithm Doxygen page is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$memeticAlgorithmPortal =
    Read-Utf8Path (Join-Path $Site "algorithms\memetic-algorithm-moscato-1989.html")

if (-not $memeticAlgorithmPortal.Contains(
    '../components/memetic-algorithm-components.html')) {
    throw "Rendered portal quality: Memetic Algorithm portal page is missing the Memetic components link." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$memeticDoxygen =
    Join-Path $Site "api\memetic_algorithm_components.html" # Resolve the child location relative to the selected base path.

if (-not (Test-Path -LiteralPath $memeticDoxygen)) { # Check that the required path exists before accessing it.
    throw "Rendered portal quality: canonical Memetic Algorithm component Doxygen page is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.
$pathRelinkingDoxygen =
    Join-Path $Site "api\path_relinking_strategies.html" # Resolve the child location relative to the selected base path.

if (-not (Test-Path -LiteralPath $pathRelinkingDoxygen)) { # Check that the required path exists before accessing it.
    throw "Rendered portal quality: canonical Path Relinking Doxygen page is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.
$apiHtmlFiles = # Collect the api html files for the next processing step.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        Get-ChildItem <# Collect the matching file-system entries before applying downstream filters. #> <# Collect the matching file-system entries before applying downstream filters. #> `
            -LiteralPath (Join-Path $Site "api") <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Use this path literally so metacharacters do not change the selected input. #> <# Use this path literally so metacharacters do not change the selected input. #> <# Use this path literally so metacharacters do not change the selected input. #> `
            -Recurse <# Include nested directories when locating inputs. #> <# Include nested directories when locating inputs. #> <# Include nested directories when locating inputs. #> `
            -File <# Consider only regular files in this enumeration. #> <# Consider only regular files in this enumeration. #> <# Consider only regular files in this enumeration. #> `
            -Filter "*.html" # Limit the enumerated inputs to files matching this filter.
    ) # Finish collecting the inputs for the next operation.

$mathJaxApiPages = 0

foreach ($apiPage in $apiHtmlFiles) { # Handle each entry in the supplied collection before moving to the next one.
    $apiHtml = # Retain the api html for rendering or validation.
        [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
            $apiPage.FullName,
            [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

    $mathJaxScriptMatches =
        [regex]::Matches(
            $apiHtml,
            '<script\b[^>]*\bsrc=["''](?<src>[^"'']*mathjax[^"'']*)["''][^>]*>',
            [System.Text.RegularExpressions.RegexOptions]::IgnoreCase)

    if ($mathJaxScriptMatches.Count -gt 0) { # Choose this path based on the number of matches.
        $mathJaxApiPages++

        $validPinnedScript = $false
        $observedSources =
            New-Object System.Collections.Generic.List[string]

        foreach ($scriptMatch in $mathJaxScriptMatches) { # Handle each entry in the supplied collection before moving to the next one.
            $src =
                [System.Net.WebUtility]::HtmlDecode(
                    $scriptMatch.Groups["src"].Value)

            $observedSources.Add($src)

            if ($src -match '(?i)/es5/es5/') { # Check the stated validation precondition.
                throw ( # Stop before proceeding with invalid or incomplete inputs.
                    "Rendered portal quality: Doxygen page '{0}' contains a duplicated MathJax /es5/es5/ path: {1}" -f
                    $apiPage.Name,
                    $src)
            } # Continue only if this validation guard passes.

            if ($src -match '(?i)https://cdn\.jsdelivr\.net/npm/mathjax@3\.2\.2/es5/tex(?:-mml)?-chtml(?:-full)?\.js(?:[?#].*)?$') { # Apply this part of the workflow only when its input or state condition holds.
                $validPinnedScript = $true
                break
            } # Return to the common path after the condition-dependent work.
        } # Finish the per-entry work before advancing the enumeration.

        if (-not $validPinnedScript) { # Check the stated validation precondition.
            throw ( # Stop before proceeding with invalid or incomplete inputs.
                "Rendered portal quality: Doxygen page '{0}' does not use an accepted pinned MathJax 3.2.2 CHTML bundle. Observed: {1}" -f
                $apiPage.Name,
                ($observedSources -join ', '))
        } # Continue only if this validation guard passes.
    } # Complete the actions selected by the number of matches.
} # Finish the per-entry work before advancing the enumeration.

if ($mathJaxApiPages -eq 0) { # Check the stated validation precondition.
    throw "Rendered portal quality: no MathJax-enabled Doxygen pages were found." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

Write-Host ( # Emit the operation status to the runner log.
    "Rendered portal quality validation passed: {0} algorithm pages, {1} algorithm formula blocks, {2} canonical API examples, {3} scientific links, {4} component math models, {5} prose composite models, {6} pinned-MathJax Doxygen pages." -f
    @($catalog.algorithms).Count,
    $checkedFormulaBlocks,
    $checkedApiExamples,
    $checkedScienceLinks,
    $componentMathBlocks,
    $componentProseModels,
    $mathJaxApiPages
) -ForegroundColor Green
