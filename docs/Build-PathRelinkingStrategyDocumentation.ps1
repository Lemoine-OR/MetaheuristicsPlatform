[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot), # Default source lookup to the repository containing the script.
    [string]$Site = (Join-Path (Split-Path -Parent $PSScriptRoot) "Documentation\site") # Default generated site output to the repository's documentation directory.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Html([string]$Value) { # Encode data before inserting it into HTML.
    return [System.Net.WebUtility]::HtmlEncode($Value)
} # Keep the HTML encoding local to this helper.

function Write-Utf8(
    [string]$Path,
    [string]$Content) {

    $directory = Split-Path -Parent $Path

    if ($directory -and -not (Test-Path -LiteralPath $directory)) {
        New-Item -ItemType Directory -Force -Path $directory | Out-Null
    }

    [System.IO.File]::WriteAllText( # Write the complete generated content to its destination.
        $Path,
        $Content,
        [System.Text.UTF8Encoding]::new($false))
} # Finish writing the generated text before continuing with downstream checks.

$catalogPath = # Resolve the catalog path before reading its records.
    Join-Path $Root "docs\path-relinking-strategy-catalog.json"

if (-not (Test-Path -LiteralPath $catalogPath)) {
    throw "Path Relinking documentation: strategy catalog is missing."
}

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $catalogPath, # Supply the path to the catalog used by this check.
        [System.Text.Encoding]::UTF8) |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$componentDirectory =
    Join-Path $Site "components"

New-Item `
    -ItemType Directory `
    -Force `
    -Path $componentDirectory |
    Out-Null

Copy-Item `
    -LiteralPath $catalogPath `
    -Destination (Join-Path $Site "path-relinking-strategy-catalog.json") `
    -Force

$cards =
    New-Object System.Collections.Generic.List[string]

foreach ($entry in @($catalog.implemented)) {
    $formula = Html ([string]$entry.formula)
    $formulaMode = [string]$entry.formulaMode

    $formulaHtml =
        switch ($formulaMode) {
            "math" {
                '<div class="math">\[' + $formula + '\]</div>'
            }

            "prose" {
                '<div class="formula-note">' + $formula + '</div>'
            }

            default {
                throw "Path Relinking documentation: unsupported formulaMode '$formulaMode' for '$($entry.id)'."
            }
        }

    $cards.Add(@"
<div class="card">
<h3>$(Html ([string]$entry.name)) <span class="badge">implemented</span></h3>
<div class="meta">$(Html ([string]$entry.kind))</div>
$formulaHtml
<span class="id">$(Html ([string]$entry.id))</span>
</div>
"@)
}

foreach ($entry in @($catalog.reviewedDeferred)) {
    $formula = Html ([string]$entry.formula)
    $formulaMode = [string]$entry.formulaMode

    $formulaHtml =
        switch ($formulaMode) {
            "math" {
                '<div class="math">\[' + $formula + '\]</div>'
            }

            "prose" {
                '<div class="formula-note">' + $formula + '</div>'
            }

            default {
                throw "Path Relinking documentation: unsupported formulaMode '$formulaMode' for '$($entry.id)'."
            }
        }

    $cards.Add(@"
<div class="card">
<h3>$(Html ([string]$entry.name)) <span class="badge">reviewed / deferred</span></h3>
<div class="meta">$(Html ([string]$entry.reason))</div>
$formulaHtml
<span class="id">$(Html ([string]$entry.id))</span>
</div>
"@)
}

$referenceLines =
    New-Object System.Collections.Generic.List[string]

foreach ($reference in @($catalog.references)) {
    $referenceLines.Add(
        (Html ([string]$reference.publication)) +
        " &middot; DOI: <code>" +
        (Html ([string]$reference.doi)) +
        "</code>")
}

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

$componentPage =
    Join-Path $componentDirectory "path-relinking-strategies.html"

Write-Utf8 $componentPage $page

$homePath =
    Join-Path $Site "index.html"

if (-not (Test-Path -LiteralPath $homePath)) {
    throw "Path Relinking documentation: generated home page is missing."
}

$homeContent = # Hold the home page text while updating its navigation.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $homePath,
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

$homeCard = @"
<div class="card">
<h3><a href="components/path-relinking-strategies.html">Advanced Path Relinking Strategies</a></h3>
<div class="meta">7 executable strategies &middot; forward / backward / back-and-forward / mixed &middot; truncation &middot; greedy-randomized RCL &middot; generational evolutionary PR</div>
<span class="id">pr.*</span>
</div>
"@

$componentsMarker =
    '<h2 id="components">Scientific components</h2>'

if ($homeContent.Contains(
    "components/path-relinking-strategies.html")) {
    # Idempotent no-op.
}
elseif ($homeContent.Contains($componentsMarker)) {
    $gridStart =
        $homeContent.IndexOf(
            '<div class="grid">',
            $homeContent.IndexOf($componentsMarker))

    if ($gridStart -lt 0) {
        throw "Path Relinking documentation: scientific-components grid is missing."
    }

    $insertAt =
        $gridStart + '<div class="grid">'.Length

    $homeContent = # Hold the home page text while updating its navigation.
        $homeContent.Insert(
            $insertAt,
            "`n" + $homeCard)
}
else {
    if (-not $homeContent.Contains("</main>")) {
        throw "Path Relinking documentation: unable to inject Scientific components."
    }

    $newSection = @"
<h2 id="components">Scientific components</h2>
<div class="grid">
$homeCard
</div>
"@

    $homeContent = # Hold the home page text while updating its navigation.
        $homeContent.Replace(
            "</main>",
            $newSection + "`n</main>")
}

Write-Utf8 $homePath $homeContent

$algorithmPath =
    Join-Path $Site "algorithms\grasp-path-relinking.html"

if (-not (Test-Path -LiteralPath $algorithmPath)) {
    throw "Path Relinking documentation: generated GRASP-PR algorithm page is missing."
}

$algorithmContent =
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $algorithmPath,
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

if (-not $algorithmContent.Contains(
    "components/path-relinking-strategies.html")) {

    $section = @"
<div class="section">
<h2>Advanced Path Relinking strategy catalog</h2>
<p><a href="../components/path-relinking-strategies.html"><strong>Open the complete Advanced Path Relinking Strategies catalog</strong></a></p>
</div>
"@

    if (-not $algorithmContent.Contains("</main>")) {
        throw "Path Relinking documentation: unable to inject strategy-catalog link into GRASP-PR page."
    }

    $algorithmContent =
        $algorithmContent.Replace(
            "</main>",
            $section + "`n</main>")

    Write-Utf8 $algorithmPath $algorithmContent
}

Write-Host (
    "Advanced Path Relinking component documentation generated: {0} executable, {1} reviewed/deferred." -f
    @($catalog.implemented).Count,
    @($catalog.reviewedDeferred).Count
) -ForegroundColor Green