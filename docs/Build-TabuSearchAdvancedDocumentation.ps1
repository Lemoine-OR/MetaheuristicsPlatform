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

function Get-OptionalPropertyString( # Declare the inputs for the Get-OptionalPropertyString helper.
    [object]$Object, # Provide this entry in the order expected by the consumer.
    [string]$Name) { # Begin the work controlled by the preceding condition or operation.

    $property = $Object.PSObject.Properties[$Name] # Set the property for the operations that follow.

    if ($null -eq $property) { # Choose this path based on whether the optional input is available.
        return "" # Return the stated value or end the helper on this control path.
    } # Complete the actions selected by whether the optional input is available.

    return [string]$property.Value # Return the stated value or end the helper on this control path.
} # Return control to the caller after Get-OptionalPropertyString completes.

$catalogPath = # Resolve the catalog path before reading its records.
    Join-Path $Root "docs\ts-memory-control-catalog.json" # Resolve the child location relative to the selected base path.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    Get-Content -LiteralPath $catalogPath -Raw -Encoding UTF8 | # Load the specified input for the parsing or validation that follows.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entries = @($catalog.entries) # Collect the entries for the next processing step.

$implementedCount = # Keep the count for the later report or validation condition.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $entries | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object availability -eq "implemented" # Keep only the entries matching the following predicate.
    ).Count # Read the resulting count to check or report the collected entries.

$reviewedCount = # Keep the count for the later report or validation condition.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $entries | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object availability -eq "reviewed-composite" # Keep only the entries matching the following predicate.
    ).Count # Read the resulting count to check or report the collected entries.

$componentDirectory = # Resolve the destination for generated component documentation.
    Join-Path $Site "components" # Place component pages under the generated site root.

New-Item -ItemType Directory -Force -Path $componentDirectory | Out-Null # Prepare the requested file or directory before consumers access it.

Copy-Item <# Stage the source artifact at the destination expected by downstream consumers. #> <# Stage a copy of the input artifact for the next build or validation step. #> `
    -LiteralPath $catalogPath <# Use this path literally so metacharacters do not change the selected input. #> `
    -Destination (Join-Path $Site "ts-memory-control-catalog.json") <# Resolve the path from the specified base and child location. #> <# Place the output in this explicit destination. #> `
    -Force # Allow this operation to proceed when the expected destination already exists.

$cards = # Accumulate rendered cards before composing the page.
    New-Object System.Collections.Generic.List[string] # Compute the value assigned to the cards.

foreach ($entry in $entries) { # Process the current catalog entry before advancing the input collection.
    $status = # Set the status for the operations that follow.
        if ([string]$entry.availability -eq "implemented") { # Apply this part of the workflow only when its input or state condition holds.
            "implemented" # Supply the text value, expanding the interpolated fields as required.
        } # Return to the common path after the condition-dependent work.
        else { # Use the fallback path when none of the preceding conditions holds.
            "reviewed composite" # Supply the text value, expanding the interpolated fields as required.
        } # Finish the condition-dependent work before resuming the surrounding operation.

    $doiValue = # Set the doi value for the operations that follow.
        Get-OptionalPropertyString -Object $entry -Name "doi" # Compute the value assigned to the doi value.

    $doi = # Set the doi for the operations that follow.
        if ([string]::IsNullOrWhiteSpace($doiValue)) { # Choose this path based on whether the required text is present.
            "" # Supply the text value, expanding the interpolated fields as required.
        } # Complete the actions selected by whether the required text is present.
        else { # Use the fallback path when none of the preceding conditions holds.
            "<br><strong>DOI:</strong> <code>$(Html $doiValue)</code>" # Supply the text value, expanding the interpolated fields as required.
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
    # Markup line 10. Display the stable catalog key alongside its description.
    # The following notes describe lines inside the literal template.
    # Template line 4. Wrap the generated content in the layout container used by this section.
    # Template line 8. Insert the computed fragment at this location in the generated output.
    # Template line 9. Close the current content group before emitting the next section or entry.
    # Template line 11. Close the current content group before emitting the next section or entry.
    # Template line 0. Start the literal template consumed by the page or report generator.
    # Template line 3. Insert the formula markup prepared for the selected entry.
    # Template line 5. Render the category field alongside the associated catalog entry.
    # Template line 6. Render the scope field alongside the associated catalog entry.
    # Template line 7. Render the complexity field alongside the associated catalog entry.
    $cards.Add(@"
<div class="card">
<h3>$(Html ([string]$entry.name)) <span class="badge">$(Html $status)</span></h3>
$formulaBlock
<div class="meta">
<strong>Category:</strong> $(Html ([string]$entry.category))<br>
<strong>Scope:</strong> $(Html ([string]$entry.scope))<br>
<strong>Complexity:</strong> $(Html ([string]$entry.complexity))<br>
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
<title>Tabu Search Memory and Reactive Control Catalog &middot; MetaheuristicsPlatform</title>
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
<h1>Tabu Search Memory and Reactive Control Catalog</h1>
<p>Introduced in v0.22.0, this catalog contains <strong>$implementedCount executable components</strong> and <strong>$reviewedCount reviewed advanced strategies</strong>. Reactive Tabu Search remains a distinct public algorithm with its own stable ID.</p>
<div class="section">
<h2>Scientific contract</h2>
<p>Short-term recency, longer-term frequency, configuration-repetition feedback, reactive tenure, intensification and diversification are documented separately. Domain-specific strategies such as strategic oscillation, influence memory and path relinking are reviewed without false scalar reductions.</p>
</div>
<div class="grid">
$($cards -join "`n")
</div>
<div class="section">
<h2>Machine-readable catalog</h2>
<p><a href="../ts-memory-control-catalog.json">Open <code>ts-memory-control-catalog.json</code></a></p>
</div>
</main>
<footer><div class="wrap">MetaheuristicsPlatform &middot; Lemoine-OR Algorithms &middot; Clean. Scientific. Open.</div></footer>
</body></html>
"@

$componentPage = # Retain the component page for rendering or validation.
    Join-Path $componentDirectory "tabu-search-memory-control-strategies.html" # Resolve the child location relative to the selected base path.

Write-Utf8 $componentPage $page # Write the prepared text using the agreed UTF-8 encoding.

$homePath = # Locate the generated home page before inspecting or updating its links.
    Join-Path $Site "index.html" # Use the generated site root to locate the home page.

if (-not (Test-Path -LiteralPath $homePath)) { # Check that the required path exists before accessing it.
    throw "Tabu Search advanced documentation: generated home page is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$homeContent = # Hold the home page text while updating its navigation.
    [System.IO.File]::ReadAllText($homePath) # Compute the value assigned to the home content.

# The following notes describe lines inside the literal template.
# Markup line 1. Wrap the content associated with one catalog entry.
# Markup line 2. Label the following section in the document outline.
# Markup line 4. Display the stable catalog key alongside its description.
# The following notes describe lines inside the literal template.
# Template line 3. Wrap the generated content in the layout container used by this section.
# Template line 5. Close the current content group before emitting the next section or entry.
# Template line 0. Start the literal template consumed by the page or report generator.
# Template line 6. Close the literal template without adding characters to its rendered content.
$homeSection = @"
<div class="card">
<h3><a href="components/tabu-search-memory-control-strategies.html">Tabu Search Memory &amp; Reactive Control Catalog</a></h3>
<div class="meta">$implementedCount executable components &middot; $reviewedCount reviewed advanced strategies &middot; Reactive Tabu Search, repetition memory, adaptive tenure, intensification and diversification</div>
<span class="id">ts.*</span>
</div>
"@

$componentsGridMarker = # Set the components grid marker for the operations that follow.
    '<h2 id="components">Scientific components</h2>' # Compute the value assigned to the components grid marker.

if ($homeContent.Contains($componentsGridMarker)) { # Choose this path based on the expected content check.
    $gridStart = # Locate the component grid within the target page.
        $homeContent.IndexOf( # Compute the value assigned to the grid start.
            '<div class="grid">', # Supply this markup fragment to the generated document.
            $homeContent.IndexOf($componentsGridMarker)) # Locate the marker used to anchor the next operation.

    if ($gridStart -lt 0) { # Check the stated validation precondition.
        throw "Tabu Search advanced documentation: unable to locate scientific-components grid." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    $insertAt = # Compute the insertion point relative to the matched page structure.
        $gridStart + '<div class="grid">'.Length # Compute the value assigned to the insert at.

    $homeContent = # Hold the home page text while updating its navigation.
        $homeContent.Insert( # Compute the value assigned to the home content.
            $insertAt, # Pass this argument to Insert as part of the current transformation.
            "`n" + $homeSection) # Pass this argument to Insert as part of the current transformation.
} # Complete the actions selected by the expected content check.
else { # Use the fallback path when none of the preceding conditions holds.
    if (-not $homeContent.Contains("</main>")) { # Check that this source or generated artifact contains the required marker.
        throw "Tabu Search advanced documentation: unable to inject component panel." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    # The following notes describe lines inside the literal template.
    # Markup line 1. Label the following section in the document outline.
    # Markup line 2. Lay out the generated cards in the site grid.
    # The following notes describe lines inside the literal template.
    # Template line 4. Close the current content group before emitting the next section or entry.
    # Template line 0. Start the literal template consumed by the page or report generator.
    # Template line 3. Insert the prepared content fragment into the generated page.
    # Template line 5. Close the literal template without adding characters to its rendered content.
    $newComponents = @"
<h2 id="components">Scientific components</h2>
<div class="grid">
$homeSection
</div>
"@

    $homeContent = # Hold the home page text while updating its navigation.
        $homeContent.Replace( # Compute the value assigned to the home content.
            "</main>", # Supply this markup fragment to the generated document.
            $newComponents + "`n</main>") # Pass this argument to Replace as part of the current transformation.
} # Finish the condition-dependent work before resuming the surrounding operation.

Write-Utf8 $homePath $homeContent # Write the prepared text using the agreed UTF-8 encoding.

foreach ($algorithmPageName in @( # Gather the selected values as an array, even when there are zero or one results.
    "tabu-search-glover.html", # Identify the source or generated artifact consumed by this operation.
    "reactive-tabu-search-battiti-tecchiolli-1994.html" # Identify the source or generated artifact consumed by this operation.
)) { # Finish collecting the input list before processing its entries.
    $algorithmPath = # Resolve the algorithm path for the file operation that follows.
        Join-Path $Site ("algorithms\" + $algorithmPageName) # Resolve the child location relative to the selected base path.

    if (-not (Test-Path -LiteralPath $algorithmPath)) { # Check that the required path exists before accessing it.
        throw "Tabu Search advanced documentation: generated algorithm page '$algorithmPageName' is missing." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    $algorithmContent = # Retain the algorithm content for rendering or validation.
        [System.IO.File]::ReadAllText($algorithmPath) # Compute the value assigned to the algorithm content.

    # The following notes describe lines inside the literal template.
    # Markup line 1. Begin a visually grouped documentation section.
    # Markup line 2. Label the following section in the document outline.
    # The following notes describe lines inside the literal template.
    # Template line 3. Provide the explanatory or navigation text associated with the surrounding section.
    # Template line 4. Provide the explanatory or navigation text associated with the surrounding section.
    # Template line 5. Close the current content group before emitting the next section or entry.
    # Template line 0. Start the literal template consumed by the page or report generator.
    # Template line 6. Close the literal template without adding characters to its rendered content.
    $section = @"
<div class="section">
<h2>Memory and reactive-control catalog</h2>
<p>MetaheuristicsPlatform v0.22.0 exposes $implementedCount executable Tabu Search memory/control components and reviews $reviewedCount advanced strategies without false reductions.</p>
<p><a href="../components/tabu-search-memory-control-strategies.html"><strong>Open the complete Tabu Search Memory and Reactive Control Catalog</strong></a></p>
</div>
"@

    if (-not $algorithmContent.Contains("</main>")) { # Check that this source or generated artifact contains the required marker.
        throw "Tabu Search advanced documentation: unable to inject component link into '$algorithmPageName'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    $algorithmContent = # Retain the algorithm content for rendering or validation.
        $algorithmContent.Replace( # Compute the value assigned to the algorithm content.
            "</main>", # Supply this markup fragment to the generated document.
            $section + "`n</main>") # Pass this argument to Replace as part of the current transformation.

    Write-Utf8 $algorithmPath $algorithmContent # Write the prepared text using the agreed UTF-8 encoding.
} # Finish the per-entry work before advancing the enumeration.

Write-Host ( # Emit the operation status to the runner log.
    "Tabu Search advanced documentation generated: {0} executable components, {1} reviewed strategies." -f # Fill the placeholders using the values supplied on the following lines.
    $implementedCount, # Provide this entry in the order expected by the consumer.
    $reviewedCount # Supply the reviewedCount value to the operation started above.
) -ForegroundColor Green # Format the status message for console output.
