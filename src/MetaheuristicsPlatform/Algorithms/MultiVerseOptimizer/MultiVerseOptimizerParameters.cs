using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
namespace MetaheuristicsPlatform.Algorithms.MultiVerseOptimizer; // Keep the following types in the MetaheuristicsPlatform.Algorithms.MultiVerseOptimizer namespace.
/// <summary>Defines the settings passed to the Multi Verse Optimizer implementation.</summary>
public sealed class MultiVerseOptimizerParameters : IMetaheuristicParameters { // Defines the settings passed to the Multi Verse Optimizer implementation.
    /// <summary>Configured population size for the search.</summary>
    public int PopulationSize { get; init; }=30; // Configured population size for the search.
    /// <summary>Configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; }=200; // Configured limit on search iterations.
        /// <summary>Lower endpoint of the wormhole-existence probability schedule.</summary>
        public double WormholeExistenceProbabilityMinimum { get; init; }=0.2; // Lower endpoint of the wormhole-existence probability schedule.
        /// <summary>Upper endpoint of the wormhole-existence probability schedule.</summary>
        public double WormholeExistenceProbabilityMaximum { get; init; }=1.0; // Upper endpoint of the wormhole-existence probability schedule.
        /// <summary>Gets the configured exploitation accuracy for the search.</summary>
        /// <remarks>The property initializer supplies <c>6.0</c>.</remarks>
        public double ExploitationAccuracy { get; init; }=6.0; // Gets the configured exploitation accuracy for the search.
        /// <summary>Validates the parameter set and throws an argument-related exception when invalid.</summary>
        public void Validate(){if(PopulationSize<2)throw new ArgumentOutOfRangeException(nameof(PopulationSize));if(MaximumIterations<=0)throw new ArgumentOutOfRangeException(nameof(MaximumIterations));if(!double.IsFinite(WormholeExistenceProbabilityMinimum)||WormholeExistenceProbabilityMinimum<0.0||WormholeExistenceProbabilityMinimum>1.0)throw new ArgumentOutOfRangeException(nameof(WormholeExistenceProbabilityMinimum));if(!double.IsFinite(WormholeExistenceProbabilityMaximum)||WormholeExistenceProbabilityMaximum<WormholeExistenceProbabilityMinimum||WormholeExistenceProbabilityMaximum>1.0)throw new ArgumentOutOfRangeException(nameof(WormholeExistenceProbabilityMaximum));if(!double.IsFinite(ExploitationAccuracy)||ExploitationAccuracy<=0.0)throw new ArgumentOutOfRangeException(nameof(ExploitationAccuracy));} } // Validates the parameter set and throws an argument-related exception when invalid.
