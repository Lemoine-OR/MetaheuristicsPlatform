using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
namespace MetaheuristicsPlatform.Algorithms.Constraints.EpsilonConstrainedDe; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constraints.EpsilonConstrainedDe namespace.
/// <summary>Defines the settings passed to the Epsilon Constrained De implementation.</summary>
public sealed class EpsilonConstrainedDeParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through EpsilonConstrainedDeParameters.
{ // Keep the implementation and owned state for EpsilonConstrainedDeParameters within this type.
    /// <summary>Configured population size for the search.</summary>
    public int PopulationSize { get; init; }=80; // Configured population size for the search.
    /// <summary>Configured generation limit.</summary>
    public int MaximumGenerations { get; init; }=200; // Configured generation limit.
    /// <summary>Scale applied to the difference vector in differential mutation.</summary>
    public double DifferentialWeight { get; init; }=0.5; // Scale applied to the difference vector in differential mutation.
    /// <summary>Configured probability of attempting crossover.</summary>
    public double CrossoverProbability { get; init; }=0.9; // Configured probability of attempting crossover.
        /// <summary>Quantile used to initialize the constraint-violation tolerance.</summary>
        public double InitialEpsilonQuantile { get; init; }=0.2; // Quantile used to initialize the constraint-violation tolerance.
        /// <summary>Number of generations governed by the epsilon-control schedule.</summary>
        public int EpsilonControlGenerations { get; init; }=120; // Number of generations governed by the epsilon-control schedule.
        /// <summary>Exponent shaping the decay of the epsilon tolerance.</summary>
        public double EpsilonExponent { get; init; }=5.0; // Exponent shaping the decay of the epsilon tolerance.
        /// <summary>Validates the parameter set and throws an argument-related exception when invalid.</summary>
        public void Validate(){if(PopulationSize<4)throw new ArgumentOutOfRangeException(nameof(PopulationSize));if(MaximumGenerations<=0)throw new ArgumentOutOfRangeException(nameof(MaximumGenerations));if(!double.IsFinite(DifferentialWeight)||DifferentialWeight<=0.0)throw new ArgumentOutOfRangeException(nameof(DifferentialWeight));if(!double.IsFinite(CrossoverProbability)||CrossoverProbability<0.0||CrossoverProbability>1.0)throw new ArgumentOutOfRangeException(nameof(CrossoverProbability));if(!double.IsFinite(InitialEpsilonQuantile)||InitialEpsilonQuantile<0.0||InitialEpsilonQuantile>1.0)throw new ArgumentOutOfRangeException(nameof(InitialEpsilonQuantile));if(EpsilonControlGenerations<=0)throw new ArgumentOutOfRangeException(nameof(EpsilonControlGenerations));if(!double.IsFinite(EpsilonExponent)||EpsilonExponent<=0.0)throw new ArgumentOutOfRangeException(nameof(EpsilonExponent));} } // Validates the parameter set and throws an argument-related exception when invalid.
