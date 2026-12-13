using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.AntColony; // Keep the following types in the MetaheuristicsPlatform.Algorithms.AntColony namespace.

/// <summary>Parameters of the canonical Ant System foundation.</summary>
public sealed class AntSystemParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through AntSystemParameters.
{ // Keep the implementation and owned state for AntSystemParameters within this type.
    /// <summary>Number of ants constructing complete solutions per full iteration.</summary>
    public int AntCount { get; init; } = 20; // Number of ants constructing complete solutions per full iteration.

    /// <summary>Maximum number of full Ant System iterations.</summary>
    public int MaximumIterations { get; init; } = 100; // Maximum number of full Ant System iterations.

    /// <summary>Pheromone exponent alpha.</summary>
    public double Alpha { get; init; } = 1.0; // Pheromone exponent alpha.

    /// <summary>Heuristic-information exponent beta.</summary>
    public double Beta { get; init; } = 2.0; // Heuristic-information exponent beta.

    /// <summary>Global evaporation coefficient rho in (0,1).</summary>
    public double EvaporationRate { get; init; } = 0.5; // Global evaporation coefficient rho in (0,1).

    /// <summary>Initial pheromone value tau_0 for every lazily encountered key.</summary>
    public double InitialPheromone { get; init; } = 1.0; // Initial pheromone value tau_0 for every lazily encountered key.

    /// <summary>Safety bound on construction decisions performed by one ant.</summary>
    public int MaximumConstructionSteps { get; init; } = 100000; // Safety bound on construction decisions performed by one ant.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (AntCount <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(AntCount)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (MaximumIterations <= 0) // Reject configurations that permit no search iteration.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Identify the invalid iteration limit in the validation error.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(Alpha) || Alpha < 0.0) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(Alpha)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(Beta) || Beta < 0.0) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(Beta)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(EvaporationRate) || // Reject the invalid input or state before the remaining operation can use it.
            EvaporationRate <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            EvaporationRate >= 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(EvaporationRate), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "EvaporationRate must belong to the open interval (0,1)."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(InitialPheromone) || // Reject the invalid input or state before the remaining operation can use it.
            InitialPheromone <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(InitialPheromone)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        if (MaximumConstructionSteps <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumConstructionSteps)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up AntSystemParameters.
