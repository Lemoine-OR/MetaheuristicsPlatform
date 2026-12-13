$ErrorActionPreference = 'Stop' # Fail installation as soon as a prerequisite fails.
$version = '1.18.0' # Use the renderer version validated against this repository's Doxyfile.
$expectedHash = 'e84f54cfd49ef06b0b16536056dbec0c496323de28abcce53a4269463de35eaf' # Verify the official Windows x64 release asset.
$archiveName = "doxygen-$version.windows.x64.bin.zip" # Select the portable package for the Windows x64 runner.
$releaseUrl = "https://github.com/doxygen/doxygen/releases/download/Release_$($version.Replace('.', '_'))/$archiveName" # Resolve the official asset for the pinned release.
$tempDirectory = $env:RUNNER_TEMP ?? [IO.Path]::GetTempPath() # Use runner storage in CI and the system temporary directory locally.
$archivePath = Join-Path $tempDirectory $archiveName # Stage the archive outside the checkout.
$installPath = Join-Path $tempDirectory "MetaheuristicsPlatform-Doxygen-$version" # Isolate this version from any renderer already installed on the runner.

Invoke-WebRequest -Uri $releaseUrl -OutFile $archivePath # Download the exact archive checked below.
$actualHash = (Get-FileHash -LiteralPath $archivePath -Algorithm SHA256).Hash # Hash the downloaded bytes before extracting them.
if ($actualHash -ne $expectedHash) { # Reject any archive that differs from the verified release asset.
    throw "Doxygen $version archive SHA-256 verification failed." # Prevent execution of files from a mismatched archive.
} # Only a verified archive reaches extraction.

Expand-Archive -LiteralPath $archivePath -DestinationPath $installPath -Force # Install the verified portable executable.
$binary = Join-Path $installPath 'doxygen.exe' # Use the executable at the root of the release archive.
$reportedVersion = & $binary --version # Confirm the renderer starts and reports the expected version.
if ($LASTEXITCODE -ne 0 -or $reportedVersion -notmatch "^$([regex]::Escape($version))(?:\s|$)") { # Treat a failed launch or mismatched release as an installation error.
    throw "Doxygen $version validation failed: $reportedVersion" # Include the observed version in the runner output.
} # Only the verified renderer is added to PATH.

$env:PATH = "$installPath$([IO.Path]::PathSeparator)$env:PATH" # Give the pinned renderer precedence within the current PowerShell process.
if ($env:GITHUB_PATH) { # Register PATH with GitHub Actions when the installer runs in CI.
    Add-Content -LiteralPath $env:GITHUB_PATH -Value $installPath -Encoding utf8 # Make the renderer available to subsequent workflow steps.
} # Local calls use the process PATH directly.

Write-Host "Doxygen $reportedVersion" # Record the version selected for documentation generation.
