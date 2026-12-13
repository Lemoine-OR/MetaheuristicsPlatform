using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multimodal;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.NeighborhoodMutationDe;

/// <summary>Implements Neighborhood-Mutation Differential Evolution for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous multimodal optimization</remarks>
public sealed class NeighborhoodMutationDeOptimizer :
    IMultimodalOptimizer<NeighborhoodMutationDeParameters>
{ // Keep the implementation and owned state for NeighborhoodMutationDeOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.NeighborhoodMutationDe,
            Name = "Neighborhood-Mutation Differential Evolution",
            Acronym = "NMDE",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary,
            Mechanisms = MetaheuristicMechanism.EvolutionaryOperators | MetaheuristicMechanism.Adaptive,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[]
                { // List the values in the order expected by the receiving operation.
                    NeighborhoodMutationDeOptimizerReferences.Primary
                } // Keep the array entries together as one ordered input.
        };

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
            MultimodalToolkit.CreateRandom(options, out ulong seed);

        int evaluations = 0; // Start local evaluation accounting before this operation makes any objective calls.
        List<MultimodalCandidate> population =
            MultimodalToolkit.Initialize(
                problem,
                parameters.PopulationSize,
                random,
                ref evaluations);

        for (int generation = 0;
             generation < parameters.MaximumGenerations;
             generation++)
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            List<MultimodalCandidate> next =
                new(population);

            for (int i = 0; i < population.Count; i++)
            { // Process the current item selected by the i index.
                int[] neighborhood =
                    MultimodalToolkit.NearestIndices(
                        population,
                        i,
                        Math.Max(
                            3,
                            parameters.NeighborhoodSize));

                double[] trialPosition =
                    NeighborhoodMutation(
                        population,
                        i,
                        neighborhood,
                        problem,
                        random,
                        parameters);

                MultimodalCandidate trial =
                    MultimodalToolkit.Evaluate(
                        problem,
                        trialPosition,
                        ref evaluations);

                if (MultimodalToolkit.Better(
                        trial.Objective,
                        population[i].Objective,
                        problem.Sense)) // Carry the problem's minimize or maximize direction into this operation.
                    next[i] = trial;
            } // Finish the current indexed update before advancing i.

            population = next;
        } // Finish the current indexed update before advancing generation.

        return new MultimodalOptimizationResult(
            MultimodalToolkit.ExtractDistinctOptima(
                population,
                problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                parameters.NicheRadius,
                parameters.MaximumOptima),
            evaluations,
            parameters.MaximumGenerations,
            seed);
    } // End the run after its result or stopping path has been resolved.

    private static double[] NeighborhoodMutation(
        IReadOnlyList<MultimodalCandidate> population,
        int targetIndex,
        IReadOnlyList<int> neighborhood,
        IContinuousMultimodalOptimizationProblem problem,
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        NeighborhoodMutationDeParameters parameters)
    {
        return MultimodalToolkit.DifferentialTrial(
            population,
            targetIndex,
            neighborhood,
            problem.SearchSpace,
            random,
            parameters.DifferentialWeight,
            parameters.CrossoverProbability);
    }
} // End the scope of the members that make up NeighborhoodMutationDeOptimizer.
