[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot), # Default source lookup to the repository containing the script.
    [string]$Site = (Join-Path (Split-Path -Parent $PSScriptRoot) "Documentation\site") # Default generated site output to the repository's documentation directory.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Path) { # Define the UTF-8 reader shared by this script.
    if (-not (Test-Path -LiteralPath $Path)) { # Check that the required path exists before accessing it.
        throw "Memetic documentation: missing '$Path'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $Path, # Pass this argument to ReadAllText as part of the current transformation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

function Write-Utf8([string]$Path,[string]$Text) { # Define the text writer shared by the generated artifacts.
    $directory = Split-Path -Parent $Path # Resolve the directory for the file operation that follows.
    if ($directory -and -not (Test-Path -LiteralPath $directory)) { # Choose this path based on the path existence check.
        New-Item -ItemType Directory -Path $directory -Force | Out-Null # Prepare the requested file or directory before consumers access it.
    } # Complete the actions selected by the path existence check.

    [System.IO.File]::WriteAllText( # Write the complete generated content to its destination.
        $Path, # Pass this argument to WriteAllText as part of the current transformation.
        $Text, # Pass this argument to WriteAllText as part of the current transformation.
        [System.Text.UTF8Encoding]::new($false)) # Run the new operation using the supplied arguments.
} # Finish writing the generated text before continuing with downstream checks.

function Html([string]$Value) { # Encode data before inserting it into HTML.
    return [System.Net.WebUtility]::HtmlEncode($Value) # Return the stated value or end the helper on this control path.
} # Keep the HTML encoding local to this helper.

$catalogPath = # Resolve the catalog path before reading its records.
    Join-Path $Root "docs\memetic-algorithm-catalog.json" # Resolve the child location relative to the selected base path.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 $catalogPath) | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$cards = # Accumulate rendered cards before composing the page.
    New-Object System.Collections.Generic.List[string] # Compute the value assigned to the cards.

foreach ($entry in @($catalog.entries)) { # Process the current catalog entry before advancing the input collection.
    $status = [string]$entry.status # Set the status for the operations that follow.

    $badge = # Set the badge for the operations that follow.
        if ($status -eq "implemented") { # Apply this part of the workflow only when its input or state condition holds.
            "implemented" # Supply the text value, expanding the interpolated fields as required.
        } # Return to the common path after the condition-dependent work.
        else { # Use the fallback path when none of the preceding conditions holds.
            "reviewed / deferred" # Supply the text value, expanding the interpolated fields as required.
        } # Finish the condition-dependent work before resuming the surrounding operation.

    $formulaMode = [string]$entry.formulaMode # Set the formula mode for the operations that follow.
    $formula = [string]$entry.formula # Set the formula for the operations that follow.
    $formulaEncoded = Html $formula # Set the formula encoded for the operations that follow.

    $formulaHtml = # Retain the formula html for rendering or validation.
        if ($formulaMode -eq "math") { # Apply this part of the workflow only when its input or state condition holds.
            '<div class="math">\[' + $formulaEncoded + '\]</div>' # Supply this markup fragment to the generated document.
        } # Return to the common path after the condition-dependent work.
        else { # Use the fallback path when none of the preceding conditions holds.
            '<div class="formula-note">' + $formulaEncoded + '</div>' # Supply this markup fragment to the generated document.
        } # Finish the condition-dependent work before resuming the surrounding operation.

    # The following notes describe lines inside the literal template.
    # Markup line 1. Wrap the content associated with one catalog entry.
    # Markup line 2. Label the following section in the document outline.
    # Markup line 5. Display the stable catalog key alongside its description.
    # The following notes describe lines inside the literal template.
    # Template line 3. Wrap the generated content in the layout container used by this section.
    # Template line 6. Close the current content group before emitting the next section or entry.
    # Template line 0. Start the literal template consumed by the page or report generator.
    # Template line 4. Insert the formula markup prepared for the selected entry.
    # Template line 7. Close the literal template without adding characters to its rendered content.
    $card = @"
<div class="card">
<h3>$(Html ([string]$entry.name)) <span class="badge">$badge</span></h3>
<div class="meta">$(Html ([string]$entry.kind))</div>
$formulaHtml
<span class="id">$(Html ([string]$entry.id))</span>
</div>
"@

    $cards.Add($card) # Add the prepared entry to the accumulated results.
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
# Markup line 27. Lay out the generated cards in the site grid.
# Markup line 28. Place the prepared component cards into the page in their existing order.
# Markup line 30. Begin a visually grouped documentation section.
# Markup line 31. Label the following section in the document outline.
# Markup line 34. Begin a visually grouped documentation section.
# Markup line 35. Label the following section in the document outline.
# Markup line 38. Finish the main documentation sections.
# Markup line 39. Add the shared site attribution after the documentation content.
# Markup line 40. Close the visible page after its content has been emitted.
# The following notes describe lines inside the literal template.
# Template line 6. Set the document title presented by the browser.
# Template line 26. Provide the explanatory or navigation text associated with the surrounding section.
# Template line 29. Close the current content group before emitting the next section or entry.
# Template line 32. Provide the explanatory or navigation text associated with the surrounding section.
# Template line 33. Close the current content group before emitting the next section or entry.
# Template line 36. Provide the explanatory or navigation text associated with the surrounding section.
# Template line 37. Close the current content group before emitting the next section or entry.
# Template line 0. Start the literal template consumed by the page or report generator.
# Template line 41. Close the generated HTML document.
# Template line 42. Close the literal template without adding characters to its rendered content.
$page = @"
<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<title>Memetic Algorithm Components &middot; MetaheuristicsPlatform</title>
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
<h1>Memetic Algorithm Components</h1>
<p>Version 0.43.0 provides five executable local-improvement application policies and two executable learning policies. Self-adaptive meme choice and additional population-engine wiring remain explicitly reviewed/deferred rather than being approximated.</p>
<div class="grid">
$($cards -join "`n")
</div>
<div class="section">
<h2>Scientific documentation</h2>
<p><a href="../api/memetic_algorithm_components.html"><strong>Open the complete Doxygen page</strong></a></p>
</div>
<div class="section">
<h2>Machine-readable catalog</h2>
<p><a href="../memetic-algorithm-catalog.json"><code>memetic-algorithm-catalog.json</code></a></p>
</div>
</main>
<footer><div class="wrap">MetaheuristicsPlatform &middot; Lemoine-OR Algorithms &middot; Clean. Scientific. Open.</div></footer>
</body>
</html>
"@

$componentDirectory = # Resolve the destination for generated component documentation.
    Join-Path $Site "components" # Place component pages under the generated site root.

Write-Utf8 <# Write the prepared text using the agreed UTF-8 encoding. #> `
    (Join-Path $componentDirectory "memetic-algorithm-components.html") <# Resolve the path from the specified base and child location. #> `
    $page # Pass the page value to this command.

$catalogTarget = # Set the catalog target for the operations that follow.
    Join-Path $Site "memetic-algorithm-catalog.json" # Resolve the child location relative to the selected base path.

Write-Utf8 <# Write the prepared text using the agreed UTF-8 encoding. #> `
    $catalogTarget <# Pass the catalog target value to this command. #> `
    (Read-Utf8 $catalogPath) # Supply this input to Write-Utf8 before the downstream operation.

$homePath = # Locate the generated home page before inspecting or updating its links.
    Join-Path $Site "index.html" # Use the generated site root to locate the home page.

$homeHtml = # Retain the home html for rendering or validation.
    Read-Utf8 $homePath # Compute the value assigned to the home html.

if (-not $homeHtml.Contains( # Check the presence of the expected marker in the selected input.
    "components/memetic-algorithm-components.html")) { # Identify the source or generated artifact consumed by this operation.

    $marker = # Specify the text landmark used to find the required section.
        '<h2 id="components">Scientific components</h2>' # Compute the value assigned to the marker.

    $markerIndex = # Set the marker index for the operations that follow.
        $homeHtml.IndexOf($marker) # Compute the value assigned to the marker index.

    if ($markerIndex -lt 0) { # Check the stated validation precondition.
        throw "Memetic documentation: Scientific components marker is missing." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    $gridStart = # Locate the component grid within the target page.
        $homeHtml.IndexOf( # Compute the value assigned to the grid start.
            '<div class="grid">', # Supply this markup fragment to the generated document.
            $markerIndex) # Pass this argument to IndexOf as part of the current transformation.

    if ($gridStart -lt 0) { # Check the stated validation precondition.
        throw "Memetic documentation: Scientific components grid is missing." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    $insertAt = # Compute the insertion point relative to the matched page structure.
        $gridStart + # Compute the value assigned to the insert at.
        '<div class="grid">'.Length # Supply this markup fragment to the generated document.

    # The following notes describe lines inside the literal template.
    # Template line 1. Wrap the content associated with one catalog entry.
    # Template line 0. Start the literal template consumed by the page or report generator.
    # Template line 2. Close the literal template without adding characters to its rendered content.
    $card = @'
<div class="card"><h3><a href="components/memetic-algorithm-components.html">Memetic Algorithm Components</a></h3><div class="meta">5 local-improvement policies &middot; Lamarckian / Baldwinian learning &middot; adaptive stagnation control</div><span class="id">ma.*</span></div>
'@

    $homeHtml = # Retain the home html for rendering or validation.
        $homeHtml.Insert( # Compute the value assigned to the home html.
            $insertAt, # Pass this argument to Insert as part of the current transformation.
            "`n" + $card) # Pass this argument to Insert as part of the current transformation.

    Write-Utf8 $homePath $homeHtml # Write the prepared text using the agreed UTF-8 encoding.
} # Complete the actions selected by the expected content check.

$algorithmPath = # Resolve the algorithm path for the file operation that follows.
    Join-Path $Site "algorithms\memetic-algorithm-moscato-1989.html" # Resolve the child location relative to the selected base path.

$algorithmHtml = # Hold the rendered algorithm content used to construct or validate the page.
    Read-Utf8 $algorithmPath # Compute the value assigned to the algorithm html.

if (-not $algorithmHtml.Contains( # Check the presence of the expected marker in the selected input.
    '../components/memetic-algorithm-components.html')) { # Identify the source or generated artifact consumed by this operation.

    $mainEnd = # Set the main end for the operations that follow.
        $algorithmHtml.LastIndexOf('</main>') # Compute the value assigned to the main end.

    if ($mainEnd -lt 0) { # Check the stated validation precondition.
        throw "Memetic documentation: algorithm portal main element is missing." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    # The following notes describe lines inside the literal template.
    # Markup line 1. Begin a visually grouped documentation section.
    # Markup line 2. Label the following section in the document outline.
    # The following notes describe lines inside the literal template.
    # Template line 3. Provide the explanatory or navigation text associated with the surrounding section.
    # Template line 4. Close the current content group before emitting the next section or entry.
    # Template line 0. Start the literal template consumed by the page or report generator.
    # Template line 5. Close the literal template without adding characters to its rendered content.
    $componentLink = @'
<div class="section">
<h2>Memetic scientific components</h2>
<p><a href="../components/memetic-algorithm-components.html"><strong>Open the Memetic Algorithm Components catalog</strong></a></p>
</div>
'@

    $algorithmHtml = # Hold the rendered algorithm content used to construct or validate the page.
        $algorithmHtml.Insert( # Compute the value assigned to the algorithm html.
            $mainEnd, # Pass this argument to Insert as part of the current transformation.
            $componentLink) # Pass this argument to Insert as part of the current transformation.

    Write-Utf8 $algorithmPath $algorithmHtml # Write the prepared text using the agreed UTF-8 encoding.
} # Complete the actions selected by the expected content check.
