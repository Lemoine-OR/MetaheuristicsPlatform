using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
namespace MetaheuristicsPlatform.Algorithms.Constraints.EnsembleConstraintHandling; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constraints.EnsembleConstraintHandling namespace.
/// <summary>Defines the settings passed to the Ensemble Constraint Handling implementation.</summary>
public sealed class EnsembleConstraintHandlingParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through EnsembleConstraintHandlingParameters.
{ // Keep the implementation and owned state for EnsembleConstraintHandlingParameters within this type.
    /// <summary>Number of constraint-handling policies used by the ensemble.</summary>
    public int PolicyCount { get; init; }=4; // Number of constraint-handling policies used by the ensemble.
    /// <summary>Configured number of candidates assigned to each subpopulation.</summary>
    public int SubpopulationSize { get; init; }=24; // Configured number of candidates assigned to each subpopulation.
    /// <summary>Configured generation limit.</summary>
    public int MaximumGenerations { get; init; }=160; // Configured generation limit.
        /// <summary>Number of generations between subpopulation exchanges.</summary>
        public int ExchangePeriod { get; init; }=10; // Number of generations between subpopulation exchanges.
    /// <summary>Scale applied to the difference vector in differential mutation.</summary>
    public double DifferentialWeight { get; init; }=0.5; // Scale applied to the difference vector in differential mutation.
    /// <summary>Configured probability of attempting crossover.</summary>
    public double CrossoverProbability { get; init; }=0.9; // Configured probability of attempting crossover.
        /// <summary>Fixed coefficient applied to constraint-violation penalties.</summary>
        public double StaticPenalty { get; init; }=100.0; // Fixed coefficient applied to constraint-violation penalties.
        /// <summary>Gets the configured initial epsilon for the search.</summary>
        /// <remarks>The property initializer supplies <c>1.0</c>.</remarks>
        public double InitialEpsilon { get; init; }=1.0; // Gets the configured initial epsilon for the search.
        /// <summary>Validates the parameter set and throws an argument-related exception when invalid.</summary>
        public void Validate(){if(PolicyCount<4)throw new ArgumentOutOfRangeException(nameof(PolicyCount));if(SubpopulationSize<4)throw new ArgumentOutOfRangeException(nameof(SubpopulationSize));if(MaximumGenerations<=0)throw new ArgumentOutOfRangeException(nameof(MaximumGenerations));if(ExchangePeriod<=0)throw new ArgumentOutOfRangeException(nameof(ExchangePeriod));if(!double.IsFinite(DifferentialWeight)||DifferentialWeight<=0.0)throw new ArgumentOutOfRangeException(nameof(DifferentialWeight));if(!double.IsFinite(CrossoverProbability)||CrossoverProbability<0.0||CrossoverProbability>1.0)throw new ArgumentOutOfRangeException(nameof(CrossoverProbability));if(!double.IsFinite(StaticPenalty)||StaticPenalty<=0.0)throw new ArgumentOutOfRangeException(nameof(StaticPenalty));if(!double.IsFinite(InitialEpsilon)||InitialEpsilon<0.0)throw new ArgumentOutOfRangeException(nameof(InitialEpsilon));} } // Validates the parameter set and throws an argument-related exception when invalid.
