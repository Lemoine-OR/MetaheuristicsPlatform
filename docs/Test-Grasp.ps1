[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.

    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "GRASP validation: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

function Require-Contains(
    [string]$Relative,
    [string[]]$Markers) {

    $text = Read-Utf8 $Relative # Read the requested source with explicit UTF-8 decoding.

    foreach ($marker in $Markers) { # Visit each required marker and report it precisely if absent.
        if (-not $text.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
            throw "GRASP validation: '$Relative' is missing '$marker'." # Report the missing marker so the affected input can be identified.
        } # Continue only after the expected content has been found.
    } # Finish checking this marker before advancing the required list.
} # Return successfully once every required marker has been checked.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") | # Compute the value assigned to the version.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$versionText = [version]([string]$version.version) # Retain the version text for rendering or validation.

if ($versionText -lt [version]"0.28.0") { # Check the repository version against the guard used by this validator.
    throw "GRASP validation: expected repository version 0.28.0 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Constructive\GraspOptimizer.cs" @( # Resolve this input relative to the repository before testing its content.
        'Id = "grasp-feo-resende-1995"', # Require this specific source or documentation marker in the checked file.
        "IGraspConstructionProcedure<TSolution>", # Require this specific source or documentation marker in the checked file.
        "ILocalSearchProcedure<TSolution>", # Require this specific source or documentation marker in the checked file.
        "MetaheuristicFamily.Constructive", # Require this specific source or documentation marker in the checked file.
        "MetaheuristicMechanism.Constructive", # Require this specific source or documentation marker in the checked file.
        "GraspReferences.FeoResende1995", # Require this specific source or documentation marker in the checked file.
        "MaximumGraspIterations" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Constructive\CanonicalGraspConstructionProcedure.cs" @( # Resolve this input relative to the repository before testing its content.
        "ComputeThreshold", # Require this specific source or documentation marker in the checked file.
        "restrictedCandidateCount", # Require this specific source or documentation marker in the checked file.
        "random.NextInt32(restrictedCandidateCount)", # Require this specific source or documentation marker in the checked file.
        "best + alpha * (worst - best)", # Require this specific source or documentation marker in the checked file.
        "best - alpha * (best - worst)", # Require this specific source or documentation marker in the checked file.
        "GRASP greedy scores must be finite" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Constructive\GraspContracts.cs" @( # Resolve this input relative to the repository before testing its content.
        "IGraspCandidateEnumerator", # Require this specific source or documentation marker in the checked file.
        "IGraspConstructionModel", # Require this specific source or documentation marker in the checked file.
        "IGraspConstructionProcedure", # Require this specific source or documentation marker in the checked file.
        "GraspGreedyScoreSense" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\Constructive\GraspReferences.cs" @( # Resolve this input relative to the repository before testing its content.
        "10.1016/0167-6377(89)90002-3", # Require the recorded publication DOI to remain present.
        "10.1007/BF01096763" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "tests\MetaheuristicsPlatform.Tests\GraspTests.cs" @( # Resolve this input relative to the repository before testing its content.
        "AlphaZeroKeepsOnlyGreedyBestCandidateForMinimizationScore", # Require this specific source or documentation marker in the checked file.
        "AlphaOneAdmitsEntireCandidateListAndUsesUniformReservoirSelection", # Require this specific source or documentation marker in the checked file.
        "ConstructionIsAdaptiveAndRecomputesCandidateScoresAfterEachSelection", # Require this specific source or documentation marker in the checked file.
        "GraspOptimizerComposesConstructionAndReusableLocalSearch", # Require this specific source or documentation marker in the checked file.
        "StableIdAndRuntimeCatalogExposeCanonicalGrasp" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Catalog\MetaheuristicAlgorithmIds.cs" @( # Resolve this input relative to the repository before testing its content.
        '"grasp-feo-resende-1995"' # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Catalog\MetaheuristicCatalog.cs" @( # Resolve this input relative to the repository before testing its content.
        '"grasp-feo-resende-1995"', # Require this specific source or documentation marker in the checked file.
        '"constructive-methods"', # Require this specific source or documentation marker in the checked file.
        '"10.1007/BF01096763"' # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\algorithms\grasp-feo-resende-1995.md" @( # Resolve this input relative to the repository before testing its content.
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
        "grasp-feo-resende-1995", # Require this specific source or documentation marker in the checked file.
        "10.1007/BF01096763", # Require the recorded publication DOI to remain present.
        "\f[" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\families\constructive-methods.md" @( # Resolve this input relative to the repository before testing its content.
        "@page family_constructive_methods", # Require this specific source or documentation marker in the checked file.
        "grasp_feo_resende_1995" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\grasp-catalog.json") | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

if (@($catalog.executable).Count -lt 1) { # Check the number of matching entries before using the result.
    throw "GRASP validation: expected one executable core GRASP entry." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

# Path Relinking is executable from v0.30.0; no deferred-entry requirement remains.

$documentationCatalog = # Set the documentation catalog for the operations that follow.
    (Read-Utf8 "docs\algorithm-catalog.json") | # Compute the value assigned to the documentation catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$algorithms = # Collect the records to inspect or render in the next stage.
    @($documentationCatalog.algorithms) # Compute the value assigned to the algorithms.

$families = # Collect the records to inspect or render in the next stage.
    @($documentationCatalog.families) # Compute the value assigned to the families.

if ($algorithms.Count -lt 20) { # Check the number of matching entries before using the result.
    throw "GRASP validation: expected at least 20 public algorithms." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if ($families.Count -lt 5) { # Check the number of matching entries before using the result.
    throw "GRASP validation: expected at least 5 family pages." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if (@($algorithms | Where-Object id -eq "grasp-feo-resende-1995").Count -ne 1) { # Check the number of matching entries before using the result.
    throw "GRASP validation: documentation catalog must expose exactly one canonical GRASP entry." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if (@($families | Where-Object id -eq "constructive-methods").Count -ne 1) { # Check the number of matching entries before using the result.
    throw "GRASP validation: documentation catalog must expose the constructive family." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "README.md" @( # Resolve this input relative to the repository before testing its content.
        "public algorithms", # Require this specific source or documentation marker in the checked file.
        "### Constructive methods", # Require the named section in the checked documentation.
        "grasp-feo-resende-1995" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> `
    "GRASP core validation passed: canonical adaptive threshold-RCL construction + reusable local search." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
