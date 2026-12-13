[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param([string]$Root = (Split-Path -Parent $PSScriptRoot)) # Default to the repository containing this script while allowing an explicit checkout.
$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.
$catalogPath=Join-Path $Root "docs\algorithm-catalog.json" # Resolve the input path used for the subsequent read or validation.
$pagePath=Join-Path $Root "docs\\pages\\algorithms\\multi-verse-optimizer-mirjalili-mirjalili-hatamlou-2016.md" # Resolve the input path used for the subsequent read or validation.
$sourcePath=Join-Path $Root "src\\MetaheuristicsPlatform\\Algorithms\\MultiVerseOptimizer\\MultiVerseOptimizer.cs" # Resolve the input path used for the subsequent read or validation.
foreach($requiredPath in @($catalogPath,$pagePath,$sourcePath)){if(-not(Test-Path -LiteralPath $requiredPath -PathType Leaf)){throw "Scientific contract missing required file '$requiredPath'."}} # Report the failure of this validation case and stop that path.
$catalog=[System.IO.File]::ReadAllText($catalogPath,[System.Text.Encoding]::UTF8)|ConvertFrom-Json # Set the catalog for the operations that follow.
$entry=@($catalog.algorithms|Where-Object{[string]$_.id -eq "multi-verse-optimizer-mirjalili-mirjalili-hatamlou-2016"}) # Set the entry for the operations that follow.
if($entry.Count -ne 1){throw "Scientific contract expected exactly one structured catalog entry for multi-verse-optimizer-mirjalili-mirjalili-hatamlou-2016."} # Report the failure of this validation case and stop that path.
if([string]$entry[0].doi -ne "10.1007/s00521-015-1870-7"){throw "Scientific contract DOI mismatch for multi-verse-optimizer-mirjalili-mirjalili-hatamlou-2016."} # Report the failure of this validation case and stop that path.
if([string]$entry[0].class -ne "MultiVerseOptimizer"){throw "Scientific contract runtime class mismatch for multi-verse-optimizer-mirjalili-mirjalili-hatamlou-2016."} # Report the failure of this validation case and stop that path.
if([string]$entry[0].factoryMode -ne "direct"){throw "Scientific contract requires direct factory mode for multi-verse-optimizer-mirjalili-mirjalili-hatamlou-2016."} # Report the failure of this validation case and stop that path.
$page=[System.IO.File]::ReadAllText($pagePath,[System.Text.Encoding]::UTF8) # Retain the page for rendering or validation.
if(-not $page.Contains("10.1007/s00521-015-1870-7") -or -not $page.Contains("multi-verse-optimizer-mirjalili-mirjalili-hatamlou-2016") -or -not $page.Contains("### Update equations / iterations")){throw "Scientific contract page lacks structured identity/equation sections."} # Report the failure of this validation case and stop that path.
$source=[System.IO.File]::ReadAllText($sourcePath,[System.Text.Encoding]::UTF8) # Set the source for the operations that follow.
if(-not $source.Contains("MetaheuristicAlgorithmIds.MultiVerseOptimizer") -or -not $source.Contains("MultiVerseOptimizerReferences")){throw "Scientific contract source is not bound to the canonical ID/reference object."} # Report the failure of this validation case and stop that path.
Write-Host "Scientific structured contract GREEN: multi-verse-optimizer-mirjalili-mirjalili-hatamlou-2016" -ForegroundColor Green # Emit the operation status to the runner log.
