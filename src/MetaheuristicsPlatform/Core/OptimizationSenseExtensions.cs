namespace MetaheuristicsPlatform.Core;

/// <summary>
/// Provides comparison helpers consistent across all metaheuristics.
/// </summary>
public static class OptimizationSenseExtensions
{ // Keep the implementation and owned state for OptimizationSenseExtensions within this type.
    /// <summary>
    /// Returns whether <paramref name="candidate"/> improves on <paramref name="incumbent"/>.
    /// NaN candidates are never considered improvements.
    /// </summary>
    /// <param name="sense">Direction in which the objective improves.</param>
    /// <param name="candidate">Proposed objective value.</param>
    /// <param name="incumbent">Objective value currently held as best.</param>
    /// <returns>True when the candidate strictly improves on the incumbent, or replaces an incumbent that is NaN.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Both objectives are comparable and the sense is unsupported.</exception>
    public static bool IsBetter(this OptimizationSense sense, double candidate, double incumbent)
    { // Prepare the local state needed to produce the result of IsBetter.
        if (double.IsNaN(candidate))
        {
            return false; // Report that the tested condition fails on this path.
        }

        if (double.IsNaN(incumbent))
        {
            return true; // Report that the tested condition holds on this path.
        }

        return sense switch
        { // Choose an outcome according to the incoming mode or category.
            OptimizationSense.Minimize => candidate < incumbent,
            OptimizationSense.Maximize => candidate > incumbent,
            _ => throw new ArgumentOutOfRangeException(nameof(sense), sense, "Unsupported optimization sense.") // Use this fallback for modes that have no more specific branch.
        };
    } // End IsBetter after resolving its result or failure path.

    /// <summary>
    /// Returns whether a target objective value has been reached.
    /// </summary>
    /// <param name="sense">Direction in which the objective improves.</param>
    /// <param name="bestFitness">Best objective value observed by the run.</param>
    /// <param name="targetFitness">Inclusive threshold expressed in objective units.</param>
    /// <returns>True when a non-NaN best objective equals or exceeds the target in the improving direction.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Neither value is NaN and the sense is unsupported.</exception>
    public static bool IsTargetReached(this OptimizationSense sense, double bestFitness, double targetFitness) // Returns whether a target objective value has been reached.
    { // Prepare the local state needed to produce the result of IsTargetReached.
        if (double.IsNaN(bestFitness) || double.IsNaN(targetFitness))
        {
            return false; // Report that the tested condition fails on this path.
        }

        return sense switch
        { // Choose an outcome according to the incoming mode or category.
            OptimizationSense.Minimize => bestFitness <= targetFitness,
            OptimizationSense.Maximize => bestFitness >= targetFitness,
            _ => throw new ArgumentOutOfRangeException(nameof(sense), sense, "Unsupported optimization sense.") // Use this fallback for modes that have no more specific branch.
        };
    } // End IsTargetReached after resolving its result or failure path.

    /// <summary>
    /// Gets the worst possible initial best value for the specified sense.
    /// </summary>
    /// <param name="sense">Direction in which the objective improves.</param>
    /// <returns>Positive infinity for minimization or negative infinity for maximization.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The sense is unsupported.</exception>
    public static double WorstValue(this OptimizationSense sense) => // Gets the worst possible initial best value for the specified sense.
        sense switch
        { // Choose an outcome according to the incoming mode or category.
            OptimizationSense.Minimize => double.PositiveInfinity,
            OptimizationSense.Maximize => double.NegativeInfinity,
            _ => throw new ArgumentOutOfRangeException(nameof(sense), sense, "Unsupported optimization sense.") // Use this fallback for modes that have no more specific branch.
        };
} // End the scope of the members that make up OptimizationSenseExtensions.