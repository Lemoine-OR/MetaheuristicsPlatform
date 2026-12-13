$root = Split-Path -Parent $PSScriptRoot

if (Test-Path (Join-Path $root "MetaheuristicsPlatform.sln")) { # Choose this path based on the path existence check.
    return "MetaheuristicsPlatform.sln"
} # Complete the actions selected by the path existence check.

if (Test-Path (Join-Path $root "MetaheuristicsPlatform.slnx")) { # Choose this path based on the path existence check.
    return "MetaheuristicsPlatform.slnx"
} # Complete the actions selected by the path existence check.

$project =
    Get-ChildItem <# Collect the matching file-system entries before applying downstream filters. #> `
        -Path (Join-Path $root "src") <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> <# Use this path as the location for the file operation. #> <# Use this path as the location for the file operation. #> `
        -Recurse <# Include nested directories when locating inputs. #> <# Include nested directories when locating inputs. #> `
        -File <# Consider only regular files in this enumeration. #> <# Consider only regular files in this enumeration. #> `
        -Filter "*.csproj" | # Limit the enumerated inputs to files matching this filter.
    Select-Object -First 1 # Select the properties or entries needed by the next operation.

if ($null -ne $project) { # Choose this path based on whether the optional input is available.
    return $project.FullName
} # Complete the actions selected by whether the optional input is available.

return $null
