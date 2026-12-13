using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multimodal; // Use the shared result contract for searches reporting multiple optima.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.AdaptiveRestrictedTournamentGa; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multimodal.AdaptiveRestrictedTournamentGa namespace.

/// <summary>Implements Adaptive Restricted Tournament Selection Genetic Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous multimodal optimization</remarks>
public sealed class AdaptiveRestrictedTournamentGaOptimizer : // Keep the state and operations for AdaptiveRestrictedTournamentGaOptimizer together.
    IMultimodalOptimizer<AdaptiveRestrictedTournamentGaParameters> // Provide the IMultimodalOptimizer<AdaptiveRestrictedTournamentGaParameters> contract through this implementation.
{ // Keep the implementation and owned state for AdaptiveRestrictedTournamentGaOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.AdaptiveRestrictedTournamentGa, // Set the id for later work on this path.
            Name = "Adaptive Restricted Tournament Selection Genetic Algorithm", // Set the constructed object's name before using it.
            Acronym = "ARTS", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
            Mechanisms = MetaheuristicMechanism.EvolutionaryOperators | MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    AdaptiveRestrictedTournamentGaOptimizerReferences.Primary // Set entry 0 in the ordered data supplied by this initializer.
                } // Keep the array entries together as one ordered input.
        }; // Complete the initialized value before exposing it to subsequent work.

/// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
/// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
/// <param name="parameters">Algorithm-specific configuration for this run.</param>
/// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
/// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
/// <returns>The recorded optimization outcome.</returns>
public MultimodalOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultimodalOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        AdaptiveRestrictedTournamentGaParameters parameters, // Algorithm-specific configuration for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        parameters.Validate(); // Reject inconsistent search settings before using them.

        IRandomSource random = // Resolve the random source used by the operations that follow.
            MultimodalToolkit.CreateRandom(options, out ulong seed); // Compute the caller's random stream using the operation and inputs below.

        int evaluations = 0; // Start local evaluation accounting before this operation makes any objective calls.
        List<MultimodalCandidate> population = // Compute the parent population once for the operations that follow.
            MultimodalToolkit.Initialize( // Compute the parent population using the operation and inputs below.
                problem, // Provide the objective and representation used to prepare the algorithm state.
                parameters.PopulationSize, // Use the configured population size when building the requested state or component.
                random, // Use the caller's random stream when building the requested state or component.
                ref evaluations); // Use the objective-evaluation count when building the requested state or component.

        double mutationProbability = // Resolve how often the mutation step should act on eligible candidates.
            parameters.MutationProbability < 0.0 // Resolve mutation probability using the condition that selects the appropriate value.
                ? 1.0 / problem.SearchSpace.Dimension // Use this value when the preceding condition holds.
                : parameters.MutationProbability; // Use this alternative when the preceding condition fails.

        for (int generation = 0; // Index this pass using the configured generation limit as its boundary.
             generation < parameters.MaximumGenerations; // Keep this pass within the range ending at parameters.MaximumGenerations.
             generation++) // Advance the current generation index after accounting for the current item.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int window = // Keep the window local to the operation that uses it below.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    parameters.MinimumTournamentWindow, // Use the configured minimum tournament window for this operation.
                    Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                        population.Count, // Use this as the first value in the min comparison.
                        (int)Math.Ceiling( // Compare against this second value before choosing the min.
                            population.Count * // Use this value as a factor in the product.
                            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                                0.1, // Use this as the first value in the max comparison.
                                MultimodalToolkit.MedianNearestNeighborDistance( // Compare against this second value before choosing the max.
                                    population))))); // Use the parent population as an input to the comparison.

            for (int childIndex = 0; // Index this pass using the configured population size as its boundary.
                 childIndex < parameters.PopulationSize; // Keep this pass within the range ending at parameters.PopulationSize.
                 childIndex++) // Advance the child index before processing the next candidate.
            { // Process the current item selected by the childIndex index.
                MultimodalCandidate first = // Keep the first local to the operation that uses it below.
                    population[random.NextInt32(population.Count)]; // Provide the initial value for the first.

                MultimodalCandidate second = // Keep the second local to the operation that uses it below.
                    population[random.NextInt32(population.Count)]; // Provide the initial value for the second.

                double[] child = // Keep the child local to the operation that uses it below.
                    MultimodalToolkit.SbxChild( // Compute child from the inputs supplied in the following call.
                        first.Position, // Use first's position as an input to SbxChild.
                        second.Position, // Use second's position as an input to SbxChild.
                        problem.SearchSpace, // Use the representation and bounds attached to this problem instance.
                        random, // Pass the caller's random stream to SbxChild.
                        parameters.CrossoverProbability, // Use the configured crossover probability for this operation.
                        parameters.DistributionIndex); // Use the configured distribution index for this operation.

                MultimodalToolkit.PolynomialMutate( // Perform the polynomial mutate operation before continuing with this path.
                    child, // Supply child as input 1 to PolynomialMutate.
                    problem.SearchSpace, // Use the representation and bounds attached to this problem instance.
                    random, // Pass the caller's random stream to PolynomialMutate.
                    mutationProbability, // Supply mutationProbability as input 4 to PolynomialMutate.
                    parameters.DistributionIndex); // Use the configured distribution index for this operation.

                MultimodalCandidate offspring = // Keep the offspring local to the operation that uses it below.
                    MultimodalToolkit.Evaluate( // Compute offspring from the inputs supplied in the following call.
                        problem, // Supply the problem definition to the evaluation operation.
                        child, // Supply child as input 2 to Evaluate.
                        ref evaluations); // Supply the objective-evaluation count to the evaluation operation.

                int competitor = // Keep the competitor local to the operation that uses it below.
                    AdaptiveRestrictedCompetitor( // Compute competitor from the inputs supplied in the following call.
                        population, // Pass the parent population to AdaptiveRestrictedCompetitor.
                        offspring.Position, // Use offspring's position as an input to AdaptiveRestrictedCompetitor.
                        window, // Supply window as input 3 to AdaptiveRestrictedCompetitor.
                        random); // Pass the caller's random stream to AdaptiveRestrictedCompetitor.

                if (MultimodalToolkit.Better( // Use the predicate's outcome to decide whether to enter the guarded work.
                        offspring.Objective, // Use offspring's objective as an input to Better.
                        population[competitor].Objective, // Read the objective value for Better.
                        problem.Sense)) // Carry the problem's minimize or maximize direction into this operation.
                    population[competitor] = offspring; // Write the indexed entry from the parent population into its indexed slot.
            } // Finish the current indexed update before advancing childIndex.
        } // Finish the current indexed update before advancing generation.

        return new MultimodalOptimizationResult( // Package this path's result using MultimodalOptimizationResult.
            MultimodalToolkit.ExtractDistinctOptima( // Use the value computed by ExtractDistinctOptima as an input to MultimodalOptimizationResult.
                population, // Pass the parent population to ExtractDistinctOptima.
                problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                parameters.NicheRadius, // Use the configured niche radius for this operation.
                parameters.MaximumOptima), // Use the configured maximum optima for this operation.
            evaluations, // Pass the objective-evaluation count to MultimodalOptimizationResult.
            parameters.MaximumGenerations, // Pass the configured generation limit to MultimodalOptimizationResult.
            seed); // Pass the seed controlling the stochastic sequence to MultimodalOptimizationResult.
    } // End the run after its result or stopping path has been resolved.

    private static int AdaptiveRestrictedCompetitor( // Expose the result of adaptive restricted competitor through the int contract.
        IReadOnlyList<MultimodalCandidate> population, // Use the parent population supplied by the caller.
        ReadOnlySpan<double> offspring, // Receive the offspring through the ReadOnlySpan<double> contract.
        int window, // Receive the window through the int contract.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the local state needed to produce the result of AdaptiveRestrictedCompetitor.
        int best = // Compute the best solution retained so far once for the operations that follow.
            random.NextInt32(population.Count); // Compute the best solution retained so far using the operation and inputs below.

        double bestDistance = // Keep the best distance available while comparing subsequent candidates.
            MultimodalToolkit.Distance( // Compute best distance from the inputs supplied in the following call.
                population[best].Position, // Read the position value for Distance.
                offspring); // Supply offspring as input 2 to Distance.

        for (int i = 1; i < window; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            int index = // Keep the index local to the operation that uses it below.
                random.NextInt32(population.Count); // Draw an integer from the current random source.

            double distance = // Compute the computed distance once for the operations that follow.
                MultimodalToolkit.Distance( // Compute the computed distance using the operation and inputs below.
                    population[index].Position, // Read the position value for Distance.
                    offspring); // Supply offspring as input 2 to Distance.

            if (distance < bestDistance) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Keep the work that depends on this condition within the guarded path.
                bestDistance = distance; // Set the best distance for later work on this path.
                best = index; // Update the best solution retained so far for the current search step.
            } // Rejoin the enclosing operation after handling this condition.
        } // Finish the current indexed update before advancing i.

        return best; // Return the best solution retained so far to the caller.
    } // End AdaptiveRestrictedCompetitor after resolving its result or failure path.
} // End the scope of the members that make up AdaptiveRestrictedTournamentGaOptimizer.
