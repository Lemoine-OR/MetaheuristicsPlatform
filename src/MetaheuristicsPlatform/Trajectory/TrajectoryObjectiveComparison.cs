using System.Runtime.CompilerServices;
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Trajectory;

/// <summary>Compares trajectory objective values and classifies proposed transitions.</summary>
public static class TrajectoryObjectiveComparison // Compares trajectory objective values and classifies proposed transitions.
{ // Keep the implementation and owned state for TrajectoryObjectiveComparison within this type.
    /// <summary>Tests for strict improvement in the configured optimization direction.</summary>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="candidate">Candidate considered by the operation.</param>
    /// <param name="reference">The reference objective in the comparison.</param>
    /// <returns>Whether the candidate improves upon the reference.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Tests for strict improvement in the configured optimization direction.
    public static bool IsBetter(
        OptimizationSense sense, // Direction in which objective values are compared.
        double candidate, // Candidate considered by the operation.
        double reference) => // The reference objective in the comparison.
        sense switch
        { // Choose an outcome according to the incoming mode or category.
            OptimizationSense.Minimize => // Resolve the result for this explicit selection case.
                candidate < reference,

            OptimizationSense.Maximize => // Resolve the result for this explicit selection case.
                candidate > reference,

            _ => // Use this fallback for modes that have no more specific branch.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(sense)) // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        };

    /// <summary>Tests whether the candidate has the same objective as the reference.</summary>
    /// <param name="candidate">Candidate considered by the operation.</param>
    /// <param name="reference">The reference objective in the comparison.</param>
    /// <returns>Whether their objective values are equivalent.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Tests whether the candidate has the same objective as the reference.
    public static bool IsEqual(
        double candidate, // Candidate considered by the operation.
        double reference) => // The reference objective in the comparison.
        candidate == reference;

    /// <summary>
    /// Returns the non-negative objective degradation of a candidate relative to
    /// the current solution. Improving and equal candidates have zero degradation.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double ComputeDegradation(
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double currentObjective, // Receive the objective already associated with the incumbent solution.
        double candidateObjective) // Use the proposed candidate objective supplied by the caller.
    { // Perform this calculation using local intermediate values.
        double degradation =
            sense switch
            { // Choose an outcome according to the incoming mode or category.
                OptimizationSense.Minimize => // Resolve the result for this explicit selection case.
                    candidateObjective - // Use the proposed candidate objective as the starting value of the difference.
                    currentObjective, // Use the incumbent objective as the reference being subtracted.

                OptimizationSense.Maximize => // Resolve the result for this explicit selection case.
                    currentObjective - // Use the incumbent objective as the starting value of the difference.
                    candidateObjective, // Use the proposed candidate objective as the reference being subtracted.

                _ => // Use this fallback for modes that have no more specific branch.
                    throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                        nameof(sense)) // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
            };

        return Math.Max( // Return the result of the operation configured by the following arguments.
            0.0, // Use this as the first value in the max comparison.
            degradation); // Compare against this second value before choosing the max.
    } // Complete the calculation before returning to the surrounding algorithm.

    /// <summary>Classifies a candidate objective relative to the incumbent.</summary>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="candidate">Candidate considered by the operation.</param>
    /// <param name="current">The incumbent objective in the comparison.</param>
    /// <returns>The move quality in the specified optimization direction.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Classifies a candidate objective relative to the incumbent.
    public static TrajectoryTransitionQuality Classify(
        OptimizationSense sense, // Direction in which objective values are compared.
        double candidate, // Candidate considered by the operation.
        double current) // The incumbent objective in the comparison.
    { // Prepare the local state needed to produce the result of Classify.
        if (IsBetter(
                sense, // Pass the objective direction to IsBetter.
                candidate, // Pass the candidate solution to IsBetter.
                current)) // Pass the incumbent solution to IsBetter.
        { // Enter the replacement path only for a better objective under the configured sense.
            return
                TrajectoryTransitionQuality.Improving;
        } // Keep the improvement update within the successful comparison branch.

        if (IsEqual(
                candidate, // Pass the candidate solution to IsEqual.
                current)) // Pass the incumbent solution to IsEqual.
        { // Resolve this case immediately instead of running the rest of the operation.
            return
                TrajectoryTransitionQuality.Equal;
        } // Continue into the remaining work only when this early-return condition does not hold.

        return
            TrajectoryTransitionQuality.Worsening;
    } // End Classify after resolving its result or failure path.
} // End the scope of the members that make up TrajectoryObjectiveComparison.