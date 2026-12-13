[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot), # Default source lookup to the repository containing the script.

    [string]$CommitId = ""
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Resolve-NativeExecutable(
    [Parameter(Mandatory = $true)]
    [string]$CommandName
) {
    $commandObjects =
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            Get-Command `
                -Name $CommandName `
                -CommandType Application `
                -All `
                -ErrorAction Stop
        ) # Finish collecting the inputs for the next operation.

    $resolvedPaths =
        New-Object System.Collections.Generic.List[string]

    foreach ($commandObject in $commandObjects) { # Handle each entry in the supplied collection before moving to the next one.
        $candidatePath = # Resolve the candidate path for the file operation that follows.
            [string]$commandObject.Path

        if ([string]::IsNullOrWhiteSpace($candidatePath)) { # Choose this path based on whether the required text is present.
            $candidatePath = # Resolve the candidate path for the file operation that follows.
                [string]$commandObject.Source
        } # Complete the actions selected by whether the required text is present.

        if ([string]::IsNullOrWhiteSpace($candidatePath)) { # Choose this path based on whether the required text is present.
            continue
        } # Complete the actions selected by whether the required text is present.

        $fullPath = # Resolve the full path for the file operation that follows.
            [System.IO.Path]::GetFullPath($candidatePath)

        if (-not [System.IO.File]::Exists($fullPath)) { # Choose this path based on the path existence check.
            continue
        } # Complete the actions selected by the path existence check.

        if ($resolvedPaths -notcontains $fullPath) { # Apply this part of the workflow only when its input or state condition holds.
            [void]$resolvedPaths.Add($fullPath)
        } # Return to the common path after the condition-dependent work.
    } # Finish the per-entry work before advancing the enumeration.

    if ($resolvedPaths.Count -eq 0) { # Check the number of matching entries before using the result.
        throw ( # Fail when the result count does not meet the contract.
            "Unable to resolve native executable '{0}' to an existing file." -f
            $CommandName)
    } # Continue only with the expected number of matches.

    return [string]$resolvedPaths[0] # Return the stated value or end the helper on this control path.
} # Return control to the caller after Resolve-NativeExecutable completes.

function Resolve-RepositoryCommit(
    [Parameter(Mandatory = $true)]
    [string]$RepositoryRoot
) {
    $gitExe =
        Resolve-NativeExecutable `
            -CommandName "git.exe"

    $gitStartInfo =
        New-Object System.Diagnostics.ProcessStartInfo

    $gitStartInfo.FileName =
        $gitExe

    $gitStartInfo.Arguments =
        "rev-parse HEAD"

    $gitStartInfo.WorkingDirectory =
        [System.IO.Path]::GetFullPath($RepositoryRoot)

    $gitStartInfo.UseShellExecute =
        $false

    $gitStartInfo.RedirectStandardOutput =
        $true

    $gitStartInfo.RedirectStandardError =
        $true

    $gitStartInfo.CreateNoWindow =
        $true

    $gitProcess =
        New-Object System.Diagnostics.Process

    $gitProcess.StartInfo =
        $gitStartInfo

    try { # Keep this operation under the cleanup that follows.
        if (-not $gitProcess.Start()) { # Check the stated validation precondition.
            throw "Unable to start git.exe for release commit proof." # Stop before proceeding with invalid or incomplete inputs.
        } # Continue only if this validation guard passes.

        $gitOutputTask =
            $gitProcess.StandardOutput.ReadToEndAsync()

        $gitErrorTask =
            $gitProcess.StandardError.ReadToEndAsync()

        $gitProcess.WaitForExit()

        $gitOutput =
            ([string]$gitOutputTask.Result).Trim()

        $gitError =
            ([string]$gitErrorTask.Result).Trim()

        if ($gitProcess.ExitCode -ne 0) { # Check the stated validation precondition.
            throw ( # Stop before proceeding with invalid or incomplete inputs.
                "Unable to prove release commit from repository root '{0}'. Exit={1}. {2}" -f
                $RepositoryRoot,
                $gitProcess.ExitCode,
                $gitError)
        } # Continue only if this validation guard passes.

        if (-not [regex]::IsMatch(
                $gitOutput,
                '^[0-9a-fA-F]{40}$')) {

            throw ( # Stop before proceeding with invalid or incomplete inputs.
                "git rev-parse HEAD returned an invalid commit id: '{0}'." -f
                $gitOutput)
        } # Continue only if this validation guard passes.

        return $gitOutput.ToLowerInvariant() # Return the stated value or end the helper on this control path.
    }
    finally {
        $gitProcess.Dispose()
    } # Finish cleanup before control returns to the caller.
} # Return control to the caller after Resolve-RepositoryCommit completes.

$rootFull =
    [System.IO.Path]::GetFullPath($Root)

$versionJson =
    Get-Content (Join-Path $rootFull "version.json") -Raw | # Load the specified input for the parsing or validation that follows.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$releaseVersion =
    [string]$versionJson.version

$tag =
    "v$releaseVersion"

$release =
    Join-Path $rootFull "Documentation\release" # Resolve the child location relative to the selected base path.

if (Test-Path $release) { # Choose this path based on the path existence check.
    Remove-Item $release -Recurse -Force
} # Complete the actions selected by the path existence check.

New-Item -ItemType Directory -Force -Path $release | Out-Null # Prepare the requested file or directory before consumers access it.

$binaryRoot = # Resolve the binary root for the file operation that follows.
    Join-Path $rootFull "src\MetaheuristicsPlatform\bin\Release\net10.0" # Resolve the child location relative to the selected base path.

if (-not (Test-Path $binaryRoot)) { # Check that the required path exists before accessing it.
    throw "Release binary directory does not exist. Run build/Build-All.ps1 first." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$binaryZip =
    Join-Path $release "MetaheuristicsPlatform-$releaseVersion-binaries.zip" # Resolve the child location relative to the selected base path.

$documentationZip =
    Join-Path $release "MetaheuristicsPlatform-$releaseVersion-documentation.zip" # Resolve the child location relative to the selected base path.

Compress-Archive `
    -Path (Join-Path $binaryRoot "*") <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Use this path as the location for the file operation. #> <# Use this path as the location for the file operation. #> <# Use this path as the location for the file operation. #> `
    -DestinationPath $binaryZip `
    -Force # Allow this operation to proceed when the expected destination already exists.

Compress-Archive `
    -Path (Join-Path $rootFull "Documentation\site\*") <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Use this path as the location for the file operation. #> <# Use this path as the location for the file operation. #> <# Use this path as the location for the file operation. #> `
    -DestinationPath $documentationZip `
    -Force # Allow this operation to proceed when the expected destination already exists.

$files = # Collect the files for the next processing step.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        Get-ChildItem $release -File # Collect the matching file-system entries before applying downstream filters.
    ) # Finish collecting the inputs for the next operation.

foreach ($file in $files) { # Process the current file before advancing the input collection.
    $hash = # Retain the hash for the later comparison.
        (Get-FileHash $file.FullName -Algorithm SHA256).Hash.ToLowerInvariant()

    "$hash  $($file.Name)" |
        Set-Content <# Write the prepared text as the destination content. #> `
            -Path "$($file.FullName).sha256" <# Use this path as the location for the file operation. #> <# Use this path as the location for the file operation. #> <# Use this path as the location for the file operation. #> `
            -Encoding utf8 # Use the selected text encoding for this transfer.
} # Complete the work for the current file before moving to the next item.

if ([string]::IsNullOrWhiteSpace($CommitId)) { # Choose this path based on whether the required text is present.
    $commit =
        Resolve-RepositoryCommit `
            -RepositoryRoot $rootFull
} # Complete the actions selected by whether the required text is present.
else {
    if (-not [regex]::IsMatch(
            $CommitId,
            '^[0-9a-fA-F]{40}$')) {

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "Prepare-ReleaseAssets CommitId must be exactly 40 hexadecimal characters; found '{0}'." -f
            $CommitId)
    } # Continue only if this validation guard passes.

    $commit =
        $CommitId.ToLowerInvariant()
}

[pscustomobject]@{
    ReleaseVersion = $releaseVersion
    BuildVersion = $releaseVersion
    Tag = $tag
    CommitId = $commit
    Prerelease = $releaseVersion.Contains("-")
} # Finish the mapping of field names to values before publishing this record or option set.
