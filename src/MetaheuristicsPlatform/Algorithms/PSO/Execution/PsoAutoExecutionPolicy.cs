namespace MetaheuristicsPlatform.Algorithms.PSO.Execution;

/// <summary>
/// CPU-scaled Auto policy for homogeneous PSO particle movement.
/// Calibrated from the first benchmark campaign and intentionally conservative.
/// </summary>
public static class PsoAutoExecutionPolicy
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
    {
        if (particleCount <= 1 ||
            dimension <= 0 ||
            processorCount <= 1)
        {
            return false;
        }

        long work =
            (long)particleCount *
            dimension; // Use the number of decision coordinates in the multiplicative term.

        int minimumParticles =
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                16,
                2 * processorCount);

        long minimumWork =
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                1_024L,
                160L * processorCount);

        return
            particleCount >= minimumParticles &&
            work >= minimumWork;
    }
} // End the scope of the members that make up PsoAutoExecutionPolicy.