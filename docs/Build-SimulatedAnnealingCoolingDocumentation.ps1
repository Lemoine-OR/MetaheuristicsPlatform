[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot), # Default source lookup to the repository containing the script.
    [string]$Site = (Join-Path (Split-Path -Parent $PSScriptRoot) "Documentation\site") # Default generated site output to the repository's documentation directory.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Html([string]$value) { # Encode data before inserting it into HTML.
    return [System.Net.WebUtility]::HtmlEncode($value) # Return the stated value or end the helper on this control path.
} # Keep the HTML encoding local to this helper.

function Write-Utf8([string]$path, [string]$content) { # Define the text writer shared by the generated artifacts.
    $directory = Split-Path -Parent $path # Resolve the directory for the file operation that follows.
    if ($directory -and -not (Test-Path -LiteralPath $directory)) { # Choose this path based on the path existence check.
        New-Item -ItemType Directory -Force -Path $directory | Out-Null # Prepare the requested file or directory before consumers access it.
    } # Complete the actions selected by the path existence check.

    [System.IO.File]::WriteAllText( # Write the complete generated content to its destination.
        $path, # Supply the already resolved file path to the read operation.
        $content, # Pass this argument to WriteAllText as part of the current transformation.
        (New-Object System.Text.UTF8Encoding($false))) # Pass this argument to WriteAllText as part of the current transformation.
} # Finish writing the generated text before continuing with downstream checks.

$catalogPath = # Resolve the catalog path before reading its records.
    Join-Path $Root "docs\sa-cooling-catalog.json" # Resolve the child location relative to the selected base path.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    Get-Content -LiteralPath $catalogPath -Raw -Encoding UTF8 | # Load the specified input for the parsing or validation that follows.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entries = @($catalog.entries) # Collect the entries for the next processing step.
$implementedCount = @( # Keep the count for the later report or validation condition.
    $entries | # Pass the selected output into the pipeline ending in Where-Object.
    Where-Object availability -eq "implemented" # Keep only the entries matching the following predicate.
).Count # Read the resulting count to check or report the collected entries.
$reviewedCount = @( # Keep the count for the later report or validation condition.
    $entries | # Pass the selected output into the pipeline ending in Where-Object.
    Where-Object availability -eq "reviewed-composite" # Keep only the entries matching the following predicate.
).Count # Read the resulting count to check or report the collected entries.

$componentDirectory = # Resolve the destination for generated component documentation.
    Join-Path $Site "components" # Place component pages under the generated site root.
New-Item -ItemType Directory -Force -Path $componentDirectory | Out-Null # Prepare the requested file or directory before consumers access it.

Copy-Item <# Stage the source artifact at the destination expected by downstream consumers. #> <# Stage a copy of the input artifact for the next build or validation step. #> `
    -LiteralPath $catalogPath <# Use this path literally so metacharacters do not change the selected input. #> `
    -Destination (Join-Path $Site "sa-cooling-catalog.json") <# Resolve the path from the specified base and child location. #> <# Place the output in this explicit destination. #> `
    -Force # Allow this operation to proceed when the expected destination already exists.

$cards = New-Object System.Collections.Generic.List[string] # Accumulate rendered cards before composing the page.

foreach ($entry in $entries) { # Process the current catalog entry before advancing the input collection.
    $status = # Set the status for the operations that follow.
        if ([string]$entry.availability -eq "implemented") { # Apply this part of the workflow only when its input or state condition holds.
            "implemented" # Supply the text value, expanding the interpolated fields as required.
        } # Return to the common path after the condition-dependent work.
        else { # Use the fallback path when none of the preceding conditions holds.
            "reviewed composite" # Supply the text value, expanding the interpolated fields as required.
        } # Finish the condition-dependent work before resuming the surrounding operation.

    $doi = # Set the doi for the operations that follow.
        if ([string]::IsNullOrWhiteSpace([string]$entry.doi)) { # Choose this path based on whether the required text is present.
            "" # Supply the text value, expanding the interpolated fields as required.
        } # Complete the actions selected by whether the required text is present.
        else { # Use the fallback path when none of the preceding conditions holds.
            "<br><strong>DOI:</strong> <code>$(Html ([string]$entry.doi))</code>" # Supply the text value, expanding the interpolated fields as required.
        } # Finish the condition-dependent work before resuming the surrounding operation.

    $formulaMode = # Set the formula mode for the operations that follow.
        [string]$entry.formulaMode # Compute the value assigned to the formula mode.

    $formulaBlock = # Set the formula block for the operations that follow.
        switch ($formulaMode) { # Compute the value assigned to the formula block.
            "math" { # Select the commands for this explicit case.
                '<div class="math">\[' + # Supply this markup fragment to the generated document.
                (Html ([string]$entry.formula)) + # Add this contribution to the accumulated value or output.
                '\]</div>' # Add this contribution to the accumulated value or output.
            } # Finish producing the outcome of this selected case.

            "prose" { # Select the commands for this explicit case.
                '<div class="formula-note"><strong>Scientific model:</strong> ' + # Supply this markup fragment to the generated document.
                (Html ([string]$entry.formula)) + # Add this contribution to the accumulated value or output.
                '</div>' # Supply this markup fragment to the generated document.
            } # Finish producing the outcome of this selected case.

            default { # Begin the work controlled by the preceding condition or operation.
                throw "Unsupported formulaMode '$formulaMode' for '$($entry.id)'." # Supply the text value, expanding the interpolated fields as required.
            } # Finish producing the outcome of this selected case.
        } # Complete the work in this scope before continuing the enclosing operation.
    # The following notes describe lines inside the literal template.
    # Markup line 1. Wrap the content associated with one catalog entry.
    # Markup line 2. Label the following section in the document outline.
    # Markup line 9. Display the stable catalog key alongside its description.
    # The following notes describe lines inside the literal template.
    # Template line 4. Wrap the generated content in the layout container used by this section.
    # Template line 7. Insert the computed fragment at this location in the generated output.
    # Template line 8. Close the current content group before emitting the next section or entry.
    # Template line 10. Close the current content group before emitting the next section or entry.
    # Template line 0. Start the literal template consumed by the page or report generator.
    # Template line 3. Insert the formula markup prepared for the selected entry.
    # Template line 5. Render the scope field alongside the associated catalog entry.
    # Template line 6. Render the parameters field alongside the associated catalog entry.
    $cards.Add(@"
<div class="card">
<h3>$(Html ([string]$entry.name)) <span class="badge">$(Html $status)</span></h3>
$formulaBlock
<div class="meta">
<strong>Scope:</strong> $(Html ([string]$entry.scope))<br>
<strong>Parameters:</strong> $(Html ([string]$entry.parameters))<br>
$(Html ([string]$entry.reference))$doi
</div>
<span class="id">$(Html ([string]$entry.id))</span>
</div>
"@) # Finish evaluating the enclosed input before the next operation.
} # Complete the work for the current catalog entry before moving to the next item.

# The following notes describe lines inside the literal template.
# Markup line 1. Select standards-mode HTML rendering.
# Markup line 2. Declare the root element and the generated document language.
# Markup line 3. Begin the metadata and dependency declarations.
# Markup line 4. Declare the character encoding used for citations and formulas.
# Markup line 5. Scale the page for the reader's device width.
# Markup line 7. Load the documentation site's shared presentation rules.
# Markup line 8. Begin the page-level renderer setup.
# Markup line 9. Configure the delimiters the renderer recognizes as inline mathematics.
# Markup line 10. Finish the renderer setup before rendering the content.
# Markup line 11. Load the formula renderer without blocking parsing of the page.
# Markup line 12. Finish the document metadata before the visible page.
# Markup line 13. Begin the visible page.
# Markup line 14. Group site identity and navigation at the top of the page.
# Markup line 15. Provide the branded link back to the documentation home page.
# Markup line 16. Group the links used to navigate the documentation site.
# Markup line 17. Provide this destination as a navigation link.
# Markup line 18. Provide this destination as a navigation link.
# Markup line 19. Provide this destination as a navigation link.
# Markup line 20. Provide this destination as a navigation link.
# Markup line 21. Provide this destination as a navigation link.
# Markup line 22. Close the navigation link group.
# Markup line 23. Close the header wrapper before the primary content.
# Markup line 24. Begin the primary documentation content.
# Markup line 25. Label the following section in the document outline.
# Markup line 27. Begin a visually grouped documentation section.
# Markup line 28. Label the following section in the document outline.
# Markup line 31. Lay out the generated cards in the site grid.
# Markup line 32. Place the prepared component cards into the page in their existing order.
# Markup line 34. Begin a visually grouped documentation section.
# Markup line 35. Label the following section in the document outline.
# Markup line 38. Finish the main documentation sections.
# Markup line 39. Add the shared site attribution after the documentation content.
# Markup line 40. Close the visible page after its content has been emitted.
# The following notes describe lines inside the literal template.
# Template line 6. Set the document title presented by the browser.
# Template line 26. Provide the explanatory or navigation text associated with the surrounding section.
# Template line 29. Provide the explanatory or navigation text associated with the surrounding section.
# Template line 30. Close the current content group before emitting the next section or entry.
# Template line 33. Close the current content group before emitting the next section or entry.
# Template line 36. Provide the explanatory or navigation text associated with the surrounding section.
# Template line 37. Close the current content group before emitting the next section or entry.
# Template line 0. Start the literal template consumed by the page or report generator.
# Template line 41. Close the literal template without adding characters to its rendered content.
$page = @"
<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<title>SA Scientific Cooling Catalog &middot; MetaheuristicsPlatform</title>
<link rel="stylesheet" href="../assets/site.css">
<script>
window.MathJax = { tex: { inlineMath: [['\\(','\\)']], displayMath: [['\\[','\\]']] } };
</script>
<script defer src="https://cdn.jsdelivr.net/npm/mathjax@3.2.2/es5/tex-chtml.js"></script>
</head>
<body>
<header><div class="wrap">
<div class="brand"><a href="../index.html"><img src="../assets/metaheuristicsplatform-logo.svg" alt="MetaheuristicsPlatform"></a></div>
<nav>
<a href="../index.html">Home</a>
<a href="../index.html#algorithms">Algorithms</a>
<a href="../index.html#families">Families</a>
<a href="../api/index.html">API</a>
<a href="https://github.com/Lemoine-OR/MetaheuristicsPlatform">GitHub</a>
</nav>
</div></header>
<main class="wrap">
<h1>Simulated Annealing Scientific Cooling Catalog</h1>
<p>The scientific cooling catalog introduced in v0.20.0 separates executable temperature laws from broader annealing controllers. The catalog contains <strong>$implementedCount executable schedules</strong> and <strong>$reviewedCount reviewed composite controllers</strong>.</p>
<div class="section">
<h2>Scientific contract</h2>
<p>A temperature formula extracted from FSA, VFSR/ASA, GSA or another composite annealing method is explicitly identified as a component when the rest of the published method is not implemented. Statistical schedules use allocation-free level statistics only when required.</p>
</div>
<div class="grid">
$($cards -join "`n")
</div>
<div class="section">
<h2>Machine-readable catalog</h2>
<p><a href="../sa-cooling-catalog.json">Open <code>sa-cooling-catalog.json</code></a></p>
</div>
</main>
<footer><div class="wrap">MetaheuristicsPlatform &middot; Lemoine-OR Algorithms &middot; Clean. Scientific. Open.</div></footer>
</body></html>
"@

$componentPage = # Retain the component page for rendering or validation.
    Join-Path $componentDirectory "simulated-annealing-cooling-schedules.html" # Resolve the child location relative to the selected base path.
Write-Utf8 $componentPage $page # Write the prepared text using the agreed UTF-8 encoding.

$homePath = # Locate the generated home page before inspecting or updating its links.
    Join-Path $Site "index.html" # Use the generated site root to locate the home page.

if (-not (Test-Path -LiteralPath $homePath)) { # Check that the required path exists before accessing it.
    throw "SA cooling documentation: generated home page is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$homeContent = # Hold the home page text while updating its navigation.
    [System.IO.File]::ReadAllText($homePath) # Compute the value assigned to the home content.

# The following notes describe lines inside the literal template.
# Markup line 1. Label the following section in the document outline.
# Markup line 2. Lay out the generated cards in the site grid.
# Markup line 3. Wrap the content associated with one catalog entry.
# Markup line 4. Label the following section in the document outline.
# Markup line 6. Display the stable catalog key alongside its description.
# The following notes describe lines inside the literal template.
# Template line 5. Wrap the generated content in the layout container used by this section.
# Template line 7. Close the current content group before emitting the next section or entry.
# Template line 8. Close the current content group before emitting the next section or entry.
# Template line 0. Start the literal template consumed by the page or report generator.
# Template line 9. Close the literal template without adding characters to its rendered content.
$homeSection = @"
<h2 id="components">Scientific components</h2>
<div class="grid">
<div class="card">
<h3><a href="components/simulated-annealing-cooling-schedules.html">Simulated Annealing Scientific Cooling Catalog</a></h3>
<div class="meta">$implementedCount executable schedules &middot; $reviewedCount reviewed composite controllers &middot; literature-backed formulas, assumptions and scope</div>
<span class="id">sa.cooling.*</span>
</div>
</div>
"@

if (-not $homeContent.Contains("</main>")) { # Check that this source or generated artifact contains the required marker.
    throw "SA cooling documentation: unable to inject the component panel into generated home page." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$homeContent = # Hold the home page text while updating its navigation.
    $homeContent.Replace( # Compute the value assigned to the home content.
        "</main>", # Supply this markup fragment to the generated document.
        $homeSection + "`n</main>") # Pass this argument to Replace as part of the current transformation.
Write-Utf8 $homePath $homeContent # Write the prepared text using the agreed UTF-8 encoding.

$saPath = # Resolve the sa path for the file operation that follows.
    Join-Path $Site "algorithms\simulated-annealing-metropolis.html" # Resolve the child location relative to the selected base path.

if (-not (Test-Path -LiteralPath $saPath)) { # Check that the required path exists before accessing it.
    throw "SA cooling documentation: generated Simulated Annealing page is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$saPage = # Retain the sa page for rendering or validation.
    [System.IO.File]::ReadAllText($saPath) # Compute the value assigned to the sa page.

# The following notes describe lines inside the literal template.
# Markup line 1. Begin a visually grouped documentation section.
# Markup line 2. Label the following section in the document outline.
# The following notes describe lines inside the literal template.
# Template line 3. Provide the explanatory or navigation text associated with the surrounding section.
# Template line 4. Provide the explanatory or navigation text associated with the surrounding section.
# Template line 5. Close the current content group before emitting the next section or entry.
# Template line 0. Start the literal template consumed by the page or report generator.
# Template line 6. Close the literal template without adding characters to its rendered content.
$saSection = @"
<div class="section">
<h2>Scientific cooling catalog</h2>
<p>Since v0.20.0, the SA engine exposes <strong>$implementedCount built-in executable schedules</strong>, including deterministic, logarithmic, fast, dimension-dependent, generalized and statistical/adaptive laws. Broader controllers are reviewed without being reduced to scientifically misleading scalar approximations.</p>
<p><a href="../components/simulated-annealing-cooling-schedules.html"><strong>Open the complete Simulated Annealing Scientific Cooling Catalog</strong></a></p>
</div>
"@

if (-not $saPage.Contains("</main>")) { # Check that this source or generated artifact contains the required marker.
    throw "SA cooling documentation: unable to inject the cooling link into generated SA page." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$saPage = # Retain the sa page for rendering or validation.
    $saPage.Replace( # Compute the value assigned to the sa page.
        "</main>", # Supply this markup fragment to the generated document.
        $saSection + "`n</main>") # Pass this argument to Replace as part of the current transformation.
Write-Utf8 $saPath $saPage # Write the prepared text using the agreed UTF-8 encoding.

Write-Host ( # Emit the operation status to the runner log.
    "SA cooling documentation generated: {0} executable schedules, {1} reviewed-composite controllers." -f # Fill the placeholders using the values supplied on the following lines.
    $implementedCount, # Provide this entry in the order expected by the consumer.
    $reviewedCount) -ForegroundColor Green # Format the status message for console output.
