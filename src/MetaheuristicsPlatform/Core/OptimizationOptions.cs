using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Core; // Keep the following types in the MetaheuristicsPlatform.Core namespace.

/// <summary>
/// Generic runtime options shared by all metaheuristics.
/// Algorithm-specific parameters live in strongly typed parameter objects.
/// </summary>
public sealed class OptimizationOptions // Keep the state and operations for OptimizationOptions together.
{ // Keep the implementation and owned state for OptimizationOptions within this type.
    /// <summary>
    /// Gets or initializes the deterministic 64-bit seed used to create the run random source.
    /// </summary>
    public ulong Seed { get; init; } // Expose the seed through this member.

    /// <summary>
    /// Gets or initializes the factory used to create the run random source.
    /// </summary>
    public IRandomSourceFactory RandomSourceFactory { get; init; } = // Expose the random source factory through this member.
        Xoshiro256StarStarRandomSourceFactory.Instance; // Expose the random source factory through the property's declared accessors.

    /// <summary>Gets or initializes which callback events may be emitted.</summary>
    public OptimizationCallbackEvents CallbackEvents { get; init; } = // Expose the callback events through this member.
        OptimizationCallbackEvents.Started | // Combine the specified bits with the mask used by this operation.
        OptimizationCallbackEvents.BestImproved | // Combine the enabled bits from both operands.
        OptimizationCallbackEvents.IterationCompleted | // Combine the enabled bits from both operands.
        OptimizationCallbackEvents.Completed; // Combine the enabled bits from both operands.

    /// <summary>
    /// Gets or initializes the iteration callback frequency. A value of 1 emits every completed iteration.
    /// </summary>
    public int IterationCallbackFrequency { get; init; } = 1; // Expose the iteration callback frequency through this member.

    /// <summary>Validates common options.</summary>
    public void Validate() // Validates common options.
    { // Check the preconditions handled by Validate.
        if (RandomSourceFactory is null) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentNullException(nameof(RandomSourceFactory)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (IterationCallbackFrequency <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(IterationCallbackFrequency), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "Iteration callback frequency must be strictly positive."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up OptimizationOptions.