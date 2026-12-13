using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Algorithms.PSO.Social; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Social namespace.

/// <summary>
/// Selects the best personal-best position among topology-defined informers.
/// </summary>
public static class BestNeighborhoodGuideSelector // Keep the state and operations for BestNeighborhoodGuideSelector together.
{ // Keep the implementation and owned state for BestNeighborhoodGuideSelector within this type.
    /// <summary>Returns the best informer index for a particle.</summary>
    public static int Select( // Returns the best informer index for a particle.
        int particle, // Use the index of the particle being processed supplied by the caller.
        PsoSocialContext context) // Use the context carrying run state and services supplied by the caller.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.

        ReadOnlySpan<int> neighbors = // Keep the neighbors local to the operation that uses it below.
            context.Graph.GetNeighbors(particle); // Use the result of GetNeighbors as the neighbors for subsequent work.

        if (neighbors.IsEmpty) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                $"Particle {particle} has no informers."); // Report the diagnostic that identifies why this path cannot proceed.
        } // Continue into the operation only when the guard permits it.

        int best = neighbors[0]; // Read the best solution retained so far from the relevant indexed position.
        double bestFitness = // Compute the best objective recorded so far once for the operations that follow.
            context.GetPersonalBestFitness(best); // Compute the best objective recorded so far using the operation and inputs below.

        for (int i = 1; i < neighbors.Length; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            int candidate = neighbors[i]; // Read the candidate solution from the relevant indexed position.
            double candidateFitness = // Compute the proposed fitness once for the operations that follow.
                context.GetPersonalBestFitness(candidate); // Compute the proposed fitness using the operation and inputs below.

            if (context.Sense.IsBetter( // Use the predicate's outcome to decide whether to enter the guarded work.
                candidateFitness, // Pass the proposed fitness to IsBetter.
                bestFitness)) // Pass the best objective recorded so far to IsBetter.
            { // Enter the replacement path only for a better objective under the configured sense.
                best = candidate; // Update the best solution retained so far for the current search step.
                bestFitness = candidateFitness; // Update the best objective recorded so far for the current search step.
            } // Keep the improvement update within the successful comparison branch.
        } // Finish the current indexed update before advancing i.

        return best; // Return the best solution retained so far to the caller.
    } // Return the selected item or outcome before the caller applies the next update.
} // End the scope of the members that make up BestNeighborhoodGuideSelector.