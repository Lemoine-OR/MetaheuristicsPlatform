using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch;

/// <summary>Defines the settings passed to the Adaptive Large Neighborhood Search implementation.</summary>
public sealed class AdaptiveLargeNeighborhoodSearchParameters : IMetaheuristicParameters
{ // Keep the implementation and owned state for AdaptiveLargeNeighborhoodSearchParameters within this type.
    /// <summary>Gets the configured destruction size for the search.</summary>
    /// <remarks>The property initializer supplies <c>10</c>.</remarks>
    public int DestructionSize { get; init; } = 10; // Gets the configured destruction size for the search.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 1000; // Expose the iteration budget used by the search loop.
    /// <summary>Gets the configured segment length for the search.</summary>
    /// <remarks>The property initializer supplies <c>100</c>.</remarks>
    public int SegmentLength { get; init; } = 100; // Gets the configured segment length for the search.
    /// <summary>Gets the configured reaction factor for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.1</c>.</remarks>
    public double ReactionFactor { get; init; } = 0.1; // Gets the configured reaction factor for the search.
    /// <summary>Gets the configured initial operator weight for the search.</summary>
    /// <remarks>The property initializer supplies <c>1.0</c>.</remarks>
    public double InitialOperatorWeight { get; init; } = 1.0; // Gets the configured initial operator weight for the search.
    /// <summary>Gets the configured global best reward for the search.</summary>
    /// <remarks>The property initializer supplies <c>33.0</c>.</remarks>
    public double GlobalBestReward { get; init; } = 33.0; // Gets the configured global best reward for the search.
    /// <summary>Gets the configured improving reward for the search.</summary>
    /// <remarks>The property initializer supplies <c>9.0</c>.</remarks>
    public double ImprovingReward { get; init; } = 9.0; // Gets the configured improving reward for the search.
    /// <summary>Gets the configured accepted reward for the search.</summary>
    /// <remarks>The property initializer supplies <c>13.0</c>.</remarks>
    public double AcceptedReward { get; init; } = 13.0; // Gets the configured accepted reward for the search.
    /// <summary>Effective temperature supplied at the start of cooling.</summary>
    public double InitialTemperature { get; init; } = 1.0; // Effective temperature supplied at the start of cooling.
    /// <summary>Gets the configured cooling rate for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.99975</c>.</remarks>
    public double CoolingRate { get; init; } = 0.99975; // Gets the configured cooling rate for the search.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (DestructionSize <= 0) throw new ArgumentOutOfRangeException(nameof(DestructionSize));
        if (MaximumIterations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumIterations));
        if (SegmentLength <= 0) throw new ArgumentOutOfRangeException(nameof(SegmentLength));
        if (!double.IsFinite(ReactionFactor) || ReactionFactor < 0.0 || ReactionFactor > 1.0)
            throw new ArgumentOutOfRangeException(nameof(ReactionFactor));
        if (!double.IsFinite(InitialOperatorWeight) || InitialOperatorWeight <= 0.0)
            throw new ArgumentOutOfRangeException(nameof(InitialOperatorWeight));
        ValidateReward(GlobalBestReward, nameof(GlobalBestReward));
        ValidateReward(ImprovingReward, nameof(ImprovingReward));
        ValidateReward(AcceptedReward, nameof(AcceptedReward));
        if (!double.IsFinite(InitialTemperature) || InitialTemperature <= 0.0)
            throw new ArgumentOutOfRangeException(nameof(InitialTemperature));
        if (!double.IsFinite(CoolingRate) || CoolingRate <= 0.0 || CoolingRate > 1.0)
            throw new ArgumentOutOfRangeException(nameof(CoolingRate));
    } // Return normally once the applicable validation checks have passed.

    private static void ValidateReward(double reward, string name)
    { // Check the preconditions handled by ValidateReward.
        if (!double.IsFinite(reward) || reward < 0.0)
            throw new ArgumentOutOfRangeException(name);
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up AdaptiveLargeNeighborhoodSearchParameters.
