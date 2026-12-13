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

function Write-Utf8(
    [string]$Path,
    [string]$Content) {

    $directory = Split-Path -Parent $Path # Resolve the directory for the file operation that follows.

    if ($directory -and -not (Test-Path -LiteralPath $directory)) { # Choose this path based on the path existence check.
        New-Item -ItemType Directory -Force -Path $directory | Out-Null # Prepare the requested file or directory before consumers access it.
    } # Complete the actions selected by the path existence check.

    [System.IO.File]::WriteAllText( # Write the complete generated content to its destination.
        $Path,
        $Content,
        [System.Text.UTF8Encoding]::new($false)) # Run the new operation using the supplied arguments.
} # Finish writing the generated text before continuing with downstream checks.

$catalogPath = # Resolve the catalog path before reading its records.
    Join-Path $Root "docs\advanced-variable-neighborhood-search-catalog.json" # Resolve the child location relative to the selected base path.

if (-not (Test-Path -LiteralPath $catalogPath)) { # Check that the required path exists before accessing it.
    throw "Advanced VNS documentation: catalog is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $catalogPath, # Supply the path to the catalog used by this check.
        [System.Text.Encoding]::UTF8) |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$componentDirectory = # Resolve the destination for generated component documentation.
    Join-Path $Site "components" # Place component pages under the generated site root.

New-Item <# Prepare the requested file or directory before consumers access it. #> <# Prepare the requested file or directory before consumers access it. #> <# Prepare the requested file or directory before consumers access it. #> <# Prepare the requested file or directory before consumers access it. #> `
    -ItemType Directory <# Supply the item type option for this command. #> <# Supply the item type option for this command. #> `
    -Force <# Allow this operation to proceed when the expected destination already exists. #> <# Allow this operation to proceed when the expected destination already exists. #> <# Allow this operation to proceed when the expected destination already exists. #> <# Allow this operation to proceed when the expected destination already exists. #> <# Allow this operation to proceed when the expected destination already exists. #> `
    -Path $componentDirectory | # Use this path as the location for the file operation.
    Out-Null # Discard the success output so only the operation side effect remains.

Copy-Item <# Stage the source artifact at the destination expected by downstream consumers. #> <# Stage a copy of the input artifact for the next build or validation step. #> <# Stage a copy of the input artifact for the next build or validation step. #> <# Stage a copy of the input artifact for the next build or validation step. #> <# Stage a copy of the input artifact for the next build or validation step. #> <# Stage a copy of the input artifact for the next build or validation step. #> <# Stage a copy of the input artifact for the next build or validation step. #> `
    -LiteralPath $catalogPath <# Use this path literally so metacharacters do not change the selected input. #> <# Use this path literally so metacharacters do not change the selected input. #> <# Use this path literally so metacharacters do not change the selected input. #> <# Use this path literally so metacharacters do not change the selected input. #> <# Use this path literally so metacharacters do not change the selected input. #> `
    -Destination (Join-Path $Site "advanced-variable-neighborhood-search-catalog.json") <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Place the output in this explicit destination. #> <# Place the output in this explicit destination. #> <# Place the output in this explicit destination. #> <# Place the output in this explicit destination. #> <# Place the output in this explicit destination. #> `
    -Force # Allow this operation to proceed when the expected destination already exists.

$cards = # Accumulate rendered cards before composing the page.
    New-Object System.Collections.Generic.List[string] # Compute the value assigned to the cards.

foreach ($entry in @($catalog.executable)) { # Process the current catalog entry before advancing the input collection.
    $cards.Add(@"
<div class="card">
<h3>$(Html ([string]$entry.acronym)) &mdash; $(Html ([string]$entry.id)) <span class="badge">executable</span></h3>
<div class="meta">$(Html ([string]$entry.description))</div>
<span class="id">$(Html ([string]$entry.id))</span>
</div>
"@)
} # Complete the work for the current catalog entry before moving to the next item.

foreach ($entry in @($catalog.reviewedDeferred)) { # Process the current catalog entry before advancing the input collection.
    $cards.Add(@"
<div class="card">
<h3>$(Html ([string]$entry.acronym)) &mdash; $(Html ([string]$entry.id)) <span class="badge">reviewed / deferred</span></h3>
<div class="meta">$(Html ([string]$entry.reason))</div>
<span class="id">$(Html ([string]$entry.id))</span>
</div>
"@)
} # Complete the work for the current catalog entry before moving to the next item.

$referenceLines = # Set the reference lines for the operations that follow.
    New-Object System.Collections.Generic.List[string] # Compute the value assigned to the reference lines.

foreach ($reference in @($catalog.references)) { # Handle each entry in the supplied collection before moving to the next one.
    $referenceLines.Add( # Add the prepared entry to the accumulated results.
        (Html ([string]$reference.publication)) +
        " &middot; DOI: <code>" +
        (Html ([string]$reference.doi)) +
        "</code>") # Supply this markup fragment to the generated document.
} # Finish the per-entry work before advancing the enumeration.

$page = @"
<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<title>Advanced Variable Neighborhood Search Variants &middot; MetaheuristicsPlatform</title>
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
<h1>Advanced Variable Neighborhood Search Variants</h1>
<p>This catalog distinguishes the three executable advanced VNS variants introduced in v0.27.0 from VNDS, which is scientifically reviewed but intentionally deferred until a generic decomposition/subproblem abstraction exists.</p>
<div class="grid">
$($cards -join "`n")
</div>
<div class="section">
<h2>Scientific references</h2>
<p>$($referenceLines -join "<br>")</p>
</div>
<div class="section">
<h2>Machine-readable catalog</h2>
<p><a href="../advanced-variable-neighborhood-search-catalog.json">Open <code>advanced-variable-neighborhood-search-catalog.json</code></a></p>
</div>
</main>
<footer><div class="wrap">MetaheuristicsPlatform &middot; Lemoine-OR Algorithms &middot; Clean. Scientific. Open.</div></footer>
</body></html>
"@

$componentPage = # Retain the component page for rendering or validation.
    Join-Path $componentDirectory "advanced-variable-neighborhood-search-variants.html" # Resolve the child location relative to the selected base path.

Write-Utf8 $componentPage $page # Write the prepared text using the agreed UTF-8 encoding.

$homePath = # Locate the generated home page before inspecting or updating its links.
    Join-Path $Site "index.html" # Use the generated site root to locate the home page.

if (-not (Test-Path -LiteralPath $homePath)) { # Check that the required path exists before accessing it.
    throw "Advanced VNS documentation: generated home page is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$homeContent = # Hold the home page text while updating its navigation.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $homePath,
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

$homeCard = @"
<div class="card">
<h3><a href="components/advanced-variable-neighborhood-search-variants.html">Advanced Variable Neighborhood Search Variants</a></h3>
<div class="meta">3 executable variants (RVNS / GVNS / SVNS) &middot; VNDS reviewed/deferred until a decomposition contract exists</div>
<span class="id">vns.variants</span>
</div>
"@

$componentsMarker = # Set the components marker for the operations that follow.
    '<h2 id="components">Scientific components</h2>' # Compute the value assigned to the components marker.

if ($homeContent.Contains(
    "components/advanced-variable-neighborhood-search-variants.html")) { # Identify the source or generated artifact consumed by this operation.
    # Idempotent no-op.
} # Complete the actions selected by the expected content check.
elseif ($homeContent.Contains($componentsMarker)) { # Choose this path based on the expected content check.
    $gridStart = # Locate the component grid within the target page.
        $homeContent.IndexOf( # Compute the value assigned to the grid start.
            '<div class="grid">', # Supply this markup fragment to the generated document.
            $homeContent.IndexOf($componentsMarker)) # Locate the marker used to anchor the next operation.

    if ($gridStart -lt 0) { # Check the stated validation precondition.
        throw "Advanced VNS documentation: scientific-components grid is missing." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    $insertAt = # Compute the insertion point relative to the matched page structure.
        $gridStart + '<div class="grid">'.Length # Compute the value assigned to the insert at.

    $homeContent = # Hold the home page text while updating its navigation.
        $homeContent.Insert( # Compute the value assigned to the home content.
            $insertAt,
            "`n" + $homeCard)
} # Complete the actions selected by the expected content check.
else {
    if (-not $homeContent.Contains("</main>")) { # Check that this source or generated artifact contains the required marker.
        throw "Advanced VNS documentation: unable to inject Scientific components." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    $newSection = @"
<h2 id="components">Scientific components</h2>
<div class="grid">
$homeCard
</div>
"@

    $homeContent = # Hold the home page text while updating its navigation.
        $homeContent.Replace( # Compute the value assigned to the home content.
            "</main>", # Supply this markup fragment to the generated document.
            $newSection + "`n</main>")
} # Finish the condition-dependent work before resuming the surrounding operation.

Write-Utf8 $homePath $homeContent # Write the prepared text using the agreed UTF-8 encoding.

foreach ($algorithmPageName in @(
    "variable-neighborhood-search-mladenovic-hansen.html", # Identify the source or generated artifact consumed by this operation.
    "reduced-variable-neighborhood-search.html", # Identify the source or generated artifact consumed by this operation.
    "general-variable-neighborhood-search.html", # Identify the source or generated artifact consumed by this operation.
    "skewed-variable-neighborhood-search-hansen-mladenovic-2001.html" # Identify the source or generated artifact consumed by this operation.
)) { # Finish collecting the input list before processing its entries.
    $algorithmPath = # Resolve the algorithm path for the file operation that follows.
        Join-Path $Site ("algorithms\" + $algorithmPageName) # Resolve the child location relative to the selected base path.

    if (-not (Test-Path -LiteralPath $algorithmPath)) { # Check that the required path exists before accessing it.
        throw "Advanced VNS documentation: generated algorithm page '$algorithmPageName' is missing." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    $content = # Keep the current input text available for the checks or transformations below.
        [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
            $algorithmPath,
            [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

    if (-not $content.Contains(
        "components/advanced-variable-neighborhood-search-variants.html")) { # Identify the source or generated artifact consumed by this operation.

        $section = @"
<div class="section">
<h2>Advanced VNS variant catalog</h2>
<p><a href="../components/advanced-variable-neighborhood-search-variants.html"><strong>Open the complete Advanced Variable Neighborhood Search Variants catalog</strong></a></p>
</div>
"@

        if (-not $content.Contains("</main>")) { # Check that this source or generated artifact contains the required marker.
            throw "Advanced VNS documentation: unable to inject component link into '$algorithmPageName'." # Report the missing marker so the affected input can be identified.
        } # Continue only after the expected content has been found.

        $content = # Keep the current input text available for the checks or transformations below.
            $content.Replace( # Compute the value assigned to the content.
                "</main>", # Supply this markup fragment to the generated document.
                $section + "`n</main>")

        Write-Utf8 $algorithmPath $content # Write the prepared text using the agreed UTF-8 encoding.
    } # Complete the actions selected by the expected content check.
} # Finish the per-entry work before advancing the enumeration.

Write-Host "Advanced VNS component documentation generated." -ForegroundColor Green # Emit the operation status to the runner log.
