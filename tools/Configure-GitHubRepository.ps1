[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Repository = "Lemoine-OR/MetaheuristicsPlatform" # Accept the repository input used by this script or helper.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

$gh = Get-Command gh -ErrorAction SilentlyContinue # Complete this operation using the specified value or member.
if ($null -eq $gh) { # Check the stated validation precondition.
    throw "GitHub CLI (gh) is required for repository metadata configuration." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

& gh auth status # Pass the configured repository operation to the GitHub CLI.
if ($LASTEXITCODE -ne 0) { throw "GitHub CLI authentication is not ready." } # Choose this case from the comparison with the expected value.

$description = "High-performance scientific C#/.NET metaheuristics with a common generic architecture, stable IDs and literature-backed documentation." # Set the description for the operations that follow.
$homepage = "https://lemoine-or.github.io/MetaheuristicsPlatform/" # Retain the homepage for rendering or validation.

& gh api --method PATCH "repos/$Repository" -f "description=$description" -f "homepage=$homepage" | Out-Null # Pass the configured repository operation to the GitHub CLI.
if ($LASTEXITCODE -ne 0) { throw "Unable to update repository description/homepage." } # Choose this case from the comparison with the expected value.

$topicArgs = @( # Set the topic args for the operations that follow.
    "api", "--method", "PUT", "repos/$Repository/topics", # Keep this text entry in the order expected by its consumer.
    "-H", "Accept: application/vnd.github+json", # Keep this text entry in the order expected by its consumer.
    "-f", "names[]=csharp", # Keep this text entry in the order expected by its consumer.
    "-f", "names[]=dotnet", # Keep this text entry in the order expected by its consumer.
    "-f", "names[]=metaheuristics", # Keep this text entry in the order expected by its consumer.
    "-f", "names[]=optimization", # Keep this text entry in the order expected by its consumer.
    "-f", "names[]=operations-research", # Keep this text entry in the order expected by its consumer.
    "-f", "names[]=particle-swarm-optimization", # Keep this text entry in the order expected by its consumer.
    "-f", "names[]=differential-evolution", # Keep this text entry in the order expected by its consumer.
    "-f", "names[]=simulated-annealing", # Keep this text entry in the order expected by its consumer.
    "-f", "names[]=tabu-search", # Keep this text entry in the order expected by its consumer.
    "-f", "names[]=local-search" # Keep this text entry in the order expected by its consumer.
) # Finish collecting the inputs for the next operation.
& gh @topicArgs | Out-Null # Pass the configured repository operation to the GitHub CLI.
if ($LASTEXITCODE -ne 0) { throw "Unable to update repository topics." } # Choose this case from the comparison with the expected value.

Write-Host "Repository metadata updated successfully." -ForegroundColor Green # Emit the operation status to the runner log.
Write-Host "Description: $description" # Emit the operation status to the runner log.
Write-Host "Homepage: $homepage" # Emit the operation status to the runner log.
Write-Host "Note: GitHub does not expose a per-repository browser favicon. Configure Social preview manually in Settings if desired." # Emit the operation status to the runner log.
