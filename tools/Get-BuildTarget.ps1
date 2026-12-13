$root = Split-Path -Parent $PSScriptRoot

if (Test-Path (Join-Path $root "MetaheuristicsPlatform.sln")) { # Choose this path based on the path existence check.
    return "MetaheuristicsPlatform.sln"
} # Complete the actions selected by the path existence check.

if (Test-Path (Join-Path $root "MetaheuristicsPlatform.slnx")) { # Choose this path based on the path existence check.
    return "MetaheuristicsPlatform.slnx"
} # Complete the actions selected by the path existence check.

$project =
    Get-ChildItem `
        -Path (Join-Path $root "src") <# Resolve the path from the specified base and child location. #> <# Resolve the path from the specified base and child location. #> `
        -Recurse `
        -File `
        -Filter "*.csproj" |
    Select-Object -First 1 # Select the properties or entries needed by the next operation.

if ($null -ne $project) { # Choose this path based on whether the optional input is available.
    return $project.FullName
} # Complete the actions selected by whether the optional input is available.

return $null
