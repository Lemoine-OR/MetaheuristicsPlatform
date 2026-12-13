[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

$readmePath = # Resolve the input path used for the subsequent read or validation.
    Join-Path $Root "README.md" # Resolve the child location relative to the selected base path.

if (-not (Test-Path -LiteralPath $readmePath)) { # Check that the required path exists before accessing it.
    throw "README quality: README.md is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$readme =
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $readmePath,
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

if ($readme.Contains("## Documentation contract")) { # Check that this source or generated artifact contains the required marker.
    throw "README quality: the internal Documentation contract section must not be exposed in README.md." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

function Test-HasTrailingWhitespace([string]$Line) { # Keep the work and temporary values for Test-HasTrailingWhitespace local to this helper.
    if ($null -eq $Line -or $Line.Length -eq 0) { # Choose this path based on whether the optional input is available.
        return $false # Return the stated value or end the helper on this control path.
    } # Complete the actions selected by whether the optional input is available.

    $last =
        $Line[$Line.Length - 1]

    return ( # Return the stated value or end the helper on this control path.
        $last -eq ' ' -or
        $last -eq [char]9)
} # Return control to the caller after Test-HasTrailingWhitespace completes.

if (Test-HasTrailingWhitespace '```') { # Check the stated validation precondition.
    throw "README quality self-test: Markdown fence must not be treated as trailing whitespace." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if (-not (Test-HasTrailingWhitespace "x ")) { # Check the stated validation precondition.
    throw "README quality self-test: trailing space was not detected." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$tabSelfTest =
    "x" + [char]9

if (-not (Test-HasTrailingWhitespace $tabSelfTest)) { # Check the stated validation precondition.
    throw "README quality self-test: trailing tab was not detected." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$readmeLines =
    $readme -split "`r?`n"

for ($index = 0; $index -lt $readmeLines.Count; $index++) {
    if (Test-HasTrailingWhitespace $readmeLines[$index]) { # Check the stated validation precondition.
        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "README quality: trailing whitespace at line {0}." -f
            ($index + 1))
    } # Continue only if this validation guard passes.
}

if ([regex]::IsMatch(
    $readme,
    '(?is)<td\b[^>]*>\s*</td>')) {
    throw "README quality: empty table cells are forbidden; use balanced cards or colspan." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ([regex]::IsMatch(
    $readme,
    '(?is)<p>\s*<a\s+href="[^"]*/components/')) {
    throw "README quality: scientific component cards must live inside the Scientific components table." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$algorithmSection =
    [regex]::Match(
        $readme,
        '(?ms)^## All algorithms\s*(?<body>.*?)(?=^## Scientific components\s*$)')

if (-not $algorithmSection.Success) { # Check the stated validation precondition.
    throw "README quality: All algorithms section is missing or malformed." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

foreach ($cell in [regex]::Matches(
    $algorithmSection.Groups["body"].Value,
    '(?is)<td\b[^>]*>(?<body>.*?)</td>')) {

    if (-not $cell.Groups["body"].Value.Contains('<a href=')) { # Check that this source or generated artifact contains the required marker.
        throw "README quality: every algorithm card must have a clickable title." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

$componentSection =
    [regex]::Match(
        $readme,
        '(?ms)^## Scientific components\s*(?<body>.*)\z')

if (-not $componentSection.Success) { # Check the stated validation precondition.
    throw "README quality: Scientific components section is missing." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

foreach ($cell in [regex]::Matches(
    $componentSection.Groups["body"].Value,
    '(?is)<td\b[^>]*>(?<body>.*?)</td>')) {

    if (-not $cell.Groups["body"].Value.Contains('<a href=')) { # Check that this source or generated artifact contains the required marker.
        throw "README quality: every scientific component card must be clickable." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

foreach ($linkedTitle in @(
    "GRASP with Path Relinking",
    "Evolutionary Path Relinking",
    "CMA-ES Components",
    "Advanced Ant Colony Optimization",
    "Memetic Algorithm Components"
)) { # Finish collecting the input list before processing its entries.
    $pattern =
        '<a\s+href="[^"]+"><strong>' +
        [regex]::Escape($linkedTitle) +
        '</strong></a>'

    if (-not [regex]::IsMatch(
        $readme,
        $pattern)) {
        throw "README quality: '$linkedTitle' is not presented as a clickable card." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.
} # Finish the per-entry work before advancing the enumeration.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "artificial-bee-colony-karaboga-basturk-2007"
)) {
    if (-not $readme.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "README quality: expected marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        (Join-Path $Root "docs\algorithm-catalog.json"),
        [System.Text.Encoding]::UTF8) |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$algorithms = # Collect the records to inspect or render in the next stage.
    @($catalog.algorithms)

$publicCountMarker =
    "$($algorithms.Count) public algorithms"

if (-not $readme.Contains($publicCountMarker)) { # Check that this source or generated artifact contains the required marker.
    throw "README quality: dynamic public-algorithm count marker '$publicCountMarker' is missing." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$swarmCount = # Keep the count for the later report or validation condition.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $algorithms |
        Where-Object { # Keep only the entries matching the following predicate.
            [string]$_.category -eq "swarm-intelligence"
        }
    ).Count

$swarmCountMarker =
    "$swarmCount swarm methods"

if (-not $readme.Contains($swarmCountMarker)) { # Check that this source or generated artifact contains the required marker.
    throw "README quality: dynamic swarm count marker '$swarmCountMarker' is missing." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$evolutionaryCount = # Keep the count for the later report or validation condition.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $algorithms |
        Where-Object { # Keep only the entries matching the following predicate.
            [string]$_.category -eq "evolutionary-methods"
        }
    ).Count

$evolutionaryCountMarker =
    "$evolutionaryCount evolutionary methods"

if (-not $readme.Contains($evolutionaryCountMarker)) { # Check that this source or generated artifact contains the required marker.
    throw "README quality: dynamic evolutionary count marker '$evolutionaryCountMarker' is missing." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$trajectoryCount = # Keep the count for the later report or validation condition.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $algorithms |
        Where-Object { # Keep only the entries matching the following predicate.
            [string]$_.category -eq "trajectory-based-methods"
        }
    ).Count

$trajectoryCountMarker =
    "$trajectoryCount trajectory methods"

if (-not $readme.Contains($trajectoryCountMarker)) { # Check that this source or generated artifact contains the required marker.
    throw "README quality: dynamic trajectory count marker '$trajectoryCountMarker' is missing." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

foreach ($algorithm in $algorithms) { # Process the current algorithm descriptor before advancing the input collection.
    $id =
        [string]$algorithm.id

    if (-not $readme.Contains($id)) { # Check that this source or generated artifact contains the required marker.
        throw "README quality: stable ID '$id' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    $cardPattern =
        '(?is)<td\b[^>]*>' +
        '(?:(?!</td>).)*' +
        '<a\s+href="[^"]+"><strong>[^<]+</strong></a>' +
        '(?:(?!</td>).)*' +
        [regex]::Escape($id) +
        '(?:(?!</td>).)*' +
        '</td>'

    if (-not [regex]::IsMatch(
            $readme,
            $cardPattern)) {
        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "README quality: stable ID '$id' is not contained " +
            "in a table card with a clickable title.")
    } # Continue only if this validation guard passes.
} # Complete the work for the current algorithm descriptor before moving to the next item.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> `
    "README quality validation passed: all cards clickable, tables balanced, components integrated and internal contract removed." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
