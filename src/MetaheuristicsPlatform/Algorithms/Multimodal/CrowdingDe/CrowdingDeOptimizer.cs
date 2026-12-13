using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multimodal; // Use the shared result contract for searches reporting multiple optima.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.CrowdingDe; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multimodal.CrowdingDe namespace.

/// <summary>Implements Crowding Differential Evolution for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous multimodal optimization</remarks>
public sealed class CrowdingDeOptimizer : // Keep the state and operations for CrowdingDeOptimizer together.
    IMultimodalOptimizer<CrowdingDeParameters> // Provide the IMultimodalOptimizer<CrowdingDeParameters> contract through this implementation.
{ // Keep the implementation and owned state for CrowdingDeOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.CrowdingDe, // Set the id for later work on this path.
            Name = "Crowding Differential Evolution", // Set the constructed object's name before using it.
            Acronym = "CrowdingDE", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
            Mechanisms = MetaheuristicMechanism.EvolutionaryOperators | MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    CrowdingDeOptimizerReferences.Primary // Set entry 0 in the ordered data supplied by this initializer.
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
        CrowdingDeParameters parameters, // Algorithm-specific configuration for this run.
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

        int[] fullPool = // Keep the full pool local to the operation that uses it below.
            Enumerable.Range(0, population.Count) // Use the result of ToArray as the full pool for subsequent work.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        for (int generation = 0; // Index this pass using the configured generation limit as its boundary.
             generation < parameters.MaximumGenerations; // Keep this pass within the range ending at parameters.MaximumGenerations.
             generation++) // Advance the current generation index after accounting for the current item.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            for (int i = 0; i < population.Count; i++) // Process the indexed range using i to select the current entry.
            { // Process the current item selected by the i index.
                double[] trialPosition = // Keep the trial position local to the operation that uses it below.
                    MultimodalToolkit.DifferentialTrial( // Compute trial position from the inputs supplied in the following call.
                        population, // Provide the population from which this generation reads or selects candidates.
                        i, // Supply i as input 2 to DifferentialTrial.
                        fullPool, // Supply fullPool as input 3 to DifferentialTrial.
                        problem.SearchSpace, // Use the representation and bounds attached to this problem instance.
                        random, // Pass the caller's random stream to DifferentialTrial.
                        parameters.DifferentialWeight, // Use the configured differential weight for this operation.
                        parameters.CrossoverProbability); // Use the configured crossover probability for this operation.

                MultimodalCandidate trial = // Compute the proposed trial representation once for the operations that follow.
                    MultimodalToolkit.Evaluate( // Compute the proposed trial representation using the operation and inputs below.
                        problem, // Supply the problem definition to the evaluation operation.
                        trialPosition, // Supply trialPosition as input 2 to Evaluate.
                        ref evaluations); // Supply the objective-evaluation count to the evaluation operation.

                int competitor = // Keep the competitor local to the operation that uses it below.
                    ClosestCompetitorIndex( // Compute competitor from the inputs supplied in the following call.
                        population, // Pass the parent population to ClosestCompetitorIndex.
                        trial.Position); // Use trial's position as an input to ClosestCompetitorIndex.

                if (MultimodalToolkit.Better( // Use the predicate's outcome to decide whether to enter the guarded work.
                        trial.Objective, // Use trial's objective as an input to Better.
                        population[competitor].Objective, // Read the objective value for Better.
                        problem.Sense)) // Carry the problem's minimize or maximize direction into this operation.
                    population[competitor] = trial; // Write the indexed entry from the parent population into its indexed slot.
            } // Finish the current indexed update before advancing i.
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

    private static int ClosestCompetitorIndex( // Expose the result of closest competitor index through the int contract.
        IReadOnlyList<MultimodalCandidate> population, // Use the parent population supplied by the caller.
        ReadOnlySpan<double> position) // Receive the position through the ReadOnlySpan<double> contract.
    { // Prepare the local state needed to produce the result of ClosestCompetitorIndex.
        return MultimodalToolkit.ClosestIndex( // Return the result of the operation configured by the following arguments.
            population, // Pass the parent population to ClosestIndex.
            position); // Supply position as input 2 to ClosestIndex.
    } // End ClosestCompetitorIndex after resolving its result or failure path.
} // End the scope of the members that make up CrowdingDeOptimizer.
