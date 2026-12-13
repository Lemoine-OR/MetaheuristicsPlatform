using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Algorithms.PSO.Social;

/// <summary>
/// Selects the best personal-best position among topology-defined informers.
/// </summary>
public static class BestNeighborhoodGuideSelector
{ // Keep the implementation and owned state for BestNeighborhoodGuideSelector within this type.
    /// <summary>Returns the best informer index for a particle.</summary>
    public static int Select( // Returns the best informer index for a particle.
        int particle,
        PsoSocialContext context)
    {
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.

        ReadOnlySpan<int> neighbors =
            context.Graph.GetNeighbors(particle);

        if (neighbors.IsEmpty)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                $"Particle {particle} has no informers.");
        } // Continue into the operation only when the guard permits it.

        int best = neighbors[0];
        double bestFitness =
            context.GetPersonalBestFitness(best);

        for (int i = 1; i < neighbors.Length; i++)
        { // Process the current item selected by the i index.
            int candidate = neighbors[i];
            double candidateFitness =
                context.GetPersonalBestFitness(candidate);

            if (context.Sense.IsBetter(
                candidateFitness,
                bestFitness))
            {
                best = candidate;
                bestFitness = candidateFitness;
            }
        } // Finish the current indexed update before advancing i.

        return best;
    }
} // End the scope of the members that make up BestNeighborhoodGuideSelector.