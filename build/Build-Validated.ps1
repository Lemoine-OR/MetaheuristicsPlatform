[CmdletBinding()] # Expose the standard advanced-script parameter behavior for the validated build.
param( # Allow callers to select the checkout to validate.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this build script.
) # Every phase below operates on the same checkout.

$ErrorActionPreference = "Stop" # Stop on PowerShell errors before later phases run.
Set-StrictMode -Version Latest # Detect unset variables and other script mistakes early.

Push-Location $Root # Resolve relative tooling and project paths from the checkout.
try { # Guarantee restoration of the caller's working directory.
    $target = & .\tools\Get-BuildTarget.ps1 # Select the solution or fallback project using the shared resolver.

    if ($null -eq $target) { # A checkout without a buildable target cannot pass this workflow.
        throw "No build target found." # Fail before calling the SDK with an empty target.
    } # A target found by the resolver can proceed to dependency restore.

    & dotnet restore $target # Restore the dependencies required by the selected target.
    if ($LASTEXITCODE -ne 0) { throw "dotnet restore failed." } # Stop if the native restore command fails.

    & dotnet build $target -c Release --no-restore # Compile Release using the outputs of the explicit restore.
    if ($LASTEXITCODE -ne 0) { throw "dotnet build failed." } # Stop on a failed build before running tests against its output.

    & dotnet test .\tests\MetaheuristicsPlatform.Tests\MetaheuristicsPlatform.Tests.csproj -c Release --no-build # Run tests against the Release output produced above.
    if ($LASTEXITCODE -ne 0) { throw "dotnet test failed." } # Propagate a nonzero test result to the caller.

    & .\docs\Test-DocumentationParity.ps1 -Root $Root # Check that published documentation agrees with the algorithm catalog.
    & .\docs\Test-ProfessionalReadme.ps1 -Root $Root # Verify the README against the repository's presentation checks.
    & .\docs\Test-V1CompatibilityFreeze.ps1 -Root $Root # Verify the frozen version-one compatibility surface.
} # All validation phases have run when this block completes.
finally { # Restore the caller's location after success or failure.
    Pop-Location # Pop the checkout location established before the build.
} # Subsequent commands run from the location selected by the caller.
