[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [ValidateSet("Parallel", "Crossover", "Shape", "Objective", "Social", "All")]
    [string]$Suite = "Parallel"
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

$root = Resolve-Path (Join-Path $PSScriptRoot "..") # Resolve the root for the file operation that follows.
$project = Join-Path $PSScriptRoot "MetaheuristicsPlatform.Benchmarks\MetaheuristicsPlatform.Benchmarks.csproj"

if (-not (Test-Path $project)) { # Check that the required path exists before accessing it.
    throw "Benchmark project not found: $project" # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$timestamp = Get-Date -Format "yyyyMMdd-HHmmss"
$reportRoot = Join-Path $PSScriptRoot "Reports\PsoCalibration\$timestamp" # Resolve the report root for the file operation that follows.
New-Item -ItemType Directory -Force -Path $reportRoot | Out-Null # Prepare the requested file or directory before consumers access it.

Push-Location $root # Use the selected checkout as the base for relative paths in this operation.

try { # Keep this operation under the cleanup that follows.
    Write-Host "" # Emit the operation status to the runner log.
    Write-Host "=== BUILD RELEASE ===" -ForegroundColor Cyan # Emit the operation status to the runner log.
    & dotnet build "MetaheuristicsPlatform.sln" -c Release
    if ($LASTEXITCODE -ne 0) { # Check the external command status before using its output.
        throw "Release build failed." # Propagate the failing external command as an error.
    } # Proceed only when the external command completed successfully.

    $filters = switch ($Suite) {
        "Parallel" {
            @("*PsoParallelCalibrationBenchmarks*")
        }
        "Crossover" {
            @("*PsoParallelCrossoverBenchmarks*")
        }
        "Shape" {
            @("*PsoParallelShapeSensitivityBenchmarks*")
        }
        "Objective" {
            @("*PsoObjectiveCostCalibrationBenchmarks*")
        }
        "Social" {
            @("*PsoSocialTopologyCalibrationBenchmarks*")
        }
        "All" {
            @( # Collect these pipeline results as an explicit array, including empty and single-item results.
                "*PsoParallelCalibrationBenchmarks*",
                "*PsoParallelCrossoverBenchmarks*",
                "*PsoParallelShapeSensitivityBenchmarks*",
                "*PsoObjectiveCostCalibrationBenchmarks*",
                "*PsoSocialTopologyCalibrationBenchmarks*"
            ) # Finish collecting the inputs for the next operation.
        }
    }

    foreach ($filter in $filters) { # Handle each entry in the supplied collection before moving to the next one.
        Write-Host "" # Emit the operation status to the runner log.
        Write-Host "=== BENCHMARK $filter ===" -ForegroundColor Cyan # Emit the operation status to the runner log.

        & dotnet run `
            -c Release `
            --no-build `
            --project $project `
            -- `
            --filter $filter

        if ($LASTEXITCODE -ne 0) { # Check the external command status before using its output.
            throw "BenchmarkDotNet failed for filter $filter." # Propagate the failing external command as an error.
        } # Proceed only when the external command completed successfully.
    } # Finish the per-entry work before advancing the enumeration.

    $artifactRoot = Join-Path $root "BenchmarkDotNet.Artifacts" # Resolve the artifact root for the file operation that follows.

    if (Test-Path $artifactRoot) { # Choose this path based on the path existence check.
        Copy-Item <# Stage the source artifact at the destination expected by downstream consumers. #> <# Stage a copy of the input artifact for the next build or validation step. #> <# Stage a copy of the input artifact for the next build or validation step. #> <# Stage a copy of the input artifact for the next build or validation step. #> <# Stage a copy of the input artifact for the next build or validation step. #> `
            $artifactRoot `
            (Join-Path $reportRoot "BenchmarkDotNet.Artifacts") <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> `
            -Recurse <# Include nested directories when locating inputs. #> <# Include nested directories when locating inputs. #> <# Include nested directories when locating inputs. #> `
            -Force # Allow this operation to proceed when the expected destination already exists.
    } # Complete the actions selected by the path existence check.

    $dotnetSdk = (& dotnet --version | Select-Object -First 1).Trim()

    $machineInfo = @()
    $machineInfo += "Timestamp: $(Get-Date -Format o)"
    $machineInfo += "Computer: $env:COMPUTERNAME"
    $machineInfo += "OS: $([System.Environment]::OSVersion.VersionString)"
    $machineInfo += "ProcessorCount: $([System.Environment]::ProcessorCount)"
    $machineInfo += "EnvironmentRuntimeVersion: $([System.Environment]::Version)"
    $machineInfo += "DotnetSdk: $dotnetSdk"
    $machineInfo += "PowerShell: $($PSVersionTable.PSVersion)"
    $machineInfo += "Architecture: $env:PROCESSOR_ARCHITECTURE"

    $machineInfo |
        Set-Content <# Write the prepared text as the destination content. #> `
            (Join-Path $reportRoot "machine-info.txt") <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> `
            -Encoding utf8 # Use the selected text encoding for this transfer.

    Write-Host "" # Emit the operation status to the runner log.
    Write-Host "Calibration completed." -ForegroundColor Green # Emit the operation status to the runner log.
    Write-Host "Report: $reportRoot" # Emit the operation status to the runner log.
}
finally {
    Pop-Location # Restore the calling location after the checkout-scoped operation.
} # Finish cleanup before control returns to the caller.