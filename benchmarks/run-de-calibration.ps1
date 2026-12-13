[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [ValidateSet( # Accept the suite input used by this script or helper.
        "VariationCrossover", # Provide this entry in the order expected by the consumer.
        "VariationShape", # Provide this entry in the order expected by the consumer.
        "EndToEnd", # Provide this entry in the order expected by the consumer.
        "All")] # Complete the type, attribute, or index expression used here.
    [string]$Suite = "VariationCrossover" # Supply the text value, expanding the interpolated fields as required.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.

$root = # Resolve the root for the file operation that follows.
    Split-Path <# Separate the requested part of the path for the next file operation. #> `
        -Parent <# Supply the parent option for this command. #> `
        $PSScriptRoot # Pass the psscript root value to this command.

$project = # Set the project for the operations that follow.
    Join-Path <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> `
        $PSScriptRoot <# Pass the psscript root value to this command. #> `
        "MetaheuristicsPlatform.Benchmarks\MetaheuristicsPlatform.Benchmarks.csproj" # Supply this input to Join-Path before the downstream operation.

$timestamp = # Set the timestamp for the operations that follow.
    Get-Date -Format "yyyyMMdd-HHmmss" # Compute the value assigned to the timestamp.

$report = # Set the report for the operations that follow.
    Join-Path <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> `
        $PSScriptRoot <# Pass the psscript root value to this command. #> `
        "Reports\DeCalibration\$timestamp" # Supply this input to Join-Path before the downstream operation.

New-Item <# Prepare the requested file or directory before consumers access it. #> `
    -ItemType Directory <# Supply the item type option for this command. #> `
    -Force <# Allow this operation to proceed when the expected destination already exists. #> `
    -Path $report | # Use this path as the location for the file operation.
    Out-Null # Discard the success output so only the operation side effect remains.

$filters = # Set the filters for the operations that follow.
    switch ($Suite) { # Compute the value assigned to the filters.
        "VariationCrossover" { # Select the commands for this explicit case.
            @("*DeVariationCrossoverBenchmarks*") # Collect the listed values as a single input array.
        } # Finish producing the outcome of this selected case.

        "VariationShape" { # Select the commands for this explicit case.
            @("*DeVariationShapeSensitivityBenchmarks*") # Collect the listed values as a single input array.
        } # Finish producing the outcome of this selected case.

        "EndToEnd" { # Select the commands for this explicit case.
            @("*DeEndToEndCalibrationBenchmarks*") # Collect the listed values as a single input array.
        } # Finish producing the outcome of this selected case.

        "All" { # Select the commands for this explicit case.
            @( # Collect these pipeline results as an explicit array, including empty and single-item results.
                "*DeVariationCrossoverBenchmarks*", # Keep this text entry in the order expected by its consumer.
                "*DeVariationShapeSensitivityBenchmarks*", # Keep this text entry in the order expected by its consumer.
                "*DeEndToEndCalibrationBenchmarks*" # Keep this text entry in the order expected by its consumer.
            ) # Finish collecting the inputs for the next operation.
        } # Finish producing the outcome of this selected case.
    } # Complete the work in this scope before continuing the enclosing operation.

Push-Location $root # Use the selected checkout as the base for relative paths in this operation.

try { # Keep this operation under the cleanup that follows.
    foreach ($filter in $filters) { # Handle each entry in the supplied collection before moving to the next one.
        dotnet run <# Invoke dotnet with the inputs selected on this path. #> `
            -c Release <# Supply the c option for this command. #> `
            --project $project <# Supply this input to dotnet before the downstream operation. #> `
            -- <# Supply the - option for this command. #> `
            --filter $filter # Supply this input to dotnet before the downstream operation.

        if ($LASTEXITCODE -ne 0) { # Check the external command status before using its output.
            throw "BenchmarkDotNet failed for filter $filter." # Propagate the failing external command as an error.
        } # Proceed only when the external command completed successfully.
    } # Finish the per-entry work before advancing the enumeration.

    $artifacts = # Set the artifacts for the operations that follow.
        Join-Path <# Resolve the path from the specified base and child location. #> <# Resolve the child location relative to the selected base path. #> `
            $root <# Pass the root value to this command. #> `
            "BenchmarkDotNet.Artifacts\results" # Supply this input to Join-Path before the downstream operation.

    if (Test-Path $artifacts) { # Choose this path based on the path existence check.
        Copy-Item <# Stage the source artifact at the destination expected by downstream consumers. #> <# Stage a copy of the input artifact for the next build or validation step. #> `
            -Path (Join-Path $artifacts "*De*") <# Resolve the path from the specified base and child location. #> <# Use this path as the location for the file operation. #> `
            -Destination $report <# Place the output in this explicit destination. #> `
            -Force <# Allow this operation to proceed when the expected destination already exists. #> `
            -ErrorAction SilentlyContinue # Supply the error action option for this command.
    } # Complete the actions selected by the path existence check.

    [System.IO.File]::WriteAllText( # Write the complete generated content to its destination.
        (Join-Path $report "machine.txt"), # Pass this argument to WriteAllText as part of the current transformation.
        # The following notes describe lines inside the literal template.
        # Template line 1. Report this labeled configuration or environment value in the generated output.
        # Template line 2. Report this labeled configuration or environment value in the generated output.
        # Template line 3. Report this labeled configuration or environment value in the generated output.
        # Template line 4. Report this labeled configuration or environment value in the generated output.
        # Template line 5. Report this labeled configuration or environment value in the generated output.
        # Template line 0. Start the literal template consumed by the page or report generator.
        @"
Date: $(Get-Date -Format o)
Suite: $Suite
OS: $([System.Runtime.InteropServices.RuntimeInformation]::OSDescription)
Framework: $([System.Runtime.InteropServices.RuntimeInformation]::FrameworkDescription)
Processors: $([Environment]::ProcessorCount)
"@, # Close the literal result entry before supplying the next array item.
        [System.Text.UTF8Encoding]::new($false)) # Run the new operation using the supplied arguments.

    Write-Host "" # Emit the operation status to the runner log.
    Write-Host "DE calibration completed." -ForegroundColor Green # Emit the operation status to the runner log.
    Write-Host "Report: $report" # Emit the operation status to the runner log.
} # Finish this protected step before applying the associated handlers.
finally { # Run cleanup after either success or failure.
    Pop-Location # Restore the calling location after the checkout-scoped operation.
} # Finish cleanup before control returns to the caller.