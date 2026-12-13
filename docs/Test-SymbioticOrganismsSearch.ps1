[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param([string]$Root = (Split-Path -Parent $PSScriptRoot)) # Default to the repository containing this script while allowing an explicit checkout.
$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.
$catalogPath=Join-Path $Root "docs\algorithm-catalog.json" # Resolve the input path used for the subsequent read or validation.
$pagePath=Join-Path $Root "docs\\pages\\algorithms\\symbiotic-organisms-search-cheng-prayogo-2014.md" # Resolve the input path used for the subsequent read or validation.
$sourcePath=Join-Path $Root "src\\MetaheuristicsPlatform\\Algorithms\\SymbioticOrganismsSearch\\SymbioticOrganismsSearchOptimizer.cs" # Resolve the input path used for the subsequent read or validation.
foreach($requiredPath in @($catalogPath,$pagePath,$sourcePath)){if(-not(Test-Path -LiteralPath $requiredPath -PathType Leaf)){throw "Scientific contract missing required file '$requiredPath'."}} # Report the failure of this validation case and stop that path.
$catalog=[System.IO.File]::ReadAllText($catalogPath,[System.Text.Encoding]::UTF8)|ConvertFrom-Json # Set the catalog for the operations that follow.
$entry=@($catalog.algorithms|Where-Object{[string]$_.id -eq "symbiotic-organisms-search-cheng-prayogo-2014"}) # Set the entry for the operations that follow.
if($entry.Count -ne 1){throw "Scientific contract expected exactly one structured catalog entry for symbiotic-organisms-search-cheng-prayogo-2014."} # Report the failure of this validation case and stop that path.
if([string]$entry[0].doi -ne "10.1016/j.compstruc.2014.03.007"){throw "Scientific contract DOI mismatch for symbiotic-organisms-search-cheng-prayogo-2014."} # Report the failure of this validation case and stop that path.
if([string]$entry[0].class -ne "SymbioticOrganismsSearchOptimizer"){throw "Scientific contract runtime class mismatch for symbiotic-organisms-search-cheng-prayogo-2014."} # Report the failure of this validation case and stop that path.
if([string]$entry[0].factoryMode -ne "direct"){throw "Scientific contract requires direct factory mode for symbiotic-organisms-search-cheng-prayogo-2014."} # Report the failure of this validation case and stop that path.
$page=[System.IO.File]::ReadAllText($pagePath,[System.Text.Encoding]::UTF8) # Retain the page for rendering or validation.
if(-not $page.Contains("10.1016/j.compstruc.2014.03.007") -or -not $page.Contains("symbiotic-organisms-search-cheng-prayogo-2014") -or -not $page.Contains("### Update equations / iterations")){throw "Scientific contract page lacks structured identity/equation sections."} # Report the failure of this validation case and stop that path.
$source=[System.IO.File]::ReadAllText($sourcePath,[System.Text.Encoding]::UTF8) # Set the source for the operations that follow.
if(-not $source.Contains("MetaheuristicAlgorithmIds.SymbioticOrganismsSearch") -or -not $source.Contains("SymbioticOrganismsSearchReferences")){throw "Scientific contract source is not bound to the canonical ID/reference object."} # Report the failure of this validation case and stop that path.
Write-Host "Scientific structured contract GREEN: symbiotic-organisms-search-cheng-prayogo-2014" -ForegroundColor Green # Emit the operation status to the runner log.
