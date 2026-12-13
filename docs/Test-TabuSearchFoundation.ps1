[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

$required = @( # Set the required for the operations that follow.
    "src\MetaheuristicsPlatform\Algorithms\TS\TabuSearchOptimizer.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\TS\TabuSearchParameters.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\TS\ExpirationTabuMemory.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\TS\ITabuAttributeProvider.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\TS\ITabuAspirationCriterion.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\TS\ITabuTenurePolicy.cs", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\tabu-search-glover.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\families\trajectory-based-methods.md", # Identify the source or generated artifact consumed by this operation.
    "tests\MetaheuristicsPlatform.Tests\TabuSearchFoundationTests.cs" # Identify the source or generated artifact consumed by this operation.
) # Finish collecting the inputs for the next operation.

foreach ($relative in $required) { # Handle each entry in the supplied collection before moving to the next one.
    if (-not (Test-Path (Join-Path $Root $relative))) { # Check that the required path exists before accessing it.
        throw "Tabu Search foundation: missing '$relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
} # Finish the per-entry work before advancing the enumeration.

$version = # Read the repository version associated with the documentation.
    Get-Content (Join-Path $Root "version.json") -Raw | # Load the specified input for the parsing or validation that follows.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$versionText = [string]$version.version # Retain the version text for rendering or validation.
$versionMatch = # Set the version match for the operations that follow.
    [System.Text.RegularExpressions.Regex]::Match( # Compute the value assigned to the version match.
        $versionText, # Pass this argument to Match as part of the current transformation.
        '^(?<major>\d+)\.(?<minor>\d+)\.(?<patch>\d+)') # Pass this argument to Match as part of the current transformation.

if (-not $versionMatch.Success) { # Check the repository version against the guard used by this validator.
    throw "Tabu Search foundation: version.json contains unsupported version '$versionText'." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

$repositoryVersion = # Set the repository version for the operations that follow.
    [System.Version]::new( # Compute the value assigned to the repository version.
        [int]$versionMatch.Groups['major'].Value, # Pass this argument to new as part of the current transformation.
        [int]$versionMatch.Groups['minor'].Value, # Pass this argument to new as part of the current transformation.
        [int]$versionMatch.Groups['patch'].Value) # Pass this argument to new as part of the current transformation.

$minimumSupportedVersion = # Set the minimum supported version for the operations that follow.
    [System.Version]::new(0, 21, 0) # Compute the value assigned to the minimum supported version.

if ($repositoryVersion -lt $minimumSupportedVersion) { # Check the stated validation precondition.
    throw "Tabu Search foundation: requires repository version 0.21.0 or later." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$optimizer = # Set the optimizer for the operations that follow.
    Get-Content ( # Load the specified input for the parsing or validation that follows.
        Join-Path $Root "src\MetaheuristicsPlatform\Algorithms\TS\TabuSearchOptimizer.cs" # Resolve the child location relative to the selected base path.
    ) -Raw # Apply the named option to the command started above.

$optimizerMarkers = @( # Collect the optimizer markers for the next processing step.
    "IEnumeratedNeighborhood", # Keep this text entry in the order expected by its consumer.
    "IReversibleMoveOperator", # Keep this text entry in the order expected by its consumer.
    "IMoveObjectiveDeltaEvaluator", # Keep this text entry in the order expected by its consumer.
    "ITabuAttributeProvider", # Keep this text entry in the order expected by its consumer.
    "RegisterExternalProbeEvaluation", # Keep this text entry in the order expected by its consumer.
    "PromoteOwnedExternalProbeSnapshot", # Keep this text entry in the order expected by its consumer.
    "NoAdmissibleMove", # Keep this text entry in the order expected by its consumer.
    "tabu-search-glover" # Keep this text entry in the order expected by its consumer.
) # Finish collecting the inputs for the next operation.

foreach ($marker in $optimizerMarkers) { # Visit each required marker and report it precisely if absent.
    if (-not $optimizer.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Tabu Search foundation: optimizer missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

if ([System.Text.RegularExpressions.Regex]::IsMatch( # Apply the following work only when this condition is satisfied.
        $optimizer, # Pass this argument to IsMatch as part of the current transformation.
        '(?s)\?\?\s*static\s+')) { # Pass this argument to IsMatch as part of the current transformation.
    throw "Tabu Search foundation: a static lambda used as the right operand of ?? must be parenthesized." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$context = # Retain the context for rendering or validation.
    Get-Content ( # Load the specified input for the parsing or validation that follows.
        Join-Path $Root "src\MetaheuristicsPlatform\Core\OptimizationContext.cs" # Resolve the child location relative to the selected base path.
    ) -Raw # Apply the named option to the command started above.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "RegisterExternalProbeEvaluation", # Keep this text entry in the order expected by its consumer.
    "PromoteOwnedExternalProbeSnapshot" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $context.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Tabu Search foundation: OptimizationContext missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$ids = # Set the ids for the operations that follow.
    Get-Content ( # Load the specified input for the parsing or validation that follows.
        Join-Path $Root "src\MetaheuristicsPlatform\Catalog\MetaheuristicAlgorithmIds.cs" # Resolve the child location relative to the selected base path.
    ) -Raw # Apply the named option to the command started above.

if (-not $ids.Contains('"tabu-search-glover"')) { # Check that this source or generated artifact contains the required marker.
    throw "Tabu Search foundation: stable algorithm ID missing." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$runtimeCatalog = # Set the runtime catalog for the operations that follow.
    Get-Content ( # Load the specified input for the parsing or validation that follows.
        Join-Path $Root "src\MetaheuristicsPlatform\Catalog\MetaheuristicCatalog.cs" # Resolve the child location relative to the selected base path.
    ) -Raw # Apply the named option to the command started above.

if (-not $runtimeCatalog.Contains('"tabu-search-glover"')) { # Check that this source or generated artifact contains the required marker.
    throw "Tabu Search foundation: runtime catalog entry missing." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$docsCatalog = # Set the docs catalog for the operations that follow.
    Get-Content ( # Load the specified input for the parsing or validation that follows.
        Join-Path $Root "docs\algorithm-catalog.json" # Resolve the catalog relative to this checkout.
    ) -Raw | # Forward the current output to the next processing stage.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entry = # Select the catalog entry associated with this documentation target.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $docsCatalog.algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object id -eq "tabu-search-glover" # Keep only the entries matching the following predicate.
    ) # Finish collecting the inputs for the next operation.

if ($entry.Count -ne 1) { # Require exactly one matching catalog entry to avoid an ambiguous association.
    throw "Tabu Search foundation: documentation catalog must contain exactly one TS entry." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if ([string]$entry[0].doi -ne "10.1287/ijoc.1.3.190") { # Check the stated validation precondition.
    throw "Tabu Search foundation: canonical DOI mismatch." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$memory = # Set the memory for the operations that follow.
    Get-Content ( # Load the specified input for the parsing or validation that follows.
        Join-Path $Root "src\MetaheuristicsPlatform\Algorithms\TS\ExpirationTabuMemory.cs" # Resolve the child location relative to the selected base path.
    ) -Raw # Apply the named option to the command started above.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "PriorityQueue<ExpirationEntry, long>", # Keep this text entry in the order expected by its consumer.
    "TryPeek", # Keep this text entry in the order expected by its consumer.
    "TabuUntilIteration" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $memory.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Tabu Search foundation: expiration memory missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

if ($memory.Contains("Queue<ExpirationEntry>")) { # Check that this source or generated artifact contains the required marker.
    throw "Tabu Search foundation: FIFO expiration queue is invalid for varying tenure." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$familyPage = # Retain the family page for rendering or validation.
    Get-Content ( # Load the specified input for the parsing or validation that follows.
        Join-Path $Root "docs\pages\families\trajectory-based-methods.md" # Resolve the child location relative to the selected base path.
    ) -Raw # Apply the named option to the command started above.

if (-not $familyPage.Contains("tabu-search-glover")) { # Check that this source or generated artifact contains the required marker.
    throw "Tabu Search foundation: trajectory family page does not list Tabu Search." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$page = # Hold the rendered page text for the checks or updates below.
    Get-Content ( # Load the specified input for the parsing or validation that follows.
        Join-Path $Root "docs\pages\algorithms\tabu-search-glover.md" # Resolve the child location relative to the selected base path.
    ) -Raw # Apply the named option to the command started above.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "## General description", # Require an overview of the algorithm.
    "## Technical specifications", # Require the implementation's technical details as a distinct section.
    "## Complexity", # Require an account of computational cost.
    "## Applicability", # Require a section that explains where the method applies.
    "## Detailed operation", # Require a section that explains the algorithm's main steps.
    "## Parameters", # Require the method's settings to be described.
    "## API example", # Require a usage example in the checked material.
    "## Stable factory ID", # Require the stable key used for catalog lookup.
    "## Mathematical details", # Require a section for the method's mathematical formulation.
    "### Problem formulation", # Require the problem formulation that defines the method's inputs and objective.
    "### Update equations / iterations", # Require the update rules or a description of the iteration.
    "### Assumptions", # Require explicit assumptions for applying the method.
    "### Convergence conditions", # Require a section covering convergence conditions and their limits.
    "### Scientific references", # Require a section that identifies the supporting scientific sources.
    "10.1287/ijoc.1.3.190", # Provide the recorded publication DOI for the current documentation entry.
    "10.1287/ijoc.2.1.4", # Provide the recorded publication DOI for the current documentation entry.
    "10.1287/ijoc.6.2.126", # Provide the recorded publication DOI for the current documentation entry.
    "implemented separately in v0.22" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $page.Contains($marker)) { # Treat a missing required marker as a validation failure.
        throw "Tabu Search foundation: documentation page missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

if ($page.Contains("\(") -or # Check the presence of the expected marker in the selected input.
    $page.Contains("\)")) { # Look for the expected text or key in the selected input.
    throw "Tabu Search foundation: use Doxygen inline math delimiters instead of raw parenthesized LaTeX delimiters." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

if ($page.Contains('\\f$')) { # Check that this source or generated artifact contains the required marker.
    throw "Tabu Search foundation: Doxygen inline math delimiter contains a doubled backslash." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$foundationTestsPath = # Resolve the foundation tests path for the file operation that follows.
    Join-Path $Root "tests\MetaheuristicsPlatform.Tests\TabuSearchFoundationTests.cs" # Resolve the child location relative to the selected base path.

$foundationTests = # Set the foundation tests for the operations that follow.
    Get-Content -LiteralPath $foundationTestsPath -Raw -Encoding UTF8 # Load the specified input for the parsing or validation that follows.

$optimizeCallCount = # Keep the count for the later report or validation condition.
    [System.Text.RegularExpressions.Regex]::Matches( # Compute the value assigned to the optimize call count.
        $foundationTests, # Pass this argument to Matches as part of the current transformation.
        'optimizer\.Optimize\(').Count # Pass this argument to Matches as part of the current transformation.

$testCancellationTokenCount = # Keep the count for the later report or validation condition.
    [System.Text.RegularExpressions.Regex]::Matches( # Compute the value assigned to the test cancellation token count.
        $foundationTests, # Pass this argument to Matches as part of the current transformation.
        'TestContext\.Current\.CancellationToken').Count # Pass this argument to Matches as part of the current transformation.

if ($optimizeCallCount -eq 0) { # Check the stated validation precondition.
    throw "Tabu Search foundation: no optimizer integration tests were found." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ($optimizeCallCount -ne $testCancellationTokenCount) { # Check the stated validation precondition.
    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "Tabu Search foundation: every optimizer integration test must pass " + # Append this part to the expression assembled on the following line.
        "TestContext.Current.CancellationToken (Optimize calls: $optimizeCallCount; tokens: $testCancellationTokenCount).") # Add this contribution to the accumulated value or output.
} # Continue only if this validation guard passes.

Write-Host "Tabu Search foundation validation passed." -ForegroundColor Green # Emit the operation status to the runner log.
