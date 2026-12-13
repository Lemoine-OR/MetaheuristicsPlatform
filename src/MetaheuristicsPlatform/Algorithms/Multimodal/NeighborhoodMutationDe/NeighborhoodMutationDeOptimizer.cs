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
{
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.NeighborhoodMutationDe,
            Name = "Neighborhood-Mutation Differential Evolution",
            Acronym = "NMDE",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary,
            Mechanisms = MetaheuristicMechanism.EvolutionaryOperators | MetaheuristicMechanism.Adaptive,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References =
                new[]
                {
                    NeighborhoodMutationDeOptimizerReferences.Primary
                }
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
    {
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        parameters.Validate(); // Reject inconsistent search settings before using them.

        IRandomSource random =
            MultimodalToolkit.CreateRandom(options, out ulong seed);

        int evaluations = 0;
        List<MultimodalCandidate> population =
            MultimodalToolkit.Initialize(
                problem,
                parameters.PopulationSize,
                random,
                ref evaluations);

        for (int generation = 0;
             generation < parameters.MaximumGenerations;
             generation++)
        {
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            List<MultimodalCandidate> next =
                new(population);

            for (int i = 0; i < population.Count; i++)
            {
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
                        problem.Sense))
                    next[i] = trial;
            }

            population = next;
        }

        return new MultimodalOptimizationResult(
            MultimodalToolkit.ExtractDistinctOptima(
                population,
                problem.Sense,
                parameters.NicheRadius,
                parameters.MaximumOptima),
            evaluations,
            parameters.MaximumGenerations,
            seed);
    }

    private static double[] NeighborhoodMutation(
        IReadOnlyList<MultimodalCandidate> population,
        int targetIndex,
        IReadOnlyList<int> neighborhood,
        IContinuousMultimodalOptimizationProblem problem,
        IRandomSource random,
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
}
