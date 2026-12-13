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
    Join-Path $Root "docs\pso-topology-catalog.json" # Resolve the child location relative to the selected base path.

if (-not (Test-Path -LiteralPath $catalogPath)) { # Check that the required path exists before accessing it.
    throw "PSO topology documentation: catalog is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $catalogPath, # Supply the path to the catalog used by this check.
        [System.Text.Encoding]::UTF8) | # Pass this argument to ReadAllText as part of the current transformation.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entries = @($catalog.entries) # Collect the entries for the next processing step.

if ($entries.Count -eq 0) { # Check the number of matching entries before using the result.
    throw "PSO topology documentation: catalog contains no entries." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

$componentDirectory = # Resolve the destination for generated component documentation.
    Join-Path $Site "components" # Place component pages under the generated site root.

New-Item <# Prepare the requested file or directory before consumers access it. #> `
    -ItemType Directory <# Supply the item type option for this command. #> `
    -Force <# Allow this operation to proceed when the expected destination already exists. #> `
    -Path $componentDirectory | # Use this path as the location for the file operation.
    Out-Null # Discard the success output so only the operation side effect remains.

Copy-Item <# Stage the source artifact at the destination expected by downstream consumers. #> <# Stage a copy of the input artifact for the next build or validation step. #> `
    -LiteralPath $catalogPath <# Use this path literally so metacharacters do not change the selected input. #> `
    -Destination (Join-Path $Site "pso-topology-catalog.json") <# Resolve the path from the specified base and child location. #> <# Place the output in this explicit destination. #> `
    -Force # Allow this operation to proceed when the expected destination already exists.

$cards = # Accumulate rendered cards before composing the page.
    New-Object System.Collections.Generic.List[string] # Compute the value assigned to the cards.

foreach ($entry in $entries) { # Process the current catalog entry before advancing the input collection.
    $status = # Set the status for the operations that follow.
        switch ([string]$entry.publishedStatus) { # Compute the value assigned to the status.
            "published-exact" { "published exact" } # Complete this case before rejoining the enclosing operation.
            "generic-inspired" { "generic / literature-inspired" } # Complete this case before rejoining the enclosing operation.
            "extension-point" { "extension point" } # Complete this case before rejoining the enclosing operation.
            default { [string]$entry.publishedStatus } # Complete this case before rejoining the enclosing operation.
        } # Complete the work in this scope before continuing the enclosing operation.

    $defaultBadge = # Set the default badge for the operations that follow.
        if ([bool]$entry.isPsoParameterDefault) { # Apply this part of the workflow only when its input or state condition holds.
            "<span class='badge'>PSO default</span>" # Supply this markup fragment to the generated document.
        } # Return to the common path after the condition-dependent work.
        elseif ([bool]$entry.inDefaultCatalog) { # Apply this part of the workflow only when its input or state condition holds.
            "<span class='badge'>default catalog</span>" # Supply this markup fragment to the generated document.
        } # Return to the common path after the condition-dependent work.
        else { # Use the fallback path when none of the preceding conditions holds.
            "" # Supply the text value, expanding the interpolated fields as required.
        } # Finish the condition-dependent work before resuming the surrounding operation.

    $dynamicBadge = # Set the dynamic badge for the operations that follow.
        if ([string]$entry.dynamics -eq "FitnessDynamic") { # Apply this part of the workflow only when its input or state condition holds.
            "<span class='badge'>dynamic</span>" # Supply this markup fragment to the generated document.
        } # Return to the common path after the condition-dependent work.
        elseif ([string]$entry.dynamics -eq "RandomStatic") { # Apply this part of the workflow only when its input or state condition holds.
            "<span class='badge'>random-static</span>" # Supply this markup fragment to the generated document.
        } # Return to the common path after the condition-dependent work.
        else { # Use the fallback path when none of the preceding conditions holds.
            "" # Supply the text value, expanding the interpolated fields as required.
        } # Finish the condition-dependent work before resuming the surrounding operation.

    $referenceLines = # Set the reference lines for the operations that follow.
        New-Object System.Collections.Generic.List[string] # Compute the value assigned to the reference lines.

    foreach ($reference in @($entry.references)) { # Handle each entry in the supplied collection before moving to the next one.
        $line = # Set the line for the operations that follow.
            Html ([string]$reference.text) # Compute the value assigned to the line.

        if (-not [string]::IsNullOrWhiteSpace( # Apply the following work only when this condition is satisfied.
            [string]$reference.doi)) { # Pass this argument to IsNullOrWhiteSpace as part of the current transformation.
            $line += # Accumulate this contribution in the line.
                " &middot; DOI: <code>" + # Compute the value assigned to the line.
                (Html ([string]$reference.doi)) + # Add this contribution to the accumulated value or output.
                "</code>" # Supply this markup fragment to the generated document.
        } # Complete the actions selected by whether the required text is present.

        $referenceLines.Add($line) # Add the prepared entry to the accumulated results.
    } # Finish the per-entry work before advancing the enumeration.

    $references = # Set the references for the operations that follow.
        if ($referenceLines.Count -eq 0) { # Choose this path based on the number of matches.
            "User-defined extension; no publication identity is claimed." # Supply the text value, expanding the interpolated fields as required.
        } # Complete the actions selected by the number of matches.
        else { # Use the fallback path when none of the preceding conditions holds.
            $referenceLines -join "<br>" # Supply the text value, expanding the interpolated fields as required.
        } # Finish the condition-dependent work before resuming the surrounding operation.

    # The following notes describe lines inside the literal template.
    # Markup line 1. Wrap the content associated with one catalog entry.
    # Markup line 2. Label the following section in the document outline.
    # Markup line 13. Display the stable catalog key alongside its description.
    # The following notes describe lines inside the literal template.
    # Template line 3. Wrap the generated content in the layout container used by this section.
    # Template line 8. Close the current content group before emitting the next section or entry.
    # Template line 9. Provide the explanatory or navigation text associated with the surrounding section.
    # Template line 10. Provide the explanatory or navigation text associated with the surrounding section.
    # Template line 11. Provide the explanatory or navigation text associated with the surrounding section.
    # Template line 12. Wrap the generated content in the layout container used by this section.
    # Template line 14. Close the current content group before emitting the next section or entry.
    # Template line 0. Start the literal template consumed by the page or report generator.
    # Template line 4. Render the class field alongside the associated catalog entry.
    # Template line 5. Render the dynamics field alongside the associated catalog entry.
    # Template line 6. Render the required state field alongside the associated catalog entry.
    # Template line 7. Render the parameters field alongside the associated catalog entry.
    $cards.Add(@"
<div class="card">
<h3>$(Html ([string]$entry.name)) <span class="badge">$(Html $status)</span>$defaultBadge$dynamicBadge</h3>
<div class="meta">
<strong>Class:</strong> <code>$(Html ([string]$entry.class))</code><br>
<strong>Dynamics:</strong> $(Html ([string]$entry.dynamics))<br>
<strong>Required state:</strong> $(Html ([string]$entry.requiredData))<br>
<strong>Parameters:</strong> $(Html ([string]$entry.parameters))
</div>
<p><strong>Graph construction.</strong> $(Html ([string]$entry.construction))</p>
<p><strong>Information flow.</strong> $(Html ([string]$entry.informationFlow))</p>
<p><strong>Rebuild semantics.</strong> $(Html ([string]$entry.rebuildPolicy))</p>
<div class="meta"><strong>Scientific provenance.</strong><br>$references</div>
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
# Markup line 8. Finish the document metadata before the visible page.
# Markup line 9. Begin the visible page.
# Markup line 10. Group site identity and navigation at the top of the page.
# Markup line 11. Provide the branded link back to the documentation home page.
# Markup line 12. Group the links used to navigate the documentation site.
# Markup line 13. Provide this destination as a navigation link.
# Markup line 14. Provide this destination as a navigation link.
# Markup line 15. Provide this destination as a navigation link.
# Markup line 16. Provide this destination as a navigation link.
# Markup line 17. Provide this destination as a navigation link.
# Markup line 18. Close the navigation link group.
# Markup line 19. Close the header wrapper before the primary content.
# Markup line 20. Begin the primary documentation content.
# Markup line 21. Label the following section in the document outline.
# Markup line 24. Begin a visually grouped documentation section.
# Markup line 25. Label the following section in the document outline.
# Markup line 30. Begin a visually grouped documentation section.
# Markup line 31. Label the following section in the document outline.
# Markup line 35. Lay out the generated cards in the site grid.
# Markup line 36. Place the prepared component cards into the page in their existing order.
# Markup line 39. Begin a visually grouped documentation section.
# Markup line 40. Label the following section in the document outline.
# Markup line 43. Finish the main documentation sections.
# Markup line 44. Add the shared site attribution after the documentation content.
# Markup line 45. Close the visible page after its content has been emitted.
# The following notes describe lines inside the literal template.
# Template line 6. Set the document title presented by the browser.
# Template line 22. Provide the explanatory or navigation text associated with the surrounding section.
# Template line 26. Provide the explanatory or navigation text associated with the surrounding section.
# Template line 27. Provide the explanatory or navigation text associated with the surrounding section.
# Template line 28. Close the current content group before emitting the next section or entry.
# Template line 32. Provide the explanatory or navigation text associated with the surrounding section.
# Template line 33. Close the current content group before emitting the next section or entry.
# Template line 37. Close the current content group before emitting the next section or entry.
# Template line 41. Provide the explanatory or navigation text associated with the surrounding section.
# Template line 42. Close the current content group before emitting the next section or entry.
# Template line 0. Start the literal template consumed by the page or report generator.
# Template line 46. Close the literal template without adding characters to its rendered content.
$page = @"
<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<title>PSO Communication Topology Catalog &middot; MetaheuristicsPlatform</title>
<link rel="stylesheet" href="../assets/site.css">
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
<h1>PSO Communication Topology Catalog</h1>
<p>MetaheuristicsPlatform currently documents <strong>$($entries.Count) implemented PSO topology classes</strong>. The topology defines the communication graph; the selected social-influence policy determines how each particle uses the informers visible through that graph.</p>

<div class="section">
<h2>How topology interacts with PSO</h2>
<p>With the default canonical best-neighborhood policy, each particle combines its own personal best with the best personal-best available in its communication neighborhood. A topology therefore controls the speed and structure of information propagation through the swarm.</p>
<p><strong>Static</strong> graphs are built once. <strong>RandomStatic</strong> graphs are sampled once per run. Dynamic topology classes are invalidated by the PSO runtime after every completed iteration and rebuilt before the next movement step from the state they declare as required.</p>
</div>

<div class="section">
<h2>Important implementation distinctions</h2>
<p><strong>Fully Connected</strong> is the default PSO topology and has a graphless canonical fast path. <strong>DCluster</strong> is the currently implemented fitness-dynamic exact published topology and is rebuilt from current-fitness ranking. The Watts-Strogatz and Barabasi-Albert classes are intentionally documented as generic static graph implementations rather than falsely labeled as the complete adaptive SWPSO or SFIPSO methods.</p>
</div>

<div class="grid">
$($cards -join "`n")
</div>

<div class="section">
<h2>Machine-readable catalog</h2>
<p><a href="../pso-topology-catalog.json">Open <code>pso-topology-catalog.json</code></a></p>
</div>
</main>
<footer><div class="wrap">MetaheuristicsPlatform &middot; Lemoine-OR Algorithms &middot; Clean. Scientific. Open.</div></footer>
</body></html>
"@

$componentPage = # Retain the component page for rendering or validation.
    Join-Path $componentDirectory "pso-communication-topologies.html" # Resolve the child location relative to the selected base path.

Write-Utf8 $componentPage $page # Write the prepared text using the agreed UTF-8 encoding.

$homePath = # Locate the generated home page before inspecting or updating its links.
    Join-Path $Site "index.html" # Use the generated site root to locate the home page.

if (-not (Test-Path -LiteralPath $homePath)) { # Check that the required path exists before accessing it.
    throw "PSO topology documentation: generated home page is missing." # Report the missing path as a validation failure.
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
<h3><a href="components/pso-communication-topologies.html">PSO Communication Topology Catalog</a></h3>
<div class="meta">$($entries.Count) implemented topology classes &middot; static, random-static and fitness-dynamic structures &middot; exact-vs-generic scientific provenance &middot; DCluster documented explicitly</div>
<span class="id">pso.topology.*</span>
</div>
"@

$componentsMarker = # Set the components marker for the operations that follow.
    '<h2 id="components">Scientific components</h2>' # Compute the value assigned to the components marker.

if ($homeContent.Contains( # Check the presence of the expected marker in the selected input.
    "components/pso-communication-topologies.html")) { # Identify the source or generated artifact consumed by this operation.
    # Idempotent no-op.
} # Complete the actions selected by the expected content check.
elseif ($homeContent.Contains($componentsMarker)) { # Choose this path based on the expected content check.
    $gridStart = # Locate the component grid within the target page.
        $homeContent.IndexOf( # Compute the value assigned to the grid start.
            '<div class="grid">', # Supply this markup fragment to the generated document.
            $homeContent.IndexOf($componentsMarker)) # Locate the marker used to anchor the next operation.

    if ($gridStart -lt 0) { # Check the stated validation precondition.
        throw "PSO topology documentation: scientific-components grid is missing." # Stop before proceeding with invalid or incomplete inputs.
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
        throw "PSO topology documentation: unable to inject Scientific components." # Report the missing marker so the affected input can be identified.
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

$psoPath = # Resolve the pso path for the file operation that follows.
    Join-Path $Site "algorithms\particle-swarm.html" # Resolve the child location relative to the selected base path.

if (-not (Test-Path -LiteralPath $psoPath)) { # Check that the required path exists before accessing it.
    throw "PSO topology documentation: generated Particle Swarm page is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$psoContent = # Retain the pso content for rendering or validation.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $psoPath, # Pass this argument to ReadAllText as part of the current transformation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

if (-not $psoContent.Contains( # Check the presence of the expected marker in the selected input.
    "components/pso-communication-topologies.html")) { # Identify the source or generated artifact consumed by this operation.

    # The following notes describe lines inside the literal template.
    # Markup line 1. Begin a visually grouped documentation section.
    # Markup line 2. Label the following section in the document outline.
    # The following notes describe lines inside the literal template.
    # Template line 3. Provide the explanatory or navigation text associated with the surrounding section.
    # Template line 4. Provide the explanatory or navigation text associated with the surrounding section.
    # Template line 5. Close the current content group before emitting the next section or entry.
    # Template line 0. Start the literal template consumed by the page or report generator.
    # Template line 6. Close the literal template without adding characters to its rendered content.
    $psoSection = @"
<div class="section">
<h2>Implemented communication topologies</h2>
<p>The PSO runtime contains <strong>$($entries.Count) documented topology classes</strong>, including the graphless-compatible fully connected default, local ring/Von-Neumann structures, clustered/random/small-world/scale-free graphs, exact dynamic DCluster, and a custom graph extension point.</p>
<p><a href="../components/pso-communication-topologies.html"><strong>Open the complete PSO Communication Topology Catalog</strong></a></p>
</div>
"@

    if (-not $psoContent.Contains("</main>")) { # Check that this source or generated artifact contains the required marker.
        throw "PSO topology documentation: unable to inject topology link into PSO page." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    $psoContent = # Retain the pso content for rendering or validation.
        $psoContent.Replace( # Compute the value assigned to the pso content.
            "</main>", # Supply this markup fragment to the generated document.
            $psoSection + "`n</main>") # Pass this argument to Replace as part of the current transformation.

    Write-Utf8 $psoPath $psoContent # Write the prepared text using the agreed UTF-8 encoding.
} # Complete the actions selected by the expected content check.

Write-Host ( # Emit the operation status to the runner log.
    "PSO topology documentation generated: {0} implemented topology classes." -f # Fill the placeholders using the values supplied on the following lines.
    $entries.Count) -ForegroundColor Green # Format the status message for console output.
