namespace MetaheuristicsPlatform.Algorithms.PSO.ComprehensiveLearning; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.ComprehensiveLearning namespace.

/// <summary>Provides the learning schedule used to configure comprehensive-learning particle updates.</summary>
public static class ComprehensiveLearningPsoSchedule // Provides the learning schedule used to configure comprehensive-learning particle updates.
{ // Keep the implementation and owned state for ComprehensiveLearningPsoSchedule within this type.
    /// <summary>Computes an index-dependent probability of learning from another particle.</summary>
    /// <param name="particleIndex">The zero-based index of the particle.</param>
    /// <param name="swarmSize">The number of particles in the swarm.</param>
    /// <returns>The probability used during exemplar selection.</returns>
    public static double LearningProbability(int particleIndex, int swarmSize) // Computes an index-dependent probability of learning from another particle.
    { // Prepare the local state needed to produce the result of LearningProbability.
        if (swarmSize <= 1) throw new ArgumentOutOfRangeException(nameof(swarmSize)); // Reject the invalid input or state before the remaining operation can use it.
        if ((uint)particleIndex >= (uint)swarmSize) throw new ArgumentOutOfRangeException(nameof(particleIndex)); // Reject the invalid input or state before the remaining operation can use it.

        double exponent = // Keep the exponent local to the operation that uses it below.
            10.0 * particleIndex / (swarmSize - 1.0); // Provide the initial value for the exponent.

        return // Return the computed value without retaining local intermediate state.
            0.05 + // Include this value in the accumulated sum.
            0.45 * // Use this value as a factor in the product.
            (Math.Exp(exponent) - 1.0) / // Use this value as a factor in the product.
            (Math.Exp(10.0) - 1.0); // Use this denominator to scale the numerator.
    } // End LearningProbability after resolving its result or failure path.

    /// <summary>Computes the scheduled inertia at the current progress.</summary>
    /// <param name="completedIterations">The number of iterations completed before this update.</param>
    /// <param name="maximumIterations">The configured iteration budget.</param>
    /// <param name="initialWeight">The inertia weight at the beginning of the schedule.</param>
    /// <param name="finalWeight">The inertia weight at the end of the schedule.</param>
    /// <returns>The inertia multiplier for the particle update.</returns>
    public static double InertiaWeight( // Computes the scheduled inertia at the current progress.
        int completedIterations, // The number of iterations completed before this update.
        int maximumIterations, // The configured iteration budget.
        double initialWeight, // The inertia weight at the beginning of the schedule.
        double finalWeight) // The inertia weight at the end of the schedule.
    { // Prepare the local state needed to produce the result of InertiaWeight.
        if (maximumIterations <= 0) throw new ArgumentOutOfRangeException(nameof(maximumIterations)); // Handle the case where the iteration limit has no positive value.
        double progress = Math.Clamp((double)completedIterations / maximumIterations, 0.0, 1.0); // Keep the progress local to the operation that uses it below.
        return initialWeight + (finalWeight - initialWeight) * progress; // Return the computed value without retaining local intermediate state.
    } // End InertiaWeight after resolving its result or failure path.
} // End the scope of the members that make up ComprehensiveLearningPsoSchedule.
