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

function Write-Utf8([string]$Path,[string]$Content) { # Define the text writer shared by the generated artifacts.
    $directory = Split-Path -Parent $Path # Resolve the directory for the file operation that follows.

    if ($directory -and
        -not (Test-Path -LiteralPath $directory)) {
        New-Item -ItemType Directory -Force -Path $directory | Out-Null # Prepare the requested file or directory before consumers access it.
    } # Complete the actions selected by the path existence check.

    [System.IO.File]::WriteAllText( # Write the complete generated content to its destination.
        $Path,
        $Content,
        [System.Text.UTF8Encoding]::new($false)) # Run the new operation using the supplied arguments.
} # Finish writing the generated text before continuing with downstream checks.

$catalogPath = # Resolve the catalog path before reading its records.
    Join-Path $Root "docs\advanced-adaptive-large-neighborhood-search-catalog.json" # Resolve the child location relative to the selected base path.

if (-not (Test-Path -LiteralPath $catalogPath)) { # Check that the required path exists before accessing it.
    throw "Advanced ALNS documentation: component catalog is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $catalogPath, # Supply the path to the catalog used by this check.
        [System.Text.Encoding]::UTF8) |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$componentDirectory = # Resolve the destination for generated component documentation.
    Join-Path $Site "components" # Place component pages under the generated site root.

New-Item -ItemType Directory -Force -Path $componentDirectory | Out-Null # Prepare the requested file or directory before consumers access it.

Copy-Item <# Stage the source artifact at the destination expected by downstream consumers. #> <# Stage a copy of the input artifact for the next build or validation step. #> <# Stage a copy of the input artifact for the next build or validation step. #> <# Stage a copy of the input artifact for the next build or validation step. #> <# Stage a copy of the input artifact for the next build or validation step. #> <# Stage a copy of the input artifact for the next build or validation step. #> <# Stage a copy of the input artifact for the next build or validation step. #> `
    -LiteralPath $catalogPath <# Use this path literally so metacharacters do not change the selected input. #> <# Use this path literally so metacharacters do not change the selected input. #> <# Use this path literally so metacharacters do not change the selected input. #> <# Use this path literally so metacharacters do not change the selected input. #> <# Use this path literally so metacharacters do not change the selected input. #> `
    -Destination (Join-Path $Site "advanced-adaptive-large-neighborhood-search-catalog.json") <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Place the output in this explicit destination. #> <# Place the output in this explicit destination. #> <# Place the output in this explicit destination. #> <# Place the output in this explicit destination. #> <# Place the output in this explicit destination. #> `
    -Force # Allow this operation to proceed when the expected destination already exists.

$cards = # Accumulate rendered cards before composing the page.
    New-Object System.Collections.Generic.List[string] # Compute the value assigned to the cards.

foreach ($entry in @($catalog.entries)) { # Process the current catalog entry before advancing the input collection.
    $formulaBlock = # Set the formula block for the operations that follow.
        if ([string]$entry.formulaMode -eq "math") { # Apply this part of the workflow only when its input or state condition holds.
            '<div class="math">\[' + # Supply this markup fragment to the generated document.
            (Html ([string]$entry.formula)) +
            '\]</div>'
        } # Return to the common path after the condition-dependent work.
        else {
            '<div class="formula-note">' + # Supply this markup fragment to the generated document.
            (Html ([string]$entry.formula)) +
            '</div>' # Supply this markup fragment to the generated document.
        } # Finish the condition-dependent work before resuming the surrounding operation.

    $cards.Add(@"
<div class="card">
<h3>$(Html ([string]$entry.name)) <span class="badge">$(Html ([string]$entry.status))</span></h3>
<div class="meta">$(Html ([string]$entry.description))</div>
$formulaBlock
<div class="meta">DOI: <code>$(Html ([string]$entry.doi))</code></div>
<span class="id">$(Html ([string]$entry.id))</span>
</div>
"@)
} # Complete the work for the current catalog entry before moving to the next item.

$page = @"
<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<title>Advanced ALNS Components &middot; MetaheuristicsPlatform</title>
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
<h1>Advanced Adaptive Large Neighborhood Search Components</h1>
<p>Pair-coupled roulette, alpha-UCB pair learning and reusable alternative acceptance criteria.</p>
<div class="grid">
$($cards -join "`n")
</div>
<div class="section">
<h2>Machine-readable catalog</h2>
<p><a href="../advanced-adaptive-large-neighborhood-search-catalog.json">Open the advanced ALNS catalog</a></p>
</div>
</main>
<footer><div class="wrap">MetaheuristicsPlatform &middot; Lemoine-OR Algorithms &middot; Clean. Scientific. Open.</div></footer>
</body></html>
"@

Write-Utf8 <# Write the prepared text using the agreed UTF-8 encoding. #> <# Write the prepared text using the agreed UTF-8 encoding. #> `
    (Join-Path $componentDirectory "advanced-adaptive-large-neighborhood-search-components.html") <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> `
    $page # Pass the page value to this command.

$homePath = # Locate the generated home page before inspecting or updating its links.
    Join-Path $Site "index.html" # Use the generated site root to locate the home page.

if (-not (Test-Path -LiteralPath $homePath)) { # Check that the required path exists before accessing it.
    throw "Advanced ALNS documentation: generated home page is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$homeContent = # Hold the home page text while updating its navigation.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $homePath,
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

if (-not $homeContent.Contains(
    "components/advanced-adaptive-large-neighborhood-search-components.html")) { # Identify the source or generated artifact consumed by this operation.

    $componentsMarker = # Set the components marker for the operations that follow.
        '<h2 id="components">Scientific components</h2>' # Compute the value assigned to the components marker.

    $gridStart = # Locate the component grid within the target page.
        $homeContent.IndexOf( # Compute the value assigned to the grid start.
            '<div class="grid">', # Supply this markup fragment to the generated document.
            $homeContent.IndexOf($componentsMarker)) # Locate the marker used to anchor the next operation.

    if ($gridStart -lt 0) { # Check the stated validation precondition.
        throw "Advanced ALNS documentation: scientific-components grid is missing." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    $insertAt = # Compute the insertion point relative to the matched page structure.
        $gridStart + # Compute the value assigned to the insert at.
        '<div class="grid">'.Length # Supply this markup fragment to the generated document.

    $card = @"
<div class="card">
<h3><a href="components/advanced-adaptive-large-neighborhood-search-components.html">Advanced ALNS Components</a></h3>
<div class="meta">Pair-coupled roulette &middot; alpha-UCB pair learning &middot; alternative acceptance adapters</div>
<span class="id">alns.advanced.*</span>
</div>
"@

    $homeContent = # Hold the home page text while updating its navigation.
        $homeContent.Insert( # Compute the value assigned to the home content.
            $insertAt,
            "`n" + $card)
} # Complete the actions selected by the expected content check.

Write-Utf8 $homePath $homeContent # Write the prepared text using the agreed UTF-8 encoding.
