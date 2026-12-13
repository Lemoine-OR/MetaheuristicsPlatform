using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
namespace MetaheuristicsPlatform.Algorithms.Constraints.GenocopIII; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constraints.GenocopIII namespace.
/// <summary>Defines the settings passed to the Genocop III implementation.</summary>
public sealed class GenocopIIIParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through GenocopIIIParameters.
{ // Keep the implementation and owned state for GenocopIIIParameters within this type.
    /// <summary>Configured population size for the search.</summary>
    public int PopulationSize { get; init; }=60; // Configured population size for the search.
        /// <summary>Number of candidate reference points maintained by the algorithm.</summary>
        public int ReferencePopulationSize { get; init; }=20; // Number of candidate reference points maintained by the algorithm.
        /// <summary>Limit on attempts to generate reference points.</summary>
        public int MaximumReferenceAttempts { get; init; }=5000; // Limit on attempts to generate reference points.
    /// <summary>Configured generation limit.</summary>
    public int MaximumGenerations { get; init; }=150; // Configured generation limit.
        /// <summary>Number of steps configured for the bisection procedure.</summary>
        public int BisectionSteps { get; init; }=30; // Number of steps configured for the bisection procedure.
        /// <summary>Validates the parameter set and throws an argument-related exception when invalid.</summary>
        public void Validate(){if(PopulationSize<4)throw new ArgumentOutOfRangeException(nameof(PopulationSize));if(ReferencePopulationSize<1||ReferencePopulationSize>PopulationSize)throw new ArgumentOutOfRangeException(nameof(ReferencePopulationSize));if(MaximumReferenceAttempts<ReferencePopulationSize)throw new ArgumentOutOfRangeException(nameof(MaximumReferenceAttempts));if(MaximumGenerations<=0)throw new ArgumentOutOfRangeException(nameof(MaximumGenerations));if(BisectionSteps<=0)throw new ArgumentOutOfRangeException(nameof(BisectionSteps));} } // Validates the parameter set and throws an argument-related exception when invalid.
