[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Repository = "Lemoine-OR/MetaheuristicsPlatform" # Accept the repository input used by this script or helper.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

$gh = Get-Command gh -ErrorAction SilentlyContinue
if ($null -eq $gh) { # Check the stated validation precondition.
    throw "GitHub CLI (gh) is required for repository metadata configuration." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

& gh auth status
if ($LASTEXITCODE -ne 0) { throw "GitHub CLI authentication is not ready." }

$description = "High-performance scientific C#/.NET metaheuristics with a common generic architecture, stable IDs and literature-backed documentation." # Set the description for the operations that follow.
$homepage = "https://lemoine-or.github.io/MetaheuristicsPlatform/" # Retain the homepage for rendering or validation.

& gh api --method PATCH "repos/$Repository" -f "description=$description" -f "homepage=$homepage" | Out-Null
if ($LASTEXITCODE -ne 0) { throw "Unable to update repository description/homepage." }

$topicArgs = @( # Set the topic args for the operations that follow.
    "api", "--method", "PUT", "repos/$Repository/topics",
    "-H", "Accept: application/vnd.github+json",
    "-f", "names[]=csharp",
    "-f", "names[]=dotnet",
    "-f", "names[]=metaheuristics",
    "-f", "names[]=optimization",
    "-f", "names[]=operations-research",
    "-f", "names[]=particle-swarm-optimization",
    "-f", "names[]=differential-evolution",
    "-f", "names[]=simulated-annealing",
    "-f", "names[]=tabu-search",
    "-f", "names[]=local-search"
) # Finish collecting the inputs for the next operation.
& gh @topicArgs | Out-Null
if ($LASTEXITCODE -ne 0) { throw "Unable to update repository topics." }

Write-Host "Repository metadata updated successfully." -ForegroundColor Green # Emit the operation status to the runner log.
Write-Host "Description: $description" # Emit the operation status to the runner log.
Write-Host "Homepage: $homepage" # Emit the operation status to the runner log.
Write-Host "Note: GitHub does not expose a per-repository browser favicon. Configure Social preview manually in Settings if desired." # Emit the operation status to the runner log.
