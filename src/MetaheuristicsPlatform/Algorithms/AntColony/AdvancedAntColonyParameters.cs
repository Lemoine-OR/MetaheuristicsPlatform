using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.AntColony; // Keep the following types in the MetaheuristicsPlatform.Algorithms.AntColony namespace.

/// <summary>Canonical Ant Colony System parameters.</summary>
public sealed class AntColonySystemParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through AntColonySystemParameters.
{ // Keep the implementation and owned state for AntColonySystemParameters within this type.
    /// <summary>Number of ants used by the colony.</summary>
    public int AntCount { get; init; } = 10; // Number of ants used by the colony.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 100; // Expose the iteration budget used by the search loop.
    /// <summary>Gets the configured beta for the search.</summary>
    /// <remarks>The property initializer supplies <c>2.0</c>.</remarks>
    public double Beta { get; init; } = 2.0; // Gets the configured beta for the search.
    /// <summary>Gets the configured exploitation probability for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.9</c>.</remarks>
    public double ExploitationProbability { get; init; } = 0.9; // Gets the configured exploitation probability for the search.
    /// <summary>Gets the configured global evaporation rate for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.1</c>.</remarks>
    public double GlobalEvaporationRate { get; init; } = 0.1; // Gets the configured global evaporation rate for the search.
    /// <summary>Gets the configured local update rate for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.1</c>.</remarks>
    public double LocalUpdateRate { get; init; } = 0.1; // Gets the configured local update rate for the search.
    /// <summary>Initial intensity assigned to the pheromone representation.</summary>
    public double InitialPheromone { get; init; } = 0.1; // Initial intensity assigned to the pheromone representation.
    /// <summary>Maximum number of steps available to the construction procedure.</summary>
    public int MaximumConstructionSteps { get; init; } = 100000; // Maximum number of steps available to the construction procedure.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (AntCount <= 0) throw new ArgumentOutOfRangeException(nameof(AntCount)); // Reject the invalid input or state before the remaining operation can use it.
        if (MaximumIterations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(Beta) || Beta < 0.0) throw new ArgumentOutOfRangeException(nameof(Beta)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(ExploitationProbability) || // Reject the invalid input or state before the remaining operation can use it.
            ExploitationProbability < 0.0 || // Allow this condition as an alternative to the preceding predicate.
            ExploitationProbability > 1.0) // Allow this final alternative to satisfy the branch condition.
            throw new ArgumentOutOfRangeException(nameof(ExploitationProbability)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(GlobalEvaporationRate) || // Reject the invalid input or state before the remaining operation can use it.
            GlobalEvaporationRate <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            GlobalEvaporationRate >= 1.0) // Allow this final alternative to satisfy the branch condition.
            throw new ArgumentOutOfRangeException(nameof(GlobalEvaporationRate)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(LocalUpdateRate) || // Reject the invalid input or state before the remaining operation can use it.
            LocalUpdateRate <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            LocalUpdateRate > 1.0) // Allow this final alternative to satisfy the branch condition.
            throw new ArgumentOutOfRangeException(nameof(LocalUpdateRate)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(InitialPheromone) || InitialPheromone <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(InitialPheromone)); // Stop this path and report the exception instead of returning a partial result.
        if (MaximumConstructionSteps <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(MaximumConstructionSteps)); // Stop this path and report the exception instead of returning a partial result.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up AntColonySystemParameters.

/// <summary>Best source used by the MMAS selective global update.</summary>
public enum MaxMinAntSystemBestSource // Best source used by the MMAS selective global update.
{ // Group the supported values of MaxMinAntSystemBestSource.
    /// <summary>Uses the best candidate from the current iteration.</summary>
    IterationBest = 0, // Uses the best candidate from the current iteration.
    /// <summary>Uses the best candidate recorded across the run.</summary>
    BestSoFar = 1 // Uses the best candidate recorded across the run.
} // Close the set of named values used by this enumeration.

/// <summary>Canonical MAX-MIN Ant System parameters.</summary>
public sealed class MaxMinAntSystemParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through MaxMinAntSystemParameters.
{ // Keep the implementation and owned state for MaxMinAntSystemParameters within this type.
    /// <summary>Number of ants used by the colony.</summary>
    public int AntCount { get; init; } = 20; // Number of ants used by the colony.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 100; // Expose the iteration budget used by the search loop.
    /// <summary>Gets the configured alpha for the search.</summary>
    /// <remarks>The property initializer supplies <c>1.0</c>.</remarks>
    public double Alpha { get; init; } = 1.0; // Gets the configured alpha for the search.
    /// <summary>Gets the configured beta for the search.</summary>
    /// <remarks>The property initializer supplies <c>2.0</c>.</remarks>
    public double Beta { get; init; } = 2.0; // Gets the configured beta for the search.
    /// <summary>Gets the configured evaporation rate for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.2</c>.</remarks>
    public double EvaporationRate { get; init; } = 0.2; // Gets the configured evaporation rate for the search.
    /// <summary>Initial intensity assigned to the pheromone representation.</summary>
    public double InitialPheromone { get; init; } = 1.0; // Initial intensity assigned to the pheromone representation.
    /// <summary>Gets the configured minimum pheromone for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.01</c>.</remarks>
    public double MinimumPheromone { get; init; } = 0.01; // Gets the configured minimum pheromone for the search.
    /// <summary>Gets the configured maximum pheromone for the search.</summary>
    /// <remarks>The property initializer supplies <c>1.0</c>.</remarks>
    public double MaximumPheromone { get; init; } = 1.0; // Gets the configured maximum pheromone for the search.
    /// <summary>Gets the configured best source for the search.</summary>
    /// <remarks>The property initializer supplies <c>MaxMinAntSystemBestSource.BestSoFar</c>.</remarks>
    public MaxMinAntSystemBestSource BestSource { get; init; } = // Expose the best source through this member.
        MaxMinAntSystemBestSource.BestSoFar; // Expose the best source through the property's declared accessors.
    /// <summary>Gets the configured restart after non improving iterations for the search.</summary>
    /// <remarks>The property initializer supplies <c>0</c>.</remarks>
    public int RestartAfterNonImprovingIterations { get; init; } = 0; // Gets the configured restart after non improving iterations for the search.
    /// <summary>Maximum number of steps available to the construction procedure.</summary>
    public int MaximumConstructionSteps { get; init; } = 100000; // Maximum number of steps available to the construction procedure.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (AntCount <= 0) throw new ArgumentOutOfRangeException(nameof(AntCount)); // Reject the invalid input or state before the remaining operation can use it.
        if (MaximumIterations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(Alpha) || Alpha < 0.0) throw new ArgumentOutOfRangeException(nameof(Alpha)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(Beta) || Beta < 0.0) throw new ArgumentOutOfRangeException(nameof(Beta)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(EvaporationRate) || // Reject the invalid input or state before the remaining operation can use it.
            EvaporationRate <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            EvaporationRate >= 1.0) // Allow this final alternative to satisfy the branch condition.
            throw new ArgumentOutOfRangeException(nameof(EvaporationRate)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(MinimumPheromone) || MinimumPheromone <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(MinimumPheromone)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(MaximumPheromone) || // Reject the invalid input or state before the remaining operation can use it.
            MaximumPheromone < MinimumPheromone) // Allow this final alternative to satisfy the branch condition.
            throw new ArgumentOutOfRangeException(nameof(MaximumPheromone)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(InitialPheromone) || // Reject the invalid input or state before the remaining operation can use it.
            InitialPheromone < MinimumPheromone || // Allow this condition as an alternative to the preceding predicate.
            InitialPheromone > MaximumPheromone) // Allow this final alternative to satisfy the branch condition.
            throw new ArgumentOutOfRangeException(nameof(InitialPheromone)); // Stop this path and report the exception instead of returning a partial result.
        if (!Enum.IsDefined(BestSource)) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(BestSource)); // Stop this path and report the exception instead of returning a partial result.
        if (RestartAfterNonImprovingIterations < 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(RestartAfterNonImprovingIterations)); // Stop this path and report the exception instead of returning a partial result.
        if (MaximumConstructionSteps <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(MaximumConstructionSteps)); // Stop this path and report the exception instead of returning a partial result.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up MaxMinAntSystemParameters.
