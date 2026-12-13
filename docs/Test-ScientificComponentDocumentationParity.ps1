[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
)

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Read-Utf8([string]$Relative) { # Resolve an input relative to the configured root and read it as UTF-8.
    $path = Join-Path $Root $Relative # Resolve the requested file against the supplied repository root.

    if (-not (Test-Path -LiteralPath $path)) { # Report a missing input before attempting to open it.
        throw "Scientific component documentation parity: missing '$Relative'."
    }

    return [System.IO.File]::ReadAllText( # Return the complete decoded text to the caller.
        $path, # Supply the already resolved file path to the read operation.
        [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.
}

function Require-Contains(
    [string]$Relative,
    [string[]]$Markers) {

    $text = Read-Utf8 $Relative # Read the requested source with explicit UTF-8 decoding.

    foreach ($marker in $Markers) {
        if (-not $text.Contains($marker)) {
            throw "Scientific component documentation parity: '$Relative' is missing '$marker'."
        }
    }
}

$version = # Read the repository version associated with the documentation.
    (Read-Utf8 "version.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$versionText = [version]([string]$version.version)

if ($versionText -lt [version]"0.27.1") {
    throw "Scientific component documentation parity: expected repository version 0.27.1 or later."
}

$catalog = # Hold the parsed catalog used to resolve the requested algorithm.
    (Read-Utf8 "docs\pso-topology-catalog.json") |
    ConvertFrom-Json # Decode the serialized input into objects for field-based access.

$entries = @($catalog.entries)

if ($entries.Count -ne 10) {
    throw "PSO topology documentation: expected exactly ten implemented topology entries."
}

$ids =
    @($entries | ForEach-Object { [string]$_.id })

$expectedIds = @(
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
)

foreach ($id in $expectedIds) {
    if ($ids -notcontains $id) {
        throw "PSO topology documentation: catalog is missing '$id'."
    }
}

$defaultEntries =
    @($entries | Where-Object { [bool]$_.inDefaultCatalog })

if ($defaultEntries.Count -ne 8) {
    throw "PSO topology documentation: expected eight PsoTopologyCatalog.CreateDefaults entries."
}

$parameterDefaults =
    @($entries | Where-Object { [bool]$_.isPsoParameterDefault })

if ($parameterDefaults.Count -ne 1 -or
    [string]$parameterDefaults[0].id -ne "fully-connected") {
    throw "PSO topology documentation: Fully Connected must be the unique PsoParameters default."
}

$dcluster =
    @($entries | Where-Object id -eq "dcluster-exact")

if ($dcluster.Count -ne 1) {
    throw "PSO topology documentation: DCluster entry is missing."
}

if ([string]$dcluster[0].dynamics -ne "FitnessDynamic" -or
    [string]$dcluster[0].requiredData -ne "CurrentFitness") {
    throw "PSO topology documentation: DCluster dynamic metadata is incorrect."
}

if (-not ([string]$dcluster[0].parameters).Contains("N=p(p+1)")) {
    throw "PSO topology documentation: DCluster N=p(p+1) condition is missing."
}

$topologySources = @{
    "fully-connected" = "FullyConnectedTopology.cs"
    "ring" = "RingTopology.cs"
    "hub-and-spoke" = "HubAndSpokeTopology.cs"
    "toroidal-von-neumann" = "ToroidalVonNeumannTopology.cs"
    "random-connected" = "RandomConnectedTopology.cs"
    "clustered-general" = "ClusteredTopology.cs"
    "small-world-watts-strogatz" = "WattsStrogatzSmallWorldTopology.cs"
    "scale-free-barabasi-albert" = "BarabasiAlbertScaleFreeTopology.cs"
    "dcluster-exact" = "DClusterTopology.cs"
    "custom-graph" = "CustomGraphTopology.cs"
}

foreach ($id in $topologySources.Keys) {
    $relative =
        "src\MetaheuristicsPlatform\Algorithms\PSO\Topologies\" +
        $topologySources[$id]

    Require-Contains $relative @(
        '"' + $id + '"'
    )
}

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\PSO\Topologies\DClusterTopology.cs" @(
        "FitnessDynamic",
        "CurrentFitness",
        "ClusterSize * (ClusterSize + 1)",
        "CompareWorstFirst",
        "10.1007/s11047-014-9465-2"
    )

Require-Contains `
    "src\MetaheuristicsPlatform\Algorithms\PSO\ParticleSwarmOptimizer.cs" @(
        "implicitFullyConnectedCanonical",
        "EnsureGraph",
        "PsoTopologyDynamics.FitnessDynamic",
        "graphHolder.Graph = null"
    )

Require-Contains `
    "docs\pages\components\pso-communication-topologies.md" @(
        "@page pso_communication_topologies",
        "fully-connected",
        "ring",
        "hub-and-spoke",
        "toroidal-von-neumann",
        "random-connected",
        "clustered-general",
        "small-world-watts-strogatz",
        "scale-free-barabasi-albert",
        "dcluster-exact",
        "custom-graph",
        "N=p(p+1)",
        "10.1007/s11047-014-9465-2"
    )

Require-Contains `
    "docs\Build-PsoTopologyDocumentation.ps1" @(
        "PSO Communication Topology Catalog",
        "pso-topology-catalog.json",
        "Scientific components",
        "particle-swarm.html"
    )

Require-Contains `
    "docs\Build-AdvancedVariableNeighborhoodDocumentation.ps1" @(
        "Advanced Variable Neighborhood Search Variants",
        "advanced-variable-neighborhood-search-variants.html",
        "Scientific components"
    )

Require-Contains `
    "docs\Build-ThresholdAcceptingScheduleDocumentation.ps1" @(
        "Threshold Accepting Schedules",
        "threshold-accepting-schedules.html",
        "threshold-accepting-schedule-catalog.json",
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    )

Require-Contains `
    "docs\Build-AcceptanceBasedTrajectoryDocumentation.ps1" @(
        "Acceptance-Based Trajectory Methods",
        "acceptance-based-trajectory-methods.html",
        "acceptance-based-trajectory-catalog.json",
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    )

Require-Contains `
    "docs\Build-PathRelinkingStrategyDocumentation.ps1" @(
        "Advanced Path Relinking Strategies",
        "path-relinking-strategies.html",
        "path-relinking-strategy-catalog.json",
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    )

Require-Contains `
    "docs\build-documentation.ps1" @(
        "Build-PsoTopologyDocumentation.ps1",
        "Build-AdvancedVariableNeighborhoodDocumentation.ps1",
        "Build-ThresholdAcceptingScheduleDocumentation.ps1",
        "Build-AcceptanceBasedTrajectoryDocumentation.ps1",
        "Build-PathRelinkingStrategyDocumentation.ps1",
        "Build-AdvancedIteratedGreedyDocumentation.ps1",
        "Build-LargeNeighborhoodSearchDocumentation.ps1",
        "Build-AdaptiveLargeNeighborhoodSearchDocumentation.ps1",
        "Build-AdvancedAdaptiveLargeNeighborhoodSearchDocumentation.ps1",
        "Build-AdvancedScatterSearchDocumentation.ps1",
        "Build-AdvancedGeneticAlgorithmDocumentation.ps1",
        "Build-MemeticAlgorithmDocumentation.ps1",
        "Build-AdvancedAntColonyDocumentation.ps1",
        "Build-CmaEsDocumentation.ps1"
    )

Require-Contains `
    "docs\mainpage.md" @(
        "@subpage pso_communication_topologies",
        "@subpage advanced_variable_neighborhood_search_variants",
        "@subpage threshold_accepting_schedules",
        "@subpage acceptance_based_trajectory_methods",
        "@subpage path_relinking_strategies",
        "@subpage advanced_iterated_greedy_strategies",
        "@subpage large_neighborhood_search_components",
        "@subpage adaptive_large_neighborhood_search_components",
        "@subpage advanced_adaptive_large_neighborhood_search_components",
        "@subpage advanced_scatter_search_strategies",
        "@subpage advanced_genetic_algorithm_operators",
        "@subpage memetic_algorithm_components",
        "@subpage advanced_ant_colony_optimization",
        "@subpage cma_es_components"
    )

Require-Contains `
    "docs\pages\algorithms\particle-swarm.md" @(
        "## Implemented communication topologies",
        "@subpage pso_communication_topologies"
    )

Require-Contains `
    "docs\pages\components\advanced-variable-neighborhood-search-variants.md" @(
        "@page advanced_variable_neighborhood_search_variants"
    )

Require-Contains `
    "docs\Build-AdvancedIteratedGreedyDocumentation.ps1" @(
        "Advanced Iterated Greedy Strategies",
        "advanced-iterated-greedy-strategies.html",
        "advanced-iterated-greedy-catalog.json",
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    )

Require-Contains `
    "docs\Build-LargeNeighborhoodSearchDocumentation.ps1" @(
        "Large Neighborhood Search Components",
        "large-neighborhood-search-components.html",
        "large-neighborhood-search-component-catalog.json",
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    )

Require-Contains `
    "docs\pages\components\large-neighborhood-search-components.md" @(
        "@page large_neighborhood_search_components",
        "lns.destroy.operator",
        "lns.repair.operator",
        "lns.acceptance.improving-only",
        "10.1007/3-540-49481-2_30",
        "10.1287/trsc.1050.0135"
    )

Require-Contains `
    "docs\Build-AdaptiveLargeNeighborhoodSearchDocumentation.ps1" @(
        "Adaptive Large Neighborhood Search Components",
        "adaptive-large-neighborhood-search-components.html",
        "adaptive-large-neighborhood-search-component-catalog.json",
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    )

Require-Contains `
    "docs\pages\components\adaptive-large-neighborhood-search-components.md" @(
        "@page adaptive_large_neighborhood_search_components",
        "alns.selection.roulette-independent",
        "alns.adaptation.segmented-reaction-factor",
        "alns.scoring.novel-outcome",
        "alns.acceptance.geometric-metropolis",
        "10.1287/trsc.1050.0135",
        "10.1007/s10732-018-9377-x"
    )

Require-Contains `
    "docs\Build-AdvancedAdaptiveLargeNeighborhoodSearchDocumentation.ps1" @(
        "Advanced Adaptive Large Neighborhood Search Components",
        "advanced-adaptive-large-neighborhood-search-components.html",
        "advanced-adaptive-large-neighborhood-search-catalog.json",
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    )

Require-Contains `
    "docs\pages\components\advanced-adaptive-large-neighborhood-search-components.md" @(
        "@page advanced_adaptive_large_neighborhood_search_components",
        "Pair-coupled segmented roulette",
        "Alpha-UCB operator-pair selection",
        "10.1002/net.21905",
        "10.1007/s12532-021-00209-7",
        "10.1007/s10732-018-9377-x"
    )

Require-Contains `
    "docs\Build-AdvancedScatterSearchDocumentation.ps1" @(
        "Advanced Scatter Search Strategies",
        "advanced-scatter-search-strategies.html",
        "advanced-scatter-search-catalog.json",
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    )

Require-Contains `
    "docs\pages\components\advanced-scatter-search-strategies.md" @(
        "@page advanced_scatter_search_strategies",
        "ss.refset.update.dynamic-refresh",
        "ss.refset.update.two-tier",
        "ss.refset.rebuild.max-min",
        "ss.subsets.glover-types-1-4"
    )

Require-Contains `
    "docs\Build-AdvancedGeneticAlgorithmDocumentation.ps1" @(
        "Advanced Genetic Algorithm Operators",
        "advanced-genetic-algorithm-operators.html",
        "advanced-genetic-algorithm-catalog.json",
        "formulaMode",
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    )

Require-Contains `
    "docs\pages\components\advanced-genetic-algorithm-operators.md" @(
        "@page advanced_genetic_algorithm_operators",
        "ga.selection.linear-ranking",
        "ga.crossover.pmx",
        "ga.mutation.polynomial-bounded",
        "ga.replacement.steady-state"
    )
Require-Contains `
    "docs\Build-MemeticAlgorithmDocumentation.ps1" @(
        "Memetic Algorithm Components",
        "memetic-algorithm-components.html",
        "memetic-algorithm-catalog.json",
        "formulaMode",
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    )

Require-Contains `
    "docs\pages\components\memetic-algorithm-components.md" @(
        "@page memetic_algorithm_components",
        "ma.local-search.adaptive-stagnation",
        "ma.learning.lamarckian",
        "ma.learning.baldwinian",
        "10.1109/TEVC.2005.850260"
    )
Require-Contains `
    "docs\Build-AdvancedAntColonyDocumentation.ps1" @(
        "Advanced Ant Colony Optimization",
        "advanced-ant-colony-optimization.html",
        "advanced-ant-colony-optimization-catalog.json",
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    )

Require-Contains `
    "docs\pages\components\advanced-ant-colony-optimization.md" @(
        "@page advanced_ant_colony_optimization",
        "aco.transition.acs-pseudo-random-proportional",
        "aco.update.acs-local",
        "aco.memory.mmas-bounds",
        "10.1109/4235.585892",
        "10.1016/S0167-739X(00)00043-1"
    )
Require-Contains `
    "docs\Build-CmaEsDocumentation.ps1" @(
        "CMA-ES Components",
        "cma-es-components.html",
        "cma-es-component-catalog.json",
        "formulaMode",
        "formula-note", # Require the documented markup used for prose attached to a formula.
        "mathjax@3.2.2/es5/tex-chtml.js" # Require the expected MathJax renderer in the generated page.
    )

Require-Contains `
    "docs\pages\components\cma-es-components.md" @(
        "@page cma_es_components",
        "cma.sampling.multivariate-normal",
        "cma.step-size.csa",
        "cma.covariance.rank-one",
        "cma.covariance.rank-mu",
        "cma.covariance.active",
        "cma.variant.separable",
        "cma.restart.ipop",
        "cma.restart.bipop",
        "10.1162/106365601750190398",
        "10.1162/106365603321828970",
        "10.1145/1830761.1830788",
        "10.1007/978-3-540-87700-4_30",
        "10.1109/CEC.2005.1554902",
        "10.1145/1570256.1570333"
    )

$readme = Read-Utf8 "README.md"

foreach ($marker in @( # Check the required documentation markers one at a time.
    "## Scientific components",
    "PSO Communication Topology Catalog",
    "components/pso-communication-topologies.html",
    "components/simulated-annealing-cooling-schedules.html",
    "components/threshold-accepting-schedules.html",
    "components/acceptance-based-trajectory-methods.html",
    "components/tabu-search-memory-control-strategies.html",
    "components/advanced-variable-neighborhood-search-variants.html",
    "components/path-relinking-strategies.html",
    "components/advanced-iterated-greedy-strategies.html",
    "components/advanced-scatter-search-strategies.html",
    "components/advanced-genetic-algorithm-operators.html",
    "components/memetic-algorithm-components.html",
    "components/advanced-ant-colony-optimization.html",
    "components/cma-es-components.html",
    "components/large-neighborhood-search-components.html",
    "components/adaptive-large-neighborhood-search-components.html",
    "components/advanced-adaptive-large-neighborhood-search-components.html"
)) {
    if (-not $readme.Contains($marker)) {
        throw "README documentation parity: missing '$marker'."
    }
}

if ($readme.Contains("</table>`n###") -or
    $readme.Contains("</table>`r`n###")) {
    throw "README rendering parity: a Markdown family heading immediately follows an HTML table without a blank line."
}

foreach ($heading in @(
    "### Swarm intelligence",
    "### Evolutionary methods",
    "### Trajectory-based methods",
    "### Hybrid / memetic methods"
)) {
    if (-not $readme.Contains($heading)) {
        throw "README rendering parity: missing family heading '$heading'."
    }
}

Write-Host `
    "Scientific component documentation parity passed: PSO/VNS/Threshold-Accepting/Dueck-Acceptance/Path-Relinking/Advanced-IG/Advanced-SS/Advanced-GA/Memetic/Advanced-ACO/CMA-ES component builders wired." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.
