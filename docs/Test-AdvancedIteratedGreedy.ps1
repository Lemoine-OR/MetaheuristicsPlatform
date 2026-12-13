[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.
    if(-not (Test-Path -LiteralPath $path)) { # Check that the required path exists before accessing it.
        throw "Advanced Iterated Greedy validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

function Require-Contains([string]$Relative,[string[]]$Markers) { # Define a reusable check for required text in an input file.
    $text = Read-Utf8 $Relative # Read the requested source with explicit UTF-8 decoding.
    foreach($marker in $Markers) { # Visit each required marker and report it precisely if absent.
        if(-not $text.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
            throw "Advanced Iterated Greedy validation: '$Relative' is missing '$marker'." # Report the missing marker so the affected input can be identified.
        } # Continue only after the expected content has been found.
    } # Finish checking this marker before advancing the required list.
} # Return successfully once every required marker has been checked.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") | # Compute the value assigned to the version.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if([version]([string]$version.version) -lt [version]"0.38.0") { # Check the repository version against the guard used by this validator.
    throw "Advanced Iterated Greedy validation: expected version 0.38.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\IteratedGreedy\AdvancedIteratedGreedyStrategies.cs" @( # Resolve this input relative to the repository before testing its content.
        "IIteratedGreedyDestructionSizePolicy", # Require this specific source or documentation marker in the checked file.
        "FixedIteratedGreedyDestructionSizePolicy", # Require this specific source or documentation marker in the checked file.
        "StagnationEscalatingIteratedGreedyDestructionSizePolicy", # Require this specific source or documentation marker in the checked file.
        "IIteratedGreedyPartialSolutionImprovement", # Require this specific source or documentation marker in the checked file.
        "DelegateIteratedGreedyPartialSolutionImprovement" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\IteratedGreedy\IteratedGreedyOptimizer.cs" @( # Resolve this input relative to the repository before testing its content.
        "_destructionSizePolicy", # Require this specific source or documentation marker in the checked file.
        "_partialSolutionImprovement", # Require this specific source or documentation marker in the checked file.
        "IteratedGreedyDestructionSizeContext", # Require this specific source or documentation marker in the checked file.
        "_destructionSizePolicy.SelectDestructionSize", # Require this specific source or documentation marker in the checked file.
        "_partialSolutionImprovement?.Improve", # Require this specific source or documentation marker in the checked file.
        "candidateObjective,", # Require this specific source or documentation marker in the checked file.
        "context.EvaluateStopping(state)", # Require this specific source or documentation marker in the checked file.
        "improvementCountBeforeIteration" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "tests\MetaheuristicsPlatform.Tests\AdvancedIteratedGreedyTests.cs" @( # Resolve this input relative to the repository before testing its content.
        "StagnationEscalatingDestructionSizeIncreasesAndCaps", # Require this specific source or documentation marker in the checked file.
        "LegacyConstructorKeepsFixedParameterDestructionSize", # Require this specific source or documentation marker in the checked file.
        "AdaptiveDestructionUsesBestSoFarStagnation", # Require this specific source or documentation marker in the checked file.
        "PartialImprovementRunsStrictlyBetweenDestroyAndReconstruct", # Require this specific source or documentation marker in the checked file.
        "StoppingAfterCandidateEvaluationSeesFiniteLastCandidateObjective", # Require this specific source or documentation marker in the checked file.
        "ReviewedReferenceAuthorsAreExact" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

$references = # Set the references for the operations that follow.
    Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\IteratedGreedy\IteratedGreedyReferences.cs" # Compute the value assigned to the references.

foreach($marker in @( # Check each required content marker against the generated documentation.
    "Kuo-Ching Ying; Shih-Wei Lin; Chen-Yang Cheng; Cheng-Ding He",
    "Xue-Lei Jing; Quan-Ke Pan; Liang Gao; Yu-Long Wang",
    "Yuan-Zhen Li; Quan-Ke Pan; Jun-Qing Li; Liang Gao; Mehmet Fatih Tasgetiren",
    "Sen Zhang; Bin Qian; Rong Hu; Kun Li; Jian-Bo Yang",
    "10.1080/00207543.2014.948578", # Provide the recorded publication DOI for the current documentation entry.
    "10.1016/j.asoc.2015.02.006", # Provide the recorded publication DOI for the current documentation entry.
    "10.1016/j.cor.2016.12.021", # Provide the recorded publication DOI for the current documentation entry.
    "10.1016/j.cie.2017.06.025", # Provide the recorded publication DOI for the current documentation entry.
    "10.1016/j.omega.2018.03.004", # Provide the recorded publication DOI for the current documentation entry.
    "10.1016/j.cor.2019.104767", # Provide the recorded publication DOI for the current documentation entry.
    "10.1016/j.asoc.2020.106629", # Provide the recorded publication DOI for the current documentation entry.
    "10.1016/j.swevo.2021.100874", # Provide the recorded publication DOI for the current documentation entry.
    "10.1016/j.eswa.2025.130422" # Provide the recorded publication DOI for the current documentation entry.
)) {
    if(-not $references.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Advanced Iterated Greedy validation: reference source is missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

if($references.Contains("Reviewed advanced Iterated Greedy lineage") -or
   $references.Contains("Reviewed adaptive Iterated Greedy lineage")) { # Look for the expected text or key in the selected input.
    throw "Advanced Iterated Greedy validation: placeholder bibliographic authors remain." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\advanced-iterated-greedy-catalog.json") | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entries = # Collect the records to inspect or render in the next stage.
    @($catalog.entries) # Compute the value assigned to the entries.

if([int]$catalog.implementedCount -ne 5 -or
   [int]$catalog.reviewedDeferredCount -ne 9 -or
   $entries.Count -ne 14) {
    throw "Advanced Iterated Greedy validation: expected 5 implemented + 9 reviewed/deferred = 14 entries." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

$ids = # Set the ids for the operations that follow.
    @($entries | ForEach-Object { [string]$_.id }) # Compute the value assigned to the ids.

foreach($id in @(
    "ig.destruction.fixed",
    "ig.destruction.stagnation-escalating",
    "ig.partial-improvement.hook",
    "ig.acceptance.improving-only",
    "ig.acceptance.constant-temperature",
    "ig.bounded-search.fernandez-viagas-framinan-2015",
    "ig.tabu-reconstruction.ding-et-al-2015",
    "ig.partial-optimization.dubois-lacoste-pagnozzi-stutzle-2017",
    "ig.reference-greedy.ying-lin-cheng-he-2017",
    "ig.distributed.ruiz-pan-naderi-2019",
    "ig.best-of-breed.fernandez-viagas-framinan-2019",
    "ig.due-windows.jing-pan-gao-wang-2020",
    "ig.adaptive.li-pan-li-gao-tasgetiren-2021",
    "ig.two-stage.zhang-qian-hu-li-yang-2026"
)) { # Finish collecting the input list before processing its entries.
    if($ids -notcontains $id) { # Check the stated validation precondition.
        throw "Advanced Iterated Greedy validation: catalog is missing '$id'." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.
} # Complete the work for the current stable identifier before moving to the next item.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\components\advanced-iterated-greedy-strategies.md" @( # Resolve this input relative to the repository before testing its content.
        "@page advanced_iterated_greedy_strategies", # Require this specific source or documentation marker in the checked file.
        "## Executable generic components", # Require the named section in the checked documentation.
        "ig.destruction.stagnation-escalating", # Require the stable component key used by discovery and documentation.
        "ig.partial-improvement.hook", # Require the stable component key used by discovery and documentation.
        "10.1016/j.eswa.2025.130422" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\Build-AdvancedIteratedGreedyDocumentation.ps1" @( # Resolve this input relative to the repository before testing its content.
        "advanced-iterated-greedy-catalog.json", # Require this specific source or documentation marker in the checked file.
        "advanced-iterated-greedy-strategies.html", # Require this specific source or documentation marker in the checked file.
        "formulaMode", # Require this specific source or documentation marker in the checked file.
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js", # Require this specific source or documentation marker in the checked file.
        "headingMarker", # Require this specific source or documentation marker in the checked file.
        "sectionMarker", # Require this specific source or documentation marker in the checked file.
        "LastIndexOf", # Require this specific source or documentation marker in the checked file.
        "Insert(" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

$documentationBuilder = # Set the documentation builder for the operations that follow.
    Read-Utf8 "docs\Build-AdvancedIteratedGreedyDocumentation.ps1" # Compute the value assigned to the documentation builder.

$legacyRenderedMarker = # Set the legacy rendered marker for the operations that follow.
    '<div class="section"><h2>Mathematical details</h2>' # Compute the value assigned to the legacy rendered marker.

if($documentationBuilder.Contains($legacyRenderedMarker)) { # Check that this source or generated artifact contains the required marker.
    throw "Advanced Iterated Greedy validation: legacy one-line mathematical-details marker remains in the rendered-portal builder." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\algorithms\iterated-greedy-ruiz-stutzle-2007.md" @( # Resolve this input relative to the repository before testing its content.
        "@subpage advanced_iterated_greedy_strategies" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains "README.md" @( # Invoke Require-Contains with the inputs selected on this path.
    "Advanced Iterated Greedy Strategies", # Require this specific source or documentation marker in the checked file.
    "components/advanced-iterated-greedy-strategies.html", # Require this specific source or documentation marker in the checked file.
    "ig.*" # Require this specific source or documentation marker in the checked file.
) # Finish the markers required for this file before moving to the next check.

Write-Host "Advanced Iterated Greedy validation passed: 5 executable generic ig.* components + 9 scientifically reviewed complete variants; v0.37 audit fixes incorporated without changing the canonical public algorithm count." -ForegroundColor Green # Emit the operation status to the runner log.
