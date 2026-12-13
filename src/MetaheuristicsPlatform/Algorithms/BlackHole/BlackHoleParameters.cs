using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
namespace MetaheuristicsPlatform.Algorithms.BlackHole; // Keep the following types in the MetaheuristicsPlatform.Algorithms.BlackHole namespace.
/// <summary>Defines the settings passed to the Black Hole implementation.</summary>
public sealed class BlackHoleParameters : IMetaheuristicParameters { // Defines the settings passed to the Black Hole implementation.
    /// <summary>Configured population size for the search.</summary>
    public int PopulationSize { get; init; }=30; // Configured population size for the search.
    /// <summary>Configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; }=200; // Configured limit on search iterations.
        /// <summary>Validates the parameter set and throws an argument-related exception when invalid.</summary>
        public void Validate(){if(PopulationSize<2)throw new ArgumentOutOfRangeException(nameof(PopulationSize));if(MaximumIterations<=0)throw new ArgumentOutOfRangeException(nameof(MaximumIterations));} } // Validates the parameter set and throws an argument-related exception when invalid.
