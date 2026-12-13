[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

$readmePath = # Resolve the input path used for the subsequent read or validation.
    Join-Path $Root "README.md" # Resolve the child location relative to the selected base path.

if (-not (Test-Path -LiteralPath $readmePath)) { # Check that the required path exists before accessing it.
    throw "README historical compatibility: README.md is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$readme = # Set the readme for the operations that follow.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $readmePath, # Pass this argument to ReadAllText as part of the current transformation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

# Aggregate algorithm counts intentionally belong to Test-ReadmeQuality.ps1 and are not historical markers.
$requiredMarkers = @( # Collect the required markers for the next processing step.
    "public algorithms", # Keep this text entry in the order expected by its consumer.
    "### Swarm intelligence", # Use this heading to identify and organize the associated documentation section.
    "### Evolutionary methods", # Use this heading to identify and organize the associated documentation section.
    "### Trajectory-based methods", # Use this heading to identify and organize the associated documentation section.
    "### Constructive methods", # Use this heading to identify and organize the associated documentation section.
    "### Hybrid / memetic methods", # Use this heading to identify and organize the associated documentation section.
    "grasp-feo-resende-1995", # Keep this text entry in the order expected by its consumer.
    "reactive-grasp-prais-ribeiro-2000", # Keep this text entry in the order expected by its consumer.
    "GRASP with Path Relinking", # Keep this text entry in the order expected by its consumer.
    "7 executable strategies", # Keep this text entry in the order expected by its consumer.
    "generational Evolutionary Path Relinking", # Keep this text entry in the order expected by its consumer.
    "Memetic Algorithm - Moscato", # Keep this text entry in the order expected by its consumer.
    "memetic-algorithm-moscato-1989", # Keep this text entry in the order expected by its consumer.
    "Scatter Search", # Keep this text entry in the order expected by its consumer.
    "scatter-search-marti-laguna-glover-2006", # Keep this text entry in the order expected by its consumer.
    "iterated-greedy-ruiz-stutzle-2007", # Keep this text entry in the order expected by its consumer.
    "Advanced Iterated Greedy Strategies", # Keep this text entry in the order expected by its consumer.
    "components/advanced-iterated-greedy-strategies.html", # Identify the source or generated artifact consumed by this operation.
    "ig.*", # Keep this text entry in the order expected by its consumer.
    "threshold-accepting-dueck-scheuer-1990", # Keep this text entry in the order expected by its consumer.
    "components/threshold-accepting-schedules.html", # Identify the source or generated artifact consumed by this operation.
    "## Scientific components", # Use this heading to identify and organize the associated documentation section.
    "PSO Communication Topology Catalog", # Keep this text entry in the order expected by its consumer.
    "components/pso-communication-topologies.html", # Identify the source or generated artifact consumed by this operation.
    "components/simulated-annealing-cooling-schedules.html", # Identify the source or generated artifact consumed by this operation.
    "components/acceptance-based-trajectory-methods.html", # Identify the source or generated artifact consumed by this operation.
    "components/tabu-search-memory-control-strategies.html", # Identify the source or generated artifact consumed by this operation.
    "components/advanced-variable-neighborhood-search-variants.html", # Identify the source or generated artifact consumed by this operation.
    "components/path-relinking-strategies.html", # Identify the source or generated artifact consumed by this operation.
    "components/advanced-scatter-search-strategies.html", # Identify the source or generated artifact consumed by this operation.
    "components/advanced-genetic-algorithm-operators.html", # Identify the source or generated artifact consumed by this operation.
    "components/memetic-algorithm-components.html", # Identify the source or generated artifact consumed by this operation.
    "components/advanced-ant-colony-optimization.html", # Identify the source or generated artifact consumed by this operation.
    "components/cma-es-components.html" # Identify the source or generated artifact consumed by this operation.
) # Finish collecting the inputs for the next operation.

foreach ($marker in $requiredMarkers) { # Visit each required marker and report it precisely if absent.
    if (-not $readme.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "README historical compatibility: missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

# Aggregate counts are current-product invariants owned by Test-ReadmeQuality.ps1.
# Historical algorithm validators may keep lower-bound catalog assertions, but they must
# never require a literal aggregate count inside a README marker assertion.
$aggregateCountPattern = # Set the aggregate count pattern for the operations that follow.
    '\b\d+\s+(?:public algorithms|swarm methods|evolutionary methods|trajectory methods|constructive methods|hybrid / memetic methods)\b' # Compute the value assigned to the aggregate count pattern.

$readmeAssertionPattern = # Set the readme assertion pattern for the operations that follow.
    '(?ms)(?:C|Require-Contains)\s+(?:`\s*)?"README\.md"\s+@\((?<markers>.*?)\)' # Compute the value assigned to the readme assertion pattern.

function Get-FrozenReadmeAggregateCounts( # Declare the inputs for the Get-FrozenReadmeAggregateCounts helper.
    [string]$ValidatorText) { # Begin the work controlled by the preceding condition or operation.

    $found = # Set the found for the operations that follow.
        New-Object System.Collections.Generic.List[string] # Compute the value assigned to the found.

    $readmeBlocks = # Set the readme blocks for the operations that follow.
        [regex]::Matches( # Compute the value assigned to the readme blocks.
            $ValidatorText, # Pass this argument to Matches as part of the current transformation.
            $readmeAssertionPattern) # Pass this argument to Matches as part of the current transformation.

    foreach ($readmeBlock in $readmeBlocks) { # Handle each entry in the supplied collection before moving to the next one.
        $markers = # Collect the markers for the next processing step.
            [string]$readmeBlock.Groups["markers"].Value # Compute the value assigned to the markers.

        $countMatches = # Set the count matches for the operations that follow.
            [regex]::Matches( # Compute the value assigned to the count matches.
                $markers, # Pass this argument to Matches as part of the current transformation.
                $aggregateCountPattern, # Pass this argument to Matches as part of the current transformation.
                [System.Text.RegularExpressions.RegexOptions]::IgnoreCase) # Pass this argument to Matches as part of the current transformation.

        foreach ($countMatch in $countMatches) { # Handle each entry in the supplied collection before moving to the next one.
            $found.Add( # Add the prepared entry to the accumulated results.
                [string]$countMatch.Value) # Pass this argument to Add as part of the current transformation.
        } # Finish the per-entry work before advancing the enumeration.
    } # Finish the per-entry work before advancing the enumeration.

    return (@($found)) # Return the stated value or end the helper on this control path.
} # Return control to the caller after Get-FrozenReadmeAggregateCounts completes.

# Self-test: a historical lower bound in catalog logic is legitimate and must not be
# confused with a literal count required from README.md.
$validGuardFixture = # Set the valid guard fixture for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        'if ($algorithms.Count -lt 20) { throw "expected at least 20 public algorithms." }', # Keep this text entry in the order expected by its consumer.
        'Require-Contains "README.md" @("grasp-feo-resende-1995")' # Keep this text entry in the order expected by its consumer.
    ) -join [Environment]::NewLine # Complete this operation using the specified value or member.

if (@(Get-FrozenReadmeAggregateCounts $validGuardFixture).Count -ne 0) { # Check the number of matching entries before using the result.
    throw "README historical compatibility self-test: catalog lower bound produced a false-positive README aggregate count." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

$invalidGuardFixtures = # Set the invalid guard fixtures for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        'Require-Contains "README.md" @("19 trajectory methods","iterated-greedy-ruiz-stutzle-2007")', # Keep this text entry in the order expected by its consumer.
        'C "README.md" @("19 trajectory methods","great-deluge-dueck-1993")' # Keep this text entry in the order expected by its consumer.
    ) # Finish collecting the inputs for the next operation.

foreach ($invalidGuardFixture in $invalidGuardFixtures) { # Handle each entry in the supplied collection before moving to the next one.
    $fixtureMatches = # Set the fixture matches for the operations that follow.
        @(Get-FrozenReadmeAggregateCounts $invalidGuardFixture) # Compute the value assigned to the fixture matches.

    if ($fixtureMatches.Count -ne 1 -or # Choose this case from the comparison with the expected value.
        [string]$fixtureMatches[0] -ne "19 trajectory methods") { # Allow this alternative to satisfy the check.
        throw "README historical compatibility self-test: frozen README aggregate count was not detected." # Fail when the result count does not meet the contract.
    } # Continue only with the expected number of matches.
} # Finish the per-entry work before advancing the enumeration.

$algorithmValidators = # Set the algorithm validators for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        Get-ChildItem <# Collect the matching file-system entries before applying downstream filters. #> `
            -LiteralPath (Join-Path $Root "docs") <# Resolve the path from the specified base and child location. #> <# Use this path literally so metacharacters do not change the selected input. #> `
            -Filter "Test-*.ps1" <# Limit the enumerated inputs to files matching this filter. #> `
            -File # Consider only regular files in this enumeration.
    ) # Finish collecting the inputs for the next operation.

foreach ($validator in $algorithmValidators) { # Handle each entry in the supplied collection before moving to the next one.
    if ($validator.Name -eq "Test-ReadmeQuality.ps1" -or # Choose this case from the comparison with the expected value.
        $validator.Name -eq "Test-ReadmeHistoricalCompatibility.ps1") { # Allow this alternative to satisfy the check.
        continue # Skip the remainder of this iteration and advance to the next entry.
    } # Return to the common path after the condition-dependent work.

    $validatorText = # Retain the validator text for rendering or validation.
        [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
            $validator.FullName, # Pass this argument to ReadAllText as part of the current transformation.
            [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

    $frozenCounts = # Set the frozen counts for the operations that follow.
        @(Get-FrozenReadmeAggregateCounts $validatorText) # Compute the value assigned to the frozen counts.

    foreach ($frozenCount in $frozenCounts) { # Handle each entry in the supplied collection before moving to the next one.
        $message = # Set the message for the operations that follow.
            "README historical compatibility: algorithm validator '$($validator.Name)' freezes aggregate README count '$frozenCount'. Aggregate counts belong only to Test-ReadmeQuality.ps1." # Compute the value assigned to the message.

        throw $message # Supply the message value to the operation.
    } # Finish the per-entry work before advancing the enumeration.
} # Finish the per-entry work before advancing the enumeration.

# Historical algorithm/component validators must remain forward-compatible with later
# releases. A component-only historical validator may assert a lower bound, uniqueness of
# its own public IDs and its own component counts, but it must not freeze the repository-wide
# public algorithm catalog at an exact historical size.
function Get-FrozenPublicCatalogExactCounts( # Declare the inputs for the Get-FrozenPublicCatalogExactCounts helper.
    [string]$ValidatorText) { # Begin the work controlled by the preceding condition or operation.

    $pattern = # Set the pattern for the operations that follow.
        '(?is)@\(\s*\$[A-Za-z_][A-Za-z0-9_]*\.algorithms\s*\)\.Count\s*-(?:eq|ne)\s*\d+' # Compute the value assigned to the pattern.

    return @( # Return the stated value or end the helper on this control path.
        [regex]::Matches( # Run the Matches operation using the supplied arguments.
            $ValidatorText, # Pass this argument to Matches as part of the current transformation.
            $pattern) | # Pass this argument to Matches as part of the current transformation.
        ForEach-Object { # Apply the following mapping to each pipeline input.
            [string]$_.Value # Complete this operation using the specified value or member.
        } # Complete the work in this scope before continuing the enclosing operation.
    ) # Finish collecting the inputs for the next operation.
} # Return control to the caller after Get-FrozenPublicCatalogExactCounts completes.

$validPublicCatalogGuardFixture = # Set the valid public catalog guard fixture for the operations that follow.
    'if (@($publicCatalog.algorithms).Count -lt 44) { throw "preserve the historical floor" }' # Compute the value assigned to the valid public catalog guard fixture.

if (@(Get-FrozenPublicCatalogExactCounts $validPublicCatalogGuardFixture).Count -ne 0) { # Check the number of matching entries before using the result.
    throw "Historical validator forward-compatibility self-test: a legitimate lower-bound catalog guard was rejected." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

$invalidPublicCatalogGuardFixture = # Set the invalid public catalog guard fixture for the operations that follow.
    'if (@($publicCatalog.algorithms).Count -ne 44) { throw "freeze future releases" }' # Compute the value assigned to the invalid public catalog guard fixture.

if (@(Get-FrozenPublicCatalogExactCounts $invalidPublicCatalogGuardFixture).Count -ne 1) { # Check the number of matching entries before using the result.
    throw "Historical validator forward-compatibility self-test: an exact historical public-catalog count was not detected." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

foreach ($validator in $algorithmValidators) { # Handle each entry in the supplied collection before moving to the next one.
    if ($validator.Name -eq "Test-DocumentationParity.ps1" -or # Choose this case from the comparison with the expected value.
        $validator.Name -eq "Test-ReadmeQuality.ps1" -or # Allow this alternative to satisfy the check.
        $validator.Name -eq "Test-ReadmeHistoricalCompatibility.ps1") { # Allow this alternative to satisfy the check.

        continue # Skip the remainder of this iteration and advance to the next entry.
    } # Return to the common path after the condition-dependent work.

    $validatorText = # Retain the validator text for rendering or validation.
        [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
            $validator.FullName, # Pass this argument to ReadAllText as part of the current transformation.
            [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

    $frozenPublicCounts = # Set the frozen public counts for the operations that follow.
        @(Get-FrozenPublicCatalogExactCounts $validatorText) # Compute the value assigned to the frozen public counts.

    foreach ($frozenPublicCount in $frozenPublicCounts) { # Handle each entry in the supplied collection before moving to the next one.
        throw ( # Provide the inputs within this expression before evaluating its result.
            "Historical validator forward compatibility: algorithm/component validator " + # Append this part to the expression assembled on the following line.
            "'$($validator.Name)' freezes the repository-wide public algorithm catalog " + # Add this contribution to the accumulated value or output.
            "with '$frozenPublicCount'. Use a historical lower bound plus method-specific " + # Add this contribution to the accumulated value or output.
            "identity/component invariants instead.") # Add this contribution to the accumulated value or output.
    } # Finish the per-entry work before advancing the enumeration.
} # Finish the per-entry work before advancing the enumeration.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> `
    "Historical-validator public-catalog forward compatibility passed: exact historical global counts are forbidden outside current-product parity/quality validators." <# Supply this input to Write-Host before the downstream operation. #> `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> `
    "Historical-validator README aggregate-count isolation passed: catalog lower bounds are allowed; frozen README counts are forbidden." <# Supply this input to Write-Host before the downstream operation. #> `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> `
    "README historical compatibility passed: legacy validator markers preserved inside the redesigned public README." <# Supply this input to Write-Host before the downstream operation. #> `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
