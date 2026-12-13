using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multimodal; // Use the shared result contract for searches reporting multiple optima.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.DynamicNicheSharingGa; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multimodal.DynamicNicheSharingGa namespace.

/// <summary>Implements Dynamic Niche Sharing Genetic Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous multimodal optimization</remarks>
public sealed class DynamicNicheSharingGaOptimizer : // Keep the state and operations for DynamicNicheSharingGaOptimizer together.
    IMultimodalOptimizer<DynamicNicheSharingGaParameters> // Provide the IMultimodalOptimizer<DynamicNicheSharingGaParameters> contract through this implementation.
{ // Keep the implementation and owned state for DynamicNicheSharingGaOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.DynamicNicheSharingGa, // Set the id for later work on this path.
            Name = "Dynamic Niche Sharing Genetic Algorithm", // Set the constructed object's name before using it.
            Acronym = "DNS-GA", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
            Mechanisms = MetaheuristicMechanism.EvolutionaryOperators | MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    DynamicNicheSharingGaOptimizerReferences.Primary // Set entry 0 in the ordered data supplied by this initializer.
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
    DynamicNicheSharingGaParameters parameters, // Algorithm-specific configuration for this run.
    OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
    CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
{ // Enter the optimization pipeline for the supplied problem and controls.
    ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
    ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
    parameters.Validate(); // Reject inconsistent search settings before using them.

    IRandomSource random = // Resolve the random source used by the operations that follow.
        MultimodalToolkit.CreateRandom( // Compute the caller's random stream using the operation and inputs below.
            options, // Use the configured execution controls when building the requested state or component.
            out ulong seed); // Receive the seed produced by CreateRandom in this scope.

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

        List<MultimodalCandidate> offspring = // Keep the offspring local to the operation that uses it below.
            new(parameters.PopulationSize); // Construct the value used for offspring before invoking its consumers.

        while (offspring.Count < parameters.PopulationSize) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            MultimodalCandidate first = // Keep the first local to the operation that uses it below.
                population[ // Provide the initial value for the first.
                    random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                        population.Count)]; // Set the exclusive upper endpoint of the integer draw.

            MultimodalCandidate second = // Keep the second local to the operation that uses it below.
                population[ // Provide the initial value for the second.
                    random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                        population.Count)]; // Set the exclusive upper endpoint of the integer draw.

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

            offspring.Add( // Retain the supplied entry in the destination collection.
                MultimodalToolkit.Evaluate( // Use the value computed by Evaluate as an input to Add.
                    problem, // Supply the problem definition to the evaluation operation.
                    child, // Supply child as input 2 to Evaluate.
                    ref evaluations)); // Supply the objective-evaluation count to the evaluation operation.
        } // Return to the condition before attempting another pass.

        List<MultimodalCandidate> union = // Keep the union local to the operation that uses it below.
            new(population.Count + offspring.Count); // Construct the value used for union before invoking its consumers.

        union.AddRange(population); // Append the supplied group of entries in one operation.
        union.AddRange(offspring); // Append the supplied group of entries in one operation.

        population = // Update the parent population for the current search step.
            SelectBySharedFitness(union, parameters.PopulationSize, parameters.SharingAlpha, problem.Sense); // Use the result of SelectBySharedFitness to refresh the population.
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

    private static List<MultimodalCandidate> SelectBySharedFitness( // Expose the result of select by shared fitness through the List<MultimodalCandidate> contract.
        IReadOnlyList<MultimodalCandidate> population, // Use the parent population supplied by the caller.
        int populationSize, // Use the number of active candidates rather than the allocated population capacity.
        double alpha, // Receive the alpha through the double contract.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        double radius = // Keep the radius local to the operation that uses it below.
            DynamicSharingRadius(population); // Use the result of DynamicSharingRadius as the radius for subsequent work.

        double minimumKey = // Keep the minimum key local to the operation that uses it below.
            population.Min(candidate => // Use the result of Min as the minimum key for subsequent work.
                MultimodalToolkit.Key( // Supply the final input to Key before using its outcome.
                    candidate.Objective, // Use candidate's objective as an input to Key.
                    sense)); // Pass the objective direction to Key.

        for (int i = 0; i < population.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            double sharing = 0.0; // Keep the sharing local to the operation that uses it below.

            for (int j = 0; j < population.Count; j++) // Process the indexed range using j to select the current entry.
            { // Process the current item selected by the j index.
                double distance = // Compute the computed distance once for the operations that follow.
                    MultimodalToolkit.Distance( // Compute the computed distance using the operation and inputs below.
                        population[i].Position, // Read the position value for Distance.
                        population[j].Position); // Read the position value for Distance.

                if (distance >= radius) // Enter this case when the value reaches the upper side of the comparison boundary.
                    continue; // Leave this entry out of the remaining work for the current pass.

                sharing += // Accumulate this contribution in the sharing.
                    1.0 - // Use this value as the starting value of the difference.
                    Math.Pow( // Apply the specified exponent to the supplied base.
                        distance / radius, // Use the normalized result as input 1 to Pow.
                        alpha); // Supply alpha as input 2 to Pow.
            } // Finish the current indexed update before advancing j.

            double shiftedFitness = // Keep the shifted fitness local to the operation that uses it below.
                MultimodalToolkit.Key( // Use this value as the starting value of the difference.
                    population[i].Objective, // Read the objective value for Key.
                    sense) - // Pass the objective direction to Key.
                minimumKey + // Subtract the minimum key from the first term.
                1.0; // Include this value in the accumulated sum.

            population[i].Score = // Update the score on the existing instance.
                shiftedFitness * // Use the shifted fitness as a factor in the product.
                Math.Max(sharing, 1.0); // Use this value as a factor in the product.
        } // Finish the current indexed update before advancing i.

        return population // Return the result produced by ToList directly to the caller.
            .OrderBy(candidate => candidate.Score) // Apply the stated ordering key to the sequence.
            .Take(populationSize) // Restrict the sequence to the requested number of leading entries.
            .ToList(); // Materialize the sequence for stable indexed access or local changes.
    } // Return the selected item or outcome before the caller applies the next update.

    private static double DynamicSharingRadius( // Expose the result of dynamic sharing radius through the double contract.
        IReadOnlyList<MultimodalCandidate> population) // Use the parent population supplied by the caller.
    { // Prepare the local state needed to produce the result of DynamicSharingRadius.
        return Math.Max( // Return the result of the operation configured by the following arguments.
            MultimodalToolkit.MedianNearestNeighborDistance( // Use this as the first value in the max comparison.
                population), // Use the parent population as an input to the comparison.
            1e-12); // Compare against this second value before choosing the max.
    } // End DynamicSharingRadius after resolving its result or failure path.

} // End the scope of the members that make up DynamicNicheSharingGaOptimizer.
