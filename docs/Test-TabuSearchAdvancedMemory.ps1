[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

$required = @( # Set the required for the operations that follow.
    "src\MetaheuristicsPlatform\Algorithms\TS\ReactiveTabuSearchOptimizer.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\TS\ReactiveTabuSearchParameters.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\TS\ReactiveTabuTenurePolicy.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\TS\ReactiveTabuReaction.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\TS\ReactiveTabuTenureContext.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\TS\ReactiveTabuSearchState.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\TS\IReactiveTabuTenurePolicy.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\TS\ConfigurationRepetitionMemory.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\TS\AttributeFrequencyMemory.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\TS\ITabuSearchSolutionSignatureProvider.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\TS\DelegateTabuSearchSolutionSignatureProvider.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\TS\TabuSearchRepetitionObservation.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\TS\TabuSearchComponentIds.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\TS\TabuSearchComponentDescriptor.cs", # Identify the source or generated artifact consumed by this operation.
    "src\MetaheuristicsPlatform\Algorithms\TS\TabuSearchComponentCatalog.cs", # Identify the source or generated artifact consumed by this operation.
    "docs\ts-memory-control-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\components\tabu-search-memory-control-strategies.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\reactive-tabu-search-battiti-tecchiolli-1994.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-TabuSearchAdvancedDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "tests\MetaheuristicsPlatform.Tests\ReactiveTabuSearchAdvancedTests.cs" # Identify the source or generated artifact consumed by this operation.
) # Finish collecting the inputs for the next operation.

foreach ($relative in $required) { # Handle each entry in the supplied collection before moving to the next one.
    if (-not (Test-Path -LiteralPath (Join-Path $Root $relative))) { # Check that the required path exists before accessing it.
        throw "Tabu Search advanced memory: missing '$relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
} # Finish the per-entry work before advancing the enumeration.

$version = # Read the repository version associated with the documentation.
    Get-Content -LiteralPath (Join-Path $Root "version.json") -Raw -Encoding UTF8 | # Load the specified input for the parsing or validation that follows.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$versionText = [string]$version.version # Retain the version text for rendering or validation.
$versionMatch = # Set the version match for the operations that follow.
    [System.Text.RegularExpressions.Regex]::Match( # Compute the value assigned to the version match.
        $versionText, # Pass this argument to Match as part of the current transformation.
        '^(?<major>\d+)\.(?<minor>\d+)\.(?<patch>\d+)') # Pass this argument to Match as part of the current transformation.

if (-not $versionMatch.Success) { # Check the repository version against the guard used by this validator.
    throw "Tabu Search advanced memory: unsupported repository version '$versionText'." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

$repositoryVersion = # Set the repository version for the operations that follow.
    [System.Version]::new( # Compute the value assigned to the repository version.
        [int]$versionMatch.Groups['major'].Value, # Pass this argument to new as part of the current transformation.
        [int]$versionMatch.Groups['minor'].Value, # Pass this argument to new as part of the current transformation.
        [int]$versionMatch.Groups['patch'].Value) # Pass this argument to new as part of the current transformation.

if ($repositoryVersion -lt [System.Version]::new(0, 22, 0)) { # Check the stated validation precondition.
    throw "Tabu Search advanced memory: requires repository version 0.22.0 or later." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    Get-Content -LiteralPath (Join-Path $Root "docs\ts-memory-control-catalog.json") -Raw -Encoding UTF8 | # Load the specified input for the parsing or validation that follows.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entries = @($catalog.entries) # Collect the entries for the next processing step.

if ($entries.Count -lt 13) { # Check the number of matching entries before using the result.
    throw "Tabu Search advanced memory: expected at least 13 reviewed component entries." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

$ids = @{} # Set the ids for the operations that follow.
$implemented = 0 # Set the implemented for the operations that follow.
$reviewed = 0 # Set the reviewed for the operations that follow.

$idsSource = # Set the ids source for the operations that follow.
    Get-Content -LiteralPath ( # Read the input using a literal path so metacharacters are not expanded.
        Join-Path $Root "src\MetaheuristicsPlatform\Algorithms\TS\TabuSearchComponentIds.cs" # Resolve the child location relative to the selected base path.
    ) -Raw -Encoding UTF8 # Complete this operation using the specified value or member.

$runtimeCatalog = # Set the runtime catalog for the operations that follow.
    Get-Content -LiteralPath ( # Read the input using a literal path so metacharacters are not expanded.
        Join-Path $Root "src\MetaheuristicsPlatform\Algorithms\TS\TabuSearchComponentCatalog.cs" # Resolve the child location relative to the selected base path.
    ) -Raw -Encoding UTF8 # Complete this operation using the specified value or member.

$page = # Hold the rendered page text for the checks or updates below.
    Get-Content -LiteralPath ( # Read the input using a literal path so metacharacters are not expanded.
        Join-Path $Root "docs\pages\components\tabu-search-memory-control-strategies.md" # Resolve the child location relative to the selected base path.
    ) -Raw -Encoding UTF8 # Complete this operation using the specified value or member.

if ($page.Contains("\(") -or $page.Contains("\)")) { # Check that this source or generated artifact contains the required marker.
    throw "Tabu Search advanced memory: component page must use Doxygen \f$...\f$ inline math delimiters." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

foreach ($entry in $entries) { # Process the current catalog entry before advancing the input collection.
    $id = [string]$entry.id # Complete this operation using the specified value or member.

    if ([string]::IsNullOrWhiteSpace($id)) { # Check the stated validation precondition.
        throw "Tabu Search advanced memory: component entry without stable ID." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    if ($ids.ContainsKey($id)) { # Check the stated validation precondition.
        throw "Tabu Search advanced memory: duplicate component ID '$id'." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    $ids[$id] = $true # Supply the true value to the operation.

    foreach ($field in @( # Gather the selected values as an array, even when there are zero or one results.
        "name", # Keep this text entry in the order expected by its consumer.
        "availability", # Keep this text entry in the order expected by its consumer.
        "category", # Keep this text entry in the order expected by its consumer.
        "scope", # Keep this text entry in the order expected by its consumer.
        "formula", # Keep this text entry in the order expected by its consumer.
        "complexity", # Keep this text entry in the order expected by its consumer.
        "parameters", # Keep this text entry in the order expected by its consumer.
        "reference", # Keep this text entry in the order expected by its consumer.
        "source" # Keep this text entry in the order expected by its consumer.
    )) { # Finish collecting the input list before processing its entries.
        $property = $entry.PSObject.Properties[$field] # Set the property for the operations that follow.
        if ($null -eq $property -or # Choose this case from the comparison with the expected value.
            [string]::IsNullOrWhiteSpace([string]$property.Value)) { # Run the IsNullOrWhiteSpace operation using the supplied arguments.
            throw "Tabu Search advanced memory: '$id' is missing '$field'." # Stop before proceeding with invalid or incomplete inputs.
        } # Continue only if this validation guard passes.
    } # Finish the per-entry work before advancing the enumeration.

    if (-not $page.Contains($id)) { # Check that this source or generated artifact contains the required marker.
        throw "Tabu Search advanced memory: component page is missing '$id'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    $doiProperty = $entry.PSObject.Properties["doi"] # Set the doi property for the operations that follow.
    $doi = # Set the doi for the operations that follow.
        if ($null -eq $doiProperty) { # Choose this path based on whether the optional input is available.
            "" # Supply the text value, expanding the interpolated fields as required.
        } # Complete the actions selected by whether the optional input is available.
        else { # Use the fallback path when none of the preceding conditions holds.
            [string]$doiProperty.Value # Complete this operation using the specified value or member.
        } # Finish the condition-dependent work before resuming the surrounding operation.

    if (-not [string]::IsNullOrWhiteSpace($doi) -and # Check the presence of the expected marker in the selected input.
        -not $page.Contains($doi)) { # Require this condition in addition to the preceding check.
        throw "Tabu Search advanced memory: component page is missing DOI '$doi'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    switch ([string]$entry.availability) { # Begin the work controlled by the preceding condition or operation.
        "implemented" { # Select the commands for this explicit case.
            $implemented++ # Record one more occurrence in the running count.

            foreach ($field in @("implementationClass", "sourcePath")) { # Handle each entry in the supplied collection before moving to the next one.
                $property = $entry.PSObject.Properties[$field] # Set the property for the operations that follow.
                if ($null -eq $property -or # Choose this case from the comparison with the expected value.
                    [string]::IsNullOrWhiteSpace([string]$property.Value)) { # Run the IsNullOrWhiteSpace operation using the supplied arguments.
                    throw "Tabu Search advanced memory: implemented '$id' is missing '$field'." # Stop before proceeding with invalid or incomplete inputs.
                } # Continue only if this validation guard passes.
            } # Finish the per-entry work before advancing the enumeration.

            $sourcePathValue = # Set the source path value for the operations that follow.
                [string]$entry.PSObject.Properties["sourcePath"].Value # Compute the value assigned to the source path value.
            $sourcePath = # Resolve the input path used for the subsequent read or validation.
                Join-Path $Root $sourcePathValue # Resolve the child location relative to the selected base path.

            if (-not (Test-Path -LiteralPath $sourcePath)) { # Check that the required path exists before accessing it.
                throw "Tabu Search advanced memory: source missing for '$id': '$sourcePathValue'." # Report the missing path as a validation failure.
            } # Continue only after the required path has been found.

            if (-not $idsSource.Contains('"' + $id + '"')) { # Check that this source or generated artifact contains the required marker.
                throw "Tabu Search advanced memory: stable component ID '$id' missing from TabuSearchComponentIds." # Report the missing marker so the affected input can be identified.
            } # Continue only after the expected content has been found.

            if (-not $runtimeCatalog.Contains('TabuSearchComponentIds.')) { # Check that this source or generated artifact contains the required marker.
                throw "Tabu Search advanced memory: runtime component catalog is malformed." # Report the missing marker so the affected input can be identified.
            } # Continue only after the expected content has been found.

            if (-not $runtimeCatalog.Contains([string]$entry.name)) { # Check that this source or generated artifact contains the required marker.
                throw "Tabu Search advanced memory: runtime component catalog is missing '$($entry.name)'." # Report the missing marker so the affected input can be identified.
            } # Continue only after the expected content has been found.
        } # Finish producing the outcome of this selected case.

        "reviewed-composite" { # Select the commands for this explicit case.
            $reviewed++ # Record one more occurrence in the running count.

            $sourcePathProperty = # Set the source path property for the operations that follow.
                $entry.PSObject.Properties["sourcePath"] # Compute the value assigned to the source path property.

            if ($null -ne $sourcePathProperty -and # Choose this case from the comparison with the expected value.
                -not [string]::IsNullOrWhiteSpace([string]$sourcePathProperty.Value)) { # Require this condition in addition to the preceding check.
                throw "Tabu Search advanced memory: reviewed component '$id' must not pretend to have a source path." # Stop before proceeding with invalid or incomplete inputs.
            } # Continue only if this validation guard passes.
        } # Finish producing the outcome of this selected case.

        default { # Begin the work controlled by the preceding condition or operation.
            throw "Tabu Search advanced memory: unsupported availability '$($entry.availability)' for '$id'." # Supply the text value, expanding the interpolated fields as required.
        } # Finish producing the outcome of this selected case.
    } # Complete the work in this scope before continuing the enclosing operation.
} # Complete the work for the current catalog entry before moving to the next item.

if ($implemented -lt 10) { # Check the stated validation precondition.
    throw "Tabu Search advanced memory: expected at least 10 executable component entries, found $implemented." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ($reviewed -lt 3) { # Check the stated validation precondition.
    throw "Tabu Search advanced memory: expected at least 3 reviewed advanced strategies." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$implementedCountProperty = $catalog.PSObject.Properties["implementedCount"] # Set the implemented count property for the operations that follow.
$reviewedCountProperty = $catalog.PSObject.Properties["reviewedCompositeCount"] # Set the reviewed count property for the operations that follow.

if ($null -eq $implementedCountProperty -or # Choose this case from the comparison with the expected value.
    [int]$implementedCountProperty.Value -ne $implemented) { # Allow this alternative to satisfy the check.
    throw "Tabu Search advanced memory: implementedCount metadata does not match the catalog entries." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ($null -eq $reviewedCountProperty -or # Choose this case from the comparison with the expected value.
    [int]$reviewedCountProperty.Value -ne $reviewed) { # Allow this alternative to satisfy the check.
    throw "Tabu Search advanced memory: reviewedCompositeCount metadata does not match the catalog entries." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$algorithmIds = # Set the algorithm ids for the operations that follow.
    Get-Content -LiteralPath ( # Read the input using a literal path so metacharacters are not expanded.
        Join-Path $Root "src\MetaheuristicsPlatform\Catalog\MetaheuristicAlgorithmIds.cs" # Resolve the child location relative to the selected base path.
    ) -Raw -Encoding UTF8 # Complete this operation using the specified value or member.

$metaCatalog = # Set the meta catalog for the operations that follow.
    Get-Content -LiteralPath ( # Read the input using a literal path so metacharacters are not expanded.
        Join-Path $Root "src\MetaheuristicsPlatform\Catalog\MetaheuristicCatalog.cs" # Resolve the child location relative to the selected base path.
    ) -Raw -Encoding UTF8 # Complete this operation using the specified value or member.

$rtsId = "reactive-tabu-search-battiti-tecchiolli-1994" # Set the rts id for the operations that follow.

if (-not $algorithmIds.Contains('"' + $rtsId + '"')) { # Check that this source or generated artifact contains the required marker.
    throw "Tabu Search advanced memory: Reactive Tabu Search stable algorithm ID missing." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

if (-not $metaCatalog.Contains('"' + $rtsId + '"')) { # Check that this source or generated artifact contains the required marker.
    throw "Tabu Search advanced memory: Reactive Tabu Search runtime catalog entry missing." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$docsCatalog = # Set the docs catalog for the operations that follow.
    Get-Content -LiteralPath (Join-Path $Root "docs\algorithm-catalog.json") -Raw -Encoding UTF8 | # Load the specified input for the parsing or validation that follows.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$rtsEntries = # Collect the rts entries for the next processing step.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $docsCatalog.algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object id -eq $rtsId # Keep only the entries matching the following predicate.
    ) # Finish collecting the inputs for the next operation.

if ($rtsEntries.Count -ne 1) { # Check the number of matching entries before using the result.
    throw "Tabu Search advanced memory: documentation catalog must contain exactly one RTS entry." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if ([string]$rtsEntries[0].doi -ne "10.1287/ijoc.6.2.126") { # Check the stated validation precondition.
    throw "Tabu Search advanced memory: RTS canonical DOI mismatch." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$rtsOptimizer = # Set the rts optimizer for the operations that follow.
    Get-Content -LiteralPath ( # Read the input using a literal path so metacharacters are not expanded.
        Join-Path $Root "src\MetaheuristicsPlatform\Algorithms\TS\ReactiveTabuSearchOptimizer.cs" # Resolve the child location relative to the selected base path.
    ) -Raw -Encoding UTF8 # Complete this operation using the specified value or member.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "ConfigurationRepetitionMemory", # Keep this text entry in the order expected by its consumer.
    "ReactiveTabuTenurePolicy", # Keep this text entry in the order expected by its consumer.
    "AttributeFrequencyMemory", # Keep this text entry in the order expected by its consumer.
    "NextInt32(", # Keep this text entry in the order expected by its consumer.
    "applicableCount", # Keep this text entry in the order expected by its consumer.
    "FrequencyPenaltyWeight", # Keep this text entry in the order expected by its consumer.
    "IntensificationAfterIterationsWithoutImprovement", # Keep this text entry in the order expected by its consumer.
    "reactive-tabu-search-battiti-tecchiolli-1994" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $rtsOptimizer.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Tabu Search advanced memory: RTS optimizer missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

if ([System.Text.RegularExpressions.Regex]::IsMatch( # Apply the following work only when this condition is satisfied.
        $rtsOptimizer, # Pass this argument to IsMatch as part of the current transformation.
        '(?s)\?\?\s*static\s+')) { # Pass this argument to IsMatch as part of the current transformation.
    throw "Tabu Search advanced memory: a static lambda used as the right operand of ?? must be parenthesized." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$cancellationChecks = # Set the cancellation checks for the operations that follow.
    [System.Text.RegularExpressions.Regex]::Matches( # Compute the value assigned to the cancellation checks.
        $rtsOptimizer, # Pass this argument to Matches as part of the current transformation.
        'cancellationToken\.ThrowIfCancellationRequested\(\)').Count # Pass this argument to Matches as part of the current transformation.

if ($cancellationChecks -lt 2) { # Check the stated validation precondition.
    throw "Tabu Search advanced memory: normal and diversification neighborhood scans must both remain cancellation-responsive." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

foreach ($fastPathMarker in @( # Gather the selected values as an array, even when there are zero or one results.
    "FrequencyPenaltyWeight > 0.0", # Keep this text entry in the order expected by its consumer.
    "frequencyMemory is not null", # Keep this text entry in the order expected by its consumer.
    "intensificationEnabled" # Keep this text entry in the order expected by its consumer.
)) { # Finish collecting the input list before processing its entries.
    if (-not $rtsOptimizer.Contains($fastPathMarker)) { # Check that this source or generated artifact contains the required marker.
        throw "Tabu Search advanced memory: optional-control fast-path marker '$fastPathMarker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

$reactivePolicy = # Set the reactive policy for the operations that follow.
    Get-Content -LiteralPath ( # Read the input using a literal path so metacharacters are not expanded.
        Join-Path $Root "src\MetaheuristicsPlatform\Algorithms\TS\ReactiveTabuTenurePolicy.cs" # Resolve the child location relative to the selected base path.
    ) -Raw -Encoding UTF8 # Complete this operation using the specified value or member.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "MovingAverageCycleLength", # Keep this text entry in the order expected by its consumer.
    "AcknowledgeDiversification", # Keep this text entry in the order expected by its consumer.
    "_increaseFactor", # Keep this text entry in the order expected by its consumer.
    "_decreaseFactor" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $reactivePolicy.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Tabu Search advanced memory: reactive policy missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$reactiveReaction = # Set the reactive reaction for the operations that follow.
    Get-Content -LiteralPath ( # Read the input using a literal path so metacharacters are not expanded.
        Join-Path $Root "src\MetaheuristicsPlatform\Algorithms\TS\ReactiveTabuReaction.cs" # Resolve the child location relative to the selected base path.
    ) -Raw -Encoding UTF8 # Complete this operation using the specified value or member.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "TabuTenure", # Keep this text entry in the order expected by its consumer.
    "TenureChanged", # Keep this text entry in the order expected by its consumer.
    "DiversificationRequested", # Keep this text entry in the order expected by its consumer.
    "DiversificationMoves" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $reactiveReaction.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Tabu Search advanced memory: reactive reaction contract missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$repetitionMemory = # Set the repetition memory for the operations that follow.
    Get-Content -LiteralPath ( # Read the input using a literal path so metacharacters are not expanded.
        Join-Path $Root "src\MetaheuristicsPlatform\Algorithms\TS\ConfigurationRepetitionMemory.cs" # Resolve the child location relative to the selected base path.
    ) -Raw -Encoding UTF8 # Complete this operation using the specified value or member.

if (-not $repetitionMemory.Contains("Dictionary<ulong, Entry>")) { # Check that this source or generated artifact contains the required marker.
    throw "Tabu Search advanced memory: repetition memory must use hash-based signature lookup." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$rtsPage = # Retain the rts page for rendering or validation.
    Get-Content -LiteralPath ( # Read the input using a literal path so metacharacters are not expanded.
        Join-Path $Root "docs\pages\algorithms\reactive-tabu-search-battiti-tecchiolli-1994.md" # Resolve the child location relative to the selected base path.
    ) -Raw -Encoding UTF8 # Complete this operation using the specified value or member.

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
    "10.1287/ijoc.6.2.126", # Provide the recorded publication DOI for the current documentation entry.
    $rtsId # Supply the rtsId value to the operation started above.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $rtsPage.Contains([string]$marker)) { # Check that this source or generated artifact contains the required marker.
        throw "Tabu Search advanced memory: RTS page missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

if ($rtsPage.Contains("\(") -or $rtsPage.Contains("\)")) { # Check that this source or generated artifact contains the required marker.
    throw "Tabu Search advanced memory: RTS Doxygen page contains raw parenthesized LaTeX delimiters." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$builder = # Set the builder for the operations that follow.
    Get-Content -LiteralPath ( # Read the input using a literal path so metacharacters are not expanded.
        Join-Path $Root "docs\Build-TabuSearchAdvancedDocumentation.ps1" # Resolve the child location relative to the selected base path.
    ) -Raw -Encoding UTF8 # Complete this operation using the specified value or member.

if ([System.Text.RegularExpressions.Regex]::IsMatch( # Apply the following work only when this condition is satisfied.
        $builder, # Pass this argument to IsMatch as part of the current transformation.
        '(?im)\$home\b')) { # Pass this argument to IsMatch as part of the current transformation.
    throw "Tabu Search advanced memory: documentation builder must not use PowerShell automatic variable HOME." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ($builder.Contains('$entry.doi')) { # Check that this source or generated artifact contains the required marker.
    throw "Tabu Search advanced memory: documentation builder must access optional DOI through PSObject.Properties under StrictMode." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

if (-not $builder.Contains("Get-OptionalPropertyString")) { # Check that this source or generated artifact contains the required marker.
    throw "Tabu Search advanced memory: documentation builder is missing StrictMode-safe optional-property access." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$advancedTests = # Set the advanced tests for the operations that follow.
    Get-Content -LiteralPath ( # Read the input using a literal path so metacharacters are not expanded.
        Join-Path $Root "tests\MetaheuristicsPlatform.Tests\ReactiveTabuSearchAdvancedTests.cs" # Resolve the child location relative to the selected base path.
    ) -Raw -Encoding UTF8 # Complete this operation using the specified value or member.

$factCount = # Keep the count for the later report or validation condition.
    [System.Text.RegularExpressions.Regex]::Matches( # Compute the value assigned to the fact count.
        $advancedTests, # Pass this argument to Matches as part of the current transformation.
        '\[Fact\]').Count # Pass this argument to Matches as part of the current transformation.

if ($factCount -lt 25) { # Check the stated validation precondition.
    throw "Tabu Search advanced memory: expected at least 25 focused advanced RTS tests." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$optimizeCallCount = # Keep the count for the later report or validation condition.
    [System.Text.RegularExpressions.Regex]::Matches( # Compute the value assigned to the optimize call count.
        $advancedTests, # Pass this argument to Matches as part of the current transformation.
        'optimizer\.Optimize\(').Count # Pass this argument to Matches as part of the current transformation.

$testCancellationTokenCount = # Keep the count for the later report or validation condition.
    [System.Text.RegularExpressions.Regex]::Matches( # Compute the value assigned to the test cancellation token count.
        $advancedTests, # Pass this argument to Matches as part of the current transformation.
        'TestContext\.Current\.CancellationToken').Count # Pass this argument to Matches as part of the current transformation.

if ($optimizeCallCount -eq 0) { # Check the stated validation precondition.
    throw "Tabu Search advanced memory: no RTS integration tests found." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ($optimizeCallCount -ne $testCancellationTokenCount) { # Check the stated validation precondition.
    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "Tabu Search advanced memory: every RTS integration test must pass " + # Append this part to the expression assembled on the following line.
        "TestContext.Current.CancellationToken (Optimize calls: $optimizeCallCount; tokens: $testCancellationTokenCount).") # Add this contribution to the accumulated value or output.
} # Continue only if this validation guard passes.


if (-not $advancedTests.Contains("TabuSearchComponentCatalog.All.Count >= 10")) { # Check that this source or generated artifact contains the required marker.
    throw "Tabu Search advanced memory: component-count unit test must use a forward-compatible minimum, not an exact count." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

Write-Host ( # Emit the operation status to the runner log.
    "Tabu Search advanced memory validation passed: {0} executable, {1} reviewed, {2} total entries." -f # Fill the placeholders using the values supplied on the following lines.
    $implemented, # Provide this entry in the order expected by the consumer.
    $reviewed, # Provide this entry in the order expected by the consumer.
    $entries.Count # Read the resulting count to check or report the collected entries.
) -ForegroundColor Green # Format the status message for console output.
