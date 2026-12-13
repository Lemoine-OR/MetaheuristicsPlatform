[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot), # Default source lookup to the repository containing the script.
    [string]$Site = (Join-Path (Split-Path -Parent $PSScriptRoot) "Documentation\site") # Default generated site output to the repository's documentation directory.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Html([string]$Value) { # Encode data before inserting it into HTML.
    return [System.Net.WebUtility]::HtmlEncode($Value) # Return the stated value or end the helper on this control path.
} # Keep the HTML encoding local to this helper.

function Write-Utf8( # Declare the inputs for the Write-Utf8 helper.
    [string]$Path, # Provide this entry in the order expected by the consumer.
    [string]$Content) { # Begin the work controlled by the preceding condition or operation.

    $directory = Split-Path -Parent $Path # Resolve the directory for the file operation that follows.

    if ($directory -and -not (Test-Path -LiteralPath $directory)) { # Choose this path based on the path existence check.
        New-Item -ItemType Directory -Force -Path $directory | Out-Null # Prepare the requested file or directory before consumers access it.
    } # Complete the actions selected by the path existence check.

    [System.IO.File]::WriteAllText( # Write the complete generated content to its destination.
        $Path, # Pass this argument to WriteAllText as part of the current transformation.
        $Content, # Pass this argument to WriteAllText as part of the current transformation.
        [System.Text.UTF8Encoding]::new($false)) # Run the new operation using the supplied arguments.
} # Finish writing the generated text before continuing with downstream checks.

$catalogPath = # Resolve the catalog path before reading its records.
    Join-Path $Root "docs\path-relinking-strategy-catalog.json" # Resolve the child location relative to the selected base path.

if (-not (Test-Path -LiteralPath $catalogPath)) { # Check that the required path exists before accessing it.
    throw "Path Relinking documentation: strategy catalog is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $catalogPath, # Supply the path to the catalog used by this check.
        [System.Text.Encoding]::UTF8) | # Pass this argument to ReadAllText as part of the current transformation.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$componentDirectory = # Resolve the destination for generated component documentation.
    Join-Path $Site "components" # Place component pages under the generated site root.

New-Item <# Prepare the requested file or directory before consumers access it. #> `
    -ItemType Directory <# Supply the item type option for this command. #> `
    -Force <# Allow this operation to proceed when the expected destination already exists. #> `
    -Path $componentDirectory | # Use this path as the location for the file operation.
    Out-Null # Discard the success output so only the operation side effect remains.

Copy-Item <# Stage the source artifact at the destination expected by downstream consumers. #> <# Stage a copy of the input artifact for the next build or validation step. #> `
    -LiteralPath $catalogPath <# Use this path literally so metacharacters do not change the selected input. #> `
    -Destination (Join-Path $Site "path-relinking-strategy-catalog.json") <# Resolve the path from the specified base and child location. #> <# Place the output in this explicit destination. #> `
    -Force # Allow this operation to proceed when the expected destination already exists.

$cards = # Accumulate rendered cards before composing the page.
    New-Object System.Collections.Generic.List[string] # Compute the value assigned to the cards.

foreach ($entry in @($catalog.implemented)) { # Process the current catalog entry before advancing the input collection.
    $formula = Html ([string]$entry.formula) # Set the formula for the operations that follow.
    $formulaMode = [string]$entry.formulaMode # Set the formula mode for the operations that follow.

    $formulaHtml = # Retain the formula html for rendering or validation.
        switch ($formulaMode) { # Compute the value assigned to the formula html.
            "math" { # Select the commands for this explicit case.
                '<div class="math">\[' + $formula + '\]</div>' # Supply this markup fragment to the generated document.
            } # Finish producing the outcome of this selected case.

            "prose" { # Select the commands for this explicit case.
                '<div class="formula-note">' + $formula + '</div>' # Supply this markup fragment to the generated document.
            } # Finish producing the outcome of this selected case.

            default { # Begin the work controlled by the preceding condition or operation.
                throw "Path Relinking documentation: unsupported formulaMode '$formulaMode' for '$($entry.id)'." # Supply the text value, expanding the interpolated fields as required.
            } # Finish producing the outcome of this selected case.
        } # Complete the work in this scope before continuing the enclosing operation.

    # The following notes describe lines inside the literal template.
    # Markup line 1. Wrap the content associated with one catalog entry.
    # Markup line 2. Label the following section in the document outline.
    # Markup line 5. Display the stable catalog key alongside its description.
    # The following notes describe lines inside the literal template.
    # Template line 3. Wrap the generated content in the layout container used by this section.
    # Template line 6. Close the current content group before emitting the next section or entry.
    # Template line 0. Start the literal template consumed by the page or report generator.
    # Template line 4. Insert the formula markup prepared for the selected entry.
    $cards.Add(@"
<div class="card">
<h3>$(Html ([string]$entry.name)) <span class="badge">implemented</span></h3>
<div class="meta">$(Html ([string]$entry.kind))</div>
$formulaHtml
<span class="id">$(Html ([string]$entry.id))</span>
</div>
"@) # Finish evaluating the enclosed input before the next operation.
} # Complete the work for the current catalog entry before moving to the next item.

foreach ($entry in @($catalog.reviewedDeferred)) { # Process the current catalog entry before advancing the input collection.
    $formula = Html ([string]$entry.formula) # Set the formula for the operations that follow.
    $formulaMode = [string]$entry.formulaMode # Set the formula mode for the operations that follow.

    $formulaHtml = # Retain the formula html for rendering or validation.
        switch ($formulaMode) { # Compute the value assigned to the formula html.
            "math" { # Select the commands for this explicit case.
                '<div class="math">\[' + $formula + '\]</div>' # Supply this markup fragment to the generated document.
            } # Finish producing the outcome of this selected case.

            "prose" { # Select the commands for this explicit case.
                '<div class="formula-note">' + $formula + '</div>' # Supply this markup fragment to the generated document.
            } # Finish producing the outcome of this selected case.

            default { # Begin the work controlled by the preceding condition or operation.
                throw "Path Relinking documentation: unsupported formulaMode '$formulaMode' for '$($entry.id)'." # Supply the text value, expanding the interpolated fields as required.
            } # Finish producing the outcome of this selected case.
        } # Complete the work in this scope before continuing the enclosing operation.

    # The following notes describe lines inside the literal template.
    # Markup line 1. Wrap the content associated with one catalog entry.
    # Markup line 2. Label the following section in the document outline.
    # Markup line 5. Display the stable catalog key alongside its description.
    # The following notes describe lines inside the literal template.
    # Template line 3. Wrap the generated content in the layout container used by this section.
    # Template line 6. Close the current content group before emitting the next section or entry.
    # Template line 0. Start the literal template consumed by the page or report generator.
    # Template line 4. Insert the formula markup prepared for the selected entry.
    $cards.Add(@"
<div class="card">
<h3>$(Html ([string]$entry.name)) <span class="badge">reviewed / deferred</span></h3>
<div class="meta">$(Html ([string]$entry.reason))</div>
$formulaHtml
<span class="id">$(Html ([string]$entry.id))</span>
</div>
"@) # Finish evaluating the enclosed input before the next operation.
} # Complete the work for the current catalog entry before moving to the next item.

$referenceLines = # Set the reference lines for the operations that follow.
    New-Object System.Collections.Generic.List[string] # Compute the value assigned to the reference lines.

foreach ($reference in @($catalog.references)) { # Handle each entry in the supplied collection before moving to the next one.
    $referenceLines.Add( # Add the prepared entry to the accumulated results.
        (Html ([string]$reference.publication)) + # Append this part to the expression assembled on the following line.
        " &middot; DOI: <code>" + # Add this contribution to the accumulated value or output.
        (Html ([string]$reference.doi)) + # Add this contribution to the accumulated value or output.
        "</code>") # Supply this markup fragment to the generated document.
} # Finish the per-entry work before advancing the enumeration.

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
# Markup line 27. Lay out the generated cards in the site grid.
# Markup line 28. Place the prepared component cards into the page in their existing order.
# Markup line 30. Begin a visually grouped documentation section.
# Markup line 31. Label the following section in the document outline.
# Markup line 35. Begin a visually grouped documentation section.
# Markup line 36. Label the following section in the document outline.
# Markup line 39. Finish the main documentation sections.
# Markup line 40. Add the shared site attribution after the documentation content.
# Markup line 41. Close the visible page after its content has been emitted.
# The following notes describe lines inside the literal template.
# Template line 6. Set the document title presented by the browser.
# Template line 26. Provide the explanatory or navigation text associated with the surrounding section.
# Template line 29. Close the current content group before emitting the next section or entry.
# Template line 32. Provide the explanatory or navigation text associated with the surrounding section.
# Template line 33. Provide the explanatory or navigation text associated with the surrounding section.
# Template line 34. Close the current content group before emitting the next section or entry.
# Template line 37. Provide the explanatory or navigation text associated with the surrounding section.
# Template line 38. Close the current content group before emitting the next section or entry.
# Template line 0. Start the literal template consumed by the page or report generator.
# Template line 42. Close the literal template without adding characters to its rendered content.
$page = @"
<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<title>Advanced Path Relinking Strategies &middot; MetaheuristicsPlatform</title>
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
<h1>Advanced Path Relinking Strategies</h1>
<p>Seven executable path-relinking strategies are available in v0.32.0, including generational Evolutionary Path Relinking over a bounded quality/diversity elite population.</p>
<div class="grid">
$($cards -join "`n")
</div>
<div class="section">
<h2>Scientific references</h2>
<p>$($referenceLines -join "<br>")</p>
<p><a href="../api/path_relinking_strategies.html"><strong>Open the complete scientific Doxygen page</strong></a></p>
</div>
<div class="section">
<h2>Machine-readable catalog</h2>
<p><a href="../path-relinking-strategy-catalog.json">Open <code>path-relinking-strategy-catalog.json</code></a></p>
</div>
</main>
<footer><div class="wrap">MetaheuristicsPlatform &middot; Lemoine-OR Algorithms &middot; Clean. Scientific. Open.</div></footer>
</body></html>
"@

$componentPage = # Retain the component page for rendering or validation.
    Join-Path $componentDirectory "path-relinking-strategies.html" # Resolve the child location relative to the selected base path.

Write-Utf8 $componentPage $page # Write the prepared text using the agreed UTF-8 encoding.

$homePath = # Locate the generated home page before inspecting or updating its links.
    Join-Path $Site "index.html" # Use the generated site root to locate the home page.

if (-not (Test-Path -LiteralPath $homePath)) { # Check that the required path exists before accessing it.
    throw "Path Relinking documentation: generated home page is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$homeContent = # Hold the home page text while updating its navigation.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $homePath, # Pass this argument to ReadAllText as part of the current transformation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

# The following notes describe lines inside the literal template.
# Markup line 1. Wrap the content associated with one catalog entry.
# Markup line 2. Label the following section in the document outline.
# Markup line 4. Display the stable catalog key alongside its description.
# The following notes describe lines inside the literal template.
# Template line 3. Wrap the generated content in the layout container used by this section.
# Template line 5. Close the current content group before emitting the next section or entry.
# Template line 0. Start the literal template consumed by the page or report generator.
# Template line 6. Close the literal template without adding characters to its rendered content.
$homeCard = @"
<div class="card">
<h3><a href="components/path-relinking-strategies.html">Advanced Path Relinking Strategies</a></h3>
<div class="meta">7 executable strategies &middot; forward / backward / back-and-forward / mixed &middot; truncation &middot; greedy-randomized RCL &middot; generational evolutionary PR</div>
<span class="id">pr.*</span>
</div>
"@

$componentsMarker = # Set the components marker for the operations that follow.
    '<h2 id="components">Scientific components</h2>' # Compute the value assigned to the components marker.

if ($homeContent.Contains( # Check the presence of the expected marker in the selected input.
    "components/path-relinking-strategies.html")) { # Identify the source or generated artifact consumed by this operation.
    # Idempotent no-op.
} # Complete the actions selected by the expected content check.
elseif ($homeContent.Contains($componentsMarker)) { # Choose this path based on the expected content check.
    $gridStart = # Locate the component grid within the target page.
        $homeContent.IndexOf( # Compute the value assigned to the grid start.
            '<div class="grid">', # Supply this markup fragment to the generated document.
            $homeContent.IndexOf($componentsMarker)) # Locate the marker used to anchor the next operation.

    if ($gridStart -lt 0) { # Check the stated validation precondition.
        throw "Path Relinking documentation: scientific-components grid is missing." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    $insertAt = # Compute the insertion point relative to the matched page structure.
        $gridStart + '<div class="grid">'.Length # Compute the value assigned to the insert at.

    $homeContent = # Hold the home page text while updating its navigation.
        $homeContent.Insert( # Compute the value assigned to the home content.
            $insertAt, # Pass this argument to Insert as part of the current transformation.
            "`n" + $homeCard) # Pass this argument to Insert as part of the current transformation.
} # Complete the actions selected by the expected content check.
else { # Use the fallback path when none of the preceding conditions holds.
    if (-not $homeContent.Contains("</main>")) { # Check that this source or generated artifact contains the required marker.
        throw "Path Relinking documentation: unable to inject Scientific components." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    # The following notes describe lines inside the literal template.
    # Markup line 1. Label the following section in the document outline.
    # Markup line 2. Lay out the generated cards in the site grid.
    # The following notes describe lines inside the literal template.
    # Template line 4. Close the current content group before emitting the next section or entry.
    # Template line 0. Start the literal template consumed by the page or report generator.
    # Template line 3. Insert the prepared content fragment into the generated page.
    # Template line 5. Close the literal template without adding characters to its rendered content.
    $newSection = @"
<h2 id="components">Scientific components</h2>
<div class="grid">
$homeCard
</div>
"@

    $homeContent = # Hold the home page text while updating its navigation.
        $homeContent.Replace( # Compute the value assigned to the home content.
            "</main>", # Supply this markup fragment to the generated document.
            $newSection + "`n</main>") # Pass this argument to Replace as part of the current transformation.
} # Finish the condition-dependent work before resuming the surrounding operation.

Write-Utf8 $homePath $homeContent # Write the prepared text using the agreed UTF-8 encoding.

$algorithmPath = # Resolve the algorithm path for the file operation that follows.
    Join-Path $Site "algorithms\grasp-path-relinking.html" # Resolve the child location relative to the selected base path.

if (-not (Test-Path -LiteralPath $algorithmPath)) { # Check that the required path exists before accessing it.
    throw "Path Relinking documentation: generated GRASP-PR algorithm page is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$algorithmContent = # Retain the algorithm content for rendering or validation.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $algorithmPath, # Pass this argument to ReadAllText as part of the current transformation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

if (-not $algorithmContent.Contains( # Check the presence of the expected marker in the selected input.
    "components/path-relinking-strategies.html")) { # Identify the source or generated artifact consumed by this operation.

    # The following notes describe lines inside the literal template.
    # Markup line 1. Begin a visually grouped documentation section.
    # Markup line 2. Label the following section in the document outline.
    # The following notes describe lines inside the literal template.
    # Template line 3. Provide the explanatory or navigation text associated with the surrounding section.
    # Template line 4. Close the current content group before emitting the next section or entry.
    # Template line 0. Start the literal template consumed by the page or report generator.
    # Template line 5. Close the literal template without adding characters to its rendered content.
    $section = @"
<div class="section">
<h2>Advanced Path Relinking strategy catalog</h2>
<p><a href="../components/path-relinking-strategies.html"><strong>Open the complete Advanced Path Relinking Strategies catalog</strong></a></p>
</div>
"@

    if (-not $algorithmContent.Contains("</main>")) { # Check that this source or generated artifact contains the required marker.
        throw "Path Relinking documentation: unable to inject strategy-catalog link into GRASP-PR page." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    $algorithmContent = # Retain the algorithm content for rendering or validation.
        $algorithmContent.Replace( # Compute the value assigned to the algorithm content.
            "</main>", # Supply this markup fragment to the generated document.
            $section + "`n</main>") # Pass this argument to Replace as part of the current transformation.

    Write-Utf8 $algorithmPath $algorithmContent # Write the prepared text using the agreed UTF-8 encoding.
} # Complete the actions selected by the expected content check.

Write-Host ( # Emit the operation status to the runner log.
    "Advanced Path Relinking component documentation generated: {0} executable, {1} reviewed/deferred." -f # Fill the placeholders using the values supplied on the following lines.
    @($catalog.implemented).Count, # Provide this entry in the order expected by the consumer.
    @($catalog.reviewedDeferred).Count # Read the resulting count to check or report the collected entries.
) -ForegroundColor Green # Format the status message for console output.