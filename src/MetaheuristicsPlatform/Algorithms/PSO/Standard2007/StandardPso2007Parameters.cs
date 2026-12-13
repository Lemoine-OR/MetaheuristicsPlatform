using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.PSO.Standard2007; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Standard2007 namespace.

/// <summary>Defines the settings passed to the Standard Pso2007 implementation.</summary>
public sealed class StandardPso2007Parameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through StandardPso2007Parameters.
{ // Keep the implementation and owned state for StandardPso2007Parameters within this type.
    /// <summary>Configured number of particles in the swarm.</summary>
    public int? SwarmSize { get; init; } // Configured number of particles in the swarm.
    /// <summary>Gets the configured expected informer count for the search.</summary>
    /// <remarks>The property initializer supplies <c>3</c>.</remarks>
    public int ExpectedInformerCount { get; init; } = 3; // Gets the configured expected informer count for the search.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 1000; // Expose the iteration budget used by the search loop.
    /// <summary>Multiplier applied to the particle's previous velocity.</summary>
    public double InertiaWeight { get; init; } = 1.0 / (2.0 * Math.Log(2.0)); // Multiplier applied to the particle's previous velocity.
    /// <summary>The acceleration constant used for the attraction terms in Standard PSO 2007.</summary>
    public double AccelerationCoefficient { get; init; } = 0.5 + Math.Log(2.0); // The acceleration constant used for the attraction terms in Standard PSO 2007.

    /// <summary>Resolves the swarm size for the representation dimension.</summary>
    /// <param name="dimension">The number of coordinates in each candidate.</param>
    /// <returns>The configured or default particle count.</returns>
    public int ResolveSwarmSize(int dimension) => // Resolves the swarm size for the representation dimension.
        SwarmSize ?? (10 + (int)Math.Floor(2.0 * Math.Sqrt(dimension))); // Produce the result of ResolveSwarmSize from this expression.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (SwarmSize.HasValue && SwarmSize.Value <= 1) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(SwarmSize)); // Stop this path and report the exception instead of returning a partial result.
        if (ExpectedInformerCount <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(ExpectedInformerCount)); // Stop this path and report the exception instead of returning a partial result.
        if (MaximumIterations <= 0) // Reject configurations that permit no search iteration.
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Identify the invalid iteration limit in the validation error.
        RequirePositive(InertiaWeight, nameof(InertiaWeight)); // Enforce the constraint checked by RequirePositive before using the value below.
        RequirePositive(AccelerationCoefficient, nameof(AccelerationCoefficient)); // Enforce the constraint checked by RequirePositive before using the value below.
    } // Return normally once the applicable validation checks have passed.

    private static void RequirePositive(double value, string name) // Perform require positive using the supplied inputs.
    { // Limit intermediate state for RequirePositive to the current operation.
        if (!double.IsFinite(value) || value <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(name); // Stop this path and report the exception instead of returning a partial result.
    } // Return control to the caller after RequirePositive completes.
} // End the scope of the members that make up StandardPso2007Parameters.
