[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot), # Default source lookup to the repository containing the script.
    [switch]$SkipDoxygenIfUnavailable # Accept the skip doxygen if unavailable input used by this script or helper.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Html([string]$value) { # Encode data before inserting it into HTML.
    return [System.Net.WebUtility]::HtmlEncode($value) # Return the stated value or end the helper on this control path.
} # Keep the HTML encoding local to this helper.

function Write-Utf8([string]$path, [string]$content) { # Define the text writer shared by the generated artifacts.
    $directory = Split-Path -Parent $path # Resolve the directory for the file operation that follows.
    if ($directory -and -not (Test-Path $directory)) { # Choose this path based on the path existence check.
        New-Item -ItemType Directory -Force -Path $directory | Out-Null # Prepare the requested file or directory before consumers access it.
    } # Complete the actions selected by the path existence check.

    [System.IO.File]::WriteAllText( # Write the complete generated content to its destination.
        $path, # Supply the already resolved file path to the read operation.
        $content, # Pass this argument to WriteAllText as part of the current transformation.
        [System.Text.UTF8Encoding]::new($false)) # Run the new operation using the supplied arguments.
} # Finish writing the generated text before continuing with downstream checks.

function Get-MarkdownApiExample([string]$RelativePage) { # Keep the work and temporary values for Get-MarkdownApiExample local to this helper.
    $path = Join-Path $Root $RelativePage # Resolve the path for the file operation that follows.

    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Canonical algorithm page not found: '$RelativePage'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    $text = # Keep the current input text available for the checks or transformations below.
        [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
            $path, # Supply the already resolved file path to the read operation.
            [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

    $section = # Set the section for the operations that follow.
        [regex]::Match( # Compute the value assigned to the section.
            $text, # Pass this argument to Match as part of the current transformation.
            '(?ms)^##[ \t]+API example[ \t]*\r?\n(?<body>.*?)(?=^##[ \t]+|\z)') # Pass this argument to Match as part of the current transformation.

    if (-not $section.Success) { # Check the stated validation precondition.
        throw "Canonical algorithm page '$RelativePage' has no API example section." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    $code = # Set the code for the operations that follow.
        [regex]::Match( # Compute the value assigned to the code.
            $section.Groups["body"].Value, # Pass this argument to Match as part of the current transformation.
            '(?ms)```(?:csharp)?[ \t]*\r?\n(?<code>.*?)\r?\n```[ \t]*$') # Pass this argument to Match as part of the current transformation.

    if (-not $code.Success) { # Check the stated validation precondition.
        throw "Canonical algorithm page '$RelativePage' has no fenced C# API example." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    return $code.Groups["code"].Value.Trim() # Return the stated value or end the helper on this control path.
} # Return control to the caller after Get-MarkdownApiExample completes.
function Get-DoxygenPageFile([string]$RelativePage) { # Keep the work and temporary values for Get-DoxygenPageFile local to this helper.
    $path = Join-Path $Root $RelativePage # Resolve the path for the file operation that follows.

    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Canonical algorithm page not found: '$RelativePage'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    $text = # Keep the current input text available for the checks or transformations below.
        [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
            $path, # Supply the already resolved file path to the read operation.
            [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

    $explicit = # Set the explicit for the operations that follow.
        [regex]::Match( # Compute the value assigned to the explicit.
            $text, # Pass this argument to Match as part of the current transformation.
            '(?m)^[ \t]*@page[ \t]+(?<id>[A-Za-z0-9_]+)\b') # Pass this argument to Match as part of the current transformation.

    if ($explicit.Success) { # Apply this part of the workflow only when its input or state condition holds.
        return $explicit.Groups["id"].Value + ".html" # Return the stated value or end the helper on this control path.
    } # Return to the common path after the condition-dependent work.

    $relative = # Set the relative for the operations that follow.
        $RelativePage.Replace('\','/') # Compute the value assigned to the relative.

    if ($relative.StartsWith( # Apply the following work only when this condition is satisfied.
            'docs/', # Pass this argument to StartsWith as part of the current transformation.
            [System.StringComparison]::OrdinalIgnoreCase)) { # Pass this argument to StartsWith as part of the current transformation.
        $relative = $relative.Substring(5) # Set the relative for the operations that follow.
    } # Return to the common path after the condition-dependent work.

    if ($relative.EndsWith( # Apply the following work only when this condition is satisfied.
            '.md', # Identify the source or generated artifact consumed by this operation.
            [System.StringComparison]::OrdinalIgnoreCase)) { # Pass this argument to EndsWith as part of the current transformation.
        $relative = $relative.Substring(0, $relative.Length - 3) # Set the relative for the operations that follow.
    } # Return to the common path after the condition-dependent work.

    return 'md_' + $relative.Replace('/', '_2') + '.html' # Return the stated value or end the helper on this control path.
} # Return control to the caller after Get-DoxygenPageFile completes.
function PageShell( # Declare the inputs for the PageShell helper.
    [string]$title, # Provide this entry in the order expected by the consumer.
    [string]$body, # Provide this entry in the order expected by the consumer.
    [string]$relativePrefix = "") { # Begin the work controlled by the preceding condition or operation.

    $logo = "${relativePrefix}assets/metaheuristicsplatform-logo.svg" # Set the logo for the operations that follow.
    $css = "${relativePrefix}assets/site.css" # Set the css for the operations that follow.
    $homePage = "${relativePrefix}index.html" # Retain the home page for rendering or validation.
    $api = "${relativePrefix}api/index.html" # Set the api for the operations that follow.

    # The following notes describe lines inside the literal template.
    # Template line 1. Select standards-mode HTML rendering.
    # Template line 2. Declare the root element and the generated document language.
    # Template line 3. Begin the metadata and dependency declarations.
    # Template line 4. Declare the character encoding used for citations and formulas.
    # Template line 5. Scale the page for the reader's device width.
    # Template line 6. Set the document title presented by the browser.
    # Template line 7. Load the documentation site's shared presentation rules.
    # Template line 8. Begin the page-level renderer setup.
    # Template line 9. Configure the delimiters the renderer recognizes as inline mathematics.
    # Template line 10. Finish the renderer setup before rendering the content.
    # Template line 11. Load the formula renderer without blocking parsing of the page.
    # Template line 12. Finish the document metadata before the visible page.
    # Template line 13. Begin the visible page.
    # Template line 14. Group site identity and navigation at the top of the page.
    # Template line 15. Provide the branded link back to the documentation home page.
    # Template line 16. Group the links used to navigate the documentation site.
    # Template line 17. Provide this destination as a navigation link.
    # Template line 18. Provide this destination as a navigation link.
    # Template line 19. Provide this destination as a navigation link.
    # Template line 20. Provide this destination as a navigation link.
    # Template line 21. Provide this destination as a navigation link.
    # Template line 22. Close the navigation link group.
    # Template line 23. Close the header wrapper before the primary content.
    # Template line 24. Begin the primary documentation content.
    # Template line 26. Finish the main documentation sections.
    # Template line 27. Add the shared site attribution after the documentation content.
    # Template line 28. Close the visible page after its content has been emitted.
    # Template line 0. Start the literal template consumed by the page or report generator.
    # Template line 25. Insert the prepared content fragment into the generated page.
    # Template line 29. Close the literal template without adding characters to its rendered content.
    return @"
<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<title>$(Html $title) &middot; MetaheuristicsPlatform</title>
<link rel="stylesheet" href="$css">
<script>
window.MathJax = { tex: { inlineMath: [['\\(','\\)']], displayMath: [['\\[','\\]']] } };
</script>
<script defer src="https://cdn.jsdelivr.net/npm/mathjax@3.2.2/es5/tex-chtml.js"></script>
</head>
<body>
<header><div class="wrap">
<div class="brand"><a href="$homePage"><img src="$logo" alt="MetaheuristicsPlatform"></a></div>
<nav>
<a href="$homePage">Home</a>
<a href="$homePage#algorithms">Algorithms</a>
<a href="$homePage#families">Families</a>
<a href="$api">API</a>
<a href="https://github.com/Lemoine-OR/MetaheuristicsPlatform">GitHub</a>
</nav>
</div></header>
<main class="wrap">
$body
</main>
<footer><div class="wrap">MetaheuristicsPlatform &middot; Lemoine-OR Algorithms &middot; Clean. Scientific. Open.</div></footer>
</body></html>
"@
} # Return control to the caller after PageShell completes.

& (Join-Path $Root "docs\Test-DocumentationParity.ps1") -Root $Root # Supply the root value to the operation.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    [System.IO.File]::ReadAllText((Join-Path $Root "docs\algorithm-catalog.json"), [System.Text.Encoding]::UTF8) | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$projectVersion = (([System.IO.File]::ReadAllText((Join-Path $Root "version.json"), [System.Text.Encoding]::UTF8) | ConvertFrom-Json).version).ToString() # Set the project version for the operations that follow.

$site = # Set the site for the operations that follow.
    Join-Path $Root "Documentation\site" # Resolve the child location relative to the selected base path.

if (Test-Path $site) { # Choose this path based on the path existence check.
    Remove-Item $site -Recurse -Force # Remove the selected generated item as part of this script operation.
} # Complete the actions selected by the path existence check.

New-Item -ItemType Directory -Force -Path $site | Out-Null # Prepare the requested file or directory before consumers access it.
New-Item -ItemType Directory -Force -Path (Join-Path $site "assets") | Out-Null # Prepare the requested file or directory before consumers access it.
New-Item -ItemType Directory -Force -Path (Join-Path $site "algorithms") | Out-Null # Prepare the requested file or directory before consumers access it.
New-Item -ItemType Directory -Force -Path (Join-Path $site "families") | Out-Null # Prepare the requested file or directory before consumers access it.

Copy-Item (Join-Path $Root "docs\portal\site.css") (Join-Path $site "assets\site.css") -Force # Stage a copy of the input artifact for the next build or validation step.
Copy-Item (Join-Path $Root "docs\assets\metaheuristicsplatform-logo.svg") (Join-Path $site "assets\metaheuristicsplatform-logo.svg") -Force # Stage a copy of the input artifact for the next build or validation step.
Copy-Item (Join-Path $Root "docs\assets\metaheuristicsplatform-favicon.svg") (Join-Path $site "assets\metaheuristicsplatform-favicon.svg") -Force # Stage a copy of the input artifact for the next build or validation step.
Copy-Item (Join-Path $Root "docs\assets\algorithms-icon.svg") (Join-Path $site "assets\algorithms-icon.svg") -Force # Stage a copy of the input artifact for the next build or validation step.
Copy-Item (Join-Path $Root "docs\algorithm-catalog.json") (Join-Path $site "algorithm-catalog.json") -Force # Stage a copy of the input artifact for the next build or validation step.

$familyCards = New-Object System.Collections.Generic.List[string] # Set the family cards for the operations that follow.
foreach ($family in @($catalog.families)) { # Process the current scientific family before advancing the input collection.
    $count = @( # Keep the count for the later report or validation condition.
        $catalog.algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Keep only the entries matching the following predicate.
            $_.category -eq $family.id -or # Allow the next condition as an alternative to the preceding check.
            ($_.PSObject.Properties.Name -contains "additionalCategories" -and # Allow this alternative to satisfy the check.
             @($_.additionalCategories) -contains $family.id) # Require this condition in addition to the preceding check.
        } # Complete the work in this scope before continuing the enclosing operation.
    ).Count # Read the resulting count to check or report the collected entries.
    $familyCards.Add( # Add the prepared entry to the accumulated results.
        "<div class='family'><h3><a href='families/$($family.id).html'>$(Html $family.name)</a></h3><div class='meta'>$(Html $family.description)<br><strong>$count public method(s)</strong></div></div>") # Pass this argument to Add as part of the current transformation.
} # Complete the work for the current scientific family before moving to the next item.

$algorithmCards = New-Object System.Collections.Generic.List[string] # Set the algorithm cards for the operations that follow.
foreach ($algorithm in @($catalog.algorithms)) { # Process the current algorithm descriptor before advancing the input collection.
    $composition = if ($algorithm.requiresComposition) { "<span class='badge'>composition</span>" } else { "" } # Set the composition for the operations that follow.
    $algorithmCards.Add( # Add the prepared entry to the accumulated results.
        "<div class='card'><h3><a href='algorithms/$($algorithm.id).html'>$(Html $algorithm.name)</a>$composition</h3><div class='meta'>$(Html $algorithm.family)<br>$(Html $algorithm.time)<br>$(Html $algorithm.space)</div><span class='id'>$(Html $algorithm.id)</span></div>") # Pass this argument to Add as part of the current transformation.
} # Complete the work for the current algorithm descriptor before moving to the next item.

# The following notes describe lines inside the literal template.
# Template line 1. Group the following entries using the structure expected by the renderer.
# Template line 2. Label the following section in the document outline.
# Template line 3. Provide the explanatory or navigation text associated with the surrounding section.
# Template line 4. Provide the explanatory or navigation text associated with the surrounding section.
# Template line 5. Close the current content group before emitting the next section or entry.
# Template line 6. Label the following section in the document outline.
# Template line 7. Wrap the generated content in the layout container used by this section.
# Template line 8. Label the following section in the document outline.
# Template line 9. Lay out the generated cards in the site grid.
# Template line 0. Start the literal template consumed by the page or report generator.
# Template line 10. Close the literal template without adding characters to its rendered content.
$homeBody = @"
<section class="hero"><div class="wrap">
<h1>MetaheuristicsPlatform</h1>
<p>Fast, scientific and reusable C#/.NET metaheuristics with one generic lifecycle, stable catalog IDs, literature-backed implementations and mandatory mathematical documentation.</p>
<p class="meta">Version v$projectVersion &middot; $(@($catalog.algorithms).Count) public algorithms &middot; validated documentation</p>
</div></section>
<h2 id="families">Choose a family</h2>
<div class="family-grid">$($familyCards -join "`n")</div>
<h2 id="algorithms">All algorithms</h2>
<div class="grid">$($algorithmCards -join "`n")</div>
"@

Write-Utf8 (Join-Path $site "index.html") (PageShell "Home" $homeBody "") # Write the prepared text using the agreed UTF-8 encoding.

foreach ($family in @($catalog.families)) { # Process the current scientific family before advancing the input collection.
    # MULTI-FAMILY-ITEMS
    $items = @( # Set the items for the operations that follow.
        $catalog.algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Keep only the entries matching the following predicate.
            $_.category -eq $family.id -or # Allow the next condition as an alternative to the preceding check.
            ($_.PSObject.Properties.Name -contains "additionalCategories" -and # Allow this alternative to satisfy the check.
             @($_.additionalCategories) -contains $family.id) # Require this condition in addition to the preceding check.
        } # Complete the work in this scope before continuing the enclosing operation.
    ) # Finish collecting the inputs for the next operation.
    $cards = New-Object System.Collections.Generic.List[string] # Accumulate rendered cards before composing the page.

    foreach ($algorithm in $items) { # Process the current algorithm descriptor before advancing the input collection.
        $cards.Add( # Add the prepared entry to the accumulated results.
            "<div class='card'><h3><a href='../algorithms/$($algorithm.id).html'>$(Html $algorithm.name)</a></h3><div class='meta'>$(Html $algorithm.time)<br>$(Html $algorithm.applicability)</div><span class='id'>$(Html $algorithm.id)</span></div>") # Pass this argument to Add as part of the current transformation.
    } # Complete the work for the current algorithm descriptor before moving to the next item.

    if ($cards.Count -eq 0) { # Choose this path based on the number of matches.
        $cards.Add("<div class='card'><h3>Foundation ready</h3><div class='meta'>No public algorithm is assigned to this family yet.</div></div>") # Add the prepared entry to the accumulated results.
    } # Complete the actions selected by the number of matches.

    $body = "<h1>$(Html $family.name)</h1><p>$(Html $family.description)</p><div class='grid'>$($cards -join "`n")</div>" # Set the body for the operations that follow.
    Write-Utf8 (Join-Path $site "families\$($family.id).html") (PageShell $family.name $body "../") # Write the prepared text using the agreed UTF-8 encoding.
} # Complete the work for the current scientific family before moving to the next item.

foreach ($algorithm in @($catalog.algorithms)) { # Process the current algorithm descriptor before advancing the input collection.
    $apiExample = # Set the api example for the operations that follow.
        Get-MarkdownApiExample ([string]$algorithm.page) # Compute the value assigned to the api example.

    $apiExampleHtml = # Retain the api example html for rendering or validation.
        Html $apiExample # Compute the value assigned to the api example html.

    $doxygenPageFile = # Set the doxygen page file for the operations that follow.
        Get-DoxygenPageFile ([string]$algorithm.page) # Compute the value assigned to the doxygen page file.

    $doxygenHref = # Set the doxygen href for the operations that follow.
        "../api/" + $doxygenPageFile # Compute the value assigned to the doxygen href.

    # The following notes describe lines inside the literal template.
    # Template line 1. Label the following section in the document outline.
    # Template line 2. Begin a visually grouped documentation section.
    # Template line 3. Label the following section in the document outline.
    # Template line 4. Provide the explanatory or navigation text associated with the surrounding section.
    # Template line 5. Close the current content group before emitting the next section or entry.
    # Template line 6. Begin a visually grouped documentation section.
    # Template line 7. Label the following section in the document outline.
    # Template line 8. Provide the explanatory or navigation text associated with the surrounding section.
    # Template line 12. Close the current content group before emitting the next section or entry.
    # Template line 13. Begin a visually grouped documentation section.
    # Template line 14. Provide the explanatory or navigation text associated with the surrounding section.
    # Template line 15. Begin a visually grouped documentation section.
    # Template line 16. Begin a visually grouped documentation section.
    # Template line 17. Provide the explanatory or navigation text associated with the surrounding section.
    # Template line 18. Provide the explanatory or navigation text associated with the surrounding section.
    # Template line 19. Close the current content group before emitting the next section or entry.
    # Template line 20. Begin a visually grouped documentation section.
    # Template line 21. Provide the explanatory or navigation text associated with the surrounding section.
    # Template line 22. Provide the explanatory or navigation text associated with the surrounding section.
    # Template line 23. Close the current content group before emitting the next section or entry.
    # Template line 24. Begin a visually grouped documentation section.
    # Template line 25. Begin a visually grouped documentation section.
    # Template line 26. Label the following section in the document outline.
    # Template line 27. Label the following section in the document outline.
    # Template line 28. Label the following section in the document outline.
    # Template line 29. Label the following section in the document outline.
    # Template line 30. Label the following section in the document outline.
    # Template line 31. Label the following section in the document outline.
    # Template line 32. Provide the explanatory or navigation text associated with the surrounding section.
    # Template line 33. Provide the explanatory or navigation text associated with the surrounding section.
    # Template line 34. Provide the explanatory or navigation text associated with the surrounding section.
    # Template line 35. Close the current content group before emitting the next section or entry.
    # Template line 0. Start the literal template consumed by the page or report generator.
    # Template line 9. Render the class field alongside the associated catalog entry.
    # Template line 10. Render the family field alongside the associated catalog entry.
    # Template line 11. Render the source field alongside the associated catalog entry.
    # Template line 36. Close the literal template without adding characters to its rendered content.
    $body = @"
<h1>$(Html $algorithm.name)</h1>
<div class="section">
<h2>General description</h2>
<p>$(Html $algorithm.implementation)</p>
</div>
<div class="section">
<h2>Technical specifications</h2>
<p><strong>Stable factory ID:</strong> <code>$(Html $algorithm.id)</code><br>
<strong>Class:</strong> <code>$(Html $algorithm.class)</code><br>
<strong>Family:</strong> $(Html $algorithm.family)<br>
<strong>Source:</strong> <code>$(Html $algorithm.sourcePath)</code></p>
</div>
<div class="section"><h2>Complexity</h2>
<p><strong>Time:</strong> $(Html $algorithm.time)<br><strong>Space:</strong> $(Html $algorithm.space)</p></div>
<div class="section"><h2>Applicability</h2><p>$(Html $algorithm.applicability)</p></div>
<div class="section"><h2>Detailed operation</h2>
<p>This catalog page is the concise algorithm overview. The canonical scientific page contains the complete step-by-step operation, parameter semantics, mathematical derivation, assumptions, convergence qualifications and bibliography.</p>
<p><a class="science-link" href="$doxygenHref"><strong>Open the full scientific documentation</strong></a></p>
</div>
<div class="section"><h2>Parameters</h2>
<p>Generic stopping, callbacks, deterministic randomization and cancellation are common. Exact method-specific parameters, defaults and domain-composition requirements are maintained in the canonical scientific page and generated API.</p>
<p><a href="$doxygenHref">Open parameter documentation and API details.</a></p>
</div>
<div class="section"><h2>API example</h2><pre><code>$apiExampleHtml</code></pre></div>
<div class="section">
<h2>Mathematical details</h2>
<h3>Problem formulation</h3><div class="math">\[$(Html ([string]$algorithm.problem))\]</div>
<h3>Update equations / iterations</h3><div class="math">\[$(Html ([string]$algorithm.update))\]</div>
<h3>Assumptions</h3><p>$(Html $algorithm.assumptions)</p>
<h3>Convergence conditions</h3><p>$(Html $algorithm.convergence)</p>
<h3>Scientific references</h3>
<p>$(Html $algorithm.publication)</p>
<p><strong>Principal catalog DOI:</strong> <a href="https://doi.org/$(Html $algorithm.doi)"><code>$(Html $algorithm.doi)</code></a></p>
<p><a href="$doxygenHref">Open the complete bibliography, provenance and convergence notes.</a></p>
</div>
"@

    Write-Utf8 (Join-Path $site "algorithms\$($algorithm.id).html") (PageShell $algorithm.name $body "../") # Write the prepared text using the agreed UTF-8 encoding.
} # Complete the work for the current algorithm descriptor before moving to the next item.

$doxygen = # Set the doxygen for the operations that follow.
    Get-Command doxygen -ErrorAction SilentlyContinue # Compute the value assigned to the doxygen.

if ($null -eq $doxygen) { # Choose this path based on whether the optional input is available.
    if (-not $SkipDoxygenIfUnavailable) { # Check the stated validation precondition.
        throw "Doxygen is not installed. Run tools/Install-Doxygen.ps1 or pass -SkipDoxygenIfUnavailable." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    New-Item -ItemType Directory -Force -Path (Join-Path $site "api") | Out-Null # Prepare the requested file or directory before consumers access it.
    Write-Utf8 (Join-Path $site "api\index.html") (PageShell "API unavailable" "<h1>Generated API</h1><p>Doxygen was not available during this local build.</p>" "../") # Write the prepared text using the agreed UTF-8 encoding.
} # Complete the actions selected by whether the optional input is available.
else { # Use the fallback path when none of the preceding conditions holds.
    $doxygenBuildLog = # Set the doxygen build log for the operations that follow.
        Join-Path $Root "Documentation\doxygen-build.log" # Resolve the child location relative to the selected base path.

    if (Test-Path -LiteralPath $doxygenBuildLog) { # Choose this path based on the path existence check.
        Remove-Item -LiteralPath $doxygenBuildLog -Force # Remove the selected generated item as part of this script operation.
    } # Complete the actions selected by the path existence check.

    $doxygenOutput = @() # Set the doxygen output for the operations that follow.

    Push-Location (Join-Path $Root "docs") # Use the selected checkout as the base for relative paths in this operation.
    try { # Keep this operation under the cleanup that follows.
        & $doxygen.Source "Doxyfile" 2>&1 | # Pass the selected output into the pipeline ending in Out-Host.
            Tee-Object -Variable doxygenOutput | # Invoke Tee-Object with the inputs selected on this path.
            Out-Host # Invoke Out-Host with the inputs selected on this path.

        $doxygenExitCode = $LASTEXITCODE # Set the doxygen exit code for the operations that follow.
    } # Finish this protected step before applying the associated handlers.
    finally { # Run cleanup after either success or failure.
        Pop-Location # Restore the calling location after the checkout-scoped operation.
    } # Finish cleanup before control returns to the caller.

    $doxygenText = # Retain the doxygen text for rendering or validation.
        @($doxygenOutput | # Compute the value assigned to the doxygen text.
          ForEach-Object { [string]$_ }) # Apply the following mapping to each pipeline input.

    [System.IO.File]::WriteAllLines( # Run the WriteAllLines operation using the supplied arguments.
        $doxygenBuildLog, # Pass this argument to WriteAllLines as part of the current transformation.
        $doxygenText, # Pass this argument to WriteAllLines as part of the current transformation.
        [System.Text.UTF8Encoding]::new($false)) # Run the new operation using the supplied arguments.

    $doxygenDiagnostics = # Set the doxygen diagnostics for the operations that follow.
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            $doxygenText | # Pass the selected output into the pipeline ending in Where-Object.
            Where-Object { # Keep only the entries matching the following predicate.
                $_ -match '(?i)(^|:\s)(warning|error):' # Preserve this literal text as an input to the generated or checked content.
            } # Complete the work in this scope before continuing the enclosing operation.
        ) # Finish collecting the inputs for the next operation.

    if ($doxygenExitCode -ne 0) { # Report the renderer's fatal diagnostics before stopping the build.
        $warningsLog = Join-Path $Root 'docs/doxygen-warnings.log' # Locate the warning output redirected by the Doxyfile.
        if (Test-Path -LiteralPath $warningsLog) { # The renderer may exit before creating its warning file.
            Get-Content -LiteralPath $warningsLog | Out-Host # Preserve the specific warnings in CI logs.
        } # The standard output log is available regardless of the warning file.
        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "Doxygen build failed with exit code {0}. See {1}" -f # Fill the placeholders using the values supplied on the following lines.
            $doxygenExitCode, # Provide this entry in the order expected by the consumer.
            $doxygenBuildLog) # Finish evaluating the enclosed input before the next operation.
    } # Continue only if this validation guard passes.

    if ($doxygenDiagnostics.Count -gt 0) { # Check the number of matching entries before using the result.
        throw ( # Fail when the result count does not meet the contract.
            "Doxygen emitted diagnostics despite a zero exit code. See {0}" -f # Fill the placeholders using the values supplied on the following lines.
            $doxygenBuildLog) # Finish evaluating the enclosed input before the next operation.
    } # Continue only with the expected number of matches.

    $doxygenHtml = # Retain the doxygen html for rendering or validation.
        Join-Path $Root "Documentation\doxygen\html" # Resolve the child location relative to the selected base path.

    if (-not (Test-Path $doxygenHtml)) { # Check that the required path exists before accessing it.
        throw "Doxygen did not produce Documentation/doxygen/html." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    Copy-Item $doxygenHtml (Join-Path $site "api") -Recurse -Force # Stage a copy of the input artifact for the next build or validation step.
} # Finish the condition-dependent work before resuming the surrounding operation.

& (Join-Path $Root "docs\Build-SimulatedAnnealingCoolingDocumentation.ps1") -Root $Root -Site $site # Supply the site value to the operation.
& (Join-Path $Root "docs\Build-ThresholdAcceptingScheduleDocumentation.ps1") -Root $Root -Site $site # Supply the site value to the operation.
& (Join-Path $Root "docs\Build-AcceptanceBasedTrajectoryDocumentation.ps1") -Root $Root -Site $site # Supply the site value to the operation.
& (Join-Path $Root "docs\Build-TabuSearchAdvancedDocumentation.ps1") -Root $Root -Site $site # Supply the site value to the operation.
& (Join-Path $Root "docs\Build-PsoTopologyDocumentation.ps1") -Root $Root -Site $site # Supply the site value to the operation.
& (Join-Path $Root "docs\Build-AdvancedVariableNeighborhoodDocumentation.ps1") -Root $Root -Site $site # Supply the site value to the operation.
& (Join-Path $Root "docs\Build-PathRelinkingStrategyDocumentation.ps1") -Root $Root -Site $site # Supply the site value to the operation.
& (Join-Path $Root "docs\Build-AdvancedIteratedGreedyDocumentation.ps1") -Root $Root -Site $site # Supply the site value to the operation.
& (Join-Path $Root "docs\Build-LargeNeighborhoodSearchDocumentation.ps1") -Root $Root -Site $site # Supply the site value to the operation.
& (Join-Path $Root "docs\Build-AdaptiveLargeNeighborhoodSearchDocumentation.ps1") -Root $Root -Site $site # Supply the site value to the operation.
& (Join-Path $Root "docs\Build-AdvancedAdaptiveLargeNeighborhoodSearchDocumentation.ps1") -Root $Root -Site $site # Supply the site value to the operation.
& (Join-Path $Root "docs\Build-AdvancedScatterSearchDocumentation.ps1") -Root $Root -Site $site # Supply the site value to the operation.
& (Join-Path $Root "docs\Build-AdvancedGeneticAlgorithmDocumentation.ps1") -Root $Root -Site $site # Supply the site value to the operation.
& (Join-Path $Root "docs\Build-MemeticAlgorithmDocumentation.ps1") -Root $Root -Site $site # Supply the site value to the operation.
& (Join-Path $Root "docs\Build-AdvancedAntColonyDocumentation.ps1") -Root $Root -Site $site # Supply the site value to the operation.
& (Join-Path $Root "docs\Build-CmaEsDocumentation.ps1") -Root $Root -Site $site # Supply the site value to the operation.
# Inject the project favicon into every generated HTML page, including Doxygen output.
$allHtmlPages = Get-ChildItem -LiteralPath $site -Recurse -Filter "*.html" -File # Set the all html pages for the operations that follow.
foreach ($htmlPage in $allHtmlPages) { # Handle each entry in the supplied collection before moving to the next one.
    $htmlText = [System.IO.File]::ReadAllText($htmlPage.FullName, [System.Text.Encoding]::UTF8) # Retain the html text for rendering or validation.
    if (-not $htmlText.Contains('metaheuristicsplatform-favicon.svg')) { # Choose this path based on the expected content check.
        $relativeFile = $htmlPage.FullName.Substring($site.Length).TrimStart('\','/') # Set the relative file for the operations that follow.
        $depth = ([regex]::Matches($relativeFile, '[\\/]').Count) # Set the depth for the operations that follow.
        $prefix = "" # Set the prefix for the operations that follow.
        for ($i = 0; $i -lt $depth; $i++) { $prefix += "../" } # Accumulate this contribution in the prefix.
        $iconTag = '<link rel="icon" type="image/svg+xml" href="' + $prefix + 'assets/metaheuristicsplatform-favicon.svg">' # Set the icon tag for the operations that follow.
        $htmlText = $htmlText.Replace('</head>', $iconTag + "`n</head>") # Retain the html text for rendering or validation.
        Write-Utf8 $htmlPage.FullName $htmlText # Write the prepared text using the agreed UTF-8 encoding.
    } # Complete the actions selected by the expected content check.
} # Finish the per-entry work before advancing the enumeration.

& (Join-Path $Root "docs\Test-RenderedPortalQuality.ps1") -Root $Root -Site $site # Supply the site value to the operation.
& (Join-Path $Root "docs\Test-TextEncoding.ps1") -Root $Root -AdditionalPath $site # Supply the site value to the operation.
& (Join-Path $Root "docs\Test-DocumentationLinks.ps1") -Root $Root # Supply the root value to the operation.

Write-Host "" # Emit the operation status to the runner log.
Write-Host "MetaheuristicsPlatform documentation successfully built and validated." -ForegroundColor Green # Emit the operation status to the runner log.
Write-Host "Portal: $site" # Emit the operation status to the runner log.
Write-Host "Algorithms: $(@($catalog.algorithms).Count)" # Emit the operation status to the runner log.
Write-Host "Families: $(@($catalog.families).Count)" # Emit the operation status to the runner log.
