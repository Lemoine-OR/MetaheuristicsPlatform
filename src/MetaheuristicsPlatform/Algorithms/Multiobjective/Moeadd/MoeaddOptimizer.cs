using MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced;
using MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaIII;
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Moeadd;

/// <summary>Implements MOEA/DD for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class MoeaddOptimizer :
    IMultiobjectiveOptimizer<MoeaddParameters>
{ // Keep the implementation and owned state for MoeaddOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.Moeadd,
            Name = "MOEA/DD",
            Acronym = "MOEA/DD",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary,
            Mechanisms = MetaheuristicMechanism.Adaptive,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = new[] { MoeaddReferences.LiDebZhangKwong2015 }
        };

    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultiobjectiveOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        MoeaddParameters parameters, // Algorithm-specific configuration for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        parameters.Validate(); // Reject inconsistent search settings before using them.

        IRandomSource random = // Resolve the random source used by the operations that follow.
            MultiobjectiveToolkit.CreateRandom(
                options,
                out ulong seed);

        int evaluations = 0; // Start local evaluation accounting before this operation makes any objective calls.

        List<MoCandidate> population =
            MultiobjectiveToolkit.Initialize(
                problem,
                parameters.PopulationSize,
                random,
                ref evaluations);

        double[][] references =
            ReferenceDirectionUtilities.DasDennis(
                problem.ObjectiveCount,
                parameters.ReferenceDivisions);

        double mutationProbability =
            parameters.MutationProbability < 0
                ? 1.0 / problem.SearchSpace.Dimension
                : parameters.MutationProbability;

        for (int generation = 0;
             generation < parameters.MaximumGenerations;
             generation++)
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            MultiobjectiveToolkit.SortFronts(
                population,
                problem.ObjectiveSenses);

            List<MoCandidate> offspring =
                new(parameters.PopulationSize);

            while (offspring.Count <
                   parameters.PopulationSize)
            { // Perform one pass while the loop condition still permits progress.
                MoCandidate first =
                    MultiobjectiveToolkit.Tournament(
                        population,
                        random);

                MoCandidate second =
                    MultiobjectiveToolkit.Tournament(
                        population,
                        random);

                double[] child =
                    MultiobjectiveToolkit.SbxChild(
                        first.Position,
                        second.Position,
                        problem.SearchSpace,
                        random,
                        parameters.CrossoverProbability,
                        parameters.DistributionIndex);

                MultiobjectiveToolkit.PolynomialMutate(
                    child,
                    problem.SearchSpace,
                    random,
                    mutationProbability,
                    parameters.DistributionIndex);

                problem.SearchSpace.Clamp(child);

                offspring.Add(
                    MultiobjectiveToolkit.Evaluate(
                        problem,
                        child,
                        ref evaluations));
            } // Return to the condition before attempting another pass.

            List<MoCandidate> union =
                new(population.Count + offspring.Count);

            union.AddRange(population);
            union.AddRange(offspring);

            population =
                Select(
                    union,
                    parameters.PopulationSize,
                    references,
                    parameters.PbiTheta,
                    problem.ObjectiveSenses);
        } // Finish the current indexed update before advancing generation.

        return new MultiobjectiveOptimizationResult(
            MultiobjectiveToolkit.ResultFront(
                population,
                problem.ObjectiveSenses),
            evaluations,
            parameters.MaximumGenerations,
            seed);
    } // End the run after its result or stopping path has been resolved.

    private static List<MoCandidate> Select(
        IReadOnlyList<MoCandidate> candidates,
        int size,
        double[][] references,
        double theta,
        IReadOnlyList<OptimizationSense> senses)
    {
        List<List<MoCandidate>> fronts =
            MultiobjectiveToolkit.SortFronts(
                candidates,
                senses);

        List<MoCandidate> selected =
            new(size);

        foreach (List<MoCandidate> front in fronts)
        { // Handle the current front from the input sequence.
            if (selected.Count + front.Count <= size)
            {
                selected.AddRange(front);
                continue;
            }

            int needed =
                size -
                selected.Count;

            selected.AddRange(
                DecompositionPick(
                    front,
                    candidates,
                    references,
                    theta,
                    senses,
                    needed));

            break;
        } // Finish the current front before advancing the sequence.

        return selected
            .Select(MultiobjectiveToolkit.Clone)
            .ToList();
    }

    private static IEnumerable<MoCandidate> DecompositionPick(
        IReadOnlyList<MoCandidate> front,
        IReadOnlyList<MoCandidate> population,
        double[][] references,
        double theta,
        IReadOnlyList<OptimizationSense> senses,
        int needed)
    {
        Dictionary<int, List<(MoCandidate Candidate, double Value)>> regions =
            new();

        foreach (MoCandidate candidate in front)
        { // Handle the current candidate from the input sequence.
            double[] normalized =
                MultiobjectiveAdvancedToolkit.NormalizeObjectives(
                    candidate,
                    population,
                    senses);

            var association =
                ReferenceDirectionUtilities.Associate(
                    normalized,
                    references);

            double value =
                MultiobjectiveAdvancedToolkit.Pbi(
                    normalized,
                    references[association.Reference],
                    theta);

            if (!regions.TryGetValue(
                    association.Reference,
                    out List<(MoCandidate Candidate, double Value)>? list))
            {
                list = new();
                regions[association.Reference] = list;
            }

            list.Add((candidate, value));
        } // Finish the current candidate before advancing the sequence.

        List<MoCandidate> chosen = new();

        while (chosen.Count < needed &&
               regions.Count > 0)
        { // Perform one pass while the loop condition still permits progress.
            foreach (int region in regions.Keys.ToArray())
            { // Handle the current region from the input sequence.
                if (chosen.Count >= needed)
                    break;

                List<(MoCandidate Candidate, double Value)> list =
                    regions[region];

                if (list.Count == 0)
                {
                    regions.Remove(region);
                    continue;
                }

                int best =
                    Enumerable.Range(0, list.Count)
                        .OrderBy(index => list[index].Value)
                        .First();

                chosen.Add(
                    list[best].Candidate);

                list.RemoveAt(best);

                if (list.Count == 0)
                    regions.Remove(region);
            } // Finish the current region before advancing the sequence.
        } // Return to the condition before attempting another pass.

        return chosen;
    }
} // End the scope of the members that make up MoeaddOptimizer.
