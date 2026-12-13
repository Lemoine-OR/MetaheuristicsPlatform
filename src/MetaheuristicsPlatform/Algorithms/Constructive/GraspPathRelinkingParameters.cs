using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Constructive; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constructive namespace.

/// <summary>Parameters for GRASP with elite-memory path relinking.</summary>
public sealed class GraspPathRelinkingParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through GraspPathRelinkingParameters.
{ // Keep the implementation and owned state for GraspPathRelinkingParameters within this type.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; set; } = 100; // Expose the iteration budget used by the search loop.

    /// <summary>Gets the configured alpha for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.2</c>.</remarks>
    public double Alpha { get; set; } = 0.2; // Gets the configured alpha for the search.

    /// <summary>Maximum number of steps available to the construction procedure.</summary>
    public int MaximumConstructionSteps { get; set; } = int.MaxValue; // Maximum number of steps available to the construction procedure.

    /// <summary>Gets the configured elite pool size for the search.</summary>
    /// <remarks>The property initializer supplies <c>10</c>.</remarks>
    public int ElitePoolSize { get; set; } = 10; // Gets the configured elite pool size for the search.

    /// <summary>Gets the configured minimum elite distance for the search.</summary>
    /// <remarks>The property initializer supplies <c>1</c>.</remarks>
    public int MinimumEliteDistance { get; set; } = 1; // Gets the configured minimum elite distance for the search.

    /// <summary>Gets the configured maximum path steps for the search.</summary>
    /// <remarks>The property initializer supplies <c>int.MaxValue</c>.</remarks>
    public int MaximumPathSteps { get; set; } = int.MaxValue; // Gets the configured maximum path steps for the search.

    /// <summary>Gets the configured path direction for the search.</summary>
    /// <remarks>The property initializer supplies <c>PathRelinkingDirectionStrategy.Forward</c>.</remarks>
    public PathRelinkingDirectionStrategy PathDirection { get; set; } = // Expose the path direction through this member.
        PathRelinkingDirectionStrategy.Forward; // Expose the path direction through the property's declared accessors.

    /// <summary>Gets the configured path move selection for the search.</summary>
    /// <remarks>The property initializer supplies <c>PathRelinkingMoveSelectionStrategy.Greedy</c>.</remarks>
    public PathRelinkingMoveSelectionStrategy PathMoveSelection { get; set; } = // Expose the path move selection through this member.
        PathRelinkingMoveSelectionStrategy.Greedy; // Expose the path move selection through the property's declared accessors.

    /// <summary>Gets the configured path fraction for the search.</summary>
    /// <remarks>The property initializer supplies <c>1.0</c>.</remarks>
    public double PathFraction { get; set; } = 1.0; // Gets the configured path fraction for the search.

    /// <summary>Gets the configured path relinking alpha for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.2</c>.</remarks>
    public double PathRelinkingAlpha { get; set; } = 0.2; // Gets the configured path relinking alpha for the search.

    /// <summary>
    /// Enables the generational evolutionary path-relinking post-optimization phase.
    /// Disabled by default for strict v0.31.0 behavioral compatibility.
    /// </summary>
    public bool EvolutionaryPathRelinkingEnabled { get; set; } // Expose the evolutionary path relinking enabled through this member.

    /// <summary>Gets the configured maximum evolutionary generations for the search.</summary>
    /// <remarks>The property initializer supplies <c>10</c>.</remarks>
    public int MaximumEvolutionaryGenerations { get; set; } = 10; // Gets the configured maximum evolutionary generations for the search.

    /// <summary>Gets the configured maximum evolutionary path steps for the search.</summary>
    /// <remarks>The property initializer supplies <c>int.MaxValue</c>.</remarks>
    public int MaximumEvolutionaryPathSteps { get; set; } = int.MaxValue; // Gets the configured maximum evolutionary path steps for the search.

    /// <summary>Gets the configured improve evolutionary offspring for the search.</summary>
    /// <remarks>The property initializer supplies <c>true</c>.</remarks>
    public bool ImproveEvolutionaryOffspring { get; set; } = true; // Gets the configured improve evolutionary offspring for the search.

    /// <summary>
    /// Mixed is the efficient default because it explores both endpoint regions without
    /// the two complete traversals required by back-and-forward path relinking.
    /// </summary>
    public PathRelinkingDirectionStrategy EvolutionaryPathDirection { get; set; } = // Expose the evolutionary path direction through this member.
        PathRelinkingDirectionStrategy.Mixed; // Expose the evolutionary path direction through the property's declared accessors.

    /// <summary>
    /// Randomized adaptive selection is the default to avoid deterministic replay when
    /// elite pairs recur across evolutionary intensification.
    /// </summary>
    public PathRelinkingMoveSelectionStrategy EvolutionaryPathMoveSelection { get; set; } = // Expose the evolutionary path move selection through this member.
        PathRelinkingMoveSelectionStrategy.GreedyRandomizedAdaptive; // Expose the evolutionary path move selection through the property's declared accessors.

    /// <summary>Gets the configured evolutionary path fraction for the search.</summary>
    /// <remarks>The property initializer supplies <c>1.0</c>.</remarks>
    public double EvolutionaryPathFraction { get; set; } = 1.0; // Gets the configured evolutionary path fraction for the search.

    /// <summary>Gets the configured evolutionary path relinking alpha for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.2</c>.</remarks>
    public double EvolutionaryPathRelinkingAlpha { get; set; } = 0.2; // Gets the configured evolutionary path relinking alpha for the search.

    /// <summary>Projects the settings onto the ordinary path-relinking phase.</summary>
    /// <returns>The execution options for that phase.</returns>
    public PathRelinkingExecutionOptions CreatePathRelinkingExecutionOptions() => // Projects the settings onto the ordinary path-relinking phase.
        new( // Assemble the target-typed result using the ordered inputs below.
            PathDirection, // Supply PathDirection as input 1 to the enclosing constructor.
            PathMoveSelection, // Supply PathMoveSelection as input 2 to the enclosing constructor.
            PathFraction, // Supply PathFraction as input 3 to the enclosing constructor.
            PathRelinkingAlpha); // Supply PathRelinkingAlpha as input 4 to the enclosing constructor.

    /// <summary>Projects the settings onto the evolutionary path-relinking phase.</summary>
    /// <returns>The execution options for that phase.</returns>
    public PathRelinkingExecutionOptions CreateEvolutionaryPathRelinkingExecutionOptions() => // Projects the settings onto the evolutionary path-relinking phase.
        new( // Assemble the target-typed result using the ordered inputs below.
            EvolutionaryPathDirection, // Supply EvolutionaryPathDirection as input 1 to the enclosing constructor.
            EvolutionaryPathMoveSelection, // Supply EvolutionaryPathMoveSelection as input 2 to the enclosing constructor.
            EvolutionaryPathFraction, // Supply EvolutionaryPathFraction as input 3 to the enclosing constructor.
            EvolutionaryPathRelinkingAlpha); // Supply EvolutionaryPathRelinkingAlpha as input 4 to the enclosing constructor.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (MaximumIterations <= 0) // Reject configurations that permit no search iteration.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Identify the invalid iteration limit in the validation error.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(Alpha) || Alpha < 0.0 || Alpha > 1.0) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(Alpha)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        if (MaximumConstructionSteps <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumConstructionSteps)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (ElitePoolSize <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(ElitePoolSize)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (MinimumEliteDistance <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MinimumEliteDistance)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (MaximumPathSteps <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumPathSteps)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (MaximumEvolutionaryGenerations <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumEvolutionaryGenerations)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (MaximumEvolutionaryPathSteps <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumEvolutionaryPathSteps)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        CreatePathRelinkingExecutionOptions().Validate(); // Apply Validate at this point before continuing.
        CreateEvolutionaryPathRelinkingExecutionOptions().Validate(); // Apply Validate at this point before continuing.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up GraspPathRelinkingParameters.
