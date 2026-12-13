$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.

if (Get-Command doxygen -ErrorAction SilentlyContinue) { # Apply this part of the workflow only when its input or state condition holds.
    & doxygen --version # Verify the selected executable and report its version.
    exit 0 # Report success when the required Doxygen executable is available.
} # Return to the common path after the condition-dependent work.

if (-not (Get-Command choco -ErrorAction SilentlyContinue)) { # Check the stated validation precondition.
    throw "Doxygen is missing and Chocolatey is unavailable." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

choco install doxygen.install -y --no-progress # Invoke choco with the inputs selected on this path.

if (-not (Get-Command doxygen -ErrorAction SilentlyContinue)) { # Apply this part of the workflow only when its input or state condition holds.
    $possible = # Set the possible for the operations that follow.
        Get-ChildItem "C:\ProgramData\chocolatey\lib" -Recurse -File -Filter "doxygen.exe" -ErrorAction SilentlyContinue | # Collect the matching file-system entries before applying downstream filters.
        Select-Object -First 1 # Select the properties or entries needed by the next operation.

    if ($null -eq $possible) { # Check the stated validation precondition.
        throw "Doxygen installation completed but doxygen.exe could not be found." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    $env:PATH = # Assign the result computed on the next line to the destination above.
        "$($possible.Directory.FullName);$env:PATH" # Supply the text value, expanding the interpolated fields as required.
} # Return to the common path after the condition-dependent work.

& doxygen --version # Verify the selected executable and report its version.
