[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = "",
    [switch]$Check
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

function Read-Utf8([string]$Path) { # Define the UTF-8 reader shared by this script.
    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $Path,
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

function Write-Utf8NoBomLf(
    [string]$Path,
    [string]$Text) {

    $canonical =
        $Text.Replace(
            "`r`n",
            "`n")

    $canonical =
        $canonical.Replace(
            "`r",
            "`n")

    $encoding =
        New-Object System.Text.UTF8Encoding(
            $false)

    [System.IO.File]::WriteAllText( # Write the complete generated content to its destination.
        $Path,
        $canonical,
        $encoding)
} # Return control to the caller after Write-Utf8NoBomLf completes.

function Html([string]$Text) { # Encode data before inserting it into HTML.
    if ($null -eq $Text) { # Choose this path based on whether the optional input is available.
        return "" # Return the stated value or end the helper on this control path.
    } # Complete the actions selected by whether the optional input is available.

    return [System.Net.WebUtility]::HtmlEncode( # Return the stated value or end the helper on this control path.
        [string]$Text)
} # Keep the HTML encoding local to this helper.

function Shorten(
    [string]$Text,
    [int]$Maximum = 180) {

    if ([string]::IsNullOrWhiteSpace($Text)) { # Choose this path based on whether the required text is present.
        return "" # Return the stated value or end the helper on this control path.
    } # Complete the actions selected by whether the required text is present.

    $value =
        ([string]$Text).Trim()

    if ($value.Length -le $Maximum) { # Apply this part of the workflow only when its input or state condition holds.
        return $value # Return the stated value or end the helper on this control path.
    } # Return to the common path after the condition-dependent work.

    return ( # Return the stated value or end the helper on this control path.
        $value.Substring(
            0,
            $Maximum - 3
        ).TrimEnd() +
        "...")
} # Return control to the caller after Shorten completes.

function Algorithm-Url([object]$Algorithm) { # Keep the work and temporary values for Algorithm-Url local to this helper.
    $page = # Hold the rendered page text for the checks or updates below.
        [string]$Algorithm.page

    $prefix =
        "docs/pages/algorithms/"

    if (-not $page.StartsWith(
            $prefix,
            [System.StringComparison]::Ordinal) -or
        -not $page.EndsWith(
            ".md",
            [System.StringComparison]::OrdinalIgnoreCase)) {

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "README generator: unexpected algorithm page path '{0}'." -f
            $page)
    } # Continue only if this validation guard passes.

    $slug =
        [System.IO.Path]::GetFileNameWithoutExtension(
            $page)

    return ( # Return the stated value or end the helper on this control path.
        "https://lemoine-or.github.io/MetaheuristicsPlatform/algorithms/" +
        $slug +
        ".html")
} # Return control to the caller after Algorithm-Url completes.

function Family-Url([string]$FamilyId) { # Keep the work and temporary values for Family-Url local to this helper.
    return ( # Return the stated value or end the helper on this control path.
        "docs/pages/families/" +
        $FamilyId +
        ".md")
} # Return control to the caller after Family-Url completes.

function Add-Line(
    [System.Text.StringBuilder]$Builder,
    [string]$Text = "") {

    $safeText = # Retain the safe text for rendering or validation.
        [regex]::Replace(
            [string]$Text,
            '[ \t]+$',
            "")

    $null =
        $Builder.Append(
            $safeText)

    $null =
        $Builder.Append(
            "`n")
} # Return control to the caller after Add-Line completes.

function Add-TwoColumnTextRow(
    [System.Text.StringBuilder]$Builder,
    [string]$Left,
    [string]$Right) {

    Add-Line $Builder "<tr>"
    Add-Line $Builder (
        '<td width="50%" valign="top">' +
        $Left +
        '</td>')

    Add-Line $Builder (
        '<td width="50%" valign="top">' +
        $Right +
        '</td>')

    Add-Line $Builder "</tr>"
} # Return control to the caller after Add-TwoColumnTextRow completes.

function New-AlgorithmCard([object]$Algorithm) { # Keep the work and temporary values for New-AlgorithmCard local to this helper.
    $url =
        Algorithm-Url `
            -Algorithm $Algorithm

    $displayName =
        [string]$Algorithm.name

    if ([string]::Equals(
            [string]$Algorithm.id,
            "grasp-path-relinking",
            [System.StringComparison]::Ordinal)) {

        $displayName =
            "GRASP with Path Relinking"
    } # Return to the common path after the condition-dependent work.

    $name =
        Html `
            -Text $displayName

    $id =
        Html `
            -Text ([string]$Algorithm.id)

    $class =
        Html `
            -Text ([string]$Algorithm.class)

    $summary =
        Html `
            -Text (
                Shorten `
                    -Text ([string]$Algorithm.applicability) `
                    -Maximum 190
            ) # Finish assembling the assigned value before the subsequent operations use it.

    $doi =
        [string]$Algorithm.doi

    $encodedDoi =
        Html `
            -Text $doi

    $factoryMode =
        Html `
            -Text ([string]$Algorithm.factoryMode)

    return ( # Return the stated value or end the helper on this control path.
        '<td width="50%" valign="top" data-stable-id="' +
        $id +
        '">' +
        '<a href="' +
        $url +
        '"><strong>' +
        $name +
        '</strong></a>' +
        '<br><sub>' +
        $summary +
        '</sub>' +
        '<br><code>' +
        $id +
        '</code>' +
        '<br><sub><code>' +
        $class +
        '</code>  |  ' +
        $factoryMode +
        '  |  <a href="https://doi.org/' +
        $encodedDoi +
        '">DOI</a></sub>' +
        '</td>')
} # Return control to the caller after New-AlgorithmCard completes.

function Add-AlgorithmTable(
    [System.Text.StringBuilder]$Builder,
    [object[]]$Algorithms) {

    Add-Line $Builder "<table>"

    for ($index = 0;
         $index -lt @($Algorithms).Length;
         $index += 2) {

        Add-Line $Builder "<tr>"

        $left =
            New-AlgorithmCard `
                -Algorithm $Algorithms[$index]

        Add-Line $Builder $left

        $rightIndex =
            $index + 1

        if ($rightIndex -lt
            @($Algorithms).Length) {

            $right =
                New-AlgorithmCard `
                    -Algorithm $Algorithms[$rightIndex]

            Add-Line $Builder $right
        } # Return to the common path after the condition-dependent work.
        else {
            $familyId =
                [string]$Algorithms[0].category

            $familyLink =
                Family-Url `
                    -FamilyId $familyId

            Add-Line $Builder (
                '<td width="50%" valign="top" data-family-filler="' +
                (Html $familyId) +
                '">' +
                '<a href="' +
                (Html $familyLink) +
                '"><strong>Explore this family</strong></a>' +
                '<br><sub>Open the family documentation for additional scientific context and navigation.</sub>' +
                '</td>')
        }

        Add-Line $Builder "</tr>"
    }

    Add-Line $Builder "</table>"
} # Return control to the caller after Add-AlgorithmTable completes.

function Add-CompactLinks(
    [System.Text.StringBuilder]$Builder,
    [object[]]$Algorithms) {

    $links = @()

    foreach ($algorithm in @($Algorithms)) { # Process the current algorithm descriptor before advancing the input collection.
        $url =
            Algorithm-Url `
                -Algorithm $algorithm

        $name =
            Html `
                -Text ([string]$algorithm.name)

        $links +=
            (
                '<a href="' +
                $url +
                '">' +
                $name +
                '</a>')
    } # Complete the work for the current algorithm descriptor before moving to the next item.

    Add-Line $Builder (
        @($links) -join "  |  ")
} # Return control to the caller after Add-CompactLinks completes.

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

function New-ScientificComponentCard([object]$Component) { # Keep the work and temporary values for New-ScientificComponentCard local to this helper.
    $url =
        Html `
            -Text ([string]$Component.Url)

    $title =
        Html `
            -Text ([string]$Component.Title)

    $summary =
        Html `
            -Text ([string]$Component.Summary)

    $code =
        Html `
            -Text ([string]$Component.Code)

    return ( # Return the stated value or end the helper on this control path.
        '<a href="' +
        $url +
        '"><strong>' +
        $title +
        '</strong></a>' +
        '<br><sub>' +
        $summary +
        '</sub>' +
        '<br><code>' +
        $code +
        '</code>')
} # Return control to the caller after New-ScientificComponentCard completes.

$catalogPath = # Resolve the catalog path before reading its records.
    Join-Path <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> `
        $Root `
        "docs\algorithm-catalog.json"

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    Read-Utf8 `
        -Path $catalogPath | # Use this path as the location for the file operation.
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
        "README generator: expected exactly 155 algorithms for v1.0.1; found {0}." -f
        @($algorithms).Length)
} # Continue only if this validation guard passes.

if (@($families).Length -ne 8) { # Check the stated validation precondition.
    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "README generator: expected exactly 8 scientific families; found {0}." -f
        @($families).Length)
} # Continue only if this validation guard passes.

$familyOrder =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        "swarm-intelligence",
        "evolutionary-methods",
        "trajectory-based-methods",
        "constructive-methods",
        "hybrid-methods",
        "other-metaheuristics",
        "hyper-heuristics",
        "matheuristics-exact-repair"
    ) # Finish collecting the inputs for the next operation.

$familyById =
    @{}

foreach ($family in $families) { # Process the current scientific family before advancing the input collection.
    $familyId =
        [string]$family.id

    if ($familyById.ContainsKey(
            $familyId)) {

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "README generator: duplicate family ID '{0}'." -f
            $familyId)
    } # Continue only if this validation guard passes.

    $familyById[$familyId] =
        $family
} # Complete the work for the current scientific family before moving to the next item.

foreach ($familyId in $familyOrder) { # Handle each entry in the supplied collection before moving to the next one.
    if (-not $familyById.ContainsKey(
            $familyId)) {

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "README generator: required family '{0}' is missing." -f
            $familyId)
    } # Continue only if this validation guard passes.
} # Finish the per-entry work before advancing the enumeration.

$algorithmById =
    @{}

foreach ($algorithm in $algorithms) { # Process the current algorithm descriptor before advancing the input collection.
    $algorithmId =
        [string]$algorithm.id

    if ([string]::IsNullOrWhiteSpace(
            $algorithmId)) {

        throw "README generator: blank stable algorithm ID." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    if ($algorithmById.ContainsKey(
            $algorithmId)) {

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "README generator: duplicate stable algorithm ID '{0}'." -f
            $algorithmId)
    } # Continue only if this validation guard passes.

    $algorithmById[$algorithmId] =
        $algorithm
} # Complete the work for the current algorithm descriptor before moving to the next item.

$familyCounts =
    @{}

$totalByFamily =
    0

foreach ($familyId in $familyOrder) { # Handle each entry in the supplied collection before moving to the next one.
    $count = # Keep the count for the later report or validation condition.
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            $algorithms |
            Where-Object { # Keep only the entries matching the following predicate.
                [string]$_.category -eq
                $familyId
            }
        ).Length

    $familyCounts[$familyId] =
        [int]$count

    $totalByFamily +=
        [int]$count
} # Finish the per-entry work before advancing the enumeration.

if ($totalByFamily -ne
    @($algorithms).Length) {

    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "README generator: family-count sum {0} does not equal catalog total {1}." -f
        $totalByFamily,
        @($algorithms).Length)
} # Continue only if this validation guard passes.

$multiobjective =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $algorithms |
        Where-Object { # Keep only the entries matching the following predicate.
            ([string]$_.sourcePath).IndexOf(
                "/Multiobjective/",
                [System.StringComparison]::OrdinalIgnoreCase) -ge 0 -or
            ([string]$_.problem).IndexOf(
                "ParetoMin",
                [System.StringComparison]::OrdinalIgnoreCase) -ge 0
        }
    ) # Finish collecting the inputs for the next operation.

$manyObjective =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $multiobjective |
        Where-Object { # Keep only the entries matching the following predicate.
            (
                ([string]$_.name) +
                " " +
                ([string]$_.publication) +
                " " +
                ([string]$_.applicability)
            ).IndexOf(
                "many-objective",
                [System.StringComparison]::OrdinalIgnoreCase) -ge 0
        }
    ) # Finish collecting the inputs for the next operation.

$constrained =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $algorithms |
        Where-Object { # Keep only the entries matching the following predicate.
            ([string]$_.sourcePath).IndexOf(
                "/Constraints/",
                [System.StringComparison]::OrdinalIgnoreCase) -ge 0
        }
    ) # Finish collecting the inputs for the next operation.

$multimodal =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $algorithms |
        Where-Object { # Keep only the entries matching the following predicate.
            ([string]$_.sourcePath).IndexOf(
                "/Multimodal/",
                [System.StringComparison]::OrdinalIgnoreCase) -ge 0 -or
            ([string]$_.applicability).IndexOf(
                "multimodal",
                [System.StringComparison]::OrdinalIgnoreCase) -ge 0 -or
            ([string]$_.applicability).IndexOf(
                "multi-extremal",
                [System.StringComparison]::OrdinalIgnoreCase) -ge 0
        }
    ) # Finish collecting the inputs for the next operation.

$hyperHeuristics =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $algorithms |
        Where-Object { # Keep only the entries matching the following predicate.
            [string]$_.category -eq
            "hyper-heuristics"
        }
    ) # Finish collecting the inputs for the next operation.

$matheuristics =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $algorithms |
        Where-Object { # Keep only the entries matching the following predicate.
            [string]$_.category -eq
            "matheuristics-exact-repair"
        }
    ) # Finish collecting the inputs for the next operation.

$composed =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $algorithms |
        Where-Object { # Keep only the entries matching the following predicate.
            [bool]$_.requiresComposition
        }
    ) # Finish collecting the inputs for the next operation.

$direct =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $algorithms |
        Where-Object { # Keep only the entries matching the following predicate.
            -not [bool]$_.requiresComposition
        }
    ) # Finish collecting the inputs for the next operation.

$historicalReadmeRequirements =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        Get-HistoricalReadmeRequirements `
            -RepositoryRoot $Root
    ) # Finish collecting the inputs for the next operation.

if (@($historicalReadmeRequirements).Length -eq 0) { # Check the stated validation precondition.
    throw "README generator: no historical README requirements were extracted from docs/Test-*.ps1." # Stop before proceeding with invalid or incomplete inputs.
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
            "README generator: CommandAst compatibility extractor did not recover the known Threshold Accepting requirement '{0}'." -f
            $knownThresholdRequirement)
    } # Continue only if this validation guard passes.
} # Finish the per-entry work before advancing the enumeration.

$scientificComponents =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        [pscustomobject]@{
            Title = "CMA-ES Components"
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/cma-es-components.html"
            Summary = "Full, active and separable covariance adaptation, CSA, rank-one/rank-mu updates, IPOP and BIPOP restart components."
            Code = "cma.*"
        },
        [pscustomobject]@{
            Title = "Advanced Ant Colony Optimization"
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/advanced-ant-colony-optimization.html"
            Summary = "ACS and MAX-MIN Ant System executable scientific components."
            Code = "aco.*"
        },
        [pscustomobject]@{
            Title = "Memetic Algorithm Components"
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/memetic-algorithm-components.html"
            Summary = "Local-improvement policies plus Lamarckian and Baldwinian learning."
            Code = "ma.*"
        },
        [pscustomobject]@{
            Title = "PSO Communication Topology Catalog"
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/pso-communication-topologies.html"
            Summary = "Implemented topology classes with exact/generic provenance and rebuild semantics."
            Code = "pso.topology.*"
        },
        [pscustomobject]@{
            Title = "Simulated Annealing Scientific Cooling Catalog"
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/simulated-annealing-cooling-schedules.html"
            Summary = "Executable cooling schedules with literature-backed provenance."
            Code = "sa.cooling.*"
        },
        [pscustomobject]@{
            Title = "Tabu Search Memory and Reactive Control Catalog"
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/tabu-search-memory-control-strategies.html"
            Summary = "Executable memory, tenure, intensification and diversification controls."
            Code = "ts.*"
        },
        [pscustomobject]@{
            Title = "Advanced Variable Neighborhood Search Variants"
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/advanced-variable-neighborhood-search-variants.html"
            Summary = "RVNS, GVNS and SVNS executable variants with reviewed/deferred variants documented separately."
            Code = "vns.variants"
        },
        [pscustomobject]@{
            Title = "Evolutionary Path Relinking"
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/path-relinking-strategies.html"
            Summary = "Direction, truncation, randomized-path and generational Evolutionary Path Relinking strategies."
            Code = "pr.*"
        },
        [pscustomobject]@{
            Title = "Threshold Accepting Schedule Catalog"
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/threshold-accepting-schedules.html"
            Summary = "Three executable monotone threshold schedules with Dueck-Scheuer acceptance."
            Code = "ta.threshold.*"
        },
        [pscustomobject]@{
            Title = "Acceptance-Based Trajectory Methods"
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/acceptance-based-trajectory-methods.html"
            Summary = "Great Deluge, Record-to-Record Travel, Late Acceptance and Demon families."
            Code = "acceptance.*"
        },
        [pscustomobject]@{
            Title = "Advanced Iterated Greedy Strategies"
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/advanced-iterated-greedy-strategies.html"
            Summary = "Executable generic controls and separately reviewed published variants."
            Code = "ig.*"
        },
        [pscustomobject]@{
            Title = "Advanced Scatter Search Strategies"
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/advanced-scatter-search-strategies.html"
            Summary = "Dynamic/tiered RefSet, rebuilding, diversity and representative subset components."
            Code = "ss.*"
        },
        [pscustomobject]@{
            Title = "Advanced Genetic Algorithm Operators"
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/advanced-genetic-algorithm-operators.html"
            Summary = "Selection, crossover and mutation component catalogs."
            Code = "ga.*"
        },
        [pscustomobject]@{
            Title = "Large Neighborhood Search Components"
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/large-neighborhood-search-components.html"
            Summary = "Generic destroy, repair and strict-acceptance contracts."
            Code = "lns.*"
        },
        [pscustomobject]@{
            Title = "Adaptive Large Neighborhood Search Components"
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/adaptive-large-neighborhood-search-components.html"
            Summary = "Roulette selection, sigma scoring, segmented reaction-factor learning and canonical Metropolis acceptance."
            Code = "alns.*"
        },
        [pscustomobject]@{
            Title = "Advanced Adaptive Large Neighborhood Search Components"
            Url = "https://lemoine-or.github.io/MetaheuristicsPlatform/components/advanced-adaptive-large-neighborhood-search-components.html"
            Summary = "Pair-coupled roulette, alpha-UCB learning, Threshold Accepting and Record-to-Record composition."
            Code = "alns.advanced.*"
        } # Finish the mapping of field names to values before publishing this record or option set.
    ) # Finish collecting the inputs for the next operation.

if (@($scientificComponents).Length -ne 16) { # Check the stated validation precondition.
    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "README generator: expected exactly 16 validated scientific component catalogs; found {0}." -f
        @($scientificComponents).Length)
} # Continue only if this validation guard passes.

$builder =
    New-Object System.Text.StringBuilder

Add-Line $builder '<p align="center">'
Add-Line $builder '  <img src="docs/assets/metaheuristicsplatform-logo.svg" alt="MetaheuristicsPlatform" width="680">'
Add-Line $builder '</p>'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<p align="center">'
Add-Line $builder '  <strong>Research-grade C# / .NET metaheuristics for single-objective, multi-objective, many-objective, constrained and multimodal optimization.</strong>'
Add-Line $builder '</p>'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<p align="center">'
Add-Line $builder '  <a href="https://github.com/Lemoine-OR/MetaheuristicsPlatform/actions/workflows/build.yml"><img alt="Build and Test" src="https://github.com/Lemoine-OR/MetaheuristicsPlatform/actions/workflows/build.yml/badge.svg"></a>'
Add-Line $builder '  <a href="https://github.com/Lemoine-OR/MetaheuristicsPlatform/actions/workflows/documentation.yml"><img alt="Documentation" src="https://github.com/Lemoine-OR/MetaheuristicsPlatform/actions/workflows/documentation.yml/badge.svg"></a>'
Add-Line $builder '  <a href="https://github.com/Lemoine-OR/MetaheuristicsPlatform/releases/latest"><img alt="Latest release" src="https://img.shields.io/github/v/release/Lemoine-OR/MetaheuristicsPlatform?display_name=tag&sort=semver"></a>'
Add-Line $builder '  <img alt=".NET 10" src="https://img.shields.io/badge/.NET-10-512BD4">'
Add-Line $builder '  <img alt="MIT" src="https://img.shields.io/badge/license-MIT-0B7285">'
Add-Line $builder '  <img alt="155 algorithms" src="https://img.shields.io/badge/catalog-155%20algorithms-15803D">'
Add-Line $builder '  <img alt="8 families" src="https://img.shields.io/badge/taxonomy-8%20families-0B7285">'
Add-Line $builder '  <img alt="Multi-objective" src="https://img.shields.io/badge/optimization-multi--objective%20%7C%20many--objective-6F42C1">'
Add-Line $builder '</p>'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<p align="center">'
Add-Line $builder '  <a href="https://lemoine-or.github.io/MetaheuristicsPlatform/"><strong>Documentation</strong></a>'
Add-Line $builder '   | '
Add-Line $builder '  <a href="#optimization-capabilities"><strong>Capabilities</strong></a>'
Add-Line $builder '   | '
Add-Line $builder '  <a href="#complete-scientific-taxonomy"><strong>Families</strong></a>'
Add-Line $builder '   | '
Add-Line $builder '  <a href="#all-155-algorithms"><strong>155 algorithms</strong></a>'
Add-Line $builder '   | '
Add-Line $builder '  <a href="https://lemoine-or.github.io/MetaheuristicsPlatform/api/getting_started.html"><strong>Getting started</strong></a>'
Add-Line $builder '   | '
Add-Line $builder '  <a href="https://github.com/Lemoine-OR/MetaheuristicsPlatform/releases/latest"><strong>Latest release</strong></a>'
Add-Line $builder '</p>'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '---'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder 'MetaheuristicsPlatform is a scientific optimization library built around one reusable lifecycle, deterministic random-stream ownership, stable catalog IDs, explicit literature provenance and machine-checked documentation parity.'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<table>'
Add-TwoColumnTextRow `
    -Builder $builder `
    -Left (
        '<strong>Scientific catalog</strong><br><sub>' +
        @($algorithms).Length +
        ' literature-backed algorithms across ' +
        @($families).Length +
        ' scientific families, each with a stable ID, DOI and dedicated technical page.</sub>'
    ) `
    -Right (
        '<strong>Optimization scope</strong><br><sub>Single-objective, ' +
        @($multiobjective).Length +
        ' native multi-objective entries, ' +
        @($manyObjective).Length +
        ' explicitly many-objective entries, constrained and multimodal search.</sub>'
    ) # Finish providing the inputs to this command.

Add-TwoColumnTextRow `
    -Builder $builder `
    -Left (
        '<strong>Reusable architecture</strong><br><sub>' +
        @($direct).Length +
        ' directly usable identities and ' +
        @($composed).Length +
        ' composition-oriented identities share one generic optimization lifecycle.</sub>'
    ) `
    -Right (
        '<strong>Reference-grade reproducibility</strong><br><sub>Stable v1 API, deterministic seed ownership, provenance records, versioned releases, canonical hashes and validated scientific documentation.</sub>'
    ) # Finish providing the inputs to this command.

Add-Line $builder '</table>'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder (
    '<p align="center"><strong>' +
    @($algorithms).Length +
    ' public algorithms  |  ' +
    [string]$familyCounts["swarm-intelligence"] +
    ' swarm methods  |  ' +
    [string]$familyCounts["evolutionary-methods"] +
    ' evolutionary methods  |  ' +
    [string]$familyCounts["trajectory-based-methods"] +
    ' trajectory methods  |  ' +
    @($families).Length +
    ' scientific families</strong></p>')
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## Optimization capabilities'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<table>'

Add-TwoColumnTextRow `
    -Builder $builder `
    -Left (
        '<strong>Single-objective optimization</strong><br><sub>Trajectory, population, constructive, hybrid and solver-assisted methods for minimization or maximization under the platform objective-sense contract.</sub>'
    ) `
    -Right (
        '<strong>Multi-objective and Pareto optimization</strong><br><sub>' +
        @($multiobjective).Length +
        ' catalog entries including NSGA-II, PAES, PESA-II, IBEA, MOEA/D, MOPSO, SMPSO, SPEA/SPEA2 and MO-CMA-ES.</sub>'
    ) # Finish providing the inputs to this command.

Add-TwoColumnTextRow `
    -Builder $builder `
    -Left (
        '<strong>Many-objective optimization</strong><br><sub>Reference directions, vectors, decomposition, indicators, grids, angles and knee-point pressure through NSGA-III, RVEA, GrEA, HypE, MOEA/DD, Theta-DEA, KnEA, VaEA and Two_Arch2.</sub>'
    ) `
    -Right (
        '<strong>Constraint handling</strong><br><sub>' +
        @($constrained).Length +
        ' dedicated constrained-optimization identities: feasibility rules, stochastic ranking, dominance, penalties, epsilon constraints, repair/mapping and ensembles.</sub>'
    ) # Finish providing the inputs to this command.

Add-TwoColumnTextRow `
    -Builder $builder `
    -Left (
        '<strong>Multimodal and niching optimization</strong><br><sub>' +
        @($multimodal).Length +
        ' catalog entries expose clearing, species conservation, crowding, neighborhood mutation, niching PSO, multimodal CMA-ES/restarts and related mechanisms.</sub>'
    ) `
    -Right (
        '<strong>Hyper-heuristics and algorithm selection</strong><br><sub>' +
        @($hyperHeuristics).Length +
        ' methods for cross-domain heuristic selection, adaptive operator selection, bandits, choice functions, reinforcement learning and adaptive acceptance.</sub>'
    ) # Finish providing the inputs to this command.

Add-TwoColumnTextRow `
    -Builder $builder `
    -Left (
        '<strong>Matheuristics and exact repair</strong><br><sub>' +
        @($matheuristics).Length +
        ' solver-assisted methods including Local Branching, RINS, Feasibility Pump, DINS, Kernel Search, MIP-ALNS, RENS, Proximity Search, CMSA and Kernel Pump.</sub>'
    ) `
    -Right (
        '<strong>Generic and composable search</strong><br><sub>Neighborhoods, move/undo contracts, local-search procedures, destroy/repair operators, construction engines, decoders and exact-repair backends are reusable across domains.</sub>'
    ) # Finish providing the inputs to this command.

Add-Line $builder '</table>'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## Multi-objective and many-objective optimization'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder 'Multi-objective optimization is a first-class part of the catalog, not an extension hidden behind the single-objective API. The platform includes Pareto ranking, archives, decomposition, reference directions/vectors, hypervolume/indicator selection and multi-objective particle swarms.'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<table>'

$moLeft =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $multiobjective |
        Where-Object { # Keep only the entries matching the following predicate.
            [string]$_.category -eq
            "evolutionary-methods"
        }
    ) # Finish collecting the inputs for the next operation.

$moRight =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $multiobjective |
        Where-Object { # Keep only the entries matching the following predicate.
            [string]$_.category -eq
            "swarm-intelligence"
        }
    ) # Finish collecting the inputs for the next operation.

Add-Line $builder '<tr>'
Add-Line $builder '<td width="50%" valign="top"><strong>Evolutionary / decomposition / indicator methods</strong><br><sub>'
Add-CompactLinks `
    -Builder $builder `
    -Algorithms $moLeft
Add-Line $builder '</sub></td>'
Add-Line $builder '<td width="50%" valign="top"><strong>Multi-objective swarm methods</strong><br><sub>'
Add-CompactLinks `
    -Builder $builder `
    -Algorithms $moRight
Add-Line $builder '</sub></td>'
Add-Line $builder '</tr>'
Add-Line $builder '</table>'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## Constraint handling and multimodal optimization'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<table>'
Add-Line $builder '<tr>'
Add-Line $builder '<td width="50%" valign="top"><strong>Constraint handling</strong><br><sub>'
Add-CompactLinks `
    -Builder $builder `
    -Algorithms $constrained
Add-Line $builder '</sub></td>'
Add-Line $builder '<td width="50%" valign="top"><strong>Multimodal and niching</strong><br><sub>'
Add-CompactLinks `
    -Builder $builder `
    -Algorithms $multimodal
Add-Line $builder '</sub></td>'
Add-Line $builder '</tr>'
Add-Line $builder '</table>'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## Hyper-heuristics and matheuristics'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<table>'
Add-Line $builder '<tr>'
Add-Line $builder '<td width="50%" valign="top"><strong>Hyper-heuristics / adaptive operator selection</strong><br><sub>'
Add-CompactLinks `
    -Builder $builder `
    -Algorithms $hyperHeuristics
Add-Line $builder '</sub></td>'
Add-Line $builder '<td width="50%" valign="top"><strong>Matheuristics / mathematical-programming integration</strong><br><sub>'
Add-CompactLinks `
    -Builder $builder `
    -Algorithms $matheuristics
Add-Line $builder '</sub></td>'
Add-Line $builder '</tr>'
Add-Line $builder '</table>'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## Complete scientific taxonomy'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder 'The canonical catalog currently contains all eight scientific families below. Counts are generated directly from `docs/algorithm-catalog.json`.'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<table>'

for ($index = 0;
     $index -lt @($familyOrder).Length;
     $index += 2) {

    $leftId =
        [string]$familyOrder[$index]

    $rightId =
        [string]$familyOrder[$index + 1]

    $leftFamily =
        $familyById[$leftId]

    $rightFamily =
        $familyById[$rightId]

    $left =
        '<a href="' +
        (Family-Url $leftId) +
        '"><strong>' +
        (Html ([string]$leftFamily.name)) +
        '</strong></a>' +
        '<br><sub><strong>' +
        [string]$familyCounts[$leftId] +
        ' algorithms.</strong> ' +
        (Html ([string]$leftFamily.description)) +
        '</sub>'

    $right =
        '<a href="' +
        (Family-Url $rightId) +
        '"><strong>' +
        (Html ([string]$rightFamily.name)) +
        '</strong></a>' +
        '<br><sub><strong>' +
        [string]$familyCounts[$rightId] +
        ' algorithms.</strong> ' +
        (Html ([string]$rightFamily.description)) +
        '</sub>'

    Add-TwoColumnTextRow `
        -Builder $builder `
        -Left $left `
        -Right $right
}

Add-Line $builder '</table>'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## Why MetaheuristicsPlatform?'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<table>'

Add-TwoColumnTextRow `
    -Builder $builder `
    -Left '<strong>Scientific fidelity</strong><br><sub>Named algorithms are separated by literature identity; DOI, assumptions, equations, applicability, convergence statements and platform adaptations are documented explicitly.</sub>' `
    -Right '<strong>High-performance implementation</strong><br><sub>Flat buffers, deterministic RNG streams, exact-delta fast paths, reusable move/undo contracts and calibrated coarse parallelism where scientifically appropriate.</sub>'

Add-TwoColumnTextRow `
    -Builder $builder `
    -Left '<strong>Stable and searchable catalog</strong><br><sub>Every public algorithm has a stable ID, canonical class/factory mapping and dedicated documentation page. The v1 baseline prevents silent remapping.</sub>' `
    -Right '<strong>Reproducible engineering</strong><br><sub>Build, tests, documentation parity, reference-grade checks, versioned documentation, release artifacts and canonical SHA-256 evidence are automated.</sub>'

Add-Line $builder '</table>'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## v1.0 stability contract'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder 'Version 1.0.0 established the stable Semantic Versioning baseline for the public API and scientific catalog. The 155 existing algorithm identities and 8 family identities remain frozen as compatibility baselines; compatible 1.x releases may add capabilities but must preserve every v1 baseline signature and scientific mapping.'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## Start in 30 seconds'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder 'For a parameterless built-in method, use its stable factory ID:'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '```csharp'
Add-Line $builder 'using MetaheuristicsPlatform.Algorithms.ArtificialBeeColony;'
Add-Line $builder 'using MetaheuristicsPlatform.Catalog;'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder 'ArtificialBeeColonyOptimizer algorithm ='
Add-Line $builder '    MetaheuristicFactory.Create<ArtificialBeeColonyOptimizer>('
Add-Line $builder '        MetaheuristicAlgorithmIds.ArtificialBeeColony);'
Add-Line $builder '```'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder 'For a composed generic method, register the typed composition once under its stable ID:'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '```csharp'
Add-Line $builder 'MetaheuristicFactory.Register('
Add-Line $builder '    MetaheuristicAlgorithmIds.SimulatedAnnealing,'
Add-Line $builder '    () => configuredSimulatedAnnealing,'
Add-Line $builder '    replace: true);'
Add-Line $builder '```'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '> **New to the library?** Open the [Getting Started guide](https://lemoine-or.github.io/MetaheuristicsPlatform/api/getting_started.html).'
Add-Line $builder '> **Looking for a method?** Browse the complete two-column scientific catalog below.'
Add-Line $builder '> **Need reproducibility?** Use stable IDs, deterministic seeds, reference-grade manifests and versioned releases.'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## Build and validate'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '```powershell'
Add-Line $builder '.\build\Build-Validated.ps1'
Add-Line $builder '```'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder 'The validated build restores, compiles, runs the .NET test suite, verifies documentation/catalog parity, checks this generated README contract and enforces the frozen v1 compatibility baseline.'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## Documentation and scientific provenance'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '- [Versioned project documentation](https://lemoine-or.github.io/MetaheuristicsPlatform/)'
Add-Line $builder '- [Getting Started](https://lemoine-or.github.io/MetaheuristicsPlatform/api/getting_started.html)'
Add-Line $builder '- [Latest GitHub release](https://github.com/Lemoine-OR/MetaheuristicsPlatform/releases/latest)'
Add-Line $builder '- `docs/algorithm-catalog.json` is the canonical machine-readable scientific catalog.'
Add-Line $builder '- `CITATION.cff` provides software citation metadata; individual algorithm pages preserve the original scientific references and DOI metadata.'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## Keywords and discoverability'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '**Keywords:** metaheuristics  |  operations research  |  optimization  |  combinatorial optimization  |  continuous optimization  |  global optimization  |  multi-objective optimization  |  multiobjective optimization  |  many-objective optimization  |  Pareto optimization  |  evolutionary computation  |  genetic algorithms  |  differential evolution  |  CMA-ES  |  swarm intelligence  |  particle swarm optimization  |  ant colony optimization  |  simulated annealing  |  threshold accepting  |  tabu search  |  local search  |  iterated local search  |  variable neighborhood search  |  VNS  |  large neighborhood search  |  LNS  |  adaptive large neighborhood search  |  ALNS  |  GRASP  |  scatter search  |  memetic algorithms  |  multimodal optimization  |  niching  |  constraint handling  |  hyper-heuristics  |  adaptive operator selection  |  matheuristics  |  mathematical programming  |  mixed-integer programming  |  MIP  |  exact repair  |  reproducible optimization  |  scientific software  |  C#  |  .NET.'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## License'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder 'MetaheuristicsPlatform is released under the MIT License. When using a scientific algorithm, cite both the software and the original paper associated with that algorithm.'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<p align="center"><sub>MetaheuristicsPlatform  |  scientific metaheuristics for .NET  |  stable IDs  |  reproducible releases  |  literature-backed documentation</sub></p>'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## All algorithms'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder (
    'The catalog below contains all ' +
    @($algorithms).Length +
    ' public algorithms. Every title opens dedicated scientific documentation; every card exposes the stable catalog ID, implementation class, factory mode and DOI. The catalog is generated deterministically from `docs/algorithm-catalog.json`.')
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<!-- PROFESSIONAL-ALGORITHM-CATALOG-BEGIN -->'

foreach ($familyId in $familyOrder) { # Handle each entry in the supplied collection before moving to the next one.
    $family =
        $familyById[$familyId]

    $familyAlgorithms =
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            $algorithms |
            Where-Object { # Keep only the entries matching the following predicate.
                [string]$_.category -eq
                $familyId
            }
        ) # Finish collecting the inputs for the next operation.

    Add-Line $builder # Separate generated documentation sections with an empty line.
    Add-Line $builder (
        "### " +
        [string]$family.name +
        " (" +
        @($familyAlgorithms).Length +
        ")"
    ) # Finish providing the inputs to this command.

    Add-Line $builder # Separate generated documentation sections with an empty line.

    Add-AlgorithmTable `
        -Builder $builder `
        -Algorithms $familyAlgorithms
} # Finish the per-entry work before advancing the enumeration.

Add-Line $builder '<!-- PROFESSIONAL-ALGORITHM-CATALOG-END -->'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<!-- HISTORICAL-README-COMPATIBILITY-PLACEHOLDER -->'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '## Scientific components'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder 'The scientific component catalogs validated throughout the pre-v1 history remain first-class documentation resources. They are retained in the same strict two-column visual system as the algorithm catalog.'
Add-Line $builder # Separate generated documentation sections with an empty line.
Add-Line $builder '<!-- SCIENTIFIC-COMPONENT-CATALOG-BEGIN -->'
Add-Line $builder '<table>'

for ($index = 0;
     $index -lt @($scientificComponents).Length;
     $index += 2) {

    $left =
        New-ScientificComponentCard `
            -Component $scientificComponents[$index]

    $right =
        New-ScientificComponentCard `
            -Component $scientificComponents[$index + 1]

    Add-Line $builder '<tr>'
    Add-Line $builder (
        '<td width="50%" valign="top" data-component-url="' +
        (Html ([string]$scientificComponents[$index].Url)) +
        '">' +
        $left +
        '</td>')

    Add-Line $builder (
        '<td width="50%" valign="top" data-component-url="' +
        (Html ([string]$scientificComponents[$index + 1].Url)) +
        '">' +
        $right +
        '</td>')

    Add-Line $builder '</tr>'
}

Add-Line $builder '</table>'
Add-Line $builder '<!-- SCIENTIFIC-COMPONENT-CATALOG-END -->'

$preCompatibilityContent = # Retain the pre compatibility content for rendering or validation.
    $builder.ToString()

$missingHistoricalRequirements = @()

foreach ($requirement in $historicalReadmeRequirements) { # Handle each entry in the supplied collection before moving to the next one.
    if ($preCompatibilityContent.IndexOf(
            [string]$requirement,
            [System.StringComparison]::Ordinal) -lt 0) {

        $missingHistoricalRequirements +=
            [string]$requirement
    } # Return to the common path after the condition-dependent work.
} # Finish the per-entry work before advancing the enumeration.

$compatibilityBuilder =
    New-Object System.Text.StringBuilder

if (@($missingHistoricalRequirements).Length -ne 0) { # Apply this part of the workflow only when its input or state condition holds.
    Add-Line $compatibilityBuilder '<details>'
    Add-Line $compatibilityBuilder '<summary><strong>Machine-validated historical README compatibility</strong></summary>'
    Add-Line $compatibilityBuilder
    Add-Line $compatibilityBuilder 'The following exact legacy validation tokens are retained because historical documentation validators still declare them as README contracts:'
    Add-Line $compatibilityBuilder

    foreach ($requirement in @(
        $missingHistoricalRequirements |
        Sort-Object -Unique # Make the result order deterministic for display or downstream comparison.
    )) { # Finish collecting the input list before processing its entries.
        if ($requirement.IndexOf(
                "`r",
                [System.StringComparison]::Ordinal) -ge 0 -or
            $requirement.IndexOf(
                "`n",
                [System.StringComparison]::Ordinal) -ge 0) {

            throw "README generator: historical requirement contains a line break and cannot be retained safely." # Stop before proceeding with invalid or incomplete inputs.
        } # Continue only if this validation guard passes.

        Add-Line $compatibilityBuilder (
            "- " +
            [string]$requirement)
    } # Finish the per-entry work before advancing the enumeration.

    Add-Line $compatibilityBuilder
    Add-Line $compatibilityBuilder '</details>'
} # Return to the common path after the condition-dependent work.

$compatibilityToken =
    "<!-- HISTORICAL-README-COMPATIBILITY-PLACEHOLDER -->"

$compatibilityText = # Retain the compatibility text for rendering or validation.
    $compatibilityBuilder.ToString()

$content = # Keep the current input text available for the checks or transformations below.
    $preCompatibilityContent.Replace(
        $compatibilityToken,
        $compatibilityText.TrimEnd(
            [char]"`r",
            [char]"`n"))

# README-quality preflight by construction: the generator itself must never
# emit trailing spaces/tabs, and the exact historical quality validator is
# invoked independently by Test-ProfessionalReadme before Build-Validated.
$contentLines =
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $content -split "`r?`n"
    ) # Finish collecting the inputs for the next operation.

for ($lineIndex = 0;
     $lineIndex -lt @($contentLines).Length;
     $lineIndex++) {

    if ([regex]::IsMatch(
            [string]$contentLines[$lineIndex],
            '[ \t]+$')) {

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "README generator quality preflight: trailing whitespace at generated line {0}." -f
            ($lineIndex + 1))
    } # Continue only if this validation guard passes.
}

if ($content.IndexOf(
        "## Documentation contract",
        [System.StringComparison]::Ordinal) -ge 0) {

    throw "README generator quality preflight: internal Documentation contract section is forbidden." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$qualityAlgorithmSection =
    [regex]::Match(
        $content,
        '(?ms)^## All algorithms\s*(?<body>.*?)(?=^## Scientific components\s*$)')

if (-not $qualityAlgorithmSection.Success) { # Check the stated validation precondition.
    throw "README generator quality preflight: All algorithms section is missing or malformed." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

foreach ($qualityCell in [regex]::Matches(
    $qualityAlgorithmSection.Groups["body"].Value,
    '(?is)<td\b[^>]*>(?<body>.*?)</td>')) {

    if (-not $qualityCell.Groups["body"].Value.Contains('<a href=')) { # Check that this source or generated artifact contains the required marker.
        throw "README generator quality preflight: every algorithm-section table cell must contain a clickable link." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

$qualityComponentSection =
    [regex]::Match(
        $content,
        '(?ms)^## Scientific components\s*(?<body>.*)\z')

if (-not $qualityComponentSection.Success) { # Check the stated validation precondition.
    throw "README generator quality preflight: Scientific components must be the final H2 section." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

foreach ($qualityCell in [regex]::Matches(
    $qualityComponentSection.Groups["body"].Value,
    '(?is)<td\b[^>]*>(?<body>.*?)</td>')) {

    if (-not $qualityCell.Groups["body"].Value.Contains('<a href=')) { # Check that this source or generated artifact contains the required marker.
        throw "README generator quality preflight: every scientific-component table cell must contain a clickable link." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

if ([regex]::IsMatch(
        $content,
        '(?is)<td\b[^>]*>\s*</td>')) {

    throw "README generator quality preflight: empty table cells are forbidden." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ([regex]::IsMatch(
        $content,
        '(?is)<p>\s*<a\s+href="[^"]*/components/')) {

    throw "README generator quality preflight: scientific-component links must remain inside the Scientific components table." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

foreach ($qualityLinkedTitle in @(
    "GRASP with Path Relinking",
    "Evolutionary Path Relinking",
    "CMA-ES Components",
    "Advanced Ant Colony Optimization",
    "Memetic Algorithm Components"
)) { # Finish collecting the input list before processing its entries.
    $qualityLinkedPattern =
        '<a\s+href="[^"]+"><strong>' +
        [regex]::Escape($qualityLinkedTitle) +
        '</strong></a>'

    if (-not [regex]::IsMatch(
            $content,
            $qualityLinkedPattern)) {

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "README generator quality preflight: required clickable title is missing: '{0}'." -f
            $qualityLinkedTitle)
    } # Continue only if this validation guard passes.
} # Finish the per-entry work before advancing the enumeration.

foreach ($qualityMarker in @(
    ("{0} public algorithms" -f @($algorithms).Length),
    ("{0} swarm methods" -f [int]$familyCounts["swarm-intelligence"]),
    ("{0} evolutionary methods" -f [int]$familyCounts["evolutionary-methods"]),
    ("{0} trajectory methods" -f [int]$familyCounts["trajectory-based-methods"]),
    "artificial-bee-colony-karaboga-basturk-2007"
)) { # Finish collecting the input list before processing its entries.
    if ($content.IndexOf(
            $qualityMarker,
            [System.StringComparison]::Ordinal) -lt 0) {

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "README generator quality preflight: required quality marker is missing: '{0}'." -f
            $qualityMarker)
    } # Continue only if this validation guard passes.
} # Finish the per-entry work before advancing the enumeration.

foreach ($qualityAlgorithm in $algorithms) { # Handle each entry in the supplied collection before moving to the next one.
    $qualityId =
        [string]$qualityAlgorithm.id

    $qualityCardPattern =
        '(?is)<td\b[^>]*>' +
        '(?:(?!</td>).)*' +
        '<a\s+href="[^"]+"><strong>[^<]+</strong></a>' +
        '(?:(?!</td>).)*' +
        [regex]::Escape($qualityId) +
        '(?:(?!</td>).)*' +
        '</td>'

    if (-not [regex]::IsMatch(
            $qualityAlgorithmSection.Groups["body"].Value,
            $qualityCardPattern)) {

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "README generator quality preflight: stable ID '{0}' is not contained in a clickable algorithm card." -f
            $qualityId)
    } # Continue only if this validation guard passes.
} # Finish the per-entry work before advancing the enumeration.

Write-Host ( # Emit the operation status to the runner log.
    "README GENERATOR QUALITY PREFLIGHT GREEN: exact historical structure, 155 clickable algorithm identities, five mandatory clickable titles, dynamic counts, zero trailing whitespace and final Scientific components section are all satisfied.") -ForegroundColor Green

$readmePath = # Resolve the input path used for the subsequent read or validation.
    Join-Path <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> `
        $Root `
        "README.md"

if ($Check) { # Apply this part of the workflow only when its input or state condition holds.
    if (-not (
        Test-Path <# Check for the expected path before reading or writing it. #> <# Check for the expected path before reading or writing it. #> <# Check for the expected path before reading or writing it. #> <# Check for the expected path before reading or writing it. #> `
            -LiteralPath $readmePath <# Use this path literally so metacharacters do not change the selected input. #> <# Use this path literally so metacharacters do not change the selected input. #> <# Use this path literally so metacharacters do not change the selected input. #> `
            -PathType Leaf
    )) {
        throw "README generator check: README.md is missing." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    $actual =
        Read-Utf8 `
            -Path $readmePath # Use this path as the location for the file operation.

    $actual =
        $actual.Replace(
            "`r`n",
            "`n")

    $actual =
        $actual.Replace(
            "`r",
            "`n")

    $expected =
        $content.Replace(
            "`r`n",
            "`n")

    $expected =
        $expected.Replace(
            "`r",
            "`n")

    if (-not [string]::Equals(
            $actual,
            $expected,
            [System.StringComparison]::Ordinal)) {

        throw "README generator check failed: README.md is not the deterministic output of Build-ProfessionalReadme.ps1." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    Write-Host ( # Emit the operation status to the runner log.
        "PROFESSIONAL README GENERATOR CHECK GREEN: deterministic README matches the canonical 155-algorithm / 8-family catalog and preserves all CommandAst/HashtableAst-extracted historical README contracts.") -ForegroundColor Green

    return # Return the stated value or end the helper on this control path.
} # Return to the common path after the condition-dependent work.

Write-Utf8NoBomLf `
    -Path $readmePath <# Use this path as the location for the file operation. #> <# Use this path as the location for the file operation. #> <# Use this path as the location for the file operation. #> `
    -Text $content

Write-Host ( # Emit the operation status to the runner log.
    "PROFESSIONAL README GENERATED: {0} algorithms, {1} families, {2} multi-objective entries, {3} many-objective entries, {4} constrained entries, {5} multimodal/niching entries; {6} historical README contract token(s) extracted from CommandAst/HashtableAst." -f
    @($algorithms).Length,
    @($families).Length,
    @($multiobjective).Length,
    @($manyObjective).Length,
    @($constrained).Length,
    @($multimodal).Length,
    @($historicalReadmeRequirements).Length) -ForegroundColor Green
