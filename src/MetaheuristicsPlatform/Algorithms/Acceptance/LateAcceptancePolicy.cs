using System.Runtime.CompilerServices; // Bring the System.Runtime.CompilerServices contracts into scope for this file.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Trajectory; // Bring the MetaheuristicsPlatform.Trajectory contracts into scope for this file.
using MetaheuristicsPlatform.Trajectory.Acceptance; // Bring the MetaheuristicsPlatform.Trajectory.Acceptance contracts into scope for this file.

namespace MetaheuristicsPlatform.Algorithms.Acceptance; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Acceptance namespace.

/// <summary>
/// Final Burke-Bykov Late Acceptance Hill-Climbing acceptance controller.
/// </summary>
/// <remarks>
/// For minimization, a candidate is accepted when it strictly improves the active
/// history value or is not worse than the current solution. The active history value
/// is replaced only by a strict improvement of the resulting current objective.
/// Maximization is mirrored through <see cref="OptimizationSense"/>.
/// </remarks>
public sealed class LateAcceptancePolicy : ITrajectoryAcceptancePolicy // Provide the ITrajectoryAcceptancePolicy contract through LateAcceptancePolicy.
{ // Keep the implementation and owned state for LateAcceptancePolicy within this type.
    private readonly double[] _history; // Keep the history as state owned by this type.
    private int _index; // Keep the index as state owned by this type.

    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="historyLength">Number of objective values kept in the acceptance history.</param>
    /// <param name="initialObjective">Objective used to initialize the acceptance policy.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public LateAcceptancePolicy(int historyLength, double initialObjective) // Creates the policy with the supplied configuration.
    { // Establish the initial state of LateAcceptancePolicy.
        if (historyLength <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(historyLength)); // Stop this path and report the exception instead of returning a partial result.

        if (!double.IsFinite(initialObjective)) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(initialObjective)); // Stop this path and report the exception instead of returning a partial result.

        _history = new double[historyLength]; // Set the history for later work on this path.
        Array.Fill(_history, initialObjective); // Initialize the selected region with a uniform value.
    } // Complete LateAcceptancePolicy construction after its initialization steps.

    /// <summary>The number of historical objectives retained in the circular buffer.</summary>
    public int HistoryLength => _history.Length; // The number of historical objectives retained in the circular buffer.

    /// <summary>The history slot selected for the next acceptance comparison.</summary>
    public int CurrentIndex => _index; // The history slot selected for the next acceptance comparison.

    /// <summary>The historical objective currently used for acceptance.</summary>
    public double CurrentReference => _history[_index]; // The historical objective currently used for acceptance.

    /// <summary>Decides whether to retain the proposed transition.</summary>
    /// <param name="context">Current, candidate, and best objectives together with the trajectory decision context.</param>
    /// <param name="random">Run-owned random source available for stochastic acceptance.</param>
    /// <returns>True when the policy accepts the transition.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Decides whether to retain the proposed transition.
    public bool ShouldAccept( // Expose the decision that determines whether a proposed update can replace the current state.
        in TrajectoryAcceptanceContext context, // Current, candidate, and best objectives together with the trajectory decision context.
        IRandomSource random) // Run-owned random source available for stochastic acceptance.
    { // Prepare the local state needed to produce the result of ShouldAccept.
        double historyReference = _history[_index]; // Keep the history reference local to the operation that uses it below.

        return // Return the result of this expression to the caller.
            TrajectoryObjectiveComparison.IsBetter( // Compute the value returned to the caller at this exit point.
                context.Sense, // Pass the configured optimization direction to IsBetter.
                context.CandidateObjective, // Use context's candidate objective as an input to IsBetter.
                historyReference) || // Supply historyReference as input 3 to IsBetter.
            IsNoWorse( // Allow this alternative condition to satisfy the check.
                context.Sense, // Pass the configured optimization direction to IsNoWorse.
                context.CandidateObjective, // Use context's candidate objective as an input to IsNoWorse.
                context.CurrentObjective); // Use context's current objective as an input to IsNoWorse.
    } // End ShouldAccept after resolving its result or failure path.

    /// <summary>
    /// Completes one sampled-candidate iteration using the objective of the resulting
    /// current state, whether the candidate was accepted or rejected.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Specify the runtime implementation policy for this operation.
    public void CompleteTransition( // Perform complete transition using the supplied inputs.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double resultingObjective) // Receive the resulting objective through the double contract.
    { // Resolve the final state and accounting for this operation.
        if (TrajectoryObjectiveComparison.IsBetter( // Use the predicate's outcome to decide whether to enter the guarded work.
                sense, // Pass the objective direction to IsBetter.
                resultingObjective, // Supply resultingObjective as input 2 to IsBetter.
                _history[_index])) // Pass the selected entry from _history to IsBetter.
        { // Enter the replacement path only for a better objective under the configured sense.
            _history[_index] = resultingObjective; // Store this step's value in the selected entry of _history.
        } // Keep the improvement update within the successful comparison branch.

        _index++; // Advance the index after processing the current value.
        if (_index == _history.Length) // Apply the case that requires these values to match.
            _index = 0; // Set the index for later work on this path.
    } // Finish publication of this operation's outcome.

    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Specify the runtime implementation policy for this operation.
    private static bool IsNoWorse( // Expose the result of is no worse through the bool contract.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double candidate, // Use the candidate solution supplied by the caller.
        double current) => // Use the incumbent solution supplied by the caller.
        TrajectoryObjectiveComparison.IsBetter(sense, candidate, current) || // Produce the result of IsNoWorse from this expression.
        TrajectoryObjectiveComparison.IsEqual(candidate, current); // Allow this alternative condition to satisfy the check.
} // End the scope of the members that make up LateAcceptancePolicy.
