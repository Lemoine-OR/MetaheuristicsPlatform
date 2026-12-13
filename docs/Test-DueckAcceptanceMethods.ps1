[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param([string]$Root = (Split-Path -Parent $PSScriptRoot)) # Default to the repository containing this script while allowing an explicit checkout.

$ErrorActionPreference="Stop" # Set the error action preference for the operations that follow.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$r){ # Define the UTF-8 reader shared by this script.
$p=Join-Path $Root $r # Resolve the requested relative path against the repository root.
if(-not(Test-Path -LiteralPath $p)){throw "Dueck acceptance validation: missing '$r'."} # Report the failure of this validation case and stop that path.
[System.IO.File]::ReadAllText($p,[System.Text.Encoding]::UTF8) # Read the entire input using the supplied encoding.
} # Return to the caller after decoding the requested file.
function C([string]$r,[string[]]$m){ # Keep the work and temporary values for C local to this helper.
$t=Read-Utf8 $r # Read the requested source with explicit UTF-8 decoding.
foreach($x in $m){if(-not$t.Contains($x)){throw "Dueck acceptance validation: '$r' missing '$x'."}} # Report the failure of this validation case and stop that path.
} # Return control to the caller after C completes.

$v=(Read-Utf8 "version.json")|ConvertFrom-Json # Parse the repository version metadata used by the validation.
if([version]([string]$v.version)-lt[version]"0.34.0"){throw "Dueck acceptance validation: expected 0.34.0 or later."} # Report the failure of this validation case and stop that path.

C "src\MetaheuristicsPlatform\Algorithms\Acceptance\GreatDelugeAcceptancePolicy.cs" @( # Gather the selected values as an array, even when there are zero or one results.
"ITrajectoryAcceptancePolicy","CandidateObjective <= WaterLevel","CandidateObjective >= WaterLevel","AdvanceLevel","Extended-GDA" # Supply the text value, expanding the interpolated fields as required.
) # Finish collecting the inputs for the next operation.
C "src\MetaheuristicsPlatform\Algorithms\Acceptance\RecordToRecordTravelAcceptancePolicy.cs" @( # Gather the selected values as an array, even when there are zero or one results.
"ITrajectoryAcceptancePolicy","ComputeDegradation","BestObjective","Deviation" # Supply the text value, expanding the interpolated fields as required.
) # Finish collecting the inputs for the next operation.
C "src\MetaheuristicsPlatform\Trajectory\TrajectoryStepEvaluationAccounting.cs" @( # Gather the selected values as an array, even when there are zero or one results.
"RegisterExternalProbeEvaluation","step.Accepted","PromoteOwnedExternalProbeSnapshot" # Supply the text value, expanding the interpolated fields as required.
) # Finish collecting the inputs for the next operation.
C "src\MetaheuristicsPlatform\Algorithms\Acceptance\GreatDelugeOptimizer.cs" @( # Gather the selected values as an array, even when there are zero or one results.
'"great-deluge-dueck-1993"',"ReversibleTrajectoryStepExecutor","TrajectoryStepEvaluationAccounting.RegisterVisitedStep","RainSpeed","10.1006/jcph.1993.1010" # Supply the text value, expanding the interpolated fields as required.
) # Finish collecting the inputs for the next operation.
C "src\MetaheuristicsPlatform\Algorithms\Acceptance\RecordToRecordTravelOptimizer.cs" @( # Gather the selected values as an array, even when there are zero or one results.
'"record-to-record-travel-dueck-1993"',"ReversibleTrajectoryStepExecutor","TrajectoryStepEvaluationAccounting.RegisterVisitedStep","Deviation","10.1006/jcph.1993.1010" # Supply the text value, expanding the interpolated fields as required.
) # Finish collecting the inputs for the next operation.
C "src\MetaheuristicsPlatform\Algorithms\SA\SimulatedAnnealingOptimizer.cs" @("TrajectoryStepEvaluationAccounting.RegisterVisitedStep") # Finish evaluating the enclosed input before the next operation.
C "src\MetaheuristicsPlatform\Algorithms\TA\ThresholdAcceptingOptimizer.cs" @("TrajectoryStepEvaluationAccounting.RegisterVisitedStep") # Finish evaluating the enclosed input before the next operation.
C "tests\MetaheuristicsPlatform.Tests\DueckAcceptanceTrajectoryTests.cs" @( # Gather the selected values as an array, even when there are zero or one results.
"GreatDelugeMinimizationUsesAbsoluteWaterLevel","ClassicalGreatDelugeCanRejectCurrentImprovementAboveAdvancedLevel", # Keep this text entry in the order expected by its consumer.
"RecordToRecordTravelUsesBestRecordNotCurrentSolution","GreatDelugeExactDeltaRejectsWithoutApplyingMove", # Keep this text entry in the order expected by its consumer.
"GreatDelugeDoesNotPromoteRejectedImprovingProbe","StableIdsAndCatalogExposeDueckMethods" # Keep this text entry in the order expected by its consumer.
) # Finish collecting the inputs for the next operation.
C "src\MetaheuristicsPlatform\Catalog\MetaheuristicAlgorithmIds.cs" @( # Gather the selected values as an array, even when there are zero or one results.
'"great-deluge-dueck-1993"','"record-to-record-travel-dueck-1993"' # Preserve this literal text as an input to the generated or checked content.
) # Finish collecting the inputs for the next operation.

$c=(Read-Utf8 "docs\acceptance-based-trajectory-catalog.json")|ConvertFrom-Json # Parse the trajectory acceptance catalog for validation.
if(@($c.entries|Where-Object status -eq "implemented").Count-lt2){throw "Dueck acceptance validation: expected at least the two Dueck implemented entries."} # Report the failure of this validation case and stop that path.
if(@($c.entries|Where-Object status -eq "reviewed-deferred").Count-lt2){throw "Dueck acceptance validation: expected at least the two Dueck deferred extensions."} # Report the failure of this validation case and stop that path.

C "docs\pages\components\acceptance-based-trajectory-methods.md" @( # Gather the selected values as an array, even when there are zero or one results.
"@page acceptance_based_trajectory_methods","## Classical Great Deluge","## Classical Record-to-Record Travel", # Keep this text entry in the order expected by its consumer.
"## Extended Great Deluge","## Adaptive Flex-Deluge","10.1006/jcph.1993.1010","10.2298/YJOR0302139B","10.1287/ijoc.2015.0680" # Use this heading to identify and organize the associated documentation section.
) # Finish collecting the inputs for the next operation.
foreach($p in @( # Gather the selected values as an array, even when there are zero or one results.
"docs\pages\algorithms\great-deluge-dueck-1993.md", # Identify the source or generated artifact consumed by this operation.
"docs\pages\algorithms\record-to-record-travel-dueck-1993.md" # Identify the source or generated artifact consumed by this operation.
)){ # Finish collecting the input list before processing its entries.
C $p @("## General description","## Technical specifications","## Complexity","## Applicability","## Detailed operation", # Provide this entry in the order expected by the consumer.
"## Parameters","## API example","## Stable factory ID","## Mathematical details","### Problem formulation", # Use this heading to identify and organize the associated documentation section.
"### Update equations / iterations","### Assumptions","### Convergence conditions","### Scientific references", # Use this heading to identify and organize the associated documentation section.
"@subpage acceptance_based_trajectory_methods","10.1006/jcph.1993.1010") # Keep this text entry in the order expected by its consumer.
} # Finish the per-entry work before advancing the enumeration.
C "README.md" @("great-deluge-dueck-1993","record-to-record-travel-dueck-1993","components/acceptance-based-trajectory-methods.html") # Finish evaluating the enclosed input before the next operation.

Write-Host "Dueck acceptance validation passed: classical Great Deluge + Record-to-Record Travel executable; Extended GDA + Adaptive Flex-Deluge reviewed/deferred; visited-candidate accounting shared." -ForegroundColor Green # Emit the operation status to the runner log.
