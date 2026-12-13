namespace MetaheuristicsPlatform.Algorithms.SA; // Keep the following types in the MetaheuristicsPlatform.Algorithms.SA namespace.

/// <summary>
/// Statistical temperature decrement introduced by Huang, Romeo and
/// Sangiovanni-Vincentelli.
/// </summary>
/// <remarks>
/// T_(k+1) = T_k exp(-lambda T_k / sigma_k), 0 &lt; lambda &lt;= 1.
/// The original 1986 schedule also controls Markov-chain length and freezing;
/// this class implements the published temperature-decrement component.
/// </remarks>
public sealed class HuangStatisticalCoolingSchedule : // Keep the state and operations for HuangStatisticalCoolingSchedule together.
    ISimulatedAnnealingStatisticalCoolingSchedule // Provide the ISimulatedAnnealingStatisticalCoolingSchedule contract through this implementation.
{ // Keep the implementation and owned state for HuangStatisticalCoolingSchedule within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="lambda">Configured scale parameter of the Huang cooling law.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public HuangStatisticalCoolingSchedule( // Initializes the component with the supplied settings.
        double lambda = 0.6) // Configured scale parameter of the Huang cooling law.
    { // Establish the initial state of HuangStatisticalCoolingSchedule.
        if (!double.IsFinite(lambda) || // Reject the invalid input or state before the remaining operation can use it.
            lambda <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            lambda > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(lambda)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        Lambda = lambda; // Set the lambda for later work on this path.
    } // Complete HuangStatisticalCoolingSchedule construction after its initialization steps.

    /// <summary>The cooling parameter scaling the effect of observed objective variation.</summary>
    public double Lambda { get; } // The cooling parameter scaling the effect of observed objective variation.

    /// <summary>Gets the stable identifier of the cooling schedule.</summary>
    public string Id => // Expose the id through this member.
        SimulatedAnnealingCoolingScheduleIds.HuangEtAl1986; // Resolve the value returned as the id.

    /// <summary>Computes the next temperature proposed by this cooling law.</summary>
    /// <param name="context">Temperature and transition statistics available when the cooling level ends.</param>
    /// <returns>The temperature proposed for the next annealing level.</returns>
    public double GetNextTemperature( // Computes the next temperature proposed by this cooling law.
        in SimulatedAnnealingCoolingContext context) // Temperature and transition statistics available when the cooling level ends.
    { // Resolve the requested value from the available inputs and state.
        double sigma = // Keep the sigma local to the operation that uses it below.
            RequireStandardDeviation( // Compute sigma from the inputs supplied in the following call.
                in context); // Pass the context carrying run state and services to RequireStandardDeviation.

        if (sigma == 0.0) // Apply the case that requires these values to match.
        { // Resolve this case immediately instead of running the rest of the operation.
            return 0.0; // Report the fixed numeric outcome for this case.
        } // Continue into the remaining work only when this early-return condition does not hold.

        return // Return the computed value without retaining local intermediate state.
            context.CurrentTemperature * // Use this value as a factor in the product.
            Math.Exp( // Use this value as a factor in the product.
                -Lambda * // Use this value as a factor in the product.
                context.CurrentTemperature / // Use this value as a factor in the product.
                sigma); // Use this denominator to scale the numerator.
    } // End the lookup after resolving the requested value or its failure path.

    private static double RequireStandardDeviation( // Expose the result of require standard deviation through the double contract.
        in SimulatedAnnealingCoolingContext context) // Use the context carrying run state and services supplied by the caller.
    { // Prepare the local state needed to produce the result of RequireStandardDeviation.
        if (context.LevelObjectiveSamples < 2) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Huang cooling requires at least two objective samples in the completed temperature level."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        double variance = // Keep the variance local to the operation that uses it below.
            context.LevelObjectiveVariance; // Read the current level objective variance into the local variance.

        if (!double.IsFinite(variance) || // Reject the invalid input or state before the remaining operation can use it.
            variance < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Huang cooling requires a finite non-negative level objective variance."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.

        return // Return the result produced by Sqrt directly to the caller.
            Math.Sqrt( // Take the square root of the expression assembled below.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    0.0, // Use this as the first value in the max comparison.
                    variance)); // Compare against this second value before choosing the max.
    } // End RequireStandardDeviation after resolving its result or failure path.
} // End the scope of the members that make up HuangStatisticalCoolingSchedule.
