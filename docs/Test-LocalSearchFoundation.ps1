[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    return [System.IO.File]::ReadAllText((Join-Path $Root $Relative)) # Return the stated value or end the helper on this control path.
} # Return to the caller after decoding the requested file.

function Get-PropertyValue([object]$Object, [string]$Name) { # Keep the work and temporary values for Get-PropertyValue local to this helper.
    $property = $Object.PSObject.Properties[$Name] # Set the property for the operations that follow.
    if ($null -eq $property) { return $null } # Return the stated value or end the helper on this control path.
    return $property.Value # Return the stated value or end the helper on this control path.
} # Return control to the caller after Get-PropertyValue completes.

$requiredFiles = @( # Collect the required files for the next processing step.
    "src\MetaheuristicsPlatform\Algorithms\Neighborhood\NeighborhoodSearchContracts.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\Neighborhood\NeighborhoodSearchParameters.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\Neighborhood\NeighborhoodSearchReferences.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\Neighborhood\MoveLocalSearchProcedure.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\Neighborhood\LocalSearchOptimizers.cs", # Identify the source or generated artifact consumed by this operation.
    "tests\MetaheuristicsPlatform.Tests\LocalSearchFoundationTests.cs", # Identify the source or generated artifact consumed by this operation.
    "docs\local-search-foundation-catalog.json" # Identify the source or generated artifact consumed by this operation.
) # Finish collecting the inputs for the next operation.
foreach ($relative in $requiredFiles) { # Handle each entry in the supplied collection before moving to the next one.
    if (-not (Test-Path -LiteralPath (Join-Path $Root $relative))) { # Check that the required path exists before accessing it.
        throw "Local Search core: missing '$relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
} # Finish the per-entry work before advancing the enumeration.

$version = Get-Content (Join-Path $Root "version.json") -Raw | ConvertFrom-Json # Set the version for the operations that follow.
$match = [System.Text.RegularExpressions.Regex]::Match([string]$version.version, '^(?<major>\d+)\.(?<minor>\d+)\.(?<patch>\d+)') # Set the match for the operations that follow.
if (-not $match.Success) { throw "Local Search core: unsupported repository version." } # Apply the following work only when this condition is satisfied.
$repoVersion = [System.Version]::new( # Set the repo version for the operations that follow.
    [int]$match.Groups['major'].Value, # Pass this argument to new as part of the current transformation.
    [int]$match.Groups['minor'].Value, # Pass this argument to new as part of the current transformation.
    [int]$match.Groups['patch'].Value) # Pass this argument to new as part of the current transformation.
if ($repoVersion -lt [System.Version]::new(0, 23, 0)) { # Check the stated validation precondition.
    throw "Local Search core: requires repository version 0.23.0 or later." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$contracts = Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\Neighborhood\NeighborhoodSearchContracts.cs" # Set the contracts for the operations that follow.
foreach ($marker in @("LocalSearchSelectionPolicy", "FirstImprovement", "BestImprovement", "ILocalSearchProcedure")) { # Visit each required marker and report it precisely if absent.
    if (-not $contracts.Contains($marker)) { throw "Local Search core: contracts missing '$marker'." } # Check the presence of the expected marker in the selected input.
} # Finish checking this marker before advancing the required list.


$parameters = Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\Neighborhood\NeighborhoodSearchParameters.cs" # Set the parameters for the operations that follow.
if (-not $parameters.Contains("LocalSearchParameters")) { # Check that this source or generated artifact contains the required marker.
    throw "Local Search core: LocalSearchParameters is missing." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$engine = Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\Neighborhood\MoveLocalSearchProcedure.cs" # Set the engine for the operations that follow.
foreach ($marker in @( # Check the required documentation markers one at a time.
    "IEnumeratedNeighborhood", # Keep this text entry in the order expected by its consumer.
    "IReversibleMoveOperator", # Keep this text entry in the order expected by its consumer.
    "LocalSearchSelectionPolicy.FirstImprovement", # Keep this text entry in the order expected by its consumer.
    "RegisterExternalProbeEvaluation", # Keep this text entry in the order expected by its consumer.
    "PromoteOwnedExternalProbeSnapshot", # Keep this text entry in the order expected by its consumer.
    "TryEvaluateCandidateObjective", # Keep this text entry in the order expected by its consumer.
    "CaptureUndo", # Keep this text entry in the order expected by its consumer.
    "ThrowIfCancellationRequested" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $engine.Contains($marker)) { throw "Local Search core: move engine missing '$marker'." } # Check the presence of the expected marker in the selected input.
} # Finish checking this marker before advancing the required list.

$localSource = Read-Utf8 "src\MetaheuristicsPlatform\Algorithms\Neighborhood\LocalSearchOptimizers.cs" # Set the local source for the operations that follow.
$ids = @("local-search-best-improvement", "local-search-first-improvement") # Set the ids for the operations that follow.
foreach ($id in $ids) { # Process the current stable identifier before advancing the input collection.
    if (-not $localSource.Contains($id)) { throw "Local Search core: runtime source missing '$id'." } # Check the presence of the expected marker in the selected input.
} # Complete the work for the current stable identifier before moving to the next item.

$catalog = Get-Content (Join-Path $Root "docs\local-search-foundation-catalog.json") -Raw -Encoding UTF8 | ConvertFrom-Json # Set the catalog for the operations that follow.
$catalogEntries = @($catalog.algorithms) # Collect the catalog entries for the next processing step.
if ($catalogEntries.Count -ne 2) { throw "Local Search core: catalog must contain exactly 2 algorithms." } # Choose this case from the comparison with the expected value.
$catalogIds = @{} # Set the catalog ids for the operations that follow.
foreach ($entry in $catalogEntries) { # Process the current catalog entry before advancing the input collection.
    $id = [string](Get-PropertyValue $entry "id") # Finish evaluating the enclosed input before the next operation.
    if ([string]::IsNullOrWhiteSpace($id)) { throw "Local Search core: catalog entry has no id." } # Apply the following work only when this condition is satisfied.
    if ($catalogIds.ContainsKey($id)) { throw "Local Search core: duplicate id '$id'." } # Apply the following work only when this condition is satisfied.
    $catalogIds[$id] = $true # Supply the true value to the operation.
    foreach ($field in @("name","doi","sourcePath","page","class","publication")) { # Handle each entry in the supplied collection before moving to the next one.
        $value = Get-PropertyValue $entry $field # Set the value for the operations that follow.
        if ($null -eq $value -or [string]::IsNullOrWhiteSpace([string]$value)) { # Check the stated validation precondition.
            throw "Local Search core: '$id' missing '$field'." # Stop before proceeding with invalid or incomplete inputs.
        } # Continue only if this validation guard passes.
    } # Finish the per-entry work before advancing the enumeration.
    if (-not (Test-Path -LiteralPath (Join-Path $Root ([string]$entry.sourcePath)))) { # Check that the required path exists before accessing it.
        throw "Local Search core: source path missing for '$id'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
    if (-not (Test-Path -LiteralPath (Join-Path $Root ([string]$entry.page)))) { # Check that the required path exists before accessing it.
        throw "Local Search core: documentation page missing for '$id'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
} # Complete the work for the current catalog entry before moving to the next item.
foreach ($id in $ids) { # Process the current stable identifier before advancing the input collection.
    if (-not $catalogIds.ContainsKey($id)) { throw "Local Search core: catalog missing '$id'." } # Apply the following work only when this condition is satisfied.
} # Complete the work for the current stable identifier before moving to the next item.

$globalCatalog = Get-Content (Join-Path $Root "docs\algorithm-catalog.json") -Raw -Encoding UTF8 | ConvertFrom-Json # Set the global catalog for the operations that follow.
$runtimeCatalog = Read-Utf8 "src\MetaheuristicsPlatform\Catalog\MetaheuristicCatalog.cs" # Set the runtime catalog for the operations that follow.
$idsSource = Read-Utf8 "src\MetaheuristicsPlatform\Catalog\MetaheuristicAlgorithmIds.cs" # Set the ids source for the operations that follow.
$readme = Read-Utf8 "README.md" # Set the readme for the operations that follow.
foreach ($id in $ids) { # Process the current stable identifier before advancing the input collection.
    if (@($globalCatalog.algorithms | Where-Object id -eq $id).Count -ne 1) { # Check the number of matching entries before using the result.
        throw "Local Search core: global catalog must contain exactly one '$id'." # Fail when the result count does not meet the contract.
    } # Continue only with the expected number of matches.
    if (-not $runtimeCatalog.Contains('"' + $id + '"')) { throw "Local Search core: runtime catalog missing '$id'." } # Check the presence of the expected marker in the selected input.
    if (-not $idsSource.Contains('"' + $id + '"')) { throw "Local Search core: public IDs missing '$id'." } # Check the presence of the expected marker in the selected input.
    if (-not $readme.Contains($id)) { throw "Local Search core: README missing '$id'." } # Check the presence of the expected marker in the selected input.
} # Complete the work for the current stable identifier before moving to the next item.


$pageMarkers = @( # Collect the page markers for the next processing step.
    "## General description", "## Technical specifications", "## Complexity", "## Applicability", # Use this heading to identify and organize the associated documentation section.
    "## Detailed operation", "## Parameters", "## API example", "## Stable factory ID", # Use this heading to identify and organize the associated documentation section.
    "## Mathematical details", "### Problem formulation", "### Update equations / iterations", # Use this heading to identify and organize the associated documentation section.
    "### Assumptions", "### Convergence conditions", "### Scientific references" # Use this heading to identify and organize the associated documentation section.
) # Finish collecting the inputs for the next operation.
foreach ($entry in $catalogEntries) { # Process the current catalog entry before advancing the input collection.
    $page = Read-Utf8 ([string]$entry.page) # Retain the page for rendering or validation.
    foreach ($marker in $pageMarkers) { # Visit each required marker and report it precisely if absent.
        if (-not $page.Contains($marker)) { throw "Local Search core: '$($entry.id)' page missing '$marker'." } # Check the presence of the expected marker in the selected input.
    } # Finish checking this marker before advancing the required list.
    if (-not $page.Contains([string]$entry.id) -or -not $page.Contains([string]$entry.doi)) { # Check that this source or generated artifact contains the required marker.
        throw "Local Search core: '$($entry.id)' page missing stable ID or DOI." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
    if ($page.Contains("\(") -or $page.Contains("\)")) { # Check that this source or generated artifact contains the required marker.
        throw "Local Search core: raw parenthesized LaTeX delimiters are forbidden in Doxygen pages." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Complete the work for the current catalog entry before moving to the next item.

$tests = Read-Utf8 "tests\MetaheuristicsPlatform.Tests\LocalSearchFoundationTests.cs" # Set the tests for the operations that follow.
$factCount = [System.Text.RegularExpressions.Regex]::Matches($tests, '\[Fact\]').Count # Record the fact count for later validation or reporting.
if ($factCount -lt 13) { throw "Local Search core: expected at least 13 focused tests; found $factCount." } # Apply the following work only when this condition is satisfied.
$optimizeCount = [System.Text.RegularExpressions.Regex]::Matches($tests, '\.Optimize\(').Count # Record the optimize count for later validation or reporting.
$tokenCount = [System.Text.RegularExpressions.Regex]::Matches( # Keep the count for the later report or validation condition.
    $tests, # Pass this argument to Matches as part of the current transformation.
    'cancellationToken:\s*TestContext\.Current\.CancellationToken').Count # Pass this argument to Matches as part of the current transformation.
if ($optimizeCount -ne $tokenCount) { # Check the stated validation precondition.
    throw "Local Search core: every Optimize call must pass the xUnit cancellation token. Optimize=$optimizeCount token=$tokenCount." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.
if ($tests.Contains("MultiStartLocalSearchOptimizer") -or $tests.Contains("IteratedLocalSearchOptimizer")) { # Check that this source or generated artifact contains the required marker.
    throw "Local Search core: future restart/ILS tests must not be included in v0.23.0." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

Write-Host "Local Search core validation passed: 2 algorithms, $factCount focused tests." -ForegroundColor Green # Emit the operation status to the runner log.
