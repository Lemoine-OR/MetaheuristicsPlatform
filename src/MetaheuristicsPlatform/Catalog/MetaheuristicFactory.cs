using System.Collections.Concurrent;

namespace MetaheuristicsPlatform.Catalog;

/// <summary>
/// Stable-ID factory with typed creation and explicit composition registration.
/// </summary>
/// <remarks>
/// Parameterless built-in algorithms are discovered inside the current assembly by
/// their stable public IDs. Algorithms requiring domain components, such as generic
/// Simulated Annealing neighborhoods/moves, are registered explicitly with the same ID.
/// This preserves strong typing instead of returning a weak common object API.
/// </remarks>
public static class MetaheuristicFactory
{ // Keep the implementation and owned state for MetaheuristicFactory within this type.
    private static readonly ConcurrentDictionary<string, Func<object>>
        Registrations =
        new(StringComparer.Ordinal); // Construct the value used for registrations before invoking its consumers.

    static MetaheuristicFactory()
    { // Establish the initial state of MetaheuristicFactory.
        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ParticleSwarm,
            "MetaheuristicsPlatform.Algorithms.PSO.ParticleSwarmOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ArtificialBeeColony,
            "MetaheuristicsPlatform.Algorithms.ArtificialBeeColony.ArtificialBeeColonyOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Firefly,
            "MetaheuristicsPlatform.Algorithms.Firefly.FireflyOptimizer");
        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.HarmonySearch,
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.HarmonySearchOptimizer");
        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ImprovedHarmonySearch,
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.ImprovedHarmonySearchOptimizer");
        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.GlobalBestHarmonySearch,
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.GlobalBestHarmonySearchOptimizer");
        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.SelfAdaptiveGlobalBestHarmonySearch,
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.SelfAdaptiveGlobalBestHarmonySearchOptimizer");
        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.NovelGlobalHarmonySearch,
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.NovelGlobalHarmonySearchOptimizer");
        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ParameterSettingFreeHarmonySearch,
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.ParameterSettingFreeHarmonySearchOptimizer");
        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.AdvancedParameterSettingFreeHarmonySearchIteration,
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.AdvancedParameterSettingFreeHarmonySearchIterationOptimizer");
        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.AdvancedParameterSettingFreeHarmonySearchObject,
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.AdvancedParameterSettingFreeHarmonySearchObjectOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.DifferentialHarmonySearch,
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.DifferentialHarmonySearchOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ExploratoryHarmonySearch,
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.ExploratoryHarmonySearchOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ImprovedHarmonySearchDifferentialMutation,
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.ImprovedHarmonySearchDifferentialMutationOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.NovelSelfAdaptiveHarmonySearch,
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.NovelSelfAdaptiveHarmonySearchOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.AdaptiveHarmonySearchDifferentialEvolution,
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.AdaptiveHarmonySearchDifferentialEvolutionOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.CmaEs,
            "MetaheuristicsPlatform.Algorithms.CMAES.CmaEsOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ActiveCmaEs,
            "MetaheuristicsPlatform.Algorithms.CMAES.ActiveCmaEsOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.SeparableCmaEs,
            "MetaheuristicsPlatform.Algorithms.CMAES.SeparableCmaEsOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.IpopCmaEs,
            "MetaheuristicsPlatform.Algorithms.CMAES.IpopCmaEsOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.BipopCmaEs,
            "MetaheuristicsPlatform.Algorithms.CMAES.BipopCmaEsOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ContinuousCrossEntropy,
            "MetaheuristicsPlatform.Algorithms.CrossEntropy.ContinuousCrossEntropyOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.DifferentialEvolution,
            "MetaheuristicsPlatform.Algorithms.DE.DifferentialEvolutionOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Jde,
            "MetaheuristicsPlatform.Algorithms.DE.Adaptive.SelfAdaptiveDifferentialEvolutionOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Jade,
            "MetaheuristicsPlatform.Algorithms.DE.Adaptive.JadeOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Shade,
            "MetaheuristicsPlatform.Algorithms.DE.Adaptive.ShadeOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.LShade,
            "MetaheuristicsPlatform.Algorithms.DE.Adaptive.LShadeOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.BiogeographyBasedOptimization,
            "MetaheuristicsPlatform.Algorithms.BiogeographyBasedOptimization.BiogeographyBasedOptimizationOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.CuckooSearch,
            "MetaheuristicsPlatform.Algorithms.CuckooSearch.CuckooSearchOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.BatAlgorithm,
            "MetaheuristicsPlatform.Algorithms.BatAlgorithm.BatAlgorithmOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.FlowerPollinationAlgorithm,
            "MetaheuristicsPlatform.Algorithms.FlowerPollination.FlowerPollinationOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.GreyWolfOptimizer,
            "MetaheuristicsPlatform.Algorithms.GreyWolf.GreyWolfOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.MothFlameOptimization,
            "MetaheuristicsPlatform.Algorithms.MothFlame.MothFlameOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.WhaleOptimizationAlgorithm,
            "MetaheuristicsPlatform.Algorithms.WhaleOptimization.WhaleOptimizationAlgorithmOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.SineCosineAlgorithm,
            "MetaheuristicsPlatform.Algorithms.SineCosine.SineCosineAlgorithmOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.SalpSwarmAlgorithm,
            "MetaheuristicsPlatform.Algorithms.SalpSwarm.SalpSwarmAlgorithmOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.HarrisHawksOptimization,
            "MetaheuristicsPlatform.Algorithms.HarrisHawks.HarrisHawksOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.BigBangBigCrunch,
            "MetaheuristicsPlatform.Algorithms.BigBangBigCrunch.BigBangBigCrunchOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.GravitationalSearch,
            "MetaheuristicsPlatform.Algorithms.GravitationalSearch.GravitationalSearchOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.TeachingLearningBasedOptimization,
            "MetaheuristicsPlatform.Algorithms.TeachingLearningBasedOptimization.TeachingLearningBasedOptimizationOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.CrowSearch,
            "MetaheuristicsPlatform.Algorithms.CrowSearch.CrowSearchOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Jaya,
            "MetaheuristicsPlatform.Algorithms.Jaya.JayaOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ImperialistCompetitiveAlgorithm,
            "MetaheuristicsPlatform.Algorithms.ImperialistCompetitiveAlgorithm.ImperialistCompetitiveAlgorithmOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.BlackHoleAlgorithm,
            "MetaheuristicsPlatform.Algorithms.BlackHole.BlackHoleOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.SymbioticOrganismsSearch,
            "MetaheuristicsPlatform.Algorithms.SymbioticOrganismsSearch.SymbioticOrganismsSearchOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.MultiVerseOptimizer,
            "MetaheuristicsPlatform.Algorithms.MultiVerseOptimizer.MultiVerseOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.EquilibriumOptimizer,
            "MetaheuristicsPlatform.Algorithms.EquilibriumOptimizer.EquilibriumOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.InertiaWeightParticleSwarm,
            "MetaheuristicsPlatform.Algorithms.PSO.Scientific.InertiaWeightParticleSwarmOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ConstrictionParticleSwarm,
            "MetaheuristicsPlatform.Algorithms.PSO.Scientific.ConstrictionParticleSwarmOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.BareBonesParticleSwarm,
            "MetaheuristicsPlatform.Algorithms.PSO.BareBones.BareBonesParticleSwarmOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.FullyInformedParticleSwarm,
            "MetaheuristicsPlatform.Algorithms.PSO.Scientific.FullyInformedParticleSwarmOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ComprehensiveLearningParticleSwarm,
            "MetaheuristicsPlatform.Algorithms.PSO.ComprehensiveLearning.ComprehensiveLearningParticleSwarmOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.CooperativeParticleSwarm,
            "MetaheuristicsPlatform.Algorithms.PSO.Cooperative.CooperativeParticleSwarmOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.StandardParticleSwarm2007,
            "MetaheuristicsPlatform.Algorithms.PSO.Standard2007.StandardPso2007Optimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.SpeciesBasedParticleSwarm,
            "MetaheuristicsPlatform.Algorithms.PSO.Speciation.SpeciesBasedParticleSwarmOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.NsgaII,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaII.NsgaIIOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Paes,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Paes.PaesOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.PesaII,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.PesaII.PesaIIOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Ibea,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Ibea.IbeaOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Moead,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Moead.MoeadOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Mopso,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Mopso.MopsoOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Smpso,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Smpso.SmpsoOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.NsgaIII,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaIII.NsgaIIIOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.SmsEmoa,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.SmsEmoa.SmsEmoaOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Rvea,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Rvea.RveaOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Spea,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Spea.SpeaOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Spea2,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Spea2.Spea2Optimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Nsga,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Nsga.NsgaOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Grea,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Grea.GreaOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.MoCmaEs,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.MoCmaEs.MoCmaEsOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.MoeadDe,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.MoeadDe.MoeadDeOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Hype,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Hype.HypeOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.TwoArch2,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.TwoArch2.TwoArch2Optimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Moeadd,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Moeadd.MoeaddOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ThetaDea,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.ThetaDea.ThetaDeaOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Knea,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Knea.KneaOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.Vaea,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Vaea.VaeaOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.DebConstraintGa,
            "MetaheuristicsPlatform.Algorithms.Constraints.DebConstraintGa.DebConstraintGaOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.StochasticRankingEs,
            "MetaheuristicsPlatform.Algorithms.Constraints.StochasticRankingEs.StochasticRankingEsOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.DominanceTournamentGa,
            "MetaheuristicsPlatform.Algorithms.Constraints.DominanceTournamentGa.DominanceTournamentGaOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.JoinesHouckPenaltyGa,
            "MetaheuristicsPlatform.Algorithms.Constraints.JoinesHouckPenaltyGa.JoinesHouckPenaltyGaOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.HomaifarPenaltyGa,
            "MetaheuristicsPlatform.Algorithms.Constraints.HomaifarPenaltyGa.HomaifarPenaltyGaOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.AdaptivePenaltyGa,
            "MetaheuristicsPlatform.Algorithms.Constraints.AdaptivePenaltyGa.AdaptivePenaltyGaOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.TessemaYenPenaltyGa,
            "MetaheuristicsPlatform.Algorithms.Constraints.TessemaYenPenaltyGa.TessemaYenPenaltyGaOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.EpsilonConstrainedDe,
            "MetaheuristicsPlatform.Algorithms.Constraints.EpsilonConstrainedDe.EpsilonConstrainedDeOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.GenocopIII,
            "MetaheuristicsPlatform.Algorithms.Constraints.GenocopIII.GenocopIIIOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.HomomorphousMappingEa,
            "MetaheuristicsPlatform.Algorithms.Constraints.HomomorphousMappingEa.HomomorphousMappingEaOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.EnsembleConstraintHandling,
            "MetaheuristicsPlatform.Algorithms.Constraints.EnsembleConstraintHandling.EnsembleConstraintHandlingOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.InfeasibilityDrivenEa,
            "MetaheuristicsPlatform.Algorithms.Constraints.InfeasibilityDrivenEa.InfeasibilityDrivenEaOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ClearingGa,
            "MetaheuristicsPlatform.Algorithms.Multimodal.ClearingGa.ClearingGaOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.SpeciesConservingGa,
            "MetaheuristicsPlatform.Algorithms.Multimodal.SpeciesConservingGa.SpeciesConservingGaOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.CrowdingDe,
            "MetaheuristicsPlatform.Algorithms.Multimodal.CrowdingDe.CrowdingDeOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.SpeciesBasedPso,
            "MetaheuristicsPlatform.Algorithms.Multimodal.SpeciesBasedPso.SpeciesBasedPsoOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.VectorNichePso,
            "MetaheuristicsPlatform.Algorithms.Multimodal.VectorNichePso.VectorNichePsoOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.AdaptiveNichingPso,
            "MetaheuristicsPlatform.Algorithms.Multimodal.AdaptiveNichingPso.AdaptiveNichingPsoOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.NeighborhoodMutationDe,
            "MetaheuristicsPlatform.Algorithms.Multimodal.NeighborhoodMutationDe.NeighborhoodMutationDeOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.LocallyInformedPso,
            "MetaheuristicsPlatform.Algorithms.Multimodal.LocallyInformedPso.LocallyInformedPsoOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.BiobjectiveMultimodalEa,
            "MetaheuristicsPlatform.Algorithms.Multimodal.BiobjectiveMultimodalEa.BiobjectiveMultimodalEaOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.DynamicNicheSharingGa,
            "MetaheuristicsPlatform.Algorithms.Multimodal.DynamicNicheSharingGa.DynamicNicheSharingGaOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.FuzzyClusteringNichingGa,
            "MetaheuristicsPlatform.Algorithms.Multimodal.FuzzyClusteringNichingGa.FuzzyClusteringNichingGaOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.AdaptiveRestrictedTournamentGa,
            "MetaheuristicsPlatform.Algorithms.Multimodal.AdaptiveRestrictedTournamentGa.AdaptiveRestrictedTournamentGaOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.TabuSearchHyperHeuristic,
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.TabuSearchHyperHeuristic.TabuSearchHyperHeuristicOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.CaseBasedHyperHeuristic,
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.CaseBasedHyperHeuristic.CaseBasedHyperHeuristicOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.GraphBasedHyperHeuristic,
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.GraphBasedHyperHeuristic.GraphBasedHyperHeuristicOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.LateAcceptanceHyperHeuristic,
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.LateAcceptanceHyperHeuristic.LateAcceptanceHyperHeuristicOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.DynamicMabHyperHeuristic,
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.DynamicMabHyperHeuristic.DynamicMabHyperHeuristicOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ExtremeValueMabHyperHeuristic,
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.ExtremeValueMabHyperHeuristic.ExtremeValueMabHyperHeuristicOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.BanditAosHyperHeuristic,
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.BanditAosHyperHeuristic.BanditAosHyperHeuristicOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.FrrmabHyperHeuristic,
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.FrrmabHyperHeuristic.FrrmabHyperHeuristicOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ReinforcementLearningGreatDelugeHyperHeuristic,
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.ReinforcementLearningGreatDelugeHyperHeuristic.ReinforcementLearningGreatDelugeHyperHeuristicOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.IlsBanditHyperHeuristic,
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.IlsBanditHyperHeuristic.IlsBanditHyperHeuristicOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.LateAcceptanceCrossDomainHyperHeuristic,
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.LateAcceptanceCrossDomainHyperHeuristic.LateAcceptanceCrossDomainHyperHeuristicOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.FuzzyAdaptiveLateAcceptanceHyperHeuristic,
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.FuzzyAdaptiveLateAcceptanceHyperHeuristic.FuzzyAdaptiveLateAcceptanceHyperHeuristicOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.LocalBranchingMatheuristic,
            "MetaheuristicsPlatform.Algorithms.Matheuristics.LocalBranching.LocalBranchingMatheuristicOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.RinsMatheuristic,
            "MetaheuristicsPlatform.Algorithms.Matheuristics.RINS.RinsMatheuristicOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.FeasibilityPumpMatheuristic,
            "MetaheuristicsPlatform.Algorithms.Matheuristics.FeasibilityPump.FeasibilityPumpMatheuristicOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.GeneralMipFeasibilityPump,
            "MetaheuristicsPlatform.Algorithms.Matheuristics.GeneralFeasibilityPump.GeneralMipFeasibilityPumpOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ImprovedFeasibilityPump,
            "MetaheuristicsPlatform.Algorithms.Matheuristics.ImprovedFeasibilityPump.ImprovedFeasibilityPumpOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.DinsMatheuristic,
            "MetaheuristicsPlatform.Algorithms.Matheuristics.DINS.DinsMatheuristicOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.KernelSearchMatheuristic,
            "MetaheuristicsPlatform.Algorithms.Matheuristics.KernelSearch.KernelSearchMatheuristicOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.MipAdaptiveLargeNeighborhoodSearch,
            "MetaheuristicsPlatform.Algorithms.Matheuristics.MipAdaptiveLns.MipAdaptiveLargeNeighborhoodSearchOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.RensMatheuristic,
            "MetaheuristicsPlatform.Algorithms.Matheuristics.RENS.RensMatheuristicOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.ProximitySearchMatheuristic,
            "MetaheuristicsPlatform.Algorithms.Matheuristics.ProximitySearch.ProximitySearchMatheuristicOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.CmsaMatheuristic,
            "MetaheuristicsPlatform.Algorithms.Matheuristics.CMSA.CmsaMatheuristicOptimizer");

        RegisterAssemblyType( // Bind the catalog entry to an implementation identity.
            MetaheuristicAlgorithmIds.KernelPumpMatheuristic,
            "MetaheuristicsPlatform.Algorithms.Matheuristics.KernelPump.KernelPumpMatheuristicOptimizer");
    } // Complete MetaheuristicFactory construction after its initialization steps.

    /// <summary>Identifiers currently registered in the factory.</summary>
    public static IReadOnlyCollection<string> RegisteredIds =>
        Registrations.Keys
            .OrderBy(static id => id, StringComparer.Ordinal)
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
        where TAlgorithm : class
    { // Limit intermediate state for Register to the current operation.
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentNullException.ThrowIfNull(factory);

        _ = MetaheuristicCatalog.GetRequired(id);

        Func<object> boxedFactory =
            () => factory();

        if (replace)
        {
            Registrations[id] = // Store this step's value in the selected entry of Registrations.
                boxedFactory;

            return; // Exit this path before performing the remaining work of the operation.
        }

        if (!Registrations.TryAdd(
                id,
                boxedFactory))
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                $"A factory is already registered for algorithm id '{id}'.");
        } // Continue into the operation only when the guard permits it.
    } // Return control to the caller after Register completes.

    /// <summary>Instantiates the optimizer associated with the catalog identifier.</summary>
    /// <typeparam name="TAlgorithm">The type produced by the registered factory.</typeparam>
    /// <param name="id">Stable identifier to look up.</param>
    /// <returns>The instance produced by the registered factory.</returns>
    public static TAlgorithm Create<TAlgorithm>( // Instantiates the optimizer associated with the catalog identifier.
        string id) // Stable identifier to look up.
        where TAlgorithm : class
    { // Prepare the inputs and configuration assembled by Create.
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        MetaheuristicCatalogEntry metadata =
            MetaheuristicCatalog.GetRequired(id);

        if (!Registrations.TryGetValue(
                id,
                out Func<object>? factory))
        {
            string compositionHint =
                metadata.RequiresComposition // Resolve composition hint using the condition that selects the appropriate value.
                    ? " Register a typed factory after supplying the required neighborhood/move/domain components."
                    : string.Empty;

            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                $"No runtime factory is registered for algorithm id '{id}'.{compositionHint}");
        }

        object instance =
            factory();

        if (instance is not TAlgorithm typed)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                $"Algorithm id '{id}' is registered as '{instance.GetType().FullName}', " +
                $"which cannot be returned as '{typeof(TAlgorithm).FullName}'.");
        } // Continue into the operation only when the guard permits it.

        return typed; // Pass the resulting typed back to the caller.
    } // Finish construction before returning the requested component or value.

    private static void RegisterAssemblyType(
        string id,
        string fullTypeName)
    { // Limit intermediate state for RegisterAssemblyType to the current operation.
        Type? type =
            typeof(MetaheuristicFactory)
                .Assembly
                .GetType(
                    fullTypeName,
                    throwOnError: false, // Set the throw on error input explicitly for GetType.
                    ignoreCase: false); // Set the ignore case input explicitly for GetType.

        if (type is null ||
            type.IsAbstract ||
            type.GetConstructor(Type.EmptyTypes) is null)
        { // Handle the path where no optional value is available.
            return; // Exit this path before performing the remaining work of the operation.
        } // Keep the missing-value handling separate from the common path.

        Registrations.TryAdd(
            id,
            () =>
                Activator.CreateInstance(type) ??
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    $"Unable to instantiate '{fullTypeName}'."));
    } // Return control to the caller after RegisterAssemblyType completes.
} // End the scope of the members that make up MetaheuristicFactory.
