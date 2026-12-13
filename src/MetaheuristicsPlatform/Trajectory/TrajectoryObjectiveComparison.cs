using System.Runtime.CompilerServices;
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Trajectory;

/// <summary>Compares trajectory objective values and classifies proposed transitions.</summary>
public static class TrajectoryObjectiveComparison
{
    /// <summary>Tests for strict improvement in the configured optimization direction.</summary>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="candidate">Candidate considered by the operation.</param>
    /// <param name="reference">The reference objective in the comparison.</param>
    /// <returns>Whether the candidate improves upon the reference.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsBetter(
        OptimizationSense sense,
        double candidate,
        double reference) =>
        sense switch
        {
            OptimizationSense.Minimize =>
                candidate < reference,

            OptimizationSense.Maximize =>
                candidate > reference,

            _ =>
                throw new ArgumentOutOfRangeException(
                    nameof(sense))
        };

    /// <summary>Tests whether the candidate has the same objective as the reference.</summary>
    /// <param name="candidate">Candidate considered by the operation.</param>
    /// <param name="reference">The reference objective in the comparison.</param>
    /// <returns>Whether their objective values are equivalent.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsEqual(
        double candidate,
        double reference) =>
        candidate == reference;

    /// <summary>
    /// Returns the non-negative objective degradation of a candidate relative to
    /// the current solution. Improving and equal candidates have zero degradation.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double ComputeDegradation(
        OptimizationSense sense,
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
                    throw new ArgumentOutOfRangeException(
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
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TrajectoryTransitionQuality Classify(
        OptimizationSense sense,
        double candidate,
        double current)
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
}