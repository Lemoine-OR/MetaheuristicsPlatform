using System.Runtime.CompilerServices; // Bring the System.Runtime.CompilerServices contracts into scope for this file.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Trajectory; // Bring the MetaheuristicsPlatform.Trajectory contracts into scope for this file.
using MetaheuristicsPlatform.Trajectory.Acceptance; // Bring the MetaheuristicsPlatform.Trajectory.Acceptance contracts into scope for this file.

namespace MetaheuristicsPlatform.Algorithms.SA; // Keep the following types in the MetaheuristicsPlatform.Algorithms.SA namespace.

/// <summary>
/// Metropolis acceptance rule used by simulated annealing.
/// </summary>
/// <remarks>
/// Improving and equal transitions are accepted.
///
/// A worsening transition with positive degradation delta is accepted with
/// probability exp(-delta / T). In Metropolis et al. (1953, p. 1088) the increase
/// in energy is the analogue of <c>degradation</c>, and the product of Boltzmann's
/// constant and physical temperature corresponds to <c>Temperature</c>.
/// Kirkpatrick et al. (1983, pp. 671–672) substitute objective cost for energy and
/// use an effective temperature in cost units. The uniform draw is
/// <c>random.NextDouble()</c>. The optimizer supplies its own neighborhood and
/// level schedule, so this rule alone establishes no equilibrium or convergence guarantee.
///
/// The degradation definition is sense-aware:
/// - minimization: candidate - current;
/// - maximization: current - candidate.
///
/// References:
/// Metropolis et al., Journal of Chemical Physics 21, 1087-1092, 1953,
/// DOI 10.1063/1.1699114.
/// Kirkpatrick, Gelatt and Vecchi, Science 220, 671-680, 1983,
/// DOI 10.1126/science.220.4598.671.
/// </remarks>
public sealed class MetropolisAcceptancePolicy : // Keep the state and operations for MetropolisAcceptancePolicy together.
    ITrajectoryAcceptancePolicy // Provide the ITrajectoryAcceptancePolicy contract through this implementation.
{ // Keep the implementation and owned state for MetropolisAcceptancePolicy within this type.
    /// <summary>Initializes a policy with the effective temperature of the first level.</summary>
    /// <param name="temperature">Finite, positive temperature in objective units.</param>
    /// <exception cref="ArgumentOutOfRangeException">The temperature is nonfinite or nonpositive.</exception>
    public MetropolisAcceptancePolicy( // Initializes a policy with the effective temperature of the first level.
        double temperature) // Finite, positive temperature in objective units.
    { // Establish the initial state of MetropolisAcceptancePolicy.
        // Set the annealing temperature used by the acceptance probability.
        SetTemperature(
            temperature); // Pass the current temperature to SetTemperature.
    } // Complete MetropolisAcceptancePolicy construction after its initialization steps.

    /// <summary>Gets the effective temperature used for the next acceptance decision.</summary>
    public double Temperature { get; private set; } // Gets the effective temperature used for the next acceptance decision.

    /// <summary>Sets the effective temperature for subsequent acceptance decisions.</summary>
    /// <param name="temperature">New finite, strictly positive temperature in objective units.</param>
    /// <exception cref="ArgumentOutOfRangeException">The temperature is nonfinite or nonpositive.</exception>
    public void SetTemperature( // Sets the effective temperature for subsequent acceptance decisions.
        double temperature) // New finite, strictly positive temperature in objective units.
    { // Limit intermediate state for SetTemperature to the current operation.
        if (!double.IsFinite(temperature) || // Reject the invalid input or state before the remaining operation can use it.
            temperature <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(temperature)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        Temperature = // Set the temperature for later work on this path.
            temperature; // Use this value for the temperature update.
    } // Return control to the caller after SetTemperature completes.

    /// <summary>Accepts a non-worsening transition or samples the Metropolis rule for a worsening one.</summary>
    /// <param name="context">Supplies the transition quality, objective sense, and two objective values.</param>
    /// <param name="random">Run-owned source for the uniform draw on a worsening transition.</param>
    /// <returns>Whether the optimizer should retain the candidate.</returns>
    /// <exception cref="ArgumentNullException">The random source is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A worsening transition supplies an unsupported sense or nonfinite degradation.</exception>
    /// <remarks>The supplied quality must describe the two objectives under the supplied sense.</remarks>
    public bool ShouldAccept( // Accepts a non-worsening transition or samples the Metropolis rule for a worsening one.
        in TrajectoryAcceptanceContext context, // Supplies the transition quality, objective sense, and two objective values.
        IRandomSource random) // Run-owned source for the uniform draw on a worsening transition.
    { // Prepare the local state needed to produce the result of ShouldAccept.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        // Skipping the draw here keeps the stream aligned with the worsening decisions.
        if (context.Quality != // Handle the case where the compared values differ.
            TrajectoryTransitionQuality.Worsening) // Compare the preceding value against this reference.
        { // Resolve this case immediately instead of running the rest of the operation.
            return true; // Report the affirmative outcome for this path.
        } // Continue into the remaining work only when this early-return condition does not hold.

        // Orient the objective change so that a worsening move has a positive loss.
        double degradation = // Keep the degradation local to the operation that uses it below.
            ComputeDegradation( // Compute degradation from the inputs supplied in the following call.
                context.Sense, // Pass the configured optimization direction to ComputeDegradation.
                context.CurrentObjective, // Use context's current objective as an input to ComputeDegradation.
                context.CandidateObjective); // Use context's candidate objective as an input to ComputeDegradation.

        // Use the loss-to-temperature ratio as the dimensionless exponent.
        double probability = // Keep the probability local to the operation that uses it below.
            AcceptanceProbability( // Compute probability from the inputs supplied in the following call.
                degradation, // Supply degradation as input 1 to AcceptanceProbability.
                Temperature); // Supply Temperature as input 2 to AcceptanceProbability.

        return // Use the comparison outcome as the method's result.
            random.NextDouble() < // Draw the stochastic input from the current random source.
            probability; // Use the probability on the right side of the range comparison.
    } // End ShouldAccept after resolving its result or failure path.

    /// <summary>Computes the objective loss in the direction opposite to improvement.</summary>
    /// <param name="sense">Whether smaller or larger objective values are preferred.</param>
    /// <param name="currentObjective">Objective before the move.</param>
    /// <param name="candidateObjective">Objective at the proposed point.</param>
    /// <returns>The objective loss, clamped to zero for finite equal or improving values.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The optimization sense is unsupported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Computes the objective loss in the direction opposite to improvement.
    public static double ComputeDegradation( // Expose the result of compute degradation through the double contract.
        OptimizationSense sense, // Whether smaller or larger objective values are preferred.
        double currentObjective, // Objective before the move.
        double candidateObjective) // Objective at the proposed point.
    { // Perform this calculation using local intermediate values.
        return // Return the result produced by ComputeDegradation directly to the caller.
            TrajectoryObjectiveComparison.ComputeDegradation( // Compute the value returned to the caller at this exit point.
                sense, // Pass the objective direction to ComputeDegradation.
                currentObjective, // Pass the incumbent objective to ComputeDegradation.
                candidateObjective); // Pass the proposed candidate objective to ComputeDegradation.
    } // Complete the calculation before returning to the surrounding algorithm.

    /// <summary>Computes the Metropolis retention probability for a given objective loss.</summary>
    /// <param name="degradation">Finite, nonnegative objective loss.</param>
    /// <param name="temperature">Finite, positive effective temperature in the same units as the loss.</param>
    /// <returns>One for zero loss, otherwise the exponential of minus the loss divided by temperature.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The loss or temperature is outside its domain.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Computes the Metropolis retention probability for a given objective loss.
    public static double AcceptanceProbability( // Expose the result of acceptance probability through the double contract.
        double degradation, // Finite, nonnegative objective loss.
        double temperature) // Finite, positive effective temperature in the same units as the loss.
    { // Prepare the local state needed to produce the result of AcceptanceProbability.
        if (!double.IsFinite(degradation) || // Reject the invalid input or state before the remaining operation can use it.
            degradation < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(degradation)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(temperature) || // Reject the invalid input or state before the remaining operation can use it.
            temperature <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(temperature)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        // The zero-loss endpoint is exactly one and needs no exponential evaluation.
        if (degradation == 0.0) // Apply the case that requires these values to match.
        { // Resolve this case immediately instead of running the rest of the operation.
            return 1.0; // Report the fixed numeric outcome for this case.
        } // Continue into the remaining work only when this early-return condition does not hold.

        return // Return the result produced by Exp directly to the caller.
            Math.Exp( // Compute the value returned to the caller at this exit point.
                -degradation / // Use this value as the numerator.
                temperature); // Use the current temperature as the normalization divisor.
    } // End AcceptanceProbability after resolving its result or failure path.
} // End the scope of the members that make up MetropolisAcceptancePolicy.