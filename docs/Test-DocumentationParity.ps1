[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

$catalogPath = # Resolve the catalog path before reading its records.
    Join-Path $Root "docs\algorithm-catalog.json" # Resolve the catalog relative to this checkout.

if (-not (Test-Path $catalogPath)) { # Check that the required path exists before accessing it.
    throw "Missing docs/algorithm-catalog.json." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    [System.IO.File]::ReadAllText($catalogPath, [System.Text.Encoding]::UTF8) | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$algorithms = @($catalog.algorithms) # Set the algorithms for the operations that follow.
$families = @($catalog.families) # Set the families for the operations that follow.

& (Join-Path $Root "docs\Test-KernelPumpMatheuristic.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-CmsaMatheuristic.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-ProximitySearchMatheuristic.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-RensMatheuristic.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-MipAdaptiveLargeNeighborhoodSearch.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-KernelSearchMatheuristic.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-DinsMatheuristic.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-ImprovedFeasibilityPump.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-GeneralMipFeasibilityPump.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-FeasibilityPumpMatheuristic.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-RinsMatheuristic.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-LocalBranchingMatheuristic.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-FuzzyAdaptiveLateAcceptanceHyperHeuristic.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-LateAcceptanceCrossDomainHyperHeuristic.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-IlsBanditHyperHeuristic.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-ReinforcementLearningGreatDelugeHyperHeuristic.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-FrrmabHyperHeuristic.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-BanditAosHyperHeuristic.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-ExtremeValueMabHyperHeuristic.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-DynamicMabHyperHeuristic.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-LateAcceptanceHyperHeuristic.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-GraphBasedHyperHeuristic.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-CaseBasedHyperHeuristic.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-TabuSearchHyperHeuristic.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-AdaptiveRestrictedTournamentGa.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-FuzzyClusteringNichingGa.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-DynamicNicheSharingGa.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-BiobjectiveMultimodalEa.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-LocallyInformedPso.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-NeighborhoodMutationDe.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-AdaptiveNichingPso.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-VectorNichePso.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-SpeciesBasedPso.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-CrowdingDe.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-SpeciesConservingGa.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-ClearingGa.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-InfeasibilityDrivenEa.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-EnsembleConstraintHandling.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-HomomorphousMappingEa.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-GenocopIII.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-EpsilonConstrainedDe.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-TessemaYenPenaltyGa.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-AdaptivePenaltyGa.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-HomaifarPenaltyGa.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-JoinesHouckPenaltyGa.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-DominanceTournamentGa.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-StochasticRankingEs.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-DebConstraintGa.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-Vaea.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-Knea.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-ThetaDea.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-Moeadd.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-TwoArch2.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-Hype.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-MoeadDe.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-MoCmaEs.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-Grea.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-Nsga.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-Spea2.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-Spea.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-Rvea.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-SmsEmoa.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-NsgaIII.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-Smpso.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-Mopso.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-Moead.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-Ibea.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-PesaII.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-Paes.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-NsgaII.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-SpeciesBasedParticleSwarm.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-StandardParticleSwarm2007.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-CooperativeParticleSwarm.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-ComprehensiveLearningParticleSwarm.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-FullyInformedParticleSwarm.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-BareBonesParticleSwarm.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-ConstrictionParticleSwarm.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-InertiaWeightParticleSwarm.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-EquilibriumOptimizer.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-MultiVerseOptimizer.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-SymbioticOrganismsSearch.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-BlackHole.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-ImperialistCompetitiveAlgorithm.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-Jaya.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-CrowSearch.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-TeachingLearningBasedOptimization.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-GravitationalSearch.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-BigBangBigCrunch.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-HarrisHawksOptimization.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-SalpSwarmAlgorithm.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-SineCosineAlgorithm.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-WhaleOptimizationAlgorithm.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-MothFlameOptimization.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-GreyWolfOptimizer.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-FlowerPollinationAlgorithm.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-BatAlgorithm.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-CuckooSearch.ps1") -Root $Root # Supply the root value to the operation.

& (Join-Path $Root "docs\Test-BiogeographyBasedOptimization.ps1") -Root $Root # Supply the root value to the operation.

if ($algorithms.Count -lt 155) { # Check the number of matching entries before using the result.
    throw "Documentation parity: expected at least 57 currently public algorithms." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

$requiredFields = @( # Set the required fields for the operations that follow.
    "id","name","class","category","kind","family","time","space", # Keep this text entry in the order expected by its consumer.
    "applicability","sourcePath","publication","doi","implementation", # Keep this text entry in the order expected by its consumer.
    "page","problem","update","assumptions","convergence","factoryMode" # Keep this text entry in the order expected by its consumer.
) # Finish collecting the inputs for the next operation.

$ids = @{} # Set the ids for the operations that follow.

foreach ($algorithm in $algorithms) { # Process the current algorithm descriptor before advancing the input collection.
    foreach ($field in $requiredFields) { # Handle each entry in the supplied collection before moving to the next one.
        $value = $algorithm.$field # Set the value for the operations that follow.

        if ($null -eq $value -or # Choose this case from the comparison with the expected value.
            [string]::IsNullOrWhiteSpace([string]$value)) { # Run the IsNullOrWhiteSpace operation using the supplied arguments.
            throw "Documentation parity: '$($algorithm.id)' is missing '$field'." # Stop before proceeding with invalid or incomplete inputs.
        } # Continue only if this validation guard passes.
    } # Finish the per-entry work before advancing the enumeration.

    if ($ids.ContainsKey($algorithm.id)) { # Check the stated validation precondition.
        throw "Documentation parity: duplicate stable ID '$($algorithm.id)'." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.

    $ids[$algorithm.id] = $true # Supply the true value to the operation.

    $pagePath = # Resolve the documentation page in the configured checkout.
        Join-Path $Root $algorithm.page # Resolve the child location relative to the selected base path.

    if (-not (Test-Path $pagePath)) { # Check that the required path exists before accessing it.
        throw "Documentation parity: missing page '$($algorithm.page)'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    $page = # Hold the rendered page text for the checks or updates below.
        [System.IO.File]::ReadAllText($pagePath, [System.Text.Encoding]::UTF8) # Compute the value assigned to the page.

    $requiredPageMarkers = @( # Collect the required page markers for the next processing step.
        "## General description", # Require an overview of the algorithm.
        "## Technical specifications", # Require the implementation's technical details as a distinct section.
        "## Complexity", # Require an account of computational cost.
        "## Applicability", # Require a section that explains where the method applies.
        "## Detailed operation", # Require a section that explains the algorithm's main steps.
        "## Parameters", # Require the method's settings to be described.
        "## API example", # Require a usage example in the checked material.
        "## Stable factory ID", # Require the stable key used for catalog lookup.
        "## Mathematical details", # Require a section for the method's mathematical formulation.
        "### Problem formulation", # Require the problem formulation that defines the method's inputs and objective.
        "### Update equations / iterations", # Require the update rules or a description of the iteration.
        "### Assumptions", # Require explicit assumptions for applying the method.
        "### Convergence conditions", # Require a section covering convergence conditions and their limits.
        "### Scientific references", # Require a section that identifies the supporting scientific sources.
        $algorithm.id, # Provide this entry in the order expected by the consumer.
        $algorithm.doi # Complete this operation using the specified value or member.
    ) # Finish collecting the inputs for the next operation.

    foreach ($marker in $requiredPageMarkers) { # Visit each required marker and report it precisely if absent.
        if (-not $page.Contains([string]$marker)) { # Check that this source or generated artifact contains the required marker.
            throw "Documentation parity: '$($algorithm.id)' page is missing '$marker'." # Report the missing marker so the affected input can be identified.
        } # Continue only after the expected content has been found.
    } # Finish checking this marker before advancing the required list.

    $sourcePath = # Resolve the input path used for the subsequent read or validation.
        Join-Path $Root $algorithm.sourcePath # Resolve the child location relative to the selected base path.

    if (-not (Test-Path $sourcePath)) { # Check that the required path exists before accessing it.
        throw "Documentation parity: catalog source path does not exist: '$($algorithm.sourcePath)'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
} # Complete the work for the current algorithm descriptor before moving to the next item.

foreach ($family in $families) { # Process the current scientific family before advancing the input collection.
    $familyPath = # Resolve the family path for the file operation that follows.
        Join-Path $Root "docs\pages\families\$($family.id).md" # Resolve the child location relative to the selected base path.

    if (-not (Test-Path $familyPath)) { # Check that the required path exists before accessing it.
        throw "Documentation parity: missing family page '$($family.id)'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    $familyLines = # Set the family lines for the operations that follow.
        [System.IO.File]::ReadAllLines( # Compute the value assigned to the family lines.
            $familyPath, # Pass this argument to ReadAllLines as part of the current transformation.
            [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

    foreach ($familyLine in $familyLines) { # Handle each entry in the supplied collection before moving to the next one.
        $subpageCount = # Keep the count for the later report or validation condition.
            [regex]::Matches( # Compute the value assigned to the subpage count.
                [string]$familyLine, # Pass this argument to Matches as part of the current transformation.
                [regex]::Escape("@subpage")).Count # Run the Escape operation using the supplied arguments.

        if ($subpageCount -gt 1) { # Check the stated validation precondition.
            throw ( # Stop before proceeding with invalid or incomplete inputs.
                "Documentation parity: family page '$($family.id)' contains multiple @subpage directives on one line.") # Finish evaluating the enclosed input before the next operation.
        } # Continue only if this validation guard passes.
    } # Finish the per-entry work before advancing the enumeration.
} # Complete the work for the current scientific family before moving to the next item.

$requiredRepoFiles = @( # Collect the required repo files for the next processing step.
    "README.md", # Identify the source or generated artifact consumed by this operation.
    "CHANGELOG.md", # Identify the source or generated artifact consumed by this operation.
    "version.json", # Identify the source or generated artifact consumed by this operation.
    "API-STABILITY.md", # Identify the source or generated artifact consumed by this operation.
    "CITATION.cff", # Keep this text entry in the order expected by its consumer.
    "docs\Doxyfile", # Keep this text entry in the order expected by its consumer.
    "docs\mainpage.md", # Identify the source or generated artifact consumed by this operation.
    "docs\build-documentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-DocumentationLinks.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-DocumentationParity.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-TextEncoding.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-SimulatedAnnealingCoolingCatalog.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-SimulatedAnnealingCoolingDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\sa-cooling-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\components\simulated-annealing-cooling-schedules.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-ThresholdAccepting.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\threshold-accepting-schedule-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-ThresholdAcceptingScheduleDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\components\threshold-accepting-schedules.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\threshold-accepting-dueck-scheuer-1990.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-DueckAcceptanceMethods.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\acceptance-based-trajectory-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-AcceptanceBasedTrajectoryDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\components\acceptance-based-trajectory-methods.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\great-deluge-dueck-1993.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\record-to-record-travel-dueck-1993.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\late-acceptance-hill-climbing-burke-bykov-2017.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-LateAcceptance.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-DemonBasedAcceptance.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-IteratedGreedy.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-AdvancedIteratedGreedy.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-ScatterSearch.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-AdvancedScatterSearch.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-GeneticAlgorithm.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-AdvancedGeneticAlgorithm.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-MemeticAlgorithm.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-AntSystem.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-AdvancedAntColony.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-ArtificialBeeColony.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-FireflyAlgorithm.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-HarmonySearch.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\harmony-search-geem-kim-loganathan-2001.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-ImprovedHarmonySearch.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\improved-harmony-search-mahdavi-fesanghary-damangir-2007.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-GlobalBestHarmonySearch.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\global-best-harmony-search-omran-mahdavi-2008.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-SelfAdaptiveGlobalBestHarmonySearch.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\self-adaptive-global-best-harmony-search-pan-suganthan-tasgetiren-liang-2010.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-NovelGlobalHarmonySearch.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\novel-global-harmony-search-zou-gao-wu-li-2010.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-ParameterSettingFreeHarmonySearch.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\parameter-setting-free-harmony-search-geem-sim-2010.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-AdvancedParameterSettingFreeHarmonySearchIteration.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\advanced-parameter-setting-free-harmony-search-iteration-jeong-park-geem-sim-2020.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-AdvancedParameterSettingFreeHarmonySearchObject.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\advanced-parameter-setting-free-harmony-search-object-jeong-park-geem-sim-2020.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-DifferentialHarmonySearch.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\differential-harmony-search-chakraborty-roy-das-jain-abraham-2009.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-ExploratoryHarmonySearch.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\exploratory-harmony-search-das-mukhopadhyay-roy-abraham-panigrahi-2011.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-ImprovedHarmonySearchDifferentialMutation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\improved-harmony-search-differential-mutation-yong-liu-zhang-feng-2012.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-NovelSelfAdaptiveHarmonySearch.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\novel-self-adaptive-harmony-search-luo-2013.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-AdaptiveHarmonySearchDifferentialEvolution.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\adaptive-harmony-search-differential-evolution-zhao-li-hao-liu-yuan-2020.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\families\other-metaheuristics.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-BiogeographyBasedOptimization.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\biogeography-based-optimization-simon-2008.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-CuckooSearch.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\cuckoo-search-yang-deb-2009.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-BatAlgorithm.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\bat-algorithm-yang-2010.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-FlowerPollinationAlgorithm.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\flower-pollination-algorithm-yang-2012.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-GreyWolfOptimizer.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\grey-wolf-optimizer-mirjalili-mirjalili-lewis-2014.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-MothFlameOptimization.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\moth-flame-optimization-mirjalili-2015.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-WhaleOptimizationAlgorithm.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\whale-optimization-algorithm-mirjalili-lewis-2016.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-SineCosineAlgorithm.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\sine-cosine-algorithm-mirjalili-2016.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-SalpSwarmAlgorithm.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\salp-swarm-algorithm-mirjalili-gandomi-mirjalili-saremi-faris-mirjalili-2017.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-HarrisHawksOptimization.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\harris-hawks-optimization-heidari-mirjalili-faris-aljarah-mafarja-chen-2019.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-BigBangBigCrunch.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\big-bang-big-crunch-erol-eksin-2006.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-GravitationalSearch.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\gravitational-search-algorithm-rashedi-nezamabadi-pour-saryazdi-2009.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-TeachingLearningBasedOptimization.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\teaching-learning-based-optimization-rao-savsani-vakharia-2011.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-CrowSearch.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\crow-search-algorithm-askarzadeh-2016.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-Jaya.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\jaya-algorithm-rao-2016.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-ImperialistCompetitiveAlgorithm.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\imperialist-competitive-algorithm-atashpaz-gargari-lucas-2007.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-BlackHole.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\black-hole-algorithm-hatamlou-2013.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-SymbioticOrganismsSearch.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\symbiotic-organisms-search-cheng-prayogo-2014.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-MultiVerseOptimizer.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\multi-verse-optimizer-mirjalili-mirjalili-hatamlou-2016.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-EquilibriumOptimizer.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\equilibrium-optimizer-faramarzi-heidarinejad-stephens-mirjalili-2020.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-InertiaWeightParticleSwarm.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\inertia-weight-particle-swarm-shi-eberhart-1998.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-ConstrictionParticleSwarm.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\constriction-particle-swarm-clerc-kennedy-2002.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-BareBonesParticleSwarm.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\bare-bones-particle-swarm-kennedy-2003.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-FullyInformedParticleSwarm.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\fully-informed-particle-swarm-mendes-kennedy-neves-2004.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-ComprehensiveLearningParticleSwarm.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\comprehensive-learning-particle-swarm-liang-qin-suganthan-baskar-2006.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-CooperativeParticleSwarm.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\cooperative-particle-swarm-cpso-sk-van-den-bergh-engelbrecht-2004.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-StandardParticleSwarm2007.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\standard-particle-swarm-bratton-kennedy-2007.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-SpeciesBasedParticleSwarm.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\species-based-particle-swarm-parrott-li-2006.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-NsgaII.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\nsga-ii-deb-pratap-agarwal-meyarivan-2002.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-Paes.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\paes-knowles-corne-2000.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-PesaII.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\pesa-ii-corne-jerram-knowles-oates-2001.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-Ibea.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\ibea-zitzler-kunzli-2004.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-Moead.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\moead-zhang-li-2007.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-Mopso.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\mopso-coello-pulido-lechuga-2004.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-Smpso.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\smpso-nebro-durillo-garcia-nieto-coello-luna-alba-2009.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-NsgaIII.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\nsga-iii-deb-jain-2014.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-SmsEmoa.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\sms-emoa-beume-naujoks-emmerich-2007.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-Rvea.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\rvea-cheng-jin-olhofer-sendhoff-2016.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-Spea.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\strength-pareto-evolutionary-algorithm-zitzler-thiele-1999.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-Spea2.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\spea2-zitzler-laumanns-thiele-2001.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-Nsga.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\nondominated-sorting-genetic-algorithm-srinivas-deb-1994.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-Grea.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\grid-based-evolutionary-algorithm-yang-li-liu-zheng-2013.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-MoCmaEs.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\multiobjective-cma-es-igel-hansen-roth-2007.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-MoeadDe.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\moead-de-li-zhang-2009.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-Hype.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\hype-bader-zitzler-2011.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-TwoArch2.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\two-arch2-wang-jiao-yao-2015.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-Moeadd.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\moeadd-li-deb-zhang-kwong-2015.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-ThetaDea.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\theta-dea-yuan-xu-wang-yao-2016.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-Knea.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\knea-zhang-tian-jin-2015.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-Vaea.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\vaea-xiang-zhou-li-chen-2017.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-DebConstraintGa.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\deb-feasibility-rules-ga-2000.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-StochasticRankingEs.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\stochastic-ranking-es-runarsson-yao-2000.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-DominanceTournamentGa.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\dominance-based-tournament-ga-coello-mezura-2002.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-JoinesHouckPenaltyGa.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\nonstationary-penalty-ga-joines-houck-1994.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-HomaifarPenaltyGa.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\homaifar-penalty-ga-1994.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-AdaptivePenaltyGa.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\adaptive-penalty-ga-lemonge-barbosa-2004.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-TessemaYenPenaltyGa.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\adaptive-penalty-formulation-ga-tessema-yen-2009.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-EpsilonConstrainedDe.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\epsilon-constrained-de-takahama-sakai-iwane-2006.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-GenocopIII.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\genocop-iii-michalewicz-nazhiyath-1995.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-HomomorphousMappingEa.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\homomorphous-mapping-ea-koziel-michalewicz-1999.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-EnsembleConstraintHandling.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\ensemble-constraint-handling-mallipeddi-suganthan-2010.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-InfeasibilityDrivenEa.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\infeasibility-driven-ea-ray-singh-isaacs-smith-2009.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-ClearingGa.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\clearing-ga-petrowski-1996.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-SpeciesConservingGa.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\species-conserving-ga-li-balazs-parks-clarkson-2002.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-CrowdingDe.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\crowding-de-thomsen-2004.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-SpeciesBasedPso.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\species-based-pso-li-2004.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-VectorNichePso.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\vector-niche-pso-schoeman-engelbrecht-2004.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-AdaptiveNichingPso.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\adaptive-niching-pso-bird-li-2006.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-NeighborhoodMutationDe.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\neighborhood-mutation-de-qu-suganthan-liang-2012.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-LocallyInformedPso.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\distance-based-lips-qu-suganthan-das-2013.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-BiobjectiveMultimodalEa.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\biobjective-multimodal-ea-deb-saha-2012.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-DynamicNicheSharingGa.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\dynamic-niche-sharing-ga-miller-shaw-1996.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-FuzzyClusteringNichingGa.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\fuzzy-clustering-niching-ga-imrani-bouroumi-zine-limouri-2000.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-AdaptiveRestrictedTournamentGa.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\adaptive-rts-ga-roy-parmee-2006.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-TabuSearchHyperHeuristic.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\tabu-search-hyperheuristic-burke-kendall-soubeiga-2003.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-CaseBasedHyperHeuristic.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\case-based-heuristic-selection-burke-petrovic-qu-2006.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-GraphBasedHyperHeuristic.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\graph-based-hyperheuristic-burke-mccollum-meisels-petrovic-qu-2007.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-LateAcceptanceHyperHeuristic.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\late-acceptance-hyperheuristic-ozcan-bykov-birben-burke-2009.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-DynamicMabHyperHeuristic.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\dynamic-mab-aos-da-costa-fialho-schoenauer-sebag-2008.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-ExtremeValueMabHyperHeuristic.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\extreme-value-dmab-fialho-da-costa-schoenauer-sebag-2009.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-BanditAosHyperHeuristic.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\bandit-aos-fialho-da-costa-schoenauer-sebag-2010.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-FrrmabHyperHeuristic.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\frrmab-li-fialho-kwong-zhang-2014.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-ReinforcementLearningGreatDelugeHyperHeuristic.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\reinforcement-learning-great-deluge-hh-ozcan-misir-ochoa-burke-2010.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-IlsBanditHyperHeuristic.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\ils-hyperheuristic-soria-alcaraz-ochoa-sotelo-burke-2017.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-LateAcceptanceCrossDomainHyperHeuristic.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\late-acceptance-selection-hh-jackson-ozcan-drake-2013.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-FuzzyAdaptiveLateAcceptanceHyperHeuristic.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\fuzzy-adaptive-late-acceptance-hh-jackson-ozcan-john-2014.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-LocalBranchingMatheuristic.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\local-branching-fischetti-lodi-2003.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-RinsMatheuristic.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\rins-danna-rothberg-le-pape-2005.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-FeasibilityPumpMatheuristic.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\feasibility-pump-fischetti-glover-lodi-2005.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-GeneralMipFeasibilityPump.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\general-mip-feasibility-pump-bertacco-fischetti-lodi-2007.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-ImprovedFeasibilityPump.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\improved-feasibility-pump-achterberg-berthold-2007.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-DinsMatheuristic.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\dins-ghosh-2007.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-KernelSearchMatheuristic.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\kernel-search-angelelli-mansini-speranza-2010.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-MipAdaptiveLargeNeighborhoodSearch.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\mip-alns-muller-spoorendonk-pisinger-2012.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-RensMatheuristic.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\rens-berthold-2014.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-ProximitySearchMatheuristic.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\proximity-search-fischetti-monaci-2014.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-CmsaMatheuristic.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\cmsa-blum-pinacho-lopez-ibanez-lozano-2016.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-KernelPumpMatheuristic.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\kernel-pump-assuncao-urrutia-santos-2026.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-DoxygenMarkupSafety.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-ContinuousCrossEntropy.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-LargeNeighborhoodSearch.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-AdaptiveLargeNeighborhoodSearch.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\adaptive-large-neighborhood-search-component-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-AdaptiveLargeNeighborhoodSearchDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\components\adaptive-large-neighborhood-search-components.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\adaptive-large-neighborhood-search-ropke-pisinger-2006.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-AdvancedAdaptiveLargeNeighborhoodSearch.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\advanced-adaptive-large-neighborhood-search-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-AdvancedAdaptiveLargeNeighborhoodSearchDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\components\advanced-adaptive-large-neighborhood-search-components.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-ReadmeQuality.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-ReadmeHistoricalCompatibility.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\large-neighborhood-search-component-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-LargeNeighborhoodSearchDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\components\large-neighborhood-search-components.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\large-neighborhood-search-shaw-1998.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\artificial-bee-colony-karaboga-basturk-2007.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\firefly-algorithm-yang-2009.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\cross-entropy-continuous-kroese-porotsky-rubinstein-2006.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-CmaEs.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-AdvancedCmaEs.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-RestartCmaEs.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\cma-es-component-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-CmaEsDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\components\cma-es-components.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\cma-es-hansen-ostermeier-2001.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\active-cma-es-hansen-ros-2010.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\separable-cma-es-ros-hansen-2008.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\ipop-cma-es-auger-hansen-2005.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\bipop-cma-es-hansen-2009.md", # Identify the source or generated artifact consumed by this operation.
    "docs\advanced-ant-colony-optimization-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-AdvancedAntColonyDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\components\advanced-ant-colony-optimization.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\ant-colony-system-dorigo-gambardella-1997.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\max-min-ant-system-stutzle-hoos-2000.md", # Identify the source or generated artifact consumed by this operation.
    "docs\ant-colony-optimization-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\ant-system-dorigo-maniezzo-colorni-1996.md", # Identify the source or generated artifact consumed by this operation.
    "docs\memetic-algorithm-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-MemeticAlgorithmDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\components\memetic-algorithm-components.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\memetic-algorithm-moscato-1989.md", # Identify the source or generated artifact consumed by this operation.
    "docs\advanced-genetic-algorithm-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-AdvancedGeneticAlgorithmDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\components\advanced-genetic-algorithm-operators.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\genetic-algorithm-generational.md", # Identify the source or generated artifact consumed by this operation.
    "docs\advanced-scatter-search-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-AdvancedScatterSearchDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\components\advanced-scatter-search-strategies.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\scatter-search-marti-laguna-glover-2006.md", # Identify the source or generated artifact consumed by this operation.
    "docs\advanced-iterated-greedy-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-AdvancedIteratedGreedyDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\components\advanced-iterated-greedy-strategies.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\iterated-greedy-ruiz-stutzle-2007.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\demon-based-acceptance-talbi-2009.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\tabu-search-glover.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-TabuSearchFoundation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-TabuSearchAdvancedMemory.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-TabuSearchAdvancedDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\ts-memory-control-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\components\tabu-search-memory-control-strategies.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\reactive-tabu-search-battiti-tecchiolli-1994.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-LocalSearchFoundation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\local-search-foundation-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-RestartIteratedLocalSearch.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\restart-iterated-local-search-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-VariableNeighborhoodSearch.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\variable-neighborhood-search-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-GuidedLocalSearch.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\guided-local-search-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-AdvancedVariableNeighborhoodSearch.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\advanced-variable-neighborhood-search-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\components\advanced-variable-neighborhood-search-variants.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pso-topology-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\components\pso-communication-topologies.md", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-PsoTopologyDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-AdvancedVariableNeighborhoodDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-ScientificComponentDocumentationParity.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-ScientificFormulaQuality.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-RenderedPortalQuality.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-DoxygenDiagnosticQuality.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Doxygen-CSharpCompatibilityFilter.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-Grasp.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-ReactiveGrasp.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\Test-GraspPathRelinking.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\path-relinking-strategy-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\Build-PathRelinkingStrategyDocumentation.ps1", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\components\path-relinking-strategies.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\grasp-path-relinking.md", # Identify the source or generated artifact consumed by this operation.
    "docs\grasp-catalog.json", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\algorithms\grasp-feo-resende-1995.md", # Identify the source or generated artifact consumed by this operation.
    "docs\pages\families\constructive-methods.md", # Identify the source or generated artifact consumed by this operation.
    "docs\doxygen-custom.css", # Keep this text entry in the order expected by its consumer.
    "docs\assets\algorithms-icon.svg", # Keep this text entry in the order expected by its consumer.
    "docs\assets\metaheuristicsplatform-logo.svg", # Keep this text entry in the order expected by its consumer.
    "docs\assets\metaheuristicsplatform-favicon.svg", # Keep this text entry in the order expected by its consumer.
    ".github\workflows\build.yml", # Keep this text entry in the order expected by its consumer.
    ".github\workflows\documentation.yml", # Keep this text entry in the order expected by its consumer.
    ".github\workflows\release.yml", # Keep this text entry in the order expected by its consumer.
    "build\Build-Validated.ps1", # Identify the source or generated artifact consumed by this operation.
    "build\Build-All.ps1", # Identify the source or generated artifact consumed by this operation.
    "build\Prepare-ReleaseAssets.ps1", # Identify the source or generated artifact consumed by this operation.
    "build\Get-ReleaseNotes.ps1", # Identify the source or generated artifact consumed by this operation.
    "tools\Test-PowerShellSyntax.ps1", # Identify the source or generated artifact consumed by this operation.
    "tools\Test-Automation.ps1", # Identify the source or generated artifact consumed by this operation.
    "tools\Test-ReleaseWorkflowTopology.ps1", # Identify the source or generated artifact consumed by this operation.
    "tools\Configure-GitHubRepository.ps1", # Identify the source or generated artifact consumed by this operation.
    "tools\Get-BuildTarget.ps1" # Identify the source or generated artifact consumed by this operation.
) # Finish collecting the inputs for the next operation.

foreach ($relative in $requiredRepoFiles) { # Handle each entry in the supplied collection before moving to the next one.
    if (-not (Test-Path (Join-Path $Root $relative))) { # Check that the required path exists before accessing it.
        throw "Documentation parity: required ULSAlgorithms-parity file missing: '$relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.
} # Finish the per-entry work before advancing the enumeration.

$readme = # Set the readme for the operations that follow.
    [System.IO.File]::ReadAllText((Join-Path $Root "README.md"), [System.Text.Encoding]::UTF8) # Compute the value assigned to the readme.

foreach ($algorithm in $algorithms) { # Process the current algorithm descriptor before advancing the input collection.
    if (-not $readme.Contains($algorithm.id)) { # Check that this source or generated artifact contains the required marker.
        throw "Documentation parity: README panel missing stable ID '$($algorithm.id)'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Complete the work for the current algorithm descriptor before moving to the next item.


$idsSourcePath = # Resolve the ids source path for the file operation that follows.
    Join-Path $Root "src\MetaheuristicsPlatform\Catalog\MetaheuristicAlgorithmIds.cs" # Resolve the child location relative to the selected base path.

if (-not (Test-Path $idsSourcePath)) { # Check that the required path exists before accessing it.
    throw "Documentation parity: MetaheuristicAlgorithmIds.cs is missing." # Report the missing path as a validation failure.
} # Continue only after the required path has been found.

$idsSource = # Set the ids source for the operations that follow.
    [System.IO.File]::ReadAllText($idsSourcePath, [System.Text.Encoding]::UTF8) # Compute the value assigned to the ids source.

foreach ($algorithm in $algorithms) { # Process the current algorithm descriptor before advancing the input collection.
    if (-not $idsSource.Contains('"' + $algorithm.id + '"')) { # Check that this source or generated artifact contains the required marker.
        throw "Documentation parity: stable ID '$($algorithm.id)' is not declared in MetaheuristicAlgorithmIds." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Complete the work for the current algorithm descriptor before moving to the next item.

$version = # Read the repository version associated with the documentation.
    [System.IO.File]::ReadAllText((Join-Path $Root "version.json"), [System.Text.Encoding]::UTF8) | # Compute the value assigned to the version.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

# CURRENT-RELEASE-VERSION-CONTRACT
$currentVersion = # Set the current version for the operations that follow.
    [string]$version.version # Compute the value assigned to the current version.

if ([string]::IsNullOrWhiteSpace($currentVersion) -or # Apply the following work only when this condition is satisfied.
    -not [regex]::IsMatch( # Allow this alternative to satisfy the check.
        $currentVersion, # Pass this argument to IsMatch as part of the current transformation.
        '^\d+\.\d+\.\d+(?:-[0-9A-Za-z.-]+)?$')) { # Pass this argument to IsMatch as part of the current transformation.

    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "Documentation parity: version.json contains an invalid semantic version '{0}'." -f # Fill the placeholders using the values supplied on the following lines.
        $currentVersion) # Finish evaluating the enclosed input before the next operation.
} # Continue only if this validation guard passes.

$citationPath = # Resolve the citation path for the file operation that follows.
    Join-Path $Root "CITATION.cff" # Resolve the child location relative to the selected base path.

$citationText = # Retain the citation text for rendering or validation.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        $citationPath, # Pass this argument to ReadAllText as part of the current transformation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

$citationVersionMatches = # Set the citation version matches for the operations that follow.
    @( # Collect these pipeline results as an explicit array, including empty and single-item results.
        [regex]::Matches( # Run the Matches operation using the supplied arguments.
            $citationText, # Pass this argument to Matches as part of the current transformation.
            '(?m)^version:[ \t]*"?([^"\r\n]+)"?[ \t]*\r?$') # Pass this argument to Matches as part of the current transformation.
    ) # Finish collecting the inputs for the next operation.

if (@($citationVersionMatches).Length -ne 1) { # Check the stated validation precondition.
    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "Documentation parity: CITATION.cff must contain exactly one version key; found {0}." -f # Fill the placeholders using the values supplied on the following lines.
        @($citationVersionMatches).Length) # Collect the listed values as a single input array.
} # Continue only if this validation guard passes.

$citationVersion = # Set the citation version for the operations that follow.
    ([string]$citationVersionMatches[0].Groups[1].Value).Trim() # Compute the value assigned to the citation version.

if (-not [string]::Equals( # Apply the following work only when this condition is satisfied.
        $citationVersion, # Pass this argument to Equals as part of the current transformation.
        $currentVersion, # Pass this argument to Equals as part of the current transformation.
        [System.StringComparison]::Ordinal)) { # Pass this argument to Equals as part of the current transformation.

    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "Documentation parity: CITATION.cff version '{0}' does not match version.json '{1}'." -f # Fill the placeholders using the values supplied on the following lines.
        $citationVersion, # Provide this entry in the order expected by the consumer.
        $currentVersion) # Finish evaluating the enclosed input before the next operation.
} # Continue only if this validation guard passes.

$changelogVersionMarker = # Set the changelog version marker for the operations that follow.
    "## [" + # Compute the value assigned to the changelog version marker.
    $currentVersion + # Add this contribution to the accumulated value or output.
    "]" # Add this contribution to the accumulated value or output.

$changelogText = # Retain the changelog text for rendering or validation.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        (Join-Path $Root "CHANGELOG.md"), # Pass this argument to ReadAllText as part of the current transformation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

if ($changelogText.IndexOf( # Apply the following work only when this condition is satisfied.
        $changelogVersionMarker, # Pass this argument to IndexOf as part of the current transformation.
        [System.StringComparison]::Ordinal) -lt 0) { # Pass this argument to IndexOf as part of the current transformation.

    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "Documentation parity: CHANGELOG.md does not contain the current version marker '{0}'." -f # Fill the placeholders using the values supplied on the following lines.
        $changelogVersionMarker) # Finish evaluating the enclosed input before the next operation.
} # Continue only if this validation guard passes.

$apiVersionMarker = # Set the api version marker for the operations that follow.
    "## v" + # Compute the value assigned to the api version marker.
    $currentVersion # Add this contribution to the accumulated value or output.

$apiStabilityText = # Retain the api stability text for rendering or validation.
    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
        (Join-Path $Root "API-STABILITY.md"), # Pass this argument to ReadAllText as part of the current transformation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

if ($apiStabilityText.IndexOf( # Apply the following work only when this condition is satisfied.
        $apiVersionMarker, # Pass this argument to IndexOf as part of the current transformation.
        [System.StringComparison]::Ordinal) -lt 0) { # Pass this argument to IndexOf as part of the current transformation.

    throw ( # Stop before proceeding with invalid or incomplete inputs.
        "Documentation parity: API-STABILITY.md does not contain the current version marker '{0}'." -f # Fill the placeholders using the values supplied on the following lines.
        $apiVersionMarker) # Finish evaluating the enclosed input before the next operation.
} # Continue only if this validation guard passes.

Write-Host ( # Emit the operation status to the runner log.
    "CURRENT RELEASE VERSION CONTRACT GREEN: version.json, CITATION.cff, CHANGELOG.md and API-STABILITY.md agree on {0}." -f # Fill the placeholders using the values supplied on the following lines.
    $currentVersion) -ForegroundColor Green # Format the status message for console output.

& (Join-Path $Root "docs\Test-TextEncoding.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-SimulatedAnnealingCoolingCatalog.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-ThresholdAccepting.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-DueckAcceptanceMethods.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-LateAcceptance.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-DemonBasedAcceptance.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-IteratedGreedy.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-AdvancedIteratedGreedy.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-ScatterSearch.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-AdvancedScatterSearch.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-GeneticAlgorithm.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-AdvancedGeneticAlgorithm.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-MemeticAlgorithm.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-AntSystem.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-AdvancedAntColony.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-ArtificialBeeColony.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-FireflyAlgorithm.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-HarmonySearch.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-ImprovedHarmonySearch.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-GlobalBestHarmonySearch.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-SelfAdaptiveGlobalBestHarmonySearch.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-NovelGlobalHarmonySearch.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-ParameterSettingFreeHarmonySearch.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-AdvancedParameterSettingFreeHarmonySearchIteration.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-AdvancedParameterSettingFreeHarmonySearchObject.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-DifferentialHarmonySearch.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-ExploratoryHarmonySearch.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-ImprovedHarmonySearchDifferentialMutation.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-NovelSelfAdaptiveHarmonySearch.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-AdaptiveHarmonySearchDifferentialEvolution.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-DoxygenMarkupSafety.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-ContinuousCrossEntropy.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-LargeNeighborhoodSearch.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-AdaptiveLargeNeighborhoodSearch.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-AdvancedAdaptiveLargeNeighborhoodSearch.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "tools\Test-ReleaseWorkflowTopology.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-ReadmeQuality.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-ReadmeHistoricalCompatibility.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-CmaEs.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-AdvancedCmaEs.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-RestartCmaEs.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-TabuSearchFoundation.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-TabuSearchAdvancedMemory.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-LocalSearchFoundation.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-RestartIteratedLocalSearch.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-VariableNeighborhoodSearch.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-GuidedLocalSearch.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-AdvancedVariableNeighborhoodSearch.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-Grasp.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-ReactiveGrasp.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-GraspPathRelinking.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-ScientificComponentDocumentationParity.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-ScientificFormulaQuality.ps1") -Root $Root # Supply the root value to the operation.
& (Join-Path $Root "docs\Test-DoxygenDiagnosticQuality.ps1") -Root $Root # Supply the root value to the operation.

Write-Host "Documentation parity validation passed: $($algorithms.Count) algorithms, $($families.Count) family pages." -ForegroundColor Green # Emit the operation status to the runner log.

# xUnit analyzer safety: xUnit2031
# Assert.Single(collection.Where(predicate)) is rejected by xUnit analyzers.
# Use Assert.Single(collection, predicate) so violations fail during documentation
# parity before the more expensive build stage.
$testRoot = # Resolve the test root for the file operation that follows.
    Join-Path $Root "tests" # Resolve the child location relative to the selected base path.

if (Test-Path -LiteralPath $testRoot -PathType Container) { # Choose this path based on the path existence check.
    $xunit2031Pattern = # Set the xunit2031 pattern for the operations that follow.
        '(?s)Assert\.Single\s*\(\s*[^;]{0,1200}?\.Where\s*\(' # Compute the value assigned to the xunit2031 pattern.

    $xunit2031Violations = # Set the xunit2031 violations for the operations that follow.
        @( # Collect these pipeline results as an explicit array, including empty and single-item results.
            Get-ChildItem <# Collect the matching file-system entries before applying downstream filters. #> `
                -LiteralPath $testRoot <# Use this path literally so metacharacters do not change the selected input. #> `
                -Recurse <# Include nested directories when locating inputs. #> `
                -File <# Consider only regular files in this enumeration. #> `
                -Filter "*.cs" | # Limit the enumerated inputs to files matching this filter.
            Where-Object { # Keep only the entries matching the following predicate.
                $source = # Keep the current input text available for the checks or transformations below.
                    [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
                        $_.FullName, # Pass this argument to ReadAllText as part of the current transformation.
                        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

                [regex]::IsMatch( # Run the IsMatch operation using the supplied arguments.
                    $source, # Pass this argument to IsMatch as part of the current transformation.
                    $xunit2031Pattern) # Pass this argument to IsMatch as part of the current transformation.
            } # Complete the work in this scope before continuing the enclosing operation.
        ) # Finish collecting the inputs for the next operation.

    if ($xunit2031Violations.Count -gt 0) { # Check the number of matching entries before using the result.
        throw ( # Fail when the result count does not meet the contract.
            "Documentation parity: xUnit2031 safety violation(s): {0}. " + # Append this part to the expression assembled on the following line.
            "Replace Assert.Single(collection.Where(predicate)) with " + # Add this contribution to the accumulated value or output.
            "Assert.Single(collection, predicate)." -f # Add this contribution to the accumulated value or output.
            (($xunit2031Violations | # Pass the selected output into the pipeline ending in ForEach-Object.
                ForEach-Object { $_.FullName }) -join "; ")) # Apply the following mapping to each pipeline input.
    } # Continue only with the expected number of matches.
} # Complete the actions selected by the path existence check.