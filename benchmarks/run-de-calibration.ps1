[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [ValidateSet(
        "VariationCrossover",
        "VariationShape",
        "EndToEnd",
        "All")]
    [string]$Suite = "VariationCrossover"
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.

$root = # Resolve the root for the file operation that follows.
    Split-Path <# Separate the requested part of the path for the next file operation. #> <# Separate the requested part of the path for the next file operation. #> `
        -Parent `
        $PSScriptRoot

$project =
    Join-Path <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> `
        $PSScriptRoot `
        "MetaheuristicsPlatform.Benchmarks\MetaheuristicsPlatform.Benchmarks.csproj"

$timestamp =
    Get-Date -Format "yyyyMMdd-HHmmss"

$report =
    Join-Path <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> `
        $PSScriptRoot `
        "Reports\DeCalibration\$timestamp"

New-Item <# Prepare the requested file or directory before consumers access it. #> <# Prepare the requested file or directory before consumers access it. #> `
    -ItemType Directory `
    -Force <# Allow this operation to proceed when the expected destination already exists. #> <# Allow this operation to proceed when the expected destination already exists. #> <# Allow this operation to proceed when the expected destination already exists. #> `
    -Path $report | # Use this path as the location for the file operation.
    Out-Null # Discard the success output so only the operation side effect remains.

$filters =
    switch ($Suite) {
        "VariationCrossover" {
            @("*DeVariationCrossoverBenchmarks*")
        }

        "VariationShape" {
            @("*DeVariationShapeSensitivityBenchmarks*")
        }

        "EndToEnd" {
            @("*DeEndToEndCalibrationBenchmarks*")
        }

        "All" {
            @( # Collect these pipeline results as an explicit array, including empty and single-item results.
                "*DeVariationCrossoverBenchmarks*",
                "*DeVariationShapeSensitivityBenchmarks*",
                "*DeEndToEndCalibrationBenchmarks*"
            ) # Finish collecting the inputs for the next operation.
        }
    }

Push-Location $root # Use the selected checkout as the base for relative paths in this operation.

try { # Keep this operation under the cleanup that follows.
    foreach ($filter in $filters) { # Handle each entry in the supplied collection before moving to the next one.
        dotnet run `
            -c Release `
            --project $project `
            -- `
            --filter $filter

        if ($LASTEXITCODE -ne 0) { # Check the external command status before using its output.
            throw "BenchmarkDotNet failed for filter $filter." # Propagate the failing external command as an error.
        } # Proceed only when the external command completed successfully.
    } # Finish the per-entry work before advancing the enumeration.

    $artifacts =
        Join-Path <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> <# Resolve the child location relative to the selected base path. #> `
            $root `
            "BenchmarkDotNet.Artifacts\results"

    if (Test-Path $artifacts) { # Choose this path based on the path existence check.
        Copy-Item <# Stage the source artifact at the destination expected by downstream consumers. #> <# Stage a copy of the input artifact for the next build or validation step. #> <# Stage a copy of the input artifact for the next build or validation step. #> <# Stage a copy of the input artifact for the next build or validation step. #> <# Stage a copy of the input artifact for the next build or validation step. #> `
            -Path (Join-Path $artifacts "*De*") <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Use this path as the location for the file operation. #> <# Use this path as the location for the file operation. #> <# Use this path as the location for the file operation. #> `
            -Destination $report <# Place the output in this explicit destination. #> <# Place the output in this explicit destination. #> <# Place the output in this explicit destination. #> `
            -Force <# Allow this operation to proceed when the expected destination already exists. #> <# Allow this operation to proceed when the expected destination already exists. #> <# Allow this operation to proceed when the expected destination already exists. #> `
            -ErrorAction SilentlyContinue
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
        [System.Text.UTF8Encoding]::new($false))

    Write-Host "" # Emit the operation status to the runner log.
    Write-Host "DE calibration completed." -ForegroundColor Green # Emit the operation status to the runner log.
    Write-Host "Report: $report" # Emit the operation status to the runner log.
}
finally {
    Pop-Location # Restore the calling location after the checkout-scoped operation.
} # Finish cleanup before control returns to the caller.