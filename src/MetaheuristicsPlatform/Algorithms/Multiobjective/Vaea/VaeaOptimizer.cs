using MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced;
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Vaea;

/// <summary>Implements Vector Angle-Based Evolutionary Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class VaeaOptimizer :
    IMultiobjectiveOptimizer<VaeaParameters>
{ // Keep the implementation and owned state for VaeaOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.Vaea,
            Name = "Vector Angle-Based Evolutionary Algorithm",
            Acronym = "VaEA",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary,
            Mechanisms = MetaheuristicMechanism.Adaptive,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = new[] { VaeaReferences.XiangZhouLiChen2017 }
        };

    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultiobjectiveOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        VaeaParameters parameters, // Algorithm-specific configuration for this run.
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
        IReadOnlyList<OptimizationSense> senses)
    {
        List<List<MoCandidate>> fronts =
            MultiobjectiveToolkit.SortFronts(
                candidates,
                senses);

        List<MoCandidate> selected = new(size);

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
                AngleSelection(
                    front,
                    candidates,
                    senses,
                    needed));

            break;
        } // Finish the current front before advancing the sequence.

        return selected
            .Select(MultiobjectiveToolkit.Clone)
            .ToList();
    }

    private static IEnumerable<MoCandidate> AngleSelection(
        IReadOnlyList<MoCandidate> front,
        IReadOnlyList<MoCandidate> population,
        IReadOnlyList<OptimizationSense> senses,
        int needed)
    {
        List<MoCandidate> pool =
            front.ToList();

        List<MoCandidate> chosen = new();

        if (pool.Count == 0 ||
            needed <= 0)
            return chosen;

        int objectives = senses.Count;

        for (int objective = 0;
             objective < objectives &&
             chosen.Count < needed;
             objective++)
        { // Process the current item selected by the objective index.
            int index = objective;

            MoCandidate extreme =
                pool
                    .OrderBy(
                        candidate =>
                            MultiobjectiveAdvancedToolkit.NormalizeObjectives(
                                candidate,
                                population,
                                senses)[index])
                    .First();

            if (!chosen.Contains(extreme))
                chosen.Add(extreme);
        } // Finish the current indexed update before advancing objective.

        foreach (MoCandidate item in chosen.ToArray())
            pool.Remove(item);

        while (chosen.Count < needed &&
               pool.Count > 0)
        { // Perform one pass while the loop condition still permits progress.
            int bestIndex = 0;
            double bestAngle =
                double.NegativeInfinity;

            for (int i = 0; i < pool.Count; i++)
            { // Process the current item selected by the i index.
                double[] candidateDirection =
                    MultiobjectiveAdvancedToolkit.UnitDirection(
                        pool[i],
                        population,
                        senses);

                double minimumAngle =
                    double.PositiveInfinity;

                foreach (MoCandidate current in chosen)
                { // Handle the current current from the input sequence.
                    double[] currentDirection =
                        MultiobjectiveAdvancedToolkit.UnitDirection(
                            current,
                            population,
                            senses);

                    minimumAngle =
                        Math.Min(
                            minimumAngle,
                            MultiobjectiveAdvancedToolkit.VectorAngle(
                                candidateDirection,
                                currentDirection));
                } // Finish the current current before advancing the sequence.

                if (chosen.Count == 0)
                    minimumAngle = Math.PI;

                double convergence =
                    MultiobjectiveAdvancedToolkit.NormalizeObjectives(
                        pool[i],
                        population,
                        senses)
                    .Sum();

                double score =
                    minimumAngle -
                    1e-3 *
                    convergence;

                if (score > bestAngle)
                {
                    bestAngle = score;
                    bestIndex = i;
                }
            } // Finish the current indexed update before advancing i.

            chosen.Add(pool[bestIndex]);
            pool.RemoveAt(bestIndex);
        } // Return to the condition before attempting another pass.

        return chosen;
    }
} // End the scope of the members that make up VaeaOptimizer.
