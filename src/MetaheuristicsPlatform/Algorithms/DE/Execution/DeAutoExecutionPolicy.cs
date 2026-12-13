namespace MetaheuristicsPlatform.Algorithms.DE.Execution; // Keep the following types in the MetaheuristicsPlatform.Algorithms.DE.Execution namespace.

/// <summary>
/// Calibrated shape-aware Auto policy for Differential Evolution variation.
///
/// Calibration reference:
/// Intel Core i7-6900K, 8 physical / 16 logical cores, .NET 10.
///
/// The policy intentionally requires both:
/// - enough independent target individuals to feed workers;
/// - enough total component work to amortize parallel scheduling.
///
/// This policy is DE-specific and must not be reused as a universal
/// population-metaheuristic threshold.
/// </summary>
public static class DeAutoExecutionPolicy // Keep the state and operations for DeAutoExecutionPolicy together.
{ // Keep the implementation and owned state for DeAutoExecutionPolicy within this type.
    /// <summary>Decides whether to dispatch the iteration concurrently under the execution policy.</summary>
    /// <param name="populationSize">The number of candidates in the population.</param>
    /// <param name="dimension">The number of coordinates in each candidate.</param>
    /// <param name="processorCount">The processor count considered by the scheduling heuristic.</param>
    /// <returns>Whether concurrent execution is selected.</returns>
    public static bool ShouldParallelize( // Decides whether to dispatch the iteration concurrently under the execution policy.
        int populationSize, // The number of candidates in the population.
        int dimension, // The number of coordinates in each candidate.
        int processorCount) // The processor count considered by the scheduling heuristic.
    { // Prepare the local state needed to produce the result of ShouldParallelize.
        if (populationSize <= 1 || // Take this branch when any of the stated alternatives holds.
            dimension <= 0 || // Allow this condition as an alternative to the preceding predicate.
            processorCount <= 1) // Allow this final alternative to satisfy the branch condition.
        { // Apply the case selected by the size of the inputs or current state.
            return false; // Report the negative outcome for this path.
        } // Finish processing the size-dependent case.

        int minimumPopulation = // Keep the minimum population local to the operation that uses it below.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                16, // Use this as the first value in the max comparison.
                checked( // Compare against this second value before choosing the max.
                    2 * processorCount)); // Finish establishing the local minimum population before using it below.

        long minimumWork = // Keep the minimum work local to the operation that uses it below.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                768L, // Use this as the first value in the max comparison.
                96L * processorCount); // Compare against this second value before choosing the max.

        long work = // Keep the work local to the operation that uses it below.
            (long)populationSize * // Use this value as a factor in the product.
            dimension; // Use the number of decision coordinates in the multiplicative term.

        return // Return the result of this expression to the caller.
            populationSize >= minimumPopulation && // Compute the value returned to the caller at this exit point.
            work >= minimumWork; // Return the result of this expression to the caller.
    } // End ShouldParallelize after resolving its result or failure path.

    /// <summary>Computes the population crossover point for automatic scheduling.</summary>
    /// <param name="processorCount">The processor count considered by the scheduling heuristic.</param>
    /// <returns>The minimum population for parallel execution.</returns>
    public static int GetMinimumPopulation( // Computes the population crossover point for automatic scheduling.
        int processorCount) // The processor count considered by the scheduling heuristic.
    { // Resolve the requested value from the available inputs and state.
        if (processorCount <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(processorCount)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        return Math.Max( // Return the result of the operation configured by the following arguments.
            16, // Use this as the first value in the max comparison.
            checked( // Compare against this second value before choosing the max.
                2 * processorCount)); // Return the result of this expression to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Computes the workload crossover point for automatic scheduling.</summary>
    /// <param name="processorCount">The processor count considered by the scheduling heuristic.</param>
    /// <returns>The minimum estimated work for parallel execution.</returns>
    public static long GetMinimumWork( // Computes the workload crossover point for automatic scheduling.
        int processorCount) // The processor count considered by the scheduling heuristic.
    { // Resolve the requested value from the available inputs and state.
        if (processorCount <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(processorCount)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        return Math.Max( // Return the result of the operation configured by the following arguments.
            768L, // Use this as the first value in the max comparison.
            96L * processorCount); // Compare against this second value before choosing the max.
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up DeAutoExecutionPolicy.