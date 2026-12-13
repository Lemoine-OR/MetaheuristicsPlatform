using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the MetaheuristicsPlatform.Algorithms.PSO.Execution contracts into scope for this file.
using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the MetaheuristicsPlatform.Algorithms.PSO.Topologies contracts into scope for this file.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Algorithms.PSO.Social; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Social namespace.

/// <summary>
/// Precomputes the best informer used by canonical PSO.
/// </summary>
internal static class PsoNeighborhoodGuideCache // Keep the state and operations for PsoNeighborhoodGuideCache together.
{ // Keep the implementation and owned state for PsoNeighborhoodGuideCache within this type.
    internal static void Fill( // Perform fill using the supplied inputs.
        int[] guides, // Receive the guides through the int[] contract.
        PsoSocialContext context, // Use the context carrying run state and services supplied by the caller.
        IPsoTopology topology, // Receive the topology through the IPsoTopology contract.
        PsoExecutionOptions execution, // Receive the execution through the PsoExecutionOptions contract.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Limit intermediate state for Fill to the current operation.
        if (guides.Length != context.SwarmSize) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Guide buffer length must equal swarm size.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(guides)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        if (topology is FullyConnectedTopology) // Finish evaluating the condition before choosing the permitted path.
        { // Keep the work that depends on this condition within the guarded path.
            int globalBest = 0; // Initialize the global best solution before accumulating contributions.
            double globalBestFitness = // Keep the global best fitness local to the operation that uses it below.
                context.GetPersonalBestFitness(0); // Use the result of GetPersonalBestFitness as the global best fitness for subsequent work.

            for (int particle = 1; // Process the particle at the current swarm index.
                 particle < context.SwarmSize; // Keep this pass within the range ending at context.SwarmSize.
                 particle++) // Advance the index of the particle being processed after accounting for the current item.
            { // Process the current item selected by the particle index.
                double fitness = // Compute the fitness data once for the operations that follow.
                    context.GetPersonalBestFitness( // Compute the fitness data using the operation and inputs below.
                        particle); // Supply the index of the particle being processed to the evaluation operation.

                if (context.Sense.IsBetter( // Use the predicate's outcome to decide whether to enter the guarded work.
                    fitness, // Pass the fitness data to IsBetter.
                    globalBestFitness)) // Supply globalBestFitness as input 2 to IsBetter.
                { // Enter the replacement path only for a better objective under the configured sense.
                    globalBest = particle; // Update the global best solution for the current search step.
                    globalBestFitness = fitness; // Set the global best fitness for later work on this path.
                } // Keep the improvement update within the successful comparison branch.
            } // Finish the current indexed update before advancing particle.

            Array.Fill( // Initialize the selected region with a uniform value.
                guides, // Supply guides as input 1 to Fill.
                globalBest); // Pass the global best solution to Fill.

            return; // Exit this path before performing the remaining work of the operation.
        } // Rejoin the enclosing operation after handling this condition.

        PsoRangeExecutor.ForParticles( // Perform the for particles operation before continuing with this path.
            context.SwarmSize, // Use context's swarm size as an input to ForParticles.
            context.Dimension, // Pass the number of decision coordinates to ForParticles.
            execution, // Supply execution as input 3 to ForParticles.
            (start, end) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                for (int particle = start; // Process the particle at the current swarm index.
                     particle < end; // Keep this pass within the range ending at end.
                     particle++) // Advance the index of the particle being processed after accounting for the current item.
                { // Process the current item selected by the particle index.
                    guides[particle] = // Store this step's value in the selected entry of guides.
                        BestNeighborhoodGuideSelector.Select( // Use the result of Select to refresh the selected buffer entry.
                            particle, // Use the index of the particle being processed when determining the next selection.
                            context); // Use the context carrying run state and services when determining the next selection.
                } // Finish the current indexed update before advancing particle.
            }, // Finish supplying this expression's values before proceeding to its consumer.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // Return control to the caller after Fill completes.
} // End the scope of the members that make up PsoNeighborhoodGuideCache.