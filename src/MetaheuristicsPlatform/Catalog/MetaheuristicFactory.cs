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
{
    private static readonly ConcurrentDictionary<string, Func<object>>
        Registrations =
        new(StringComparer.Ordinal);

    static MetaheuristicFactory()
    {
        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.ParticleSwarm,
            "MetaheuristicsPlatform.Algorithms.PSO.ParticleSwarmOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.ArtificialBeeColony,
            "MetaheuristicsPlatform.Algorithms.ArtificialBeeColony.ArtificialBeeColonyOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.Firefly,
            "MetaheuristicsPlatform.Algorithms.Firefly.FireflyOptimizer");
        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.HarmonySearch,
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.HarmonySearchOptimizer");
        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.ImprovedHarmonySearch,
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.ImprovedHarmonySearchOptimizer");
        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.GlobalBestHarmonySearch,
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.GlobalBestHarmonySearchOptimizer");
        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.SelfAdaptiveGlobalBestHarmonySearch,
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.SelfAdaptiveGlobalBestHarmonySearchOptimizer");
        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.NovelGlobalHarmonySearch,
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.NovelGlobalHarmonySearchOptimizer");
        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.ParameterSettingFreeHarmonySearch,
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.ParameterSettingFreeHarmonySearchOptimizer");
        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.AdvancedParameterSettingFreeHarmonySearchIteration,
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.AdvancedParameterSettingFreeHarmonySearchIterationOptimizer");
        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.AdvancedParameterSettingFreeHarmonySearchObject,
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.AdvancedParameterSettingFreeHarmonySearchObjectOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.DifferentialHarmonySearch,
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.DifferentialHarmonySearchOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.ExploratoryHarmonySearch,
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.ExploratoryHarmonySearchOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.ImprovedHarmonySearchDifferentialMutation,
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.ImprovedHarmonySearchDifferentialMutationOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.NovelSelfAdaptiveHarmonySearch,
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.NovelSelfAdaptiveHarmonySearchOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.AdaptiveHarmonySearchDifferentialEvolution,
            "MetaheuristicsPlatform.Algorithms.HarmonySearch.AdaptiveHarmonySearchDifferentialEvolutionOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.CmaEs,
            "MetaheuristicsPlatform.Algorithms.CMAES.CmaEsOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.ActiveCmaEs,
            "MetaheuristicsPlatform.Algorithms.CMAES.ActiveCmaEsOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.SeparableCmaEs,
            "MetaheuristicsPlatform.Algorithms.CMAES.SeparableCmaEsOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.IpopCmaEs,
            "MetaheuristicsPlatform.Algorithms.CMAES.IpopCmaEsOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.BipopCmaEs,
            "MetaheuristicsPlatform.Algorithms.CMAES.BipopCmaEsOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.ContinuousCrossEntropy,
            "MetaheuristicsPlatform.Algorithms.CrossEntropy.ContinuousCrossEntropyOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.DifferentialEvolution,
            "MetaheuristicsPlatform.Algorithms.DE.DifferentialEvolutionOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.Jde,
            "MetaheuristicsPlatform.Algorithms.DE.Adaptive.SelfAdaptiveDifferentialEvolutionOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.Jade,
            "MetaheuristicsPlatform.Algorithms.DE.Adaptive.JadeOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.Shade,
            "MetaheuristicsPlatform.Algorithms.DE.Adaptive.ShadeOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.LShade,
            "MetaheuristicsPlatform.Algorithms.DE.Adaptive.LShadeOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.BiogeographyBasedOptimization,
            "MetaheuristicsPlatform.Algorithms.BiogeographyBasedOptimization.BiogeographyBasedOptimizationOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.CuckooSearch,
            "MetaheuristicsPlatform.Algorithms.CuckooSearch.CuckooSearchOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.BatAlgorithm,
            "MetaheuristicsPlatform.Algorithms.BatAlgorithm.BatAlgorithmOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.FlowerPollinationAlgorithm,
            "MetaheuristicsPlatform.Algorithms.FlowerPollination.FlowerPollinationOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.GreyWolfOptimizer,
            "MetaheuristicsPlatform.Algorithms.GreyWolf.GreyWolfOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.MothFlameOptimization,
            "MetaheuristicsPlatform.Algorithms.MothFlame.MothFlameOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.WhaleOptimizationAlgorithm,
            "MetaheuristicsPlatform.Algorithms.WhaleOptimization.WhaleOptimizationAlgorithmOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.SineCosineAlgorithm,
            "MetaheuristicsPlatform.Algorithms.SineCosine.SineCosineAlgorithmOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.SalpSwarmAlgorithm,
            "MetaheuristicsPlatform.Algorithms.SalpSwarm.SalpSwarmAlgorithmOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.HarrisHawksOptimization,
            "MetaheuristicsPlatform.Algorithms.HarrisHawks.HarrisHawksOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.BigBangBigCrunch,
            "MetaheuristicsPlatform.Algorithms.BigBangBigCrunch.BigBangBigCrunchOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.GravitationalSearch,
            "MetaheuristicsPlatform.Algorithms.GravitationalSearch.GravitationalSearchOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.TeachingLearningBasedOptimization,
            "MetaheuristicsPlatform.Algorithms.TeachingLearningBasedOptimization.TeachingLearningBasedOptimizationOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.CrowSearch,
            "MetaheuristicsPlatform.Algorithms.CrowSearch.CrowSearchOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.Jaya,
            "MetaheuristicsPlatform.Algorithms.Jaya.JayaOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.ImperialistCompetitiveAlgorithm,
            "MetaheuristicsPlatform.Algorithms.ImperialistCompetitiveAlgorithm.ImperialistCompetitiveAlgorithmOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.BlackHoleAlgorithm,
            "MetaheuristicsPlatform.Algorithms.BlackHole.BlackHoleOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.SymbioticOrganismsSearch,
            "MetaheuristicsPlatform.Algorithms.SymbioticOrganismsSearch.SymbioticOrganismsSearchOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.MultiVerseOptimizer,
            "MetaheuristicsPlatform.Algorithms.MultiVerseOptimizer.MultiVerseOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.EquilibriumOptimizer,
            "MetaheuristicsPlatform.Algorithms.EquilibriumOptimizer.EquilibriumOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.InertiaWeightParticleSwarm,
            "MetaheuristicsPlatform.Algorithms.PSO.Scientific.InertiaWeightParticleSwarmOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.ConstrictionParticleSwarm,
            "MetaheuristicsPlatform.Algorithms.PSO.Scientific.ConstrictionParticleSwarmOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.BareBonesParticleSwarm,
            "MetaheuristicsPlatform.Algorithms.PSO.BareBones.BareBonesParticleSwarmOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.FullyInformedParticleSwarm,
            "MetaheuristicsPlatform.Algorithms.PSO.Scientific.FullyInformedParticleSwarmOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.ComprehensiveLearningParticleSwarm,
            "MetaheuristicsPlatform.Algorithms.PSO.ComprehensiveLearning.ComprehensiveLearningParticleSwarmOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.CooperativeParticleSwarm,
            "MetaheuristicsPlatform.Algorithms.PSO.Cooperative.CooperativeParticleSwarmOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.StandardParticleSwarm2007,
            "MetaheuristicsPlatform.Algorithms.PSO.Standard2007.StandardPso2007Optimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.SpeciesBasedParticleSwarm,
            "MetaheuristicsPlatform.Algorithms.PSO.Speciation.SpeciesBasedParticleSwarmOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.NsgaII,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaII.NsgaIIOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.Paes,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Paes.PaesOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.PesaII,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.PesaII.PesaIIOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.Ibea,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Ibea.IbeaOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.Moead,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Moead.MoeadOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.Mopso,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Mopso.MopsoOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.Smpso,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Smpso.SmpsoOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.NsgaIII,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaIII.NsgaIIIOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.SmsEmoa,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.SmsEmoa.SmsEmoaOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.Rvea,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Rvea.RveaOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.Spea,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Spea.SpeaOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.Spea2,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Spea2.Spea2Optimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.Nsga,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Nsga.NsgaOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.Grea,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Grea.GreaOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.MoCmaEs,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.MoCmaEs.MoCmaEsOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.MoeadDe,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.MoeadDe.MoeadDeOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.Hype,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Hype.HypeOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.TwoArch2,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.TwoArch2.TwoArch2Optimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.Moeadd,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Moeadd.MoeaddOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.ThetaDea,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.ThetaDea.ThetaDeaOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.Knea,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Knea.KneaOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.Vaea,
            "MetaheuristicsPlatform.Algorithms.Multiobjective.Vaea.VaeaOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.DebConstraintGa,
            "MetaheuristicsPlatform.Algorithms.Constraints.DebConstraintGa.DebConstraintGaOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.StochasticRankingEs,
            "MetaheuristicsPlatform.Algorithms.Constraints.StochasticRankingEs.StochasticRankingEsOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.DominanceTournamentGa,
            "MetaheuristicsPlatform.Algorithms.Constraints.DominanceTournamentGa.DominanceTournamentGaOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.JoinesHouckPenaltyGa,
            "MetaheuristicsPlatform.Algorithms.Constraints.JoinesHouckPenaltyGa.JoinesHouckPenaltyGaOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.HomaifarPenaltyGa,
            "MetaheuristicsPlatform.Algorithms.Constraints.HomaifarPenaltyGa.HomaifarPenaltyGaOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.AdaptivePenaltyGa,
            "MetaheuristicsPlatform.Algorithms.Constraints.AdaptivePenaltyGa.AdaptivePenaltyGaOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.TessemaYenPenaltyGa,
            "MetaheuristicsPlatform.Algorithms.Constraints.TessemaYenPenaltyGa.TessemaYenPenaltyGaOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.EpsilonConstrainedDe,
            "MetaheuristicsPlatform.Algorithms.Constraints.EpsilonConstrainedDe.EpsilonConstrainedDeOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.GenocopIII,
            "MetaheuristicsPlatform.Algorithms.Constraints.GenocopIII.GenocopIIIOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.HomomorphousMappingEa,
            "MetaheuristicsPlatform.Algorithms.Constraints.HomomorphousMappingEa.HomomorphousMappingEaOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.EnsembleConstraintHandling,
            "MetaheuristicsPlatform.Algorithms.Constraints.EnsembleConstraintHandling.EnsembleConstraintHandlingOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.InfeasibilityDrivenEa,
            "MetaheuristicsPlatform.Algorithms.Constraints.InfeasibilityDrivenEa.InfeasibilityDrivenEaOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.ClearingGa,
            "MetaheuristicsPlatform.Algorithms.Multimodal.ClearingGa.ClearingGaOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.SpeciesConservingGa,
            "MetaheuristicsPlatform.Algorithms.Multimodal.SpeciesConservingGa.SpeciesConservingGaOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.CrowdingDe,
            "MetaheuristicsPlatform.Algorithms.Multimodal.CrowdingDe.CrowdingDeOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.SpeciesBasedPso,
            "MetaheuristicsPlatform.Algorithms.Multimodal.SpeciesBasedPso.SpeciesBasedPsoOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.VectorNichePso,
            "MetaheuristicsPlatform.Algorithms.Multimodal.VectorNichePso.VectorNichePsoOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.AdaptiveNichingPso,
            "MetaheuristicsPlatform.Algorithms.Multimodal.AdaptiveNichingPso.AdaptiveNichingPsoOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.NeighborhoodMutationDe,
            "MetaheuristicsPlatform.Algorithms.Multimodal.NeighborhoodMutationDe.NeighborhoodMutationDeOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.LocallyInformedPso,
            "MetaheuristicsPlatform.Algorithms.Multimodal.LocallyInformedPso.LocallyInformedPsoOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.BiobjectiveMultimodalEa,
            "MetaheuristicsPlatform.Algorithms.Multimodal.BiobjectiveMultimodalEa.BiobjectiveMultimodalEaOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.DynamicNicheSharingGa,
            "MetaheuristicsPlatform.Algorithms.Multimodal.DynamicNicheSharingGa.DynamicNicheSharingGaOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.FuzzyClusteringNichingGa,
            "MetaheuristicsPlatform.Algorithms.Multimodal.FuzzyClusteringNichingGa.FuzzyClusteringNichingGaOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.AdaptiveRestrictedTournamentGa,
            "MetaheuristicsPlatform.Algorithms.Multimodal.AdaptiveRestrictedTournamentGa.AdaptiveRestrictedTournamentGaOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.TabuSearchHyperHeuristic,
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.TabuSearchHyperHeuristic.TabuSearchHyperHeuristicOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.CaseBasedHyperHeuristic,
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.CaseBasedHyperHeuristic.CaseBasedHyperHeuristicOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.GraphBasedHyperHeuristic,
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.GraphBasedHyperHeuristic.GraphBasedHyperHeuristicOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.LateAcceptanceHyperHeuristic,
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.LateAcceptanceHyperHeuristic.LateAcceptanceHyperHeuristicOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.DynamicMabHyperHeuristic,
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.DynamicMabHyperHeuristic.DynamicMabHyperHeuristicOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.ExtremeValueMabHyperHeuristic,
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.ExtremeValueMabHyperHeuristic.ExtremeValueMabHyperHeuristicOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.BanditAosHyperHeuristic,
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.BanditAosHyperHeuristic.BanditAosHyperHeuristicOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.FrrmabHyperHeuristic,
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.FrrmabHyperHeuristic.FrrmabHyperHeuristicOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.ReinforcementLearningGreatDelugeHyperHeuristic,
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.ReinforcementLearningGreatDelugeHyperHeuristic.ReinforcementLearningGreatDelugeHyperHeuristicOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.IlsBanditHyperHeuristic,
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.IlsBanditHyperHeuristic.IlsBanditHyperHeuristicOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.LateAcceptanceCrossDomainHyperHeuristic,
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.LateAcceptanceCrossDomainHyperHeuristic.LateAcceptanceCrossDomainHyperHeuristicOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.FuzzyAdaptiveLateAcceptanceHyperHeuristic,
            "MetaheuristicsPlatform.Algorithms.HyperHeuristics.FuzzyAdaptiveLateAcceptanceHyperHeuristic.FuzzyAdaptiveLateAcceptanceHyperHeuristicOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.LocalBranchingMatheuristic,
            "MetaheuristicsPlatform.Algorithms.Matheuristics.LocalBranching.LocalBranchingMatheuristicOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.RinsMatheuristic,
            "MetaheuristicsPlatform.Algorithms.Matheuristics.RINS.RinsMatheuristicOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.FeasibilityPumpMatheuristic,
            "MetaheuristicsPlatform.Algorithms.Matheuristics.FeasibilityPump.FeasibilityPumpMatheuristicOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.GeneralMipFeasibilityPump,
            "MetaheuristicsPlatform.Algorithms.Matheuristics.GeneralFeasibilityPump.GeneralMipFeasibilityPumpOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.ImprovedFeasibilityPump,
            "MetaheuristicsPlatform.Algorithms.Matheuristics.ImprovedFeasibilityPump.ImprovedFeasibilityPumpOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.DinsMatheuristic,
            "MetaheuristicsPlatform.Algorithms.Matheuristics.DINS.DinsMatheuristicOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.KernelSearchMatheuristic,
            "MetaheuristicsPlatform.Algorithms.Matheuristics.KernelSearch.KernelSearchMatheuristicOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.MipAdaptiveLargeNeighborhoodSearch,
            "MetaheuristicsPlatform.Algorithms.Matheuristics.MipAdaptiveLns.MipAdaptiveLargeNeighborhoodSearchOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.RensMatheuristic,
            "MetaheuristicsPlatform.Algorithms.Matheuristics.RENS.RensMatheuristicOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.ProximitySearchMatheuristic,
            "MetaheuristicsPlatform.Algorithms.Matheuristics.ProximitySearch.ProximitySearchMatheuristicOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.CmsaMatheuristic,
            "MetaheuristicsPlatform.Algorithms.Matheuristics.CMSA.CmsaMatheuristicOptimizer");

        RegisterAssemblyType(
            MetaheuristicAlgorithmIds.KernelPumpMatheuristic,
            "MetaheuristicsPlatform.Algorithms.Matheuristics.KernelPump.KernelPumpMatheuristicOptimizer");
    }

    /// <summary>Identifiers currently registered in the factory.</summary>
    public static IReadOnlyCollection<string> RegisteredIds =>
        Registrations.Keys
            .OrderBy(static id => id, StringComparer.Ordinal)
            .ToArray();

    /// <summary>Associates an algorithm identifier with a factory and honors the replacement flag.</summary>
    /// <typeparam name="TAlgorithm">The type produced by the registered factory.</typeparam>
    /// <param name="id">Stable identifier to look up.</param>
    /// <param name="factory">The function invoked to create an algorithm instance.</param>
    /// <param name="replace">Whether an existing factory registration may be replaced.</param>
    public static void Register<TAlgorithm>(
        string id,
        Func<TAlgorithm> factory,
        bool replace = false)
        where TAlgorithm : class
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentNullException.ThrowIfNull(factory);

        _ = MetaheuristicCatalog.GetRequired(id);

        Func<object> boxedFactory =
            () => factory();

        if (replace)
        {
            Registrations[id] =
                boxedFactory;

            return;
        }

        if (!Registrations.TryAdd(
                id,
                boxedFactory))
        {
            throw new InvalidOperationException(
                $"A factory is already registered for algorithm id '{id}'.");
        }
    }

    /// <summary>Instantiates the optimizer associated with the catalog identifier.</summary>
    /// <typeparam name="TAlgorithm">The type produced by the registered factory.</typeparam>
    /// <param name="id">Stable identifier to look up.</param>
    /// <returns>The instance produced by the registered factory.</returns>
    public static TAlgorithm Create<TAlgorithm>(
        string id)
        where TAlgorithm : class
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        MetaheuristicCatalogEntry metadata =
            MetaheuristicCatalog.GetRequired(id);

        if (!Registrations.TryGetValue(
                id,
                out Func<object>? factory))
        {
            string compositionHint =
                metadata.RequiresComposition
                    ? " Register a typed factory after supplying the required neighborhood/move/domain components."
                    : string.Empty;

            throw new InvalidOperationException(
                $"No runtime factory is registered for algorithm id '{id}'.{compositionHint}");
        }

        object instance =
            factory();

        if (instance is not TAlgorithm typed)
        {
            throw new InvalidOperationException(
                $"Algorithm id '{id}' is registered as '{instance.GetType().FullName}', " +
                $"which cannot be returned as '{typeof(TAlgorithm).FullName}'.");
        }

        return typed;
    }

    private static void RegisterAssemblyType(
        string id,
        string fullTypeName)
    {
        Type? type =
            typeof(MetaheuristicFactory)
                .Assembly
                .GetType(
                    fullTypeName,
                    throwOnError: false,
                    ignoreCase: false);

        if (type is null ||
            type.IsAbstract ||
            type.GetConstructor(Type.EmptyTypes) is null)
        {
            return;
        }

        Registrations.TryAdd(
            id,
            () =>
                Activator.CreateInstance(type) ??
                throw new InvalidOperationException(
                    $"Unable to instantiate '{fullTypeName}'."));
    }
}
