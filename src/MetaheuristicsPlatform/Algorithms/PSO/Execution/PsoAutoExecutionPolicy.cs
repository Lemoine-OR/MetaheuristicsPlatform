namespace MetaheuristicsPlatform.Algorithms.PSO.Execution; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Execution namespace.

/// <summary>
/// CPU-scaled Auto policy for homogeneous PSO particle movement.
/// Calibrated from the first benchmark campaign and intentionally conservative.
/// </summary>
public static class PsoAutoExecutionPolicy // Keep the state and operations for PsoAutoExecutionPolicy together.
{ // Keep the implementation and owned state for PsoAutoExecutionPolicy within this type.
    /// <summary>Decides whether to dispatch the iteration concurrently under the execution policy.</summary>
    /// <param name="particleCount">The number of particles in the swarm.</param>
    /// <param name="dimension">The number of coordinates in each candidate.</param>
    /// <param name="processorCount">The processor count considered by the scheduling heuristic.</param>
    /// <returns>Whether concurrent execution is selected.</returns>
    public static bool ShouldParallelize( // Decides whether to dispatch the iteration concurrently under the execution policy.
        int particleCount, // The number of particles in the swarm.
        int dimension, // The number of coordinates in each candidate.
        int processorCount) // The processor count considered by the scheduling heuristic.
    { // Prepare the local state needed to produce the result of ShouldParallelize.
        if (particleCount <= 1 || // Take this branch when any of the stated alternatives holds.
            dimension <= 0 || // Allow this condition as an alternative to the preceding predicate.
            processorCount <= 1) // Allow this final alternative to satisfy the branch condition.
        { // Apply the case selected by the size of the inputs or current state.
            return false; // Report the negative outcome for this path.
        } // Finish processing the size-dependent case.

        long work = // Keep the work local to the operation that uses it below.
            (long)particleCount * // Use this value as a factor in the product.
            dimension; // Use the number of decision coordinates in the multiplicative term.

        int minimumParticles = // Keep the minimum particles local to the operation that uses it below.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                16, // Use this as the first value in the max comparison.
                2 * processorCount); // Compare against this second value before choosing the max.

        long minimumWork = // Keep the minimum work local to the operation that uses it below.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                1_024L, // Use this as the first value in the max comparison.
                160L * processorCount); // Compare against this second value before choosing the max.

        return // Return the result of this expression to the caller.
            particleCount >= minimumParticles && // Compute the value returned to the caller at this exit point.
            work >= minimumWork; // Return the result of this expression to the caller.
    } // End ShouldParallelize after resolving its result or failure path.
} // End the scope of the members that make up PsoAutoExecutionPolicy.