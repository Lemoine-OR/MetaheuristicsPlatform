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
        $content,
        (New-Object System.Text.UTF8Encoding($false)))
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
).Count
$reviewedCount = @( # Keep the count for the later report or validation condition.
    $entries | # Pass the selected output into the pipeline ending in Where-Object.
    Where-Object availability -eq "reviewed-composite" # Keep only the entries matching the following predicate.
).Count

$componentDirectory = # Resolve the destination for generated component documentation.
    Join-Path $Site "components" # Place component pages under the generated site root.
New-Item -ItemType Directory -Force -Path $componentDirectory | Out-Null # Prepare the requested file or directory before consumers access it.

Copy-Item <# Stage the source artifact at the destination expected by downstream consumers. #> <# Stage a copy of the input artifact for the next build or validation step. #> <# Stage a copy of the input artifact for the next build or validation step. #> <# Stage a copy of the input artifact for the next build or validation step. #> <# Stage a copy of the input artifact for the next build or validation step. #> <# Stage a copy of the input artifact for the next build or validation step. #> <# Stage a copy of the input artifact for the next build or validation step. #> `
    -LiteralPath $catalogPath <# Use this path literally so metacharacters do not change the selected input. #> <# Use this path literally so metacharacters do not change the selected input. #> <# Use this path literally so metacharacters do not change the selected input. #> <# Use this path literally so metacharacters do not change the selected input. #> <# Use this path literally so metacharacters do not change the selected input. #> `
    -Destination (Join-Path $Site "sa-cooling-catalog.json") <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Place the output in this explicit destination. #> <# Place the output in this explicit destination. #> <# Place the output in this explicit destination. #> <# Place the output in this explicit destination. #> <# Place the output in this explicit destination. #> `
    -Force # Allow this operation to proceed when the expected destination already exists.

$cards = New-Object System.Collections.Generic.List[string] # Accumulate rendered cards before composing the page.

foreach ($entry in $entries) { # Process the current catalog entry before advancing the input collection.
    $status = # Set the status for the operations that follow.
        if ([string]$entry.availability -eq "implemented") { # Apply this part of the workflow only when its input or state condition holds.
            "implemented"
        } # Return to the common path after the condition-dependent work.
        else {
            "reviewed composite"
        } # Finish the condition-dependent work before resuming the surrounding operation.

    $doi = # Set the doi for the operations that follow.
        if ([string]::IsNullOrWhiteSpace([string]$entry.doi)) { # Choose this path based on whether the required text is present.
            ""
        } # Complete the actions selected by whether the required text is present.
        else {
            "<br><strong>DOI:</strong> <code>$(Html ([string]$entry.doi))</code>"
        } # Finish the condition-dependent work before resuming the surrounding operation.

    $formulaMode = # Set the formula mode for the operations that follow.
        [string]$entry.formulaMode # Compute the value assigned to the formula mode.

    $formulaBlock = # Set the formula block for the operations that follow.
        switch ($formulaMode) { # Compute the value assigned to the formula block.
            "math" {
                '<div class="math">\[' + # Supply this markup fragment to the generated document.
                (Html ([string]$entry.formula)) +
                '\]</div>'
            } # Finish producing the outcome of this selected case.

            "prose" {
                '<div class="formula-note"><strong>Scientific model:</strong> ' + # Supply this markup fragment to the generated document.
                (Html ([string]$entry.formula)) +
                '</div>' # Supply this markup fragment to the generated document.
            } # Finish producing the outcome of this selected case.

            default {
                throw "Unsupported formulaMode '$formulaMode' for '$($entry.id)'."
            } # Finish producing the outcome of this selected case.
        }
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
"@)
} # Complete the work for the current catalog entry before moving to the next item.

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
        $homeSection + "`n</main>")
Write-Utf8 $homePath $homeContent # Write the prepared text using the agreed UTF-8 encoding.

$saPath = # Resolve the sa path for the file operation that follows.
    Join-Path $Site "algorithms\simulated-annealing-metropolis.html" # Resolve the child location relative to the selected base path.

if (-not (Test-Path -LiteralPath $saPath)) { # Check that the required path exists before accessing it.
    throw "SA cooling documentation: generated Simulated Annealing page is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$saPage = # Retain the sa page for rendering or validation.
    [System.IO.File]::ReadAllText($saPath) # Compute the value assigned to the sa page.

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
        $saSection + "`n</main>")
Write-Utf8 $saPath $saPage # Write the prepared text using the agreed UTF-8 encoding.

Write-Host ( # Emit the operation status to the runner log.
    "SA cooling documentation generated: {0} executable schedules, {1} reviewed-composite controllers." -f
    $implementedCount,
    $reviewedCount) -ForegroundColor Green
