namespace MetaheuristicsPlatform.Catalog; // Keep the static registry alongside the public catalog contracts.

/// <summary>Lists known algorithm identities and their implementation metadata.</summary>
public static class MetaheuristicCatalog // Lists known algorithm identities and their implementation metadata.
{ // Keep the implementation and owned state for MetaheuristicCatalog within this type.
    private static readonly MetaheuristicCatalogEntry[] Entries = // Keep all registrations in one static array for enumeration and lookup indexing.
    [ // Begin the ordered catalog registrations.
        new( // Start the catalog registration for this algorithm variant.
            "particle-swarm", // Use this stable variant key for lookup.
            "Particle Swarm Optimization", // Display this name when browsing catalog entries.
            "ParticleSwarmOptimizer", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(ND) per iteration for the canonical graphless fast path; topology/social policies may add overhead", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND)", // Store the stated storage requirement as catalog metadata.
            "Continuous bounded search spaces; generic platform infrastructure also supports alternative social/topology policies", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/PSO/ParticleSwarmOptimizer.cs", // Locate the implementation relative to the repository root.
            "Kennedy & Eberhart (1995), Particle Swarm Optimization, IEEE ICNN; Clerc & Kennedy (2002), The particle swarm — explosion, stability, and convergence in a multidimensional complex space, IEEE TEC 6(1), 58–73", // Carry the selected scientific citation with this entry.
            "10.1109/4235.985692", // Store the recorded DOI alongside the textual citation.
            "Flat particle-major buffers, deterministic target-owned RNG streams, graphless fully-connected canonical fast path, calibrated movement/evaluation parallelism."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "artificial-bee-colony-karaboga-basturk-2007", // Use this stable variant key for lookup.
            "Artificial Bee Colony", // Display this name when browsing catalog entries.
            "ArtificialBeeColonyOptimizer", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(SD) per complete cycle plus objective-evaluation cost", // Store the stated runtime cost and its scope as catalog metadata.
            "O(SD+S)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization with probabilistic recruitment and explicit source abandonment", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/ArtificialBeeColony/ArtificialBeeColonyOptimizer.cs", // Locate the implementation relative to the repository root.
            "Karaboga & Basturk (2007), A Powerful and Efficient Algorithm for Numerical Function Optimization: Artificial Bee Colony (ABC) Algorithm, Journal of Global Optimization 39(3), 459-471", // Carry the selected scientific citation with this entry.
            "10.1007/s10898-007-9149-x", // Store the recorded DOI alongside the textual citation.
            "Canonical employed/onlooker/scout phases, one-coordinate source perturbation, proportional onlooker selection, greedy replacement, abandonment trials and exact OptimizationContext accounting."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "firefly-algorithm-yang-2009", // Use this stable variant key for lookup.
            "Firefly Algorithm", // Display this name when browsing catalog entries.
            "FireflyOptimizer", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(N^2*D) pairwise movement work per complete iteration plus up to O(N^2) objective evaluations", // Store the stated runtime cost and its scope as catalog metadata.
            "O(N*D)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free multimodal optimization with distance-dependent attraction", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/Firefly/FireflyOptimizer.cs", // Locate the implementation relative to the repository root.
            "Yang (2009), Firefly Algorithms for Multimodal Optimization, Stochastic Algorithms: Foundations and Applications, LNCS 5792, 169-178", // Carry the selected scientific citation with this entry.
            "10.1007/978-3-642-04944-6_14", // Store the recorded DOI alongside the textual citation.
            "Sequential objective-sense-symmetric pairwise attraction with beta(r)=beta0*exp(-gamma*r^2), additive alpha*(U-1/2) randomization, bounded repair and exact OptimizationContext accounting."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "harmony-search-geem-kim-loganathan-2001", // Use this stable variant key for lookup.
            "Harmony Search", // Display this name when browsing catalog entries.
            "HarmonySearchOptimizer", // Identify the implementation type recorded for this entry.
            "other-metaheuristics", // Use this category key for filtering and grouping.
            "Other / music-inspired methods", // Display the scientific family label separately from its key.
            "O(H*D) initialization; O(D+H) per improvisation plus one objective evaluation", // Store the stated runtime cost and its scope as catalog metadata.
            "O(H*D)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization using Harmony Memory consideration, pitch adjustment and worst-harmony replacement", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/HarmonySearch/HarmonySearchOptimizer.cs", // Locate the implementation relative to the repository root.
            "Geem, Kim & Loganathan (2001), A New Heuristic Optimization Algorithm: Harmony Search, SIMULATION 76(2), 60-68", // Carry the selected scientific citation with this entry.
            "10.1177/003754970107600201", // Store the recorded DOI alongside the textual citation.
            "Canonical fixed-parameter HMS/HMCR/PAR/absolute-bandwidth improvisation, objective-sense-symmetric worst-harmony replacement and exact OptimizationContext accounting."),        new( // Describe the implementation characteristics associated with this entry.
            "improved-harmony-search-mahdavi-fesanghary-damangir-2007", // Use this stable variant key for lookup.
            "Improved Harmony Search", // Display this name when browsing catalog entries.
            "ImprovedHarmonySearchOptimizer", // Identify the implementation type recorded for this entry.
            "other-metaheuristics", // Use this category key for filtering and grouping.
            "Other / music-inspired methods", // Display the scientific family label separately from its key.
            "O(H*D) initialization; O(D+H) per improvisation plus O(1) PAR/bw scheduling and one objective evaluation", // Store the stated runtime cost and its scope as catalog metadata.
            "O(H*D)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization using fixed HMCR with linearly increasing PAR and exponentially decreasing bandwidth", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/HarmonySearch/ImprovedHarmonySearchOptimizer.cs", // Locate the implementation relative to the repository root.
            "Mahdavi, Fesanghary & Damangir (2007), An improved harmony search algorithm for solving optimization problems, Applied Mathematics and Computation 188(2), 1567-1579", // Carry the selected scientific citation with this entry.
            "10.1016/j.amc.2006.11.033", // Store the recorded DOI alongside the textual citation.
            "Canonical IHS parameter control: fixed HMCR, published linear PAR schedule, published exponential absolute-bandwidth schedule, HS improvisation and strict worst-harmony replacement."),        new( // Describe the implementation characteristics associated with this entry.
            "global-best-harmony-search-omran-mahdavi-2008", // Use this stable variant key for lookup.
            "Global-best Harmony Search", // Display this name when browsing catalog entries.
            "GlobalBestHarmonySearchOptimizer", // Identify the implementation type recorded for this entry.
            "other-metaheuristics", // Use this category key for filtering and grouping.
            "Other / music-inspired methods", // Display the scientific family label separately from its key.
            "O(H*D) initialization; O(D+H) per improvisation plus O(1) dynamic PAR and one objective evaluation", // Store the stated runtime cost and its scope as catalog metadata.
            "O(H*D)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization using fixed HMCR, dynamic PAR and bandwidth-free global-best cross-coordinate pitch adjustment", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/HarmonySearch/GlobalBestHarmonySearchOptimizer.cs", // Locate the implementation relative to the repository root.
            "Omran & Mahdavi (2008), Global-best harmony search, Applied Mathematics and Computation 198(2), 643-656", // Carry the selected scientific citation with this entry.
            "10.1016/j.amc.2007.09.004", // Store the recorded DOI alongside the textual citation.
            "Canonical GHS: dynamic IHS-style PAR, no bandwidth parameter, pitch adjustment x_i^new=x_k^best with random decision-variable k, strict worst-harmony replacement and explicit bounded-platform repair."),        new( // Describe the implementation characteristics associated with this entry.
            "self-adaptive-global-best-harmony-search-pan-suganthan-tasgetiren-liang-2010", // Use this stable variant key for lookup.
            "Self-Adaptive Global-best Harmony Search", // Display this name when browsing catalog entries.
            "SelfAdaptiveGlobalBestHarmonySearchOptimizer", // Identify the implementation type recorded for this entry.
            "other-metaheuristics", // Use this category key for filtering and grouping.
            "Other / music-inspired methods", // Display the scientific family label separately from its key.
            "O(H*D) initialization; O(D+H) expected per improvisation plus periodic O(LP) success-parameter learning", // Store the stated runtime cost and its scope as catalog metadata.
            "O(H*D+LP)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization using successful-parameter learning, truncated-normal HMCR/PAR sampling, piecewise dynamic bandwidth and corresponding-coordinate global-best pitch adjustment", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/HarmonySearch/SelfAdaptiveGlobalBestHarmonySearchOptimizer.cs", // Locate the implementation relative to the repository root.
            "Pan, Suganthan, Tasgetiren & Liang (2010), A self-adaptive global best harmony search algorithm for continuous optimization problems, Applied Mathematics and Computation 216(3), 830-848", // Carry the selected scientific citation with this entry.
            "10.1016/j.amc.2010.01.088", // Store the recorded DOI alongside the textual citation.
            "Canonical SGHS scientific controls with successful HMCR/PAR learning, fixed Gaussian standard deviations, bounded normal sampling, piecewise BW and x_i^new=x_i^best pitch exploitation."),        new( // Describe the implementation characteristics associated with this entry.
            "novel-global-harmony-search-zou-gao-wu-li-2010", // Use this stable variant key for lookup.
            "Novel Global Harmony Search", // Display this name when browsing catalog entries.
            "NovelGlobalHarmonySearchOptimizer", // Identify the implementation type recorded for this entry.
            "other-metaheuristics", // Use this category key for filtering and grouping.
            "Other / music-inspired methods", // Display the scientific family label separately from its key.
            "O(H*D) initialization; O(H+D) per improvisation plus one objective evaluation", // Store the stated runtime cost and its scope as catalog metadata.
            "O(H*D)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization using reflected-best position updating, low-probability genetic mutation and unconditional worst-harmony replacement", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/HarmonySearch/NovelGlobalHarmonySearchOptimizer.cs", // Locate the implementation relative to the repository root.
            "Zou, Gao, Wu, Li & Li (2010), A novel global harmony search algorithm for reliability problems, Computers & Industrial Engineering 58(2), 307-316", // Carry the selected scientific citation with this entry.
            "10.1016/j.cie.2009.11.003", // Store the recorded DOI alongside the textual citation.
            "Canonical NGHS: no HMCR/PAR/BW, reflected endpoint x_R=clip(2*x_best-x_worst), interpolation from x_worst toward x_R, coordinate mutation with p_m, and unconditional replacement of the current worst harmony."),        new( // Describe the implementation characteristics associated with this entry.
            "parameter-setting-free-harmony-search-geem-sim-2010", // Use this stable variant key for lookup.
            "Parameter-Setting-Free Harmony Search", // Display this name when browsing catalog entries.
            "ParameterSettingFreeHarmonySearchOptimizer", // Identify the implementation type recorded for this entry.
            "other-metaheuristics", // Use this category key for filtering and grouping.
            "Other / music-inspired methods", // Display the scientific family label separately from its key.
            "O(H*D) memory plus O(H*D) adaptive-rate recomputation per performance improvisation and one objective evaluation", // Store the stated runtime cost and its scope as catalog metadata.
            "O(H*D)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization with an Operation Type Matrix that learns variable-specific HMCR/PAR from surviving random, memory and pitch operations", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/HarmonySearch/ParameterSettingFreeHarmonySearchOptimizer.cs", // Locate the implementation relative to the repository root.
            "Geem & Sim (2010), Parameter-setting-free harmony search algorithm, Applied Mathematics and Computation 217(8), 3881-3889", // Carry the selected scientific citation with this entry.
            "10.1016/j.amc.2010.09.049", // Store the recorded DOI alongside the textual citation.
            "Conventional PSF-HS: random tuning, HMCR=PAR=0.5 rehearsal, OTM-coupled strict replacement, then per-variable HMCR=count(Memory or Pitch)/HMS and PAR=count(Pitch)/count(Memory or Pitch)."),        new( // Describe the implementation characteristics associated with this entry.
            "advanced-parameter-setting-free-harmony-search-iteration-jeong-park-geem-sim-2020", // Use this stable variant key for lookup.
            "Advanced Parameter-Setting-Free Harmony Search - Iteration Scheme", // Display this name when browsing catalog entries.
            "AdvancedParameterSettingFreeHarmonySearchIterationOptimizer", // Identify the implementation type recorded for this entry.
            "other-metaheuristics", // Use this category key for filtering and grouping.
            "Other / music-inspired methods", // Display the scientific family label separately from its key.
            "O(H*D) initialization; O(H+D) per improvisation plus one objective evaluation", // Store the stated runtime cost and its scope as catalog metadata.
            "O(H*D)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization with sigmoid iteration/dimension HMCR and dimension-aware PAR without OTM", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/HarmonySearch/AdvancedParameterSettingFreeHarmonySearchIterationOptimizer.cs", // Locate the implementation relative to the repository root.
            "Jeong, Park, Geem & Sim (2020), Advanced Parameter-Setting-Free Harmony Search Algorithm, Applied Sciences 10(7), 2586", // Carry the selected scientific citation with this entry.
            "10.3390/app10072586", // Store the recorded DOI alongside the textual citation.
            "Iteration APSF-HS only: HMCR=0.5+0.5*sigmoid(10*t/NI-5/log(D)); PAR=HMCR*sigmoid(4/D-2); fixed problem-scale bandwidth; no OTM and no object-dependent scheme."),        new( // Describe the implementation characteristics associated with this entry.
            "advanced-parameter-setting-free-harmony-search-object-jeong-park-geem-sim-2020", // Use this stable variant key for lookup.
            "Advanced Parameter-Setting-Free Harmony Search - Object Scheme", // Display this name when browsing catalog entries.
            "AdvancedParameterSettingFreeHarmonySearchObjectOptimizer", // Identify the implementation type recorded for this entry.
            "other-metaheuristics", // Use this category key for filtering and grouping.
            "Other / music-inspired methods", // Display the scientific family label separately from its key.
            "O(H*D) memory; O(H+D) per improvisation; O(H) HM-mean updates; Equation (9) at HMS block boundaries", // Store the stated runtime cost and its scope as catalog metadata.
            "O(H*D)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous minimization with a known target objective, target-dependent HMCR/PAR and object-only adaptive pitch bandwidth", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/HarmonySearch/AdvancedParameterSettingFreeHarmonySearchObjectOptimizer.cs", // Locate the implementation relative to the repository root.
            "Jeong, Park, Geem & Sim (2020), Advanced Parameter-Setting-Free Harmony Search Algorithm, Applied Sciences 10(7), 2586", // Carry the selected scientific citation with this entry.
            "10.3390/app10072586", // Store the recorded DOI alongside the textual citation.
            "Object APSF-HS: Equations (7),(8),(9); minimization-only target semantics; first-HMS rehearsal; no OTM; adaptive bandwidth by HM-mean progress."),        new( // Describe the implementation characteristics associated with this entry.
            "differential-harmony-search-chakraborty-roy-das-jain-abraham-2009", // Use this stable variant key for lookup.
            "Differential Harmony Search", // Display this name when browsing catalog entries.
            "DifferentialHarmonySearchOptimizer", // Identify the implementation type recorded for this entry.
            "other-metaheuristics", // Use this category key for filtering and grouping.
            "Other / music-inspired methods", // Display the scientific family label separately from its key.
            "O(H*D) memory plus variant-specific improvisation work", // Store the stated runtime cost and its scope as catalog metadata.
            "O(H*D)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free minimization or maximization.", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/HarmonySearch/DifferentialHarmonySearchOptimizer.cs", // Locate the implementation relative to the repository root.
            "P. Chakraborty, G. G. Roy, S. Das, D. Jain, A. Abraham (2009), An Improved Harmony Search Algorithm with Differential Mutation Operator, Fundamenta Informaticae 95(4), 401-426", // Carry the selected scientific citation with this entry.
            "10.3233/FI-2009-157", // Store the recorded DOI alongside the textual citation.
            "Exact DHS structure: HS memory/random intermediate vector followed by DE/rand/1-style differential mutation with one F~U[0,1] and two distinct HM members; strict objective-sense replacement."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "exploratory-harmony-search-das-mukhopadhyay-roy-abraham-panigrahi-2011", // Use this stable variant key for lookup.
            "Exploratory Harmony Search", // Display this name when browsing catalog entries.
            "ExploratoryHarmonySearchOptimizer", // Identify the implementation type recorded for this entry.
            "other-metaheuristics", // Use this category key for filtering and grouping.
            "Other / music-inspired methods", // Display the scientific family label separately from its key.
            "O(H*D) memory plus variant-specific improvisation work", // Store the stated runtime cost and its scope as catalog metadata.
            "O(H*D)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free global numerical optimization.", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/HarmonySearch/ExploratoryHarmonySearchOptimizer.cs", // Locate the implementation relative to the repository root.
            "S. Das, A. Mukhopadhyay, A. Roy, A. Abraham, B. K. Panigrahi (2011), Exploratory Power of the Harmony Search Algorithm: Analysis and Improvements for Global Numerical Optimization, IEEE Transactions on Systems, Man, and Cybernetics, Part B 41(1), 89-106", // Carry the selected scientific citation with this entry.
            "10.1109/TSMCB.2010.2046035", // Store the recorded DOI alongside the textual citation.
            "EHS keeps canonical HS memory consideration/random selection and sets per-coordinate fine-tuning width FW_i=k*sqrt(Var(HM_i)), recomputed from the current Harmony Memory."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "improved-harmony-search-differential-mutation-yong-liu-zhang-feng-2012", // Use this stable variant key for lookup.
            "Improved Harmony Search Based on Differential Mutation Operator", // Display this name when browsing catalog entries.
            "ImprovedHarmonySearchDifferentialMutationOptimizer", // Identify the implementation type recorded for this entry.
            "other-metaheuristics", // Use this category key for filtering and grouping.
            "Other / music-inspired methods", // Display the scientific family label separately from its key.
            "O(H*D) memory plus variant-specific improvisation work", // Store the stated runtime cost and its scope as catalog metadata.
            "O(H*D)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free minimization.", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/HarmonySearch/ImprovedHarmonySearchDifferentialMutationOptimizer.cs", // Locate the implementation relative to the repository root.
            "L. Yong, S. Liu, J. Zhang, Q. Feng (2012), Theoretical and Empirical Analyses of an Improved Harmony Search Algorithm Based on Differential Mutation Operator, Journal of Applied Mathematics 2012, Article 147950", // Carry the selected scientific citation with this entry.
            "10.1155/2012/147950", // Store the recorded DOI alongside the textual citation.
            "IHSDE memory branch chooses j,r1,r2 distinct and generates x'_i=x^j_i+F(x^r1_i-x^r2_i), F~U[0.6,1]; random branch remains uniform over bounds."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "novel-self-adaptive-harmony-search-luo-2013", // Use this stable variant key for lookup.
            "Novel Self-Adaptive Harmony Search", // Display this name when browsing catalog entries.
            "NovelSelfAdaptiveHarmonySearchOptimizer", // Identify the implementation type recorded for this entry.
            "other-metaheuristics", // Use this category key for filtering and grouping.
            "Other / music-inspired methods", // Display the scientific family label separately from its key.
            "O(H*D) memory plus variant-specific improvisation work", // Store the stated runtime cost and its scope as catalog metadata.
            "O(H*D)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free minimization.", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/HarmonySearch/NovelSelfAdaptiveHarmonySearchOptimizer.cs", // Locate the implementation relative to the repository root.
            "K. Luo (2013), A Novel Self-Adaptive Harmony Search Algorithm, Journal of Applied Mathematics 2013, Article 653749", // Carry the selected scientific citation with this entry.
            "10.1155/2013/653749", // Store the recorded DOI alongside the textual citation.
            "NSHS dimension-derived HMCR, no PAR, fitness-standard-deviation threshold 0.0001, best-to-worst narrow randomization under low diversity and the paper's two perturbation branches."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "adaptive-harmony-search-differential-evolution-zhao-li-hao-liu-yuan-2020", // Use this stable variant key for lookup.
            "Adaptive Harmony Search with Differential Evolution", // Display this name when browsing catalog entries.
            "AdaptiveHarmonySearchDifferentialEvolutionOptimizer", // Identify the implementation type recorded for this entry.
            "other-metaheuristics", // Use this category key for filtering and grouping.
            "Other / music-inspired methods", // Display the scientific family label separately from its key.
            "O(H*D) memory plus variant-specific improvisation work", // Store the stated runtime cost and its scope as catalog metadata.
            "O(H*D)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free minimization.", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/HarmonySearch/AdaptiveHarmonySearchDifferentialEvolutionOptimizer.cs", // Locate the implementation relative to the repository root.
            "X. Zhao, R. Li, J. Hao, Z. Liu, J. Yuan (2020), A New Differential Mutation Based Adaptive Harmony Search Algorithm for Global Optimization, Applied Sciences 10(8), 2916", // Carry the selected scientific citation with this entry.
            "10.3390/app10082916", // Store the recorded DOI alongside the textual citation.
            "Exact paper-defined aHSDE mechanism bundle: DE/best/2 pitch adjustment, Gaussian PAR/F sampling around learned means, successful-parameter weighted Lehmer updates, and linear HMS reduction against NFE."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "ant-system-dorigo-maniezzo-colorni-1996", // Use this stable variant key for lookup.
            "Ant System - Dorigo-Maniezzo-Colorni", // Display this name when browsing catalog entries.
            "AntSystemOptimizer<TSolution,TComponent,TPheromoneKey,TEnumerator>", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(sum over ants and construction steps of feasible-candidate scans) per iteration, plus objective-evaluation cost", // Store the stated runtime cost and its scope as catalog metadata.
            "O(|P| + colony solution/key-path storage) with O(1) lazy global evaporation", // Store the stated storage requirement as catalog metadata.
            "Finite constructive binary, integer, permutation, combinatorial and mixed discrete search spaces with typed feasibility, heuristic-information and pheromone-key contracts", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/AntColony/AntSystemOptimizer.cs", // Locate the implementation relative to the repository root.
            "Dorigo, Maniezzo & Colorni (1996), Ant System: Optimization by a Colony of Cooperating Agents, IEEE Transactions on Systems, Man, and Cybernetics, Part B 26(1), 29-41", // Carry the selected scientific citation with this entry.
            "10.1109/3477.484436", // Store the recorded DOI alongside the textual citation.
            "Generic proportional pheromone/heuristic construction, log-space Gumbel-max categorical sampling, sparse lazy exact evaporation, all-ant global reinforcement, explicit deposit policies and common OptimizationContext accounting."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "ant-colony-system-dorigo-gambardella-1997", // Use this stable variant key for lookup.
            "Ant Colony System - Dorigo-Gambardella", // Display this name when browsing catalog entries.
            "AntColonySystemOptimizer<TSolution,TComponent,TPheromoneKey,TEnumerator>", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(sum over ants and construction steps of feasible-candidate scans) per iteration, plus objective-evaluation cost", // Store the stated runtime cost and its scope as catalog metadata.
            "O(|P| + best path + colony construction workspace)", // Store the stated storage requirement as catalog metadata.
            "Finite constructive combinatorial search spaces with typed feasibility, heuristic information and pheromone keys", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/AntColony/AntColonySystemOptimizer.cs", // Locate the implementation relative to the repository root.
            "Dorigo & Gambardella (1997), Ant Colony System: A Cooperative Learning Approach to the Traveling Salesman Problem, IEEE Transactions on Evolutionary Computation 1(1), 53-66", // Carry the selected scientific citation with this entry.
            "10.1109/4235.585892", // Store the recorded DOI alongside the textual citation.
            "Generic ACS pseudo-random proportional transition, immediate local pheromone update and best-so-far global reinforcement over the shared ACO construction engine."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "max-min-ant-system-stutzle-hoos-2000", // Use this stable variant key for lookup.
            "MAX-MIN Ant System - Stutzle-Hoos", // Display this name when browsing catalog entries.
            "MaxMinAntSystemOptimizer<TSolution,TComponent,TPheromoneKey,TEnumerator>", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(sum over ants and construction steps of feasible-candidate scans) per iteration, plus objective-evaluation cost", // Store the stated runtime cost and its scope as catalog metadata.
            "O(|P| + best path + colony construction workspace) with bounded sparse lazy pheromone memory", // Store the stated storage requirement as catalog metadata.
            "Finite constructive combinatorial search spaces with typed feasibility, heuristic information and pheromone keys", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/AntColony/MaxMinAntSystemOptimizer.cs", // Locate the implementation relative to the repository root.
            "Stutzle & Hoos (2000), MAX-MIN Ant System, Future Generation Computer Systems 16(8), 889-914", // Carry the selected scientific citation with this entry.
            "10.1016/S0167-739X(00)00043-1", // Store the recorded DOI alongside the textual citation.
            "Generic MMAS best-only reinforcement, explicit pheromone bounds, iteration-best/best-so-far source selection and optional stagnation restart over the shared ACO foundation."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "cma-es-hansen-ostermeier-2001", // Use this stable variant key for lookup.
            "Covariance Matrix Adaptation Evolution Strategy", // Display this name when browsing catalog entries.
            "CmaEsOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(lambda*n^2+n^3) per complete generation plus objective-evaluation cost", // Store the stated runtime cost and its scope as catalog metadata.
            "O(lambda*n+n^2)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization; especially non-separable and ill-conditioned objectives", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/CMAES/CmaEsOptimizer.cs", // Locate the implementation relative to the repository root.
            "Hansen & Ostermeier (2001), Completely Derandomized Self-Adaptation in Evolution Strategies, Evolutionary Computation 9(2), 159-195", // Carry the selected scientific citation with this entry.
            "10.1162/106365601750190398", // Store the recorded DOI alongside the textual citation.
            "Canonical full-covariance CMA-ES with positive logarithmic recombination, evolution-path cumulation, cumulative step-size adaptation, rank-one/rank-mu covariance updates and stable symmetric eigendecomposition."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "active-cma-es-hansen-ros-2010", // Use this stable variant key for lookup.
            "Active CMA-ES", // Display this name when browsing catalog entries.
            "ActiveCmaEsOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(lambda*n^2+n^3) per complete generation plus objective-evaluation cost", // Store the stated runtime cost and its scope as catalog metadata.
            "O(lambda*n+n^2)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization with full dependency learning and weighted negative covariance adaptation", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/CMAES/ActiveCmaEsOptimizer.cs", // Locate the implementation relative to the repository root.
            "Hansen & Ros (2010), Benchmarking a Weighted Negative Covariance Matrix Update on the BBOB-2010 Noiseless Testbed", // Carry the selected scientific citation with this entry.
            "10.1145/1830761.1830788", // Store the recorded DOI alongside the textual citation.
            "Weighted active covariance adaptation with normalized negative unsuccessful directions, positive logarithmic parent recombination, CSA and positive-definite covariance reconstruction."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "separable-cma-es-ros-hansen-2008", // Use this stable variant key for lookup.
            "Separable CMA-ES", // Display this name when browsing catalog entries.
            "SeparableCmaEsOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(lambda*n) per complete generation plus objective-evaluation cost", // Store the stated runtime cost and its scope as catalog metadata.
            "O(lambda*n+n)", // Store the stated storage requirement as catalog metadata.
            "High-dimensional bounded continuous derivative-free optimization when coordinate-wise covariance is appropriate", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/CMAES/SeparableCmaEsOptimizer.cs", // Locate the implementation relative to the repository root.
            "Ros & Hansen (2008), A Simple Modification in CMA-ES Achieving Linear Time and Space Complexity, PPSN X, 296-305", // Carry the selected scientific citation with this entry.
            "10.1007/978-3-540-87700-4_30", // Store the recorded DOI alongside the textual citation.
            "Diagonal covariance adaptation with the Ros-Hansen accelerated covariance learning rate, CSA, evolution paths and linear internal time/space complexity."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "ipop-cma-es-auger-hansen-2005", // Use this stable variant key for lookup.
            "IPOP-CMA-ES", // Display this name when browsing catalog entries.
            "IpopCmaEsOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "Sum over restart runs of O(lambda_r*n^2+n^3) per complete generation plus objective-evaluation cost", // Store the stated runtime cost and its scope as catalog metadata.
            "O(max_r(lambda_r*n)+n^2)", // Store the stated storage requirement as catalog metadata.
            "Multimodal bounded continuous derivative-free optimization with unknown useful population scale", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/CMAES/IpopCmaEsOptimizer.cs", // Locate the implementation relative to the repository root.
            "Auger & Hansen (2005), A Restart CMA Evolution Strategy with Increasing Population Size, IEEE CEC, 1769-1776", // Carry the selected scientific citation with this entry.
            "10.1109/CEC.2005.1554902", // Store the recorded DOI alongside the textual citation.
            "One global OptimizationContext across geometrically increasing-population CMA-ES restarts, preserving exact evaluation/stopping accounting."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "bipop-cma-es-hansen-2009", // Use this stable variant key for lookup.
            "BIPOP-CMA-ES", // Display this name when browsing catalog entries.
            "BipopCmaEsOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "Sum over large/small restart runs of O(lambda*n^2+n^3) per complete generation plus objective-evaluation cost", // Store the stated runtime cost and its scope as catalog metadata.
            "O(max_run(lambda*n)+n^2)", // Store the stated storage requirement as catalog metadata.
            "Multimodal bounded continuous derivative-free optimization requiring both large and repeated small population regimes", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/CMAES/BipopCmaEsOptimizer.cs", // Locate the implementation relative to the repository root.
            "Hansen (2009), Benchmarking a BI-Population CMA-ES on the BBOB-2009 Function Testbed, GECCO Companion, 2389-2396", // Carry the selected scientific citation with this entry.
            "10.1145/1570256.1570333", // Store the recorded DOI alongside the textual citation.
            "Evaluation-budget-balanced IPOP large-population and randomized small-population restart regimes under one global OptimizationContext."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "cross-entropy-continuous-kroese-porotsky-rubinstein-2006", // Use this stable variant key for lookup.
            "Cross-Entropy Method - Continuous Optimization", // Display this name when browsing catalog entries.
            "ContinuousCrossEntropyOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(N*D + N log N) per complete iteration plus objective-evaluation cost", // Store the stated runtime cost and its scope as catalog metadata.
            "O(N*D + N)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free multi-extremal optimization using an adaptive diagonal normal sampling model", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/CrossEntropy/ContinuousCrossEntropyOptimizer.cs", // Locate the implementation relative to the repository root.
            "Kroese, Porotsky & Rubinstein (2006), The Cross-Entropy Method for Continuous Multi-Extremal Optimization, Methodology and Computing in Applied Probability 8(3), 383-407", // Carry the selected scientific citation with this entry.
            "10.1007/s11009-006-9753-0", // Store the recorded DOI alongside the textual citation.
            "Independent normal sampling, elite maximum-likelihood mean/standard-deviation estimates, fixed mean smoothing, dynamic sigma smoothing and exact partial-iteration OptimizationContext accounting."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "differential-evolution", // Use this stable variant key for lookup.
            "Differential Evolution", // Display this name when browsing catalog entries.
            "DifferentialEvolutionOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(ND) per generation for classical mutation/crossover, plus objective-evaluation cost", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND)", // Store the stated storage requirement as catalog metadata.
            "Continuous bounded search spaces", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/DE/DifferentialEvolutionOptimizer.cs", // Locate the implementation relative to the repository root.
            "Storn & Price (1997), Differential Evolution — A Simple and Efficient Heuristic for Global Optimization over Continuous Spaces, Journal of Global Optimization 11(4), 341–359", // Carry the selected scientific citation with this entry.
            "10.1023/A:1008202821328", // Store the recorded DOI alongside the textual citation.
            "Flat parent/trial buffers; classical mutation and crossover strategies; deterministic per-target RNG; calibrated variation and independent evaluation parallelism."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "jde-brest-2006", // Use this stable variant key for lookup.
            "jDE — Self-Adaptive Differential Evolution", // Display this name when browsing catalog entries.
            "SelfAdaptiveDifferentialEvolutionOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(ND) per generation plus objective-evaluation cost", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND + N)", // Store the stated storage requirement as catalog metadata.
            "Continuous bounded search spaces; canonical DE/rand/1/bin self-adaptation", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/DE/Adaptive/SelfAdaptiveDifferentialEvolutionOptimizer.cs", // Locate the implementation relative to the repository root.
            "Brest et al. (2006), Self-Adapting Control Parameters in Differential Evolution: A Comparative Study on Numerical Benchmark Problems, IEEE TEC 10(6), 646–657", // Carry the selected scientific citation with this entry.
            "10.1109/TEVC.2006.872133", // Store the recorded DOI alongside the textual citation.
            "Per-individual inherited F_i/CR_i proposals; trial parameters are committed only after strict successful selection."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "jade-2009", // Use this stable variant key for lookup.
            "JADE", // Display this name when browsing catalog entries.
            "JadeOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(ND + N log N) per generation plus objective-evaluation cost", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND) population plus O(ND) optional archive", // Store the stated storage requirement as catalog metadata.
            "Continuous bounded search spaces", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/DE/Adaptive/JadeOptimizer.cs", // Locate the implementation relative to the repository root.
            "Zhang & Sanderson (2009), JADE: Adaptive Differential Evolution With Optional External Archive, IEEE TEC 13(5), 945–958", // Carry the selected scientific citation with this entry.
            "10.1109/TEVC.2009.2014613", // Store the recorded DOI alongside the textual citation.
            "current-to-pbest/1/bin, optional external archive, Cauchy F sampling, normal CR sampling and success-mean adaptation."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "shade-2013", // Use this stable variant key for lookup.
            "SHADE", // Display this name when browsing catalog entries.
            "ShadeOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(ND + N log N) per generation plus objective-evaluation cost", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND + H)", // Store the stated storage requirement as catalog metadata.
            "Continuous bounded search spaces", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/DE/Adaptive/ShadeOptimizer.cs", // Locate the implementation relative to the repository root.
            "Tanabe & Fukunaga (2013), Success-History Based Parameter Adaptation for Differential Evolution, IEEE CEC, 71–78", // Carry the selected scientific citation with this entry.
            "10.1109/CEC.2013.6557555", // Store the recorded DOI alongside the textual citation.
            "Historical memories M_F/M_CR, random memory slot per target, improvement-weighted success learning and external archive."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "lshade-2014", // Use this stable variant key for lookup.
            "L-SHADE", // Display this name when browsing catalog entries.
            "LShadeOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(N_kD + N_k log N_k) at generation k plus objective-evaluation cost", // Store the stated runtime cost and its scope as catalog metadata.
            "O(N_init D + H)", // Store the stated storage requirement as catalog metadata.
            "Continuous bounded search spaces with an evaluation budget driving LPSR", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/DE/Adaptive/LShadeOptimizer.cs", // Locate the implementation relative to the repository root.
            "Tanabe & Fukunaga (2014), Improving the Search Performance of SHADE Using Linear Population Size Reduction, IEEE CEC, 1658–1665", // Carry the selected scientific citation with this entry.
            "10.1109/CEC.2014.6900380", // Store the recorded DOI alongside the textual citation.
            "SHADE 1.1 success-history semantics with linear population-size reduction, fixed physical capacity and shrinking active prefix."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "genetic-algorithm-generational", // Use this stable variant key for lookup.
            "Generational Genetic Algorithm", // Display this name when browsing catalog entries.
            "GenerationalGeneticAlgorithmOptimizer<TSolution>", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(N(C_S+C_X+C_M+C_f)) per generation without elitism sorting; O(N log N + N(C_S+C_X+C_M+C_f)) with elitism", // Store the stated runtime cost and its scope as catalog metadata.
            "O(N * |solution|) for owned current/next populations plus representation-specific operator workspace", // Store the stated storage requirement as catalog metadata.
            "Any complete-solution representation with compatible initialization, crossover, mutation and cloning", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/GeneticAlgorithm/GenerationalGeneticAlgorithmOptimizer.cs", // Locate the implementation relative to the repository root.
            "Eiben & Smith (2003), Genetic Algorithms, Introduction to Evolutionary Computing, 37-69; Whitley (1994), A genetic algorithm tutorial; Blickle & Thiele (1996), A Comparison of Selection Schemes used in Evolutionary Algorithms", // Carry the selected scientific citation with this entry.
            "10.1007/978-3-662-05094-1_3", // Store the recorded DOI alongside the textual citation.
            "Generic fixed-size generational replacement with objective-sense symmetric tournament selection, representation-specific crossover/mutation, optional non-reevaluated elitism, strict solution ownership and common OptimizationContext lifecycle."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "memetic-algorithm-moscato-1989", // Use this stable variant key for lookup.
            "Memetic Algorithm - Moscato", // Display this name when browsing catalog entries.
            "MemeticAlgorithmOptimizer<TSolution>", // Identify the implementation type recorded for this entry.
            "hybrid-methods", // Use this category key for filtering and grouping.
            "Hybrid / memetic methods", // Display the scientific family label separately from its key.
            "O(N(C_S+C_X+C_M+C_f)+sum C_LS) per generation; ranked local-improvement policies add O(N log N)", // Store the stated runtime cost and its scope as catalog metadata.
            "O(N * |solution|) plus one owned local-search phenotype and local-search workspace", // Store the stated storage requirement as catalog metadata.
            "Any complete-solution representation with compatible GA operators, cloning and an ILocalSearchProcedure<TSolution>", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/Memetic/MemeticAlgorithmOptimizer.cs", // Locate the implementation relative to the repository root.
            "Moscato (1989), On Evolution, Search, Optimization, Genetic Algorithms and Martial Arts: Towards Memetic Algorithms; Krasnogor & Smith (2005), A Tutorial for Competent Memetic Algorithms: Model, Taxonomy, and Design Issues", // Carry the selected scientific citation with this entry.
            "10.1109/TEVC.2005.850260", // Store the recorded DOI alongside the textual citation.
            "Shared generational GA engine plus pluggable offspring local improvement, Lamarckian/Baldwinian learning, periodic/probabilistic/ranked/adaptive application policies and exact common evaluation accounting."),        new( // Describe the implementation characteristics associated with this entry.
            "scatter-search-marti-laguna-glover-2006", // Use this stable variant key for lookup.
            "Scatter Search", // Display this name when browsing catalog entries.
            "ScatterSearchOptimizer<TSolution>", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(P(C_f+C_I)+P b C_d+P log P) initialization; up to O(b^2(C_C+C_I+C_f+b C_d)) per simple pairwise round", // Store the stated runtime cost and its scope as catalog metadata.
            "O(P + b) owned solution snapshots plus domain combination/improvement workspace", // Store the stated storage requirement as catalog metadata.
            "Any complete-solution representation with domain diversification, distance and combination methods; improvement is optional", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/ScatterSearch/ScatterSearchOptimizer.cs", // Locate the implementation relative to the repository root.
            "Marti, Laguna & Glover (2006), Principles of scatter search, European Journal of Operational Research 169(2), 359-372; Laguna & Marti (2003), Scatter Search: Methodology and Implementations in C", // Carry the selected scientific citation with this entry.
            "10.1016/j.ejor.2004.08.004", // Store the recorded DOI alongside the textual citation.
            "Five-method generic Scatter Search template with quality/diversity RefSet construction, pairwise-new subset generation, strict distinct quality replacement, objective-sense symmetry and common OptimizationContext lifecycle."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "simulated-annealing-metropolis", // Use this stable variant key for lookup.
            "Simulated Annealing", // Display this name when browsing catalog entries.
            "SimulatedAnnealingOptimizer<TSolution,TMove,TUndo>", // Identify the implementation type recorded for this entry.
            "trajectory-based-methods", // Use this category key for filtering and grouping.
            "Trajectory-based methods", // Display the scientific family label separately from its key.
            "O(C_move + C_eval) per attempted transition; O(C_delta) when an exact differential evaluator is available", // Store the stated runtime cost and its scope as catalog metadata.
            "O(|solution| + |move| + |undo|); no mandatory per-transition solution clone on the reversible path", // Store the stated storage requirement as catalog metadata.
            "Any solution representation admitting a stochastic neighborhood and reversible move operator; exact delta evaluation is optional", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/SA/SimulatedAnnealingOptimizer.cs", // Locate the implementation relative to the repository root.
            "Metropolis et al. (1953), Journal of Chemical Physics 21(6), 1087–1092; Kirkpatrick, Gelatt & Vecchi (1983), Science 220(4598), 671–680", // Carry the selected scientific citation with this entry.
            "10.1126/science.220.4598.671", // Store the recorded DOI alongside the textual citation.
            "Generic reversible trajectory engine, Metropolis acceptance, pluggable cooling schedules, exact-delta fast path and common OptimizationContext lifecycle."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "threshold-accepting-dueck-scheuer-1990", // Use this stable variant key for lookup.
            "Threshold Accepting", // Display this name when browsing catalog entries.
            "ThresholdAcceptingOptimizer<TSolution,TMove,TUndo>", // Identify the implementation type recorded for this entry.
            "trajectory-based-methods", // Use this category key for filtering and grouping.
            "Trajectory-based methods", // Display the scientific family label separately from its key.
            "O(C_move + C_eval) per attempted transition; O(C_delta) with an exact move-objective evaluator", // Store the stated runtime cost and its scope as catalog metadata.
            "O(|solution| + |move| + |undo|); O(1) acceptance state beyond the solution and domain move workspace", // Store the stated storage requirement as catalog metadata.
            "Any solution representation admitting a stochastic neighborhood and reversible move operator; exact delta evaluation is optional", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/TA/ThresholdAcceptingOptimizer.cs", // Locate the implementation relative to the repository root.
            "Dueck & Scheuer (1990), Threshold accepting: A general purpose optimization algorithm appearing superior to simulated annealing, Journal of Computational Physics 90(1), 161-175", // Carry the selected scientific citation with this entry.
            "10.1016/0021-9991(90)90201-B", // Store the recorded DOI alongside the textual citation.
            "Deterministic threshold acceptance over the generic reversible trajectory executor, exact-delta fast path, monotone threshold schedules and common OptimizationContext lifecycle."),        new( // Describe the implementation characteristics associated with this entry.
            "great-deluge-dueck-1993", // Use this stable variant key for lookup.
            "Great Deluge Algorithm", // Display this name when browsing catalog entries.
            "GreatDelugeOptimizer<TSolution,TMove,TUndo>", // Identify the implementation type recorded for this entry.
            "trajectory-based-methods", // Use this category key for filtering and grouping.
            "Trajectory-based methods", // Display the scientific family label separately from its key.
            "O(C_move + C_eval) per attempted transition; O(C_delta) with an exact move-objective evaluator", // Store the stated runtime cost and its scope as catalog metadata.
            "O(|solution| + |move| + |undo|); O(1) water-level state beyond domain workspace", // Store the stated storage requirement as catalog metadata.
            "Stochastic reversible neighborhoods; exact candidate-objective evaluation is optional", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/Acceptance/GreatDelugeOptimizer.cs", // Locate the implementation relative to the repository root.
            "Dueck (1993), New Optimization Heuristics: The Great Deluge Algorithm and the Record-to-Record Travel, Journal of Computational Physics 104(1), 86-92", // Carry the selected scientific citation with this entry.
            "10.1006/jcph.1993.1010", // Store the recorded DOI alongside the textual citation.
            "Classical absolute water-level acceptance, one positive linear rain-speed parameter, exact-delta reversible execution and visited-state best accounting."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "record-to-record-travel-dueck-1993", // Use this stable variant key for lookup.
            "Record-to-Record Travel", // Display this name when browsing catalog entries.
            "RecordToRecordTravelOptimizer<TSolution,TMove,TUndo>", // Identify the implementation type recorded for this entry.
            "trajectory-based-methods", // Use this category key for filtering and grouping.
            "Trajectory-based methods", // Display the scientific family label separately from its key.
            "O(C_move + C_eval) per attempted transition; O(C_delta) with an exact move-objective evaluator", // Store the stated runtime cost and its scope as catalog metadata.
            "O(|solution| + |move| + |undo|); O(1) record-deviation state beyond domain workspace", // Store the stated storage requirement as catalog metadata.
            "Stochastic reversible neighborhoods; exact candidate-objective evaluation is optional", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/Acceptance/RecordToRecordTravelOptimizer.cs", // Locate the implementation relative to the repository root.
            "Dueck (1993), New Optimization Heuristics: The Great Deluge Algorithm and the Record-to-Record Travel, Journal of Computational Physics 104(1), 86-92", // Carry the selected scientific citation with this entry.
            "10.1006/jcph.1993.1010", // Store the recorded DOI alongside the textual citation.
            "Classical fixed absolute deviation around the best accepted record, exact-delta reversible execution and visited-state best accounting."),        new( // Describe the implementation characteristics associated with this entry.
            "late-acceptance-hill-climbing-burke-bykov-2017", // Use this stable variant key for lookup.
            "Late Acceptance Hill Climbing", // Display this name when browsing catalog entries.
            "LateAcceptanceHillClimbingOptimizer<TSolution,TMove,TUndo>", // Identify the implementation type recorded for this entry.
            "trajectory-based-methods", // Use this category key for filtering and grouping.
            "Trajectory-based methods", // Display the scientific family label separately from its key.
            "O(C_move + C_eval) per attempted transition; O(C_delta) with an exact move-objective evaluator", // Store the stated runtime cost and its scope as catalog metadata.
            "O(|solution| + L) for circular objective history of length L, beyond domain move workspace", // Store the stated storage requirement as catalog metadata.
            "Any solution representation admitting a stochastic neighborhood and reversible move operator; exact delta evaluation is optional", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/Acceptance/LateAcceptanceHillClimbingOptimizer.cs", // Locate the implementation relative to the repository root.
            "Burke & Bykov (2017), The late acceptance Hill-Climbing heuristic, European Journal of Operational Research 258(1), 70-78", // Carry the selected scientific citation with this entry.
            "10.1016/j.ejor.2016.07.012", // Store the recorded DOI alongside the textual citation.
            "Final Burke-Bykov history-reference acceptance with non-worsening hill-climbing safeguard, monotone-quality circular history, exact-delta reversible execution and common visited-state accounting."),        new( // Describe the implementation characteristics associated with this entry.
            "demon-based-acceptance-talbi-2009", // Use this stable variant key for lookup.
            "Demon-Based Acceptance", // Display this name when browsing catalog entries.
            "DemonBasedAcceptanceOptimizer<TSolution,TMove,TUndo>", // Identify the implementation type recorded for this entry.
            "trajectory-based-methods", // Use this category key for filtering and grouping.
            "Trajectory-based methods", // Display the scientific family label separately from its key.
            "O(C_move + C_eval) per attempted transition; O(C_delta) with an exact move-objective evaluator", // Store the stated runtime cost and its scope as catalog metadata.
            "O(|solution| + |move| + |undo|); O(1) Demon credit state beyond domain workspace", // Store the stated storage requirement as catalog metadata.
            "Any solution representation admitting a stochastic neighborhood and reversible move operator; initial credit is objective-scale dependent", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/Acceptance/DemonBasedAcceptanceOptimizer.cs", // Locate the implementation relative to the repository root.
            "Talbi (2009), Single-Solution Based Metaheuristics, Metaheuristics: From Design to Implementation, Chapter 2; energy-exchange origin Creutz (1983)", // Carry the selected scientific citation with this entry.
            "10.1002/9780470496916.ch2", // Store the recorded DOI alongside the textual citation.
            "Deterministic conserved-credit Demon acceptance, exact-delta reversible execution, minimization/maximization energy symmetry and common visited-state accounting."),        new( // Describe the implementation characteristics associated with this entry.
            "tabu-search-glover", // Use this stable variant key for lookup.
            "Tabu Search", // Display this name when browsing catalog entries.
            "TabuSearchOptimizer<TSolution,TMove,TUndo,TAttribute,TEnumerator>", // Identify the implementation type recorded for this entry.
            "trajectory-based-methods", // Use this category key for filtering and grouping.
            "Trajectory-based methods", // Display the scientific family label separately from its key.
            "O(|N(x)| * C_delta + log M) per iteration with exact deltas; otherwise O(|N(x)| * (C_move + C_eval + C_undo) + log M)", // Store the stated runtime cost and its scope as catalog metadata.
            "O(|solution| + M) for retained short-term tabu records", // Store the stated storage requirement as catalog metadata.
            "Any finite enumerated neighborhood with reversible moves and domain-defined tabu attributes", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/TS/TabuSearchOptimizer.cs", // Locate the implementation relative to the repository root.
            "Glover (1989), Tabu Search-Part I, ORSA Journal on Computing 1(3), 190-206; Glover (1990), Tabu Search-Part II, ORSA Journal on Computing 2(1), 4-32", // Carry the selected scientific citation with this entry.
            "10.1287/ijoc.1.3.190", // Store the recorded DOI alongside the textual citation.
            "Allocation-free neighborhood scan, attribute-based expiration memory, best-so-far aspiration, configurable tenure, exact-delta fast path and reversible full-evaluation fallback."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "reactive-tabu-search-battiti-tecchiolli-1994", // Use this stable variant key for lookup.
            "Reactive Tabu Search", // Display this name when browsing catalog entries.
            "ReactiveTabuSearchOptimizer<TSolution,TMove,TUndo,TAttribute,TEnumerator>", // Identify the implementation type recorded for this entry.
            "trajectory-based-methods", // Use this category key for filtering and grouping.
            "Trajectory-based methods", // Display the scientific family label separately from its key.
            "O(|N(x)| * C_delta + log M_s) per normal iteration with exact deltas; escape steps reservoir-scan N(x) and evaluate one selected move", // Store the stated runtime cost and its scope as catalog metadata.
            "O(|solution| + M_s + M_f + M_r) for short-term, frequency and repetition memories", // Store the stated storage requirement as catalog metadata.
            "Finite enumerated neighborhoods with reversible moves, domain-defined tabu attributes and a stable configuration signature", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/TS/ReactiveTabuSearchOptimizer.cs", // Locate the implementation relative to the repository root.
            "Battiti & Tecchiolli (1994), The Reactive Tabu Search, ORSA Journal on Computing 6(2), 126-140; Glover (1989, 1990)", // Carry the selected scientific citation with this entry.
            "10.1287/ijoc.6.2.126", // Store the recorded DOI alongside the textual citation.
            "Explicit repetition detection, feedback tabu tenure, cycle-length moving average, reactive random-walk escape, optional frequency diversification, optional elite intensification, exact-delta fast path and common OptimizationContext lifecycle."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "local-search-best-improvement", // Use this stable variant key for lookup.
            "Local Search — Best Improvement", // Display this name when browsing catalog entries.
            "BestImprovementLocalSearchOptimizer<TSolution,TMove,TUndo,TEnumerator>", // Identify the implementation type recorded for this entry.
            "trajectory-based-methods", // Use this category key for filtering and grouping.
            "Trajectory-based methods", // Display the scientific family label separately from its key.
            "O(|N(x)| C_delta) per descent step with exact deltas; reversible full evaluation otherwise", // Store the stated runtime cost and its scope as catalog metadata.
            "O(|solution|)", // Store the stated storage requirement as catalog metadata.
            "Finite enumerated neighborhoods with reversible moves", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/Neighborhood/LocalSearchOptimizers.cs", // Locate the implementation relative to the repository root.
            "Talbi (2009), Metaheuristics: From Design to Implementation", // Carry the selected scientific citation with this entry.
            "10.1002/9780470496916", // Store the recorded DOI alongside the textual citation.
            "Steepest-descent best-improvement scan with allocation-free neighborhood cursor, exact-delta fast path and reversible fallback."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "local-search-first-improvement", // Use this stable variant key for lookup.
            "Local Search — First Improvement", // Display this name when browsing catalog entries.
            "FirstImprovementLocalSearchOptimizer<TSolution,TMove,TUndo,TEnumerator>", // Identify the implementation type recorded for this entry.
            "trajectory-based-methods", // Use this category key for filtering and grouping.
            "Trajectory-based methods", // Display the scientific family label separately from its key.
            "O(q C_delta) per accepted move, where q is the number of candidates scanned until first improvement", // Store the stated runtime cost and its scope as catalog metadata.
            "O(|solution|)", // Store the stated storage requirement as catalog metadata.
            "Finite ordered neighborhoods with reversible moves", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/Neighborhood/LocalSearchOptimizers.cs", // Locate the implementation relative to the repository root.
            "Talbi (2009), Metaheuristics: From Design to Implementation", // Carry the selected scientific citation with this entry.
            "10.1002/9780470496916", // Store the recorded DOI alongside the textual citation.
            "First-descent scan that stops immediately at the first strict improving move."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "multi-start-local-search", // Use this stable variant key for lookup.
            "Multi-Start Local Search", // Display this name when browsing catalog entries.
            "MultiStartLocalSearchOptimizer<TSolution>", // Identify the implementation type recorded for this entry.
            "trajectory-based-methods", // Use this category key for filtering and grouping.
            "Trajectory-based methods", // Display the scientific family label separately from its key.
            "O(S * (C_init + C_LS)) for S starts; C_LS depends on the composed local search", // Store the stated runtime cost and its scope as catalog metadata.
            "O(|solution| + local-search workspace)", // Store the stated storage requirement as catalog metadata.
            "Any representation with a start generator and compatible reusable local-search procedure", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/Neighborhood/RestartIteratedLocalSearchOptimizers.cs", // Locate the implementation relative to the repository root.
            "Marti (2003), Multi-Start Methods, Handbook of Metaheuristics, 355-368; Talbi (2009)", // Carry the selected scientific citation with this entry.
            "10.1007/0-306-48056-5_12", // Store the recorded DOI alongside the textual citation.
            "Sequential restart composition reusing the v0.23 local-search engine under one exact OptimizationContext lifecycle."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "iterated-local-search-lourenco-martin-stutzle", // Use this stable variant key for lookup.
            "Iterated Local Search - Lourenco-Martin-Stutzle", // Display this name when browsing catalog entries.
            "IteratedLocalSearchOptimizer<TSolution>", // Identify the implementation type recorded for this entry.
            "trajectory-based-methods", // Use this category key for filtering and grouping.
            "Trajectory-based methods", // Display the scientific family label separately from its key.
            "O(C_LS0 + sum_k(C_perturb,k + C_eval,k + C_LS,k))", // Store the stated runtime cost and its scope as catalog metadata.
            "O(|solution| + local-search workspace)", // Store the stated storage requirement as catalog metadata.
            "Any representation with a reusable local search, owned solution cloning and a domain-defined perturbation", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/Neighborhood/RestartIteratedLocalSearchOptimizers.cs", // Locate the implementation relative to the repository root.
            "Lourenco, Martin & Stutzle (2003), Iterated Local Search, Handbook of Metaheuristics, 320-353; Talbi (2009)", // Carry the selected scientific citation with this entry.
            "10.1007/0-306-48056-5_11", // Store the recorded DOI alongside the textual citation.
            "Canonical initial-local-search / perturb / local-search / accept framework with independent best-so-far ownership."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "iterated-greedy-ruiz-stutzle-2007", // Use this stable variant key for lookup.
            "Iterated Greedy - Ruiz-Stützle", // Display this name when browsing catalog entries.
            "IteratedGreedyOptimizer<TSolution,TRemoved>", // Identify the implementation type recorded for this entry.
            "trajectory-based-methods", // Use this category key for filtering and grouping.
            "Trajectory-based methods", // Display the scientific family label separately from its key.
            "O(C_D(d) + C_C(d) + C_eval + C_LS) per destroy-reconstruct cycle", // Store the stated runtime cost and its scope as catalog metadata.
            "O(|solution| + |removed| + local-search workspace); O(1) core scalar state", // Store the stated storage requirement as catalog metadata.
            "Component-decomposable combinatorial solutions admitting partial destruction and complete greedy reconstruction", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/IteratedGreedy/IteratedGreedyOptimizer.cs", // Locate the implementation relative to the repository root.
            "Ruiz & Stützle (2007), A simple and effective iterated greedy algorithm for the permutation flowshop scheduling problem, EJOR 177(3), 2033-2049; Stützle & Ruiz (2025), Iterated Greedy, Handbook of Heuristics", // Carry the selected scientific citation with this entry.
            "10.1016/j.ejor.2005.12.009", // Store the recorded DOI alongside the textual citation.
            "Generic destruction-reconstruction trajectory with optional reusable local search, strict-improvement or constant-temperature Metropolis acceptance, complete-solution-only evaluation and common OptimizationContext lifecycle."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "large-neighborhood-search-shaw-1998", // Use this stable variant key for lookup.
            "Large Neighborhood Search - Shaw", // Display this name when browsing catalog entries.
            "LargeNeighborhoodSearchOptimizer<TSolution,TRemoved>", // Identify the implementation type recorded for this entry.
            "trajectory-based-methods", // Use this category key for filtering and grouping.
            "Trajectory-based methods", // Display the scientific family label separately from its key.
            "O(C_D(q)+C_R(q)+C_f+C_A) per complete destroy-repair-accept cycle", // Store the stated runtime cost and its scope as catalog metadata.
            "O(|solution|+|removed|) plus domain destroy/repair workspace", // Store the stated storage requirement as catalog metadata.
            "Structured discrete or mixed problems admitting a meaningful partial destruction and complete repair pair", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/LargeNeighborhoodSearch/LargeNeighborhoodSearchOptimizer.cs", // Locate the implementation relative to the repository root.
            "Shaw (1998), Using Constraint Programming and Local Search Methods to Solve Vehicle Routing Problems, CP98, LNCS 1520, 417-431; Pisinger & Ropke (2010), Large Neighborhood Search, Handbook of Metaheuristics", // Carry the selected scientific citation with this entry.
            "10.1007/3-540-49481-2_30", // Store the recorded DOI alongside the textual citation.
            "Generic owned-clone destroy/repair trajectory with complete-candidate-only evaluation, strict-improvement default acceptance, pluggable acceptance and exact incomplete-cycle OptimizationContext accounting."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "adaptive-large-neighborhood-search-ropke-pisinger-2006", // Use this stable variant key for lookup.
            "Adaptive Large Neighborhood Search - Ropke-Pisinger", // Display this name when browsing catalog entries.
            "AdaptiveLargeNeighborhoodSearchOptimizer<TSolution,TRemoved>", // Identify the implementation type recorded for this entry.
            "trajectory-based-methods", // Use this category key for filtering and grouping.
            "Trajectory-based methods", // Display the scientific family label separately from its key.
            "O(D+R+C_D(q)+C_R(q)+C_f) per iteration plus O(D+R) at segment boundaries", // Store the stated runtime cost and its scope as catalog metadata.
            "O(D+R+V) adaptive state plus cloned visited-solution snapshots", // Store the stated storage requirement as catalog metadata.
            "Structured discrete or mixed optimization with multiple complementary destroy and repair heuristics", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/AdaptiveLargeNeighborhoodSearch/AdaptiveLargeNeighborhoodSearchOptimizer.cs", // Locate the implementation relative to the repository root.
            "Ropke & Pisinger (2006), An Adaptive Large Neighborhood Search Heuristic for the Pickup and Delivery Problem with Time Windows, Transportation Science 40(4), 455-472", // Carry the selected scientific citation with this entry.
            "10.1287/trsc.1050.0135", // Store the recorded DOI alongside the textual citation.
            "Independent roulette-wheel destroy/repair selection, novelty-aware sigma rewards, segmented reaction-factor weight adaptation and geometric simulated-annealing acceptance."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "variable-neighborhood-descent", // Use this stable variant key for lookup.
            "Variable Neighborhood Descent", // Display this name when browsing catalog entries.
            "VariableNeighborhoodDescentOptimizer<TSolution>", // Identify the implementation type recorded for this entry.
            "trajectory-based-methods", // Use this category key for filtering and grouping.
            "Trajectory-based methods", // Display the scientific family label separately from its key.
            "O(sum_k C_LS,k) per non-improving sweep, with restart to neighborhood 1 after each strict improvement", // Store the stated runtime cost and its scope as catalog metadata.
            "O(|solution| + max_k W_LS,k)", // Store the stated storage requirement as catalog metadata.
            "Any representation with two or more compatible reusable local-search neighborhoods", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/Neighborhood/VariableNeighborhoodSearchOptimizers.cs", // Locate the implementation relative to the repository root.
            "Mladenovic & Hansen (1997), Variable neighborhood search; Hansen & Mladenovic (2001), Variable neighborhood search: Principles and applications", // Carry the selected scientific citation with this entry.
            "10.1016/S0377-2217(00)00100-4", // Store the recorded DOI alongside the textual citation.
            "Ordered variable-neighborhood descent that restarts at the first neighborhood after strict improvement and reuses the generic local-search procedure contract."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "variable-neighborhood-search-mladenovic-hansen", // Use this stable variant key for lookup.
            "Variable Neighborhood Search - Mladenovic-Hansen", // Display this name when browsing catalog entries.
            "VariableNeighborhoodSearchOptimizer<TSolution>", // Identify the implementation type recorded for this entry.
            "trajectory-based-methods", // Use this category key for filtering and grouping.
            "Trajectory-based methods", // Display the scientific family label separately from its key.
            "O(sum_k(C_shake,k + C_eval + C_LS)) per complete non-improving shaking sweep", // Store the stated runtime cost and its scope as catalog metadata.
            "O(|solution| + local-search workspace)", // Store the stated storage requirement as catalog metadata.
            "Any representation with ordered shaking neighborhoods and a compatible reusable local-search procedure", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/Neighborhood/VariableNeighborhoodSearchOptimizers.cs", // Locate the implementation relative to the repository root.
            "Mladenovic & Hansen (1997), Variable neighborhood search; Hansen & Mladenovic (2001), Variable neighborhood search: Principles and applications", // Carry the selected scientific citation with this entry.
            "10.1016/S0305-0548(97)00031-2", // Store the recorded DOI alongside the textual citation.
            "Canonical basic VNS: shake in N_k, locally improve, accept strict improvement and restart at the first shaking neighborhood."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "guided-local-search-voudouris-tsang-1999", // Use this stable variant key for lookup.
            "Guided Local Search - Voudouris-Tsang", // Display this name when browsing catalog entries.
            "GuidedLocalSearchOptimizer<TSolution,TMove,TUndo,TMoveEnumerator,TFeature,TFeatureEnumerator>", // Identify the implementation type recorded for this entry.
            "trajectory-based-methods", // Use this category key for filtering and grouping.
            "Trajectory-based methods", // Display the scientific family label separately from its key.
            "O(|N(x)|*(C_delta_f+C_delta_p)) per guided scan on the full exact-delta fast path; reversible full evaluation and active-feature scans otherwise", // Store the stated runtime cost and its scope as catalog metadata.
            "O(|solution| + P) where P is the number of distinct penalized features", // Store the stated storage requirement as catalog metadata.
            "Any representation with a reversible move neighborhood and domain-defined unique active features with non-negative feature costs", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/Neighborhood/GuidedLocalSearchOptimizer.cs", // Locate the implementation relative to the repository root.
            "Tsang & Voudouris (1997), Fast local search and guided local search; Voudouris & Tsang (1999), Guided local search and its application to the traveling salesman problem", // Carry the selected scientific citation with this entry.
            "10.1016/S0377-2217(98)00099-X", // Store the recorded DOI alongside the textual citation.
            "Canonical GLS augmented objective and utility penalties, allocation-free move/feature cursors, exact objective-delta and penalty-sum-delta fast paths, and independent original-objective best-so-far ownership."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "reduced-variable-neighborhood-search", // Use this stable variant key for lookup.
            "Reduced Variable Neighborhood Search", // Display this name when browsing catalog entries.
            "ReducedVariableNeighborhoodSearchOptimizer<TSolution>", // Identify the implementation type recorded for this entry.
            "trajectory-based-methods", // Use this category key for filtering and grouping.
            "Trajectory-based methods", // Display the scientific family label separately from its key.
            "O(sum_k(C_shake,k + C_eval,k)) per complete non-improving shaking sweep", // Store the stated runtime cost and its scope as catalog metadata.
            "O(|solution|)", // Store the stated storage requirement as catalog metadata.
            "Any representation with ordered shaking neighborhoods; especially useful when repeated local improvement is too expensive", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/Neighborhood/AdvancedVariableNeighborhoodSearchOptimizers.cs", // Locate the implementation relative to the repository root.
            "Hansen & Mladenovic (2001); Hansen, Mladenovic, Todosijevic & Hanafi (2017)", // Carry the selected scientific citation with this entry.
            "10.1007/s13675-016-0075-x", // Store the recorded DOI alongside the textual citation.
            "Canonical RVNS: VNS shaking and neighborhood change with the local-improvement phase deliberately omitted."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "general-variable-neighborhood-search", // Use this stable variant key for lookup.
            "General Variable Neighborhood Search", // Display this name when browsing catalog entries.
            "GeneralVariableNeighborhoodSearchOptimizer<TSolution>", // Identify the implementation type recorded for this entry.
            "trajectory-based-methods", // Use this category key for filtering and grouping.
            "Trajectory-based methods", // Display the scientific family label separately from its key.
            "O(sum_k(C_shake,k + C_eval,k + C_VND,k)) per complete non-improving shaking sweep", // Store the stated runtime cost and its scope as catalog metadata.
            "O(|solution| + VND workspace)", // Store the stated storage requirement as catalog metadata.
            "Any representation with ordered shaking neighborhoods plus compatible reusable local-search neighborhoods", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/Neighborhood/AdvancedVariableNeighborhoodSearchOptimizers.cs", // Locate the implementation relative to the repository root.
            "Hansen & Mladenovic (2001); Hansen, Mladenovic, Todosijevic & Hanafi (2017)", // Carry the selected scientific citation with this entry.
            "10.1007/s13675-016-0075-x", // Store the recorded DOI alongside the textual citation.
            "Canonical GVNS: shaking followed by reusable Variable Neighborhood Descent and strict-improvement neighborhood change."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "skewed-variable-neighborhood-search-hansen-mladenovic-2001", // Use this stable variant key for lookup.
            "Skewed Variable Neighborhood Search - Hansen-Mladenovic", // Display this name when browsing catalog entries.
            "SkewedVariableNeighborhoodSearchOptimizer<TSolution>", // Identify the implementation type recorded for this entry.
            "trajectory-based-methods", // Use this category key for filtering and grouping.
            "Trajectory-based methods", // Display the scientific family label separately from its key.
            "O(sum_k(C_shake,k + C_eval,k + C_LS,k + C_distance,k)) per complete non-accepting sweep", // Store the stated runtime cost and its scope as catalog metadata.
            "O(|solution| + local-search workspace)", // Store the stated storage requirement as catalog metadata.
            "Any representation with shaking, reusable local search and a finite non-negative domain distance", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/Neighborhood/AdvancedVariableNeighborhoodSearchOptimizers.cs", // Locate the implementation relative to the repository root.
            "Hansen & Mladenovic (2001), Variable neighborhood search: Principles and applications; Hansen et al. (2017)", // Carry the selected scientific citation with this entry.
            "10.1016/S0377-2217(00)00100-4", // Store the recorded DOI alongside the textual citation.
            "Canonical SVNS recentering with a distance-skewed objective comparison while preserving original-objective best-so-far."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "grasp-feo-resende-1995", // Use this stable variant key for lookup.
            "GRASP - Feo-Resende", // Display this name when browsing catalog entries.
            "GraspOptimizer<TSolution>", // Identify the implementation type recorded for this entry.
            "constructive-methods", // Use this category key for filtering and grouping.
            "Constructive methods", // Display the scientific family label separately from its key.
            "O(2 * sum_t |C_t| * C_g + C_eval + C_LS) per outer iteration", // Store the stated runtime cost and its scope as catalog metadata.
            "O(|solution| + construction cursor + local-search workspace); RCL overhead O(1)", // Store the stated storage requirement as catalog metadata.
            "Constructive optimization problems with a domain greedy score, restartable candidate cursor and compatible reusable local search", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/Constructive/GraspOptimizer.cs", // Locate the implementation relative to the repository root.
            "Feo & Resende (1989), Operations Research Letters 8(2), 67-71; Feo & Resende (1995), Journal of Global Optimization 6(2), 109-133", // Carry the selected scientific citation with this entry.
            "10.1007/BF01096763", // Store the recorded DOI alongside the textual citation.
            "Canonical adaptive threshold-RCL construction with allocation-free two-pass scans and uniform reservoir selection, followed by reusable local search under one OptimizationContext lifecycle."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "reactive-grasp-prais-ribeiro-2000", // Use this stable variant key for lookup.
            "Reactive GRASP - Prais-Ribeiro", // Display this name when browsing catalog entries.
            "ReactiveGraspOptimizer<TSolution>", // Identify the implementation type recorded for this entry.
            "constructive-methods", // Use this category key for filtering and grouping.
            "Constructive methods", // Display the scientific family label separately from its key.
            "Canonical GRASP construction/local-search cost plus O(m) alpha sampling and periodic O(m) probability updates", // Store the stated runtime cost and its scope as catalog metadata.
            "Canonical GRASP workspace plus O(m) reactive alpha statistics", // Store the stated storage requirement as catalog metadata.
            "Constructive optimization problems with positive objective values, a GRASP construction model and compatible reusable local search", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/Constructive/ReactiveGraspOptimizer.cs", // Locate the implementation relative to the repository root.
            "Prais & Ribeiro (2000), Reactive GRASP: An Application to a Matrix Decomposition Problem in TDMA Traffic Assignment, INFORMS Journal on Computing 12(3), 164-176", // Carry the selected scientific citation with this entry.
            "10.1287/ijoc.12.3.164.12639", // Store the recorded DOI alongside the textual citation.
            "Discrete alpha probabilities start uniformly and are periodically updated from per-alpha average locally improved solution quality using the Prais-Ribeiro ratio rule."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "grasp-path-relinking", // Use this stable variant key for lookup.
            "GRASP with Path Relinking", // Display this name when browsing catalog entries.
            "GraspPathRelinkingOptimizer<TSolution>", // Identify the implementation type recorded for this entry.
            "constructive-methods", // Use this category key for filtering and grouping.
            "Constructive methods", // Display the scientific family label separately from its key.
            "Canonical GRASP + online pairwise PR; optional EvPR adds O(E^2*C_PR) per evolutionary generation plus optional offspring local-search cost", // Store the stated runtime cost and its scope as catalog metadata.
            "O(E*|solution| + path workspace); EvPR keeps bounded current/next elite populations and pooled randomized-path probes", // Store the stated storage requirement as catalog metadata.
            "Finite attribute-based path spaces with GRASP construction, compatible local search, integral non-negative distance and target-directed reversible moves", // Record the problem conditions and representations covered by this entry.
            true, // Require domain-specific components when composing this method.
            "src/MetaheuristicsPlatform/Algorithms/Constructive/GraspPathRelinkingOptimizer.cs", // Locate the implementation relative to the repository root.
            "Resende & Werneck (2004), Journal of Heuristics 10(1), 59-88; Aiex, Resende, Pardalos & Toraldo (2005), INFORMS Journal on Computing 17(2), 224-247; Resende, Marti, Gallego & Duarte (2010), Computers & Operations Research 37(3), 498-508; Ribeiro & Resende (2012), Journal of Heuristics 18(2), 193-214", // Carry the selected scientific citation with this entry.
            "10.1287/ijoc.1030.0059", // Store the recorded DOI alongside the textual citation.
            "Quality/diversity elite memory, advanced forward/backward/back-and-forward/mixed pairwise path relinking, truncation, greedy-randomized pooled RCL selection, and optional EvolutionaryPathRelinkingProcedure<TSolution> all-pairs elite evolution."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "biogeography-based-optimization-simon-2008", // Use this stable variant key for lookup.
            "Biogeography-Based Optimization", // Display this name when browsing catalog entries.
            "BiogeographyBasedOptimizationOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(N log N + N^2 D) per generation plus objective-evaluation cost", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND + N)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization using rank-based immigration, emigration, mutation and elitism", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/BiogeographyBasedOptimization/BiogeographyBasedOptimizationOptimizer.cs", // Locate the implementation relative to the repository root.
            "Simon (2008), Biogeography-Based Optimization, IEEE Transactions on Evolutionary Computation 12(6), 702-713", // Carry the selected scientific citation with this entry.
            "10.1109/TEVC.2008.919004", // Store the recorded DOI alongside the textual citation.
            "Canonical rank-derived species counts, linear immigration/emigration curves, equilibrium species-probability mutation, explicit elitism and bounded SIV repair."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "cuckoo-search-yang-deb-2009", // Use this stable variant key for lookup.
            "Cuckoo Search via Levy Flights", // Display this name when browsing catalog entries.
            "CuckooSearchOptimizer", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(D + N log N + p_a N D) per published generation plus objective-evaluation cost", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND + N)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization with Levy-flight exploration and nest abandonment", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/CuckooSearch/CuckooSearchOptimizer.cs", // Locate the implementation relative to the repository root.
            "Yang & Deb (2009), Cuckoo Search via Levy Flights, NaBIC 2009, 210-214", // Carry the selected scientific citation with this entry.
            "10.1109/NABIC.2009.5393690", // Store the recorded DOI alongside the textual citation.
            "Published Yang-Deb pseudocode: one randomly chosen cuckoo Levy-flight proposal, random host-nest comparison, replacement of a p_a fraction of worst nests by new random nests, elitist retention and ranking. The Levy-flight operator is realized internally with Mantegna's symmetric beta=1.5 construction; beta is intentionally not exposed as a configurable public parameter for this canonical identity."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "bat-algorithm-yang-2010", // Use this stable variant key for lookup.
            "Bat Algorithm", // Display this name when browsing catalog entries.
            "BatAlgorithmOptimizer", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(ND) per generation plus N objective evaluations", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND + N)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization with frequency-tuned motion, pulse-rate local search and loudness acceptance", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/BatAlgorithm/BatAlgorithmOptimizer.cs", // Locate the implementation relative to the repository root.
            "Yang (2010), A New Metaheuristic Bat-Inspired Algorithm, NICSO 2010, 65-74", // Carry the selected scientific citation with this entry.
            "10.1007/978-3-642-12538-6_6", // Store the recorded DOI alongside the textual citation.
            "Canonical frequency/velocity/position update, best-centered local random walk, loudness-gated greedy acceptance, geometric loudness decay and asymptotic pulse-rate growth."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "flower-pollination-algorithm-yang-2012", // Use this stable variant key for lookup.
            "Flower Pollination Algorithm", // Display this name when browsing catalog entries.
            "FlowerPollinationOptimizer", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(ND) per generation plus N objective evaluations", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND + N)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization mixing global Levy pollination and local flower constancy", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/FlowerPollination/FlowerPollinationOptimizer.cs", // Locate the implementation relative to the repository root.
            "Yang (2012), Flower Pollination Algorithm for Global Optimization, UCNC 2012, LNCS 7445, 240-249", // Carry the selected scientific citation with this entry.
            "10.1007/978-3-642-32894-7_27", // Store the recorded DOI alongside the textual citation.
            "Canonical switch-controlled global Levy pollination toward the current best and local random flower-pair pollination with greedy replacement. The Levy-flight operator uses a fixed internal Mantegna beta=1.5 numerical realization rather than exposing a later variant parameter."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "grey-wolf-optimizer-mirjalili-mirjalili-lewis-2014", // Use this stable variant key for lookup.
            "Grey Wolf Optimizer", // Display this name when browsing catalog entries.
            "GreyWolfOptimizer", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(ND + N log N) per generation plus N objective evaluations", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND + N)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization using alpha/beta/delta leadership and encircling dynamics", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/GreyWolf/GreyWolfOptimizer.cs", // Locate the implementation relative to the repository root.
            "Mirjalili, Mirjalili & Lewis (2014), Grey Wolf Optimizer, Advances in Engineering Software 69, 46-61", // Carry the selected scientific citation with this entry.
            "10.1016/j.advengsoft.2013.12.007", // Store the recorded DOI alongside the textual citation.
            "Canonical alpha-beta-delta leadership, three independent A/C encircling vectors, arithmetic mean position update and linear a decrease from 2 to 0."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "moth-flame-optimization-mirjalili-2015", // Use this stable variant key for lookup.
            "Moth-Flame Optimization", // Display this name when browsing catalog entries.
            "MothFlameOptimizer", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(ND + N log N) per generation plus N objective evaluations", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND + N)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization with logarithmic moth-to-flame spirals and a linearly decreasing flame count", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/MothFlame/MothFlameOptimizer.cs", // Locate the implementation relative to the repository root.
            "Mirjalili (2015), Moth-flame optimization algorithm: A novel nature-inspired heuristic paradigm, Knowledge-Based Systems 89, 228-249", // Carry the selected scientific citation with this entry.
            "10.1016/j.knosys.2015.07.006", // Store the recorded DOI alongside the textual citation.
            "Canonical moth/flame dual population, historical flame elitism, logarithmic spiral update, and linearly decreasing flame count from Mirjalili (2015)."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "whale-optimization-algorithm-mirjalili-lewis-2016", // Use this stable variant key for lookup.
            "Whale Optimization Algorithm", // Display this name when browsing catalog entries.
            "WhaleOptimizationAlgorithmOptimizer", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(ND) per generation plus N objective evaluations", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND + N)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization with encircling, random-prey exploration and logarithmic bubble-net spirals", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/WhaleOptimization/WhaleOptimizationAlgorithmOptimizer.cs", // Locate the implementation relative to the repository root.
            "Mirjalili & Lewis (2016), The Whale Optimization Algorithm, Advances in Engineering Software 95, 51-67", // Carry the selected scientific citation with this entry.
            "10.1016/j.advengsoft.2016.01.008", // Store the recorded DOI alongside the textual citation.
            "Canonical WOA with scalar A/C coefficients per whale, random-prey exploration for |A|>=1, best-prey encircling for |A|<1, and the 50/50 logarithmic spiral mechanism."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "sine-cosine-algorithm-mirjalili-2016", // Use this stable variant key for lookup.
            "Sine Cosine Algorithm", // Display this name when browsing catalog entries.
            "SineCosineAlgorithmOptimizer", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(ND) per generation plus N objective evaluations", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND + N)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization with sine/cosine oscillation around the best destination", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/SineCosine/SineCosineAlgorithmOptimizer.cs", // Locate the implementation relative to the repository root.
            "Mirjalili (2016), SCA: A Sine Cosine Algorithm for solving optimization problems, Knowledge-Based Systems 96, 120-133", // Carry the selected scientific citation with this entry.
            "10.1016/j.knosys.2015.12.022", // Store the recorded DOI alongside the textual citation.
            "Canonical SCA with linearly decreasing r1, r2 in [0,2pi), r3 in [0,2), and an equiprobable sine/cosine switch r4."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "salp-swarm-algorithm-mirjalili-gandomi-mirjalili-saremi-faris-mirjalili-2017", // Use this stable variant key for lookup.
            "Salp Swarm Algorithm", // Display this name when browsing catalog entries.
            "SalpSwarmAlgorithmOptimizer", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(ND) per generation plus N objective evaluations", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND + N)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization with food-directed leaders and chain-following salps", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/SalpSwarm/SalpSwarmAlgorithmOptimizer.cs", // Locate the implementation relative to the repository root.
            "Mirjalili, Gandomi, Mirjalili, Saremi, Faris & Mirjalili (2017), Salp Swarm Algorithm: A bio-inspired optimizer for engineering design problems, Advances in Engineering Software 114, 163-191", // Carry the selected scientific citation with this entry.
            "10.1016/j.advengsoft.2017.07.002", // Store the recorded DOI alongside the textual citation.
            "Canonical single-objective SSA with c1=2 exp(-(4t/T)^2), leader coordinates sampled around the food source, and followers updated by the published half-sum chain rule."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "harris-hawks-optimization-heidari-mirjalili-faris-aljarah-mafarja-chen-2019", // Use this stable variant key for lookup.
            "Harris Hawks Optimization", // Display this name when browsing catalog entries.
            "HarrisHawksOptimizer", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(ND) population motion plus up to 2N rapid-dive candidate evaluations per generation", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND + N)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization using surprise-pounce exploration, besiege modes and Levy rapid dives", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/HarrisHawks/HarrisHawksOptimizer.cs", // Locate the implementation relative to the repository root.
            "Heidari, Mirjalili, Faris, Aljarah, Mafarja & Chen (2019), Harris hawks optimization: Algorithm and applications, Future Generation Computer Systems 97, 849-872", // Carry the selected scientific citation with this entry.
            "10.1016/j.future.2019.02.028", // Store the recorded DOI alongside the textual citation.
            "Canonical HHO exploration plus four exploitation modes governed by escaping energy and prey escape probability, including beta=1.5 Levy rapid dives."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "big-bang-big-crunch-erol-eksin-2006", // Use this stable variant key for lookup.
            "Big Bang-Big Crunch", // Display this name when browsing catalog entries.
            "BigBangBigCrunchOptimizer", // Identify the implementation type recorded for this entry.
            "other-metaheuristics", // Use this category key for filtering and grouping.
            "Other / music-inspired methods", // Display the scientific family label separately from its key.
            "O(ND) per iteration plus N objective evaluations", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization using alternating random expansion and a shrinking Big-Crunch representative", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/BigBangBigCrunch/BigBangBigCrunchOptimizer.cs", // Locate the implementation relative to the repository root.
            "Erol & Eksin (2006), A new optimization method: Big Bang-Big Crunch, Advances in Engineering Software 37(2), 106-111", // Carry the selected scientific citation with this entry.
            "10.1016/j.advengsoft.2005.04.005", // Store the recorded DOI alongside the textual citation.
            "Published BB-BC minimal-cost representative option with Gaussian Big-Bang sampling whose radius decreases as alpha/t; no later local-search hybrid is mixed in."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "gravitational-search-algorithm-rashedi-nezamabadi-pour-saryazdi-2009", // Use this stable variant key for lookup.
            "Gravitational Search Algorithm", // Display this name when browsing catalog entries.
            "GravitationalSearchOptimizer", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(N K D) per iteration plus N objective evaluations, with K decreasing from the population toward the published 2% terminal fraction", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND + N)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization using fitness-dependent masses, decaying gravitational attraction and velocity updates", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/GravitationalSearch/GravitationalSearchOptimizer.cs", // Locate the implementation relative to the repository root.
            "Rashedi, Nezamabadi-pour & Saryazdi (2009), GSA: A Gravitational Search Algorithm, Information Sciences 179(13), 2232-2248", // Carry the selected scientific citation with this entry.
            "10.1016/j.ins.2009.03.004", // Store the recorded DOI alongside the textual citation.
            "Canonical GSA mass normalization, G(t)=G0 exp(-alpha t/T), elitist Kbest force set decreasing toward 2%, randomly weighted gravitational acceleration, velocity and position updates."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "teaching-learning-based-optimization-rao-savsani-vakharia-2011", // Use this stable variant key for lookup.
            "Teaching-Learning-Based Optimization", // Display this name when browsing catalog entries.
            "TeachingLearningBasedOptimizationOptimizer", // Identify the implementation type recorded for this entry.
            "other-metaheuristics", // Use this category key for filtering and grouping.
            "Other / music-inspired methods", // Display the scientific family label separately from its key.
            "O(ND) per iteration plus 2N objective evaluations", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization using teacher-phase mean displacement and learner-to-learner interaction without algorithm-specific tuning parameters", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/TeachingLearningBasedOptimization/TeachingLearningBasedOptimizationOptimizer.cs", // Locate the implementation relative to the repository root.
            "Rao, Savsani & Vakharia (2011), Teaching-learning-based optimization: A novel method for constrained mechanical design optimization problems, Computer-Aided Design 43(3), 303-315", // Carry the selected scientific citation with this entry.
            "10.1016/j.cad.2010.12.015", // Store the recorded DOI alongside the textual citation.
            "Canonical 2011 TLBO teacher phase with randomly selected teaching factor 1 or 2, followed by the published learner phase and greedy replacement after each candidate evaluation."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "crow-search-algorithm-askarzadeh-2016", // Use this stable variant key for lookup.
            "Crow Search Algorithm", // Display this name when browsing catalog entries.
            "CrowSearchOptimizer", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(ND) per iteration plus N objective evaluations", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization using personal hiding-place memory, crow following, flight length and awareness-controlled random relocation", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/CrowSearch/CrowSearchOptimizer.cs", // Locate the implementation relative to the repository root.
            "Askarzadeh (2016), A novel metaheuristic method for solving constrained engineering optimization problems: Crow search algorithm, Computers & Structures 169, 1-12", // Carry the selected scientific citation with this entry.
            "10.1016/j.compstruc.2016.03.001", // Store the recorded DOI alongside the textual citation.
            "Canonical CSA with each crow following another crow memory when the target is unaware, random relocation when it is aware, and personal-memory greedy update; paper benchmark controls fl=2 and AP=0.1 are the defaults."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "jaya-algorithm-rao-2016", // Use this stable variant key for lookup.
            "Jaya Algorithm", // Display this name when browsing catalog entries.
            "JayaOptimizer", // Identify the implementation type recorded for this entry.
            "other-metaheuristics", // Use this category key for filtering and grouping.
            "Other / music-inspired methods", // Display the scientific family label separately from its key.
            "O(ND) per iteration plus N objective evaluations", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free population optimization that moves every variable toward the current best and away from the current worst without algorithm-specific control parameters", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/Jaya/JayaOptimizer.cs", // Locate the implementation relative to the repository root.
            "Rao (2016), Jaya: A simple and new optimization algorithm for solving constrained and unconstrained optimization problems, International Journal of Industrial Engineering Computations 7(1), 19-34", // Carry the selected scientific citation with this entry.
            "10.5267/j.ijiec.2015.8.004", // Store the recorded DOI alongside the textual citation.
            "Canonical Jaya best/worst update with per-variable r1/r2 draws, the published absolute-value terms and greedy replacement; population size and iteration budget are the only controls."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "imperialist-competitive-algorithm-atashpaz-gargari-lucas-2007", // Use this stable variant key for lookup.
            "Imperialist Competitive Algorithm", // Display this name when browsing catalog entries.
            "ImperialistCompetitiveAlgorithmOptimizer", // Identify the implementation type recorded for this entry.
            "other-metaheuristics", // Use this category key for filtering and grouping.
            "Other / music-inspired methods", // Display the scientific family label separately from its key.
            "O(ND) per iteration plus assimilation/revolution objective evaluations", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND + N)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization using countries, empires, assimilation, revolution and imperialistic competition", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/ImperialistCompetitiveAlgorithm/ImperialistCompetitiveAlgorithmOptimizer.cs", // Locate the implementation relative to the repository root.
            "Atashpaz-Gargari and Lucas (2007), Imperialist competitive algorithm: An algorithm for optimization inspired by imperialistic competition, IEEE Congress on Evolutionary Computation, 4661-4667", // Carry the selected scientific citation with this entry.
            "10.1109/CEC.2007.4425083", // Store the recorded DOI alongside the textual citation.
            "Canonical ICA lifecycle with fitness-ranked imperialists, probabilistic colony allocation, beta-scaled assimilation with angular deviation, revolution, imperialist/colony exchange and weakest-empire competition."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "black-hole-algorithm-hatamlou-2013", // Use this stable variant key for lookup.
            "Black Hole Algorithm", // Display this name when browsing catalog entries.
            "BlackHoleOptimizer", // Identify the implementation type recorded for this entry.
            "other-metaheuristics", // Use this category key for filtering and grouping.
            "Other / music-inspired methods", // Display the scientific family label separately from its key.
            "O(ND) per iteration plus N-1 attraction evaluations and event-horizon replacement evaluations", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND)", // Store the stated storage requirement as catalog metadata.
            "Positive-cost bounded continuous minimization using attraction to the current black hole and event-horizon replacement", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/BlackHole/BlackHoleOptimizer.cs", // Locate the implementation relative to the repository root.
            "Hatamlou (2013), Black hole: A new heuristic optimization approach for data clustering, Information Sciences 222, 175-184", // Carry the selected scientific citation with this entry.
            "10.1016/j.ins.2012.08.023", // Store the recorded DOI alongside the textual citation.
            "Canonical Black Hole Algorithm: every star moves toward the current best using one uniform scalar, a better star becomes the black hole, and stars inside the published event horizon are reinitialized."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "symbiotic-organisms-search-cheng-prayogo-2014", // Use this stable variant key for lookup.
            "Symbiotic Organisms Search", // Display this name when browsing catalog entries.
            "SymbioticOrganismsSearchOptimizer", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(ND) per cycle plus 4N objective evaluations", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization with parameter-free mutualism, commensalism and parasitism phases", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/SymbioticOrganismsSearch/SymbioticOrganismsSearchOptimizer.cs", // Locate the implementation relative to the repository root.
            "Cheng and Prayogo (2014), Symbiotic Organisms Search: A new metaheuristic optimization algorithm, Computers & Structures 139, 98-112", // Carry the selected scientific citation with this entry.
            "10.1016/j.compstruc.2014.03.007", // Store the recorded DOI alongside the textual citation.
            "Canonical SOS with mutualism benefit factors in {1,2}, commensalism random factor in [-1,1], parasite-vector mutation, and greedy replacement after each published interaction."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "multi-verse-optimizer-mirjalili-mirjalili-hatamlou-2016", // Use this stable variant key for lookup.
            "Multi-Verse Optimizer", // Display this name when browsing catalog entries.
            "MultiVerseOptimizer", // Identify the implementation type recorded for this entry.
            "other-metaheuristics", // Use this category key for filtering and grouping.
            "Other / music-inspired methods", // Display the scientific family label separately from its key.
            "O(ND + N log N) per iteration plus N objective evaluations", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND + N)", // Store the stated storage requirement as catalog metadata.
            "Non-negative-cost bounded continuous minimization using white-hole exchange and best-universe wormholes", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/MultiVerseOptimizer/MultiVerseOptimizer.cs", // Locate the implementation relative to the repository root.
            "Mirjalili, Mirjalili and Hatamlou (2016), Multi-Verse Optimizer: a nature-inspired algorithm for global optimization, Neural Computing and Applications 27, 495-513", // Carry the selected scientific citation with this entry.
            "10.1007/s00521-015-1870-7", // Store the recorded DOI alongside the textual citation.
            "Canonical minimization-oriented MVO white-hole roulette, normalized inflation rates, elite best universe, linearly increasing wormhole existence probability and power-law travelling distance rate with p=6 by default."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "equilibrium-optimizer-faramarzi-heidarinejad-stephens-mirjalili-2020", // Use this stable variant key for lookup.
            "Equilibrium Optimizer", // Display this name when browsing catalog entries.
            "EquilibriumOptimizer", // Identify the implementation type recorded for this entry.
            "other-metaheuristics", // Use this category key for filtering and grouping.
            "Other / music-inspired methods", // Display the scientific family label separately from its key.
            "O(ND) per iteration plus N objective evaluations", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization using an equilibrium pool, exponential turnover and generation-rate control", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/EquilibriumOptimizer/EquilibriumOptimizer.cs", // Locate the implementation relative to the repository root.
            "Faramarzi, Heidarinejad, Stephens and Mirjalili (2020), Equilibrium optimizer: A novel optimization algorithm, Knowledge-Based Systems 191, 105190", // Carry the selected scientific citation with this entry.
            "10.1016/j.knosys.2019.105190", // Store the recorded DOI alongside the textual citation.
            "Canonical EO with four best equilibrium candidates plus their average, a1=2, a2=1, GP=0.5 defaults, exponential F term, generation probability and source-code memory saving."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "inertia-weight-particle-swarm-shi-eberhart-1998", // Use this stable variant key for lookup.
            "Inertia Weight Particle Swarm Optimization", // Display this name when browsing catalog entries.
            "InertiaWeightParticleSwarmOptimizer", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(ND) movement plus N objective evaluations per iteration", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous derivative-free optimization using the 1998 constant inertia-weight PSO mechanism", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/PSO/Scientific/InertiaWeightParticleSwarmOptimizer.cs", // Locate the implementation relative to the repository root.
            "Shi & Eberhart (1998), A Modified Particle Swarm Optimizer, Proceedings of the 1998 IEEE International Conference on Evolutionary Computation, 69-73", // Carry the selected scientific citation with this entry.
            "10.1109/ICEC.1998.699146", // Store the recorded DOI alongside the textual citation.
            "Canonical synchronous global-best PSO with explicit constant inertia weight w; it does not silently substitute the later linearly decreasing inertia schedule."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "constriction-particle-swarm-clerc-kennedy-2002", // Use this stable variant key for lookup.
            "Clerc-Kennedy Constriction Particle Swarm", // Display this name when browsing catalog entries.
            "ConstrictionParticleSwarmOptimizer", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(ND) movement plus N objective evaluations per iteration", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous optimization using the Clerc-Kennedy constriction analysis with phi > 4", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/PSO/Scientific/ConstrictionParticleSwarmOptimizer.cs", // Locate the implementation relative to the repository root.
            "Clerc & Kennedy (2002), The particle swarm - explosion, stability, and convergence in a multidimensional complex space, IEEE Transactions on Evolutionary Computation 6(1), 58-73", // Carry the selected scientific citation with this entry.
            "10.1109/4235.985692", // Store the recorded DOI alongside the textual citation.
            "Canonical constriction-factor velocity dynamics with chi computed from phi=c1+c2 and kappa; default c1=c2=2.05, phi=4.10, kappa=1."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "bare-bones-particle-swarm-kennedy-2003", // Use this stable variant key for lookup.
            "Bare Bones Particle Swarm", // Display this name when browsing catalog entries.
            "BareBonesParticleSwarmOptimizer", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(ND) Gaussian sampling plus N objective evaluations per iteration", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous optimization using velocity-free Gaussian sampling around personal/global best positions", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/PSO/BareBones/BareBonesParticleSwarmOptimizer.cs", // Locate the implementation relative to the repository root.
            "Kennedy (2003), Bare bones particle swarms, Proceedings of the 2003 IEEE Swarm Intelligence Symposium, 80-87", // Carry the selected scientific citation with this entry.
            "10.1109/SIS.2003.1202251", // Store the recorded DOI alongside the textual citation.
            "Velocity is eliminated. Each coordinate is sampled from a Gaussian centered at (p_i+g)/2 with standard deviation |p_i-g|, followed by bounded repair and personal-best update."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "fully-informed-particle-swarm-mendes-kennedy-neves-2004", // Use this stable variant key for lookup.
            "Fully Informed Particle Swarm", // Display this name when browsing catalog entries.
            "FullyInformedParticleSwarmOptimizer", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(N^2D) for the fully connected unweighted informer structure plus N evaluations per iteration", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous optimization where every particle is influenced by all informers rather than a single neighborhood best", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/PSO/Scientific/FullyInformedParticleSwarmOptimizer.cs", // Locate the implementation relative to the repository root.
            "Mendes, Kennedy & Neves (2004), The Fully Informed Particle Swarm: Simpler, Maybe Better, IEEE Transactions on Evolutionary Computation 8(3), 204-210", // Carry the selected scientific citation with this entry.
            "10.1109/TEVC.2004.826074", // Store the recorded DOI alongside the textual citation.
            "Unweighted fully informed structure: total acceleration is divided equally among all informers, with independent random multipliers per informer and coordinate, combined with Clerc-Kennedy constriction."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "comprehensive-learning-particle-swarm-liang-qin-suganthan-baskar-2006", // Use this stable variant key for lookup.
            "Comprehensive Learning Particle Swarm Optimizer", // Display this name when browsing catalog entries.
            "ComprehensiveLearningParticleSwarmOptimizer", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(ND) exemplar-guided movement plus N objective evaluations per iteration", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND)", // Store the stated storage requirement as catalog metadata.
            "Multimodal bounded continuous global optimization using dimension-wise exemplars learned from different particles", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/PSO/ComprehensiveLearning/ComprehensiveLearningParticleSwarmOptimizer.cs", // Locate the implementation relative to the repository root.
            "Liang, Qin, Suganthan & Baskar (2006), Comprehensive learning particle swarm optimizer for global optimization of multimodal functions, IEEE Transactions on Evolutionary Computation 10(3), 281-295", // Carry the selected scientific citation with this entry.
            "10.1109/TEVC.2005.857610", // Store the recorded DOI alongside the textual citation.
            "Dimension-wise comprehensive learning with particle-specific Pc, two-particle tournaments, c=1.49445, inertia 0.9 to 0.4 and refreshing gap m=7."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "cooperative-particle-swarm-cpso-sk-van-den-bergh-engelbrecht-2004", // Use this stable variant key for lookup.
            "Cooperative Particle Swarm Optimization (CPSO-SK)", // Display this name when browsing catalog entries.
            "CooperativeParticleSwarmOptimizer", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(KSD) movement with K*S context-vector objective evaluations per iteration", // Store the stated runtime cost and its scope as catalog metadata.
            "O(SD + D)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous optimization benefiting from cooperative decomposition of the decision vector into component subspaces", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/PSO/Cooperative/CooperativeParticleSwarmOptimizer.cs", // Locate the implementation relative to the repository root.
            "van den Bergh & Engelbrecht (2004), A Cooperative Approach to Particle Swarm Optimization, IEEE Transactions on Evolutionary Computation 8(3), 225-239", // Carry the selected scientific citation with this entry.
            "10.1109/TEVC.2004.826069", // Store the recorded DOI alongside the textual citation.
            "CPSO-SK cooperative decomposition: K sub-swarms optimize disjoint components and are evaluated through a shared context vector assembled from the current best component of every sub-swarm."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "standard-particle-swarm-bratton-kennedy-2007", // Use this stable variant key for lookup.
            "Standard Particle Swarm Optimization 2007", // Display this name when browsing catalog entries.
            "StandardPso2007Optimizer", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(ND + N^2) per iteration for explicit adaptive-random informer discovery plus N objective evaluations", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND + N^2)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous baseline PSO with standardized parameter values and adaptive random local communication", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/PSO/Standard2007/StandardPso2007Optimizer.cs", // Locate the implementation relative to the repository root.
            "Bratton & Kennedy (2007), Defining a Standard for Particle Swarm Optimization, Proceedings of the 2007 IEEE Swarm Intelligence Symposium, 120-127", // Carry the selected scientific citation with this entry.
            "10.1109/SIS.2007.368035", // Store the recorded DOI alongside the textual citation.
            "SPSO-2007 parameterization w=1/(2 ln 2), c=1/2+ln 2, default swarm size 10+floor(2 sqrt(D)), K=3 random informing attempts and topology regeneration on non-improvement."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "species-based-particle-swarm-parrott-li-2006", // Use this stable variant key for lookup.
            "Species-Based Particle Swarm Optimization", // Display this name when browsing catalog entries.
            "SpeciesBasedParticleSwarmOptimizer", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(N^2D) species reconstruction plus O(ND) movement and N objective evaluations per iteration", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND + N)", // Store the stated storage requirement as catalog metadata.
            "Static multimodal bounded continuous optimization where multiple species should form around different dominating personal-best seeds", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/PSO/Speciation/SpeciesBasedParticleSwarmOptimizer.cs", // Locate the implementation relative to the repository root.
            "Parrott & Li (2006), Locating and tracking multiple dynamic optima by a particle swarm model using speciation, IEEE Transactions on Evolutionary Computation 10(4), 440-458", // Carry the selected scientific citation with this entry.
            "10.1109/TEVC.2005.859468", // Store the recorded DOI alongside the textual citation.
            "Static SPSO mode: personal bests are sorted by dominance, species seeds are formed with a distance radius, and each particle uses its current species seed as neighborhood best."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "nsga-ii-deb-pratap-agarwal-meyarivan-2002", // Use this stable variant key for lookup.
            "NSGA-II", // Display this name when browsing catalog entries.
            "NsgaIIOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(MN^2) nondominated sorting plus objective evaluations per generation", // Store the stated runtime cost and its scope as catalog metadata.
            "O(MN+ND)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous native multiobjective Pareto optimization", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/Multiobjective/NsgaII/NsgaIIOptimizer.cs", // Locate the implementation relative to the repository root.
            "Deb, Pratap, Agarwal & Meyarivan (2002), A Fast and Elitist Multiobjective Genetic Algorithm: NSGA-II, IEEE Transactions on Evolutionary Computation 6(2), 182-197", // Carry the selected scientific citation with this entry.
            "10.1109/4235.996017", // Store the recorded DOI alongside the textual citation.
            "Fast nondominated sorting, elitist parent-offspring survival and crowding-distance diversity."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "paes-knowles-corne-2000", // Use this stable variant key for lookup.
            "Pareto Archived Evolution Strategy", // Display this name when browsing catalog entries.
            "PaesOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(AM) archive dominance per mutation step", // Store the stated runtime cost and its scope as catalog metadata.
            "O(A(D+M))", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous native multiobjective Pareto optimization", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/Multiobjective/Paes/PaesOptimizer.cs", // Locate the implementation relative to the repository root.
            "Knowles & Corne (2000), Approximating the Nondominated Front Using the Pareto Archived Evolution Strategy, Evolutionary Computation 8(2), 149-172", // Carry the selected scientific citation with this entry.
            "10.1162/106365600568167", // Store the recorded DOI alongside the textual citation.
            "Canonical (1+1)-PAES local mutation with Pareto archive and adaptive objective-space grid."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "pesa-ii-corne-jerram-knowles-oates-2001", // Use this stable variant key for lookup.
            "PESA-II", // Display this name when browsing catalog entries.
            "PesaIIOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(ANM) archive/grid selection plus objective evaluations", // Store the stated runtime cost and its scope as catalog metadata.
            "O((A+N)(D+M))", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous native multiobjective Pareto optimization", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/Multiobjective/PesaII/PesaIIOptimizer.cs", // Locate the implementation relative to the repository root.
            "Corne, Jerram, Knowles & Oates (2001), PESA-II: Region-Based Selection in Evolutionary Multiobjective Optimization, GECCO 2001, 283-290", // Carry the selected scientific citation with this entry.
            "10.5555/2955239.2955289", // Store the recorded DOI alongside the textual citation.
            "Region-based selection from an external nondominated archive using adaptive hyperbox density."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "ibea-zitzler-kunzli-2004", // Use this stable variant key for lookup.
            "Indicator-Based Evolutionary Algorithm", // Display this name when browsing catalog entries.
            "IbeaOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(MN^2) binary-indicator fitness per environmental selection", // Store the stated runtime cost and its scope as catalog metadata.
            "O(MN)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous native multiobjective Pareto optimization", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/Multiobjective/Ibea/IbeaOptimizer.cs", // Locate the implementation relative to the repository root.
            "Zitzler & Kunzli (2004), Indicator-Based Selection in Multiobjective Search, PPSN VIII, LNCS 3242, 832-842", // Carry the selected scientific citation with this entry.
            "10.1007/978-3-540-30217-9_84", // Store the recorded DOI alongside the textual citation.
            "Binary additive-epsilon indicator fitness directly drives environmental selection."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "moead-zhang-li-2007", // Use this stable variant key for lookup.
            "MOEA/D", // Display this name when browsing catalog entries.
            "MoeadOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(NTM) neighborhood scalarization updates plus objective evaluations", // Store the stated runtime cost and its scope as catalog metadata.
            "O(N(D+M+T))", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous native multiobjective Pareto optimization", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/Multiobjective/Moead/MoeadOptimizer.cs", // Locate the implementation relative to the repository root.
            "Zhang & Li (2007), MOEA/D: A Multiobjective Evolutionary Algorithm Based on Decomposition, IEEE Transactions on Evolutionary Computation 11(6), 712-731", // Carry the selected scientific citation with this entry.
            "10.1109/TEVC.2007.892759", // Store the recorded DOI alongside the textual citation.
            "Tchebycheff decomposition into neighboring scalar subproblems with differential reproduction and ideal-point updates."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "mopso-coello-pulido-lechuga-2004", // Use this stable variant key for lookup.
            "Multiobjective Particle Swarm Optimizer", // Display this name when browsing catalog entries.
            "MopsoOptimizer", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(ND+AM) swarm motion and repository maintenance per iteration", // Store the stated runtime cost and its scope as catalog metadata.
            "O((N+A)(D+M))", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous native multiobjective Pareto optimization", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/Multiobjective/Mopso/MopsoOptimizer.cs", // Locate the implementation relative to the repository root.
            "Coello Coello, Pulido & Lechuga (2004), Handling Multiple Objectives With Particle Swarm Optimization, IEEE Transactions on Evolutionary Computation 8(3), 256-279", // Carry the selected scientific citation with this entry.
            "10.1109/TEVC.2004.826067", // Store the recorded DOI alongside the textual citation.
            "Pareto-repository PSO with adaptive hypercubes, inverse-density leader selection, pbest dominance and decaying mutation."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "smpso-nebro-durillo-garcia-nieto-coello-luna-alba-2009", // Use this stable variant key for lookup.
            "SMPSO", // Display this name when browsing catalog entries.
            "SmpsoOptimizer", // Identify the implementation type recorded for this entry.
            "swarm-intelligence", // Use this category key for filtering and grouping.
            "Swarm intelligence", // Display the scientific family label separately from its key.
            "O(ND+AM) speed-constrained swarm motion and archive maintenance", // Store the stated runtime cost and its scope as catalog metadata.
            "O((N+A)(D+M))", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous native multiobjective Pareto optimization", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/Multiobjective/Smpso/SmpsoOptimizer.cs", // Locate the implementation relative to the repository root.
            "Nebro, Durillo, Garcia-Nieto, Coello Coello, Luna & Alba (2009), SMPSO: A New PSO-Based Metaheuristic for Multi-objective Optimization, IEEE MCDM 2009, 66-73", // Carry the selected scientific citation with this entry.
            "10.1109/MCDM.2009.4938830", // Store the recorded DOI alongside the textual citation.
            "Speed-constrained MOPSO with constriction, componentwise velocity bounds, polynomial turbulence and external archive."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "nsga-iii-deb-jain-2014", // Use this stable variant key for lookup.
            "NSGA-III", // Display this name when browsing catalog entries.
            "NsgaIIIOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(MN^2+NRM) sorting and reference-direction association per generation", // Store the stated runtime cost and its scope as catalog metadata.
            "O(N(D+M)+RM)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous native multiobjective Pareto optimization", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/Multiobjective/NsgaIII/NsgaIIIOptimizer.cs", // Locate the implementation relative to the repository root.
            "Deb & Jain (2014), An Evolutionary Many-Objective Optimization Algorithm Using Reference-Point-Based Nondominated Sorting Approach, Part I, IEEE Transactions on Evolutionary Computation 18(4), 577-601", // Carry the selected scientific citation with this entry.
            "10.1109/TEVC.2013.2281535", // Store the recorded DOI alongside the textual citation.
            "NSGA-II framework with normalized objective vectors, Das-Dennis reference directions and reference niching."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "sms-emoa-beume-naujoks-emmerich-2007", // Use this stable variant key for lookup.
            "SMS-EMOA", // Display this name when browsing catalog entries.
            "SmsEmoaOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "Steady-state nondominated sorting plus dominated-hypervolume contribution selection", // Store the stated runtime cost and its scope as catalog metadata.
            "O(N(D+M)) plus hypervolume recursion", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous native multiobjective Pareto optimization", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/Multiobjective/SmsEmoa/SmsEmoaOptimizer.cs", // Locate the implementation relative to the repository root.
            "Beume, Naujoks & Emmerich (2007), SMS-EMOA: Multiobjective Selection Based on Dominated Hypervolume, European Journal of Operational Research 181(3), 1653-1669", // Carry the selected scientific citation with this entry.
            "10.1016/j.ejor.2006.08.008", // Store the recorded DOI alongside the textual citation.
            "Steady-state environmental selection removes the minimum dominated-hypervolume contributor from the worst front."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "rvea-cheng-jin-olhofer-sendhoff-2016", // Use this stable variant key for lookup.
            "RVEA", // Display this name when browsing catalog entries.
            "RveaOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(NRM) reference-vector association and angle-penalized selection per generation", // Store the stated runtime cost and its scope as catalog metadata.
            "O(N(D+M)+RM)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous native multiobjective Pareto optimization", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/Multiobjective/Rvea/RveaOptimizer.cs", // Locate the implementation relative to the repository root.
            "Cheng, Jin, Olhofer & Sendhoff (2016), A Reference Vector Guided Evolutionary Algorithm for Many-Objective Optimization, IEEE Transactions on Evolutionary Computation 20(5), 773-791", // Carry the selected scientific citation with this entry.
            "10.1109/TEVC.2016.2519378", // Store the recorded DOI alongside the textual citation.
            "Reference-vector guided many-objective selection using angle-penalized distance normalized by nearest reference-vector angle and periodic vector adaptation."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "strength-pareto-evolutionary-algorithm-zitzler-thiele-1999", // Use this stable variant key for lookup.
            "Strength Pareto Evolutionary Algorithm", // Display this name when browsing catalog entries.
            "SpeaOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(N^2M) dominance/strength work plus objective evaluations per generation", // Store the stated runtime cost and its scope as catalog metadata.
            "O((N+A)(D+M))", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous native multiobjective Pareto optimization", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/Multiobjective/Spea/SpeaOptimizer.cs", // Locate the implementation relative to the repository root.
            "Zitzler & Thiele (1999), Multiobjective Evolutionary Algorithms: A Comparative Case Study and the Strength Pareto Approach, IEEE Transactions on Evolutionary Computation 3(4), 257-271", // Carry the selected scientific citation with this entry.
            "10.1109/4235.797969", // Store the recorded DOI alongside the textual citation.
            "Original SPEA with an external nondominated set, strength fitness assignment and archive clustering/truncation."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "spea2-zitzler-laumanns-thiele-2001", // Use this stable variant key for lookup.
            "SPEA2", // Display this name when browsing catalog entries.
            "Spea2Optimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(N^2M+N^2 log N) strength and density work per generation", // Store the stated runtime cost and its scope as catalog metadata.
            "O((N+A)(D+M)+N^2)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous native multiobjective Pareto optimization", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/Multiobjective/Spea2/Spea2Optimizer.cs", // Locate the implementation relative to the repository root.
            "Zitzler, Laumanns & Thiele (2001), SPEA2: Improving the Strength Pareto Evolutionary Algorithm, TIK Report 103, ETH Zurich", // Carry the selected scientific citation with this entry.
            "10.3929/ethz-a-004284029", // Store the recorded DOI alongside the textual citation.
            "SPEA2 with fine-grained raw strength fitness, kth-neighbor density estimation and nearest-neighbor archive truncation."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "nondominated-sorting-genetic-algorithm-srinivas-deb-1994", // Use this stable variant key for lookup.
            "Nondominated Sorting Genetic Algorithm", // Display this name when browsing catalog entries.
            "NsgaOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(MN^2) nondominated sorting plus sharing and objective evaluations per generation", // Store the stated runtime cost and its scope as catalog metadata.
            "O(N(D+M))", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous native multiobjective Pareto optimization", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/Multiobjective/Nsga/NsgaOptimizer.cs", // Locate the implementation relative to the repository root.
            "Srinivas & Deb (1994), Multiobjective Optimization Using Nondominated Sorting in Genetic Algorithms, Evolutionary Computation 2(3), 221-248", // Carry the selected scientific citation with this entry.
            "10.1162/evco.1994.2.3.221", // Store the recorded DOI alongside the textual citation.
            "Original non-elitist NSGA using nondominated ranks and objective-space fitness sharing within fronts."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "grid-based-evolutionary-algorithm-yang-li-liu-zheng-2013", // Use this stable variant key for lookup.
            "Grid-Based Evolutionary Algorithm", // Display this name when browsing catalog entries.
            "GreaOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(MN^2) Pareto sorting plus O(MN) grid assignment per generation", // Store the stated runtime cost and its scope as catalog metadata.
            "O(N(D+M))", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous native multiobjective Pareto optimization", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/Multiobjective/Grea/GreaOptimizer.cs", // Locate the implementation relative to the repository root.
            "Yang, Li, Liu & Zheng (2013), A Grid-Based Evolutionary Algorithm for Many-Objective Optimization, IEEE Transactions on Evolutionary Computation 17(5), 721-736", // Carry the selected scientific citation with this entry.
            "10.1109/TEVC.2012.2227145", // Store the recorded DOI alongside the textual citation.
            "GrEA uses normalized objective-space grids to couple convergence pressure with grid density and distribution."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "multiobjective-cma-es-igel-hansen-roth-2007", // Use this stable variant key for lookup.
            "Multi-objective CMA-ES", // Display this name when browsing catalog entries.
            "MoCmaEsOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(ND^3+MN^2) covariance factorization and multiobjective selection per generation", // Store the stated runtime cost and its scope as catalog metadata.
            "O(ND^2+N(D+M))", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous native multiobjective Pareto optimization", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/Multiobjective/MoCmaEs/MoCmaEsOptimizer.cs", // Locate the implementation relative to the repository root.
            "Igel, Hansen & Roth (2007), Covariance Matrix Adaptation for Multi-objective Optimization, Evolutionary Computation 15(1), 1-28", // Carry the selected scientific citation with this entry.
            "10.1162/evco.2007.15.1.1", // Store the recorded DOI alongside the textual citation.
            "MO-CMA-ES maintains individual covariance/step-size strategy states and applies nondominated multiobjective selection."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "moead-de-li-zhang-2009", // Use this stable variant key for lookup.
            "MOEA/D-DE", // Display this name when browsing catalog entries.
            "MoeadDeOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(NTM+NTD) neighborhood scalarization and DE variation per generation", // Store the stated runtime cost and its scope as catalog metadata.
            "O(N(D+M+T))", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous native multiobjective Pareto optimization", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/Multiobjective/MoeadDe/MoeadDeOptimizer.cs", // Locate the implementation relative to the repository root.
            "Li & Zhang (2009), Multiobjective Optimization Problems With Complicated Pareto Sets, MOEA/D and NSGA-II, IEEE Transactions on Evolutionary Computation 13(2), 284-302", // Carry the selected scientific citation with this entry.
            "10.1109/TEVC.2008.925798", // Store the recorded DOI alongside the textual citation.
            "MOEA/D-DE combines Tchebycheff decomposition, neighborhood mating/update and differential-evolution reproduction."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "hype-bader-zitzler-2011", // Use this stable variant key for lookup.
            "HypE", // Display this name when browsing catalog entries.
            "HypeOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(SNM+MN^2) hypervolume sampling and nondominated sorting per generation", // Store the stated runtime cost and its scope as catalog metadata.
            "O(N(D+M)+S)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous native multiobjective Pareto optimization", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/Multiobjective/Hype/HypeOptimizer.cs", // Locate the implementation relative to the repository root.
            "Bader & Zitzler (2011), HypE: An Algorithm for Fast Hypervolume-Based Many-Objective Optimization, Evolutionary Computation 19(1), 45-76", // Carry the selected scientific citation with this entry.
            "10.1162/EVCO_A_00009", // Store the recorded DOI alongside the textual citation.
            "HypE drives mating and environmental selection with Monte-Carlo estimates of hypervolume contribution."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "two-arch2-wang-jiao-yao-2015", // Use this stable variant key for lookup.
            "Two_Arch2", // Display this name when browsing catalog entries.
            "TwoArch2Optimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(MN^2+ANM) dominance and two-archive update work per generation", // Store the stated runtime cost and its scope as catalog metadata.
            "O((N+A_c+A_d)(D+M))", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous native multiobjective Pareto optimization", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/Multiobjective/TwoArch2/TwoArch2Optimizer.cs", // Locate the implementation relative to the repository root.
            "Wang, Jiao & Yao (2015), Two_Arch2: An Improved Two-Archive Algorithm for Many-Objective Optimization, IEEE Transactions on Evolutionary Computation 19(4), 524-541", // Carry the selected scientific citation with this entry.
            "10.1109/TEVC.2014.2350987", // Store the recorded DOI alongside the textual citation.
            "Two_Arch2 separates convergence and diversity responsibilities into two cooperating archives with distinct selection principles."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "moeadd-li-deb-zhang-kwong-2015", // Use this stable variant key for lookup.
            "MOEA/DD", // Display this name when browsing catalog entries.
            "MoeaddOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(MN^2+NRM) dominance sorting and reference-region decomposition per generation", // Store the stated runtime cost and its scope as catalog metadata.
            "O(N(D+M)+RM)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous native multiobjective Pareto optimization", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/Multiobjective/Moeadd/MoeaddOptimizer.cs", // Locate the implementation relative to the repository root.
            "Li, Deb, Zhang & Kwong (2015), An Evolutionary Many-Objective Optimization Algorithm Based on Dominance and Decomposition, IEEE Transactions on Evolutionary Computation 19(5), 694-716", // Carry the selected scientific citation with this entry.
            "10.1109/TEVC.2014.2373386", // Store the recorded DOI alongside the textual citation.
            "MOEA/DD unifies Pareto dominance and decomposition through reference subregions and decomposition values."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "theta-dea-yuan-xu-wang-yao-2016", // Use this stable variant key for lookup.
            "Theta-Dominance Evolutionary Algorithm", // Display this name when browsing catalog entries.
            "ThetaDeaOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(NRM+MN^2) reference clustering and selection per generation", // Store the stated runtime cost and its scope as catalog metadata.
            "O(N(D+M)+RM)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous native multiobjective Pareto optimization", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/Multiobjective/ThetaDea/ThetaDeaOptimizer.cs", // Locate the implementation relative to the repository root.
            "Yuan, Xu, Wang & Yao (2016), A New Dominance Relation-Based Evolutionary Algorithm for Many-Objective Optimization, IEEE Transactions on Evolutionary Computation 20(1), 16-37", // Carry the selected scientific citation with this entry.
            "10.1109/TEVC.2015.2420112", // Store the recorded DOI alongside the textual citation.
            "Theta-DEA clusters normalized objective vectors by reference directions and ranks solutions with theta-dominance/PBI pressure."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "knea-zhang-tian-jin-2015", // Use this stable variant key for lookup.
            "Knee Point Driven Evolutionary Algorithm", // Display this name when browsing catalog entries.
            "KneaOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(MN^2+N^2M) nondominated sorting and knee-neighborhood analysis per generation", // Store the stated runtime cost and its scope as catalog metadata.
            "O(N(D+M)+N^2)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous native multiobjective Pareto optimization", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/Multiobjective/Knea/KneaOptimizer.cs", // Locate the implementation relative to the repository root.
            "Zhang, Tian & Jin (2015), A Knee Point Driven Evolutionary Algorithm for Many-Objective Optimization, IEEE Transactions on Evolutionary Computation 19(6), 761-776", // Carry the selected scientific citation with this entry.
            "10.1109/TEVC.2014.2378512", // Store the recorded DOI alongside the textual citation.
            "KnEA detects locally preferred knee candidates and combines knee pressure with nondominated environmental selection."), // Describe the implementation characteristics associated with this entry.
        new( // Start the catalog registration for this algorithm variant.
            "vaea-xiang-zhou-li-chen-2017", // Use this stable variant key for lookup.
            "Vector Angle-Based Evolutionary Algorithm", // Display this name when browsing catalog entries.
            "VaeaOptimizer", // Identify the implementation type recorded for this entry.
            "evolutionary-methods", // Use this category key for filtering and grouping.
            "Evolutionary methods", // Display the scientific family label separately from its key.
            "O(MN^2) nondominated sorting and vector-angle selection per generation", // Store the stated runtime cost and its scope as catalog metadata.
            "O(N(D+M)+N^2)", // Store the stated storage requirement as catalog metadata.
            "Bounded continuous native multiobjective Pareto optimization", // Record the problem conditions and representations covered by this entry.
            false, // Mark this entry as constructible without domain-specific composition.
            "src/MetaheuristicsPlatform/Algorithms/Multiobjective/Vaea/VaeaOptimizer.cs", // Locate the implementation relative to the repository root.
            "Xiang, Zhou, Li & Chen (2017), A Vector Angle-Based Evolutionary Algorithm for Unconstrained Many-Objective Optimization, IEEE Transactions on Evolutionary Computation 21(1), 131-152", // Carry the selected scientific citation with this entry.
            "10.1109/TEVC.2016.2587808", // Store the recorded DOI alongside the textual citation.
            "VaEA uses normalized objective-vector angles for diversity and convergence-aware elimination without predefined reference vectors."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "deb-feasibility-rules-ga-2000", // Use this stable variant key for lookup.
    "Deb Feasibility Rules Genetic Algorithm", // Display this name when browsing catalog entries.
    "DebConstraintGaOptimizer", // Identify the implementation type recorded for this entry.
    "evolutionary-methods", // Use this category key for filtering and grouping.
    "Evolutionary methods", // Display the scientific family label separately from its key.
    "Population-based constrained search plus objective/constraint evaluations", // Store the stated runtime cost and its scope as catalog metadata.
    "O(N(D+C))", // Store the stated storage requirement as catalog metadata.
    "Bounded continuous constrained optimization", // Record the problem conditions and representations covered by this entry.
    false, // Mark this entry as constructible without domain-specific composition.
    "src/MetaheuristicsPlatform/Algorithms/Constraints/DebConstraintGa/DebConstraintGaOptimizer.cs", // Locate the implementation relative to the repository root.
    "Deb (2000), An efficient constraint handling method for genetic algorithms", // Carry the selected scientific citation with this entry.
    "10.1016/S0045-7825(99)00389-8", // Store the recorded DOI alongside the textual citation.
    "Feasibility-first Deb rules compare feasible candidates by objective, prefer feasible over infeasible, and compare infeasible candidates by aggregate constraint violation."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "stochastic-ranking-es-runarsson-yao-2000", // Use this stable variant key for lookup.
    "Stochastic Ranking Evolution Strategy", // Display this name when browsing catalog entries.
    "StochasticRankingEsOptimizer", // Identify the implementation type recorded for this entry.
    "evolutionary-methods", // Use this category key for filtering and grouping.
    "Evolutionary methods", // Display the scientific family label separately from its key.
    "Population-based constrained search plus objective/constraint evaluations", // Store the stated runtime cost and its scope as catalog metadata.
    "O(N(D+C))", // Store the stated storage requirement as catalog metadata.
    "Bounded continuous constrained optimization", // Record the problem conditions and representations covered by this entry.
    false, // Mark this entry as constructible without domain-specific composition.
    "src/MetaheuristicsPlatform/Algorithms/Constraints/StochasticRankingEs/StochasticRankingEsOptimizer.cs", // Locate the implementation relative to the repository root.
    "Runarsson & Yao (2000), Stochastic ranking for constrained evolutionary optimization", // Carry the selected scientific citation with this entry.
    "10.1109/4235.873238", // Store the recorded DOI alongside the textual citation.
    "Stochastic ranking repeatedly orders an evolution-strategy population using objective comparison with probability P_f and violation comparison otherwise, avoiding a fixed penalty coefficient."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "dominance-based-tournament-ga-coello-mezura-2002", // Use this stable variant key for lookup.
    "Dominance-Based Tournament Genetic Algorithm", // Display this name when browsing catalog entries.
    "DominanceTournamentGaOptimizer", // Identify the implementation type recorded for this entry.
    "evolutionary-methods", // Use this category key for filtering and grouping.
    "Evolutionary methods", // Display the scientific family label separately from its key.
    "Population-based constrained search plus objective/constraint evaluations", // Store the stated runtime cost and its scope as catalog metadata.
    "O(N(D+C))", // Store the stated storage requirement as catalog metadata.
    "Bounded continuous constrained optimization", // Record the problem conditions and representations covered by this entry.
    false, // Mark this entry as constructible without domain-specific composition.
    "src/MetaheuristicsPlatform/Algorithms/Constraints/DominanceTournamentGa/DominanceTournamentGaOptimizer.cs", // Locate the implementation relative to the repository root.
    "Coello Coello & Mezura-Montes (2002), Constraint-handling in genetic algorithms through the use of dominance-based tournament selection", // Carry the selected scientific citation with this entry.
    "10.1016/S1474-0346(02)00011-3", // Store the recorded DOI alongside the textual citation.
    "Penalty-free tournament selection compares objective quality and aggregate constraint violation through a dominance relation, preserving nondominated tradeoffs among infeasible candidates."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "nonstationary-penalty-ga-joines-houck-1994", // Use this stable variant key for lookup.
    "Joines-Houck Nonstationary Penalty Genetic Algorithm", // Display this name when browsing catalog entries.
    "JoinesHouckPenaltyGaOptimizer", // Identify the implementation type recorded for this entry.
    "evolutionary-methods", // Use this category key for filtering and grouping.
    "Evolutionary methods", // Display the scientific family label separately from its key.
    "Population-based constrained search plus objective/constraint evaluations", // Store the stated runtime cost and its scope as catalog metadata.
    "O(N(D+C))", // Store the stated storage requirement as catalog metadata.
    "Bounded continuous constrained optimization", // Record the problem conditions and representations covered by this entry.
    false, // Mark this entry as constructible without domain-specific composition.
    "src/MetaheuristicsPlatform/Algorithms/Constraints/JoinesHouckPenaltyGa/JoinesHouckPenaltyGaOptimizer.cs", // Locate the implementation relative to the repository root.
    "Joines & Houck (1994), On the use of non-stationary penalty functions to solve nonlinear constrained optimization problems with GA's", // Carry the selected scientific citation with this entry.
    "10.1109/ICEC.1994.349995", // Store the recorded DOI alongside the textual citation.
    "Generation-dependent nonstationary penalty pressure follows the Joines-Houck mechanism with explicit C, alpha and beta controls."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "homaifar-penalty-ga-1994", // Use this stable variant key for lookup.
    "Homaifar-Qi-Lai Penalty Genetic Algorithm", // Display this name when browsing catalog entries.
    "HomaifarPenaltyGaOptimizer", // Identify the implementation type recorded for this entry.
    "evolutionary-methods", // Use this category key for filtering and grouping.
    "Evolutionary methods", // Display the scientific family label separately from its key.
    "Population-based constrained search plus objective/constraint evaluations", // Store the stated runtime cost and its scope as catalog metadata.
    "O(N(D+C))", // Store the stated storage requirement as catalog metadata.
    "Bounded continuous constrained optimization", // Record the problem conditions and representations covered by this entry.
    false, // Mark this entry as constructible without domain-specific composition.
    "src/MetaheuristicsPlatform/Algorithms/Constraints/HomaifarPenaltyGa/HomaifarPenaltyGaOptimizer.cs", // Locate the implementation relative to the repository root.
    "Homaifar, Qi & Lai (1994), Constrained optimization via genetic algorithms", // Carry the selected scientific citation with this entry.
    "10.1177/003754979406200405", // Store the recorded DOI alongside the textual citation.
    "Static multilevel penalty uses user-defined violation levels and a distinct penalty coefficient for each constraint/level pair; the active violation penalty is quadratic."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "adaptive-penalty-ga-lemonge-barbosa-2004", // Use this stable variant key for lookup.
    "Lemonge-Barbosa Adaptive Penalty Genetic Algorithm", // Display this name when browsing catalog entries.
    "AdaptivePenaltyGaOptimizer", // Identify the implementation type recorded for this entry.
    "evolutionary-methods", // Use this category key for filtering and grouping.
    "Evolutionary methods", // Display the scientific family label separately from its key.
    "Population-based constrained search plus objective/constraint evaluations", // Store the stated runtime cost and its scope as catalog metadata.
    "O(N(D+C))", // Store the stated storage requirement as catalog metadata.
    "Bounded continuous constrained optimization", // Record the problem conditions and representations covered by this entry.
    false, // Mark this entry as constructible without domain-specific composition.
    "src/MetaheuristicsPlatform/Algorithms/Constraints/AdaptivePenaltyGa/AdaptivePenaltyGaOptimizer.cs", // Locate the implementation relative to the repository root.
    "Lemonge & Barbosa (2004), An adaptive penalty scheme for genetic algorithms in structural optimization", // Carry the selected scientific citation with this entry.
    "10.1002/nme.899", // Store the recorded DOI alongside the textual citation.
    "Parameter-less constraint-specific penalty coefficients are recomputed from population-average objective and violation information."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "adaptive-penalty-formulation-ga-tessema-yen-2009", // Use this stable variant key for lookup.
    "Tessema-Yen Adaptive Penalty Genetic Algorithm", // Display this name when browsing catalog entries.
    "TessemaYenPenaltyGaOptimizer", // Identify the implementation type recorded for this entry.
    "evolutionary-methods", // Use this category key for filtering and grouping.
    "Evolutionary methods", // Display the scientific family label separately from its key.
    "Population-based constrained search plus objective/constraint evaluations", // Store the stated runtime cost and its scope as catalog metadata.
    "O(N(D+C))", // Store the stated storage requirement as catalog metadata.
    "Bounded continuous constrained optimization", // Record the problem conditions and representations covered by this entry.
    false, // Mark this entry as constructible without domain-specific composition.
    "src/MetaheuristicsPlatform/Algorithms/Constraints/TessemaYenPenaltyGa/TessemaYenPenaltyGaOptimizer.cs", // Locate the implementation relative to the repository root.
    "Tessema & Yen (2009), An Adaptive Penalty Formulation for Constrained Evolutionary Optimization", // Carry the selected scientific citation with this entry.
    "10.1109/TSMCA.2009.2013333", // Store the recorded DOI alongside the textual citation.
    "Normalized objective and violation distance is combined with a feasible-ratio-driven adaptive penalty, retaining useful infeasible candidates without a user-tuned penalty coefficient."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "epsilon-constrained-de-takahama-sakai-iwane-2006", // Use this stable variant key for lookup.
    "Epsilon-Constrained Differential Evolution", // Display this name when browsing catalog entries.
    "EpsilonConstrainedDeOptimizer", // Identify the implementation type recorded for this entry.
    "evolutionary-methods", // Use this category key for filtering and grouping.
    "Evolutionary methods", // Display the scientific family label separately from its key.
    "Population-based constrained search plus objective/constraint evaluations", // Store the stated runtime cost and its scope as catalog metadata.
    "O(N(D+C))", // Store the stated storage requirement as catalog metadata.
    "Bounded continuous constrained optimization", // Record the problem conditions and representations covered by this entry.
    false, // Mark this entry as constructible without domain-specific composition.
    "src/MetaheuristicsPlatform/Algorithms/Constraints/EpsilonConstrainedDe/EpsilonConstrainedDeOptimizer.cs", // Locate the implementation relative to the repository root.
    "Takahama, Sakai & Iwane (2006), Solving Nonlinear Constrained Optimization Problems by the epsilon Constrained Differential Evolution", // Carry the selected scientific citation with this entry.
    "10.1109/ICSMC.2006.385209", // Store the recorded DOI alongside the textual citation.
    "DE/rand/1/bin uses an epsilon-level ordering whose admissible violation threshold decreases to zero over a controlled number of generations."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "genocop-iii-michalewicz-nazhiyath-1995", // Use this stable variant key for lookup.
    "GENOCOP III", // Display this name when browsing catalog entries.
    "GenocopIIIOptimizer", // Identify the implementation type recorded for this entry.
    "evolutionary-methods", // Use this category key for filtering and grouping.
    "Evolutionary methods", // Display the scientific family label separately from its key.
    "Population-based constrained search plus objective/constraint evaluations", // Store the stated runtime cost and its scope as catalog metadata.
    "O(N(D+C))", // Store the stated storage requirement as catalog metadata.
    "Bounded continuous constrained optimization", // Record the problem conditions and representations covered by this entry.
    false, // Mark this entry as constructible without domain-specific composition.
    "src/MetaheuristicsPlatform/Algorithms/Constraints/GenocopIII/GenocopIIIOptimizer.cs", // Locate the implementation relative to the repository root.
    "Michalewicz & Nazhiyath (1995), GENOCOP III: A co-evolutionary algorithm for numerical optimization problems with nonlinear constraints", // Carry the selected scientific citation with this entry.
    "10.1109/ICEC.1995.487460", // Store the recorded DOI alongside the textual citation.
    "Search and feasible reference populations co-evolve; infeasible search points are repaired toward feasible reference points by segment bisection before evaluation."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "homomorphous-mapping-ea-koziel-michalewicz-1999", // Use this stable variant key for lookup.
    "Homomorphous-Mapping Evolutionary Algorithm", // Display this name when browsing catalog entries.
    "HomomorphousMappingEaOptimizer", // Identify the implementation type recorded for this entry.
    "evolutionary-methods", // Use this category key for filtering and grouping.
    "Evolutionary methods", // Display the scientific family label separately from its key.
    "Population-based constrained search plus objective/constraint evaluations", // Store the stated runtime cost and its scope as catalog metadata.
    "O(N(D+C))", // Store the stated storage requirement as catalog metadata.
    "Bounded continuous constrained optimization", // Record the problem conditions and representations covered by this entry.
    false, // Mark this entry as constructible without domain-specific composition.
    "src/MetaheuristicsPlatform/Algorithms/Constraints/HomomorphousMappingEa/HomomorphousMappingEaOptimizer.cs", // Locate the implementation relative to the repository root.
    "Koziel & Michalewicz (1999), Evolutionary algorithms, homomorphous mappings, and constrained parameter optimization", // Carry the selected scientific citation with this entry.
    "10.1162/evco.1999.7.1.19", // Store the recorded DOI alongside the textual citation.
    "A feasible reference point anchors a decoder that maps search points into the feasible region by radial segment projection and bisection."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "ensemble-constraint-handling-mallipeddi-suganthan-2010", // Use this stable variant key for lookup.
    "Ensemble of Constraint Handling Techniques", // Display this name when browsing catalog entries.
    "EnsembleConstraintHandlingOptimizer", // Identify the implementation type recorded for this entry.
    "evolutionary-methods", // Use this category key for filtering and grouping.
    "Evolutionary methods", // Display the scientific family label separately from its key.
    "Population-based constrained search plus objective/constraint evaluations", // Store the stated runtime cost and its scope as catalog metadata.
    "O(N(D+C))", // Store the stated storage requirement as catalog metadata.
    "Bounded continuous constrained optimization", // Record the problem conditions and representations covered by this entry.
    false, // Mark this entry as constructible without domain-specific composition.
    "src/MetaheuristicsPlatform/Algorithms/Constraints/EnsembleConstraintHandling/EnsembleConstraintHandlingOptimizer.cs", // Locate the implementation relative to the repository root.
    "Mallipeddi & Suganthan (2010), Ensemble of constraint handling techniques", // Carry the selected scientific citation with this entry.
    "10.1109/TEVC.2009.2033582", // Store the recorded DOI alongside the textual citation.
    "Multiple subpopulations apply distinct constraint-handling techniques and periodically exchange elites, preserving the ensemble principle."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "infeasibility-driven-ea-ray-singh-isaacs-smith-2009", // Use this stable variant key for lookup.
    "Infeasibility Driven Evolutionary Algorithm", // Display this name when browsing catalog entries.
    "InfeasibilityDrivenEaOptimizer", // Identify the implementation type recorded for this entry.
    "evolutionary-methods", // Use this category key for filtering and grouping.
    "Evolutionary methods", // Display the scientific family label separately from its key.
    "Population-based constrained search plus objective/constraint evaluations", // Store the stated runtime cost and its scope as catalog metadata.
    "O(N(D+C))", // Store the stated storage requirement as catalog metadata.
    "Bounded continuous constrained optimization", // Record the problem conditions and representations covered by this entry.
    false, // Mark this entry as constructible without domain-specific composition.
    "src/MetaheuristicsPlatform/Algorithms/Constraints/InfeasibilityDrivenEa/InfeasibilityDrivenEaOptimizer.cs", // Locate the implementation relative to the repository root.
    "Ray, Singh, Isaacs & Smith (2009), Infeasibility Driven Evolutionary Algorithm for Constrained Optimization", // Carry the selected scientific citation with this entry.
    "10.1007/978-3-642-00619-7_7", // Store the recorded DOI alongside the textual citation.
    "Environmental selection deliberately retains a controlled infeasible fraction so search pressure can follow active constraint boundaries."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "clearing-ga-petrowski-1996", // Use this stable variant key for lookup.
    "Clearing Genetic Algorithm", // Display this name when browsing catalog entries.
    "ClearingGaOptimizer", // Identify the implementation type recorded for this entry.
    "evolutionary-methods", // Use this category key for filtering and grouping.
    "Evolutionary methods", // Display the scientific family label separately from its key.
    "Population-based multimodal search with decision-space niching", // Store the stated runtime cost and its scope as catalog metadata.
    "O(ND) to O(N^2D) plus objective evaluations depending on niching mechanism", // Store the stated storage requirement as catalog metadata.
    "Bounded continuous multimodal optimization", // Record the problem conditions and representations covered by this entry.
    false, // Mark this entry as constructible without domain-specific composition.
    "src/MetaheuristicsPlatform/Algorithms/Multimodal/ClearingGa/ClearingGaOptimizer.cs", // Locate the implementation relative to the repository root.
    "Petrowski (1996), A clearing procedure as a niching method for genetic algorithms", // Carry the selected scientific citation with this entry.
    "10.1109/ICEC.1996.542703", // Store the recorded DOI alongside the textual citation.
    "Clearing assigns the available niche resources only to the best individuals within each niche, with an explicit niche radius and niche capacity."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "species-conserving-ga-li-balazs-parks-clarkson-2002", // Use this stable variant key for lookup.
    "Species Conserving Genetic Algorithm", // Display this name when browsing catalog entries.
    "SpeciesConservingGaOptimizer", // Identify the implementation type recorded for this entry.
    "evolutionary-methods", // Use this category key for filtering and grouping.
    "Evolutionary methods", // Display the scientific family label separately from its key.
    "Population-based multimodal search with decision-space niching", // Store the stated runtime cost and its scope as catalog metadata.
    "O(ND) to O(N^2D) plus objective evaluations depending on niching mechanism", // Store the stated storage requirement as catalog metadata.
    "Bounded continuous multimodal optimization", // Record the problem conditions and representations covered by this entry.
    false, // Mark this entry as constructible without domain-specific composition.
    "src/MetaheuristicsPlatform/Algorithms/Multimodal/SpeciesConservingGa/SpeciesConservingGaOptimizer.cs", // Locate the implementation relative to the repository root.
    "Li, Balazs, Parks & Clarkson (2002), A species conserving genetic algorithm for multimodal function optimization", // Carry the selected scientific citation with this entry.
    "10.1162/106365602760234081", // Store the recorded DOI alongside the textual citation.
    "The population is partitioned into species around dominating species seeds; the seeds are explicitly conserved into the next generation."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "crowding-de-thomsen-2004", // Use this stable variant key for lookup.
    "Crowding Differential Evolution", // Display this name when browsing catalog entries.
    "CrowdingDeOptimizer", // Identify the implementation type recorded for this entry.
    "evolutionary-methods", // Use this category key for filtering and grouping.
    "Evolutionary methods", // Display the scientific family label separately from its key.
    "Population-based multimodal search with decision-space niching", // Store the stated runtime cost and its scope as catalog metadata.
    "O(ND) to O(N^2D) plus objective evaluations depending on niching mechanism", // Store the stated storage requirement as catalog metadata.
    "Bounded continuous multimodal optimization", // Record the problem conditions and representations covered by this entry.
    false, // Mark this entry as constructible without domain-specific composition.
    "src/MetaheuristicsPlatform/Algorithms/Multimodal/CrowdingDe/CrowdingDeOptimizer.cs", // Locate the implementation relative to the repository root.
    "Thomsen (2004), Multimodal optimization using crowding-based differential evolution", // Carry the selected scientific citation with this entry.
    "10.1109/CEC.2004.1331058", // Store the recorded DOI alongside the textual citation.
    "Differential-evolution offspring compete with the closest population member rather than only with their target, allowing several niches to be maintained."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "species-based-pso-li-2004", // Use this stable variant key for lookup.
    "Species-Based Particle Swarm Optimization", // Display this name when browsing catalog entries.
    "SpeciesBasedPsoOptimizer", // Identify the implementation type recorded for this entry.
    "swarm-intelligence", // Use this category key for filtering and grouping.
    "Swarm intelligence", // Display the scientific family label separately from its key.
    "Population-based multimodal search with decision-space niching", // Store the stated runtime cost and its scope as catalog metadata.
    "O(ND) to O(N^2D) plus objective evaluations depending on niching mechanism", // Store the stated storage requirement as catalog metadata.
    "Bounded continuous multimodal optimization", // Record the problem conditions and representations covered by this entry.
    false, // Mark this entry as constructible without domain-specific composition.
    "src/MetaheuristicsPlatform/Algorithms/Multimodal/SpeciesBasedPso/SpeciesBasedPsoOptimizer.cs", // Locate the implementation relative to the repository root.
    "Li (2004), Adaptively choosing neighbourhood bests using species in a particle swarm optimizer for multimodal function optimization", // Carry the selected scientific citation with this entry.
    "10.1007/978-3-540-24854-5_10", // Store the recorded DOI alongside the textual citation.
    "Particles are grouped into species around dominant seeds; each particle uses its species seed as its neighborhood best."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "vector-niche-pso-schoeman-engelbrecht-2004", // Use this stable variant key for lookup.
    "Vector-Niche Particle Swarm Optimization", // Display this name when browsing catalog entries.
    "VectorNichePsoOptimizer", // Identify the implementation type recorded for this entry.
    "swarm-intelligence", // Use this category key for filtering and grouping.
    "Swarm intelligence", // Display the scientific family label separately from its key.
    "Population-based multimodal search with decision-space niching", // Store the stated runtime cost and its scope as catalog metadata.
    "O(ND) to O(N^2D) plus objective evaluations depending on niching mechanism", // Store the stated storage requirement as catalog metadata.
    "Bounded continuous multimodal optimization", // Record the problem conditions and representations covered by this entry.
    false, // Mark this entry as constructible without domain-specific composition.
    "src/MetaheuristicsPlatform/Algorithms/Multimodal/VectorNichePso/VectorNichePsoOptimizer.cs", // Locate the implementation relative to the repository root.
    "Schoeman & Engelbrecht (2004), Using vector operations to identify niches for particle swarm optimization", // Carry the selected scientific citation with this entry.
    "10.1109/ICCIS.2004.1460441", // Store the recorded DOI alongside the textual citation.
    "Vector relationships between particles and candidate niche leaders are used to demarcate niches and maintain independent subswarms."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "adaptive-niching-pso-bird-li-2006", // Use this stable variant key for lookup.
    "Adaptive Niching Particle Swarm Optimization", // Display this name when browsing catalog entries.
    "AdaptiveNichingPsoOptimizer", // Identify the implementation type recorded for this entry.
    "swarm-intelligence", // Use this category key for filtering and grouping.
    "Swarm intelligence", // Display the scientific family label separately from its key.
    "Population-based multimodal search with decision-space niching", // Store the stated runtime cost and its scope as catalog metadata.
    "O(ND) to O(N^2D) plus objective evaluations depending on niching mechanism", // Store the stated storage requirement as catalog metadata.
    "Bounded continuous multimodal optimization", // Record the problem conditions and representations covered by this entry.
    false, // Mark this entry as constructible without domain-specific composition.
    "src/MetaheuristicsPlatform/Algorithms/Multimodal/AdaptiveNichingPso/AdaptiveNichingPsoOptimizer.cs", // Locate the implementation relative to the repository root.
    "Bird & Li (2006), Adaptively choosing niching parameters in a PSO", // Carry the selected scientific citation with this entry.
    "10.1145/1143997.1143999", // Store the recorded DOI alongside the textual citation.
    "Population distance statistics determine the niching radius adaptively during the run instead of requiring a fixed radius supplied by the user."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "neighborhood-mutation-de-qu-suganthan-liang-2012", // Use this stable variant key for lookup.
    "Neighborhood-Mutation Differential Evolution", // Display this name when browsing catalog entries.
    "NeighborhoodMutationDeOptimizer", // Identify the implementation type recorded for this entry.
    "evolutionary-methods", // Use this category key for filtering and grouping.
    "Evolutionary methods", // Display the scientific family label separately from its key.
    "Population-based multimodal search with decision-space niching", // Store the stated runtime cost and its scope as catalog metadata.
    "O(ND) to O(N^2D) plus objective evaluations depending on niching mechanism", // Store the stated storage requirement as catalog metadata.
    "Bounded continuous multimodal optimization", // Record the problem conditions and representations covered by this entry.
    false, // Mark this entry as constructible without domain-specific composition.
    "src/MetaheuristicsPlatform/Algorithms/Multimodal/NeighborhoodMutationDe/NeighborhoodMutationDeOptimizer.cs", // Locate the implementation relative to the repository root.
    "Qu, Suganthan & Liang (2012), Differential Evolution With Neighborhood Mutation for Multimodal Optimization", // Carry the selected scientific citation with this entry.
    "10.1109/TEVC.2011.2161873", // Store the recorded DOI alongside the textual citation.
    "DE mutation is restricted to Euclidean neighborhoods, preserving distinct attraction basins while evolving each niche toward its own optimum."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "distance-based-lips-qu-suganthan-das-2013", // Use this stable variant key for lookup.
    "Distance-Based Locally Informed Particle Swarm", // Display this name when browsing catalog entries.
    "LocallyInformedPsoOptimizer", // Identify the implementation type recorded for this entry.
    "swarm-intelligence", // Use this category key for filtering and grouping.
    "Swarm intelligence", // Display the scientific family label separately from its key.
    "Population-based multimodal search with decision-space niching", // Store the stated runtime cost and its scope as catalog metadata.
    "O(ND) to O(N^2D) plus objective evaluations depending on niching mechanism", // Store the stated storage requirement as catalog metadata.
    "Bounded continuous multimodal optimization", // Record the problem conditions and representations covered by this entry.
    false, // Mark this entry as constructible without domain-specific composition.
    "src/MetaheuristicsPlatform/Algorithms/Multimodal/LocallyInformedPso/LocallyInformedPsoOptimizer.cs", // Locate the implementation relative to the repository root.
    "Qu, Suganthan & Das (2013), A Distance-Based Locally Informed Particle Swarm Model for Multimodal Optimization", // Carry the selected scientific citation with this entry.
    "10.1109/TEVC.2012.2203138", // Store the recorded DOI alongside the textual citation.
    "Each particle is informed by distance-selected neighboring personal bests rather than one global leader, enabling several optima to coexist."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "biobjective-multimodal-ea-deb-saha-2012", // Use this stable variant key for lookup.
    "Bi-Objective Evolutionary Multimodal Optimizer", // Display this name when browsing catalog entries.
    "BiobjectiveMultimodalEaOptimizer", // Identify the implementation type recorded for this entry.
    "evolutionary-methods", // Use this category key for filtering and grouping.
    "Evolutionary methods", // Display the scientific family label separately from its key.
    "Population-based multimodal search with decision-space niching", // Store the stated runtime cost and its scope as catalog metadata.
    "O(ND) to O(N^2D) plus objective evaluations depending on niching mechanism", // Store the stated storage requirement as catalog metadata.
    "Bounded continuous multimodal optimization", // Record the problem conditions and representations covered by this entry.
    false, // Mark this entry as constructible without domain-specific composition.
    "src/MetaheuristicsPlatform/Algorithms/Multimodal/BiobjectiveMultimodalEa/BiobjectiveMultimodalEaOptimizer.cs", // Locate the implementation relative to the repository root.
    "Deb & Saha (2012), Multimodal optimization using a bi-objective evolutionary algorithm", // Carry the selected scientific citation with this entry.
    "10.1162/EVCO_a_00042", // Store the recorded DOI alongside the textual citation.
    "The single-objective multimodal task is transformed into a bi-objective selection problem so that separated optimal solutions can coexist on a weak Pareto set."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "dynamic-niche-sharing-ga-miller-shaw-1996", // Use this stable variant key for lookup.
    "Dynamic Niche Sharing Genetic Algorithm", // Display this name when browsing catalog entries.
    "DynamicNicheSharingGaOptimizer", // Identify the implementation type recorded for this entry.
    "evolutionary-methods", // Use this category key for filtering and grouping.
    "Evolutionary methods", // Display the scientific family label separately from its key.
    "Population-based multimodal search with decision-space niching", // Store the stated runtime cost and its scope as catalog metadata.
    "O(ND) to O(N^2D) plus objective evaluations depending on niching mechanism", // Store the stated storage requirement as catalog metadata.
    "Bounded continuous multimodal optimization", // Record the problem conditions and representations covered by this entry.
    false, // Mark this entry as constructible without domain-specific composition.
    "src/MetaheuristicsPlatform/Algorithms/Multimodal/DynamicNicheSharingGa/DynamicNicheSharingGaOptimizer.cs", // Locate the implementation relative to the repository root.
    "Miller & Shaw (1996), Genetic algorithms with dynamic niche sharing for multimodal function optimization", // Carry the selected scientific citation with this entry.
    "10.1109/ICEC.1996.542701", // Store the recorded DOI alongside the textual citation.
    "The sharing radius is updated from the current population structure and shared fitness penalizes densely occupied niches."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "fuzzy-clustering-niching-ga-imrani-bouroumi-zine-limouri-2000", // Use this stable variant key for lookup.
    "Fuzzy-Clustering Niching Genetic Algorithm", // Display this name when browsing catalog entries.
    "FuzzyClusteringNichingGaOptimizer", // Identify the implementation type recorded for this entry.
    "evolutionary-methods", // Use this category key for filtering and grouping.
    "Evolutionary methods", // Display the scientific family label separately from its key.
    "Population-based multimodal search with decision-space niching", // Store the stated runtime cost and its scope as catalog metadata.
    "O(ND) to O(N^2D) plus objective evaluations depending on niching mechanism", // Store the stated storage requirement as catalog metadata.
    "Bounded continuous multimodal optimization", // Record the problem conditions and representations covered by this entry.
    false, // Mark this entry as constructible without domain-specific composition.
    "src/MetaheuristicsPlatform/Algorithms/Multimodal/FuzzyClusteringNichingGa/FuzzyClusteringNichingGaOptimizer.cs", // Locate the implementation relative to the repository root.
    "Imrani, Bouroumi, Zine & Limouri (2000), A fuzzy clustering-based niching approach to multimodal function optimization", // Carry the selected scientific citation with this entry.
    "10.1016/S1389-0417(99)00013-3", // Store the recorded DOI alongside the textual citation.
    "Fuzzy clustering identifies and maintains niches without a fixed sharing radius; reproduction is organized within the inferred clusters."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "adaptive-rts-ga-roy-parmee-2006", // Use this stable variant key for lookup.
    "Adaptive Restricted Tournament Selection Genetic Algorithm", // Display this name when browsing catalog entries.
    "AdaptiveRestrictedTournamentGaOptimizer", // Identify the implementation type recorded for this entry.
    "evolutionary-methods", // Use this category key for filtering and grouping.
    "Evolutionary methods", // Display the scientific family label separately from its key.
    "Population-based multimodal search with decision-space niching", // Store the stated runtime cost and its scope as catalog metadata.
    "O(ND) to O(N^2D) plus objective evaluations depending on niching mechanism", // Store the stated storage requirement as catalog metadata.
    "Bounded continuous multimodal optimization", // Record the problem conditions and representations covered by this entry.
    false, // Mark this entry as constructible without domain-specific composition.
    "src/MetaheuristicsPlatform/Algorithms/Multimodal/AdaptiveRestrictedTournamentGa/AdaptiveRestrictedTournamentGaOptimizer.cs", // Locate the implementation relative to the repository root.
    "Roy & Parmee (2006), Adaptive Restricted Tournament Selection for the identification of multiple sub-optima in a multi-modal function", // Carry the selected scientific citation with this entry.
    "10.1007/BFb0032787", // Store the recorded DOI alongside the textual citation.
    "Shared near-neighbor clustering adapts the restricted tournament competition neighborhood, avoiding a fixed modality-dependent niche radius."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "tabu-search-hyperheuristic-burke-kendall-soubeiga-2003", // Use this stable variant key for lookup.
    "Tabu-Search Hyper-Heuristic", // Display this name when browsing catalog entries.
    "TabuSearchHyperHeuristicOptimizer", // Identify the implementation type recorded for this entry.
    "hyper-heuristics", // Use this category key for filtering and grouping.
    "Hyper-heuristics and algorithm selection", // Display the scientific family label separately from its key.
    "One or more low-level heuristic applications/evaluations per high-level iteration plus selector overhead", // Store the stated runtime cost and its scope as catalog metadata.
    "O(H + M) high-level policy state plus domain solution state", // Store the stated storage requirement as catalog metadata.
    "Reusable cross-domain heuristic selection and adaptive operator control", // Record the problem conditions and representations covered by this entry.
    true, // Require domain-specific components when composing this method.
    "src/MetaheuristicsPlatform/Algorithms/HyperHeuristics/TabuSearchHyperHeuristic/TabuSearchHyperHeuristicOptimizer.cs", // Locate the implementation relative to the repository root.
    "Burke, Kendall & Soubeiga (2003), A Tabu-Search Hyperheuristic for Timetabling and Rostering", // Carry the selected scientific citation with this entry.
    "10.1023/B:HEUR.0000012446.94732.B6", // Store the recorded DOI alongside the textual citation.
    "Heuristic-level reinforcement scores compete under a tabu list; non-improving low-level heuristics become temporarily unavailable."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "case-based-heuristic-selection-burke-petrovic-qu-2006", // Use this stable variant key for lookup.
    "Case-Based Heuristic Selection", // Display this name when browsing catalog entries.
    "CaseBasedHyperHeuristicOptimizer", // Identify the implementation type recorded for this entry.
    "hyper-heuristics", // Use this category key for filtering and grouping.
    "Hyper-heuristics and algorithm selection", // Display the scientific family label separately from its key.
    "One or more low-level heuristic applications/evaluations per high-level iteration plus selector overhead", // Store the stated runtime cost and its scope as catalog metadata.
    "O(H + M) high-level policy state plus domain solution state", // Store the stated storage requirement as catalog metadata.
    "Reusable cross-domain heuristic selection and adaptive operator control", // Record the problem conditions and representations covered by this entry.
    true, // Require domain-specific components when composing this method.
    "src/MetaheuristicsPlatform/Algorithms/HyperHeuristics/CaseBasedHyperHeuristic/CaseBasedHyperHeuristicOptimizer.cs", // Locate the implementation relative to the repository root.
    "Burke, Petrovic & Qu (2006), Case Based Heuristic Selection for Timetabling Problems", // Carry the selected scientific citation with this entry.
    "10.1007/s10951-006-6775-y", // Store the recorded DOI alongside the textual citation.
    "A feature description of the current search state retrieves the most similar stored case and reuses its associated low-level heuristic."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "graph-based-hyperheuristic-burke-mccollum-meisels-petrovic-qu-2007", // Use this stable variant key for lookup.
    "Graph-Based Hyper-Heuristic", // Display this name when browsing catalog entries.
    "GraphBasedHyperHeuristicOptimizer", // Identify the implementation type recorded for this entry.
    "hyper-heuristics", // Use this category key for filtering and grouping.
    "Hyper-heuristics and algorithm selection", // Display the scientific family label separately from its key.
    "One or more low-level heuristic applications/evaluations per high-level iteration plus selector overhead", // Store the stated runtime cost and its scope as catalog metadata.
    "O(H + M) high-level policy state plus domain solution state", // Store the stated storage requirement as catalog metadata.
    "Reusable cross-domain heuristic selection and adaptive operator control", // Record the problem conditions and representations covered by this entry.
    true, // Require domain-specific components when composing this method.
    "src/MetaheuristicsPlatform/Algorithms/HyperHeuristics/GraphBasedHyperHeuristic/GraphBasedHyperHeuristicOptimizer.cs", // Locate the implementation relative to the repository root.
    "Burke, McCollum, Meisels, Petrovic & Qu (2007), A graph-based hyper-heuristic for educational timetabling problems", // Carry the selected scientific citation with this entry.
    "10.1016/j.ejor.2005.08.012", // Store the recorded DOI alongside the textual citation.
    "A tabu search explores permutations of domain-provided low-level heuristics; each sequence is evaluated as a high-level heuristic ordering."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "late-acceptance-hyperheuristic-ozcan-bykov-birben-burke-2009", // Use this stable variant key for lookup.
    "Late Acceptance Hyper-Heuristic", // Display this name when browsing catalog entries.
    "LateAcceptanceHyperHeuristicOptimizer", // Identify the implementation type recorded for this entry.
    "hyper-heuristics", // Use this category key for filtering and grouping.
    "Hyper-heuristics and algorithm selection", // Display the scientific family label separately from its key.
    "One or more low-level heuristic applications/evaluations per high-level iteration plus selector overhead", // Store the stated runtime cost and its scope as catalog metadata.
    "O(H + M) high-level policy state plus domain solution state", // Store the stated storage requirement as catalog metadata.
    "Reusable cross-domain heuristic selection and adaptive operator control", // Record the problem conditions and representations covered by this entry.
    true, // Require domain-specific components when composing this method.
    "src/MetaheuristicsPlatform/Algorithms/HyperHeuristics/LateAcceptanceHyperHeuristic/LateAcceptanceHyperHeuristicOptimizer.cs", // Locate the implementation relative to the repository root.
    "Ozcan, Bykov, Birben & Burke (2009), Examination Timetabling Using Late Acceptance Hyper-heuristics", // Carry the selected scientific citation with this entry.
    "10.1109/CEC.2009.4983054", // Store the recorded DOI alongside the textual citation.
    "A low-level heuristic generates a candidate and late acceptance compares it with both the current objective and a historical objective."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "dynamic-mab-aos-da-costa-fialho-schoenauer-sebag-2008", // Use this stable variant key for lookup.
    "Dynamic Multi-Armed Bandit Adaptive Operator Selection", // Display this name when browsing catalog entries.
    "DynamicMabHyperHeuristicOptimizer", // Identify the implementation type recorded for this entry.
    "hyper-heuristics", // Use this category key for filtering and grouping.
    "Hyper-heuristics and algorithm selection", // Display the scientific family label separately from its key.
    "One or more low-level heuristic applications/evaluations per high-level iteration plus selector overhead", // Store the stated runtime cost and its scope as catalog metadata.
    "O(H + M) high-level policy state plus domain solution state", // Store the stated storage requirement as catalog metadata.
    "Reusable cross-domain heuristic selection and adaptive operator control", // Record the problem conditions and representations covered by this entry.
    true, // Require domain-specific components when composing this method.
    "src/MetaheuristicsPlatform/Algorithms/HyperHeuristics/DynamicMabHyperHeuristic/DynamicMabHyperHeuristicOptimizer.cs", // Locate the implementation relative to the repository root.
    "Da Costa, Fialho, Schoenauer & Sebag (2008), Adaptive Operator Selection with Dynamic Multi-Armed Bandits", // Carry the selected scientific citation with this entry.
    "10.1145/1389095.1389272", // Store the recorded DOI alongside the textual citation.
    "Low-level heuristics are arms of a dynamic multi-armed bandit; UCB selection is coupled to a change statistic that can reset stale credit."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "extreme-value-dmab-fialho-da-costa-schoenauer-sebag-2009", // Use this stable variant key for lookup.
    "Extreme-Value Dynamic Multi-Armed Bandit AOS", // Display this name when browsing catalog entries.
    "ExtremeValueMabHyperHeuristicOptimizer", // Identify the implementation type recorded for this entry.
    "hyper-heuristics", // Use this category key for filtering and grouping.
    "Hyper-heuristics and algorithm selection", // Display the scientific family label separately from its key.
    "One or more low-level heuristic applications/evaluations per high-level iteration plus selector overhead", // Store the stated runtime cost and its scope as catalog metadata.
    "O(H + M) high-level policy state plus domain solution state", // Store the stated storage requirement as catalog metadata.
    "Reusable cross-domain heuristic selection and adaptive operator control", // Record the problem conditions and representations covered by this entry.
    true, // Require domain-specific components when composing this method.
    "src/MetaheuristicsPlatform/Algorithms/HyperHeuristics/ExtremeValueMabHyperHeuristic/ExtremeValueMabHyperHeuristicOptimizer.cs", // Locate the implementation relative to the repository root.
    "Fialho, Da Costa, Schoenauer & Sebag (2009), Dynamic Multi-Armed Bandits and Extreme Value-Based Rewards for Adaptive Operator Selection in Evolutionary Algorithms", // Carry the selected scientific citation with this entry.
    "10.1007/978-3-642-11169-3_13", // Store the recorded DOI alongside the textual citation.
    "Operator credit is the extreme recent improvement in a bounded reward window and is combined with upper-confidence exploration."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "bandit-aos-fialho-da-costa-schoenauer-sebag-2010", // Use this stable variant key for lookup.
    "Bandit-Based Adaptive Operator Selection", // Display this name when browsing catalog entries.
    "BanditAosHyperHeuristicOptimizer", // Identify the implementation type recorded for this entry.
    "hyper-heuristics", // Use this category key for filtering and grouping.
    "Hyper-heuristics and algorithm selection", // Display the scientific family label separately from its key.
    "One or more low-level heuristic applications/evaluations per high-level iteration plus selector overhead", // Store the stated runtime cost and its scope as catalog metadata.
    "O(H + M) high-level policy state plus domain solution state", // Store the stated storage requirement as catalog metadata.
    "Reusable cross-domain heuristic selection and adaptive operator control", // Record the problem conditions and representations covered by this entry.
    true, // Require domain-specific components when composing this method.
    "src/MetaheuristicsPlatform/Algorithms/HyperHeuristics/BanditAosHyperHeuristic/BanditAosHyperHeuristicOptimizer.cs", // Locate the implementation relative to the repository root.
    "Fialho, Da Costa, Schoenauer & Sebag (2010), Analyzing bandit-based adaptive operator selection mechanisms", // Carry the selected scientific citation with this entry.
    "10.1007/s10472-010-9213-y", // Store the recorded DOI alongside the textual citation.
    "Each low-level heuristic is a bandit arm whose empirical mean reward is balanced against an upper-confidence exploration bonus."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "frrmab-li-fialho-kwong-zhang-2014", // Use this stable variant key for lookup.
    "Fitness-Rate-Rank Multi-Armed Bandit", // Display this name when browsing catalog entries.
    "FrrmabHyperHeuristicOptimizer", // Identify the implementation type recorded for this entry.
    "hyper-heuristics", // Use this category key for filtering and grouping.
    "Hyper-heuristics and algorithm selection", // Display the scientific family label separately from its key.
    "One or more low-level heuristic applications/evaluations per high-level iteration plus selector overhead", // Store the stated runtime cost and its scope as catalog metadata.
    "O(H + M) high-level policy state plus domain solution state", // Store the stated storage requirement as catalog metadata.
    "Reusable cross-domain heuristic selection and adaptive operator control", // Record the problem conditions and representations covered by this entry.
    true, // Require domain-specific components when composing this method.
    "src/MetaheuristicsPlatform/Algorithms/HyperHeuristics/FrrmabHyperHeuristic/FrrmabHyperHeuristicOptimizer.cs", // Locate the implementation relative to the repository root.
    "Li, Fialho, Kwong & Zhang (2014), Adaptive Operator Selection With Bandits for a Multiobjective Evolutionary Algorithm Based on Decomposition", // Carry the selected scientific citation with this entry.
    "10.1109/TEVC.2013.2239648", // Store the recorded DOI alongside the textual citation.
    "A sliding window accumulates fitness-improvement rewards, ranks operators by recent fitness-rate credit and combines rank credit with bandit exploration."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "reinforcement-learning-great-deluge-hh-ozcan-misir-ochoa-burke-2010", // Use this stable variant key for lookup.
    "Reinforcement Learning Great-Deluge Hyper-Heuristic", // Display this name when browsing catalog entries.
    "ReinforcementLearningGreatDelugeHyperHeuristicOptimizer", // Identify the implementation type recorded for this entry.
    "hyper-heuristics", // Use this category key for filtering and grouping.
    "Hyper-heuristics and algorithm selection", // Display the scientific family label separately from its key.
    "One or more low-level heuristic applications/evaluations per high-level iteration plus selector overhead", // Store the stated runtime cost and its scope as catalog metadata.
    "O(H + M) high-level policy state plus domain solution state", // Store the stated storage requirement as catalog metadata.
    "Reusable cross-domain heuristic selection and adaptive operator control", // Record the problem conditions and representations covered by this entry.
    true, // Require domain-specific components when composing this method.
    "src/MetaheuristicsPlatform/Algorithms/HyperHeuristics/ReinforcementLearningGreatDelugeHyperHeuristic/ReinforcementLearningGreatDelugeHyperHeuristicOptimizer.cs", // Locate the implementation relative to the repository root.
    "Ozcan, Misir, Ochoa & Burke (2010), A Reinforcement Learning - Great-Deluge Hyper-Heuristic for Examination Timetabling", // Carry the selected scientific citation with this entry.
    "10.4018/jamc.2010102603", // Store the recorded DOI alongside the textual citation.
    "Reinforcement-learning utility values adapt low-level heuristic selection online, while Great Deluge supplies move acceptance through a decreasing water level."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "ils-hyperheuristic-soria-alcaraz-ochoa-sotelo-burke-2017", // Use this stable variant key for lookup.
    "ILS Hyper-Heuristic with Effective Heuristic Subset", // Display this name when browsing catalog entries.
    "IlsBanditHyperHeuristicOptimizer", // Identify the implementation type recorded for this entry.
    "hyper-heuristics", // Use this category key for filtering and grouping.
    "Hyper-heuristics and algorithm selection", // Display the scientific family label separately from its key.
    "One or more low-level heuristic applications/evaluations per high-level iteration plus selector overhead", // Store the stated runtime cost and its scope as catalog metadata.
    "O(H + M) high-level policy state plus domain solution state", // Store the stated storage requirement as catalog metadata.
    "Reusable cross-domain heuristic selection and adaptive operator control", // Record the problem conditions and representations covered by this entry.
    true, // Require domain-specific components when composing this method.
    "src/MetaheuristicsPlatform/Algorithms/HyperHeuristics/IlsBanditHyperHeuristic/IlsBanditHyperHeuristicOptimizer.cs", // Locate the implementation relative to the repository root.
    "Soria-Alcaraz, Ochoa, Sotelo-Figeroa & Burke (2017), A methodology for determining an effective subset of heuristics in selection hyper-heuristics", // Carry the selected scientific citation with this entry.
    "10.1016/j.ejor.2017.01.042", // Store the recorded DOI alongside the textual citation.
    "A bandit model identifies an effective low-level heuristic subset; the search iterates within that subset and periodically perturbs/refines it."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "late-acceptance-selection-hh-jackson-ozcan-drake-2013", // Use this stable variant key for lookup.
    "Late-Acceptance Cross-Domain Selection Hyper-Heuristic", // Display this name when browsing catalog entries.
    "LateAcceptanceCrossDomainHyperHeuristicOptimizer", // Identify the implementation type recorded for this entry.
    "hyper-heuristics", // Use this category key for filtering and grouping.
    "Hyper-heuristics and algorithm selection", // Display the scientific family label separately from its key.
    "One or more low-level heuristic applications/evaluations per high-level iteration plus selector overhead", // Store the stated runtime cost and its scope as catalog metadata.
    "O(H + M) high-level policy state plus domain solution state", // Store the stated storage requirement as catalog metadata.
    "Reusable cross-domain heuristic selection and adaptive operator control", // Record the problem conditions and representations covered by this entry.
    true, // Require domain-specific components when composing this method.
    "src/MetaheuristicsPlatform/Algorithms/HyperHeuristics/LateAcceptanceCrossDomainHyperHeuristic/LateAcceptanceCrossDomainHyperHeuristicOptimizer.cs", // Locate the implementation relative to the repository root.
    "Jackson, Ozcan & Drake (2013), Late acceptance-based selection hyper-heuristics for cross-domain heuristic search", // Carry the selected scientific citation with this entry.
    "10.1109/UKCI.2013.6651310", // Store the recorded DOI alongside the textual citation.
    "A choice-function score balances learned performance and recency, while late acceptance provides move acceptance."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "fuzzy-adaptive-late-acceptance-hh-jackson-ozcan-john-2014", // Use this stable variant key for lookup.
    "Fuzzy Adaptive Late-Acceptance Hyper-Heuristic", // Display this name when browsing catalog entries.
    "FuzzyAdaptiveLateAcceptanceHyperHeuristicOptimizer", // Identify the implementation type recorded for this entry.
    "hyper-heuristics", // Use this category key for filtering and grouping.
    "Hyper-heuristics and algorithm selection", // Display the scientific family label separately from its key.
    "One or more low-level heuristic applications/evaluations per high-level iteration plus selector overhead", // Store the stated runtime cost and its scope as catalog metadata.
    "O(H + M) high-level policy state plus domain solution state", // Store the stated storage requirement as catalog metadata.
    "Reusable cross-domain heuristic selection and adaptive operator control", // Record the problem conditions and representations covered by this entry.
    true, // Require domain-specific components when composing this method.
    "src/MetaheuristicsPlatform/Algorithms/HyperHeuristics/FuzzyAdaptiveLateAcceptanceHyperHeuristic/FuzzyAdaptiveLateAcceptanceHyperHeuristicOptimizer.cs", // Locate the implementation relative to the repository root.
    "Jackson, Ozcan & John (2014), Fuzzy adaptive parameter control of a late acceptance hyper-heuristic", // Carry the selected scientific citation with this entry.
    "10.1109/UKCI.2014.6930167", // Store the recorded DOI alongside the textual citation.
    "The late-acceptance history length adapts online from improvement and stagnation signals through a portable rule-based fuzzy-control adaptation."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "local-branching-fischetti-lodi-2003", // Use this stable variant key for lookup.
    "Local Branching", // Display this name when browsing catalog entries.
    "LocalBranchingMatheuristicOptimizer", // Identify the implementation type recorded for this entry.
    "matheuristics-exact-repair", // Use this category key for filtering and grouping.
    "Matheuristics and exact-repair integration", // Display the scientific family label separately from its key.
    "Up to one exact restricted solve per local-branching iteration plus O(n) neighborhood construction.", // Store the stated runtime cost and its scope as catalog metadata.
    "O(n) incumbent/reference state plus exact-solver state.", // Store the stated storage requirement as catalog metadata.
    "Generic binary or mixed-integer improvement when an incumbent and exact restricted solve are available.", // Record the problem conditions and representations covered by this entry.
    true, // Require domain-specific components when composing this method.
    "src/MetaheuristicsPlatform/Algorithms/Matheuristics/LocalBranching/LocalBranchingMatheuristicOptimizer.cs", // Locate the implementation relative to the repository root.
    "Fischetti & Lodi (2003), Local branching", // Carry the selected scientific citation with this entry.
    "10.1007/s10107-003-0395-5", // Store the recorded DOI alongside the textual citation.
    "Adds a Hamming-distance local-branching constraint around the incumbent and delegates the resulting neighborhood to the exact subsolver."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "rins-danna-rothberg-le-pape-2005", // Use this stable variant key for lookup.
    "Relaxation Induced Neighborhood Search", // Display this name when browsing catalog entries.
    "RinsMatheuristicOptimizer", // Identify the implementation type recorded for this entry.
    "matheuristics-exact-repair", // Use this category key for filtering and grouping.
    "Matheuristics and exact-repair integration", // Display the scientific family label separately from its key.
    "One relaxation solve and up to one restricted exact solve per RINS iteration.", // Store the stated runtime cost and its scope as catalog metadata.
    "O(n) relaxation/incumbent vectors and fixing map plus exact-solver state.", // Store the stated storage requirement as catalog metadata.
    "Generic MIP improvement with an incumbent, a relaxation solution and an exact subsolver.", // Record the problem conditions and representations covered by this entry.
    true, // Require domain-specific components when composing this method.
    "src/MetaheuristicsPlatform/Algorithms/Matheuristics/RINS/RinsMatheuristicOptimizer.cs", // Locate the implementation relative to the repository root.
    "Danna, Rothberg & Le Pape (2005), Exploring relaxation induced neighborhoods to improve MIP solutions", // Carry the selected scientific citation with this entry.
    "10.1007/s10107-004-0518-7", // Store the recorded DOI alongside the textual citation.
    "Fixes integer variables on which the incumbent and relaxation agree, then solves the induced exact neighborhood."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "feasibility-pump-fischetti-glover-lodi-2005", // Use this stable variant key for lookup.
    "Feasibility Pump", // Display this name when browsing catalog entries.
    "FeasibilityPumpMatheuristicOptimizer", // Identify the implementation type recorded for this entry.
    "matheuristics-exact-repair", // Use this category key for filtering and grouping.
    "Matheuristics and exact-repair integration", // Display the scientific family label separately from its key.
    "One relaxation projection per pump iteration plus O(n) rounding and cycle handling.", // Store the stated runtime cost and its scope as catalog metadata.
    "O(n) fractional/rounded targets plus relaxation-solver state.", // Store the stated storage requirement as catalog metadata.
    "Generic MIP feasibility search when the domain can solve relaxation projections and test integer feasibility.", // Record the problem conditions and representations covered by this entry.
    true, // Require domain-specific components when composing this method.
    "src/MetaheuristicsPlatform/Algorithms/Matheuristics/FeasibilityPump/FeasibilityPumpMatheuristicOptimizer.cs", // Locate the implementation relative to the repository root.
    "Fischetti, Glover & Lodi (2005), The feasibility pump", // Carry the selected scientific citation with this entry.
    "10.1007/s10107-004-0570-3", // Store the recorded DOI alongside the textual citation.
    "Alternates integer rounding with relaxation solves that minimize distance to the current integer target, with deterministic cycle perturbation."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "general-mip-feasibility-pump-bertacco-fischetti-lodi-2007", // Use this stable variant key for lookup.
    "General-MIP Feasibility Pump", // Display this name when browsing catalog entries.
    "GeneralMipFeasibilityPumpOptimizer", // Identify the implementation type recorded for this entry.
    "matheuristics-exact-repair", // Use this category key for filtering and grouping.
    "Matheuristics and exact-repair integration", // Display the scientific family label separately from its key.
    "Relaxation projections per pump iteration plus one bounded exact finishing solve when needed.", // Store the stated runtime cost and its scope as catalog metadata.
    "O(n) target/history state plus solver state.", // Store the stated storage requirement as catalog metadata.
    "Mixed binary/general-integer feasibility search with exact or relaxation repair callbacks.", // Record the problem conditions and representations covered by this entry.
    true, // Require domain-specific components when composing this method.
    "src/MetaheuristicsPlatform/Algorithms/Matheuristics/GeneralFeasibilityPump/GeneralMipFeasibilityPumpOptimizer.cs", // Locate the implementation relative to the repository root.
    "Bertacco, Fischetti & Lodi (2007), A feasibility pump heuristic for general mixed-integer problems", // Carry the selected scientific citation with this entry.
    "10.1016/j.disopt.2006.10.001", // Store the recorded DOI alongside the textual citation.
    "Extends the pump to general-integer variables and uses structured perturbation plus an exact finishing neighborhood when direct pumping stalls."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "improved-feasibility-pump-achterberg-berthold-2007", // Use this stable variant key for lookup.
    "Improved Feasibility Pump", // Display this name when browsing catalog entries.
    "ImprovedFeasibilityPumpOptimizer", // Identify the implementation type recorded for this entry.
    "matheuristics-exact-repair", // Use this category key for filtering and grouping.
    "Matheuristics and exact-repair integration", // Display the scientific family label separately from its key.
    "One weighted relaxation projection per iteration plus O(n) rounding.", // Store the stated runtime cost and its scope as catalog metadata.
    "O(n) current target plus solver state.", // Store the stated storage requirement as catalog metadata.
    "MIP feasibility search where objective quality matters in addition to attaining integrality.", // Record the problem conditions and representations covered by this entry.
    true, // Require domain-specific components when composing this method.
    "src/MetaheuristicsPlatform/Algorithms/Matheuristics/ImprovedFeasibilityPump/ImprovedFeasibilityPumpOptimizer.cs", // Locate the implementation relative to the repository root.
    "Achterberg & Berthold (2007), Improving the feasibility pump", // Carry the selected scientific citation with this entry.
    "10.1016/j.disopt.2006.10.004", // Store the recorded DOI alongside the textual citation.
    "Biases the pump projection with the original objective while retaining the distance-to-rounded-target term to improve solution quality."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "dins-ghosh-2007", // Use this stable variant key for lookup.
    "Distance Induced Neighborhood Search", // Display this name when browsing catalog entries.
    "DinsMatheuristicOptimizer", // Identify the implementation type recorded for this entry.
    "matheuristics-exact-repair", // Use this category key for filtering and grouping.
    "Matheuristics and exact-repair integration", // Display the scientific family label separately from its key.
    "One relaxation solve and one bounded exact neighborhood solve per iteration.", // Store the stated runtime cost and its scope as catalog metadata.
    "O(n) incumbent/relaxation state plus exact-solver state.", // Store the stated storage requirement as catalog metadata.
    "Generic MIP incumbent improvement using a relaxation-guided distance neighborhood.", // Record the problem conditions and representations covered by this entry.
    true, // Require domain-specific components when composing this method.
    "src/MetaheuristicsPlatform/Algorithms/Matheuristics/DINS/DinsMatheuristicOptimizer.cs", // Locate the implementation relative to the repository root.
    "Ghosh (2007), DINS, a MIP Improvement Heuristic", // Carry the selected scientific citation with this entry.
    "10.1007/978-3-540-72792-7_24", // Store the recorded DOI alongside the textual citation.
    "Builds an exact neighborhood whose distance to the relaxation is bounded by the incumbent-to-relaxation distance, with hard fixings for strong agreements."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "kernel-search-angelelli-mansini-speranza-2010", // Use this stable variant key for lookup.
    "Kernel Search", // Display this name when browsing catalog entries.
    "KernelSearchMatheuristicOptimizer", // Identify the implementation type recorded for this entry.
    "matheuristics-exact-repair", // Use this category key for filtering and grouping.
    "Matheuristics and exact-repair integration", // Display the scientific family label separately from its key.
    "One relaxation solve plus one exact restricted solve per bucket.", // Store the stated runtime cost and its scope as catalog metadata.
    "O(n) ranking/kernel/bucket state plus exact-solver state.", // Store the stated storage requirement as catalog metadata.
    "Binary-selection MILPs where relaxation values/reduced costs can rank promising active variables.", // Record the problem conditions and representations covered by this entry.
    true, // Require domain-specific components when composing this method.
    "src/MetaheuristicsPlatform/Algorithms/Matheuristics/KernelSearch/KernelSearchMatheuristicOptimizer.cs", // Locate the implementation relative to the repository root.
    "Angelelli, Mansini & Speranza (2010), Kernel search: A general heuristic for the multi-dimensional knapsack problem", // Carry the selected scientific citation with this entry.
    "10.1016/j.cor.2010.02.002", // Store the recorded DOI alongside the textual citation.
    "Ranks binary variables from relaxation information, solves exact subproblems on a kernel plus one bucket, and promotes useful bucket variables into the kernel."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "mip-alns-muller-spoorendonk-pisinger-2012", // Use this stable variant key for lookup.
    "MIP-based Adaptive Large Neighborhood Search", // Display this name when browsing catalog entries.
    "MipAdaptiveLargeNeighborhoodSearchOptimizer", // Identify the implementation type recorded for this entry.
    "matheuristics-exact-repair", // Use this category key for filtering and grouping.
    "Matheuristics and exact-repair integration", // Display the scientific family label separately from its key.
    "One exact repair subproblem per ALNS iteration plus O(n) destroy/fix construction.", // Store the stated runtime cost and its scope as catalog metadata.
    "O(n) incumbent/destroy mask plus exact-solver state.", // Store the stated storage requirement as catalog metadata.
    "Combinatorial/MIP problems where exact reoptimization is an effective repair mechanism for large destroyed neighborhoods.", // Record the problem conditions and representations covered by this entry.
    true, // Require domain-specific components when composing this method.
    "src/MetaheuristicsPlatform/Algorithms/Matheuristics/MipAdaptiveLns/MipAdaptiveLargeNeighborhoodSearchOptimizer.cs", // Locate the implementation relative to the repository root.
    "Muller, Spoorendonk & Pisinger (2012), A hybrid adaptive large neighborhood search heuristic for lot-sizing with setup times", // Carry the selected scientific citation with this entry.
    "10.1016/j.ejor.2011.11.036", // Store the recorded DOI alongside the textual citation.
    "Destroys a variable subset, fixes the complement to the incumbent and invokes the exact solver as a large-neighborhood repair operator with adaptive destroy size."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "rens-berthold-2014", // Use this stable variant key for lookup.
    "Relaxation Enforced Neighborhood Search", // Display this name when browsing catalog entries.
    "RensMatheuristicOptimizer", // Identify the implementation type recorded for this entry.
    "matheuristics-exact-repair", // Use this category key for filtering and grouping.
    "Matheuristics and exact-repair integration", // Display the scientific family label separately from its key.
    "One relaxation solve followed by one exact restricted rounding solve.", // Store the stated runtime cost and its scope as catalog metadata.
    "O(n) relaxation-derived fixing/bound state plus solver state.", // Store the stated storage requirement as catalog metadata.
    "MIP/MINLP-style domains exposing a relaxation and exact restricted solve.", // Record the problem conditions and representations covered by this entry.
    true, // Require domain-specific components when composing this method.
    "src/MetaheuristicsPlatform/Algorithms/Matheuristics/RENS/RensMatheuristicOptimizer.cs", // Locate the implementation relative to the repository root.
    "Berthold (2014), RENS: The optimal rounding", // Carry the selected scientific citation with this entry.
    "10.1007/s12532-013-0060-9", // Store the recorded DOI alongside the textual citation.
    "Fixes relaxation-integral integer variables and bounds fractional integer variables to floor/ceiling values before solving the exact rounding subproblem."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "proximity-search-fischetti-monaci-2014", // Use this stable variant key for lookup.
    "Proximity Search", // Display this name when browsing catalog entries.
    "ProximitySearchMatheuristicOptimizer", // Identify the implementation type recorded for this entry.
    "matheuristics-exact-repair", // Use this category key for filtering and grouping.
    "Matheuristics and exact-repair integration", // Display the scientific family label separately from its key.
    "One exact proximity subproblem per iteration.", // Store the stated runtime cost and its scope as catalog metadata.
    "O(n) incumbent/reference state plus exact-solver state.", // Store the stated storage requirement as catalog metadata.
    "0-1 mixed-integer optimization with an incumbent and exact solver supporting objective cutoffs.", // Record the problem conditions and representations covered by this entry.
    true, // Require domain-specific components when composing this method.
    "src/MetaheuristicsPlatform/Algorithms/Matheuristics/ProximitySearch/ProximitySearchMatheuristicOptimizer.cs", // Locate the implementation relative to the repository root.
    "Fischetti & Monaci (2014), Proximity search for 0-1 mixed-integer convex programming", // Carry the selected scientific citation with this entry.
    "10.1007/s10732-014-9266-x", // Store the recorded DOI alongside the textual citation.
    "Replaces the subproblem objective by distance to the incumbent while imposing an original-objective cutoff that forces improvement."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "cmsa-blum-pinacho-lopez-ibanez-lozano-2016", // Use this stable variant key for lookup.
    "Construct, Merge, Solve & Adapt", // Display this name when browsing catalog entries.
    "CmsaMatheuristicOptimizer", // Identify the implementation type recorded for this entry.
    "matheuristics-exact-repair", // Use this category key for filtering and grouping.
    "Matheuristics and exact-repair integration", // Display the scientific family label separately from its key.
    "Several constructive samples plus one exact reduced-instance solve per CMSA iteration.", // Store the stated runtime cost and its scope as catalog metadata.
    "O(n) component set/ages plus exact-solver state.", // Store the stated storage requirement as catalog metadata.
    "Component-based combinatorial optimization where candidate solutions identify active binary components and a reduced instance can be solved exactly.", // Record the problem conditions and representations covered by this entry.
    true, // Require domain-specific components when composing this method.
    "src/MetaheuristicsPlatform/Algorithms/Matheuristics/CMSA/CmsaMatheuristicOptimizer.cs", // Locate the implementation relative to the repository root.
    "Blum, Pinacho, Lopez-Ibanez & Lozano (2016), Construct, Merge, Solve & Adapt A new general algorithm for combinatorial optimization", // Carry the selected scientific citation with this entry.
    "10.1016/j.cor.2015.10.014", // Store the recorded DOI alongside the textual citation.
    "Constructs candidate solutions, merges their active components into a reduced exact subproblem, solves it, then ages and removes stale components."), // Describe the implementation characteristics associated with this entry.
new( // Start the catalog registration for this algorithm variant.
    "kernel-pump-assuncao-urrutia-santos-2026", // Use this stable variant key for lookup.
    "Kernel Pump", // Display this name when browsing catalog entries.
    "KernelPumpMatheuristicOptimizer", // Identify the implementation type recorded for this entry.
    "matheuristics-exact-repair", // Use this category key for filtering and grouping.
    "Matheuristics and exact-repair integration", // Display the scientific family label separately from its key.
    "One initial relaxation plus restricted pump iterations across progressively enlarged buckets.", // Store the stated runtime cost and its scope as catalog metadata.
    "O(n) kernel/buckets/targets plus relaxation-solver state.", // Store the stated storage requirement as catalog metadata.
    "Generic MILP feasibility search with binary variables, relaxation values/reduced costs and restricted pump subproblems.", // Record the problem conditions and representations covered by this entry.
    true, // Require domain-specific components when composing this method.
    "src/MetaheuristicsPlatform/Algorithms/Matheuristics/KernelPump/KernelPumpMatheuristicOptimizer.cs", // Locate the implementation relative to the repository root.
    "Assuncao, Urrutia & Santos (2026), Kernel pump", // Carry the selected scientific citation with this entry.
    "10.1007/s12532-026-00333-2", // Store the recorded DOI alongside the textual citation.
    "Partitions binary variables into an initial kernel and ranked buckets using relaxation integrality distance and reduced-cost information, then runs restricted feasibility-pump projections while progressively admitting buckets.") // Describe the implementation characteristics associated with this entry.
    ]; // Close the shared registration list before building its lookup index.

    private static readonly IReadOnlyDictionary<string, MetaheuristicCatalogEntry> // Expose the index internally as read-only after construction.
        ById = // Build a single index for repeated lookups by stable key.
        Entries.ToDictionary( // Derive the index from the same registrations returned by enumeration.
            static entry => entry.Id, // Use the registration's stable identifier as the dictionary key.
            StringComparer.Ordinal); // Compare invariant catalog identifiers without culture-specific rules.

    /// <summary>The entries exposed by the metaheuristic catalog.</summary>
    public static IReadOnlyList<MetaheuristicCatalogEntry> All => // Expose catalog enumeration through a read-only list contract.
        Entries; // Return the registered entries in their catalog order.

    /// <summary>Attempts to retrieve a catalog entry by its stable identifier.</summary>
    /// <param name="id">Stable identifier to look up.</param>
    /// <param name="entry">Catalog entry returned on a successful lookup.</param>
    /// <returns>True when the identifier is present.</returns>
    public static bool TryGet( // Attempts to retrieve a catalog entry by its stable identifier.
        string id, // Stable identifier to look up.
        out MetaheuristicCatalogEntry? entry) // Catalog entry returned on a successful lookup.
    { // Validate the lookup key before consulting the prebuilt index.
        ArgumentException.ThrowIfNullOrWhiteSpace(id); // Reject an empty identifier before trying the lookup.

        return ById.TryGetValue( // Use the index to report whether the identifier is present.
            id, // Pass the requested identifier unchanged to the lookup.
            out entry); // Return the stored record through the caller's output slot when found.
    } // Return the optional lookup outcome to the caller.

    /// <summary>Looks up a required registration by its identifier.</summary>
    /// <param name="id">Stable identifier to look up.</param>
    /// <returns>The entry registered under the supplied identifier.</returns>
    public static MetaheuristicCatalogEntry GetRequired( // Looks up a required registration by its identifier.
        string id) // Stable identifier to look up.
    { // Convert an absent optional lookup into a required-registration failure.
        if (!TryGet( // Reuse the optional lookup before enforcing registration for this caller.
                id, // Pass the requested identifier unchanged to the lookup.
                out MetaheuristicCatalogEntry? entry)) // Retain the matched entry for return after the check.
        { // Keep the exception path separate from returning a registered entry.
            throw new KeyNotFoundException( // Fail required lookup when the identifier is absent.
                $"Unknown metaheuristic algorithm id '{id}'."); // Include the original lookup key so the missing registration can be identified.
        } // Allow the return below only when lookup populated the entry.

        return entry!; // Return the value established by the successful registration check.
    } // End the required lookup after returning the stored entry.
} // End the scope of the members that make up MetaheuristicCatalog.
