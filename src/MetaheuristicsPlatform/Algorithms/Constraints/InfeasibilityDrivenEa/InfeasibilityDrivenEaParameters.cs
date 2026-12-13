using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
namespace MetaheuristicsPlatform.Algorithms.Constraints.InfeasibilityDrivenEa; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constraints.InfeasibilityDrivenEa namespace.
/// <summary>Defines the settings passed to the Infeasibility Driven Ea implementation.</summary>
public sealed class InfeasibilityDrivenEaParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through InfeasibilityDrivenEaParameters.
{ // Keep the implementation and owned state for InfeasibilityDrivenEaParameters within this type.
    /// <summary>Configured population size for the search.</summary>
    public int PopulationSize { get; init; }=80; // Configured population size for the search.
    /// <summary>Configured generation limit.</summary>
    public int MaximumGenerations { get; init; }=180; // Configured generation limit.
    /// <summary>Scale applied to the difference vector in differential mutation.</summary>
    public double DifferentialWeight { get; init; }=0.5; // Scale applied to the difference vector in differential mutation.
    /// <summary>Configured probability of attempting crossover.</summary>
    public double CrossoverProbability { get; init; }=0.9; // Configured probability of attempting crossover.
        /// <summary>Configured fraction reserved for infeasible candidates.</summary>
        public double InfeasibleFraction { get; init; }=0.2; // Configured fraction reserved for infeasible candidates.
        /// <summary>Validates the parameter set and throws an argument-related exception when invalid.</summary>
        public void Validate(){if(PopulationSize<4)throw new ArgumentOutOfRangeException(nameof(PopulationSize));if(MaximumGenerations<=0)throw new ArgumentOutOfRangeException(nameof(MaximumGenerations));if(!double.IsFinite(DifferentialWeight)||DifferentialWeight<=0.0)throw new ArgumentOutOfRangeException(nameof(DifferentialWeight));if(!double.IsFinite(CrossoverProbability)||CrossoverProbability<0.0||CrossoverProbability>1.0)throw new ArgumentOutOfRangeException(nameof(CrossoverProbability));if(!double.IsFinite(InfeasibleFraction)||InfeasibleFraction<0.0||InfeasibleFraction>=1.0)throw new ArgumentOutOfRangeException(nameof(InfeasibleFraction));} } // Validates the parameter set and throws an argument-related exception when invalid.
