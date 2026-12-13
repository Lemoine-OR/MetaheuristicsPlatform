[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot), # Default source lookup to the repository containing the script.

    [string]$CommitId = "" # Accept the commit id input used by this script or helper.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Resolve-NativeExecutable( # Declare the inputs for the Resolve-NativeExecutable helper.
    [Parameter(Mandatory = $true)] # Complete the type, attribute, or index expression used here.
    [string]$CommandName # Declare the command name input and its type.
) { # Begin the scoped work associated with the preceding operation.
    $commandObjects = # Set the command objects for the operations that follow.
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            Get-Command <# Invoke Get-Command with the inputs selected on this path. #> `
                -Name $CommandName <# Supply the name option for this command. #> `
                -CommandType Application <# Supply the command type option for this command. #> `
                -All <# Supply the all option for this command. #> `
                -ErrorAction Stop # Supply the error action option for this command.
        ) # Finish collecting the inputs for the next operation.

    $resolvedPaths = # Set the resolved paths for the operations that follow.
        New-Object System.Collections.Generic.List[string] # Compute the value assigned to the resolved paths.

    foreach ($commandObject in $commandObjects) { # Handle each entry in the supplied collection before moving to the next one.
        $candidatePath = # Resolve the candidate path for the file operation that follows.
            [string]$commandObject.Path # Compute the value assigned to the candidate path.

        if ([string]::IsNullOrWhiteSpace($candidatePath)) { # Choose this path based on whether the required text is present.
            $candidatePath = # Resolve the candidate path for the file operation that follows.
                [string]$commandObject.Source # Compute the value assigned to the candidate path.
        } # Complete the actions selected by whether the required text is present.

        if ([string]::IsNullOrWhiteSpace($candidatePath)) { # Choose this path based on whether the required text is present.
            continue # Skip the remainder of this iteration and advance to the next entry.
        } # Complete the actions selected by whether the required text is present.

        $fullPath = # Resolve the full path for the file operation that follows.
            [System.IO.Path]::GetFullPath($candidatePath) # Compute the value assigned to the full path.

        if (-not [System.IO.File]::Exists($fullPath)) { # Choose this path based on the path existence check.
            continue # Skip the remainder of this iteration and advance to the next entry.
        } # Complete the actions selected by the path existence check.

        if ($resolvedPaths -notcontains $fullPath) { # Apply this part of the workflow only when its input or state condition holds.
            [void]$resolvedPaths.Add($fullPath) # Finish evaluating the enclosed input before the next operation.
        } # Return to the common path after the condition-dependent work.
    } # Finish the per-entry work before advancing the enumeration.

    if ($resolvedPaths.Count -eq 0) { # Check the number of matching entries before using the result.
        throw ( # Fail when the result count does not meet the contract.
            "Unable to resolve native executable '{0}' to an existing file." -f # Fill the placeholders using the values supplied on the following lines.
            $CommandName) # Finish evaluating the enclosed input before the next operation.
    } # Continue only with the expected number of matches.

    return [string]$resolvedPaths[0] # Return the stated value or end the helper on this control path.
} # Return control to the caller after Resolve-NativeExecutable completes.

function Resolve-RepositoryCommit( # Declare the inputs for the Resolve-RepositoryCommit helper.
    [Parameter(Mandatory = $true)] # Complete the type, attribute, or index expression used here.
    [string]$RepositoryRoot # Declare the repository root input and its type.
) { # Begin the scoped work associated with the preceding operation.
    $gitExe = # Set the git exe for the operations that follow.
        Resolve-NativeExecutable <# Compute the value assigned to the git exe. #> `
            -CommandName "git.exe" # Supply the command name option for this command.

    $gitStartInfo = # Set the git start info for the operations that follow.
        New-Object System.Diagnostics.ProcessStartInfo # Compute the value assigned to the git start info.

    $gitStartInfo.FileName = # Assign the result computed on the next line to the destination above.
        $gitExe # Supply the gitExe value to the operation started above.

    $gitStartInfo.Arguments = # Assign the result computed on the next line to the destination above.
        "rev-parse HEAD" # Supply the text value, expanding the interpolated fields as required.

    $gitStartInfo.WorkingDirectory = # Assign the result computed on the next line to the destination above.
        [System.IO.Path]::GetFullPath($RepositoryRoot) # Run the GetFullPath operation using the supplied arguments.

    $gitStartInfo.UseShellExecute = # Assign the result computed on the next line to the destination above.
        $false # Supply the false value to the operation started above.

    $gitStartInfo.RedirectStandardOutput = # Assign the result computed on the next line to the destination above.
        $true # Supply the true value to the operation started above.

    $gitStartInfo.RedirectStandardError = # Assign the result computed on the next line to the destination above.
        $true # Supply the true value to the operation started above.

    $gitStartInfo.CreateNoWindow = # Assign the result computed on the next line to the destination above.
        $true # Supply the true value to the operation started above.

    $gitProcess = # Set the git process for the operations that follow.
        New-Object System.Diagnostics.Process # Compute the value assigned to the git process.

    $gitProcess.StartInfo = # Assign the result computed on the next line to the destination above.
        $gitStartInfo # Supply the gitStartInfo value to the operation started above.

    try { # Keep this operation under the cleanup that follows.
        if (-not $gitProcess.Start()) { # Check the stated validation precondition.
            throw "Unable to start git.exe for release commit proof." # Stop before proceeding with invalid or incomplete inputs.
        } # Continue only if this validation guard passes.

        $gitOutputTask = # Set the git output task for the operations that follow.
            $gitProcess.StandardOutput.ReadToEndAsync() # Compute the value assigned to the git output task.

        $gitErrorTask = # Set the git error task for the operations that follow.
            $gitProcess.StandardError.ReadToEndAsync() # Compute the value assigned to the git error task.

        $gitProcess.WaitForExit() # Run the WaitForExit operation using the supplied arguments.

        $gitOutput = # Set the git output for the operations that follow.
            ([string]$gitOutputTask.Result).Trim() # Compute the value assigned to the git output.

        $gitError = # Set the git error for the operations that follow.
            ([string]$gitErrorTask.Result).Trim() # Compute the value assigned to the git error.

        if ($gitProcess.ExitCode -ne 0) { # Check the stated validation precondition.
            throw ( # Stop before proceeding with invalid or incomplete inputs.
                "Unable to prove release commit from repository root '{0}'. Exit={1}. {2}" -f # Fill the placeholders using the values supplied on the following lines.
                $RepositoryRoot, # Provide this entry in the order expected by the consumer.
                $gitProcess.ExitCode, # Provide this entry in the order expected by the consumer.
                $gitError) # Finish evaluating the enclosed input before the next operation.
        } # Continue only if this validation guard passes.

        if (-not [regex]::IsMatch( # Apply the following work only when this condition is satisfied.
                $gitOutput, # Pass this argument to IsMatch as part of the current transformation.
                '^[0-9a-fA-F]{40}$')) { # Pass this argument to IsMatch as part of the current transformation.

            throw ( # Stop before proceeding with invalid or incomplete inputs.
                "git rev-parse HEAD returned an invalid commit id: '{0}'." -f # Fill the placeholders using the values supplied on the following lines.
                $gitOutput) # Finish evaluating the enclosed input before the next operation.
        } # Continue only if this validation guard passes.

        return $gitOutput.ToLowerInvariant() # Return the stated value or end the helper on this control path.
    } # Finish this protected step before applying the associated handlers.
    finally { # Run cleanup after either success or failure.
        $gitProcess.Dispose() # Run the Dispose operation using the supplied arguments.
    } # Finish cleanup before control returns to the caller.
} # Return control to the caller after Resolve-RepositoryCommit completes.

$rootFull = # Set the root full for the operations that follow.
    [System.IO.Path]::GetFullPath($Root) # Compute the value assigned to the root full.

$versionJson = # Set the version json for the operations that follow.
    Get-Content (Join-Path $rootFull "version.json") -Raw | # Load the specified input for the parsing or validation that follows.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$releaseVersion = # Set the release version for the operations that follow.
    [string]$versionJson.version # Compute the value assigned to the release version.

$tag = # Set the tag for the operations that follow.
    "v$releaseVersion" # Compute the value assigned to the tag.

$release = # Set the release for the operations that follow.
    Join-Path $rootFull "Documentation\release" # Resolve the child location relative to the selected base path.

if (Test-Path $release) { # Choose this path based on the path existence check.
    Remove-Item $release -Recurse -Force # Remove the selected generated item as part of this script operation.
} # Complete the actions selected by the path existence check.

New-Item -ItemType Directory -Force -Path $release | Out-Null # Prepare the requested file or directory before consumers access it.

$binaryRoot = # Resolve the binary root for the file operation that follows.
    Join-Path $rootFull "src\MetaheuristicsPlatform\bin\Release\net10.0" # Resolve the child location relative to the selected base path.

if (-not (Test-Path $binaryRoot)) { # Check that the required path exists before accessing it.
    throw "Release binary directory does not exist. Run build/Build-All.ps1 first." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$binaryZip = # Set the binary zip for the operations that follow.
    Join-Path $release "MetaheuristicsPlatform-$releaseVersion-binaries.zip" # Resolve the child location relative to the selected base path.

$documentationZip = # Set the documentation zip for the operations that follow.
    Join-Path $release "MetaheuristicsPlatform-$releaseVersion-documentation.zip" # Resolve the child location relative to the selected base path.

Compress-Archive <# Invoke Compress-Archive with the inputs selected on this path. #> `
    -Path (Join-Path $binaryRoot "*") <# Resolve the path from the specified base and child location. #> <# Use this path as the location for the file operation. #> `
    -DestinationPath $binaryZip <# Supply the destination path option for this command. #> `
    -Force # Allow this operation to proceed when the expected destination already exists.

Compress-Archive <# Invoke Compress-Archive with the inputs selected on this path. #> `
    -Path (Join-Path $rootFull "Documentation\site\*") <# Resolve the path from the specified base and child location. #> <# Use this path as the location for the file operation. #> `
    -DestinationPath $documentationZip <# Supply the destination path option for this command. #> `
    -Force # Allow this operation to proceed when the expected destination already exists.

$files = # Collect the files for the next processing step.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        Get-ChildItem $release -File # Collect the matching file-system entries before applying downstream filters.
    ) # Finish collecting the inputs for the next operation.

foreach ($file in $files) { # Process the current file before advancing the input collection.
    $hash = # Retain the hash for the later comparison.
        (Get-FileHash $file.FullName -Algorithm SHA256).Hash.ToLowerInvariant() # Compute the value assigned to the hash.

    "$hash  $($file.Name)" | # Pass the selected output into the pipeline ending in Set-Content.
        Set-Content <# Write the prepared text as the destination content. #> `
            -Path "$($file.FullName).sha256" <# Use this path as the location for the file operation. #> `
            -Encoding utf8 # Use the selected text encoding for this transfer.
} # Complete the work for the current file before moving to the next item.

if ([string]::IsNullOrWhiteSpace($CommitId)) { # Choose this path based on whether the required text is present.
    $commit = # Set the commit for the operations that follow.
        Resolve-RepositoryCommit <# Compute the value assigned to the commit. #> `
            -RepositoryRoot $rootFull # Supply the repository root option for this command.
} # Complete the actions selected by whether the required text is present.
else { # Use the fallback path when none of the preceding conditions holds.
    if (-not [regex]::IsMatch( # Apply the following work only when this condition is satisfied.
            $CommitId, # Pass this argument to IsMatch as part of the current transformation.
            '^[0-9a-fA-F]{40}$')) { # Pass this argument to IsMatch as part of the current transformation.

        throw ( # Stop before proceeding with invalid or incomplete inputs.
            "Prepare-ReleaseAssets CommitId must be exactly 40 hexadecimal characters; found '{0}'." -f # Fill the placeholders using the values supplied on the following lines.
            $CommitId) # Finish evaluating the enclosed input before the next operation.
    } # Continue only if this validation guard passes.

    $commit = # Set the commit for the operations that follow.
        $CommitId.ToLowerInvariant() # Compute the value assigned to the commit.
} # Finish the condition-dependent work before resuming the surrounding operation.

[pscustomobject]@{ # Collect the named fields for the record or options supplied below.
    ReleaseVersion = $releaseVersion # Supply the release version field for the record or options passed downstream.
    BuildVersion = $releaseVersion # Supply the build version field for the record or options passed downstream.
    Tag = $tag # Supply the tag field for the record or options passed downstream.
    CommitId = $commit # Supply the commit id field for the record or options passed downstream.
    Prerelease = $releaseVersion.Contains("-") # Supply the prerelease field for the record or options passed downstream.
} # Finish the mapping of field names to values before publishing this record or option set.
