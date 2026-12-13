using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multimodal; // Use the shared result contract for searches reporting multiple optima.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.NeighborhoodMutationDe; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multimodal.NeighborhoodMutationDe namespace.

/// <summary>Implements Neighborhood-Mutation Differential Evolution for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous multimodal optimization</remarks>
public sealed class NeighborhoodMutationDeOptimizer : // Keep the state and operations for NeighborhoodMutationDeOptimizer together.
    IMultimodalOptimizer<NeighborhoodMutationDeParameters> // Provide the IMultimodalOptimizer<NeighborhoodMutationDeParameters> contract through this implementation.
{ // Keep the implementation and owned state for NeighborhoodMutationDeOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.NeighborhoodMutationDe, // Set the id for later work on this path.
            Name = "Neighborhood-Mutation Differential Evolution", // Set the constructed object's name before using it.
            Acronym = "NMDE", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
            Mechanisms = MetaheuristicMechanism.EvolutionaryOperators | MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    NeighborhoodMutationDeOptimizerReferences.Primary // Set entry 0 in the ordered data supplied by this initializer.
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
        NeighborhoodMutationDeParameters parameters, // Algorithm-specific configuration for this run.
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

        for (int generation = 0; // Index this pass using the configured generation limit as its boundary.
             generation < parameters.MaximumGenerations; // Keep this pass within the range ending at parameters.MaximumGenerations.
             generation++) // Advance the current generation index after accounting for the current item.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            List<MultimodalCandidate> next = // Keep the next local to the operation that uses it below.
                new(population); // Construct the value used for next before invoking its consumers.

            for (int i = 0; i < population.Count; i++) // Process the indexed range using i to select the current entry.
            { // Process the current item selected by the i index.
                int[] neighborhood = // Keep the neighborhood local to the operation that uses it below.
                    MultimodalToolkit.NearestIndices( // Compute neighborhood from the inputs supplied in the following call.
                        population, // Pass the parent population to NearestIndices.
                        i, // Supply i as input 2 to NearestIndices.
                        Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                            3, // Use this as the first value in the max comparison.
                            parameters.NeighborhoodSize)); // Use the configured neighborhood size for this operation.

                double[] trialPosition = // Keep the trial position local to the operation that uses it below.
                    NeighborhoodMutation( // Compute trial position from the inputs supplied in the following call.
                        population, // Pass the parent population to NeighborhoodMutation.
                        i, // Supply i as input 2 to NeighborhoodMutation.
                        neighborhood, // Supply neighborhood as input 3 to NeighborhoodMutation.
                        problem, // Pass the problem definition to NeighborhoodMutation.
                        random, // Pass the caller's random stream to NeighborhoodMutation.
                        parameters); // Pass the method-specific settings to NeighborhoodMutation.

                MultimodalCandidate trial = // Compute the proposed trial representation once for the operations that follow.
                    MultimodalToolkit.Evaluate( // Compute the proposed trial representation using the operation and inputs below.
                        problem, // Supply the problem definition to the evaluation operation.
                        trialPosition, // Supply trialPosition as input 2 to Evaluate.
                        ref evaluations); // Supply the objective-evaluation count to the evaluation operation.

                if (MultimodalToolkit.Better( // Use the predicate's outcome to decide whether to enter the guarded work.
                        trial.Objective, // Use trial's objective as an input to Better.
                        population[i].Objective, // Read the objective value for Better.
                        problem.Sense)) // Carry the problem's minimize or maximize direction into this operation.
                    next[i] = trial; // Store this step's value in the selected entry of next.
            } // Finish the current indexed update before advancing i.

            population = next; // Update the parent population for the current search step.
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

    private static double[] NeighborhoodMutation( // Expose the result of neighborhood mutation through the double[] contract.
        IReadOnlyList<MultimodalCandidate> population, // Use the parent population supplied by the caller.
        int targetIndex, // Use the target candidate index supplied by the caller.
        IReadOnlyList<int> neighborhood, // Receive the neighborhood through the IReadOnlyList<int> contract.
        IContinuousMultimodalOptimizationProblem problem, // Use the problem definition supplied by the caller.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        NeighborhoodMutationDeParameters parameters) // Use the method-specific settings supplied by the caller.
    { // Prepare the local state needed to produce the result of NeighborhoodMutation.
        return MultimodalToolkit.DifferentialTrial( // Return the result of the operation configured by the following arguments.
            population, // Provide the population from which this generation reads or selects candidates.
            targetIndex, // Pass the target candidate index to DifferentialTrial.
            neighborhood, // Supply neighborhood as input 3 to DifferentialTrial.
            problem.SearchSpace, // Use the representation and bounds attached to this problem instance.
            random, // Pass the caller's random stream to DifferentialTrial.
            parameters.DifferentialWeight, // Use the configured differential weight for this operation.
            parameters.CrossoverProbability); // Use the configured crossover probability for this operation.
    } // End NeighborhoodMutation after resolving its result or failure path.
} // End the scope of the members that make up NeighborhoodMutationDeOptimizer.
