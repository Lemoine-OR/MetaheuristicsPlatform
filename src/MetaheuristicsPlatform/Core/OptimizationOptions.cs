using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Core;

/// <summary>
/// Generic runtime options shared by all metaheuristics.
/// Algorithm-specific parameters live in strongly typed parameter objects.
/// </summary>
public sealed class OptimizationOptions
{ // Keep the implementation and owned state for OptimizationOptions within this type.
    /// <summary>
    /// Gets or initializes the deterministic 64-bit seed used to create the run random source.
    /// </summary>
    public ulong Seed { get; init; }

    /// <summary>
    /// Gets or initializes the factory used to create the run random source.
    /// </summary>
    public IRandomSourceFactory RandomSourceFactory { get; init; } =
        Xoshiro256StarStarRandomSourceFactory.Instance;

    /// <summary>Gets or initializes which callback events may be emitted.</summary>
    public OptimizationCallbackEvents CallbackEvents { get; init; } =
        OptimizationCallbackEvents.Started |
        OptimizationCallbackEvents.BestImproved |
        OptimizationCallbackEvents.IterationCompleted |
        OptimizationCallbackEvents.Completed;

    /// <summary>
    /// Gets or initializes the iteration callback frequency. A value of 1 emits every completed iteration.
    /// </summary>
    public int IterationCallbackFrequency { get; init; } = 1;

    /// <summary>Validates common options.</summary>
    public void Validate() // Validates common options.
    { // Check the preconditions handled by Validate.
        if (RandomSourceFactory is null)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentNullException(nameof(RandomSourceFactory));
        } // Continue into the operation only when the guard permits it.

        if (IterationCallbackFrequency <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(IterationCallbackFrequency),
                "Iteration callback frequency must be strictly positive.");
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up OptimizationOptions.