using System.Runtime.CompilerServices; // Bring the System.Runtime.CompilerServices contracts into scope for this file.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Trajectory; // Bring the MetaheuristicsPlatform.Trajectory contracts into scope for this file.

namespace MetaheuristicsPlatform.Algorithms.IteratedGreedy; // Keep the following types in the MetaheuristicsPlatform.Algorithms.IteratedGreedy namespace.

/// <summary>Acceptance data for one complete reconstructed Iterated Greedy candidate.</summary>
public readonly record struct IteratedGreedyAcceptanceContext( // Keep the supplied values together in the IteratedGreedyAcceptanceContext record.
    OptimizationSense Sense, // Interpret objective comparisons using the caller's direction.
    long Iteration, // Receive the iteration through the long contract.
    double CurrentObjective, // Receive the current objective through the double contract.
    double CandidateObjective, // Receive the candidate objective through the double contract.
    double BestObjective) // Receive the best objective through the double contract.
{ // Keep the implementation and owned state for IteratedGreedyAcceptanceContext within this type.
    /// <summary>The signed change in objective expressed as deterioration in the optimization direction.</summary>
    public double Degradation => // Expose the degradation through this member.
        TrajectoryObjectiveComparison.ComputeDegradation( // Resolve the value returned as the degradation.
            Sense, // Supply Sense as input 1 to ComputeDegradation.
            CurrentObjective, // Supply CurrentObjective as input 2 to ComputeDegradation.
            CandidateObjective); // Supply CandidateObjective as input 3 to ComputeDegradation.
} // End the scope of the members that make up IteratedGreedyAcceptanceContext.

/// <summary>Acceptance policy for a complete Iterated Greedy candidate.</summary>
public interface IIteratedGreedyAcceptancePolicy // Acceptance policy for a complete Iterated Greedy candidate.
{ // Keep the implementation and owned state for IIteratedGreedyAcceptancePolicy within this type.
    /// <summary>Decides whether to retain the proposed transition.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>True when the policy accepts the transition.</returns>
    bool ShouldAccept( // Decides whether to retain the proposed transition.
        in IteratedGreedyAcceptanceContext context, // Search state used by this operation.
        IRandomSource random); // Run-owned random source available to the operation.
} // End the scope of the members that make up IIteratedGreedyAcceptancePolicy.

/// <summary>Deterministic strict-improvement acceptance.</summary>
public sealed class ImprovingOnlyIteratedGreedyAcceptancePolicy : // Keep the state and operations for ImprovingOnlyIteratedGreedyAcceptancePolicy together.
    IIteratedGreedyAcceptancePolicy // Provide the IIteratedGreedyAcceptancePolicy contract through this implementation.
{ // Keep the implementation and owned state for ImprovingOnlyIteratedGreedyAcceptancePolicy within this type.
    /// <summary>Shared instance exposed by the component.</summary>
    public static ImprovingOnlyIteratedGreedyAcceptancePolicy Instance { get; } = new(); // Shared instance exposed by the component.

    private ImprovingOnlyIteratedGreedyAcceptancePolicy() // Initialize a ImprovingOnlyIteratedGreedyAcceptancePolicy with the state supplied by its caller.
    { // Establish the initial state of ImprovingOnlyIteratedGreedyAcceptancePolicy.
    } // Complete ImprovingOnlyIteratedGreedyAcceptancePolicy construction after its initialization steps.

    /// <summary>Decides whether to retain the proposed transition.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>True when the policy accepts the transition.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Decides whether to retain the proposed transition.
    public bool ShouldAccept( // Expose the decision that determines whether a proposed update can replace the current state.
        in IteratedGreedyAcceptanceContext context, // Search state used by this operation.
        IRandomSource random) // Run-owned random source available to the operation.
    { // Prepare the local state needed to produce the result of ShouldAccept.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        return // Return the result of this expression to the caller.
            double.IsFinite(context.CandidateObjective) && // Compute the value returned to the caller at this exit point.
            TrajectoryObjectiveComparison.IsBetter( // Require this additional condition before taking the guarded path.
                context.Sense, // Pass the configured optimization direction to IsBetter.
                context.CandidateObjective, // Use context's candidate objective as an input to IsBetter.
                context.CurrentObjective); // Use context's current objective as an input to IsBetter.
    } // End ShouldAccept after resolving its result or failure path.
} // End the scope of the members that make up ImprovingOnlyIteratedGreedyAcceptancePolicy.

/// <summary>
/// Constant-temperature Metropolis acceptance used by the classical Ruiz-Stützle IG
/// when the supplied temperature has already been scaled for the application domain.
/// </summary>
public sealed class ConstantTemperatureIteratedGreedyAcceptancePolicy : // Keep the state and operations for ConstantTemperatureIteratedGreedyAcceptancePolicy together.
    IIteratedGreedyAcceptancePolicy // Provide the IIteratedGreedyAcceptancePolicy contract through this implementation.
{ // Keep the implementation and owned state for ConstantTemperatureIteratedGreedyAcceptancePolicy within this type.
    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="temperature">Temperature used by the acceptance rule.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public ConstantTemperatureIteratedGreedyAcceptancePolicy(double temperature) // Creates the policy with the supplied configuration.
    { // Establish the initial state of ConstantTemperatureIteratedGreedyAcceptancePolicy.
        if (!double.IsFinite(temperature) || temperature <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(temperature)); // Stop this path and report the exception instead of returning a partial result.

        Temperature = temperature; // Set the temperature for later work on this path.
    } // Complete ConstantTemperatureIteratedGreedyAcceptancePolicy construction after its initialization steps.

    /// <summary>Effective temperature used by the acceptance policy.</summary>
    public double Temperature { get; } // Effective temperature used by the acceptance policy.

    /// <summary>Decides whether to retain the proposed transition.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>True when the policy accepts the transition.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Decides whether to retain the proposed transition.
    public bool ShouldAccept( // Expose the decision that determines whether a proposed update can replace the current state.
        in IteratedGreedyAcceptanceContext context, // Search state used by this operation.
        IRandomSource random) // Run-owned random source available to the operation.
    { // Prepare the local state needed to produce the result of ShouldAccept.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (!double.IsFinite(context.CandidateObjective) || // Take this branch when any of the stated alternatives holds.
            !double.IsFinite(context.CurrentObjective)) // Allow this alternative condition to satisfy the check.
        { // Handle the relevant numerical validity case before proceeding.
            return false; // Report the negative outcome for this path.
        } // Finish handling numerical validity before rejoining the common path.

        if (TrajectoryObjectiveComparison.IsBetter( // Take this branch when any of the stated alternatives holds.
                context.Sense, // Pass the configured optimization direction to IsBetter.
                context.CandidateObjective, // Use context's candidate objective as an input to IsBetter.
                context.CurrentObjective) || // Use context's current objective as an input to IsBetter.
            TrajectoryObjectiveComparison.IsEqual( // Allow this alternative condition to satisfy the check.
                context.CandidateObjective, // Use context's candidate objective as an input to IsEqual.
                context.CurrentObjective)) // Use context's current objective as an input to IsEqual.
        { // Enter the replacement path only for a better objective under the configured sense.
            return true; // Report the affirmative outcome for this path.
        } // Keep the improvement update within the successful comparison branch.

        double probability = // Keep the probability local to the operation that uses it below.
            Math.Exp(-context.Degradation / Temperature); // Use the result of Exp as the probability for subsequent work.

        return random.NextDouble() < probability; // Use the comparison outcome as the method's result.
    } // End ShouldAccept after resolving its result or failure path.
} // End the scope of the members that make up ConstantTemperatureIteratedGreedyAcceptancePolicy.
