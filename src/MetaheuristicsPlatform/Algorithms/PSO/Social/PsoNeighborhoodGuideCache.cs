using MetaheuristicsPlatform.Algorithms.PSO.Execution;
using MetaheuristicsPlatform.Algorithms.PSO.Topologies;
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Algorithms.PSO.Social;

/// <summary>
/// Precomputes the best informer used by canonical PSO.
/// </summary>
internal static class PsoNeighborhoodGuideCache
{ // Keep the implementation and owned state for PsoNeighborhoodGuideCache within this type.
    internal static void Fill(
        int[] guides,
        PsoSocialContext context,
        IPsoTopology topology,
        PsoExecutionOptions execution,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    {
        if (guides.Length != context.SwarmSize)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Guide buffer length must equal swarm size.",
                nameof(guides));
        } // Continue into the operation only when the guard permits it.

        if (topology is FullyConnectedTopology)
        {
            int globalBest = 0;
            double globalBestFitness =
                context.GetPersonalBestFitness(0);

            for (int particle = 1;
                 particle < context.SwarmSize;
                 particle++)
            { // Process the current item selected by the particle index.
                double fitness =
                    context.GetPersonalBestFitness(
                        particle);

                if (context.Sense.IsBetter(
                    fitness,
                    globalBestFitness))
                {
                    globalBest = particle;
                    globalBestFitness = fitness;
                }
            } // Finish the current indexed update before advancing particle.

            Array.Fill(
                guides,
                globalBest);

            return;
        }

        PsoRangeExecutor.ForParticles(
            context.SwarmSize,
            context.Dimension,
            execution,
            (start, end) =>
            {
                for (int particle = start;
                     particle < end;
                     particle++)
                { // Process the current item selected by the particle index.
                    guides[particle] =
                        BestNeighborhoodGuideSelector.Select(
                            particle,
                            context);
                } // Finish the current indexed update before advancing particle.
            },
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    }
} // End the scope of the members that make up PsoNeighborhoodGuideCache.