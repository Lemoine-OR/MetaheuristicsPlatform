[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

$catalogPath = # Resolve the catalog path before reading its records.
    Join-Path $Root "docs\sa-cooling-catalog.json" # Resolve the child location relative to the selected base path.

if (-not (Test-Path -LiteralPath $catalogPath)) { # Check that the required path exists before accessing it.
    throw "SA cooling catalog validation: missing docs/sa-cooling-catalog.json." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    Get-Content -LiteralPath $catalogPath -Raw -Encoding UTF8 | # Load the specified input for the parsing or validation that follows.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entries = @($catalog.entries) # Collect the entries for the next processing step.

if ($entries.Count -lt 13) { # Check the number of matching entries before using the result.
    throw "SA cooling catalog validation: expected at least 13 reviewed entries." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

$requiredFields = @( # Set the required fields for the operations that follow.
    "id", # Keep this text entry in the order expected by its consumer.
    "name", # Keep this text entry in the order expected by its consumer.
    "availability", # Keep this text entry in the order expected by its consumer.
    "scope", # Keep this text entry in the order expected by its consumer.
    "formula", # Keep this text entry in the order expected by its consumer.
    "parameters", # Keep this text entry in the order expected by its consumer.
    "asymptotic", # Keep this text entry in the order expected by its consumer.
    "assumptions", # Keep this text entry in the order expected by its consumer.
    "convergence", # Keep this text entry in the order expected by its consumer.
    "reference", # Keep this text entry in the order expected by its consumer.
    "source" # Keep this text entry in the order expected by its consumer.
) # Finish collecting the inputs for the next operation.

$ids = @{} # Set the ids for the operations that follow.
$implemented = 0 # Set the implemented for the operations that follow.
$reviewedComposite = 0 # Set the reviewed composite for the operations that follow.

$pagePath = # Resolve the documentation page in the configured checkout.
    Join-Path $Root "docs\pages\components\simulated-annealing-cooling-schedules.md" # Resolve the child location relative to the selected base path.

if (-not (Test-Path -LiteralPath $pagePath)) { # Check that the required path exists before accessing it.
    throw "SA cooling catalog validation: missing scientific cooling-catalog page." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$page = # Hold the rendered page text for the checks or updates below.
    Get-Content -LiteralPath $pagePath -Raw -Encoding UTF8 # Load the specified input for the parsing or validation that follows.

if ($page.Contains("\(") -or # Check the presence of the expected marker in the selected input.
    $page.Contains("\)")) { # Look for the expected text or key in the selected input.
    throw "SA cooling catalog validation: Doxygen Markdown must use \f$...\f$ for inline mathematics, not \(...\)." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$coolingDocumentationBuilderPath = # Resolve the cooling documentation builder path for the file operation that follows.
    Join-Path $Root "docs\Build-SimulatedAnnealingCoolingDocumentation.ps1" # Resolve the child location relative to the selected base path.

if (-not (Test-Path -LiteralPath $coolingDocumentationBuilderPath)) { # Check that the required path exists before accessing it.
    throw "SA cooling catalog validation: missing SA cooling documentation builder." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$coolingDocumentationBuilderSource = # Set the cooling documentation builder source for the operations that follow.
    Get-Content -LiteralPath $coolingDocumentationBuilderPath -Raw -Encoding UTF8 # Load the specified input for the parsing or validation that follows.

if ([System.Text.RegularExpressions.Regex]::IsMatch( # Apply the following work only when this condition is satisfied.
        $coolingDocumentationBuilderSource, # Pass this argument to IsMatch as part of the current transformation.
        '(?im)\$home\b')) { # Pass this argument to IsMatch as part of the current transformation.
    throw "SA cooling catalog validation: documentation builder must not use PowerShell automatic variable name HOME (case-insensitive)." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$enumPath = # Resolve the enum path for the file operation that follows.
    Join-Path $Root "src\MetaheuristicsPlatform\Algorithms\SA\SimulatedAnnealingCoolingScheduleKind.cs" # Resolve the child location relative to the selected base path.
$idsPath = # Resolve the ids path for the file operation that follows.
    Join-Path $Root "src\MetaheuristicsPlatform\Algorithms\SA\SimulatedAnnealingCoolingScheduleIds.cs" # Resolve the child location relative to the selected base path.
$runtimeCatalogPath = # Resolve the runtime catalog path for the file operation that follows.
    Join-Path $Root "src\MetaheuristicsPlatform\Algorithms\SA\SimulatedAnnealingCoolingScheduleCatalog.cs" # Resolve the child location relative to the selected base path.
$parametersPath = # Resolve the parameters path for the file operation that follows.
    Join-Path $Root "src\MetaheuristicsPlatform\Algorithms\SA\SimulatedAnnealingParameters.cs" # Resolve the child location relative to the selected base path.
$optimizerPath = # Resolve the optimizer path for the file operation that follows.
    Join-Path $Root "src\MetaheuristicsPlatform\Algorithms\SA\SimulatedAnnealingOptimizer.cs" # Resolve the child location relative to the selected base path.

foreach ($path in @($enumPath,$idsPath,$runtimeCatalogPath,$parametersPath,$optimizerPath)) { # Process the current source or artifact path before advancing the input collection.
    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "SA cooling catalog validation: required source file missing: '$path'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
} # Complete the work for the current source or artifact path before moving to the next item.

$enumSource = Get-Content -LiteralPath $enumPath -Raw -Encoding UTF8 # Set the enum source for the operations that follow.
$idsSource = Get-Content -LiteralPath $idsPath -Raw -Encoding UTF8 # Set the ids source for the operations that follow.
$runtimeCatalogSource = Get-Content -LiteralPath $runtimeCatalogPath -Raw -Encoding UTF8 # Set the runtime catalog source for the operations that follow.
$parametersSource = Get-Content -LiteralPath $parametersPath -Raw -Encoding UTF8 # Set the parameters source for the operations that follow.
$optimizerSource = Get-Content -LiteralPath $optimizerPath -Raw -Encoding UTF8 # Set the optimizer source for the operations that follow.

foreach ($entry in $entries) { # Process the current catalog entry before advancing the input collection.
    foreach ($field in $requiredFields) { # Handle each entry in the supplied collection before moving to the next one.
        $value = $entry.$field # Set the value for the operations that follow.
        if ($null -eq $value -or # Choose this case from the comparison with the expected value.
            [string]::IsNullOrWhiteSpace([string]$value)) { # Run the IsNullOrWhiteSpace operation using the supplied arguments.
            throw "SA cooling catalog validation: '$($entry.id)' is missing '$field'." # Stop before proceeding with invalid or incomplete inputs.
        } # Continue only if this validation guard passes.
    } # Finish the per-entry work before advancing the enumeration.

    $id = [string]$entry.id # Complete this operation using the specified value or member.

    if ($ids.ContainsKey($id)) { # Check the stated validation precondition.
        throw "SA cooling catalog validation: duplicate stable ID '$id'." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.
    $ids[$id] = $true # Supply the true value to the operation.

    if (-not $page.Contains($id)) { # Check that this source or generated artifact contains the required marker.
        throw "SA cooling catalog validation: scientific page is missing stable ID '$id'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    $doi = [string]$entry.doi # Set the doi for the operations that follow.
    if (-not [string]::IsNullOrWhiteSpace($doi) -and # Check the presence of the expected marker in the selected input.
        -not $page.Contains($doi)) { # Require this condition in addition to the preceding check.
        throw "SA cooling catalog validation: scientific page is missing DOI '$doi' for '$id'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.

    switch ([string]$entry.availability) { # Begin the work controlled by the preceding condition or operation.
        "implemented" { # Select the commands for this explicit case.
            $implemented++ # Record one more occurrence in the running count.

            foreach ($field in @("kind","implementationClass","sourcePath")) { # Handle each entry in the supplied collection before moving to the next one.
                $value = $entry.$field # Set the value for the operations that follow.
                if ($null -eq $value -or # Choose this case from the comparison with the expected value.
                    [string]::IsNullOrWhiteSpace([string]$value)) { # Run the IsNullOrWhiteSpace operation using the supplied arguments.
                    throw "SA cooling catalog validation: implemented entry '$id' is missing '$field'." # Stop before proceeding with invalid or incomplete inputs.
                } # Continue only if this validation guard passes.
            } # Finish the per-entry work before advancing the enumeration.

            $sourcePath = # Resolve the input path used for the subsequent read or validation.
                Join-Path $Root ([string]$entry.sourcePath) # Resolve the child location relative to the selected base path.

            if (-not (Test-Path -LiteralPath $sourcePath)) { # Check that the required path exists before accessing it.
                throw "SA cooling catalog validation: source path does not exist for '$id': '$($entry.sourcePath)'." # Report the missing path as a validation failure.
            } # Continue only after the required path has been found.

            $implementationSource = # Set the implementation source for the operations that follow.
                Get-Content -LiteralPath $sourcePath -Raw -Encoding UTF8 # Load the specified input for the parsing or validation that follows.

            if (-not $implementationSource.Contains("public string Id")) { # Check that this source or generated artifact contains the required marker.
                throw "SA cooling catalog validation: implementation '$($entry.implementationClass)' does not expose the required cooling-schedule Id contract." # Report the missing marker so the affected input can be identified.
            } # Continue only after the expected content has been found.

            $kindToken = # Set the kind token for the operations that follow.
                "SimulatedAnnealingCoolingScheduleKind.$([string]$entry.kind)" # Compute the value assigned to the kind token.

            if (-not $parametersSource.Contains($kindToken)) { # Check that this source or generated artifact contains the required marker.
                throw "SA cooling catalog validation: parameter factory is missing '$kindToken'." # Report the missing marker so the affected input can be identified.
            } # Continue only after the expected content has been found.

            if (-not $runtimeCatalogSource.Contains($kindToken)) { # Check that this source or generated artifact contains the required marker.
                throw "SA cooling catalog validation: runtime catalog is missing '$kindToken'." # Report the missing marker so the affected input can be identified.
            } # Continue only after the expected content has been found.

            if (-not $enumSource.Contains([string]$entry.kind)) { # Check that this source or generated artifact contains the required marker.
                throw "SA cooling catalog validation: enum is missing '$($entry.kind)'." # Report the missing marker so the affected input can be identified.
            } # Continue only after the expected content has been found.

            if (-not $runtimeCatalogSource.Contains([string]$entry.implementationClass)) { # Check that this source or generated artifact contains the required marker.
                throw "SA cooling catalog validation: runtime catalog is missing implementation '$($entry.implementationClass)'." # Report the missing marker so the affected input can be identified.
            } # Continue only after the expected content has been found.

            if (-not $idsSource.Contains('"' + $id + '"')) { # Check that this source or generated artifact contains the required marker.
                throw "SA cooling catalog validation: stable ID '$id' is missing from SimulatedAnnealingCoolingScheduleIds." # Report the missing marker so the affected input can be identified.
            } # Continue only after the expected content has been found.
        } # Finish producing the outcome of this selected case.

        "reviewed-composite" { # Select the commands for this explicit case.
            $reviewedComposite++ # Record one more occurrence in the running count.

            if (-not [string]::IsNullOrWhiteSpace([string]$entry.sourcePath)) { # Check the stated validation precondition.
                throw "SA cooling catalog validation: reviewed-composite entry '$id' must not pretend to have an implementation source path." # Stop before proceeding with invalid or incomplete inputs.
            } # Continue only if this validation guard passes.
        } # Finish producing the outcome of this selected case.

        default { # Begin the work controlled by the preceding condition or operation.
            throw "SA cooling catalog validation: unsupported availability '$($entry.availability)' for '$id'." # Supply the text value, expanding the interpolated fields as required.
        } # Finish producing the outcome of this selected case.
    } # Complete the work in this scope before continuing the enclosing operation.
} # Complete the work for the current catalog entry before moving to the next item.

if ($implemented -ne 10) { # Check the stated validation precondition.
    throw "SA cooling catalog validation: expected exactly 10 implemented built-in schedules, found $implemented." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ($reviewedComposite -lt 3) { # Check the stated validation precondition.
    throw "SA cooling catalog validation: expected at least 3 reviewed-composite controllers." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if (-not $parametersSource.Contains("CustomCoolingSchedule")) { # Check that this source or generated artifact contains the required marker.
    throw "SA cooling catalog validation: custom cooling-schedule extension point is missing." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "ISimulatedAnnealingStatisticalCoolingSchedule", # Keep this text entry in the order expected by its consumer.
    "SimulatedAnnealingLevelStatisticsAccumulator", # Keep this text entry in the order expected by its consumer.
    "LevelObjectiveVariance" # Keep this text entry in the order expected by its consumer.
)) { # Finish establishing the input list before visiting its entries.
    if (-not $optimizerSource.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "SA cooling catalog validation: optimizer integration marker '$marker' is missing." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

$versionPath = # Resolve the input path used for the subsequent read or validation.
    Join-Path $Root "version.json" # Resolve the child location relative to the selected base path.

$version = # Read the repository version associated with the documentation.
    Get-Content -LiteralPath $versionPath -Raw -Encoding UTF8 | # Load the specified input for the parsing or validation that follows.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$versionText = [string]$version.version # Retain the version text for rendering or validation.
$versionMatch = [System.Text.RegularExpressions.Regex]::Match( # Set the version match for the operations that follow.
    $versionText, # Pass this argument to Match as part of the current transformation.
    '^(?<major>\d+)\.(?<minor>\d+)\.(?<patch>\d+)') # Pass this argument to Match as part of the current transformation.

if (-not $versionMatch.Success) { # Check the repository version against the guard used by this validator.
    throw "SA cooling catalog validation: version.json contains unsupported version '$versionText'." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

$repositoryVersion = [System.Version]::new( # Set the repository version for the operations that follow.
    [int]$versionMatch.Groups['major'].Value, # Pass this argument to new as part of the current transformation.
    [int]$versionMatch.Groups['minor'].Value, # Pass this argument to new as part of the current transformation.
    [int]$versionMatch.Groups['patch'].Value) # Pass this argument to new as part of the current transformation.
$minimumSupportedVersion = [System.Version]::new(0, 20, 0) # Set the minimum supported version for the operations that follow.

if ($repositoryVersion -lt $minimumSupportedVersion) { # Check the stated validation precondition.
    throw "SA cooling catalog validation: the scientific cooling catalog requires repository version 0.20.0 or later." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

Write-Host ( # Emit the operation status to the runner log.
    "SA cooling catalog validation passed: {0} implemented, {1} reviewed-composite, {2} total reviewed entries." -f # Fill the placeholders using the values supplied on the following lines.
    $implemented, # Provide this entry in the order expected by the consumer.
    $reviewedComposite, # Provide this entry in the order expected by the consumer.
    $entries.Count) -ForegroundColor Green # Format the status message for console output.
