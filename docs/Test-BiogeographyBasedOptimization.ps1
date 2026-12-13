[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

$catalogPath = # Resolve the catalog path before reading its records.
    Join-Path $Root "docs\algorithm-catalog.json" # Resolve the catalog relative to this checkout.

$pagePath = # Resolve the documentation page in the configured checkout.
    Join-Path $Root "docs\pages\algorithms\biogeography-based-optimization-simon-2008.md" # Resolve the child location relative to the selected base path.

$sourcePath = # Resolve the input path used for the subsequent read or validation.
    Join-Path $Root "src\MetaheuristicsPlatform\Algorithms\BiogeographyBasedOptimization\BiogeographyBasedOptimizationOptimizer.cs" # Resolve the child location relative to the selected base path.

foreach ($requiredPath in @( # Gather the selected values as an array, even when there are zero or one results.
    $catalogPath, # Supply the path to the catalog used by this check.
    $pagePath, # Select the rendered page whose content is read by this call.
    $sourcePath # Supply the sourcePath value to the operation started above.
)) { # Finish collecting the input list before processing its entries.
    if (-not (Test-Path -LiteralPath $requiredPath -PathType Leaf)) { # Require this source artifact to exist as a file.
        throw "Scientific contract missing required file '$requiredPath'." # Report the specific required path that was absent.
    } # Continue only after the required path has been found.
} # Finish the per-entry work before advancing the enumeration.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $catalogPath, # Supply the path to the catalog used by this check.
        [System.Text.Encoding]::UTF8) | # Pass this argument to ReadAllText as part of the current transformation.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entry = # Select the catalog entry associated with this documentation target.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $catalog.algorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Where-Object { # Filter the catalog records using their stable identifiers.
            [string]$_.id -eq "biogeography-based-optimization-simon-2008" # Supply the text value, expanding the interpolated fields as required.
        } # Finish matching the requested catalog identity.
    ) # Finish collecting the inputs for the next operation.

if ($entry.Count -ne 1) { # Require exactly one matching catalog entry to avoid an ambiguous association.
    throw "Scientific contract expected exactly one structured catalog entry for biogeography-based-optimization-simon-2008." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if ([string]$entry[0].doi -ne "10.1109/TEVC.2008.919004") { # Check the stated validation precondition.
    throw "Scientific contract DOI mismatch for biogeography-based-optimization-simon-2008." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ([string]$entry[0].class -ne "BiogeographyBasedOptimizationOptimizer") { # Check the stated validation precondition.
    throw "Scientific contract runtime class mismatch for biogeography-based-optimization-simon-2008." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ([string]$entry[0].factoryMode -ne "direct") { # Check the catalog registration mode expected by this validator.
    throw "Scientific contract requires direct factory mode for biogeography-based-optimization-simon-2008." # Report an implementation registration mode that differs from the expected contract.
} # Continue only with the expected catalog registration mode.

$page = # Hold the rendered page text for the checks or updates below.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $pagePath, # Select the rendered page whose content is read by this call.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

if (-not $page.Contains("10.1109/TEVC.2008.919004") -or # Check the presence of the expected marker in the selected input.
    -not $page.Contains("biogeography-based-optimization-simon-2008") -or # Allow this alternative to satisfy the check.
    -not $page.Contains("### Update equations / iterations")) { # Allow this alternative to satisfy the check.
    throw "Scientific contract page lacks structured identity/equation sections." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$source = # Keep the current input text available for the checks or transformations below.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $sourcePath, # Pass this argument to ReadAllText as part of the current transformation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

if (-not $source.Contains("MetaheuristicAlgorithmIds.BiogeographyBasedOptimization") -or # Check the presence of the expected marker in the selected input.
    -not $source.Contains("BiogeographyBasedOptimizationReferences")) { # Allow this alternative to satisfy the check.
    throw "Scientific contract source is not bound to the canonical ID/reference object." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

Write-Host "Scientific structured contract GREEN: biogeography-based-optimization-simon-2008" -ForegroundColor Green # Emit the operation status to the runner log.
