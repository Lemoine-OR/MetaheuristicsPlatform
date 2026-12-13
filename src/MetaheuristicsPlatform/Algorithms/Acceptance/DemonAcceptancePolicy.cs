using System.Runtime.CompilerServices;
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Trajectory;
using MetaheuristicsPlatform.Trajectory.Acceptance;

namespace MetaheuristicsPlatform.Algorithms.Acceptance;

/// <summary>
/// Deterministic one-point Demon credit/energy acceptance controller.
/// </summary>
/// <remarks>
/// For minimization, let delta = f(candidate) - f(current). The candidate is accepted
/// exactly when delta &lt;= D, where D is the current non-negative Demon credit. After an
/// accepted transition, D becomes D - delta. Improving moves therefore replenish credit;
/// worsening moves spend it. Maximization mirrors the objective orientation.
/// </remarks>
public sealed class DemonAcceptancePolicy : ITrajectoryAcceptancePolicy
{ // Keep the implementation and owned state for DemonAcceptancePolicy within this type.
    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="initialCredit">Credit available to the acceptance policy before the first proposal.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public DemonAcceptancePolicy(double initialCredit) // Creates the policy with the supplied configuration.
    { // Establish the initial state of DemonAcceptancePolicy.
        if (!double.IsFinite(initialCredit) || initialCredit < 0.0)
            throw new ArgumentOutOfRangeException(nameof(initialCredit));

        InitialCredit = initialCredit;
        Credit = initialCredit;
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
    public bool ShouldAccept(
        in TrajectoryAcceptanceContext context, // Current, candidate, and best objectives together with the trajectory decision context.
        IRandomSource random) // Run-owned random source available for stochastic acceptance.
    { // Prepare the local state needed to produce the result of ShouldAccept.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.
        double energyChange = ComputeEnergyChange(
            context.Sense, // Pass the configured optimization direction to ComputeEnergyChange.
            context.CurrentObjective,
            context.CandidateObjective);

        return energyChange <= Credit;
    } // End ShouldAccept after resolving its result or failure path.

    /// <summary>
    /// Applies the Demon energy balance after a completed attempted transition.
    /// Rejected candidates leave the credit unchanged.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CompleteTransition(
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        in TrajectoryStepResult step) // Use the size of the proposed update supplied by the caller.
    { // Resolve the final state and accounting for this operation.
        if (!step.Accepted)
            return;

        double energyChange = ComputeEnergyChange(
            sense, // Pass the objective direction to ComputeEnergyChange.
            step.PreviousObjective,
            step.CandidateObjective);

        double next = Credit - energyChange;
        if (!double.IsFinite(next))
            throw new InvalidOperationException("The Demon credit became non-finite.");

        // ShouldAccept guarantees non-negativity in exact arithmetic. Clamp only the
        // possible negative zero / last-bit round-off residue.
        Credit = Math.Max(0.0, next);
    } // Finish publication of this operation's outcome.

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double ComputeEnergyChange(
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double currentObjective, // Receive the objective already associated with the incumbent solution.
        double candidateObjective) => // Use the proposed candidate objective supplied by the caller.
        sense switch
        { // Choose an outcome according to the incoming mode or category.
            OptimizationSense.Minimize => candidateObjective - currentObjective,
            OptimizationSense.Maximize => currentObjective - candidateObjective,
            _ => throw new ArgumentOutOfRangeException(nameof(sense)) // Use this fallback for modes that have no more specific branch.
        };
} // End the scope of the members that make up DemonAcceptancePolicy.
