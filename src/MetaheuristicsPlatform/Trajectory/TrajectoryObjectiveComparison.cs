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
        {
            OptimizationSense.Minimize =>
                candidate < reference,

            OptimizationSense.Maximize =>
                candidate > reference,

            _ =>
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(sense))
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
        double currentObjective,
        double candidateObjective)
    {
        double degradation =
            sense switch
            {
                OptimizationSense.Minimize =>
                    candidateObjective -
                    currentObjective,

                OptimizationSense.Maximize =>
                    currentObjective -
                    candidateObjective,

                _ =>
                    throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                        nameof(sense))
            };

        return Math.Max(
            0.0,
            degradation);
    }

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
    {
        if (IsBetter(
                sense,
                candidate,
                current))
        {
            return
                TrajectoryTransitionQuality.Improving;
        }

        if (IsEqual(
                candidate,
                current))
        {
            return
                TrajectoryTransitionQuality.Equal;
        }

        return
            TrajectoryTransitionQuality.Worsening;
    }
} // End the scope of the members that make up TrajectoryObjectiveComparison.