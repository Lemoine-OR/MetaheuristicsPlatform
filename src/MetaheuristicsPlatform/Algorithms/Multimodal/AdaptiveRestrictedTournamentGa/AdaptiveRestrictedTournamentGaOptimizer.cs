using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multimodal;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.AdaptiveRestrictedTournamentGa;

/// <summary>Implements Adaptive Restricted Tournament Selection Genetic Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous multimodal optimization</remarks>
public sealed class AdaptiveRestrictedTournamentGaOptimizer :
    IMultimodalOptimizer<AdaptiveRestrictedTournamentGaParameters>
{ // Keep the implementation and owned state for AdaptiveRestrictedTournamentGaOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.AdaptiveRestrictedTournamentGa,
            Name = "Adaptive Restricted Tournament Selection Genetic Algorithm",
            Acronym = "ARTS",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary,
            Mechanisms = MetaheuristicMechanism.EvolutionaryOperators | MetaheuristicMechanism.Adaptive,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[]
                { // List the values in the order expected by the receiving operation.
                    AdaptiveRestrictedTournamentGaOptimizerReferences.Primary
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
        AdaptiveRestrictedTournamentGaParameters parameters, // Algorithm-specific configuration for this run.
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

        double mutationProbability =
            parameters.MutationProbability < 0.0
                ? 1.0 / problem.SearchSpace.Dimension
                : parameters.MutationProbability;

        for (int generation = 0;
             generation < parameters.MaximumGenerations;
             generation++)
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int window =
                Math.Max(
                    parameters.MinimumTournamentWindow,
                    Math.Min(
                        population.Count,
                        (int)Math.Ceiling(
                            population.Count *
                            Math.Max(
                                0.1,
                                MultimodalToolkit.MedianNearestNeighborDistance(
                                    population)))));

            for (int childIndex = 0;
                 childIndex < parameters.PopulationSize;
                 childIndex++)
            { // Process the current item selected by the childIndex index.
                MultimodalCandidate first =
                    population[random.NextInt32(population.Count)];

                MultimodalCandidate second =
                    population[random.NextInt32(population.Count)];

                double[] child =
                    MultimodalToolkit.SbxChild(
                        first.Position,
                        second.Position,
                        problem.SearchSpace,
                        random,
                        parameters.CrossoverProbability,
                        parameters.DistributionIndex);

                MultimodalToolkit.PolynomialMutate(
                    child,
                    problem.SearchSpace,
                    random,
                    mutationProbability,
                    parameters.DistributionIndex);

                MultimodalCandidate offspring =
                    MultimodalToolkit.Evaluate(
                        problem,
                        child,
                        ref evaluations);

                int competitor =
                    AdaptiveRestrictedCompetitor(
                        population,
                        offspring.Position,
                        window,
                        random);

                if (MultimodalToolkit.Better(
                        offspring.Objective,
                        population[competitor].Objective,
                        problem.Sense)) // Carry the problem's minimize or maximize direction into this operation.
                    population[competitor] = offspring;
            } // Finish the current indexed update before advancing childIndex.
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

    private static int AdaptiveRestrictedCompetitor(
        IReadOnlyList<MultimodalCandidate> population,
        ReadOnlySpan<double> offspring,
        int window,
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    {
        int best =
            random.NextInt32(population.Count);

        double bestDistance =
            MultimodalToolkit.Distance(
                population[best].Position,
                offspring);

        for (int i = 1; i < window; i++)
        { // Process the current item selected by the i index.
            int index =
                random.NextInt32(population.Count);

            double distance =
                MultimodalToolkit.Distance(
                    population[index].Position,
                    offspring);

            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = index;
            }
        } // Finish the current indexed update before advancing i.

        return best;
    }
} // End the scope of the members that make up AdaptiveRestrictedTournamentGaOptimizer.
