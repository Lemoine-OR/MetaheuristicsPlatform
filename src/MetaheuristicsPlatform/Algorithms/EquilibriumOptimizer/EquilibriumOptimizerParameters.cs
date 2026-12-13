using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
namespace MetaheuristicsPlatform.Algorithms.EquilibriumOptimizer; // Keep the following types in the MetaheuristicsPlatform.Algorithms.EquilibriumOptimizer namespace.
/// <summary>Defines the settings passed to the Equilibrium Optimizer implementation.</summary>
public sealed class EquilibriumOptimizerParameters : IMetaheuristicParameters { // Defines the settings passed to the Equilibrium Optimizer implementation.
    /// <summary>Configured population size for the search.</summary>
    public int PopulationSize { get; init; }=30; // Configured population size for the search.
    /// <summary>Configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; }=200; // Configured limit on search iterations.
        /// <summary>Gets the configured exploration constant for the search.</summary>
        /// <remarks>The property initializer supplies <c>2.0</c>.</remarks>
        public double ExplorationConstant { get; init; }=2.0; // Gets the configured exploration constant for the search.
        /// <summary>Gets the configured exploitation constant for the search.</summary>
        /// <remarks>The property initializer supplies <c>1.0</c>.</remarks>
        public double ExploitationConstant { get; init; }=1.0; // Gets the configured exploitation constant for the search.
        /// <summary>Gets the configured generation probability for the search.</summary>
        /// <remarks>The property initializer supplies <c>0.5</c>.</remarks>
        public double GenerationProbability { get; init; }=0.5; // Gets the configured generation probability for the search.
        /// <summary>Validates the parameter set and throws an argument-related exception when invalid.</summary>
        public void Validate(){if(PopulationSize<4)throw new ArgumentOutOfRangeException(nameof(PopulationSize));if(MaximumIterations<=0)throw new ArgumentOutOfRangeException(nameof(MaximumIterations));if(!double.IsFinite(ExplorationConstant)||ExplorationConstant<=0.0)throw new ArgumentOutOfRangeException(nameof(ExplorationConstant));if(!double.IsFinite(ExploitationConstant)||ExploitationConstant<=0.0)throw new ArgumentOutOfRangeException(nameof(ExploitationConstant));if(!double.IsFinite(GenerationProbability)||GenerationProbability<0.0||GenerationProbability>1.0)throw new ArgumentOutOfRangeException(nameof(GenerationProbability));} } // Validates the parameter set and throws an argument-related exception when invalid.
