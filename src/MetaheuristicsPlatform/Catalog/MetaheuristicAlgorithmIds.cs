namespace MetaheuristicsPlatform.Catalog; // Share stable keys between catalog and factory callers.

/// <summary>
/// Stable public identifiers used by the repository catalog and factory.
/// </summary>
public static class MetaheuristicAlgorithmIds // Centralize public algorithm identities and their registered values.
{ // Changing a value would change the lookup key for existing callers.
    /// <summary>Stable catalog identifier for Particle Swarm Optimization.</summary>
    public const string ParticleSwarm = "particle-swarm"; // Catalog family: Swarm intelligence. Factory mode: direct.
    /// <summary>Stable catalog identifier for Artificial Bee Colony.</summary>
    public const string ArtificialBeeColony = // Catalog family: Swarm intelligence. Factory mode: direct.
        "artificial-bee-colony-karaboga-basturk-2007"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Firefly Algorithm.</summary>
    public const string Firefly = // Catalog family: Swarm intelligence. Factory mode: direct.
        "firefly-algorithm-yang-2009"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Harmony Search.</summary>
    public const string HarmonySearch = // Catalog family: Other / music-inspired methods. Factory mode: direct.
        "harmony-search-geem-kim-loganathan-2001"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Improved Harmony Search.</summary>
    public const string ImprovedHarmonySearch = // Catalog family: Other / music-inspired methods. Factory mode: direct.
        "improved-harmony-search-mahdavi-fesanghary-damangir-2007"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Global-best Harmony Search.</summary>
    public const string GlobalBestHarmonySearch = // Catalog family: Other / music-inspired methods. Factory mode: direct.
        "global-best-harmony-search-omran-mahdavi-2008"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Self-Adaptive Global-best Harmony Search.</summary>
    public const string SelfAdaptiveGlobalBestHarmonySearch = // Catalog family: Other / music-inspired methods. Factory mode: direct.
        "self-adaptive-global-best-harmony-search-pan-suganthan-tasgetiren-liang-2010"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Novel Global Harmony Search.</summary>
    public const string NovelGlobalHarmonySearch = // Catalog family: Other / music-inspired methods. Factory mode: direct.
        "novel-global-harmony-search-zou-gao-wu-li-2010"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Parameter-Setting-Free Harmony Search.</summary>
    public const string ParameterSettingFreeHarmonySearch = // Catalog family: Other / music-inspired methods. Factory mode: direct.
        "parameter-setting-free-harmony-search-geem-sim-2010"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Advanced Parameter-Setting-Free Harmony Search - Iteration Scheme.</summary>
    public const string AdvancedParameterSettingFreeHarmonySearchIteration = // Catalog family: Other / music-inspired methods. Factory mode: direct.
        "advanced-parameter-setting-free-harmony-search-iteration-jeong-park-geem-sim-2020"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Advanced Parameter-Setting-Free Harmony Search - Object Scheme.</summary>
    public const string AdvancedParameterSettingFreeHarmonySearchObject = // Catalog family: Other / music-inspired methods. Factory mode: direct.
        "advanced-parameter-setting-free-harmony-search-object-jeong-park-geem-sim-2020"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Differential Harmony Search.</summary>
    public const string DifferentialHarmonySearch = // Catalog family: Other / music-inspired methods. Factory mode: direct.
        "differential-harmony-search-chakraborty-roy-das-jain-abraham-2009"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Exploratory Harmony Search.</summary>
    public const string ExploratoryHarmonySearch = // Catalog family: Other / music-inspired methods. Factory mode: direct.
        "exploratory-harmony-search-das-mukhopadhyay-roy-abraham-panigrahi-2011"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Improved Harmony Search Based on Differential Mutation Operator.</summary>
    public const string ImprovedHarmonySearchDifferentialMutation = // Catalog family: Other / music-inspired methods. Factory mode: direct.
        "improved-harmony-search-differential-mutation-yong-liu-zhang-feng-2012"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Novel Self-Adaptive Harmony Search.</summary>
    public const string NovelSelfAdaptiveHarmonySearch = // Catalog family: Other / music-inspired methods. Factory mode: direct.
        "novel-self-adaptive-harmony-search-luo-2013"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Adaptive Harmony Search with Differential Evolution.</summary>
    public const string AdaptiveHarmonySearchDifferentialEvolution = // Catalog family: Other / music-inspired methods. Factory mode: direct.
        "adaptive-harmony-search-differential-evolution-zhao-li-hao-liu-yuan-2020"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Ant System - Dorigo-Maniezzo-Colorni.</summary>
    public const string AntSystem = // Catalog family: Swarm intelligence. Factory mode: registered.
        "ant-system-dorigo-maniezzo-colorni-1996"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Ant Colony System - Dorigo-Gambardella.</summary>
    public const string AntColonySystem = // Catalog family: Swarm intelligence. Factory mode: composition.
        "ant-colony-system-dorigo-gambardella-1997"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for MAX-MIN Ant System - Stutzle-Hoos.</summary>
    public const string MaxMinAntSystem = // Catalog family: Swarm intelligence. Factory mode: composition.
        "max-min-ant-system-stutzle-hoos-2000"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Covariance Matrix Adaptation Evolution Strategy.</summary>
    public const string CmaEs = // Catalog family: Evolutionary methods. Factory mode: direct.
        "cma-es-hansen-ostermeier-2001"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Active CMA-ES.</summary>
    public const string ActiveCmaEs = // Catalog family: Evolutionary methods. Factory mode: direct.
        "active-cma-es-hansen-ros-2010"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Separable CMA-ES.</summary>
    public const string SeparableCmaEs = // Catalog family: Evolutionary methods. Factory mode: direct.
        "separable-cma-es-ros-hansen-2008"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for IPOP-CMA-ES.</summary>
    public const string IpopCmaEs = // Catalog family: Evolutionary methods. Factory mode: direct.
        "ipop-cma-es-auger-hansen-2005"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for BIPOP-CMA-ES.</summary>
    public const string BipopCmaEs = // Catalog family: Evolutionary methods. Factory mode: direct.
        "bipop-cma-es-hansen-2009"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Cross-Entropy Method - Continuous Optimization.</summary>
    public const string ContinuousCrossEntropy = // Catalog family: Evolutionary methods. Factory mode: direct.
        "cross-entropy-continuous-kroese-porotsky-rubinstein-2006"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Differential Evolution.</summary>
    public const string DifferentialEvolution = "differential-evolution"; // Catalog family: Evolutionary methods. Factory mode: direct.
    /// <summary>Stable catalog identifier for jDE — Self-Adaptive Differential Evolution.</summary>
    public const string Jde = "jde-brest-2006"; // Catalog family: Evolutionary methods. Factory mode: direct.
    /// <summary>Stable catalog identifier for JADE.</summary>
    public const string Jade = "jade-2009"; // Catalog family: Evolutionary methods. Factory mode: direct.
    /// <summary>Stable catalog identifier for SHADE.</summary>
    public const string Shade = "shade-2013"; // Catalog family: Evolutionary methods. Factory mode: direct.
    /// <summary>Stable catalog identifier for L-SHADE.</summary>
    public const string LShade = "lshade-2014"; // Catalog family: Evolutionary methods. Factory mode: direct.
    /// <summary>Stable catalog identifier for Generational Genetic Algorithm.</summary>
    public const string GeneticAlgorithm = // Catalog family: Evolutionary methods. Factory mode: registration.
        "genetic-algorithm-generational"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Memetic Algorithm - Moscato.</summary>
    public const string MemeticAlgorithm = // Catalog family: Hybrid / memetic methods. Factory mode: composition.
        "memetic-algorithm-moscato-1989"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Scatter Search.</summary>
    public const string ScatterSearch = // Catalog family: Evolutionary methods. Factory mode: registration.
        "scatter-search-marti-laguna-glover-2006"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Simulated Annealing.</summary>
    public const string SimulatedAnnealing = "simulated-annealing-metropolis"; // Catalog family: Trajectory-based methods. Factory mode: composition.
    /// <summary>Stable catalog identifier for Threshold Accepting.</summary>
    public const string ThresholdAccepting = // Catalog family: Trajectory-based methods. Factory mode: composition.
        "threshold-accepting-dueck-scheuer-1990"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Great Deluge Algorithm.</summary>
    public const string GreatDeluge = // Catalog family: Trajectory-based methods. Factory mode: composition.
        "great-deluge-dueck-1993"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Record-to-Record Travel.</summary>
    public const string RecordToRecordTravel = // Catalog family: Trajectory-based methods. Factory mode: composition.
        "record-to-record-travel-dueck-1993"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Late Acceptance Hill Climbing.</summary>
    public const string LateAcceptanceHillClimbing = // Catalog family: Trajectory-based methods. Factory mode: composition.
        "late-acceptance-hill-climbing-burke-bykov-2017"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Demon-Based Acceptance.</summary>
    public const string DemonBasedAcceptance = // Catalog family: Trajectory-based methods. Factory mode: composition.
        "demon-based-acceptance-talbi-2009"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Tabu Search.</summary>
    public const string TabuSearch = "tabu-search-glover"; // Catalog family: Trajectory-based methods. Factory mode: composition.
    /// <summary>Stable catalog identifier for Reactive Tabu Search.</summary>
    public const string ReactiveTabuSearch = // Catalog family: Trajectory-based methods. Factory mode: composition.
        "reactive-tabu-search-battiti-tecchiolli-1994"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Local Search — Best Improvement.</summary>
    public const string LocalSearchBestImprovement = "local-search-best-improvement"; // Catalog family: Trajectory-based methods. Factory mode: composition.
    /// <summary>Stable catalog identifier for Local Search — First Improvement.</summary>
    public const string LocalSearchFirstImprovement = "local-search-first-improvement"; // Catalog family: Trajectory-based methods. Factory mode: composition.
    /// <summary>Stable catalog identifier for Multi-Start Local Search.</summary>
    public const string MultiStartLocalSearch = "multi-start-local-search"; // Catalog family: Trajectory-based methods. Factory mode: composition.
    /// <summary>Stable catalog identifier for Iterated Local Search - Lourenco-Martin-Stutzle.</summary>
    public const string IteratedLocalSearch = "iterated-local-search-lourenco-martin-stutzle"; // Catalog family: Trajectory-based methods. Factory mode: composition.
    /// <summary>Stable catalog identifier for Iterated Greedy - Ruiz-Stützle.</summary>
    public const string IteratedGreedy = "iterated-greedy-ruiz-stutzle-2007"; // Catalog family: Trajectory-based methods. Factory mode: composition.
    /// <summary>Stable catalog identifier for Large Neighborhood Search - Shaw.</summary>
    public const string LargeNeighborhoodSearch = // Catalog family: Trajectory-based methods. Factory mode: composition.
        "large-neighborhood-search-shaw-1998"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Adaptive Large Neighborhood Search - Ropke-Pisinger.</summary>
    public const string AdaptiveLargeNeighborhoodSearch = // Catalog family: Trajectory-based methods. Factory mode: composition.
        "adaptive-large-neighborhood-search-ropke-pisinger-2006"; // Preserve the registered lookup value when changing catalog metadata.
    /// <summary>Stable catalog identifier for Variable Neighborhood Descent.</summary>
    public const string VariableNeighborhoodDescent = "variable-neighborhood-descent"; // Catalog family: Trajectory-based methods. Factory mode: composition.
    /// <summary>Stable catalog identifier for Variable Neighborhood Search - Mladenovic-Hansen.</summary>
    public const string VariableNeighborhoodSearch = "variable-neighborhood-search-mladenovic-hansen"; // Catalog family: Trajectory-based methods. Factory mode: composition.
    /// <summary>Stable catalog identifier for Guided Local Search - Voudouris-Tsang.</summary>
    public const string GuidedLocalSearch = "guided-local-search-voudouris-tsang-1999"; // Catalog family: Trajectory-based methods. Factory mode: composition.
    /// <summary>Stable catalog identifier for Reduced Variable Neighborhood Search.</summary>
    public const string ReducedVariableNeighborhoodSearch = "reduced-variable-neighborhood-search"; // Catalog family: Trajectory-based methods. Factory mode: composition.
    /// <summary>Stable catalog identifier for General Variable Neighborhood Search.</summary>
    public const string GeneralVariableNeighborhoodSearch = "general-variable-neighborhood-search"; // Catalog family: Trajectory-based methods. Factory mode: composition.
    /// <summary>Stable catalog identifier for Skewed Variable Neighborhood Search - Hansen-Mladenovic.</summary>
    public const string SkewedVariableNeighborhoodSearch = "skewed-variable-neighborhood-search-hansen-mladenovic-2001"; // Catalog family: Trajectory-based methods. Factory mode: composition.
    /// <summary>Stable catalog identifier for GRASP - Feo-Resende.</summary>
    public const string Grasp = "grasp-feo-resende-1995"; // Catalog family: Constructive methods. Factory mode: composition.
    /// <summary>Stable catalog identifier for Reactive GRASP - Prais-Ribeiro.</summary>
    public const string ReactiveGrasp = "reactive-grasp-prais-ribeiro-2000"; // Catalog family: Constructive methods. Factory mode: composition.
    /// <summary>Stable catalog identifier for GRASP with Path Relinking.</summary>
    public const string GraspPathRelinking = "grasp-path-relinking"; // Catalog family: Constructive / hybrid methods. Factory mode: composition.

    /// <summary>Stable catalog identifier for Biogeography-Based Optimization.</summary>
    public const string BiogeographyBasedOptimization = // Catalog family: Evolutionary methods. Factory mode: direct.
        "biogeography-based-optimization-simon-2008"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Cuckoo Search via Levy Flights.</summary>
    public const string CuckooSearch = // Catalog family: Swarm intelligence. Factory mode: direct.
        "cuckoo-search-yang-deb-2009"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Bat Algorithm.</summary>
    public const string BatAlgorithm = // Catalog family: Swarm intelligence. Factory mode: direct.
        "bat-algorithm-yang-2010"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Flower Pollination Algorithm.</summary>
    public const string FlowerPollinationAlgorithm = // Catalog family: Swarm intelligence. Factory mode: direct.
        "flower-pollination-algorithm-yang-2012"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Grey Wolf Optimizer.</summary>
    public const string GreyWolfOptimizer = // Catalog family: Swarm intelligence. Factory mode: direct.
        "grey-wolf-optimizer-mirjalili-mirjalili-lewis-2014"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Moth-Flame Optimization.</summary>
    public const string MothFlameOptimization = // Catalog family: Swarm intelligence. Factory mode: direct.
        "moth-flame-optimization-mirjalili-2015"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Whale Optimization Algorithm.</summary>
    public const string WhaleOptimizationAlgorithm = // Catalog family: Swarm intelligence. Factory mode: direct.
        "whale-optimization-algorithm-mirjalili-lewis-2016"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Sine Cosine Algorithm.</summary>
    public const string SineCosineAlgorithm = // Catalog family: Swarm intelligence. Factory mode: direct.
        "sine-cosine-algorithm-mirjalili-2016"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Salp Swarm Algorithm.</summary>
    public const string SalpSwarmAlgorithm = // Catalog family: Swarm intelligence. Factory mode: direct.
        "salp-swarm-algorithm-mirjalili-gandomi-mirjalili-saremi-faris-mirjalili-2017"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Harris Hawks Optimization.</summary>
    public const string HarrisHawksOptimization = // Catalog family: Swarm intelligence. Factory mode: direct.
        "harris-hawks-optimization-heidari-mirjalili-faris-aljarah-mafarja-chen-2019"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Big Bang-Big Crunch.</summary>
    public const string BigBangBigCrunch = // Catalog family: Other / music-inspired methods. Factory mode: direct.
        "big-bang-big-crunch-erol-eksin-2006"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Gravitational Search Algorithm.</summary>
    public const string GravitationalSearch = // Catalog family: Swarm intelligence. Factory mode: direct.
        "gravitational-search-algorithm-rashedi-nezamabadi-pour-saryazdi-2009"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Teaching-Learning-Based Optimization.</summary>
    public const string TeachingLearningBasedOptimization = // Catalog family: Other / music-inspired methods. Factory mode: direct.
        "teaching-learning-based-optimization-rao-savsani-vakharia-2011"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Crow Search Algorithm.</summary>
    public const string CrowSearch = // Catalog family: Swarm intelligence. Factory mode: direct.
        "crow-search-algorithm-askarzadeh-2016"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Jaya Algorithm.</summary>
    public const string Jaya = // Catalog family: Other / music-inspired methods. Factory mode: direct.
        "jaya-algorithm-rao-2016"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Imperialist Competitive Algorithm.</summary>
    public const string ImperialistCompetitiveAlgorithm = // Catalog family: Other / music-inspired methods. Factory mode: direct.
        "imperialist-competitive-algorithm-atashpaz-gargari-lucas-2007"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Black Hole Algorithm.</summary>
    public const string BlackHoleAlgorithm = // Catalog family: Other / music-inspired methods. Factory mode: direct.
        "black-hole-algorithm-hatamlou-2013"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Symbiotic Organisms Search.</summary>
    public const string SymbioticOrganismsSearch = // Catalog family: Swarm intelligence. Factory mode: direct.
        "symbiotic-organisms-search-cheng-prayogo-2014"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Multi-Verse Optimizer.</summary>
    public const string MultiVerseOptimizer = // Catalog family: Other / music-inspired methods. Factory mode: direct.
        "multi-verse-optimizer-mirjalili-mirjalili-hatamlou-2016"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Equilibrium Optimizer.</summary>
    public const string EquilibriumOptimizer = // Catalog family: Other / music-inspired methods. Factory mode: direct.
        "equilibrium-optimizer-faramarzi-heidarinejad-stephens-mirjalili-2020"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Inertia Weight Particle Swarm Optimization.</summary>
    public const string InertiaWeightParticleSwarm = // Catalog family: Swarm intelligence. Factory mode: direct.
        "inertia-weight-particle-swarm-shi-eberhart-1998"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Clerc-Kennedy Constriction Particle Swarm.</summary>
    public const string ConstrictionParticleSwarm = // Catalog family: Swarm intelligence. Factory mode: direct.
        "constriction-particle-swarm-clerc-kennedy-2002"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Bare Bones Particle Swarm.</summary>
    public const string BareBonesParticleSwarm = // Catalog family: Swarm intelligence. Factory mode: direct.
        "bare-bones-particle-swarm-kennedy-2003"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Fully Informed Particle Swarm.</summary>
    public const string FullyInformedParticleSwarm = // Catalog family: Swarm intelligence. Factory mode: direct.
        "fully-informed-particle-swarm-mendes-kennedy-neves-2004"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Comprehensive Learning Particle Swarm Optimizer.</summary>
    public const string ComprehensiveLearningParticleSwarm = // Catalog family: Swarm intelligence. Factory mode: direct.
        "comprehensive-learning-particle-swarm-liang-qin-suganthan-baskar-2006"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Cooperative Particle Swarm Optimization (CPSO-SK).</summary>
    public const string CooperativeParticleSwarm = // Catalog family: Swarm intelligence. Factory mode: direct.
        "cooperative-particle-swarm-cpso-sk-van-den-bergh-engelbrecht-2004"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Standard Particle Swarm Optimization 2007.</summary>
    public const string StandardParticleSwarm2007 = // Catalog family: Swarm intelligence. Factory mode: direct.
        "standard-particle-swarm-bratton-kennedy-2007"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Species-Based Particle Swarm Optimization.</summary>
    public const string SpeciesBasedParticleSwarm = // Catalog family: Swarm intelligence. Factory mode: direct.
        "species-based-particle-swarm-parrott-li-2006"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for NSGA-II.</summary>
    public const string NsgaII = // Catalog family: Evolutionary methods. Factory mode: direct.
        "nsga-ii-deb-pratap-agarwal-meyarivan-2002"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Pareto Archived Evolution Strategy.</summary>
    public const string Paes = // Catalog family: Evolutionary methods. Factory mode: direct.
        "paes-knowles-corne-2000"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for PESA-II.</summary>
    public const string PesaII = // Catalog family: Evolutionary methods. Factory mode: direct.
        "pesa-ii-corne-jerram-knowles-oates-2001"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Indicator-Based Evolutionary Algorithm.</summary>
    public const string Ibea = // Catalog family: Evolutionary methods. Factory mode: direct.
        "ibea-zitzler-kunzli-2004"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for MOEA/D.</summary>
    public const string Moead = // Catalog family: Evolutionary methods. Factory mode: direct.
        "moead-zhang-li-2007"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Multiobjective Particle Swarm Optimizer.</summary>
    public const string Mopso = // Catalog family: Swarm intelligence. Factory mode: direct.
        "mopso-coello-pulido-lechuga-2004"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for SMPSO.</summary>
    public const string Smpso = // Catalog family: Swarm intelligence. Factory mode: direct.
        "smpso-nebro-durillo-garcia-nieto-coello-luna-alba-2009"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for NSGA-III.</summary>
    public const string NsgaIII = // Catalog family: Evolutionary methods. Factory mode: direct.
        "nsga-iii-deb-jain-2014"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for SMS-EMOA.</summary>
    public const string SmsEmoa = // Catalog family: Evolutionary methods. Factory mode: direct.
        "sms-emoa-beume-naujoks-emmerich-2007"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for RVEA.</summary>
    public const string Rvea = // Catalog family: Evolutionary methods. Factory mode: direct.
        "rvea-cheng-jin-olhofer-sendhoff-2016"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Strength Pareto Evolutionary Algorithm.</summary>
    public const string Spea = // Catalog family: Evolutionary methods. Factory mode: direct.
        "strength-pareto-evolutionary-algorithm-zitzler-thiele-1999"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for SPEA2.</summary>
    public const string Spea2 = // Catalog family: Evolutionary methods. Factory mode: direct.
        "spea2-zitzler-laumanns-thiele-2001"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Nondominated Sorting Genetic Algorithm.</summary>
    public const string Nsga = // Catalog family: Evolutionary methods. Factory mode: direct.
        "nondominated-sorting-genetic-algorithm-srinivas-deb-1994"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Grid-Based Evolutionary Algorithm.</summary>
    public const string Grea = // Catalog family: Evolutionary methods. Factory mode: direct.
        "grid-based-evolutionary-algorithm-yang-li-liu-zheng-2013"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Multi-objective CMA-ES.</summary>
    public const string MoCmaEs = // Catalog family: Evolutionary methods. Factory mode: direct.
        "multiobjective-cma-es-igel-hansen-roth-2007"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for MOEA/D-DE.</summary>
    public const string MoeadDe = // Catalog family: Evolutionary methods. Factory mode: direct.
        "moead-de-li-zhang-2009"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for HypE.</summary>
    public const string Hype = // Catalog family: Evolutionary methods. Factory mode: direct.
        "hype-bader-zitzler-2011"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Two_Arch2.</summary>
    public const string TwoArch2 = // Catalog family: Evolutionary methods. Factory mode: direct.
        "two-arch2-wang-jiao-yao-2015"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for MOEA/DD.</summary>
    public const string Moeadd = // Catalog family: Evolutionary methods. Factory mode: direct.
        "moeadd-li-deb-zhang-kwong-2015"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Theta-Dominance Evolutionary Algorithm.</summary>
    public const string ThetaDea = // Catalog family: Evolutionary methods. Factory mode: direct.
        "theta-dea-yuan-xu-wang-yao-2016"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Knee Point Driven Evolutionary Algorithm.</summary>
    public const string Knea = // Catalog family: Evolutionary methods. Factory mode: direct.
        "knea-zhang-tian-jin-2015"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Vector Angle-Based Evolutionary Algorithm.</summary>
    public const string Vaea = // Catalog family: Evolutionary methods. Factory mode: direct.
        "vaea-xiang-zhou-li-chen-2017"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Deb Feasibility Rules Genetic Algorithm.</summary>
    public const string DebConstraintGa = // Catalog family: Evolutionary methods. Factory mode: direct.
        "deb-feasibility-rules-ga-2000"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Stochastic Ranking Evolution Strategy.</summary>
    public const string StochasticRankingEs = // Catalog family: Evolutionary methods. Factory mode: direct.
        "stochastic-ranking-es-runarsson-yao-2000"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Dominance-Based Tournament Genetic Algorithm.</summary>
    public const string DominanceTournamentGa = // Catalog family: Evolutionary methods. Factory mode: direct.
        "dominance-based-tournament-ga-coello-mezura-2002"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Joines-Houck Nonstationary Penalty Genetic Algorithm.</summary>
    public const string JoinesHouckPenaltyGa = // Catalog family: Evolutionary methods. Factory mode: direct.
        "nonstationary-penalty-ga-joines-houck-1994"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Homaifar-Qi-Lai Penalty Genetic Algorithm.</summary>
    public const string HomaifarPenaltyGa = // Catalog family: Evolutionary methods. Factory mode: direct.
        "homaifar-penalty-ga-1994"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Lemonge-Barbosa Adaptive Penalty Genetic Algorithm.</summary>
    public const string AdaptivePenaltyGa = // Catalog family: Evolutionary methods. Factory mode: direct.
        "adaptive-penalty-ga-lemonge-barbosa-2004"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Tessema-Yen Adaptive Penalty Genetic Algorithm.</summary>
    public const string TessemaYenPenaltyGa = // Catalog family: Evolutionary methods. Factory mode: direct.
        "adaptive-penalty-formulation-ga-tessema-yen-2009"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Epsilon-Constrained Differential Evolution.</summary>
    public const string EpsilonConstrainedDe = // Catalog family: Evolutionary methods. Factory mode: direct.
        "epsilon-constrained-de-takahama-sakai-iwane-2006"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for GENOCOP III.</summary>
    public const string GenocopIII = // Catalog family: Evolutionary methods. Factory mode: direct.
        "genocop-iii-michalewicz-nazhiyath-1995"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Homomorphous-Mapping Evolutionary Algorithm.</summary>
    public const string HomomorphousMappingEa = // Catalog family: Evolutionary methods. Factory mode: direct.
        "homomorphous-mapping-ea-koziel-michalewicz-1999"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Ensemble of Constraint Handling Techniques.</summary>
    public const string EnsembleConstraintHandling = // Catalog family: Evolutionary methods. Factory mode: direct.
        "ensemble-constraint-handling-mallipeddi-suganthan-2010"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Infeasibility Driven Evolutionary Algorithm.</summary>
    public const string InfeasibilityDrivenEa = // Catalog family: Evolutionary methods. Factory mode: direct.
        "infeasibility-driven-ea-ray-singh-isaacs-smith-2009"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Clearing Genetic Algorithm.</summary>
    public const string ClearingGa = // Catalog family: Evolutionary methods. Factory mode: direct.
        "clearing-ga-petrowski-1996"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Species Conserving Genetic Algorithm.</summary>
    public const string SpeciesConservingGa = // Catalog family: Evolutionary methods. Factory mode: direct.
        "species-conserving-ga-li-balazs-parks-clarkson-2002"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Crowding Differential Evolution.</summary>
    public const string CrowdingDe = // Catalog family: Evolutionary methods. Factory mode: direct.
        "crowding-de-thomsen-2004"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Species-Based Particle Swarm Optimization.</summary>
    public const string SpeciesBasedPso = // Catalog family: Swarm intelligence. Factory mode: direct.
        "species-based-pso-li-2004"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Vector-Niche Particle Swarm Optimization.</summary>
    public const string VectorNichePso = // Catalog family: Swarm intelligence. Factory mode: direct.
        "vector-niche-pso-schoeman-engelbrecht-2004"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Adaptive Niching Particle Swarm Optimization.</summary>
    public const string AdaptiveNichingPso = // Catalog family: Swarm intelligence. Factory mode: direct.
        "adaptive-niching-pso-bird-li-2006"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Neighborhood-Mutation Differential Evolution.</summary>
    public const string NeighborhoodMutationDe = // Catalog family: Evolutionary methods. Factory mode: direct.
        "neighborhood-mutation-de-qu-suganthan-liang-2012"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Distance-Based Locally Informed Particle Swarm.</summary>
    public const string LocallyInformedPso = // Catalog family: Swarm intelligence. Factory mode: direct.
        "distance-based-lips-qu-suganthan-das-2013"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Bi-Objective Evolutionary Multimodal Optimizer.</summary>
    public const string BiobjectiveMultimodalEa = // Catalog family: Evolutionary methods. Factory mode: direct.
        "biobjective-multimodal-ea-deb-saha-2012"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Dynamic Niche Sharing Genetic Algorithm.</summary>
    public const string DynamicNicheSharingGa = // Catalog family: Evolutionary methods. Factory mode: direct.
        "dynamic-niche-sharing-ga-miller-shaw-1996"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Fuzzy-Clustering Niching Genetic Algorithm.</summary>
    public const string FuzzyClusteringNichingGa = // Catalog family: Evolutionary methods. Factory mode: direct.
        "fuzzy-clustering-niching-ga-imrani-bouroumi-zine-limouri-2000"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Adaptive Restricted Tournament Selection Genetic Algorithm.</summary>
    public const string AdaptiveRestrictedTournamentGa = // Catalog family: Evolutionary methods. Factory mode: direct.
        "adaptive-rts-ga-roy-parmee-2006"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Tabu-Search Hyper-Heuristic.</summary>
    public const string TabuSearchHyperHeuristic = // Catalog family: Hyper-heuristics and algorithm selection. Factory mode: direct.
        "tabu-search-hyperheuristic-burke-kendall-soubeiga-2003"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Case-Based Heuristic Selection.</summary>
    public const string CaseBasedHyperHeuristic = // Catalog family: Hyper-heuristics and algorithm selection. Factory mode: direct.
        "case-based-heuristic-selection-burke-petrovic-qu-2006"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Graph-Based Hyper-Heuristic.</summary>
    public const string GraphBasedHyperHeuristic = // Catalog family: Hyper-heuristics and algorithm selection. Factory mode: direct.
        "graph-based-hyperheuristic-burke-mccollum-meisels-petrovic-qu-2007"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Late Acceptance Hyper-Heuristic.</summary>
    public const string LateAcceptanceHyperHeuristic = // Catalog family: Hyper-heuristics and algorithm selection. Factory mode: direct.
        "late-acceptance-hyperheuristic-ozcan-bykov-birben-burke-2009"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Dynamic Multi-Armed Bandit Adaptive Operator Selection.</summary>
    public const string DynamicMabHyperHeuristic = // Catalog family: Hyper-heuristics and algorithm selection. Factory mode: direct.
        "dynamic-mab-aos-da-costa-fialho-schoenauer-sebag-2008"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Extreme-Value Dynamic Multi-Armed Bandit AOS.</summary>
    public const string ExtremeValueMabHyperHeuristic = // Catalog family: Hyper-heuristics and algorithm selection. Factory mode: direct.
        "extreme-value-dmab-fialho-da-costa-schoenauer-sebag-2009"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Bandit-Based Adaptive Operator Selection.</summary>
    public const string BanditAosHyperHeuristic = // Catalog family: Hyper-heuristics and algorithm selection. Factory mode: direct.
        "bandit-aos-fialho-da-costa-schoenauer-sebag-2010"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Fitness-Rate-Rank Multi-Armed Bandit.</summary>
    public const string FrrmabHyperHeuristic = // Catalog family: Hyper-heuristics and algorithm selection. Factory mode: direct.
        "frrmab-li-fialho-kwong-zhang-2014"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Reinforcement Learning Great-Deluge Hyper-Heuristic.</summary>
    public const string ReinforcementLearningGreatDelugeHyperHeuristic = // Catalog family: Hyper-heuristics and algorithm selection. Factory mode: direct.
        "reinforcement-learning-great-deluge-hh-ozcan-misir-ochoa-burke-2010"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for ILS Hyper-Heuristic with Effective Heuristic Subset.</summary>
    public const string IlsBanditHyperHeuristic = // Catalog family: Hyper-heuristics and algorithm selection. Factory mode: direct.
        "ils-hyperheuristic-soria-alcaraz-ochoa-sotelo-burke-2017"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Late-Acceptance Cross-Domain Selection Hyper-Heuristic.</summary>
    public const string LateAcceptanceCrossDomainHyperHeuristic = // Catalog family: Hyper-heuristics and algorithm selection. Factory mode: direct.
        "late-acceptance-selection-hh-jackson-ozcan-drake-2013"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Fuzzy Adaptive Late-Acceptance Hyper-Heuristic.</summary>
    public const string FuzzyAdaptiveLateAcceptanceHyperHeuristic = // Catalog family: Hyper-heuristics and algorithm selection. Factory mode: direct.
        "fuzzy-adaptive-late-acceptance-hh-jackson-ozcan-john-2014"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Local Branching.</summary>
    public const string LocalBranchingMatheuristic = // Catalog family: Matheuristics and exact-repair integration. Factory mode: direct.
        "local-branching-fischetti-lodi-2003"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Relaxation Induced Neighborhood Search.</summary>
    public const string RinsMatheuristic = // Catalog family: Matheuristics and exact-repair integration. Factory mode: direct.
        "rins-danna-rothberg-le-pape-2005"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Feasibility Pump.</summary>
    public const string FeasibilityPumpMatheuristic = // Catalog family: Matheuristics and exact-repair integration. Factory mode: direct.
        "feasibility-pump-fischetti-glover-lodi-2005"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for General-MIP Feasibility Pump.</summary>
    public const string GeneralMipFeasibilityPump = // Catalog family: Matheuristics and exact-repair integration. Factory mode: direct.
        "general-mip-feasibility-pump-bertacco-fischetti-lodi-2007"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Improved Feasibility Pump.</summary>
    public const string ImprovedFeasibilityPump = // Catalog family: Matheuristics and exact-repair integration. Factory mode: direct.
        "improved-feasibility-pump-achterberg-berthold-2007"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Distance Induced Neighborhood Search.</summary>
    public const string DinsMatheuristic = // Catalog family: Matheuristics and exact-repair integration. Factory mode: direct.
        "dins-ghosh-2007"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Kernel Search.</summary>
    public const string KernelSearchMatheuristic = // Catalog family: Matheuristics and exact-repair integration. Factory mode: direct.
        "kernel-search-angelelli-mansini-speranza-2010"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for MIP-based Adaptive Large Neighborhood Search.</summary>
    public const string MipAdaptiveLargeNeighborhoodSearch = // Catalog family: Matheuristics and exact-repair integration. Factory mode: direct.
        "mip-alns-muller-spoorendonk-pisinger-2012"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Relaxation Enforced Neighborhood Search.</summary>
    public const string RensMatheuristic = // Catalog family: Matheuristics and exact-repair integration. Factory mode: direct.
        "rens-berthold-2014"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Proximity Search.</summary>
    public const string ProximitySearchMatheuristic = // Catalog family: Matheuristics and exact-repair integration. Factory mode: direct.
        "proximity-search-fischetti-monaci-2014"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Construct, Merge, Solve &amp; Adapt.</summary>
    public const string CmsaMatheuristic = // Catalog family: Matheuristics and exact-repair integration. Factory mode: direct.
        "cmsa-blum-pinacho-lopez-ibanez-lozano-2016"; // Preserve the registered lookup value when changing catalog metadata.

    /// <summary>Stable catalog identifier for Kernel Pump.</summary>
    public const string KernelPumpMatheuristic = // Catalog family: Matheuristics and exact-repair integration. Factory mode: direct.
        "kernel-pump-assuncao-urrutia-santos-2026"; // Preserve the registered lookup value when changing catalog metadata.
} // Each key denotes one catalog entry independently of its construction path.
