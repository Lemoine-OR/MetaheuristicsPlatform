[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [ValidateSet( # Accept the suite input used by this script or helper.
        "VariationCrossover",
        "VariationShape",
        "EndToEnd",
        "All")]
    [string]$Suite = "VariationCrossover"
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.

$root = # Resolve the root for the file operation that follows.
    Split-Path <# Separate the requested part of the path for the next file operation. #> <# Separate the requested part of the path for the next file operation. #> <# Separate the requested part of the path for the next file operation. #> <# Separate the requested part of the path for the next file operation. #> `
        -Parent <# Supply the parent option for this command. #> <# Supply the parent option for this command. #> `
        $PSScriptRoot # Pass the psscript root value to this command.

$project = # Set the project for the operations that follow.
    Join-Path <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> `
        $PSScriptRoot <# Pass the psscript root value to this command. #> <# Pass the psscript root value to this command. #> `
        "MetaheuristicsPlatform.Benchmarks\MetaheuristicsPlatform.Benchmarks.csproj"

$timestamp = # Set the timestamp for the operations that follow.
    Get-Date -Format "yyyyMMdd-HHmmss" # Compute the value assigned to the timestamp.

$report = # Set the report for the operations that follow.
    Join-Path <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> `
        $PSScriptRoot <# Pass the psscript root value to this command. #> <# Pass the psscript root value to this command. #> `
        "Reports\DeCalibration\$timestamp"

New-Item <# Prepare the requested file or directory before consumers access it. #> <# Prepare the requested file or directory before consumers access it. #> <# Prepare the requested file or directory before consumers access it. #> <# Prepare the requested file or directory before consumers access it. #> `
    -ItemType Directory <# Supply the item type option for this command. #> <# Supply the item type option for this command. #> `
    -Force <# Allow this operation to proceed when the expected destination already exists. #> <# Allow this operation to proceed when the expected destination already exists. #> <# Allow this operation to proceed when the expected destination already exists. #> <# Allow this operation to proceed when the expected destination already exists. #> <# Allow this operation to proceed when the expected destination already exists. #> `
    -Path $report | # Use this path as the location for the file operation.
    Out-Null # Discard the success output so only the operation side effect remains.

$filters = # Set the filters for the operations that follow.
    switch ($Suite) { # Compute the value assigned to the filters.
        "VariationCrossover" {
            @("*DeVariationCrossoverBenchmarks*")
        } # Finish producing the outcome of this selected case.

        "VariationShape" {
            @("*DeVariationShapeSensitivityBenchmarks*")
        } # Finish producing the outcome of this selected case.

        "EndToEnd" {
            @("*DeEndToEndCalibrationBenchmarks*")
        } # Finish producing the outcome of this selected case.

        "All" {
            @( # Collect these pipeline results as an explicit array, including empty and single-item results.
                "*DeVariationCrossoverBenchmarks*",
                "*DeVariationShapeSensitivityBenchmarks*",
                "*DeEndToEndCalibrationBenchmarks*"
            ) # Finish collecting the inputs for the next operation.
        } # Finish producing the outcome of this selected case.
    }

Push-Location $root # Use the selected checkout as the base for relative paths in this operation.

try { # Keep this operation under the cleanup that follows.
    foreach ($filter in $filters) { # Handle each entry in the supplied collection before moving to the next one.
        dotnet run <# Invoke dotnet with the inputs selected on this path. #> <# Invoke dotnet with the inputs selected on this path. #> `
            -c Release <# Supply the c option for this command. #> <# Supply the c option for this command. #> `
            --project $project `
            -- <# Supply the - option for this command. #> <# Supply the - option for this command. #> `
            --filter $filter

        if ($LASTEXITCODE -ne 0) { # Check the external command status before using its output.
            throw "BenchmarkDotNet failed for filter $filter." # Propagate the failing external command as an error.
        } # Proceed only when the external command completed successfully.
    } # Finish the per-entry work before advancing the enumeration.

    $artifacts = # Set the artifacts for the operations that follow.
        Join-Path <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> `
            $root <# Pass the root value to this command. #> <# Pass the root value to this command. #> `
            "BenchmarkDotNet.Artifacts\results"

    if (Test-Path $artifacts) { # Choose this path based on the path existence check.
        Copy-Item <# Stage the source artifact at the destination expected by downstream consumers. #> <# Stage a copy of the input artifact for the next build or validation step. #> <# Stage a copy of the input artifact for the next build or validation step. #> <# Stage a copy of the input artifact for the next build or validation step. #> <# Stage a copy of the input artifact for the next build or validation step. #> <# Stage a copy of the input artifact for the next build or validation step. #> <# Stage a copy of the input artifact for the next build or validation step. #> `
            -Path (Join-Path $artifacts "*De*") <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Use this path as the location for the file operation. #> <# Use this path as the location for the file operation. #> <# Use this path as the location for the file operation. #> <# Use this path as the location for the file operation. #> <# Use this path as the location for the file operation. #> `
            -Destination $report <# Place the output in this explicit destination. #> <# Place the output in this explicit destination. #> <# Place the output in this explicit destination. #> <# Place the output in this explicit destination. #> <# Place the output in this explicit destination. #> `
            -Force <# Allow this operation to proceed when the expected destination already exists. #> <# Allow this operation to proceed when the expected destination already exists. #> <# Allow this operation to proceed when the expected destination already exists. #> <# Allow this operation to proceed when the expected destination already exists. #> <# Allow this operation to proceed when the expected destination already exists. #> `
            -ErrorAction SilentlyContinue # Supply the error action option for this command.
    } # Complete the actions selected by the path existence check.

    [System.IO.File]::WriteAllText( # Write the complete generated content to its destination.
        (Join-Path $report "machine.txt"),
        @"
Date: $(Get-Date -Format o)
Suite: $Suite
OS: $([System.Runtime.InteropServices.RuntimeInformation]::OSDescription)
Framework: $([System.Runtime.InteropServices.RuntimeInformation]::FrameworkDescription)
Processors: $([Environment]::ProcessorCount)
"@,
        [System.Text.UTF8Encoding]::new($false)) # Run the new operation using the supplied arguments.

    Write-Host "" # Emit the operation status to the runner log.
    Write-Host "DE calibration completed." -ForegroundColor Green # Emit the operation status to the runner log.
    Write-Host "Report: $report" # Emit the operation status to the runner log.
} # Finish this protected step before applying the associated handlers.
finally {
    Pop-Location # Restore the calling location after the checkout-scoped operation.
} # Finish cleanup before control returns to the caller.