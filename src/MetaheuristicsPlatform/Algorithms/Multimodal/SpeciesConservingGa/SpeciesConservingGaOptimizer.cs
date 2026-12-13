using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multimodal;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.SpeciesConservingGa;

/// <summary>Implements Species Conserving Genetic Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous multimodal optimization</remarks>
public sealed class SpeciesConservingGaOptimizer :
    IMultimodalOptimizer<SpeciesConservingGaParameters>
{ // Keep the implementation and owned state for SpeciesConservingGaOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.SpeciesConservingGa,
            Name = "Species Conserving Genetic Algorithm",
            Acronym = "SCGA",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary,
            Mechanisms = MetaheuristicMechanism.EvolutionaryOperators | MetaheuristicMechanism.Adaptive,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[]
                { // List the values in the order expected by the receiving operation.
                    SpeciesConservingGaOptimizerReferences.Primary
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
    SpeciesConservingGaParameters parameters, // Algorithm-specific configuration for this run.
    OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
    CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
{ // Enter the optimization pipeline for the supplied problem and controls.
    ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
    ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
    parameters.Validate(); // Reject inconsistent search settings before using them.

    IRandomSource random = // Resolve the random source used by the operations that follow.
        MultimodalToolkit.CreateRandom(
            options,
            out ulong seed);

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

        List<MultimodalCandidate> offspring =
            new(parameters.PopulationSize);

        while (offspring.Count < parameters.PopulationSize)
        { // Perform one pass while the loop condition still permits progress.
            MultimodalCandidate first =
                population[
                    random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                        population.Count)];

            MultimodalCandidate second =
                population[
                    random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                        population.Count)];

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

            offspring.Add(
                MultimodalToolkit.Evaluate(
                    problem,
                    child,
                    ref evaluations));
        } // Return to the condition before attempting another pass.

        List<MultimodalCandidate> union =
            new(population.Count + offspring.Count);

        union.AddRange(population);
        union.AddRange(offspring);

        population =
            ConserveSpeciesSeeds(union, parameters.PopulationSize, parameters.NicheRadius, problem.Sense);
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

    private static List<MultimodalCandidate> ConserveSpeciesSeeds(
        IEnumerable<MultimodalCandidate> candidates,
        int populationSize,
        double speciesRadius,
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    {
        List<MultimodalCandidate> pool =
            candidates.ToList();

        List<MultimodalCandidate> seeds =
            FindSpeciesSeeds(
                pool,
                speciesRadius,
                sense);

        List<MultimodalCandidate> selected =
            new(populationSize);

        selected.AddRange(
            seeds.Take(populationSize));

        foreach (MultimodalCandidate candidate in
            pool.OrderBy(item =>
                MultimodalToolkit.Key(
                    item.Objective,
                    sense)))
        { // Handle the current candidate from the input sequence.
            if (selected.Count >= populationSize)
                break;

            if (!selected.Contains(candidate))
                selected.Add(candidate);
        } // Finish the current candidate before advancing the sequence.

        return selected;
    }

    private static List<MultimodalCandidate> FindSpeciesSeeds(
        IReadOnlyList<MultimodalCandidate> population,
        double speciesRadius,
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    {
        List<MultimodalCandidate> seeds = new();

        foreach (MultimodalCandidate candidate in
            population.OrderBy(item =>
                MultimodalToolkit.Key(
                    item.Objective,
                    sense)))
        { // Handle the current candidate from the input sequence.
            if (seeds.All(seed =>
                MultimodalToolkit.Distance(
                    seed.Position,
                    candidate.Position) >
                speciesRadius))
                seeds.Add(candidate);
        } // Finish the current candidate before advancing the sequence.

        return seeds;
    }

} // End the scope of the members that make up SpeciesConservingGaOptimizer.
