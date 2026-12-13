using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multimodal; // Use the shared result contract for searches reporting multiple optima.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.FuzzyClusteringNichingGa; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multimodal.FuzzyClusteringNichingGa namespace.

/// <summary>Implements Fuzzy-Clustering Niching Genetic Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous multimodal optimization</remarks>
public sealed class FuzzyClusteringNichingGaOptimizer : // Keep the state and operations for FuzzyClusteringNichingGaOptimizer together.
    IMultimodalOptimizer<FuzzyClusteringNichingGaParameters> // Provide the IMultimodalOptimizer<FuzzyClusteringNichingGaParameters> contract through this implementation.
{ // Keep the implementation and owned state for FuzzyClusteringNichingGaOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.FuzzyClusteringNichingGa, // Set the id for later work on this path.
            Name = "Fuzzy-Clustering Niching Genetic Algorithm", // Set the constructed object's name before using it.
            Acronym = "FCN-GA", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
            Mechanisms = MetaheuristicMechanism.EvolutionaryOperators | MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    FuzzyClusteringNichingGaOptimizerReferences.Primary // Set entry 0 in the ordered data supplied by this initializer.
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
    FuzzyClusteringNichingGaParameters parameters, // Algorithm-specific configuration for this run.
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
            SelectByFuzzyClusters(union, parameters.PopulationSize, parameters.ClusterCount, parameters.Fuzziness, problem.Sense); // Use the result of SelectByFuzzyClusters to refresh the population.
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

    private static List<MultimodalCandidate> SelectByFuzzyClusters( // Expose the result of select by fuzzy clusters through the List<MultimodalCandidate> contract.
        IReadOnlyList<MultimodalCandidate> population, // Use the parent population supplied by the caller.
        int populationSize, // Use the number of active candidates rather than the allocated population capacity.
        int clusterCount, // Use the caller's cluster count to scope this operation.
        double fuzziness, // Receive the fuzziness through the double contract.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        int k = // Keep the k local to the operation that uses it below.
            Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                clusterCount, // Use this as the first value in the min comparison.
                population.Count); // Compare against this second value before choosing the min.

        int[] assignment = // Keep the assignment local to the operation that uses it below.
            FuzzyClusterAssignment( // Compute assignment from the inputs supplied in the following call.
                population, // Pass the parent population to FuzzyClusterAssignment.
                k, // Supply k as input 2 to FuzzyClusterAssignment.
                fuzziness); // Supply fuzziness as input 3 to FuzzyClusterAssignment.

        List<MultimodalCandidate> selected = // Keep the selected local to the operation that uses it below.
            new(populationSize); // Construct the value used for selected before invoking its consumers.

        int perCluster = // Keep the per cluster local to the operation that uses it below.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                1, // Use this as the first value in the max comparison.
                populationSize / k); // Compare against this second value before choosing the max.

        for (int cluster = 0; cluster < k; cluster++) // Process the indexed range using cluster to select the current entry.
            selected.AddRange( // Append the supplied group of entries in one operation.
                population // Use the value computed by Take as an input to AddRange.
                    .Where((candidate, index) => // Keep only entries that satisfy the specified predicate.
                        assignment[index] == cluster) // Finish passing the inputs required by this operation.
                    .OrderBy(candidate => // Apply the stated ordering key to the sequence.
                        MultimodalToolkit.Key( // Supply the final input to Key before using its outcome.
                            candidate.Objective, // Use candidate's objective as an input to Key.
                            sense)) // Pass the objective direction to Key.
                    .Take(perCluster)); // Restrict the sequence to the requested number of leading entries.

        foreach (MultimodalCandidate candidate in // Process each candidate from the supplied sequence.
            population.OrderBy(item => // Provide the callback evaluated by the enclosing operation.
                MultimodalToolkit.Key( // Supply the final input to Key before using its outcome.
                    item.Objective, // Use item's objective as an input to Key.
                    sense))) // Pass the objective direction to Key.
        { // Handle the current candidate from the input sequence.
            if (selected.Count >= populationSize) // Enter this case when the value reaches the upper side of the comparison boundary.
                break; // End the current traversal once this branch establishes its outcome.

            if (!selected.Contains(candidate)) // Handle the case rejected by the predicate.
                selected.Add(candidate); // Retain the supplied entry in the destination collection.
        } // Finish the current candidate before advancing the sequence.

        return selected // Return the result produced by ToList directly to the caller.
            .Take(populationSize) // Restrict the sequence to the requested number of leading entries.
            .ToList(); // Materialize the sequence for stable indexed access or local changes.
    } // Return the selected item or outcome before the caller applies the next update.

    private static int[] FuzzyClusterAssignment( // Expose the result of fuzzy cluster assignment through the int[] contract.
        IReadOnlyList<MultimodalCandidate> population, // Use the parent population supplied by the caller.
        int clusterCount, // Use the caller's cluster count to scope this operation.
        double fuzziness) // Receive the fuzziness through the double contract.
    { // Prepare the local state needed to produce the result of FuzzyClusterAssignment.
        double[][] centers = // Keep the centers local to the operation that uses it below.
            population // Use the result of ToArray as the centers for subsequent work.
                .Take(clusterCount) // Restrict the sequence to the requested number of leading entries.
                .Select(candidate => // Project each input entry to the form consumed by the next stage.
                    (double[])candidate.Position.Clone()) // Finish passing the inputs required by this operation.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        int[] assignment = // Keep the assignment local to the operation that uses it below.
            new int[population.Count]; // Reserve the ordered storage for assignment before its entries are used.

        for (int iteration = 0; iteration < 5; iteration++) // Process the indexed range using iteration to select the current entry.
        { // Process the current item selected by the iteration index.
            double[][] weighted = // Keep the weighted local to the operation that uses it below.
                centers // Use the result of ToArray as the weighted for subsequent work.
                    .Select(center => // Project each input entry to the form consumed by the next stage.
                        new double[center.Length]) // Finish passing the inputs required by this operation.
                    .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

            double[] weights = // Allocate storage for the configured weight data before filling its entries.
                new double[clusterCount]; // Allocate the array that will hold the configured weight data.

            for (int i = 0; i < population.Count; i++) // Process the indexed range using i to select the current entry.
            { // Process the current item selected by the i index.
                double[] memberships = // Keep the memberships local to the operation that uses it below.
                    new double[clusterCount]; // Reserve the ordered storage for memberships before its entries are used.

                double sum = 0.0; // Initialize the running sum before accumulating contributions.

                for (int c = 0; c < clusterCount; c++) // Process the indexed range using c to select the current entry.
                { // Process the current item selected by the c index.
                    double distance = // Compute the computed distance once for the operations that follow.
                        Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                            MultimodalToolkit.Distance( // Compute the computed distance using the operation and inputs below.
                                population[i].Position, // Read the position value for Distance.
                                centers[c]), // Pass the selected entry from centers to Distance.
                            1e-12); // Compare against this second value before choosing the max.

                    memberships[c] = // Store this step's value in the selected entry of memberships.
                        Math.Pow( // Apply the specified exponent to the supplied base.
                            1.0 / distance, // Use the normalized result as input 1 to Pow.
                            2.0 / (fuzziness - 1.0)); // Use the normalized result as input 2 to Pow.

                    sum += memberships[c]; // Accumulate this contribution in the running sum.
                } // Finish the current indexed update before advancing c.

                int best = 0; // Initialize the best solution retained so far before accumulating contributions.
                double bestMembership = -1.0; // Keep the best membership available while comparing subsequent candidates.

                for (int c = 0; c < clusterCount; c++) // Process the indexed range using c to select the current entry.
                { // Process the current item selected by the c index.
                    double membership = // Keep the membership local to the operation that uses it below.
                        memberships[c] / sum; // Provide the initial value for the membership.

                    if (membership > bestMembership) // Enter this case when the value reaches the upper side of the comparison boundary.
                    { // Keep the work that depends on this condition within the guarded path.
                        bestMembership = membership; // Set the best membership for later work on this path.
                        best = c; // Update the best solution retained so far for the current search step.
                    } // Rejoin the enclosing operation after handling this condition.

                    double weight = // Compute the configured weight data once for the operations that follow.
                        Math.Pow( // Compute the configured weight data using the operation and inputs below.
                            membership, // Supply membership as input 1 to Pow.
                            fuzziness); // Supply fuzziness as input 2 to Pow.

                    weights[c] += weight; // Accumulate this contribution in the indexed entry from the configured weight data.

                    for (int d = 0; // Process the indexed range using d to select the current entry.
                         d < weighted[c].Length; // Keep this pass within the range ending at weighted[c].Length.
                         d++) // Advance the traversal index only after processing the current entry.
                        weighted[c][d] += // Accumulate the contribution in the selected entry of weighted[c].
                            weight * // Use the configured weight data in the multiplicative term.
                            population[i].Position[d]; // Use this value as a factor in the product.
                } // Finish the current indexed update before advancing c.

                assignment[i] = best; // Store this step's value in the selected entry of assignment.
            } // Finish the current indexed update before advancing i.

            for (int c = 0; c < clusterCount; c++) // Process the indexed range using c to select the current entry.
                if (weights[c] > 0.0) // Proceed on this path only with a positive value for the indexed entry from the configured weight data.
                    for (int d = 0; // Process the indexed range using d to select the current entry.
                         d < centers[c].Length; // Keep this pass within the range ending at centers[c].Length.
                         d++) // Advance the traversal index only after processing the current entry.
                        centers[c][d] = // Store this step's value in the selected entry of centers[c].
                            weighted[c][d] / // Use this value as the numerator.
                            weights[c]; // Use the indexed entry from the configured weight data as the normalization divisor.
        } // Finish the current indexed update before advancing iteration.

        return assignment; // Pass the resulting assignment back to the caller.
    } // End FuzzyClusterAssignment after resolving its result or failure path.

} // End the scope of the members that make up FuzzyClusteringNichingGaOptimizer.
