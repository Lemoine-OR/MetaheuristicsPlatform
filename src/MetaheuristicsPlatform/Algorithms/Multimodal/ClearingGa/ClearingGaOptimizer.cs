using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multimodal;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.ClearingGa;

/// <summary>Implements Clearing Genetic Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous multimodal optimization</remarks>
public sealed class ClearingGaOptimizer :
    IMultimodalOptimizer<ClearingGaParameters>
{ // Keep the implementation and owned state for ClearingGaOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.ClearingGa,
            Name = "Clearing Genetic Algorithm",
            Acronym = "Clearing-GA",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary,
            Mechanisms = MetaheuristicMechanism.EvolutionaryOperators | MetaheuristicMechanism.Adaptive,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[]
                { // List the values in the order expected by the receiving operation.
                    ClearingGaOptimizerReferences.Primary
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
    ClearingGaParameters parameters, // Algorithm-specific configuration for this run.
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
            ApplyClearing(union, parameters.PopulationSize, parameters.NicheRadius, parameters.NicheCapacity, problem.Sense);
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

    private static List<MultimodalCandidate> ApplyClearing(
        IEnumerable<MultimodalCandidate> candidates,
        int populationSize,
        double nicheRadius,
        int nicheCapacity,
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    {
        List<MultimodalCandidate> ordered =
            candidates
                .OrderBy(candidate =>
                    MultimodalToolkit.Key(
                        candidate.Objective,
                        sense))
                .ToList();

        foreach (MultimodalCandidate candidate in ordered)
            candidate.Cleared = false;

        for (int i = 0; i < ordered.Count; i++)
        { // Process the current item selected by the i index.
            if (ordered[i].Cleared)
                continue;

            int winners = 1;

            for (int j = i + 1; j < ordered.Count; j++)
            { // Process the current item selected by the j index.
                if (ordered[j].Cleared)
                    continue;

                if (MultimodalToolkit.Distance(
                        ordered[i].Position,
                        ordered[j].Position) >
                    nicheRadius)
                    continue;

                if (winners < nicheCapacity)
                {
                    winners++;
                }
                else
                { // Handle the complementary case after the preceding condition failed.
                    ordered[j].Cleared = true;
                }
            } // Finish the current indexed update before advancing j.
        } // Finish the current indexed update before advancing i.

        return ordered
            .OrderBy(candidate => candidate.Cleared ? 1 : 0)
            .ThenBy(candidate =>
                MultimodalToolkit.Key(
                    candidate.Objective,
                    sense))
            .Take(populationSize)
            .ToList();
    }

} // End the scope of the members that make up ClearingGaOptimizer.
