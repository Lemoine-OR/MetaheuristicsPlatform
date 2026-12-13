namespace MetaheuristicsPlatform.Core; // Keep the following types in the MetaheuristicsPlatform.Core namespace.

/// <summary>
/// Provides comparison helpers consistent across all metaheuristics.
/// </summary>
public static class OptimizationSenseExtensions // Keep the state and operations for OptimizationSenseExtensions together.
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
    public static bool IsBetter(this OptimizationSense sense, double candidate, double incumbent) // Expose the result of is better through the bool contract.
    { // Prepare the local state needed to produce the result of IsBetter.
        if (double.IsNaN(candidate)) // Use the predicate's outcome to decide whether to enter the guarded work.
        { // Resolve this case immediately instead of running the rest of the operation.
            return false; // Report that the tested condition fails on this path.
        } // Continue into the remaining work only when this early-return condition does not hold.

        if (double.IsNaN(incumbent)) // Use the predicate's outcome to decide whether to enter the guarded work.
        { // Resolve this case immediately instead of running the rest of the operation.
            return true; // Report that the tested condition holds on this path.
        } // Continue into the remaining work only when this early-return condition does not hold.

        return sense switch // Select the case or result associated with the current selector value.
        { // Choose an outcome according to the incoming mode or category.
            OptimizationSense.Minimize => candidate < incumbent, // Supply the result associated with this explicit selector value.
            OptimizationSense.Maximize => candidate > incumbent, // Supply the result associated with this explicit selector value.
            _ => throw new ArgumentOutOfRangeException(nameof(sense), sense, "Unsupported optimization sense.") // Use this fallback for modes that have no more specific branch.
        }; // Return the result of this expression to the caller.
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
        if (double.IsNaN(bestFitness) || double.IsNaN(targetFitness)) // Take this branch when any of the stated alternatives holds.
        { // Resolve this case immediately instead of running the rest of the operation.
            return false; // Report that the tested condition fails on this path.
        } // Continue into the remaining work only when this early-return condition does not hold.

        return sense switch // Select the case or result associated with the current selector value.
        { // Choose an outcome according to the incoming mode or category.
            OptimizationSense.Minimize => bestFitness <= targetFitness, // Supply the result associated with this explicit selector value.
            OptimizationSense.Maximize => bestFitness >= targetFitness, // Supply the result associated with this explicit selector value.
            _ => throw new ArgumentOutOfRangeException(nameof(sense), sense, "Unsupported optimization sense.") // Use this fallback for modes that have no more specific branch.
        }; // Return the result of this expression to the caller.
    } // End IsTargetReached after resolving its result or failure path.

    /// <summary>
    /// Gets the worst possible initial best value for the specified sense.
    /// </summary>
    /// <param name="sense">Direction in which the objective improves.</param>
    /// <returns>Positive infinity for minimization or negative infinity for maximization.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The sense is unsupported.</exception>
    public static double WorstValue(this OptimizationSense sense) => // Gets the worst possible initial best value for the specified sense.
        sense switch // Produce the result of WorstValue from this expression.
        { // Choose an outcome according to the incoming mode or category.
            OptimizationSense.Minimize => double.PositiveInfinity, // Supply the result associated with this explicit selector value.
            OptimizationSense.Maximize => double.NegativeInfinity, // Supply the result associated with this explicit selector value.
            _ => throw new ArgumentOutOfRangeException(nameof(sense), sense, "Unsupported optimization sense.") // Use this fallback for modes that have no more specific branch.
        }; // Expose the result of worst value through the double contract.
} // End the scope of the members that make up OptimizationSenseExtensions.