[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.

    if(-not (Test-Path -LiteralPath $path)) { # Check that the required path exists before accessing it.
        throw "Advanced Scatter Search validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

function Require-Contains([string]$Relative,[string[]]$Markers) { # Define a reusable check for required text in an input file.
    $text = Read-Utf8 $Relative # Read the requested source with explicit UTF-8 decoding.

    foreach($marker in $Markers) { # Visit each required marker and report it precisely if absent.
        if(-not $text.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
            throw "Advanced Scatter Search validation: '$Relative' is missing '$marker'." # Report the missing marker so the affected input can be identified.
        } # Continue only after the expected content has been found.
    } # Finish checking this marker before advancing the required list.
} # Return successfully once every required marker has been checked.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") | # Compute the value assigned to the version.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if([version]([string]$version.version) -lt [version]"0.40.0") { # Check the repository version against the guard used by this validator.
    throw "Advanced Scatter Search validation: expected version 0.40.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\ScatterSearch\AdvancedScatterSearchStrategies.cs" @( # Resolve this input relative to the repository before testing its content.
        "ScatterSearchReferenceSetRefreshMode", # Require this specific source or documentation marker in the checked file.
        "DynamicImmediate", # Require this specific source or documentation marker in the checked file.
        "IScatterSearchReferenceSetRebuildingMethod", # Require this specific source or documentation marker in the checked file.
        "TwoTierScatterSearchReferenceSetUpdateMethod", # Require this specific source or documentation marker in the checked file.
        "MinimumQualityDistance", # Require this specific source or documentation marker in the checked file.
        "MinimumDistanceExcluding", # Require this specific source or documentation marker in the checked file.
        "MaxMinScatterSearchReferenceSetRebuildingMethod", # Require this specific source or documentation marker in the checked file.
        "qualityTier", # Require this specific source or documentation marker in the checked file.
        "GloverScatterSearchSubsetGenerationMethod", # Require this specific source or documentation marker in the checked file.
        "FindBestOutside" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\ScatterSearch\ScatterSearchComponentIds.cs" @( # Resolve this input relative to the repository before testing its content.
        "ss.refset.update.dynamic-refresh", # Require the stable component key used by discovery and documentation.
        "ss.refset.update.two-tier", # Require the stable component key used by discovery and documentation.
        "ss.refset.rebuild.max-min", # Require the stable component key used by discovery and documentation.
        "ss.diversity.minimum-distance", # Require the stable component key used by discovery and documentation.
        "ss.subsets.glover-types-1-4", # Require the stable component key used by discovery and documentation.
        "ss.refset.update.three-tier-good-generators", # Require the stable component key used by discovery and documentation.
        "ss.diversity.hashing" # Require the stable component key used by discovery and documentation.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\ScatterSearch\ScatterSearchOptimizer.cs" @( # Resolve this input relative to the repository before testing its content.
        "_referenceSetRebuilding", # Require this specific source or documentation marker in the checked file.
        "ReferenceSetRefreshMode", # Require this specific source or documentation marker in the checked file.
        "DynamicImmediate", # Require this specific source or documentation marker in the checked file.
        "MaximumReferenceSetRebuilds", # Require this specific source or documentation marker in the checked file.
        "RebuildDiversificationPopulationSize", # Require this specific source or documentation marker in the checked file.
        "TryRebuild" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\ScatterSearch\ScatterSearchParameters.cs" @( # Resolve this input relative to the repository before testing its content.
        "ReferenceSetRefreshMode", # Require this specific source or documentation marker in the checked file.
        "MaximumReferenceSetRebuilds", # Require this specific source or documentation marker in the checked file.
        "RebuildDiversificationPopulationSize" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "tests\MetaheuristicsPlatform.Tests\AdvancedScatterSearchTests.cs" @( # Resolve this input relative to the repository before testing its content.
        "AdvancedComponentIdsAreStable", # Require this specific source or documentation marker in the checked file.
        "TwoTierUpdateImprovesQualityTier", # Require this specific source or documentation marker in the checked file.
        "TwoTierUpdateCanImproveDiversityTierWithoutImprovingQuality", # Require this specific source or documentation marker in the checked file.
        "MinimumDiversityThresholdFiltersQualityTier", # Require this specific source or documentation marker in the checked file.
        "GloverSubsetFamiliesGenerateRepresentativeTypesOneToFour", # Require this specific source or documentation marker in the checked file.
        "MaxMinRebuildPreservesQualityTierAndRefreshesDiversityTier", # Require this specific source or documentation marker in the checked file.
        "DynamicRefreshCombinesNewReferenceSolutionBeforeStaleScheduleContinues", # Require this specific source or documentation marker in the checked file.
        "DiversityReplacementExcludesTheMemberBeingReplaced", # Require this specific source or documentation marker in the checked file.
        "RebuildPreservesBestQualityMembersRegardlessOfStorageOrder" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\advanced-scatter-search-catalog.json") | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entries = @($catalog.entries) # Collect the entries for the next processing step.
$implemented = @($entries | Where-Object status -eq "implemented") # Set the implemented for the operations that follow.
$deferred = @($entries | Where-Object status -eq "reviewed/deferred") # Set the deferred for the operations that follow.

if($implemented.Count -ne 5) { # Check the number of matching entries before using the result.
    throw "Advanced Scatter Search validation: expected exactly 5 implemented entries." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if($deferred.Count -ne 6) { # Check the number of matching entries before using the result.
    throw "Advanced Scatter Search validation: expected exactly 6 reviewed/deferred entries." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if([string]$catalog.algorithmId -ne "scatter-search-marti-laguna-glover-2006") { # Check the stated validation precondition.
    throw "Advanced Scatter Search validation: canonical public Scatter Search ID changed." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\components\advanced-scatter-search-strategies.md" @( # Resolve this input relative to the repository before testing its content.
        "@page advanced_scatter_search_strategies", # Require this specific source or documentation marker in the checked file.
        "ss.refset.update.dynamic-refresh", # Require the stable component key used by discovery and documentation.
        "ss.refset.update.two-tier", # Require the stable component key used by discovery and documentation.
        "ss.refset.rebuild.max-min", # Require the stable component key used by discovery and documentation.
        "ss.diversity.minimum-distance", # Require the stable component key used by discovery and documentation.
        "ss.subsets.glover-types-1-4", # Require the stable component key used by discovery and documentation.
        "10.1016/j.ejor.2004.08.004", # Require the recorded publication DOI to remain present.
        "10.1007/978-1-4615-0337-8", # Require the recorded publication DOI to remain present.
        "10.1007/978-3-540-39930-8_4" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\Build-AdvancedScatterSearchDocumentation.ps1" @( # Resolve this input relative to the repository before testing its content.
        "Advanced Scatter Search Strategies", # Require this specific source or documentation marker in the checked file.
        "advanced-scatter-search-strategies.html", # Require this specific source or documentation marker in the checked file.
        "advanced-scatter-search-catalog.json", # Require this specific source or documentation marker in the checked file.
        "formulaMode", # Require this specific source or documentation marker in the checked file.
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    ) # Finish the markers required for this file before moving to the next check.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> `
    "Advanced Scatter Search validation passed: 5 executable generic ss.* components + 6 scientifically reviewed/deferred advanced designs; canonical public algorithm count unchanged." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
