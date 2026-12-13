using System.Runtime.CompilerServices; // Bring the System.Runtime.CompilerServices contracts into scope for this file.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Trajectory.Acceptance; // Bring the MetaheuristicsPlatform.Trajectory.Acceptance contracts into scope for this file.

namespace MetaheuristicsPlatform.Algorithms.Acceptance; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Acceptance namespace.

/// <summary>Classical Dueck (1993) Great Deluge absolute-level acceptance.</summary>
/// <remarks>
/// This intentionally does not add the later Extended-GDA hill-climbing disjunct.
/// </remarks>
public sealed class GreatDelugeAcceptancePolicy : ITrajectoryAcceptancePolicy // Provide the ITrajectoryAcceptancePolicy contract through GreatDelugeAcceptancePolicy.
{ // Keep the implementation and owned state for GreatDelugeAcceptancePolicy within this type.
    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="initialWaterLevel">Acceptance level used before the first update.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public GreatDelugeAcceptancePolicy(double initialWaterLevel) // Creates the policy with the supplied configuration.
    { // Establish the initial state of GreatDelugeAcceptancePolicy.
        if (!double.IsFinite(initialWaterLevel)) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(initialWaterLevel)); // Stop this path and report the exception instead of returning a partial result.

        WaterLevel = initialWaterLevel; // Set the water level for later work on this path.
    } // Complete GreatDelugeAcceptancePolicy construction after its initialization steps.

    /// <summary>The current objective threshold for move acceptance.</summary>
    public double WaterLevel { get; private set; } // The current objective threshold for move acceptance.

    /// <summary>Advances the water level by the rain speed in the improving direction.</summary>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="rainSpeed">The water-level adjustment per step.</param>
    public void AdvanceLevel(OptimizationSense sense, double rainSpeed) // Advances the water level by the rain speed in the improving direction.
    { // Limit intermediate state for AdvanceLevel to the current operation.
        if (!double.IsFinite(rainSpeed) || rainSpeed <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(rainSpeed)); // Stop this path and report the exception instead of returning a partial result.

        double next = sense switch // Keep the next local to the operation that uses it below.
        { // Choose an outcome according to the incoming mode or category.
            OptimizationSense.Minimize => WaterLevel - rainSpeed, // Supply the result associated with this explicit selector value.
            OptimizationSense.Maximize => WaterLevel + rainSpeed, // Supply the result associated with this explicit selector value.
            _ => throw new ArgumentOutOfRangeException(nameof(sense)) // Use this fallback for modes that have no more specific branch.
        }; // Finish preparing the next for subsequent use.

        if (!double.IsFinite(next)) // Reject the invalid input or state before the remaining operation can use it.
            throw new InvalidOperationException("The Great Deluge water level became non-finite."); // Stop this path and report the exception instead of returning a partial result.

        WaterLevel = next; // Set the water level for later work on this path.
    } // Return control to the caller after AdvanceLevel completes.

    /// <summary>Decides whether to retain the proposed transition.</summary>
    /// <param name="context">Current, candidate, and best objectives together with the trajectory decision context.</param>
    /// <param name="random">Run-owned random source available for stochastic acceptance.</param>
    /// <returns>True when the policy accepts the transition.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Decides whether to retain the proposed transition.
    public bool ShouldAccept( // Expose the decision that determines whether a proposed update can replace the current state.
        in TrajectoryAcceptanceContext context, // Current, candidate, and best objectives together with the trajectory decision context.
        IRandomSource random) // Run-owned random source available for stochastic acceptance.
    { // Prepare the local state needed to produce the result of ShouldAccept.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        return context.Sense switch // Select the case or result associated with the current selector value.
        { // Choose an outcome according to the incoming mode or category.
            OptimizationSense.Minimize => context.CandidateObjective <= WaterLevel, // Supply the result associated with this explicit selector value.
            OptimizationSense.Maximize => context.CandidateObjective >= WaterLevel, // Supply the result associated with this explicit selector value.
            _ => throw new ArgumentOutOfRangeException(nameof(context)) // Use this fallback for modes that have no more specific branch.
        }; // Return the result of this expression to the caller.
    } // End ShouldAccept after resolving its result or failure path.
} // End the scope of the members that make up GreatDelugeAcceptancePolicy.