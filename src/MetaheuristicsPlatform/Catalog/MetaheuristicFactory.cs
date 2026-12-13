using System.Collections.Concurrent; // Bring the System.Collections.Concurrent contracts into scope for this file.

namespace MetaheuristicsPlatform.Catalog; // Keep the following types in the MetaheuristicsPlatform.Catalog namespace.

/// <summary>
/// Stable-ID factory with typed creation and explicit composition registration.
/// </summary>
/// <remarks>
/// Parameterless built-in algorithms are discovered inside the current assembly by
/// their stable public IDs. Algorithms requiring domain components, such as generic
/// Simulated Annealing neighborhoods/moves, are registered explicitly with the same ID.
/// This preserves strong typing instead of returning a weak common object API.
/// </remarks>
public static class MetaheuristicFactory // Keep the state and operations for MetaheuristicFactory together.
{ // Keep the implementation and owned state for MetaheuristicFactory within this type.
    private static readonly ConcurrentDictionary<string, Func<object>> // Keep the registrations as state owned by this type.
        Registrations = // Supply the initializer used before this value is subsequently accessed.
        new(StringComparer.Ordinal); // Construct the value used for registrations before invoking its consumers.

    static MetaheuristicFactory() // Initialize a MetaheuristicFactory with the state supplied by its caller.
    { // Establish the initial state of MetaheuristicFactory.
        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ParticleSwarm, // Use MetaheuristicAlgorithmIds's particle swarm as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.PSO.ParticleSwarmOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ArtificialBeeColony, // Use MetaheuristicAlgorithmIds's artificial bee colony as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.ArtificialBeeColony.ArtificialBeeColonyOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Firefly, // Use MetaheuristicAlgorithmIds's firefly as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Firefly.FireflyOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.
        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.HarmonySearch, // Use MetaheuristicAlgorithmIds's harmony search as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.HarmonySearchOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.
        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ImprovedHarmonySearch, // Use MetaheuristicAlgorithmIds's improved harmony search as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.ImprovedHarmonySearchOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.
        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.GlobalBestHarmonySearch, // Use MetaheuristicAlgorithmIds's global best harmony search as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.GlobalBestHarmonySearchOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.
        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.SelfAdaptiveGlobalBestHarmonySearch, // Use MetaheuristicAlgorithmIds's self adaptive global best harmony search as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.SelfAdaptiveGlobalBestHarmonySearchOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.
        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.NovelGlobalHarmonySearch, // Use MetaheuristicAlgorithmIds's novel global harmony search as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.NovelGlobalHarmonySearchOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.
        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ParameterSettingFreeHarmonySearch, // Use MetaheuristicAlgorithmIds's parameter setting free harmony search as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.ParameterSettingFreeHarmonySearchOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.
        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.AdvancedParameterSettingFreeHarmonySearchIteration, // Use MetaheuristicAlgorithmIds's advanced parameter setting free harmony search iteration as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.AdvancedParameterSettingFreeHarmonySearchIterationOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.
        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.AdvancedParameterSettingFreeHarmonySearchObject, // Use MetaheuristicAlgorithmIds's advanced parameter setting free harmony search object as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.AdvancedParameterSettingFreeHarmonySearchObjectOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.DifferentialHarmonySearch, // Use MetaheuristicAlgorithmIds's differential harmony search as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.DifferentialHarmonySearchOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ExploratoryHarmonySearch, // Use MetaheuristicAlgorithmIds's exploratory harmony search as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.ExploratoryHarmonySearchOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ImprovedHarmonySearchDifferentialMutation, // Use MetaheuristicAlgorithmIds's improved harmony search differential mutation as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.ImprovedHarmonySearchDifferentialMutationOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.NovelSelfAdaptiveHarmonySearch, // Use MetaheuristicAlgorithmIds's novel self adaptive harmony search as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.NovelSelfAdaptiveHarmonySearchOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.AdaptiveHarmonySearchDifferentialEvolution, // Use MetaheuristicAlgorithmIds's adaptive harmony search differential evolution as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.AdaptiveHarmonySearchDifferentialEvolutionOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.CmaEs, // Use MetaheuristicAlgorithmIds's cma es as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.CMAES.CmaEsOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ActiveCmaEs, // Use MetaheuristicAlgorithmIds's active cma es as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.CMAES.ActiveCmaEsOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.SeparableCmaEs, // Use MetaheuristicAlgorithmIds's separable cma es as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.CMAES.SeparableCmaEsOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.IpopCmaEs, // Use MetaheuristicAlgorithmIds's ipop cma es as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.CMAES.IpopCmaEsOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.BipopCmaEs, // Use MetaheuristicAlgorithmIds's bipop cma es as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.CMAES.BipopCmaEsOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ContinuousCrossEntropy, // Use MetaheuristicAlgorithmIds's continuous cross entropy as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.CrossEntropy.ContinuousCrossEntropyOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.DifferentialEvolution, // Use MetaheuristicAlgorithmIds's differential evolution as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.DE.DifferentialEvolutionOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Jde, // Use MetaheuristicAlgorithmIds's jde as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.DE.Adaptive.SelfAdaptiveDifferentialEvolutionOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Jade, // Use MetaheuristicAlgorithmIds's jade as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.DE.Adaptive.JadeOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Shade, // Use MetaheuristicAlgorithmIds's shade as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.DE.Adaptive.ShadeOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.LShade, // Use MetaheuristicAlgorithmIds's lshade as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.DE.Adaptive.LShadeOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.BiogeographyBasedOptimization, // Use MetaheuristicAlgorithmIds's biogeography based optimization as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.BiogeographyBasedOptimization.BiogeographyBasedOptimizationOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.CuckooSearch, // Use MetaheuristicAlgorithmIds's cuckoo search as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.CuckooSearch.CuckooSearchOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.BatAlgorithm, // Use MetaheuristicAlgorithmIds's bat algorithm as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.BatAlgorithm.BatAlgorithmOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.FlowerPollinationAlgorithm, // Use MetaheuristicAlgorithmIds's flower pollination algorithm as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.FlowerPollination.FlowerPollinationOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.GreyWolfOptimizer, // Use MetaheuristicAlgorithmIds's grey wolf optimizer as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.GreyWolf.GreyWolfOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.MothFlameOptimization, // Use MetaheuristicAlgorithmIds's moth flame optimization as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.MothFlame.MothFlameOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.WhaleOptimizationAlgorithm, // Use MetaheuristicAlgorithmIds's whale optimization algorithm as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.WhaleOptimization.WhaleOptimizationAlgorithmOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.SineCosineAlgorithm, // Use MetaheuristicAlgorithmIds's sine cosine algorithm as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.SineCosine.SineCosineAlgorithmOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.SalpSwarmAlgorithm, // Use MetaheuristicAlgorithmIds's salp swarm algorithm as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.SalpSwarm.SalpSwarmAlgorithmOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.HarrisHawksOptimization, // Use MetaheuristicAlgorithmIds's harris hawks optimization as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.HarrisHawks.HarrisHawksOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.BigBangBigCrunch, // Use MetaheuristicAlgorithmIds's big bang big crunch as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.BigBangBigCrunch.BigBangBigCrunchOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.GravitationalSearch, // Use MetaheuristicAlgorithmIds's gravitational search as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.GravitationalSearch.GravitationalSearchOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.TeachingLearningBasedOptimization, // Use MetaheuristicAlgorithmIds's teaching learning based optimization as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.TeachingLearningBasedOptimization.TeachingLearningBasedOptimizationOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.CrowSearch, // Use MetaheuristicAlgorithmIds's crow search as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.CrowSearch.CrowSearchOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Jaya, // Use MetaheuristicAlgorithmIds's jaya as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Jaya.JayaOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ImperialistCompetitiveAlgorithm, // Use MetaheuristicAlgorithmIds's imperialist competitive algorithm as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.ImperialistCompetitiveAlgorithm.ImperialistCompetitiveAlgorithmOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.BlackHoleAlgorithm, // Use MetaheuristicAlgorithmIds's black hole algorithm as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.BlackHole.BlackHoleOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.SymbioticOrganismsSearch, // Use MetaheuristicAlgorithmIds's symbiotic organisms search as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.SymbioticOrganismsSearch.SymbioticOrganismsSearchOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.MultiVerseOptimizer, // Use MetaheuristicAlgorithmIds's multi verse optimizer as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.MultiVerseOptimizer.MultiVerseOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.EquilibriumOptimizer, // Use MetaheuristicAlgorithmIds's equilibrium optimizer as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.EquilibriumOptimizer.EquilibriumOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.InertiaWeightParticleSwarm, // Use MetaheuristicAlgorithmIds's inertia weight particle swarm as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.PSO.Scientific.InertiaWeightParticleSwarmOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ConstrictionParticleSwarm, // Use MetaheuristicAlgorithmIds's constriction particle swarm as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.PSO.Scientific.ConstrictionParticleSwarmOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.BareBonesParticleSwarm, // Use MetaheuristicAlgorithmIds's bare bones particle swarm as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.PSO.BareBones.BareBonesParticleSwarmOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.FullyInformedParticleSwarm, // Use MetaheuristicAlgorithmIds's fully informed particle swarm as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.PSO.Scientific.FullyInformedParticleSwarmOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ComprehensiveLearningParticleSwarm, // Use MetaheuristicAlgorithmIds's comprehensive learning particle swarm as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.PSO.ComprehensiveLearning.ComprehensiveLearningParticleSwarmOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.CooperativeParticleSwarm, // Use MetaheuristicAlgorithmIds's cooperative particle swarm as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.PSO.Cooperative.CooperativeParticleSwarmOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.StandardParticleSwarm2007, // Use MetaheuristicAlgorithmIds's standard particle swarm2007 as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.PSO.Standard2007.StandardPso2007Optimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.SpeciesBasedParticleSwarm, // Use MetaheuristicAlgorithmIds's species based particle swarm as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.PSO.Speciation.SpeciesBasedParticleSwarmOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.NsgaII, // Use MetaheuristicAlgorithmIds's nsga ii as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaII.NsgaIIOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Paes, // Use MetaheuristicAlgorithmIds's paes as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Paes.PaesOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.PesaII, // Use MetaheuristicAlgorithmIds's pesa ii as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multiobjective.PesaII.PesaIIOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Ibea, // Use MetaheuristicAlgorithmIds's ibea as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Ibea.IbeaOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Moead, // Use MetaheuristicAlgorithmIds's moead as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Moead.MoeadOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Mopso, // Use MetaheuristicAlgorithmIds's mopso as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Mopso.MopsoOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Smpso, // Use MetaheuristicAlgorithmIds's smpso as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Smpso.SmpsoOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.NsgaIII, // Use MetaheuristicAlgorithmIds's nsga iii as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaIII.NsgaIIIOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.SmsEmoa, // Use MetaheuristicAlgorithmIds's sms emoa as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multiobjective.SmsEmoa.SmsEmoaOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Rvea, // Use MetaheuristicAlgorithmIds's rvea as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Rvea.RveaOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Spea, // Use MetaheuristicAlgorithmIds's spea as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Spea.SpeaOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Spea2, // Use MetaheuristicAlgorithmIds's spea2 as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Spea2.Spea2Optimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Nsga, // Use MetaheuristicAlgorithmIds's nsga as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Nsga.NsgaOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Grea, // Use MetaheuristicAlgorithmIds's grea as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Grea.GreaOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.MoCmaEs, // Use MetaheuristicAlgorithmIds's mo cma es as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multiobjective.MoCmaEs.MoCmaEsOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.MoeadDe, // Use MetaheuristicAlgorithmIds's moead de as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multiobjective.MoeadDe.MoeadDeOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Hype, // Use MetaheuristicAlgorithmIds's hype as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Hype.HypeOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.TwoArch2, // Use MetaheuristicAlgorithmIds's two arch2 as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multiobjective.TwoArch2.TwoArch2Optimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Moeadd, // Use MetaheuristicAlgorithmIds's moeadd as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Moeadd.MoeaddOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ThetaDea, // Use MetaheuristicAlgorithmIds's theta dea as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multiobjective.ThetaDea.ThetaDeaOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Knea, // Use MetaheuristicAlgorithmIds's knea as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Knea.KneaOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Vaea, // Use MetaheuristicAlgorithmIds's vaea as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Vaea.VaeaOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.DebConstraintGa, // Use MetaheuristicAlgorithmIds's deb constraint ga as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Constraints.DebConstraintGa.DebConstraintGaOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.StochasticRankingEs, // Use MetaheuristicAlgorithmIds's stochastic ranking es as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Constraints.StochasticRankingEs.StochasticRankingEsOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.DominanceTournamentGa, // Use MetaheuristicAlgorithmIds's dominance tournament ga as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Constraints.DominanceTournamentGa.DominanceTournamentGaOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.JoinesHouckPenaltyGa, // Use MetaheuristicAlgorithmIds's joines houck penalty ga as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Constraints.JoinesHouckPenaltyGa.JoinesHouckPenaltyGaOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.HomaifarPenaltyGa, // Use MetaheuristicAlgorithmIds's homaifar penalty ga as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Constraints.HomaifarPenaltyGa.HomaifarPenaltyGaOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.AdaptivePenaltyGa, // Use MetaheuristicAlgorithmIds's adaptive penalty ga as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Constraints.AdaptivePenaltyGa.AdaptivePenaltyGaOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.TessemaYenPenaltyGa, // Use MetaheuristicAlgorithmIds's tessema yen penalty ga as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Constraints.TessemaYenPenaltyGa.TessemaYenPenaltyGaOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.EpsilonConstrainedDe, // Use MetaheuristicAlgorithmIds's epsilon constrained de as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Constraints.EpsilonConstrainedDe.EpsilonConstrainedDeOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.GenocopIII, // Use MetaheuristicAlgorithmIds's genocop iii as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Constraints.GenocopIII.GenocopIIIOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.HomomorphousMappingEa, // Use MetaheuristicAlgorithmIds's homomorphous mapping ea as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Constraints.HomomorphousMappingEa.HomomorphousMappingEaOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.EnsembleConstraintHandling, // Use MetaheuristicAlgorithmIds's ensemble constraint handling as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Constraints.EnsembleConstraintHandling.EnsembleConstraintHandlingOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.InfeasibilityDrivenEa, // Use MetaheuristicAlgorithmIds's infeasibility driven ea as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Constraints.InfeasibilityDrivenEa.InfeasibilityDrivenEaOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ClearingGa, // Use MetaheuristicAlgorithmIds's clearing ga as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multimodal.ClearingGa.ClearingGaOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.SpeciesConservingGa, // Use MetaheuristicAlgorithmIds's species conserving ga as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multimodal.SpeciesConservingGa.SpeciesConservingGaOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.CrowdingDe, // Use MetaheuristicAlgorithmIds's crowding de as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multimodal.CrowdingDe.CrowdingDeOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.SpeciesBasedPso, // Use MetaheuristicAlgorithmIds's species based pso as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multimodal.SpeciesBasedPso.SpeciesBasedPsoOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.VectorNichePso, // Use MetaheuristicAlgorithmIds's vector niche pso as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multimodal.VectorNichePso.VectorNichePsoOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.AdaptiveNichingPso, // Use MetaheuristicAlgorithmIds's adaptive niching pso as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multimodal.AdaptiveNichingPso.AdaptiveNichingPsoOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.NeighborhoodMutationDe, // Use MetaheuristicAlgorithmIds's neighborhood mutation de as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multimodal.NeighborhoodMutationDe.NeighborhoodMutationDeOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.LocallyInformedPso, // Use MetaheuristicAlgorithmIds's locally informed pso as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multimodal.LocallyInformedPso.LocallyInformedPsoOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.BiobjectiveMultimodalEa, // Use MetaheuristicAlgorithmIds's biobjective multimodal ea as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multimodal.BiobjectiveMultimodalEa.BiobjectiveMultimodalEaOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.DynamicNicheSharingGa, // Use MetaheuristicAlgorithmIds's dynamic niche sharing ga as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multimodal.DynamicNicheSharingGa.DynamicNicheSharingGaOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.FuzzyClusteringNichingGa, // Use MetaheuristicAlgorithmIds's fuzzy clustering niching ga as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multimodal.FuzzyClusteringNichingGa.FuzzyClusteringNichingGaOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.AdaptiveRestrictedTournamentGa, // Use MetaheuristicAlgorithmIds's adaptive restricted tournament ga as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Multimodal.AdaptiveRestrictedTournamentGa.AdaptiveRestrictedTournamentGaOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.TabuSearchHyperHeuristic, // Use MetaheuristicAlgorithmIds's tabu search hyper heuristic as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.TabuSearchHyperHeuristic.TabuSearchHyperHeuristicOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.CaseBasedHyperHeuristic, // Use MetaheuristicAlgorithmIds's case based hyper heuristic as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.CaseBasedHyperHeuristic.CaseBasedHyperHeuristicOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.GraphBasedHyperHeuristic, // Use MetaheuristicAlgorithmIds's graph based hyper heuristic as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.GraphBasedHyperHeuristic.GraphBasedHyperHeuristicOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.LateAcceptanceHyperHeuristic, // Use MetaheuristicAlgorithmIds's late acceptance hyper heuristic as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.LateAcceptanceHyperHeuristic.LateAcceptanceHyperHeuristicOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.DynamicMabHyperHeuristic, // Use MetaheuristicAlgorithmIds's dynamic mab hyper heuristic as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.DynamicMabHyperHeuristic.DynamicMabHyperHeuristicOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ExtremeValueMabHyperHeuristic, // Use MetaheuristicAlgorithmIds's extreme value mab hyper heuristic as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.ExtremeValueMabHyperHeuristic.ExtremeValueMabHyperHeuristicOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.BanditAosHyperHeuristic, // Use MetaheuristicAlgorithmIds's bandit aos hyper heuristic as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.BanditAosHyperHeuristic.BanditAosHyperHeuristicOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.FrrmabHyperHeuristic, // Use MetaheuristicAlgorithmIds's frrmab hyper heuristic as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.FrrmabHyperHeuristic.FrrmabHyperHeuristicOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ReinforcementLearningGreatDelugeHyperHeuristic, // Use MetaheuristicAlgorithmIds's reinforcement learning great deluge hyper heuristic as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.ReinforcementLearningGreatDelugeHyperHeuristic.ReinforcementLearningGreatDelugeHyperHeuristicOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.IlsBanditHyperHeuristic, // Use MetaheuristicAlgorithmIds's ils bandit hyper heuristic as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.IlsBanditHyperHeuristic.IlsBanditHyperHeuristicOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.LateAcceptanceCrossDomainHyperHeuristic, // Use MetaheuristicAlgorithmIds's late acceptance cross domain hyper heuristic as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.LateAcceptanceCrossDomainHyperHeuristic.LateAcceptanceCrossDomainHyperHeuristicOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.FuzzyAdaptiveLateAcceptanceHyperHeuristic, // Use MetaheuristicAlgorithmIds's fuzzy adaptive late acceptance hyper heuristic as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.FuzzyAdaptiveLateAcceptanceHyperHeuristic.FuzzyAdaptiveLateAcceptanceHyperHeuristicOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.LocalBranchingMatheuristic, // Use MetaheuristicAlgorithmIds's local branching matheuristic as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Matheuristics.LocalBranching.LocalBranchingMatheuristicOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.RinsMatheuristic, // Use MetaheuristicAlgorithmIds's rins matheuristic as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Matheuristics.RINS.RinsMatheuristicOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.FeasibilityPumpMatheuristic, // Use MetaheuristicAlgorithmIds's feasibility pump matheuristic as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Matheuristics.FeasibilityPump.FeasibilityPumpMatheuristicOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.GeneralMipFeasibilityPump, // Use MetaheuristicAlgorithmIds's general mip feasibility pump as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Matheuristics.GeneralFeasibilityPump.GeneralMipFeasibilityPumpOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ImprovedFeasibilityPump, // Use MetaheuristicAlgorithmIds's improved feasibility pump as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Matheuristics.ImprovedFeasibilityPump.ImprovedFeasibilityPumpOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.DinsMatheuristic, // Use MetaheuristicAlgorithmIds's dins matheuristic as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Matheuristics.DINS.DinsMatheuristicOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.KernelSearchMatheuristic, // Use MetaheuristicAlgorithmIds's kernel search matheuristic as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Matheuristics.KernelSearch.KernelSearchMatheuristicOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.MipAdaptiveLargeNeighborhoodSearch, // Use MetaheuristicAlgorithmIds's mip adaptive large neighborhood search as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Matheuristics.MipAdaptiveLns.MipAdaptiveLargeNeighborhoodSearchOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.RensMatheuristic, // Use MetaheuristicAlgorithmIds's rens matheuristic as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Matheuristics.RENS.RensMatheuristicOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ProximitySearchMatheuristic, // Use MetaheuristicAlgorithmIds's proximity search matheuristic as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Matheuristics.ProximitySearch.ProximitySearchMatheuristicOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.CmsaMatheuristic, // Use MetaheuristicAlgorithmIds's cmsa matheuristic as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Matheuristics.CMSA.CmsaMatheuristicOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.KernelPumpMatheuristic, // Use MetaheuristicAlgorithmIds's kernel pump matheuristic as an input to RegisterAssemblyType.
            "MetaheuristicsPlatform.Algorithms.Matheuristics.KernelPump.KernelPumpMatheuristicOptimizer"); // Supply the literal text used by RegisterAssemblyType on this path.
    } // Complete MetaheuristicFactory construction after its initialization steps.

    /// <summary>Identifiers currently registered in the factory.</summary>
    public static IReadOnlyCollection<string> RegisteredIds => // Expose the registered ids through this member.
        Registrations.Keys // Resolve the value returned as the registered ids.
            .OrderBy(static id => id, StringComparer.Ordinal) // Apply the stated ordering key to the sequence.
            .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

    /// <summary>Associates an algorithm identifier with a factory and honors the replacement flag.</summary>
    /// <typeparam name="TAlgorithm">The type produced by the registered factory.</typeparam>
    /// <param name="id">Stable identifier to look up.</param>
    /// <param name="factory">The function invoked to create an algorithm instance.</param>
    /// <param name="replace">Whether an existing factory registration may be replaced.</param>
    public static void Register<TAlgorithm>( // Associates an algorithm identifier with a factory and honors the replacement flag.
        string id, // Stable identifier to look up.
        Func<TAlgorithm> factory, // The function invoked to create an algorithm instance.
        bool replace = false) // Whether an existing factory registration may be replaced.
        where TAlgorithm : class // Require TAlgorithm to satisfy the operations used by this generic implementation.
    { // Limit intermediate state for Register to the current operation.
        ArgumentException.ThrowIfNullOrWhiteSpace(id); // Apply the ThrowIfNullOrWhiteSpace guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(factory); // Apply the ThrowIfNull guard before using the current inputs.

        _ = MetaheuristicCatalog.GetRequired(id); // Replace the  with the value returned by GetRequired.

        Func<object> boxedFactory = // Keep the boxed factory local to the operation that uses it below.
            () => factory(); // Provide the initial value for the boxed factory.

        if (replace) // Use the replace flag to select this path.
        { // Keep the work that depends on this condition within the guarded path.
            Registrations[id] = // Store this step's value in the selected entry of Registrations.
                boxedFactory; // Store the updated value for later work in this operation.

            return; // Exit this path before performing the remaining work of the operation.
        } // Rejoin the enclosing operation after handling this condition.

        if (!Registrations.TryAdd( // Reject the invalid input or state before the remaining operation can use it.
                id, // Supply id as input 1 to TryAdd.
                boxedFactory)) // Supply boxedFactory as input 2 to TryAdd.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                $"A factory is already registered for algorithm id '{id}'."); // Report the diagnostic that identifies why this path cannot proceed.
        } // Continue into the operation only when the guard permits it.
    } // Return control to the caller after Register completes.

    /// <summary>Instantiates the optimizer associated with the catalog identifier.</summary>
    /// <typeparam name="TAlgorithm">The type produced by the registered factory.</typeparam>
    /// <param name="id">Stable identifier to look up.</param>
    /// <returns>The instance produced by the registered factory.</returns>
    public static TAlgorithm Create<TAlgorithm>( // Instantiates the optimizer associated with the catalog identifier.
        string id) // Stable identifier to look up.
        where TAlgorithm : class // Require TAlgorithm to satisfy the operations used by this generic implementation.
    { // Prepare the inputs and configuration assembled by Create.
        ArgumentException.ThrowIfNullOrWhiteSpace(id); // Apply the ThrowIfNullOrWhiteSpace guard before using the current inputs.

        MetaheuristicCatalogEntry metadata = // Keep the metadata local to the operation that uses it below.
            MetaheuristicCatalog.GetRequired(id); // Use the result of GetRequired as the metadata for subsequent work.

        if (!Registrations.TryGetValue( // Handle the case rejected by the predicate.
                id, // Supply id as input 1 to TryGetValue.
                out Func<object>? factory)) // Receive the factory produced by TryGetValue in this scope.
        { // Keep the work that depends on this condition within the guarded path.
            string compositionHint = // Keep the composition hint local to the operation that uses it below.
                metadata.RequiresComposition // Resolve composition hint using the condition that selects the appropriate value.
                    ? " Register a typed factory after supplying the required neighborhood/move/domain components." // Use this value when the preceding condition holds.
                    : string.Empty; // Use this alternative when the preceding condition fails.

            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                $"No runtime factory is registered for algorithm id '{id}'.{compositionHint}"); // Report the diagnostic that identifies why this path cannot proceed.
        } // Rejoin the enclosing operation after handling this condition.

        object instance = // Keep the instance local to the operation that uses it below.
            factory(); // Use the result of factory as the instance for subsequent work.

        if (instance is not TAlgorithm typed) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                $"Algorithm id '{id}' is registered as '{instance.GetType().FullName}', " + // Include this value in the accumulated sum.
                $"which cannot be returned as '{typeof(TAlgorithm).FullName}'."); // Include this value in the accumulated sum.
        } // Continue into the operation only when the guard permits it.

        return typed; // Pass the resulting typed back to the caller.
    } // Finish construction before returning the requested component or value.

    private static void RegisterAssemblyType( // Perform register assembly type using the supplied inputs.
        string id, // Perform register assembly type using the supplied inputs.
        string fullTypeName) // Receive the full type name through the string contract.
    { // Limit intermediate state for RegisterAssemblyType to the current operation.
        Type? type = // Keep the type local to the operation that uses it below.
            typeof(MetaheuristicFactory) // Use the result of GetType as the type for subsequent work.
                .Assembly // Read or invoke the assembly member on the value produced above.
                .GetType( // Read or invoke the get type member on the value produced above.
                    fullTypeName, // Supply fullTypeName as input 1 to GetType.
                    throwOnError: false, // Set the throw on error input explicitly for GetType.
                    ignoreCase: false); // Set the ignore case input explicitly for GetType.

        if (type is null || // Take this branch when any of the stated alternatives holds.
            type.IsAbstract || // Allow this alternative condition to satisfy the check.
            type.GetConstructor(Type.EmptyTypes) is null) // Allow this alternative condition to satisfy the check.
        { // Handle the path where no optional value is available.
            return; // Exit this path before performing the remaining work of the operation.
        } // Keep the missing-value handling separate from the common path.

        Registrations.TryAdd( // Perform the try add operation before continuing with this path.
            id, // Supply id as input 1 to TryAdd.
            () => // Supply a callback that the enclosing operation invokes with its current input.
                Activator.CreateInstance(type) ?? // Use the fallback when the preferred value is absent.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    $"Unable to instantiate '{fullTypeName}'.")); // Apply TryAdd at this point before continuing.
    } // Return control to the caller after RegisterAssemblyType completes.
} // End the scope of the members that make up MetaheuristicFactory.
