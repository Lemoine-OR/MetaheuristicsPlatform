[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot), # Default source lookup to the repository containing the script.
    [string]$Site = (Join-Path (Split-Path -Parent $PSScriptRoot) "Documentation\site") # Default generated site output to the repository's documentation directory.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Path) { # Define the UTF-8 reader shared by this script.
    if (-not (Test-Path -LiteralPath $Path)) { # Check that the required path exists before accessing it.
        throw "Advanced ACO documentation: missing '$Path'." # Report the missing path as a validation failure.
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
        (New-Object System.Text.UTF8Encoding($false))) # Pass this argument to WriteAllText as part of the current transformation.
} # Finish writing the generated text before continuing with downstream checks.

function Html([string]$Value) { # Encode data before inserting it into HTML.
    return [System.Net.WebUtility]::HtmlEncode($Value) # Return the stated value or end the helper on this control path.
} # Keep the HTML encoding local to this helper.

$catalogPath = # Resolve the catalog path before reading its records.
    Join-Path $Root "docs\advanced-ant-colony-optimization-catalog.json" # Resolve the child location relative to the selected base path.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 $catalogPath) | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$cards = # Accumulate rendered cards before composing the page.
    New-Object System.Collections.Generic.List[string] # Compute the value assigned to the cards.

foreach ($entry in @($catalog.entries)) { # Process the current catalog entry before advancing the input collection.
    $badge = # Set the badge for the operations that follow.
        if ([string]$entry.status -eq "implemented") { # Apply this part of the workflow only when its input or state condition holds.
            "implemented" # Supply the text value, expanding the interpolated fields as required.
        } # Return to the common path after the condition-dependent work.
        else { # Use the fallback path when none of the preceding conditions holds.
            "reviewed / deferred" # Supply the text value, expanding the interpolated fields as required.
        } # Finish the condition-dependent work before resuming the surrounding operation.

    $formulaEncoded = # Set the formula encoded for the operations that follow.
        Html ([string]$entry.formula) # Compute the value assigned to the formula encoded.

    $formulaHtml = # Retain the formula html for rendering or validation.
        if ([string]$entry.formulaMode -eq "math") { # Apply this part of the workflow only when its input or state condition holds.
            '<div class="math">\[' + $formulaEncoded + '\]</div>' # Supply this markup fragment to the generated document.
        } # Return to the common path after the condition-dependent work.
        else { # Use the fallback path when none of the preceding conditions holds.
            '<div class="formula-note">' + $formulaEncoded + '</div>' # Supply this markup fragment to the generated document.
        } # Finish the condition-dependent work before resuming the surrounding operation.

    $cards.Add( # Add the prepared entry to the accumulated results.
        '<div class="card"><h3>' + # Supply this markup fragment to the generated document.
        (Html ([string]$entry.name)) + # Add this contribution to the accumulated value or output.
        ' <span class="badge">' + $badge + # Add this contribution to the accumulated value or output.
        '</span></h3><div class="meta">' + # Supply this markup fragment to the generated document.
        (Html ([string]$entry.reference)) + # Add this contribution to the accumulated value or output.
        '</div>' + $formulaHtml + # Supply this markup fragment to the generated document.
        '<span class="id">' + # Supply this markup fragment to the generated document.
        (Html ([string]$entry.id)) + # Add this contribution to the accumulated value or output.
        '</span></div>') # Supply this markup fragment to the generated document.
} # Complete the work for the current catalog entry before moving to the next item.

$page = # Hold the rendered page text for the checks or updates below.
# Template line 0. Start the literal template consumed by the page or report generator.
# Template line 1. Open the generated HTML document and declare its language.
# Template line 2. Begin the page metadata and renderer dependencies.
# Template line 3. Declare the encoding or display metadata used by the browser.
# Template line 4. Declare the encoding or display metadata used by the browser.
# Template line 5. Set the title shown for this algorithm documentation page.
# Template line 6. Load the shared stylesheet used by the documentation site.
# Template line 7. Begin the inline configuration for the math renderer.
# Template line 8. Set the delimiter pairs recognized by the math renderer.
# Template line 9. Finish the inline renderer configuration.
# Template line 10. Load the math renderer without blocking parsing of the document.
# Template line 11. Finish the metadata before visible page content.
# Template line 12. Begin the visible page content after the metadata.
# Template line 13. Begin the page metadata and renderer dependencies.
# Template line 14. Provide the branded link back to the documentation home page.
# Template line 15. Expose links to the main site, catalog sections, API index, and repository.
# Template line 16. Close the navigation wrapper before the primary content.
# Template line 17. Begin the primary algorithm documentation.
# Template line 18. Label the page or section with its visible documentation heading.
# Template line 19. Give readers the scope and implementation status of the algorithms on this page.
# Template line 20. Insert the rendered algorithm cards into the grid in their existing order.
# Template line 21. Link to the complete scientific and API documentation for the ant colony variants.
# Template line 22. Close the primary algorithm documentation content.
# Template line 23. Include the shared site attribution after the documentation.
# Template line 24. Close the visible page after the footer.
# Template line 25. Close the document and complete the literal page content.
'<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<title>Advanced Ant Colony Optimization &middot; MetaheuristicsPlatform</title>
<link rel="stylesheet" href="../assets/site.css">
<script>
window.MathJax = { tex: { inlineMath: [["\\(","\\)"]], displayMath: [["\\[","\\]"]] } };
</script>
<script defer src="https://cdn.jsdelivr.net/npm/mathjax@3.2.2/es5/tex-chtml.js"></script>
</head>
<body>
<header><div class="wrap">
<div class="brand"><a href="../index.html"><img src="../assets/metaheuristicsplatform-logo.svg" alt="MetaheuristicsPlatform"></a></div>
<nav><a href="../index.html">Home</a><a href="../index.html#algorithms">Algorithms</a><a href="../index.html#families">Families</a><a href="../api/index.html">API</a></nav>
</div></header>
<main class="wrap">
<h1>Advanced Ant Colony Optimization</h1>
<p>ACS and MMAS are executable public algorithms in v0.45.0. Elitist and rank-based Ant System remain reviewed/deferred.</p>
<div class="grid">' + ($cards -join [Environment]::NewLine) + '</div>
<div class="section"><h2>Scientific documentation</h2><p><a href="../api/advanced_ant_colony_optimization.html"><strong>Open the complete Doxygen page</strong></a></p></div>
</main>
<footer><div class="wrap">MetaheuristicsPlatform &middot; Lemoine-OR Algorithms &middot; Clean. Scientific. Open.</div></footer>
</body>
</html>'

$componentDirectory = # Resolve the destination for generated component documentation.
    Join-Path $Site "components" # Place component pages under the generated site root.

Write-Utf8 <# Write the prepared text using the agreed UTF-8 encoding. #> `
    (Join-Path $componentDirectory "advanced-ant-colony-optimization.html") <# Resolve the path from the specified base and child location. #> `
    $page # Pass the page value to this command.

Write-Utf8 <# Write the prepared text using the agreed UTF-8 encoding. #> `
    (Join-Path $Site "advanced-ant-colony-optimization-catalog.json") <# Resolve the path from the specified base and child location. #> `
    (Read-Utf8 $catalogPath) # Supply this input to Write-Utf8 before the downstream operation.

$homePath = # Locate the generated home page before inspecting or updating its links.
    Join-Path $Site "index.html" # Use the generated site root to locate the home page.

$homeHtml = # Retain the home html for rendering or validation.
    Read-Utf8 $homePath # Compute the value assigned to the home html.

if (-not $homeHtml.Contains( # Check the presence of the expected marker in the selected input.
        "components/advanced-ant-colony-optimization.html")) { # Identify the source or generated artifact consumed by this operation.

    $marker = # Specify the text landmark used to find the required section.
        '<h2 id="components">Scientific components</h2>' # Compute the value assigned to the marker.

    $markerIndex = # Set the marker index for the operations that follow.
        $homeHtml.IndexOf($marker) # Compute the value assigned to the marker index.

    if ($markerIndex -lt 0) { # Check the stated validation precondition.
        throw "Advanced ACO documentation: Scientific components marker is missing." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    $gridStart = # Locate the component grid within the target page.
        $homeHtml.IndexOf( # Compute the value assigned to the grid start.
            '<div class="grid">', # Supply this markup fragment to the generated document.
            $markerIndex) # Pass this argument to IndexOf as part of the current transformation.

    if ($gridStart -lt 0) { # Check the stated validation precondition.
        throw "Advanced ACO documentation: Scientific components grid is missing." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    $insertAt = # Compute the insertion point relative to the matched page structure.
        $gridStart + # Compute the value assigned to the insert at.
        '<div class="grid">'.Length # Supply this markup fragment to the generated document.

    $card = # Set the card for the operations that follow.
        '<div class="card"><h3><a href="components/advanced-ant-colony-optimization.html">Advanced Ant Colony Optimization</a></h3><div class="meta">ACS pseudo-random proportional choice &middot; local update &middot; MMAS bounds and best-only reinforcement</div><span class="id">aco.*</span></div>' # Compute the value assigned to the card.

    $homeHtml = # Retain the home html for rendering or validation.
        $homeHtml.Insert( # Compute the value assigned to the home html.
            $insertAt, # Pass this argument to Insert as part of the current transformation.
            [Environment]::NewLine + $card) # Pass this argument to Insert as part of the current transformation.

    Write-Utf8 $homePath $homeHtml # Write the prepared text using the agreed UTF-8 encoding.
} # Complete the actions selected by the expected content check.

foreach ($algorithmId in @( # Gather the selected values as an array, even when there are zero or one results.
    "ant-system-dorigo-maniezzo-colorni-1996", # Keep this text entry in the order expected by its consumer.
    "ant-colony-system-dorigo-gambardella-1997", # Keep this text entry in the order expected by its consumer.
    "max-min-ant-system-stutzle-hoos-2000" # Keep this text entry in the order expected by its consumer.
)) { # Finish collecting the input list before processing its entries.
    $algorithmPath = # Resolve the algorithm path for the file operation that follows.
        Join-Path $Site ("algorithms\" + $algorithmId + ".html") # Resolve the child location relative to the selected base path.

    $algorithmHtml = # Hold the rendered algorithm content used to construct or validate the page.
        Read-Utf8 $algorithmPath # Compute the value assigned to the algorithm html.

    if (-not $algorithmHtml.Contains( # Check the presence of the expected marker in the selected input.
            '../components/advanced-ant-colony-optimization.html')) { # Identify the source or generated artifact consumed by this operation.

        $mainEnd = # Set the main end for the operations that follow.
            $algorithmHtml.LastIndexOf('</main>') # Compute the value assigned to the main end.

        if ($mainEnd -lt 0) { # Check the stated validation precondition.
            throw "Advanced ACO documentation: algorithm portal main element is missing." # Stop before proceeding with invalid or incomplete inputs.
        } # Continue only if this validation guard passes.

        $componentLink = # Set the component link for the operations that follow.
            '<div class="section"><h2>Advanced ACO scientific components</h2><p><a href="../components/advanced-ant-colony-optimization.html"><strong>Open the Advanced Ant Colony Optimization catalog</strong></a></p></div>' # Compute the value assigned to the component link.

        $algorithmHtml = # Hold the rendered algorithm content used to construct or validate the page.
            $algorithmHtml.Insert( # Compute the value assigned to the algorithm html.
                $mainEnd, # Pass this argument to Insert as part of the current transformation.
                $componentLink) # Pass this argument to Insert as part of the current transformation.

        Write-Utf8 $algorithmPath $algorithmHtml # Write the prepared text using the agreed UTF-8 encoding.
    } # Complete the actions selected by the expected content check.
} # Finish the per-entry work before advancing the enumeration.
