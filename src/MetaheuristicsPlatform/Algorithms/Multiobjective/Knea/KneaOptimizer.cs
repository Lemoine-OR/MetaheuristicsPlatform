using MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced;
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Knea;

/// <summary>Implements Knee Point Driven Evolutionary Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class KneaOptimizer :
    IMultiobjectiveOptimizer<KneaParameters>
{ // Keep the implementation and owned state for KneaOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.Knea,
            Name = "Knee Point Driven Evolutionary Algorithm",
            Acronym = "KnEA",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary,
            Mechanisms = MetaheuristicMechanism.Adaptive,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = new[] { KneaReferences.ZhangTianJin2015 }
        };

    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultiobjectiveOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        KneaParameters parameters, // Algorithm-specific configuration for this run.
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

            AssignKneeFitness(
                population,
                parameters.KneeNeighbors,
                parameters.KneePreference,
                problem.ObjectiveSenses);

            List<MoCandidate> offspring =
                new(parameters.PopulationSize);

            while (offspring.Count <
                   parameters.PopulationSize)
            { // Perform one pass while the loop condition still permits progress.
                MoCandidate first =
                    population[
                        MultiobjectiveAdvancedToolkit.TournamentByFitness(
                            population,
                            random)];

                MoCandidate second =
                    population[
                        MultiobjectiveAdvancedToolkit.TournamentByFitness(
                            population,
                            random)];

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
                EnvironmentalSelection(
                    union,
                    parameters.PopulationSize,
                    parameters.KneeNeighbors,
                    parameters.KneePreference,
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

    private static List<MoCandidate> EnvironmentalSelection(
        IReadOnlyList<MoCandidate> candidates,
        int size,
        int neighbors,
        double preference,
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

            AssignKneeFitness(
                front,
                neighbors,
                preference,
                senses);

            selected.AddRange(
                front
                    .OrderBy(candidate => candidate.Fitness)
                    .ThenByDescending(candidate => candidate.Crowding)
                    .Take(size - selected.Count));

            break;
        } // Finish the current front before advancing the sequence.

        return selected
            .Select(MultiobjectiveToolkit.Clone)
            .ToList();
    }

    private static void AssignKneeFitness(
        IReadOnlyList<MoCandidate> candidates,
        int neighbors,
        double preference,
        IReadOnlyList<OptimizationSense> senses)
    {
        MultiobjectiveToolkit.SortFronts(
            candidates,
            senses);

        double[][] normalized =
            candidates
                .Select(
                    candidate =>
                        MultiobjectiveAdvancedToolkit.NormalizeObjectives(
                            candidate,
                            candidates,
                            senses))
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        for (int i = 0; i < candidates.Count; i++)
        { // Process the current item selected by the i index.
            double convergence =
                normalized[i].Sum();

            int neighborCount =
                Math.Min(
                    neighbors,
                    Math.Max(
                        candidates.Count - 1,
                        0));

            int[] nearest =
                Enumerable.Range(0, candidates.Count)
                    .Where(index => index != i)
                    .OrderBy(
                        index =>
                            Euclidean(
                                normalized[i],
                                normalized[index]))
                    .Take(neighborCount)
                    .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

            bool knee =
                nearest.Length > 0;

            double localGain = 0.0;

            foreach (int neighbor in nearest)
            { // Handle the current neighbor from the input sequence.
                double neighborConvergence =
                    normalized[neighbor].Sum();

                if (convergence >
                    neighborConvergence)
                    knee = false;

                localGain +=
                    Math.Max(
                        0.0,
                        neighborConvergence -
                        convergence);
            } // Finish the current neighbor before advancing the sequence.

            localGain /=
                Math.Max(
                    nearest.Length,
                    1);

            double kneeBonus =
                knee
                    ? 1.0 + localGain
                    : 0.0;

            candidates[i].Fitness =
                candidates[i].Rank +
                (1.0 - preference) *
                convergence -
                preference *
                kneeBonus;
        } // Finish the current indexed update before advancing i.
    }

    private static double Euclidean(
        ReadOnlySpan<double> first,
        ReadOnlySpan<double> second)
    {
        double sum = 0.0;

        for (int i = 0; i < first.Length; i++) // Visit each element of first in index order.
        { // Process the current item selected by the i index.
            double delta = first[i] - second[i];
            sum += delta * delta;
        } // Finish the current indexed update before advancing i.

        return Math.Sqrt(sum);
    }
} // End the scope of the members that make up KneaOptimizer.
