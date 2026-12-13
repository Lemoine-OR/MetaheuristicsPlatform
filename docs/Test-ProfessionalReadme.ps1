[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = "" # Accept the root input used by this script or helper.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

if ([string]::IsNullOrWhiteSpace($Root)) { # Choose this path based on whether the required text is present.
    if ([string]::IsNullOrWhiteSpace($PSScriptRoot)) { # Check the stated validation precondition.
        throw "Repository root is required." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    $Root = # Resolve the root for the file operation that follows.
        Split-Path <# Separate the requested part of the path for the next file operation. #> <# Separate the requested part of the path for the next file operation. #> <# Separate the requested part of the path for the next file operation. #> <# Separate the requested part of the path for the next file operation. #> `
            -Parent <# Supply the parent option for this command. #> <# Supply the parent option for this command. #> `
            $PSScriptRoot # Pass the psscript root value to this command.
} # Complete the actions selected by whether the required text is present.

$Root = # Resolve the root for the file operation that follows.
    [System.IO.Path]::GetFullPath( # Compute the value assigned to the root.
        $Root)

function Get-HistoricalReadmeRequirements([string]$RepositoryRoot) { # Keep the work and temporary values for Get-HistoricalReadmeRequirements local to this helper.
    $docsRoot = # Resolve the docs root for the file operation that follows.
        Join-Path <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> `
            $RepositoryRoot <# Pass the repository root value to this command. #> <# Pass the repository root value to this command. #> `
            "docs"

    $testScripts = # Set the test scripts for the operations that follow.
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            Get-ChildItem <# Collect the matching file-system entries before applying downstream filters. #> <# Collect the matching file-system entries before applying downstream filters. #> <# Collect the matching file-system entries before applying downstream filters. #> <# Collect the matching file-system entries before applying downstream filters. #> `
                -LiteralPath $docsRoot <# Use this path literally so metacharacters do not change the selected input. #> <# Use this path literally so metacharacters do not change the selected input. #> <# Use this path literally so metacharacters do not change the selected input. #> <# Use this path literally so metacharacters do not change the selected input. #> <# Use this path literally so metacharacters do not change the selected input. #> `
                -Filter "Test-*.ps1" <# Limit the enumerated inputs to files matching this filter. #> <# Limit the enumerated inputs to files matching this filter. #> <# Limit the enumerated inputs to files matching this filter. #> <# Limit the enumerated inputs to files matching this filter. #> <# Limit the enumerated inputs to files matching this filter. #> `
                -File | # Consider only regular files in this enumeration.
            Sort-Object FullName # Make the result order deterministic for display or downstream comparison.
        ) # Finish collecting the inputs for the next operation.

    if (@($testScripts).Length -eq 0) { # Check the stated validation precondition.
        throw "README compatibility extraction: no docs/Test-*.ps1 scripts were found." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    $requirements = @() # Set the requirements for the operations that follow.

    foreach ($testScript in $testScripts) { # Handle each entry in the supplied collection before moving to the next one.
        $tokens = $null # Set the tokens for the operations that follow.
        $parseErrors = $null # Set the parse errors for the operations that follow.

        $ast = # Set the ast for the operations that follow.
            [System.Management.Automation.Language.Parser]::ParseFile( # Compute the value assigned to the ast.
                [string]$testScript.FullName,
                [ref]$tokens,
                [ref]$parseErrors)

        if (@($parseErrors).Length -ne 0) { # Check the stated validation precondition.
            throw ( # Stop before proceeding with invalid or incomplete inputs.
                "README compatibility extraction: validator '{0}' does not parse." -f
                [string]$testScript.Name)
        } # Continue only if this validation guard passes.

        # Primary contract form used by historical validators:
        #
        # Require-Contains `
        #     "README.md" @(
        #         "marker-a",
        #         "marker-b"
        #     )
        #
        # Do not key this to a helper function name. Any command invocation
        # containing the exact README.md literal is inspected; string literals
        # occurring after README.md within that same CommandAst are preserved.
        $commands = # Set the commands for the operations that follow.
            @( # Collect these pipeline results as an explicit array, including empty and single-item results.
                $ast.FindAll( # Run the FindAll operation using the supplied arguments.
                    {
                        param($node)

                        return ( # Return the stated value or end the helper on this control path.
                            $node -is
                            [System.Management.Automation.Language.CommandAst])
                    },
                    $true)
            ) # Finish collecting the inputs for the next operation.

        foreach ($command in $commands) { # Handle each entry in the supplied collection before moving to the next one.
            $stringNodes = # Set the string nodes for the operations that follow.
                @( # Collect these pipeline results as an explicit array, including empty and single-item results.
                    $command.FindAll( # Run the FindAll operation using the supplied arguments.
                        {
                            param($node)

                            return ( # Return the stated value or end the helper on this control path.
                                $node -is
                                [System.Management.Automation.Language.StringConstantExpressionAst] -or
                                $node -is
                                [System.Management.Automation.Language.ExpandableStringExpressionAst])
                        },
                        $true) |
                    Sort-Object { # Make the result order deterministic for display or downstream comparison.
                        $_.Extent.StartOffset
                    }
                ) # Finish collecting the inputs for the next operation.

            $readmeNodes = # Set the readme nodes for the operations that follow.
                @( # Collect these pipeline results as an explicit array, including empty and single-item results.
                    $stringNodes | # Pass the selected output into the pipeline ending in Where-Object.
                    Where-Object { # Keep only the entries matching the following predicate.
                        [string]::Equals( # Run the Equals operation using the supplied arguments.
                            [string]$_.Value,
                            "README.md", # Identify the source or generated artifact consumed by this operation.
                            [System.StringComparison]::OrdinalIgnoreCase)
                    }
                ) # Finish collecting the inputs for the next operation.

            if (@($readmeNodes).Length -eq 0) { # Apply this part of the workflow only when its input or state condition holds.
                continue
            } # Return to the common path after the condition-dependent work.

            $readmeNode = # Set the readme node for the operations that follow.
                $readmeNodes[0] # Compute the value assigned to the readme node.

            $readmeOffset = # Set the readme offset for the operations that follow.
                [int]$readmeNode.Extent.StartOffset # Compute the value assigned to the readme offset.

            foreach ($stringNode in $stringNodes) { # Handle each entry in the supplied collection before moving to the next one.
                if ([int]$stringNode.Extent.StartOffset -le
                    $readmeOffset) {

                    continue
                } # Return to the common path after the condition-dependent work.

                $value = # Set the value for the operations that follow.
                    [string]$stringNode.Value # Compute the value assigned to the value.

                if ([string]::IsNullOrWhiteSpace(
                        $value)) {

                    continue
                } # Complete the actions selected by whether the required text is present.

                $requirements += # Accumulate this contribution in the requirements.
                    $value # Compute the value assigned to the requirements.
            } # Finish the per-entry work before advancing the enumeration.
        } # Finish the per-entry work before advancing the enumeration.

        # Secondary compatibility form retained deliberately. It was the v4
        # assumption and may still be useful if a validator later stores
        # per-file requirements in a hashtable keyed by README.md.
        $hashtables = # Set the hashtables for the operations that follow.
            @( # Collect these pipeline results as an explicit array, including empty and single-item results.
                $ast.FindAll( # Run the FindAll operation using the supplied arguments.
                    {
                        param($node)

                        return ( # Return the stated value or end the helper on this control path.
                            $node -is
                            [System.Management.Automation.Language.HashtableAst])
                    },
                    $true)
            ) # Finish collecting the inputs for the next operation.

        foreach ($hashtable in $hashtables) { # Handle each entry in the supplied collection before moving to the next one.
            foreach ($pair in $hashtable.KeyValuePairs) { # Handle each entry in the supplied collection before moving to the next one.
                $keyAst = # Set the key ast for the operations that follow.
                    $pair.Item1 # Compute the value assigned to the key ast.

                $keyValue = "" # Set the key value for the operations that follow.

                if ($keyAst -is
                    [System.Management.Automation.Language.StringConstantExpressionAst]) {

                    $keyValue = # Set the key value for the operations that follow.
                        [string]$keyAst.Value # Compute the value assigned to the key value.
                } # Return to the common path after the condition-dependent work.
                elseif ($keyAst -is
                    [System.Management.Automation.Language.ExpandableStringExpressionAst]) {

                    $keyValue = # Set the key value for the operations that follow.
                        [string]$keyAst.Value # Compute the value assigned to the key value.
                } # Return to the common path after the condition-dependent work.

                if (-not [string]::Equals(
                        $keyValue,
                        "README.md", # Identify the source or generated artifact consumed by this operation.
                        [System.StringComparison]::OrdinalIgnoreCase)) {

                    continue
                } # Return to the common path after the condition-dependent work.

                $stringNodes = # Set the string nodes for the operations that follow.
                    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
                        $pair.Item2.FindAll( # Run the FindAll operation using the supplied arguments.
                            {
                                param($node)

                                return ( # Return the stated value or end the helper on this control path.
                                    $node -is
                                    [System.Management.Automation.Language.StringConstantExpressionAst] -or
                                    $node -is
                                    [System.Management.Automation.Language.ExpandableStringExpressionAst])
                            },
                            $true) |
                        Sort-Object { # Make the result order deterministic for display or downstream comparison.
                            $_.Extent.StartOffset
                        }
                    ) # Finish collecting the inputs for the next operation.

                foreach ($stringNode in $stringNodes) { # Handle each entry in the supplied collection before moving to the next one.
                    $value = # Set the value for the operations that follow.
                        [string]$stringNode.Value # Compute the value assigned to the value.

                    if ([string]::IsNullOrWhiteSpace(
                            $value)) {

                        continue
                    } # Complete the actions selected by whether the required text is present.

                    $requirements += # Accumulate this contribution in the requirements.
                        $value # Compute the value assigned to the requirements.
                } # Finish the per-entry work before advancing the enumeration.
            } # Finish the per-entry work before advancing the enumeration.
        } # Finish the per-entry work before advancing the enumeration.
    } # Finish the per-entry work before advancing the enumeration.

    $requirements | # Pass the selected output into the pipeline ending in Sort-Object.
        Sort-Object -Unique # Make the result order deterministic for display or downstream comparison.
} # Return control to the caller after Get-HistoricalReadmeRequirements completes.

$builderPath =$builderPath = # Resolve the builder path for the file operation that follows.
    Join-Path <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> `
        $Root <# Pass the root value to this command. #> <# Pass the root value to this command. #> `
        "docs\Build-ProfessionalReadme.ps1" # Identify the source or generated artifact consumed by this operation.

& $builderPath `
    -Root $Root <# Supply the root option for this command. #> <# Supply the root option for this command. #> `
    -Check # Supply the check option for this command.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        (Join-Path $Root "docs\algorithm-catalog.json"),
        [System.Text.Encoding]::UTF8) |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$algorithms = # Collect the records to inspect or render in the next stage.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $catalog.algorithms
    ) # Finish collecting the inputs for the next operation.

$families = # Collect the records to inspect or render in the next stage.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $catalog.families
    ) # Finish collecting the inputs for the next operation.

if (@($algorithms).Length -ne 155) { # Check the stated validation precondition.
    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "Professional README parity: expected exactly 155 algorithms; found {0}." -f
        @($algorithms).Length)
} # Continue only if this validation guard passes.

if (@($families).Length -ne 8) { # Check the stated validation precondition.
    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "Professional README parity: expected exactly 8 families; found {0}." -f
        @($families).Length)
} # Continue only if this validation guard passes.

$readme = # Set the readme for the operations that follow.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        (Join-Path $Root "README.md"),
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

$normalized = # Set the normalized for the operations that follow.
    $readme.Replace( # Compute the value assigned to the normalized.
        "`r`n",
        "`n")

$normalized = # Set the normalized for the operations that follow.
    $normalized.Replace( # Compute the value assigned to the normalized.
        "`r",
        "`n")

foreach ($forbidden in @(
    'colspan=',
    'width="20%"',
    'width="25%"',
    'width="33%"',
    'width="100%"'
)) { # Finish collecting the input list before processing its entries.
    if ($normalized.IndexOf(
            $forbidden,
            [System.StringComparison]::OrdinalIgnoreCase) -ge 0) {

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "Professional README parity: non-uniform table layout token is forbidden: {0}" -f
            $forbidden)
    } # Continue only if this validation guard passes.
} # Finish the per-entry work before advancing the enumeration.

$requiredSections = # Set the required sections for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        "## Optimization capabilities", # Use this heading to identify and organize the associated documentation section.
        "## Multi-objective and many-objective optimization", # Use this heading to identify and organize the associated documentation section.
        "## Constraint handling and multimodal optimization", # Use this heading to identify and organize the associated documentation section.
        "## Hyper-heuristics and matheuristics", # Use this heading to identify and organize the associated documentation section.
        "## Complete scientific taxonomy", # Use this heading to identify and organize the associated documentation section.
        "## Why MetaheuristicsPlatform?", # Use this heading to identify and organize the associated documentation section.
        "## v1.0 stability contract", # Use this heading to identify and organize the associated documentation section.
        "## Start in 30 seconds", # Use this heading to identify and organize the associated documentation section.
        "## All algorithms", # Use this heading to identify and organize the associated documentation section.
        "## Scientific components", # Use this heading to identify and organize the associated documentation section.
        "## Build and validate", # Use this heading to identify and organize the associated documentation section.
        "## Documentation and scientific provenance", # Use this heading to identify and organize the associated documentation section.
        "## Keywords and discoverability" # Use this heading to identify and organize the associated documentation section.
    ) # Finish collecting the inputs for the next operation.

foreach ($section in $requiredSections) { # Handle each entry in the supplied collection before moving to the next one.
    if ($normalized.IndexOf(
            $section,
            [System.StringComparison]::Ordinal) -lt 0) {

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "Professional README parity: missing section '{0}'." -f
            $section)
    } # Continue only if this validation guard passes.
} # Finish the per-entry work before advancing the enumeration.

$requiredDynamicQualityMarkers = # Collect the required dynamic quality markers for the next processing step.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        ("{0} public algorithms" -f @($algorithms).Length),
        ("{0} swarm methods" -f @(
            $algorithms | # Pass the selected output into the pipeline ending in Where-Object.
            Where-Object { # Keep only the entries matching the following predicate.
                [string]$_.category -eq
                "swarm-intelligence"
            }
        ).Length),
        ("{0} evolutionary methods" -f @(
            $algorithms | # Pass the selected output into the pipeline ending in Where-Object.
            Where-Object { # Keep only the entries matching the following predicate.
                [string]$_.category -eq
                "evolutionary-methods"
            }
        ).Length),
        ("{0} trajectory methods" -f @(
            $algorithms | # Pass the selected output into the pipeline ending in Where-Object.
            Where-Object { # Keep only the entries matching the following predicate.
                [string]$_.category -eq
                "trajectory-based-methods"
            }
        ).Length)
    ) # Finish collecting the inputs for the next operation.

foreach ($dynamicQualityMarker in $requiredDynamicQualityMarkers) { # Handle each entry in the supplied collection before moving to the next one.
    if ($normalized.IndexOf(
            $dynamicQualityMarker,
            [System.StringComparison]::Ordinal) -lt 0) {

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "Professional README parity: historical README-quality marker missing: '{0}'." -f
            $dynamicQualityMarker)
    } # Continue only if this validation guard passes.
} # Finish the per-entry work before advancing the enumeration.

$requiredScientificTerms = # Set the required scientific terms for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        "single-objective",
        "multi-objective",
        "many-objective",
        "Pareto optimization",
        "constraint handling",
        "multimodal optimization",
        "niching",
        "hyper-heuristics",
        "adaptive operator selection",
        "matheuristics",
        "mathematical programming",
        "mixed-integer programming",
        "exact repair",
        "NSGA-II",
        "MOEA/D",
        "MOPSO",
        "SMPSO",
        "NSGA-III",
        "RVEA",
        "SPEA2",
        "MO-CMA-ES",
        "HypE",
        "Local Branching",
        "Feasibility Pump",
        "Kernel Search",
        "Proximity Search",
        "Kernel Pump",
        "simulated annealing",
        "tabu search",
        "variable neighborhood search",
        "large neighborhood search",
        "GRASP",
        "memetic algorithms",
        "CMA-ES",
        "differential evolution",
        "particle swarm optimization",
        "ant colony optimization",
        "operations research",
        "reproducible optimization"
    ) # Finish collecting the inputs for the next operation.

foreach ($term in $requiredScientificTerms) { # Handle each entry in the supplied collection before moving to the next one.
    if ($normalized.IndexOf(
            $term,
            [System.StringComparison]::OrdinalIgnoreCase) -lt 0) {

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "Professional README parity: missing scientific/discoverability term '{0}'." -f
            $term)
    } # Continue only if this validation guard passes.
} # Finish the per-entry work before advancing the enumeration.

$beginMarker = # Set the begin marker for the operations that follow.
    "<!-- PROFESSIONAL-ALGORITHM-CATALOG-BEGIN -->" # Compute the value assigned to the begin marker.

$endMarker = # Set the end marker for the operations that follow.
    "<!-- PROFESSIONAL-ALGORITHM-CATALOG-END -->" # Compute the value assigned to the end marker.

$beginIndex = # Set the begin index for the operations that follow.
    $normalized.IndexOf( # Compute the value assigned to the begin index.
        $beginMarker,
        [System.StringComparison]::Ordinal)

$endIndex = # Set the end index for the operations that follow.
    $normalized.IndexOf( # Compute the value assigned to the end index.
        $endMarker,
        [System.StringComparison]::Ordinal)

if ($beginIndex -lt 0 -or
    $endIndex -lt 0 -or
    $endIndex -le $beginIndex) {

    throw "Professional README parity: algorithm-catalog markers are missing or out of order." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ($normalized.IndexOf(
        $beginMarker,
        $beginIndex + $beginMarker.Length,
        [System.StringComparison]::Ordinal) -ge 0 -or
    $normalized.IndexOf( # Locate the marker used to anchor the next operation.
        $endMarker,
        $endIndex + $endMarker.Length,
        [System.StringComparison]::Ordinal) -ge 0) {

    throw "Professional README parity: algorithm-catalog markers are not unique." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$catalogRegion = # Set the catalog region for the operations that follow.
    $normalized.Substring( # Compute the value assigned to the catalog region.
        $beginIndex,
        ($endIndex + $endMarker.Length) -
        $beginIndex)

$cardMatches = # Set the card matches for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        [regex]::Matches( # Run the Matches operation using the supplied arguments.
            $catalogRegion,
            'data-stable-id="([^"]+)"')
    ) # Finish collecting the inputs for the next operation.

if (@($cardMatches).Length -ne
    @($algorithms).Length) {

    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "Professional README parity: expected {0} catalog cards, found {1}." -f
        @($algorithms).Length,
        @($cardMatches).Length)
} # Continue only if this validation guard passes.

foreach ($algorithm in $algorithms) { # Process the current algorithm descriptor before advancing the input collection.
    $token = # Set the token for the operations that follow.
        'data-stable-id="' + # Compute the value assigned to the token.
        [string]$algorithm.id +
        '"'

    $matches = # Set the matches for the operations that follow.
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            [regex]::Matches( # Run the Matches operation using the supplied arguments.
                $catalogRegion,
                [regex]::Escape( # Run the Escape operation using the supplied arguments.
                    $token))
        ) # Finish collecting the inputs for the next operation.

    if (@($matches).Length -ne 1) { # Check the stated validation precondition.
        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "Professional README parity: stable ID '{0}' must appear exactly once as a catalog card; found {1}." -f
            [string]$algorithm.id,
            @($matches).Length)
    } # Continue only if this validation guard passes.
} # Complete the work for the current algorithm descriptor before moving to the next item.

$expectedRows = # Collect the expected rows for the next processing step.
    0 # Compute the value assigned to the expected rows.

foreach ($family in $families) { # Process the current scientific family before advancing the input collection.
    $familyAlgorithms = # Set the family algorithms for the operations that follow.
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            $algorithms | # Pass the selected output into the pipeline ending in Where-Object.
            Where-Object { # Keep only the entries matching the following predicate.
                [string]$_.category -eq
                [string]$family.id
            }
        ) # Finish collecting the inputs for the next operation.

    $count = # Keep the count for the later report or validation condition.
        @($familyAlgorithms).Length # Compute the value assigned to the count.

    $heading = # Set the heading for the operations that follow.
        "### " + # Compute the value assigned to the heading.
        [string]$family.name +
        " (" +
        $count +
        ")"

    if ($catalogRegion.IndexOf(
            $heading,
            [System.StringComparison]::Ordinal) -lt 0) {

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "Professional README parity: family heading missing or count drifted: '{0}'." -f
            $heading)
    } # Continue only if this validation guard passes.

    $rows = # Collect the rows for the next processing step.
        [int]( # Compute the value assigned to the rows.
            [Math]::Ceiling( # Run the Ceiling operation using the supplied arguments.
                $count /
                2.0))

    $expectedRows += # Collect the expected rows for the next processing step.
        $rows # Compute the value assigned to the expected rows.
} # Complete the work for the current scientific family before moving to the next item.

$rowMatches = # Set the row matches for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        [regex]::Matches( # Run the Matches operation using the supplied arguments.
            $catalogRegion,
            '(?m)^<tr>$')
    ) # Finish collecting the inputs for the next operation.

if (@($rowMatches).Length -ne
    $expectedRows) {

    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "Professional README parity: expected {0} two-column catalog rows, found {1}." -f
        $expectedRows,
        @($rowMatches).Length)
} # Continue only if this validation guard passes.

$catalogCellMatches = # Set the catalog cell matches for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        [regex]::Matches( # Run the Matches operation using the supplied arguments.
            $catalogRegion,
            '<td width="50%" valign="top"') # Supply this markup fragment to the generated document.
    ) # Finish collecting the inputs for the next operation.

if (@($catalogCellMatches).Length -ne
    (2 * $expectedRows)) {

    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "Professional README parity: expected {0} 50%-width catalog cells, found {1}." -f
        (2 * $expectedRows),
        @($catalogCellMatches).Length)
} # Continue only if this validation guard passes.

$taxonomyStart = # Set the taxonomy start for the operations that follow.
    $normalized.IndexOf( # Compute the value assigned to the taxonomy start.
        "## Complete scientific taxonomy", # Use this heading to identify and organize the associated documentation section.
        [System.StringComparison]::Ordinal)

$taxonomyEnd = # Set the taxonomy end for the operations that follow.
    $normalized.IndexOf( # Compute the value assigned to the taxonomy end.
        "## Why MetaheuristicsPlatform?", # Use this heading to identify and organize the associated documentation section.
        [System.StringComparison]::Ordinal)

if ($taxonomyStart -lt 0 -or
    $taxonomyEnd -le $taxonomyStart) {

    throw "Professional README parity: taxonomy region cannot be resolved." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$taxonomyRegion = # Set the taxonomy region for the operations that follow.
    $normalized.Substring( # Compute the value assigned to the taxonomy region.
        $taxonomyStart,
        $taxonomyEnd -
        $taxonomyStart)

foreach ($family in $families) { # Process the current scientific family before advancing the input collection.
    $familyName = # Set the family name for the operations that follow.
        [string]$family.name # Compute the value assigned to the family name.

    if ($taxonomyRegion.IndexOf(
            $familyName,
            [System.StringComparison]::Ordinal) -lt 0) {

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "Professional README parity: taxonomy does not expose family '{0}'." -f
            $familyName)
    } # Continue only if this validation guard passes.
} # Complete the work for the current scientific family before moving to the next item.

$requiredComponentUrls = # Set the required component urls for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/cma-es-components.html", # Identify the source or generated artifact consumed by this operation.
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/advanced-ant-colony-optimization.html", # Identify the source or generated artifact consumed by this operation.
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/memetic-algorithm-components.html", # Identify the source or generated artifact consumed by this operation.
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/pso-communication-topologies.html", # Identify the source or generated artifact consumed by this operation.
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/simulated-annealing-cooling-schedules.html", # Identify the source or generated artifact consumed by this operation.
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/tabu-search-memory-control-strategies.html", # Identify the source or generated artifact consumed by this operation.
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/advanced-variable-neighborhood-search-variants.html", # Identify the source or generated artifact consumed by this operation.
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/path-relinking-strategies.html", # Identify the source or generated artifact consumed by this operation.
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/threshold-accepting-schedules.html", # Identify the source or generated artifact consumed by this operation.
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/acceptance-based-trajectory-methods.html", # Identify the source or generated artifact consumed by this operation.
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/advanced-iterated-greedy-strategies.html", # Identify the source or generated artifact consumed by this operation.
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/advanced-scatter-search-strategies.html", # Identify the source or generated artifact consumed by this operation.
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/advanced-genetic-algorithm-operators.html", # Identify the source or generated artifact consumed by this operation.
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/large-neighborhood-search-components.html", # Identify the source or generated artifact consumed by this operation.
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/adaptive-large-neighborhood-search-components.html", # Identify the source or generated artifact consumed by this operation.
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/advanced-adaptive-large-neighborhood-search-components.html" # Identify the source or generated artifact consumed by this operation.
    ) # Finish collecting the inputs for the next operation.

if (@($requiredComponentUrls).Length -ne 16) { # Check the stated validation precondition.
    throw "Professional README parity: internal component URL contract must contain exactly 16 entries." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$componentBegin = # Set the component begin for the operations that follow.
    $normalized.IndexOf( # Compute the value assigned to the component begin.
        "<!-- SCIENTIFIC-COMPONENT-CATALOG-BEGIN -->", # Supply this markup fragment to the generated document.
        [System.StringComparison]::Ordinal)

$componentEnd = # Set the component end for the operations that follow.
    $normalized.IndexOf( # Compute the value assigned to the component end.
        "<!-- SCIENTIFIC-COMPONENT-CATALOG-END -->", # Supply this markup fragment to the generated document.
        [System.StringComparison]::Ordinal)

if ($componentBegin -lt 0 -or
    $componentEnd -le $componentBegin) {

    throw "Professional README parity: scientific component-catalog markers are missing or out of order." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$componentRegion = # Set the component region for the operations that follow.
    $normalized.Substring( # Compute the value assigned to the component region.
        $componentBegin,
        ($componentEnd +
            "<!-- SCIENTIFIC-COMPONENT-CATALOG-END -->".Length) - # Supply this markup fragment to the generated document.
        $componentBegin)

$componentCells = # Set the component cells for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        [regex]::Matches( # Run the Matches operation using the supplied arguments.
            $componentRegion,
            '<td width="50%" valign="top" data-component-url="') # Supply this markup fragment to the generated document.
    ) # Finish collecting the inputs for the next operation.

if (@($componentCells).Length -ne 16) { # Check the stated validation precondition.
    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "Professional README parity: expected 16 uniform scientific-component cells; found {0}." -f
        @($componentCells).Length)
} # Continue only if this validation guard passes.

$componentRows = # Collect the component rows for the next processing step.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        [regex]::Matches( # Run the Matches operation using the supplied arguments.
            $componentRegion,
            '(?m)^<tr>$')
    ) # Finish collecting the inputs for the next operation.

if (@($componentRows).Length -ne 8) { # Check the stated validation precondition.
    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "Professional README parity: expected 8 two-column scientific-component rows; found {0}." -f
        @($componentRows).Length)
} # Continue only if this validation guard passes.

foreach ($componentUrl in $requiredComponentUrls) { # Handle each entry in the supplied collection before moving to the next one.
    $urlMatches = # Set the url matches for the operations that follow.
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            [regex]::Matches( # Run the Matches operation using the supplied arguments.
                $componentRegion,
                [regex]::Escape( # Run the Escape operation using the supplied arguments.
                    $componentUrl))
        ) # Finish collecting the inputs for the next operation.

    if (@($urlMatches).Length -ne 2) { # Check the stated validation precondition.
        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "Professional README parity: component URL '{0}' must appear exactly twice in its component card (data attribute + href); found {1}." -f
            $componentUrl,
            @($urlMatches).Length)
    } # Continue only if this validation guard passes.
} # Finish the per-entry work before advancing the enumeration.

$historicalReadmeRequirements = # Set the historical readme requirements for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        Get-HistoricalReadmeRequirements <# Invoke Get-HistoricalReadmeRequirements with the inputs selected on this path. #> <# Invoke Get-HistoricalReadmeRequirements with the inputs selected on this path. #> `
            -RepositoryRoot $Root # Supply the repository root option for this command.
    ) # Finish collecting the inputs for the next operation.

if (@($historicalReadmeRequirements).Length -eq 0) { # Check the stated validation precondition.
    throw "Professional README parity: no historical README requirements were extracted by AST." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$knownThresholdRequirements = # Set the known threshold requirements for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        "threshold-accepting-dueck-scheuer-1990",
        "components/threshold-accepting-schedules.html" # Identify the source or generated artifact consumed by this operation.
    ) # Finish collecting the inputs for the next operation.

foreach ($knownThresholdRequirement in $knownThresholdRequirements) { # Handle each entry in the supplied collection before moving to the next one.
    $knownThresholdMatches = # Set the known threshold matches for the operations that follow.
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            $historicalReadmeRequirements | # Pass the selected output into the pipeline ending in Where-Object.
            Where-Object { # Keep only the entries matching the following predicate.
                [string]::Equals( # Run the Equals operation using the supplied arguments.
                    [string]$_,
                    $knownThresholdRequirement,
                    [System.StringComparison]::Ordinal)
            }
        ) # Finish collecting the inputs for the next operation.

    if (@($knownThresholdMatches).Length -ne 1) { # Check the stated validation precondition.
        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "Professional README parity: CommandAst extractor did not recover the known Threshold Accepting README contract '{0}'." -f
            $knownThresholdRequirement)
    } # Continue only if this validation guard passes.
} # Finish the per-entry work before advancing the enumeration.

$missingHistoricalRequirements = @() # Set the missing historical requirements for the operations that follow.

foreach ($requirement in $historicalReadmeRequirements) { # Handle each entry in the supplied collection before moving to the next one.
    if ($normalized.IndexOf(
            [string]$requirement,
            [System.StringComparison]::Ordinal) -lt 0) {

        $missingHistoricalRequirements += # Accumulate this contribution in the missing historical requirements.
            [string]$requirement # Compute the value assigned to the missing historical requirements.
    } # Return to the common path after the condition-dependent work.
} # Finish the per-entry work before advancing the enumeration.

if (@($missingHistoricalRequirements).Length -ne 0) { # Check the stated validation precondition.
    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "Professional README parity: {0} historical README validator requirement(s) are missing: {1}" -f
        @($missingHistoricalRequirements).Length,
        (@($missingHistoricalRequirements) -join " | "))
} # Continue only if this validation guard passes.

if ($normalized.IndexOf(
        "## v1.0 stability contract", # Use this heading to identify and organize the associated documentation section.
        [System.StringComparison]::Ordinal) -lt 0) {

    throw "Professional README parity: direct v1 freeze README stability contract is missing." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

Write-Host ( # Emit the operation status to the runner log.
    "HISTORICAL README CONTRACT GREEN: {0} unique README requirement token(s) extracted from CommandAst/HashtableAst in docs/Test-*.ps1; all are preserved, including both Threshold Accepting sentinels and 16 scientific component catalogs." -f
    @($historicalReadmeRequirements).Length) -ForegroundColor Green

$historicalQualityPath = # Resolve the historical quality path for the file operation that follows.
    Join-Path <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> `
        $Root <# Pass the root value to this command. #> <# Pass the root value to this command. #> `
        "docs\Test-ReadmeQuality.ps1" # Identify the source or generated artifact consumed by this operation.

& $historicalQualityPath `
    -Root $Root # Supply the root option for this command.

Write-Host ( # Emit the operation status to the runner log.
    "HISTORICAL README QUALITY CONTRACT GREEN: exact Test-ReadmeQuality.ps1 passed before Build-Validated.") -ForegroundColor Green

$historicalValidatorCandidates = # Set the historical validator candidates for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        Get-ChildItem <# Collect the matching file-system entries before applying downstream filters. #> <# Collect the matching file-system entries before applying downstream filters. #> <# Collect the matching file-system entries before applying downstream filters. #> <# Collect the matching file-system entries before applying downstream filters. #> `
            -LiteralPath ( # Use this path literally so metacharacters do not change the selected input.
                Join-Path <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> `
                    $Root <# Pass the root value to this command. #> <# Pass the root value to this command. #> `
                    "docs"
            ) `
            -Filter "Test-*.ps1" <# Limit the enumerated inputs to files matching this filter. #> <# Limit the enumerated inputs to files matching this filter. #> <# Limit the enumerated inputs to files matching this filter. #> <# Limit the enumerated inputs to files matching this filter. #> <# Limit the enumerated inputs to files matching this filter. #> `
            -File | # Consider only regular files in this enumeration.
        Sort-Object FullName # Make the result order deterministic for display or downstream comparison.
    ) # Finish collecting the inputs for the next operation.

$historicalReadmeValidators = @() # Set the historical readme validators for the operations that follow.

foreach ($historicalValidator in $historicalValidatorCandidates) { # Handle each entry in the supplied collection before moving to the next one.
    if ([string]::Equals(
            [string]$historicalValidator.Name,
            "Test-ProfessionalReadme.ps1", # Identify the source or generated artifact consumed by this operation.
            [System.StringComparison]::OrdinalIgnoreCase) -or
        [string]::Equals( # Run the Equals operation using the supplied arguments.
            [string]$historicalValidator.Name,
            "Test-ReadmeQuality.ps1", # Identify the source or generated artifact consumed by this operation.
            [System.StringComparison]::OrdinalIgnoreCase)) {

        continue
    } # Return to the common path after the condition-dependent work.

    $validatorTokens = $null # Set the validator tokens for the operations that follow.
    $validatorParseErrors = $null # Set the validator parse errors for the operations that follow.

    $validatorAst = # Set the validator ast for the operations that follow.
        [System.Management.Automation.Language.Parser]::ParseFile( # Compute the value assigned to the validator ast.
            [string]$historicalValidator.FullName,
            [ref]$validatorTokens,
            [ref]$validatorParseErrors)

    if (@($validatorParseErrors).Length -ne 0) { # Check the stated validation precondition.
        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "Professional README historical-validator preflight: '{0}' does not parse." -f
            [string]$historicalValidator.Name)
    } # Continue only if this validation guard passes.

    $readmeLiteralNodes = # Set the readme literal nodes for the operations that follow.
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            $validatorAst.FindAll( # Run the FindAll operation using the supplied arguments.
                {
                    param($node)

                    if ($node -is
                        [System.Management.Automation.Language.StringConstantExpressionAst]) {

                        return [string]::Equals( # Return the stated value or end the helper on this control path.
                            [string]$node.Value,
                            "README.md", # Identify the source or generated artifact consumed by this operation.
                            [System.StringComparison]::OrdinalIgnoreCase)
                    } # Return to the common path after the condition-dependent work.

                    if ($node -is
                        [System.Management.Automation.Language.ExpandableStringExpressionAst]) {

                        return [string]::Equals( # Return the stated value or end the helper on this control path.
                            [string]$node.Value,
                            "README.md", # Identify the source or generated artifact consumed by this operation.
                            [System.StringComparison]::OrdinalIgnoreCase)
                    } # Return to the common path after the condition-dependent work.

                    return $false # Return the stated value or end the helper on this control path.
                },
                $true)
        ) # Finish collecting the inputs for the next operation.

    if (@($readmeLiteralNodes).Length -eq 0) { # Apply this part of the workflow only when its input or state condition holds.
        continue
    } # Return to the common path after the condition-dependent work.

    $parameterNames = # Collect the parameter names for the next processing step.
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            $validatorAst.ParamBlock.Parameters | # Pass the selected output into the pipeline ending in ForEach-Object.
            ForEach-Object { # Apply the following mapping to each pipeline input.
                [string]$_.Name.VariablePath.UserPath
            }
        ) # Finish collecting the inputs for the next operation.

    $rootParameters = # Set the root parameters for the operations that follow.
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            $parameterNames | # Pass the selected output into the pipeline ending in Where-Object.
            Where-Object { # Keep only the entries matching the following predicate.
                [string]::Equals( # Run the Equals operation using the supplied arguments.
                    [string]$_,
                    "Root",
                    [System.StringComparison]::OrdinalIgnoreCase)
            }
        ) # Finish collecting the inputs for the next operation.

    if (@($rootParameters).Length -ne 1) { # Check the stated validation precondition.
        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "Professional README historical-validator preflight: README-owning validator '{0}' must expose exactly one Root parameter; found parameters: {1}" -f
            [string]$historicalValidator.Name,
            (@($parameterNames) -join " | "))
    } # Continue only if this validation guard passes.

    $historicalReadmeValidators += # Accumulate this contribution in the historical readme validators.
        $historicalValidator # Compute the value assigned to the historical readme validators.
} # Finish the per-entry work before advancing the enumeration.

if (@($historicalReadmeValidators).Length -eq 0) { # Check the stated validation precondition.
    throw "Professional README historical-validator preflight: no README-owning historical validators were discovered." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

foreach ($historicalValidator in $historicalReadmeValidators) { # Handle each entry in the supplied collection before moving to the next one.
    & $historicalValidator.FullName `
        -Root $Root # Supply the root option for this command.

    Write-Host ( # Emit the operation status to the runner log.
        "HISTORICAL README VALIDATOR GREEN: {0}" -f
        [string]$historicalValidator.Name) -ForegroundColor Green
} # Finish the per-entry work before advancing the enumeration.

Write-Host ( # Emit the operation status to the runner log.
    "ALL HISTORICAL README VALIDATORS GREEN: {0} README-owning Test-*.ps1 validator(s) executed successfully before Build-Validated." -f
    @($historicalReadmeValidators).Length) -ForegroundColor Green

Write-Host ( # Emit the operation status to the runner log.
    "PROFESSIONAL README PARITY GREEN: 155 catalog cards, 8 visible scientific families, {0} uniform two-column algorithm rows, 8 uniform two-column component rows, zero colspan/full-width cards, complete multi-/many-objective, constrained, multimodal, hyper-heuristic, matheuristic, historical-validator, historical-quality and keyword coverage." -f
    $expectedRows) -ForegroundColor Green
