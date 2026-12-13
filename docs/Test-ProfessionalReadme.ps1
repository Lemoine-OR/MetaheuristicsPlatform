[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = ""
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

if ([string]::IsNullOrWhiteSpace($Root)) { # Choose this path based on whether the required text is present.
    if ([string]::IsNullOrWhiteSpace($PSScriptRoot)) { # Check the stated validation precondition.
        throw "Repository root is required." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    $Root = # Resolve the root for the file operation that follows.
        Split-Path <# Separate the requested part of the path for the next file operation. #> <# Separate the requested part of the path for the next file operation. #> `
            -Parent `
            $PSScriptRoot
} # Complete the actions selected by whether the required text is present.

$Root = # Resolve the root for the file operation that follows.
    [System.IO.Path]::GetFullPath(
        $Root)

function Get-HistoricalReadmeRequirements([string]$RepositoryRoot) { # Keep the work and temporary values for Get-HistoricalReadmeRequirements local to this helper.
    $docsRoot = # Resolve the docs root for the file operation that follows.
        Join-Path <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> `
            $RepositoryRoot `
            "docs"

    $testScripts =
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            Get-ChildItem <# Collect the matching file-system entries before applying downstream filters. #> <# Collect the matching file-system entries before applying downstream filters. #> `
                -LiteralPath $docsRoot <# Use this path literally so metacharacters do not change the selected input. #> <# Use this path literally so metacharacters do not change the selected input. #> <# Use this path literally so metacharacters do not change the selected input. #> `
                -Filter "Test-*.ps1" <# Limit the enumerated inputs to files matching this filter. #> <# Limit the enumerated inputs to files matching this filter. #> <# Limit the enumerated inputs to files matching this filter. #> `
                -File | # Consider only regular files in this enumeration.
            Sort-Object FullName # Make the result order deterministic for display or downstream comparison.
        ) # Finish collecting the inputs for the next operation.

    if (@($testScripts).Length -eq 0) { # Check the stated validation precondition.
        throw "README compatibility extraction: no docs/Test-*.ps1 scripts were found." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    $requirements = @()

    foreach ($testScript in $testScripts) { # Handle each entry in the supplied collection before moving to the next one.
        $tokens = $null
        $parseErrors = $null

        $ast =
            [System.Management.Automation.Language.Parser]::ParseFile(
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
        $commands =
            @( # Collect these pipeline results as an explicit array, including empty and single-item results.
                $ast.FindAll(
                    {
                        param($node)

                        return ( # Return the stated value or end the helper on this control path.
                            $node -is
                            [System.Management.Automation.Language.CommandAst])
                    },
                    $true)
            ) # Finish collecting the inputs for the next operation.

        foreach ($command in $commands) { # Handle each entry in the supplied collection before moving to the next one.
            $stringNodes =
                @( # Collect these pipeline results as an explicit array, including empty and single-item results.
                    $command.FindAll(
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

            $readmeNodes =
                @( # Collect these pipeline results as an explicit array, including empty and single-item results.
                    $stringNodes |
                    Where-Object { # Keep only the entries matching the following predicate.
                        [string]::Equals(
                            [string]$_.Value,
                            "README.md",
                            [System.StringComparison]::OrdinalIgnoreCase)
                    }
                ) # Finish collecting the inputs for the next operation.

            if (@($readmeNodes).Length -eq 0) { # Apply this part of the workflow only when its input or state condition holds.
                continue
            } # Return to the common path after the condition-dependent work.

            $readmeNode =
                $readmeNodes[0]

            $readmeOffset =
                [int]$readmeNode.Extent.StartOffset

            foreach ($stringNode in $stringNodes) { # Handle each entry in the supplied collection before moving to the next one.
                if ([int]$stringNode.Extent.StartOffset -le
                    $readmeOffset) {

                    continue
                } # Return to the common path after the condition-dependent work.

                $value =
                    [string]$stringNode.Value

                if ([string]::IsNullOrWhiteSpace(
                        $value)) {

                    continue
                } # Complete the actions selected by whether the required text is present.

                $requirements +=
                    $value
            } # Finish the per-entry work before advancing the enumeration.
        } # Finish the per-entry work before advancing the enumeration.

        # Secondary compatibility form retained deliberately. It was the v4
        # assumption and may still be useful if a validator later stores
        # per-file requirements in a hashtable keyed by README.md.
        $hashtables =
            @( # Collect these pipeline results as an explicit array, including empty and single-item results.
                $ast.FindAll(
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
                $keyAst =
                    $pair.Item1

                $keyValue = ""

                if ($keyAst -is
                    [System.Management.Automation.Language.StringConstantExpressionAst]) {

                    $keyValue =
                        [string]$keyAst.Value
                } # Return to the common path after the condition-dependent work.
                elseif ($keyAst -is
                    [System.Management.Automation.Language.ExpandableStringExpressionAst]) {

                    $keyValue =
                        [string]$keyAst.Value
                } # Return to the common path after the condition-dependent work.

                if (-not [string]::Equals(
                        $keyValue,
                        "README.md",
                        [System.StringComparison]::OrdinalIgnoreCase)) {

                    continue
                } # Return to the common path after the condition-dependent work.

                $stringNodes =
                    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
                        $pair.Item2.FindAll(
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
                    $value =
                        [string]$stringNode.Value

                    if ([string]::IsNullOrWhiteSpace(
                            $value)) {

                        continue
                    } # Complete the actions selected by whether the required text is present.

                    $requirements +=
                        $value
                } # Finish the per-entry work before advancing the enumeration.
            } # Finish the per-entry work before advancing the enumeration.
        } # Finish the per-entry work before advancing the enumeration.
    } # Finish the per-entry work before advancing the enumeration.

    $requirements |
        Sort-Object -Unique # Make the result order deterministic for display or downstream comparison.
} # Return control to the caller after Get-HistoricalReadmeRequirements completes.

$builderPath =$builderPath = # Resolve the builder path for the file operation that follows.
    Join-Path <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> `
        $Root `
        "docs\Build-ProfessionalReadme.ps1"

& $builderPath `
    -Root $Root `
    -Check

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

$readme =
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        (Join-Path $Root "README.md"),
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

$normalized =
    $readme.Replace(
        "`r`n",
        "`n")

$normalized =
    $normalized.Replace(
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

$requiredSections =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        "## Optimization capabilities",
        "## Multi-objective and many-objective optimization",
        "## Constraint handling and multimodal optimization",
        "## Hyper-heuristics and matheuristics",
        "## Complete scientific taxonomy",
        "## Why MetaheuristicsPlatform?",
        "## v1.0 stability contract",
        "## Start in 30 seconds",
        "## All algorithms",
        "## Scientific components",
        "## Build and validate",
        "## Documentation and scientific provenance",
        "## Keywords and discoverability"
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
            $algorithms |
            Where-Object { # Keep only the entries matching the following predicate.
                [string]$_.category -eq
                "swarm-intelligence"
            }
        ).Length),
        ("{0} evolutionary methods" -f @(
            $algorithms |
            Where-Object { # Keep only the entries matching the following predicate.
                [string]$_.category -eq
                "evolutionary-methods"
            }
        ).Length),
        ("{0} trajectory methods" -f @(
            $algorithms |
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

$requiredScientificTerms =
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

$beginMarker =
    "<!-- PROFESSIONAL-ALGORITHM-CATALOG-BEGIN -->"

$endMarker =
    "<!-- PROFESSIONAL-ALGORITHM-CATALOG-END -->"

$beginIndex =
    $normalized.IndexOf(
        $beginMarker,
        [System.StringComparison]::Ordinal)

$endIndex =
    $normalized.IndexOf(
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
    $normalized.IndexOf(
        $endMarker,
        $endIndex + $endMarker.Length,
        [System.StringComparison]::Ordinal) -ge 0) {

    throw "Professional README parity: algorithm-catalog markers are not unique." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$catalogRegion =
    $normalized.Substring(
        $beginIndex,
        ($endIndex + $endMarker.Length) -
        $beginIndex)

$cardMatches =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        [regex]::Matches(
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
    $token =
        'data-stable-id="' +
        [string]$algorithm.id +
        '"'

    $matches =
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            [regex]::Matches(
                $catalogRegion,
                [regex]::Escape(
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
    0

foreach ($family in $families) { # Process the current scientific family before advancing the input collection.
    $familyAlgorithms =
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            $algorithms |
            Where-Object { # Keep only the entries matching the following predicate.
                [string]$_.category -eq
                [string]$family.id
            }
        ) # Finish collecting the inputs for the next operation.

    $count = # Keep the count for the later report or validation condition.
        @($familyAlgorithms).Length

    $heading =
        "### " +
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
        [int](
            [Math]::Ceiling(
                $count /
                2.0))

    $expectedRows += # Collect the expected rows for the next processing step.
        $rows
} # Complete the work for the current scientific family before moving to the next item.

$rowMatches =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        [regex]::Matches(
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

$catalogCellMatches =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        [regex]::Matches(
            $catalogRegion,
            '<td width="50%" valign="top"')
    ) # Finish collecting the inputs for the next operation.

if (@($catalogCellMatches).Length -ne
    (2 * $expectedRows)) {

    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "Professional README parity: expected {0} 50%-width catalog cells, found {1}." -f
        (2 * $expectedRows),
        @($catalogCellMatches).Length)
} # Continue only if this validation guard passes.

$taxonomyStart =
    $normalized.IndexOf(
        "## Complete scientific taxonomy",
        [System.StringComparison]::Ordinal)

$taxonomyEnd =
    $normalized.IndexOf(
        "## Why MetaheuristicsPlatform?",
        [System.StringComparison]::Ordinal)

if ($taxonomyStart -lt 0 -or
    $taxonomyEnd -le $taxonomyStart) {

    throw "Professional README parity: taxonomy region cannot be resolved." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$taxonomyRegion =
    $normalized.Substring(
        $taxonomyStart,
        $taxonomyEnd -
        $taxonomyStart)

foreach ($family in $families) { # Process the current scientific family before advancing the input collection.
    $familyName =
        [string]$family.name

    if ($taxonomyRegion.IndexOf(
            $familyName,
            [System.StringComparison]::Ordinal) -lt 0) {

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "Professional README parity: taxonomy does not expose family '{0}'." -f
            $familyName)
    } # Continue only if this validation guard passes.
} # Complete the work for the current scientific family before moving to the next item.

$requiredComponentUrls =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/cma-es-components.html",
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/advanced-ant-colony-optimization.html",
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/memetic-algorithm-components.html",
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/pso-communication-topologies.html",
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/simulated-annealing-cooling-schedules.html",
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/tabu-search-memory-control-strategies.html",
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/advanced-variable-neighborhood-search-variants.html",
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/path-relinking-strategies.html",
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/threshold-accepting-schedules.html",
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/acceptance-based-trajectory-methods.html",
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/advanced-iterated-greedy-strategies.html",
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/advanced-scatter-search-strategies.html",
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/advanced-genetic-algorithm-operators.html",
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/large-neighborhood-search-components.html",
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/adaptive-large-neighborhood-search-components.html",
        "https://lemoine-or.github.io/MetaheuristicsPlatform/components/advanced-adaptive-large-neighborhood-search-components.html"
    ) # Finish collecting the inputs for the next operation.

if (@($requiredComponentUrls).Length -ne 16) { # Check the stated validation precondition.
    throw "Professional README parity: internal component URL contract must contain exactly 16 entries." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$componentBegin =
    $normalized.IndexOf(
        "<!-- SCIENTIFIC-COMPONENT-CATALOG-BEGIN -->",
        [System.StringComparison]::Ordinal)

$componentEnd =
    $normalized.IndexOf(
        "<!-- SCIENTIFIC-COMPONENT-CATALOG-END -->",
        [System.StringComparison]::Ordinal)

if ($componentBegin -lt 0 -or
    $componentEnd -le $componentBegin) {

    throw "Professional README parity: scientific component-catalog markers are missing or out of order." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$componentRegion =
    $normalized.Substring(
        $componentBegin,
        ($componentEnd +
            "<!-- SCIENTIFIC-COMPONENT-CATALOG-END -->".Length) -
        $componentBegin)

$componentCells =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        [regex]::Matches(
            $componentRegion,
            '<td width="50%" valign="top" data-component-url="')
    ) # Finish collecting the inputs for the next operation.

if (@($componentCells).Length -ne 16) { # Check the stated validation precondition.
    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "Professional README parity: expected 16 uniform scientific-component cells; found {0}." -f
        @($componentCells).Length)
} # Continue only if this validation guard passes.

$componentRows = # Collect the component rows for the next processing step.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        [regex]::Matches(
            $componentRegion,
            '(?m)^<tr>$')
    ) # Finish collecting the inputs for the next operation.

if (@($componentRows).Length -ne 8) { # Check the stated validation precondition.
    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "Professional README parity: expected 8 two-column scientific-component rows; found {0}." -f
        @($componentRows).Length)
} # Continue only if this validation guard passes.

foreach ($componentUrl in $requiredComponentUrls) { # Handle each entry in the supplied collection before moving to the next one.
    $urlMatches =
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            [regex]::Matches(
                $componentRegion,
                [regex]::Escape(
                    $componentUrl))
        ) # Finish collecting the inputs for the next operation.

    if (@($urlMatches).Length -ne 2) { # Check the stated validation precondition.
        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "Professional README parity: component URL '{0}' must appear exactly twice in its component card (data attribute + href); found {1}." -f
            $componentUrl,
            @($urlMatches).Length)
    } # Continue only if this validation guard passes.
} # Finish the per-entry work before advancing the enumeration.

$historicalReadmeRequirements =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        Get-HistoricalReadmeRequirements `
            -RepositoryRoot $Root
    ) # Finish collecting the inputs for the next operation.

if (@($historicalReadmeRequirements).Length -eq 0) { # Check the stated validation precondition.
    throw "Professional README parity: no historical README requirements were extracted by AST." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$knownThresholdRequirements =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        "threshold-accepting-dueck-scheuer-1990",
        "components/threshold-accepting-schedules.html"
    ) # Finish collecting the inputs for the next operation.

foreach ($knownThresholdRequirement in $knownThresholdRequirements) { # Handle each entry in the supplied collection before moving to the next one.
    $knownThresholdMatches =
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            $historicalReadmeRequirements |
            Where-Object { # Keep only the entries matching the following predicate.
                [string]::Equals(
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

$missingHistoricalRequirements = @()

foreach ($requirement in $historicalReadmeRequirements) { # Handle each entry in the supplied collection before moving to the next one.
    if ($normalized.IndexOf(
            [string]$requirement,
            [System.StringComparison]::Ordinal) -lt 0) {

        $missingHistoricalRequirements +=
            [string]$requirement
    } # Return to the common path after the condition-dependent work.
} # Finish the per-entry work before advancing the enumeration.

if (@($missingHistoricalRequirements).Length -ne 0) { # Check the stated validation precondition.
    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "Professional README parity: {0} historical README validator requirement(s) are missing: {1}" -f
        @($missingHistoricalRequirements).Length,
        (@($missingHistoricalRequirements) -join " | "))
} # Continue only if this validation guard passes.

if ($normalized.IndexOf(
        "## v1.0 stability contract",
        [System.StringComparison]::Ordinal) -lt 0) {

    throw "Professional README parity: direct v1 freeze README stability contract is missing." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

Write-Host ( # Emit the operation status to the runner log.
    "HISTORICAL README CONTRACT GREEN: {0} unique README requirement token(s) extracted from CommandAst/HashtableAst in docs/Test-*.ps1; all are preserved, including both Threshold Accepting sentinels and 16 scientific component catalogs." -f
    @($historicalReadmeRequirements).Length) -ForegroundColor Green

$historicalQualityPath = # Resolve the historical quality path for the file operation that follows.
    Join-Path <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> `
        $Root `
        "docs\Test-ReadmeQuality.ps1"

& $historicalQualityPath `
    -Root $Root

Write-Host ( # Emit the operation status to the runner log.
    "HISTORICAL README QUALITY CONTRACT GREEN: exact Test-ReadmeQuality.ps1 passed before Build-Validated.") -ForegroundColor Green

$historicalValidatorCandidates =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        Get-ChildItem <# Collect the matching file-system entries before applying downstream filters. #> <# Collect the matching file-system entries before applying downstream filters. #> `
            -LiteralPath ( # Use this path literally so metacharacters do not change the selected input.
                Join-Path <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> `
                    $Root `
                    "docs"
            ) `
            -Filter "Test-*.ps1" <# Limit the enumerated inputs to files matching this filter. #> <# Limit the enumerated inputs to files matching this filter. #> <# Limit the enumerated inputs to files matching this filter. #> `
            -File | # Consider only regular files in this enumeration.
        Sort-Object FullName # Make the result order deterministic for display or downstream comparison.
    ) # Finish collecting the inputs for the next operation.

$historicalReadmeValidators = @()

foreach ($historicalValidator in $historicalValidatorCandidates) { # Handle each entry in the supplied collection before moving to the next one.
    if ([string]::Equals(
            [string]$historicalValidator.Name,
            "Test-ProfessionalReadme.ps1",
            [System.StringComparison]::OrdinalIgnoreCase) -or
        [string]::Equals(
            [string]$historicalValidator.Name,
            "Test-ReadmeQuality.ps1",
            [System.StringComparison]::OrdinalIgnoreCase)) {

        continue
    } # Return to the common path after the condition-dependent work.

    $validatorTokens = $null
    $validatorParseErrors = $null

    $validatorAst =
        [System.Management.Automation.Language.Parser]::ParseFile(
            [string]$historicalValidator.FullName,
            [ref]$validatorTokens,
            [ref]$validatorParseErrors)

    if (@($validatorParseErrors).Length -ne 0) { # Check the stated validation precondition.
        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "Professional README historical-validator preflight: '{0}' does not parse." -f
            [string]$historicalValidator.Name)
    } # Continue only if this validation guard passes.

    $readmeLiteralNodes =
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            $validatorAst.FindAll(
                {
                    param($node)

                    if ($node -is
                        [System.Management.Automation.Language.StringConstantExpressionAst]) {

                        return [string]::Equals( # Return the stated value or end the helper on this control path.
                            [string]$node.Value,
                            "README.md",
                            [System.StringComparison]::OrdinalIgnoreCase)
                    } # Return to the common path after the condition-dependent work.

                    if ($node -is
                        [System.Management.Automation.Language.ExpandableStringExpressionAst]) {

                        return [string]::Equals( # Return the stated value or end the helper on this control path.
                            [string]$node.Value,
                            "README.md",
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
            $validatorAst.ParamBlock.Parameters |
            ForEach-Object { # Apply the following mapping to each pipeline input.
                [string]$_.Name.VariablePath.UserPath
            }
        ) # Finish collecting the inputs for the next operation.

    $rootParameters =
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            $parameterNames |
            Where-Object { # Keep only the entries matching the following predicate.
                [string]::Equals(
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

    $historicalReadmeValidators +=
        $historicalValidator
} # Finish the per-entry work before advancing the enumeration.

if (@($historicalReadmeValidators).Length -eq 0) { # Check the stated validation precondition.
    throw "Professional README historical-validator preflight: no README-owning historical validators were discovered." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

foreach ($historicalValidator in $historicalReadmeValidators) { # Handle each entry in the supplied collection before moving to the next one.
    & $historicalValidator.FullName `
        -Root $Root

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
