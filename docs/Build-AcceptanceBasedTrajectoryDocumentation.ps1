[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot), # Default source lookup to the repository containing the script.
    [string]$Site = (Join-Path (Split-Path -Parent $PSScriptRoot) "Documentation\site") # Default generated site output to the repository's documentation directory.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Html([string]$Value) { [System.Net.WebUtility]::HtmlEncode($Value) } # Complete this case before rejoining the enclosing operation.
function Write-Utf8File([string]$p,[string]$c) { # Define how the script writes generated text to disk.
    $d=Split-Path -Parent $p # Resolve the parent directory before writing the generated file.
    if ($d -and -not (Test-Path -LiteralPath $d)) { New-Item -ItemType Directory -Force -Path $d | Out-Null } # Check whether the selected path is available before using it.
    [System.IO.File]::WriteAllText($p,$c,[System.Text.UTF8Encoding]::new($false)) # Write the entire prepared artifact using the supplied encoding.
} # Finish the write before subsequent steps consume the generated artifact.

$catalogPath=Join-Path $Root "docs\acceptance-based-trajectory-catalog.json" # Resolve the input path used for the subsequent read or validation.
$catalog=[System.IO.File]::ReadAllText($catalogPath,[System.Text.Encoding]::UTF8)|ConvertFrom-Json # Set the catalog for the operations that follow.
$componentDirectory=Join-Path $Site "components" # Resolve the destination for generated component documentation.
New-Item -ItemType Directory -Force -Path $componentDirectory|Out-Null # Prepare the requested file or directory before consumers access it.
Copy-Item $catalogPath (Join-Path $Site "acceptance-based-trajectory-catalog.json") -Force # Stage a copy of the input artifact for the next build or validation step.

$implementedCount=@($catalog.entries|Where-Object { [string]$_.status -eq "implemented" }).Count # Record the implemented count for later validation or reporting.
$deferredCount=@($catalog.entries|Where-Object { [string]$_.status -ne "implemented" }).Count # Record the deferred count for later validation or reporting.

$cards=New-Object System.Collections.Generic.List[string] # Accumulate rendered cards before composing the page.
foreach($entry in @($catalog.entries)){ # Process the current catalog entry before advancing the input collection.
    $f=Html([string]$entry.formula) # Finish evaluating the enclosed input before the next operation.
    $fh=switch([string]$entry.formulaMode){ # Begin the work controlled by the preceding condition or operation.
        "math" {'<div class="math">\['+$f+'\]</div>'} # Complete this case before rejoining the enclosing operation.
        "prose" {'<div class="formula-note">'+$f+'</div>'} # Complete this case before rejoining the enclosing operation.
        default {throw "Unsupported formulaMode '$($entry.formulaMode)'."} # Report the failure of this validation case and stop that path.
    } # Complete the work in this scope before continuing the enclosing operation.
    $badge=if([string]$entry.status -eq "implemented"){"implemented"}else{"reviewed / deferred"} # Set the badge for the operations that follow.
    $cards.Add("<div class='card'><h3>$(Html([string]$entry.name)) <span class='badge'>$badge</span></h3><div class='meta'>$(Html([string]$entry.kind))</div>$fh<span class='id'>$(Html([string]$entry.id))</span></div>") # Add the prepared entry to the accumulated results.
} # Complete the work for the current catalog entry before moving to the next item.

# The following notes describe lines inside the literal template.
# Markup line 1. Select standards-mode HTML rendering.
# Markup line 3. Begin the page-level renderer setup.
# Markup line 4. Load the formula renderer without blocking parsing of the page.
# Markup line 5. Begin the visible page.
# Markup line 6. Group the links used to navigate the documentation site.
# Markup line 7. Begin the primary documentation content.
# Markup line 9. Lay out the generated cards in the site grid.
# Markup line 10. Begin a visually grouped documentation section.
# Markup line 11. Begin a visually grouped documentation section.
# Markup line 12. Finish the main documentation sections.
# The following notes describe lines inside the literal template.
# Template line 2. Set the document title presented by the browser.
# Template line 8. Provide the explanatory or navigation text associated with the surrounding section.
# Template line 0. Start the literal template consumed by the page or report generator.
# Template line 13. Close the literal template without adding characters to its rendered content.
$page=@"
<!doctype html><html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>Acceptance-Based Trajectory Methods &middot; MetaheuristicsPlatform</title><link rel="stylesheet" href="../assets/site.css">
<script>window.MathJax={tex:{inlineMath:[['\\(','\\)']],displayMath:[['\\[','\\]']]}};</script>
<script defer src="https://cdn.jsdelivr.net/npm/mathjax@3.2.2/es5/tex-chtml.js"></script></head>
<body><header><div class="wrap"><div class="brand"><a href="../index.html"><img src="../assets/metaheuristicsplatform-logo.svg" alt="MetaheuristicsPlatform"></a></div>
<nav><a href="../index.html">Home</a><a href="../index.html#algorithms">Algorithms</a><a href="../index.html#families">Families</a><a href="../api/index.html">API</a><a href="https://github.com/Lemoine-OR/MetaheuristicsPlatform">GitHub</a></nav></div></header>
<main class="wrap"><h1>Acceptance-Based Trajectory Methods</h1>
<p>Great Deluge, Record-to-Record Travel, final-form Late Acceptance Hill Climbing and Demon-Based Acceptance are executable. Extended/Flex Deluge, Demon-like credit-reset ILS and the Zimmermann-Salamon ensemble algorithm remain explicitly reviewed/deferred.</p>
<div class="grid">$($cards -join "`n")</div>
<div class="section"><h2>Scientific documentation</h2><p><a href="../api/acceptance_based_trajectory_methods.html"><strong>Open the complete Doxygen page</strong></a></p></div>
<div class="section"><h2>Machine-readable catalog</h2><p><a href="../acceptance-based-trajectory-catalog.json"><code>acceptance-based-trajectory-catalog.json</code></a></p></div>
</main><footer><div class="wrap">MetaheuristicsPlatform &middot; Lemoine-OR Algorithms &middot; Clean. Scientific. Open.</div></footer></body></html>
"@
Write-Utf8File (Join-Path $componentDirectory "acceptance-based-trajectory-methods.html") $page # Persist the prepared artifact using the agreed UTF-8 encoding.

$homePath=Join-Path $Site "index.html" # Locate the generated home page before inspecting or updating its links.
$homeContent=[System.IO.File]::ReadAllText($homePath,[System.Text.Encoding]::UTF8) # Retain the home content for rendering or validation.
if(-not $homeContent.Contains("components/acceptance-based-trajectory-methods.html")){ # Choose this path based on the expected content check.
    $marker='<h2 id="components">Scientific components</h2>' # Set the marker for the operations that follow.
    if($homeContent.Contains($marker)){ # Choose this path based on the expected content check.
        $g=$homeContent.IndexOf('<div class="grid">',$homeContent.IndexOf($marker)) # Finish evaluating the enclosed input before the next operation.
        if($g-lt 0){throw "Scientific-components grid missing."} # Report the failure of this validation case and stop that path.
        $at=$g+'<div class="grid">'.Length # Read the resulting count to check or report the collected entries.
        $card='<div class="card"><h3><a href="components/acceptance-based-trajectory-methods.html">Acceptance-Based Trajectory Methods</a></h3><div class="meta">GDA + RRT + LAHC + Demon executable &middot; Extended/Flex Deluge + distinct Demon variants reviewed/deferred</div><span class="id">acceptance.*</span></div>' # Set the card for the operations that follow.
        $homeContent=$homeContent.Insert($at,"`n"+$card) # Retain the home content for rendering or validation.
    }else{throw "Scientific components marker missing."} # Report the failure of this validation case and stop that path.
    Write-Utf8File $homePath $homeContent # Persist the prepared artifact using the agreed UTF-8 encoding.
} # Complete the actions selected by the expected content check.

foreach($id in @( # Gather the selected values as an array, even when there are zero or one results.
    "great-deluge-dueck-1993", # Keep this text entry in the order expected by its consumer.
    "record-to-record-travel-dueck-1993", # Keep this text entry in the order expected by its consumer.
    "late-acceptance-hill-climbing-burke-bykov-2017", # Keep this text entry in the order expected by its consumer.
    "demon-based-acceptance-talbi-2009" # Keep this text entry in the order expected by its consumer.
)){ # Finish collecting the input list before processing its entries.
    $algorithmPath=Join-Path $Site ("algorithms\"+$id+".html") # Resolve the algorithm path for the file operation that follows.
    $algorithmContent=[System.IO.File]::ReadAllText($algorithmPath,[System.Text.Encoding]::UTF8) # Retain the algorithm content for rendering or validation.
    if(-not $algorithmContent.Contains("components/acceptance-based-trajectory-methods.html")){ # Choose this path based on the expected content check.
        $section='<div class="section"><h2>Acceptance-family catalog</h2><p><a href="../components/acceptance-based-trajectory-methods.html"><strong>Open the acceptance-based trajectory method catalog</strong></a></p></div>' # Set the section for the operations that follow.
        $algorithmContent=$algorithmContent.Replace("</main>",$section+"`n</main>") # Retain the algorithm content for rendering or validation.
        Write-Utf8File $algorithmPath $algorithmContent # Persist the prepared artifact using the agreed UTF-8 encoding.
    } # Complete the actions selected by the expected content check.
} # Complete the work for the current stable identifier before moving to the next item.

Write-Host "Acceptance-based trajectory component documentation generated: $implementedCount implemented, $deferredCount reviewed/deferred." -ForegroundColor Green # Emit the operation status to the runner log.
