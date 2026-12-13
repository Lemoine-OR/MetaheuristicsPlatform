[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.

    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Scientific component documentation parity: missing '$Relative'." # Report the missing path as a validation failure.
    } # Continue only after the required path has been found.

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
} # Return to the caller after decoding the requested file.

function Require-Contains(
    [string]$Relative,
    [string[]]$Markers) {

    $text = Read-Utf8 $Relative # Read the requested source with explicit UTF-8 decoding.

    foreach ($marker in $Markers) { # Visit each required marker and report it precisely if absent.
        if (-not $text.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
            throw "Scientific component documentation parity: '$Relative' is missing '$marker'." # Report the missing marker so the affected input can be identified.
        } # Continue only after the expected content has been found.
    } # Finish checking this marker before advancing the required list.
} # Return successfully once every required marker has been checked.

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") | # Compute the value assigned to the version.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$versionText = [version]([string]$version.version) # Retain the version text for rendering or validation.

if ($versionText -lt [version]"0.27.1") { # Check the repository version against the guard used by this validator.
    throw "Scientific component documentation parity: expected repository version 0.27.1 or later." # Report that the repository version does not meet the validation requirement.
} # Continue only for a repository version supported by this check.

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\pso-topology-catalog.json") | # Compute the value assigned to the catalog.
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entries = @($catalog.entries) # Collect the entries for the next processing step.

if ($entries.Count -ne 10) { # Check the number of matching entries before using the result.
    throw "PSO topology documentation: expected exactly ten implemented topology entries." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

$ids = # Set the ids for the operations that follow.
    @($entries | ForEach-Object { [string]$_.id }) # Compute the value assigned to the ids.

$expectedIds = @( # Set the expected ids for the operations that follow.
    "fully-connected",
    "ring",
    "hub-and-spoke",
    "toroidal-von-neumann",
    "random-connected",
    "clustered-general",
    "small-world-watts-strogatz",
    "scale-free-barabasi-albert",
    "dcluster-exact",
    "custom-graph"
) # Finish collecting the inputs for the next operation.

foreach ($id in $expectedIds) { # Process the current stable identifier before advancing the input collection.
    if ($ids -notcontains $id) { # Check the stated validation precondition.
        throw "PSO topology documentation: catalog is missing '$id'." # Stop before proceeding with invalid or incomplete inputs.
    } # Continue only if this validation guard passes.
} # Complete the work for the current stable identifier before moving to the next item.

$defaultEntries = # Collect the default entries for the next processing step.
    @($entries | Where-Object { [bool]$_.inDefaultCatalog }) # Compute the value assigned to the default entries.

if ($defaultEntries.Count -ne 8) { # Check the number of matching entries before using the result.
    throw "PSO topology documentation: expected eight PsoTopologyCatalog.CreateDefaults entries." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

$parameterDefaults = # Set the parameter defaults for the operations that follow.
    @($entries | Where-Object { [bool]$_.isPsoParameterDefault }) # Compute the value assigned to the parameter defaults.

if ($parameterDefaults.Count -ne 1 -or
    [string]$parameterDefaults[0].id -ne "fully-connected") {
    throw "PSO topology documentation: Fully Connected must be the unique PsoParameters default." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

$dcluster = # Set the dcluster for the operations that follow.
    @($entries | Where-Object id -eq "dcluster-exact") # Compute the value assigned to the dcluster.

if ($dcluster.Count -ne 1) { # Check the number of matching entries before using the result.
    throw "PSO topology documentation: DCluster entry is missing." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

if ([string]$dcluster[0].dynamics -ne "FitnessDynamic" -or
    [string]$dcluster[0].requiredData -ne "CurrentFitness") {
    throw "PSO topology documentation: DCluster dynamic metadata is incorrect." # Stop before proceeding with invalid or incomplete inputs.
} # Continue only if this validation guard passes.

if (-not ([string]$dcluster[0].parameters).Contains("N=p(p+1)")) { # Check that this source or generated artifact contains the required marker.
    throw "PSO topology documentation: DCluster N=p(p+1) condition is missing." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

$topologySources = @{ # Set the topology sources for the operations that follow.
    "fully-connected" = "FullyConnectedTopology.cs" # Supply the fully-connected field for the record or options passed downstream.
    "ring" = "RingTopology.cs" # Supply the ring field for the record or options passed downstream.
    "hub-and-spoke" = "HubAndSpokeTopology.cs" # Supply the hub-and-spoke field for the record or options passed downstream.
    "toroidal-von-neumann" = "ToroidalVonNeumannTopology.cs" # Supply the toroidal-von-neumann field for the record or options passed downstream.
    "random-connected" = "RandomConnectedTopology.cs" # Supply the random-connected field for the record or options passed downstream.
    "clustered-general" = "ClusteredTopology.cs" # Supply the clustered-general field for the record or options passed downstream.
    "small-world-watts-strogatz" = "WattsStrogatzSmallWorldTopology.cs" # Supply the small-world-watts-strogatz field for the record or options passed downstream.
    "scale-free-barabasi-albert" = "BarabasiAlbertScaleFreeTopology.cs" # Supply the scale-free-barabasi-albert field for the record or options passed downstream.
    "dcluster-exact" = "DClusterTopology.cs" # Supply the dcluster-exact field for the record or options passed downstream.
    "custom-graph" = "CustomGraphTopology.cs" # Supply the custom-graph field for the record or options passed downstream.
} # Finish the mapping of field names to values before publishing this record or option set.

foreach ($id in $topologySources.Keys) { # Process the current stable identifier before advancing the input collection.
    $relative = # Set the relative for the operations that follow.
        "src\MetaheuristicsPlatform\Algorithms\PSO\Topologies\" + # Compute the value assigned to the relative.
        $topologySources[$id]

    Require-Contains $relative @( # Invoke Require-Contains with the inputs selected on this path.
        '"' + $id + '"' # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.
} # Complete the work for the current stable identifier before moving to the next item.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\PSO\Topologies\DClusterTopology.cs" @( # Resolve this input relative to the repository before testing its content.
        "FitnessDynamic", # Require this specific source or documentation marker in the checked file.
        "CurrentFitness", # Require this specific source or documentation marker in the checked file.
        "ClusterSize * (ClusterSize + 1)", # Require this specific source or documentation marker in the checked file.
        "CompareWorstFirst", # Require this specific source or documentation marker in the checked file.
        "10.1007/s11047-014-9465-2" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "src\MetaheuristicsPlatform\Algorithms\PSO\ParticleSwarmOptimizer.cs" @( # Resolve this input relative to the repository before testing its content.
        "implicitFullyConnectedCanonical", # Require this specific source or documentation marker in the checked file.
        "EnsureGraph", # Require this specific source or documentation marker in the checked file.
        "PsoTopologyDynamics.FitnessDynamic", # Require this specific source or documentation marker in the checked file.
        "graphHolder.Graph = null" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\components\pso-communication-topologies.md" @( # Resolve this input relative to the repository before testing its content.
        "@page pso_communication_topologies", # Require this specific source or documentation marker in the checked file.
        "fully-connected", # Require this specific source or documentation marker in the checked file.
        "ring", # Require this specific source or documentation marker in the checked file.
        "hub-and-spoke", # Require this specific source or documentation marker in the checked file.
        "toroidal-von-neumann", # Require this specific source or documentation marker in the checked file.
        "random-connected", # Require this specific source or documentation marker in the checked file.
        "clustered-general", # Require this specific source or documentation marker in the checked file.
        "small-world-watts-strogatz", # Require this specific source or documentation marker in the checked file.
        "scale-free-barabasi-albert", # Require this specific source or documentation marker in the checked file.
        "dcluster-exact", # Require this specific source or documentation marker in the checked file.
        "custom-graph", # Require this specific source or documentation marker in the checked file.
        "N=p(p+1)", # Require this specific source or documentation marker in the checked file.
        "10.1007/s11047-014-9465-2" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\Build-PsoTopologyDocumentation.ps1" @( # Resolve this input relative to the repository before testing its content.
        "PSO Communication Topology Catalog", # Require this specific source or documentation marker in the checked file.
        "pso-topology-catalog.json", # Require this specific source or documentation marker in the checked file.
        "Scientific components", # Require this specific source or documentation marker in the checked file.
        "particle-swarm.html" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\Build-AdvancedVariableNeighborhoodDocumentation.ps1" @( # Resolve this input relative to the repository before testing its content.
        "Advanced Variable Neighborhood Search Variants", # Require this specific source or documentation marker in the checked file.
        "advanced-variable-neighborhood-search-variants.html", # Require this specific source or documentation marker in the checked file.
        "Scientific components" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\Build-ThresholdAcceptingScheduleDocumentation.ps1" @( # Resolve this input relative to the repository before testing its content.
        "Threshold Accepting Schedules", # Require this specific source or documentation marker in the checked file.
        "threshold-accepting-schedules.html", # Require this specific source or documentation marker in the checked file.
        "threshold-accepting-schedule-catalog.json", # Require this specific source or documentation marker in the checked file.
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\Build-AcceptanceBasedTrajectoryDocumentation.ps1" @( # Resolve this input relative to the repository before testing its content.
        "Acceptance-Based Trajectory Methods", # Require this specific source or documentation marker in the checked file.
        "acceptance-based-trajectory-methods.html", # Require this specific source or documentation marker in the checked file.
        "acceptance-based-trajectory-catalog.json", # Require this specific source or documentation marker in the checked file.
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\Build-PathRelinkingStrategyDocumentation.ps1" @( # Resolve this input relative to the repository before testing its content.
        "Advanced Path Relinking Strategies", # Require this specific source or documentation marker in the checked file.
        "path-relinking-strategies.html", # Require this specific source or documentation marker in the checked file.
        "path-relinking-strategy-catalog.json", # Require this specific source or documentation marker in the checked file.
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\build-documentation.ps1" @( # Resolve this input relative to the repository before testing its content.
        "Build-PsoTopologyDocumentation.ps1", # Require this specific source or documentation marker in the checked file.
        "Build-AdvancedVariableNeighborhoodDocumentation.ps1", # Require this specific source or documentation marker in the checked file.
        "Build-ThresholdAcceptingScheduleDocumentation.ps1", # Require this specific source or documentation marker in the checked file.
        "Build-AcceptanceBasedTrajectoryDocumentation.ps1", # Require this specific source or documentation marker in the checked file.
        "Build-PathRelinkingStrategyDocumentation.ps1", # Require this specific source or documentation marker in the checked file.
        "Build-AdvancedIteratedGreedyDocumentation.ps1", # Require this specific source or documentation marker in the checked file.
        "Build-LargeNeighborhoodSearchDocumentation.ps1", # Require this specific source or documentation marker in the checked file.
        "Build-AdaptiveLargeNeighborhoodSearchDocumentation.ps1", # Require this specific source or documentation marker in the checked file.
        "Build-AdvancedAdaptiveLargeNeighborhoodSearchDocumentation.ps1", # Require this specific source or documentation marker in the checked file.
        "Build-AdvancedScatterSearchDocumentation.ps1", # Require this specific source or documentation marker in the checked file.
        "Build-AdvancedGeneticAlgorithmDocumentation.ps1", # Require this specific source or documentation marker in the checked file.
        "Build-MemeticAlgorithmDocumentation.ps1", # Require this specific source or documentation marker in the checked file.
        "Build-AdvancedAntColonyDocumentation.ps1", # Require this specific source or documentation marker in the checked file.
        "Build-CmaEsDocumentation.ps1" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\mainpage.md" @( # Resolve this input relative to the repository before testing its content.
        "@subpage pso_communication_topologies", # Require this specific source or documentation marker in the checked file.
        "@subpage advanced_variable_neighborhood_search_variants", # Require this specific source or documentation marker in the checked file.
        "@subpage threshold_accepting_schedules", # Require this specific source or documentation marker in the checked file.
        "@subpage acceptance_based_trajectory_methods", # Require this specific source or documentation marker in the checked file.
        "@subpage path_relinking_strategies", # Require this specific source or documentation marker in the checked file.
        "@subpage advanced_iterated_greedy_strategies", # Require this specific source or documentation marker in the checked file.
        "@subpage large_neighborhood_search_components", # Require this specific source or documentation marker in the checked file.
        "@subpage adaptive_large_neighborhood_search_components", # Require this specific source or documentation marker in the checked file.
        "@subpage advanced_adaptive_large_neighborhood_search_components", # Require this specific source or documentation marker in the checked file.
        "@subpage advanced_scatter_search_strategies", # Require this specific source or documentation marker in the checked file.
        "@subpage advanced_genetic_algorithm_operators", # Require this specific source or documentation marker in the checked file.
        "@subpage memetic_algorithm_components", # Require this specific source or documentation marker in the checked file.
        "@subpage advanced_ant_colony_optimization", # Require this specific source or documentation marker in the checked file.
        "@subpage cma_es_components" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\algorithms\particle-swarm.md" @( # Resolve this input relative to the repository before testing its content.
        "## Implemented communication topologies", # Require the named section in the checked documentation.
        "@subpage pso_communication_topologies" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\components\advanced-variable-neighborhood-search-variants.md" @( # Resolve this input relative to the repository before testing its content.
        "@page advanced_variable_neighborhood_search_variants" # Require this specific source or documentation marker in the checked file.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\Build-AdvancedIteratedGreedyDocumentation.ps1" @( # Resolve this input relative to the repository before testing its content.
        "Advanced Iterated Greedy Strategies", # Require this specific source or documentation marker in the checked file.
        "advanced-iterated-greedy-strategies.html", # Require this specific source or documentation marker in the checked file.
        "advanced-iterated-greedy-catalog.json", # Require this specific source or documentation marker in the checked file.
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\Build-LargeNeighborhoodSearchDocumentation.ps1" @( # Resolve this input relative to the repository before testing its content.
        "Large Neighborhood Search Components", # Require this specific source or documentation marker in the checked file.
        "large-neighborhood-search-components.html", # Require this specific source or documentation marker in the checked file.
        "large-neighborhood-search-component-catalog.json", # Require this specific source or documentation marker in the checked file.
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\components\large-neighborhood-search-components.md" @( # Resolve this input relative to the repository before testing its content.
        "@page large_neighborhood_search_components", # Require this specific source or documentation marker in the checked file.
        "lns.destroy.operator", # Require the stable component key used by discovery and documentation.
        "lns.repair.operator", # Require the stable component key used by discovery and documentation.
        "lns.acceptance.improving-only", # Require the stable component key used by discovery and documentation.
        "10.1007/3-540-49481-2_30", # Require the recorded publication DOI to remain present.
        "10.1287/trsc.1050.0135" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\Build-AdaptiveLargeNeighborhoodSearchDocumentation.ps1" @( # Resolve this input relative to the repository before testing its content.
        "Adaptive Large Neighborhood Search Components", # Require this specific source or documentation marker in the checked file.
        "adaptive-large-neighborhood-search-components.html", # Require this specific source or documentation marker in the checked file.
        "adaptive-large-neighborhood-search-component-catalog.json", # Require this specific source or documentation marker in the checked file.
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\components\adaptive-large-neighborhood-search-components.md" @( # Resolve this input relative to the repository before testing its content.
        "@page adaptive_large_neighborhood_search_components", # Require this specific source or documentation marker in the checked file.
        "alns.selection.roulette-independent", # Require the stable component key used by discovery and documentation.
        "alns.adaptation.segmented-reaction-factor", # Require the stable component key used by discovery and documentation.
        "alns.scoring.novel-outcome", # Require the stable component key used by discovery and documentation.
        "alns.acceptance.geometric-metropolis", # Require the stable component key used by discovery and documentation.
        "10.1287/trsc.1050.0135", # Require the recorded publication DOI to remain present.
        "10.1007/s10732-018-9377-x" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\Build-AdvancedAdaptiveLargeNeighborhoodSearchDocumentation.ps1" @( # Resolve this input relative to the repository before testing its content.
        "Advanced Adaptive Large Neighborhood Search Components", # Require this specific source or documentation marker in the checked file.
        "advanced-adaptive-large-neighborhood-search-components.html", # Require this specific source or documentation marker in the checked file.
        "advanced-adaptive-large-neighborhood-search-catalog.json", # Require this specific source or documentation marker in the checked file.
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\components\advanced-adaptive-large-neighborhood-search-components.md" @( # Resolve this input relative to the repository before testing its content.
        "@page advanced_adaptive_large_neighborhood_search_components", # Require this specific source or documentation marker in the checked file.
        "Pair-coupled segmented roulette", # Require this specific source or documentation marker in the checked file.
        "Alpha-UCB operator-pair selection", # Require this specific source or documentation marker in the checked file.
        "10.1002/net.21905", # Require the recorded publication DOI to remain present.
        "10.1007/s12532-021-00209-7", # Require the recorded publication DOI to remain present.
        "10.1007/s10732-018-9377-x" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\Build-AdvancedScatterSearchDocumentation.ps1" @( # Resolve this input relative to the repository before testing its content.
        "Advanced Scatter Search Strategies", # Require this specific source or documentation marker in the checked file.
        "advanced-scatter-search-strategies.html", # Require this specific source or documentation marker in the checked file.
        "advanced-scatter-search-catalog.json", # Require this specific source or documentation marker in the checked file.
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\components\advanced-scatter-search-strategies.md" @( # Resolve this input relative to the repository before testing its content.
        "@page advanced_scatter_search_strategies", # Require this specific source or documentation marker in the checked file.
        "ss.refset.update.dynamic-refresh", # Require the stable component key used by discovery and documentation.
        "ss.refset.update.two-tier", # Require the stable component key used by discovery and documentation.
        "ss.refset.rebuild.max-min", # Require the stable component key used by discovery and documentation.
        "ss.subsets.glover-types-1-4" # Require the stable component key used by discovery and documentation.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\Build-AdvancedGeneticAlgorithmDocumentation.ps1" @( # Resolve this input relative to the repository before testing its content.
        "Advanced Genetic Algorithm Operators", # Require this specific source or documentation marker in the checked file.
        "advanced-genetic-algorithm-operators.html", # Require this specific source or documentation marker in the checked file.
        "advanced-genetic-algorithm-catalog.json", # Require this specific source or documentation marker in the checked file.
        "formulaMode", # Require this specific source or documentation marker in the checked file.
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\components\advanced-genetic-algorithm-operators.md" @( # Resolve this input relative to the repository before testing its content.
        "@page advanced_genetic_algorithm_operators", # Require this specific source or documentation marker in the checked file.
        "ga.selection.linear-ranking", # Require the stable component key used by discovery and documentation.
        "ga.crossover.pmx", # Require the stable component key used by discovery and documentation.
        "ga.mutation.polynomial-bounded", # Require the stable component key used by discovery and documentation.
        "ga.replacement.steady-state" # Require the stable component key used by discovery and documentation.
    ) # Finish the markers required for this file before moving to the next check.
Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\Build-MemeticAlgorithmDocumentation.ps1" @( # Resolve this input relative to the repository before testing its content.
        "Memetic Algorithm Components", # Require this specific source or documentation marker in the checked file.
        "memetic-algorithm-components.html", # Require this specific source or documentation marker in the checked file.
        "memetic-algorithm-catalog.json", # Require this specific source or documentation marker in the checked file.
        "formulaMode", # Require this specific source or documentation marker in the checked file.
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\components\memetic-algorithm-components.md" @( # Resolve this input relative to the repository before testing its content.
        "@page memetic_algorithm_components", # Require this specific source or documentation marker in the checked file.
        "ma.local-search.adaptive-stagnation", # Require the stable component key used by discovery and documentation.
        "ma.learning.lamarckian", # Require the stable component key used by discovery and documentation.
        "ma.learning.baldwinian", # Require the stable component key used by discovery and documentation.
        "10.1109/TEVC.2005.850260" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.
Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\Build-AdvancedAntColonyDocumentation.ps1" @( # Resolve this input relative to the repository before testing its content.
        "Advanced Ant Colony Optimization", # Require this specific source or documentation marker in the checked file.
        "advanced-ant-colony-optimization.html", # Require this specific source or documentation marker in the checked file.
        "advanced-ant-colony-optimization-catalog.json", # Require this specific source or documentation marker in the checked file.
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\components\advanced-ant-colony-optimization.md" @( # Resolve this input relative to the repository before testing its content.
        "@page advanced_ant_colony_optimization", # Require this specific source or documentation marker in the checked file.
        "aco.transition.acs-pseudo-random-proportional", # Require the stable component key used by discovery and documentation.
        "aco.update.acs-local", # Require the stable component key used by discovery and documentation.
        "aco.memory.mmas-bounds", # Require the stable component key used by discovery and documentation.
        "10.1109/4235.585892", # Require the recorded publication DOI to remain present.
        "10.1016/S0167-739X(00)00043-1" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.
Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\Build-CmaEsDocumentation.ps1" @( # Resolve this input relative to the repository before testing its content.
        "CMA-ES Components", # Require this specific source or documentation marker in the checked file.
        "cma-es-components.html", # Require this specific source or documentation marker in the checked file.
        "cma-es-component-catalog.json", # Require this specific source or documentation marker in the checked file.
        "formulaMode", # Require this specific source or documentation marker in the checked file.
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    ) # Finish the markers required for this file before moving to the next check.

Require-Contains <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> <# Check the specified source or rendered artifact for its required markers. #> `
    "docs\pages\components\cma-es-components.md" @( # Resolve this input relative to the repository before testing its content.
        "@page cma_es_components", # Require this specific source or documentation marker in the checked file.
        "cma.sampling.multivariate-normal", # Require the stable component key used by discovery and documentation.
        "cma.step-size.csa", # Require the stable component key used by discovery and documentation.
        "cma.covariance.rank-one", # Require the stable component key used by discovery and documentation.
        "cma.covariance.rank-mu", # Require the stable component key used by discovery and documentation.
        "cma.covariance.active", # Require the stable component key used by discovery and documentation.
        "cma.variant.separable", # Require the stable component key used by discovery and documentation.
        "cma.restart.ipop", # Require the stable component key used by discovery and documentation.
        "cma.restart.bipop", # Require the stable component key used by discovery and documentation.
        "10.1162/106365601750190398", # Require the recorded publication DOI to remain present.
        "10.1162/106365603321828970", # Require the recorded publication DOI to remain present.
        "10.1145/1830761.1830788", # Require the recorded publication DOI to remain present.
        "10.1007/978-3-540-87700-4_30", # Require the recorded publication DOI to remain present.
        "10.1109/CEC.2005.1554902", # Require the recorded publication DOI to remain present.
        "10.1145/1570256.1570333" # Require the recorded publication DOI to remain present.
    ) # Finish the markers required for this file before moving to the next check.

$readme = Read-Utf8 "README.md" # Set the readme for the operations that follow.

foreach ($marker in @( # Check the required documentation markers one at a time.
    "## Scientific components", # Use this heading to identify and organize the associated documentation section.
    "PSO Communication Topology Catalog",
    "components/pso-communication-topologies.html", # Identify the source or generated artifact consumed by this operation.
    "components/simulated-annealing-cooling-schedules.html", # Identify the source or generated artifact consumed by this operation.
    "components/threshold-accepting-schedules.html", # Identify the source or generated artifact consumed by this operation.
    "components/acceptance-based-trajectory-methods.html", # Identify the source or generated artifact consumed by this operation.
    "components/tabu-search-memory-control-strategies.html", # Identify the source or generated artifact consumed by this operation.
    "components/advanced-variable-neighborhood-search-variants.html", # Identify the source or generated artifact consumed by this operation.
    "components/path-relinking-strategies.html", # Identify the source or generated artifact consumed by this operation.
    "components/advanced-iterated-greedy-strategies.html", # Identify the source or generated artifact consumed by this operation.
    "components/advanced-scatter-search-strategies.html", # Identify the source or generated artifact consumed by this operation.
    "components/advanced-genetic-algorithm-operators.html", # Identify the source or generated artifact consumed by this operation.
    "components/memetic-algorithm-components.html", # Identify the source or generated artifact consumed by this operation.
    "components/advanced-ant-colony-optimization.html", # Identify the source or generated artifact consumed by this operation.
    "components/cma-es-components.html", # Identify the source or generated artifact consumed by this operation.
    "components/large-neighborhood-search-components.html", # Identify the source or generated artifact consumed by this operation.
    "components/adaptive-large-neighborhood-search-components.html", # Identify the source or generated artifact consumed by this operation.
    "components/advanced-adaptive-large-neighborhood-search-components.html" # Identify the source or generated artifact consumed by this operation.
)) {
    if (-not $readme.Contains($marker)) { # Check that this source or generated artifact contains the required marker.
        throw "README documentation parity: missing '$marker'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish checking this marker before advancing the required list.

if ($readme.Contains("</table>`n###") -or
    $readme.Contains("</table>`r`n###")) { # Look for the expected text or key in the selected input.
    throw "README rendering parity: a Markdown family heading immediately follows an HTML table without a blank line." # Report the missing marker so the affected input can be identified.
} # Continue only after the expected content has been found.

foreach ($heading in @(
    "### Swarm intelligence", # Use this heading to identify and organize the associated documentation section.
    "### Evolutionary methods", # Use this heading to identify and organize the associated documentation section.
    "### Trajectory-based methods", # Use this heading to identify and organize the associated documentation section.
    "### Hybrid / memetic methods" # Use this heading to identify and organize the associated documentation section.
)) { # Finish collecting the input list before processing its entries.
    if (-not $readme.Contains($heading)) { # Check that this source or generated artifact contains the required marker.
        throw "README rendering parity: missing family heading '$heading'." # Report the missing marker so the affected input can be identified.
    } # Continue only after the expected content has been found.
} # Finish the per-entry work before advancing the enumeration.

Write-Host <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the validation or build status after its checks complete. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> <# Emit the operation status to the runner log. #> `
    "Scientific component documentation parity passed: PSO/VNS/Threshold-Accepting/Dueck-Acceptance/Path-Relinking/Advanced-IG/Advanced-SS/Advanced-GA/Memetic/Advanced-ACO/CMA-ES component builders wired." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
