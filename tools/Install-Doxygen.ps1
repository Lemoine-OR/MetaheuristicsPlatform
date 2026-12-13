$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.

if (Get-Command doxygen -ErrorAction SilentlyContinue) {
    & doxygen --version
    exit 0
}

if (-not (Get-Command choco -ErrorAction SilentlyContinue)) { # Check the stated validation precondition.
    throw "Doxygen is missing and Chocolatey is unavailable." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

choco install doxygen.install -y --no-progress

if (-not (Get-Command doxygen -ErrorAction SilentlyContinue)) {
    $possible =
        Get-ChildItem "C:\ProgramData\chocolatey\lib" -Recurse -File -Filter "doxygen.exe" -ErrorAction SilentlyContinue |
        Select-Object -First 1 # Select the properties or entries needed by the next operation.

    if ($null -eq $possible) { # Check the stated validation precondition.
        throw "Doxygen installation completed but doxygen.exe could not be found." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    $env:PATH =
        "$($possible.Directory.FullName);$env:PATH"
}

& doxygen --version
