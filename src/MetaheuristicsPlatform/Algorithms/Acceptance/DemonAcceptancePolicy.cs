using System.Runtime.CompilerServices; // Bring the System.Runtime.CompilerServices contracts into scope for this file.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Trajectory; // Bring the MetaheuristicsPlatform.Trajectory contracts into scope for this file.
using MetaheuristicsPlatform.Trajectory.Acceptance; // Bring the MetaheuristicsPlatform.Trajectory.Acceptance contracts into scope for this file.

namespace MetaheuristicsPlatform.Algorithms.Acceptance; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Acceptance namespace.

/// <summary>
/// Deterministic one-point Demon credit/energy acceptance controller.
/// </summary>
/// <remarks>
/// For minimization, let delta = f(candidate) - f(current). The candidate is accepted
/// exactly when delta &lt;= D, where D is the current non-negative Demon credit. After an
/// accepted transition, D becomes D - delta. Improving moves therefore replenish credit;
/// worsening moves spend it. Maximization mirrors the objective orientation.
/// </remarks>
public sealed class DemonAcceptancePolicy : ITrajectoryAcceptancePolicy // Provide the ITrajectoryAcceptancePolicy contract through DemonAcceptancePolicy.
{ // Keep the implementation and owned state for DemonAcceptancePolicy within this type.
    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="initialCredit">Credit available to the acceptance policy before the first proposal.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public DemonAcceptancePolicy(double initialCredit) // Creates the policy with the supplied configuration.
    { // Establish the initial state of DemonAcceptancePolicy.
        if (!double.IsFinite(initialCredit) || initialCredit < 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(initialCredit)); // Stop this path and report the exception instead of returning a partial result.

        InitialCredit = initialCredit; // Set the initial credit for later work on this path.
        Credit = initialCredit; // Set the credit for later work on this path.
    } // Complete DemonAcceptancePolicy construction after its initialization steps.

    /// <summary>The credit available to the demon at the start of the search.</summary>
    public double InitialCredit { get; } // The credit available to the demon at the start of the search.

    /// <summary>The credit currently available to pay for worsening moves.</summary>
    public double Credit { get; private set; } // The credit currently available to pay for worsening moves.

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
        double energyChange = ComputeEnergyChange( // Keep the energy change local to the operation that uses it below.
            context.Sense, // Pass the configured optimization direction to ComputeEnergyChange.
            context.CurrentObjective, // Use context's current objective as an input to ComputeEnergyChange.
            context.CandidateObjective); // Use context's candidate objective as an input to ComputeEnergyChange.

        return energyChange <= Credit; // Use the comparison outcome as the method's result.
    } // End ShouldAccept after resolving its result or failure path.

    /// <summary>
    /// Applies the Demon energy balance after a completed attempted transition.
    /// Rejected candidates leave the credit unchanged.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Specify the runtime implementation policy for this operation.
    public void CompleteTransition( // Perform complete transition using the supplied inputs.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        in TrajectoryStepResult step) // Use the size of the proposed update supplied by the caller.
    { // Resolve the final state and accounting for this operation.
        if (!step.Accepted) // Handle the case rejected by the predicate.
            return; // Leave the operation without executing the remaining statements.

        double energyChange = ComputeEnergyChange( // Keep the energy change local to the operation that uses it below.
            sense, // Pass the objective direction to ComputeEnergyChange.
            step.PreviousObjective, // Use step's previous objective as an input to ComputeEnergyChange.
            step.CandidateObjective); // Use step's candidate objective as an input to ComputeEnergyChange.

        double next = Credit - energyChange; // Keep the next local to the operation that uses it below.
        if (!double.IsFinite(next)) // Reject the invalid input or state before the remaining operation can use it.
            throw new InvalidOperationException("The Demon credit became non-finite."); // Stop this path and report the exception instead of returning a partial result.

        // ShouldAccept guarantees non-negativity in exact arithmetic. Clamp only the
        // possible negative zero / last-bit round-off residue.
        Credit = Math.Max(0.0, next); // Replace the credit with the value returned by Max.
    } // Finish publication of this operation's outcome.

    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Specify the runtime implementation policy for this operation.
    internal static double ComputeEnergyChange( // Expose the result of compute energy change through the double contract.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double currentObjective, // Receive the objective already associated with the incumbent solution.
        double candidateObjective) => // Use the proposed candidate objective supplied by the caller.
        sense switch // Produce the result of ComputeEnergyChange from this expression.
        { // Choose an outcome according to the incoming mode or category.
            OptimizationSense.Minimize => candidateObjective - currentObjective, // Supply the result associated with this explicit selector value.
            OptimizationSense.Maximize => currentObjective - candidateObjective, // Supply the result associated with this explicit selector value.
            _ => throw new ArgumentOutOfRangeException(nameof(sense)) // Use this fallback for modes that have no more specific branch.
        }; // Expose the result of compute energy change through the double contract.
} // End the scope of the members that make up DemonAcceptancePolicy.
