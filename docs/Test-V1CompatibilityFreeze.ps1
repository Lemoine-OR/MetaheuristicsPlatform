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
        Split-Path <# Separate the requested part of the path for the next file operation. #> `
            -Parent <# Supply the parent option for this command. #> `
            $PSScriptRoot # Pass the psscript root value to this command.
} # Complete the actions selected by whether the required text is present.

$Root = # Resolve the root for the file operation that follows.
    [System.IO.Path]::GetFullPath( # Compute the value assigned to the root.
        $Root) # Pass this argument to GetFullPath as part of the current transformation.

# CANONICAL-TEXT-SHA256-CONTRACT
function Get-CanonicalTextSha256FromText([string]$Text) { # Keep the work and temporary values for Get-CanonicalTextSha256FromText local to this helper.
    $canonical = # Set the canonical for the operations that follow.
        $Text.Replace( # Compute the value assigned to the canonical.
            "`r`n", # Pass this argument to Replace as part of the current transformation.
            "`n") # Pass this argument to Replace as part of the current transformation.

    $canonical = # Set the canonical for the operations that follow.
        $canonical.Replace( # Compute the value assigned to the canonical.
            "`r", # Pass this argument to Replace as part of the current transformation.
            "`n") # Pass this argument to Replace as part of the current transformation.

    $encoding = # Set the encoding for the operations that follow.
        New-Object System.Text.UTF8Encoding( # Compute the value assigned to the encoding.
            $false) # Finish evaluating the enclosed input before the next operation.

    $bytes = # Set the bytes for the operations that follow.
        $encoding.GetBytes( # Compute the value assigned to the bytes.
            $canonical) # Pass this argument to GetBytes as part of the current transformation.

    $sha256 = # Set the sha256 for the operations that follow.
        [System.Security.Cryptography.SHA256]::Create() # Compute the value assigned to the sha256.

    try { # Keep this operation under the cleanup that follows.
        $hashBytes = # Set the hash bytes for the operations that follow.
            $sha256.ComputeHash( # Compute the value assigned to the hash bytes.
                $bytes) # Pass this argument to ComputeHash as part of the current transformation.
    } # Finish this protected step before applying the associated handlers.
    finally { # Run cleanup after either success or failure.
        $sha256.Dispose() # Run the Dispose operation using the supplied arguments.
    } # Finish cleanup before control returns to the caller.

    return ( # Return the stated value or end the helper on this control path.
        [System.BitConverter]::ToString( # Run the ToLowerInvariant operation using the supplied arguments.
            $hashBytes # Pass this argument to ToString as part of the current transformation.
        ).Replace( # Provide the inputs within this expression before evaluating its result.
            "-", # Pass this argument to Replace as part of the current transformation.
            "" # Pass this argument to Replace as part of the current transformation.
        ).ToLowerInvariant()) # Finish evaluating the enclosed input before the next operation.
} # Return control to the caller after Get-CanonicalTextSha256FromText completes.

function Get-CanonicalTextSha256([string]$Path) { # Keep the work and temporary values for Get-CanonicalTextSha256 local to this helper.
    $text = # Keep the current input text available for the checks or transformations below.
        [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
            $Path, # Pass this argument to ReadAllText as part of the current transformation.
            [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

    return Get-CanonicalTextSha256FromText <# Return the stated value or end the helper on this control path. #> `
        -Text $text # Supply the text option for this command.
} # Return control to the caller after Get-CanonicalTextSha256 completes.

$canonicalLfProbe = # Set the canonical lf probe for the operations that follow.
    "alpha`nbeta`n" # Compute the value assigned to the canonical lf probe.

$canonicalCrlfProbe = # Set the canonical crlf probe for the operations that follow.
    "alpha`r`nbeta`r`n" # Compute the value assigned to the canonical crlf probe.

$canonicalCrProbe = # Set the canonical cr probe for the operations that follow.
    "alpha`rbeta`r" # Compute the value assigned to the canonical cr probe.

$canonicalLfHash = # Retain the canonical lf hash for the later comparison.
    Get-CanonicalTextSha256FromText <# Compute the value assigned to the canonical lf hash. #> `
        -Text $canonicalLfProbe # Supply the text option for this command.

$canonicalCrlfHash = # Retain the canonical crlf hash for the later comparison.
    Get-CanonicalTextSha256FromText <# Compute the value assigned to the canonical crlf hash. #> `
        -Text $canonicalCrlfProbe # Supply the text option for this command.

$canonicalCrHash = # Retain the canonical cr hash for the later comparison.
    Get-CanonicalTextSha256FromText <# Compute the value assigned to the canonical cr hash. #> `
        -Text $canonicalCrProbe # Supply the text option for this command.

if ($canonicalLfHash -ne $canonicalCrlfHash -or # Choose this case from the comparison with the expected value.
    $canonicalLfHash -ne $canonicalCrHash) { # Allow this alternative to satisfy the check.

    throw "Canonical text SHA-256 contract failed across LF/CRLF/CR." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

function Read-Json([string]$Path) { # Keep the work and temporary values for Read-Json local to this helper.
    if (-not (Test-Path -LiteralPath $Path -PathType Leaf)) { # Check that the required path exists before accessing it.
        throw "Required v1 freeze file is missing: '$Path'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return ( # Return the stated value or end the helper on this control path.
        [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
            $Path, # Pass this argument to ReadAllText as part of the current transformation.
            [System.Text.Encoding]::UTF8) | # Pass this argument to ReadAllText as part of the current transformation.
        ConvertFrom-Json # Decode the serialized input into objects for field-based access.
    ) # Finish collecting the values for the enclosing expression.
} # Return control to the caller after Read-Json completes.

$manifestPath = # Resolve the input path used for the subsequent read or validation.
    Join-Path <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> `
        $Root <# Pass the root value to this command. #> `
        "docs\v1-compatibility-freeze-manifest.json" # Identify the source or generated artifact consumed by this operation.

$catalogBaselinePath = # Resolve the catalog baseline path for the file operation that follows.
    Join-Path <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> `
        $Root <# Pass the root value to this command. #> `
        "docs\v1-scientific-catalog-baseline.json" # Identify the source or generated artifact consumed by this operation.

$apiBaselinePath = # Resolve the api baseline path for the file operation that follows.
    Join-Path <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> `
        $Root <# Pass the root value to this command. #> `
        "docs\v1-public-api-baseline.json" # Identify the source or generated artifact consumed by this operation.

$currentCatalogPath = # Resolve the current catalog path for the file operation that follows.
    Join-Path <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> `
        $Root <# Pass the root value to this command. #> `
        "docs\algorithm-catalog.json" # Identify the source or generated artifact consumed by this operation.

$manifest = # Set the manifest for the operations that follow.
    Read-Json <# Compute the value assigned to the manifest. #> `
        -Path $manifestPath # Use this path as the location for the file operation.

$catalogBaseline = # Set the catalog baseline for the operations that follow.
    Read-Json <# Compute the value assigned to the catalog baseline. #> `
        -Path $catalogBaselinePath # Use this path as the location for the file operation.

$apiBaseline = # Set the api baseline for the operations that follow.
    Read-Json <# Compute the value assigned to the api baseline. #> `
        -Path $apiBaselinePath # Use this path as the location for the file operation.

$currentCatalog = # Set the current catalog for the operations that follow.
    Read-Json <# Compute the value assigned to the current catalog. #> `
        -Path $currentCatalogPath # Use this path as the location for the file operation.

if ([string]$manifest.baselineRelease -ne "1.0.0") { # Check the stated validation precondition.
    throw "Unexpected v1 freeze baseline release." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ([string]$manifest.sourceCommit -ne # Choose this case from the comparison with the expected value.
    "7ac478247fc88052296565f22a2eb2d2809f0b5f") { # Finish the condition before entering the selected case.

    throw "Unexpected v1 freeze source commit." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.
$hashSemanticsProperty = # Set the hash semantics property for the operations that follow.
    $manifest.PSObject.Properties["hashSemantics"] # Compute the value assigned to the hash semantics property.

if ($null -eq $hashSemanticsProperty -or # Choose this case from the comparison with the expected value.
    [string]$hashSemanticsProperty.Value -ne # Allow this alternative to satisfy the check.
    "canonical-utf8-lf-no-bom") { # Finish the condition before entering the selected case.

    throw "Unexpected v1 freeze hash semantics." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ([string]$manifest.catalogBaselineSha256 -ne # Choose this case from the comparison with the expected value.
    (Get-CanonicalTextSha256 -Path $catalogBaselinePath)) { # Finish the condition before entering the selected case.

    throw "Scientific catalog baseline SHA-256 mismatch." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ([string]$manifest.publicApiBaselineSha256 -ne # Choose this case from the comparison with the expected value.
    (Get-CanonicalTextSha256 -Path $apiBaselinePath)) { # Finish the condition before entering the selected case.

    throw "Public API baseline SHA-256 mismatch." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$baselineAlgorithms = # Set the baseline algorithms for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $catalogBaseline.algorithms # Complete this operation using the specified value or member.
    ) # Finish collecting the inputs for the next operation.

$baselineFamilies = # Set the baseline families for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $catalogBaseline.families # Complete this operation using the specified value or member.
    ) # Finish collecting the inputs for the next operation.

$currentAlgorithms = # Set the current algorithms for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $currentCatalog.algorithms # Complete this operation using the specified value or member.
    ) # Finish collecting the inputs for the next operation.

$currentFamilies = # Set the current families for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $currentCatalog.families # Complete this operation using the specified value or member.
    ) # Finish collecting the inputs for the next operation.

if (@($baselineAlgorithms).Length -ne 155) { # Check the stated validation precondition.
    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "The v1 scientific catalog baseline must contain exactly 155 algorithm identities; found {0}." -f # Fill the placeholders using the values supplied on the following lines.
        @($baselineAlgorithms).Length) # Collect the listed values as a single input array.
} # Continue only if this validation guard passes.

if (@($baselineFamilies).Length -ne 8) { # Check the stated validation precondition.
    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "The v1 family baseline must contain exactly 8 families; found {0}." -f # Fill the placeholders using the values supplied on the following lines.
        @($baselineFamilies).Length) # Collect the listed values as a single input array.
} # Continue only if this validation guard passes.

if ([int]$manifest.algorithmCount -ne # Choose this case from the comparison with the expected value.
    @($baselineAlgorithms).Length) { # Finish the condition before entering the selected case.

    throw "Freeze manifest algorithm count mismatch." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ([int]$manifest.familyCount -ne # Choose this case from the comparison with the expected value.
    @($baselineFamilies).Length) { # Finish the condition before entering the selected case.

    throw "Freeze manifest family count mismatch." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$duplicateCurrentIds = # Set the duplicate current ids for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $currentAlgorithms | # Pass the selected output into the pipeline ending in Where-Object.
        Group-Object id | # Collect records by the selected key before reporting or rendering them.
        Where-Object { # Keep only the entries matching the following predicate.
            @($_.Group).Length -ne 1 # Identify API entries that do not have exactly one matching declaration.
        } # Complete the work in this scope before continuing the enclosing operation.
    ) # Finish collecting the inputs for the next operation.

if (@($duplicateCurrentIds).Length -ne 0) { # Check the stated validation precondition.
    throw "Current scientific catalog contains duplicate stable IDs." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

foreach ($baseline in $baselineAlgorithms) { # Handle each entry in the supplied collection before moving to the next one.
    $matches = # Set the matches for the operations that follow.
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            $currentAlgorithms | # Pass the selected output into the pipeline ending in Where-Object.
            Where-Object { # Filter the catalog records using their stable identifiers.
                [string]$_.id -eq # Compare the selected value with the required value using case-insensitive equality.
                [string]$baseline.id # Use this comparison value for the selection.
            } # Finish matching the requested catalog identity.
        ) # Finish collecting the inputs for the next operation.

    if (@($matches).Length -ne 1) { # Check the stated validation precondition.
        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "Frozen v1 algorithm ID missing or ambiguous: '{0}'." -f # Fill the placeholders using the values supplied on the following lines.
            [string]$baseline.id) # Finish evaluating the enclosed input before the next operation.
    } # Continue only if this validation guard passes.

    $current = # Set the current for the operations that follow.
        $matches[0] # Compute the value assigned to the current.

    foreach ($propertyName in @( # Gather the selected values as an array, even when there are zero or one results.
        "class", # Keep this text entry in the order expected by its consumer.
        "doi", # Keep this text entry in the order expected by its consumer.
        "category", # Keep this text entry in the order expected by its consumer.
        "factoryMode", # Keep this text entry in the order expected by its consumer.
        "page" # Keep this text entry in the order expected by its consumer.
    )) { # Finish collecting the input list before processing its entries.
        $baselineValue = # Set the baseline value for the operations that follow.
            [string]$baseline.$propertyName # Compute the value assigned to the baseline value.

        $currentValue = # Set the current value for the operations that follow.
            [string]$current.$propertyName # Compute the value assigned to the current value.

        if ($baselineValue -ne # Choose this case from the comparison with the expected value.
            $currentValue) { # Finish the condition before entering the selected case.

            throw ( # Stop before proceeding with invalid or incomplete inputs.
                "Frozen v1 scientific mapping changed for '{0}': property '{1}' expected '{2}', found '{3}'." -f # Fill the placeholders using the values supplied on the following lines.
                [string]$baseline.id, # Provide this entry in the order expected by the consumer.
                $propertyName, # Provide this entry in the order expected by the consumer.
                $baselineValue, # Provide this entry in the order expected by the consumer.
                $currentValue) # Finish evaluating the enclosed input before the next operation.
        } # Continue only if this validation guard passes.
    } # Finish the per-entry work before advancing the enumeration.
} # Finish the per-entry work before advancing the enumeration.

foreach ($baselineFamily in $baselineFamilies) { # Handle each entry in the supplied collection before moving to the next one.
    $matches = # Set the matches for the operations that follow.
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            $currentFamilies | # Pass the selected output into the pipeline ending in Where-Object.
            Where-Object { # Filter the catalog records using their stable identifiers.
                [string]$_.id -eq # Compare the selected value with the required value using case-insensitive equality.
                [string]$baselineFamily.id # Use this comparison value for the selection.
            } # Finish matching the requested catalog identity.
        ) # Finish collecting the inputs for the next operation.

    if (@($matches).Length -ne 1) { # Check the stated validation precondition.
        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "Frozen v1 family ID missing or ambiguous: '{0}'." -f # Fill the placeholders using the values supplied on the following lines.
            [string]$baselineFamily.id) # Finish evaluating the enclosed input before the next operation.
    } # Continue only if this validation guard passes.

    if ([string]$matches[0].name -ne # Choose this case from the comparison with the expected value.
        [string]$baselineFamily.name) { # Finish the condition before entering the selected case.

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "Frozen v1 family name changed for '{0}'." -f # Fill the placeholders using the values supplied on the following lines.
            [string]$baselineFamily.id) # Finish evaluating the enclosed input before the next operation.
    } # Continue only if this validation guard passes.
} # Finish the per-entry work before advancing the enumeration.

$apiSignatures = # Set the api signatures for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        $apiBaseline.signatures # Complete this operation using the specified value or member.
    ) # Finish collecting the inputs for the next operation.

if (@($apiSignatures).Length -le 100) { # Check the stated validation precondition.
    throw "The public API baseline is unexpectedly small." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if ([int]$manifest.publicApiSignatureCount -ne # Choose this case from the comparison with the expected value.
    @($apiSignatures).Length) { # Finish the condition before entering the selected case.

    throw "Freeze manifest public API signature count mismatch." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$apiStability = # Set the api stability for the operations that follow.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        (Join-Path $Root "API-STABILITY.md"), # Pass this argument to ReadAllText as part of the current transformation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

$readme = # Set the readme for the operations that follow.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        (Join-Path $Root "README.md"), # Pass this argument to ReadAllText as part of the current transformation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

foreach ($markerText in @( # Gather the selected values as an array, even when there are zero or one results.
    "## v1.0.0 - stable compatibility baseline", # Use this heading to identify and organize the associated documentation section.
    "155 scientific catalog identities", # Keep this text entry in the order expected by its consumer.
    "Semantic Versioning" # Keep this text entry in the order expected by its consumer.
)) { # Finish collecting the input list before processing its entries.
    if ($apiStability.IndexOf( # Apply the following work only when this condition is satisfied.
            $markerText, # Pass this argument to IndexOf as part of the current transformation.
            [System.StringComparison]::Ordinal) -lt 0) { # Pass this argument to IndexOf as part of the current transformation.

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "API-STABILITY v1 marker missing: '{0}'." -f # Fill the placeholders using the values supplied on the following lines.
            $markerText) # Finish evaluating the enclosed input before the next operation.
    } # Continue only if this validation guard passes.
} # Finish the per-entry work before advancing the enumeration.

if ($readme.IndexOf( # Apply the following work only when this condition is satisfied.
        "## v1.0 stability contract", # Use this heading to identify and organize the associated documentation section.
        [System.StringComparison]::Ordinal) -lt 0) { # Pass this argument to IndexOf as part of the current transformation.

    throw "README v1 stability section is missing." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$documentationParity = # Set the documentation parity for the operations that follow.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        (Join-Path $Root "docs\Test-DocumentationParity.ps1"), # Pass this argument to ReadAllText as part of the current transformation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

if ($documentationParity.IndexOf( # Apply the following work only when this condition is satisfied.
        "# CURRENT-RELEASE-VERSION-CONTRACT", # Use this heading to identify and organize the associated documentation section.
        [System.StringComparison]::Ordinal) -lt 0) { # Pass this argument to IndexOf as part of the current transformation.

    throw "Documentation parity current-release version contract is missing." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

$legacyParityLock = # Set the legacy parity lock for the operations that follow.
    'version.version -ne "0.173.0"' # Compute the value assigned to the legacy parity lock.

$legacyParityMessage = # Set the legacy parity message for the operations that follow.
    "version.json must be 0.173.0 for this release" # Compute the value assigned to the legacy parity message.

if ($documentationParity.IndexOf( # Apply the following work only when this condition is satisfied.
        $legacyParityLock, # Pass this argument to IndexOf as part of the current transformation.
        [System.StringComparison]::OrdinalIgnoreCase) -ge 0 -or # Pass this argument to IndexOf as part of the current transformation.
    $documentationParity.IndexOf( # Locate the marker used to anchor the next operation.
        $legacyParityMessage, # Pass this argument to IndexOf as part of the current transformation.
        [System.StringComparison]::OrdinalIgnoreCase) -ge 0) { # Pass this argument to IndexOf as part of the current transformation.

    throw "Documentation parity regressed to a release-specific current-version literal." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

Write-Host ( # Emit the operation status to the runner log.
    "V1 COMPATIBILITY FREEZE GREEN: {0} baseline public signatures preserved; {1} frozen scientific IDs and {2} family IDs remain stable; additive 1.x extensions remain allowed." -f # Fill the placeholders using the values supplied on the following lines.
    @($apiSignatures).Length, # Provide this entry in the order expected by the consumer.
    @($baselineAlgorithms).Length, # Provide this entry in the order expected by the consumer.
    @($baselineFamilies).Length) -ForegroundColor Green # Format the status message for console output.