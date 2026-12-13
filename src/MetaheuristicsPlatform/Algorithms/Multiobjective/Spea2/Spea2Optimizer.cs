using MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced;
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Spea2;

/// <summary>Implements SPEA2 for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class Spea2Optimizer :
    IMultiobjectiveOptimizer<Spea2Parameters>
{ // Keep the implementation and owned state for Spea2Optimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.Spea2,
            Name = "Strength Pareto Evolutionary Algorithm 2",
            Acronym = "SPEA2",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary,
            Mechanisms = MetaheuristicMechanism.Adaptive,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = new[] { Spea2References.ZitzlerLaumannsThiele2001 }
        };

    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultiobjectiveOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        Spea2Parameters parameters, // Algorithm-specific configuration for this run.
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

        List<MoCandidate> archive = new();

        double mutationProbability =
            parameters.MutationProbability < 0
                ? 1.0 / problem.SearchSpace.Dimension
                : parameters.MutationProbability;

        for (int generation = 0;
             generation < parameters.MaximumGenerations;
             generation++)
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            List<MoCandidate> union =
                new(population.Count + archive.Count);

            union.AddRange(population);
            union.AddRange(archive);

            AssignFitness(
                union,
                problem.ObjectiveSenses);

            archive =
                EnvironmentalSelection(
                    union,
                    parameters.ArchiveSize,
                    problem.ObjectiveSenses);

            AssignFitness(
                archive,
                problem.ObjectiveSenses);

            List<MoCandidate> offspring =
                new(parameters.PopulationSize);

            while (offspring.Count <
                   parameters.PopulationSize)
            { // Perform one pass while the loop condition still permits progress.
                MoCandidate first =
                    archive[
                        MultiobjectiveAdvancedToolkit.TournamentByFitness(
                            archive,
                            random)];

                MoCandidate second =
                    archive[
                        MultiobjectiveAdvancedToolkit.TournamentByFitness(
                            archive,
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

            population = offspring;
        } // Finish the current indexed update before advancing generation.

        return new MultiobjectiveOptimizationResult(
            MultiobjectiveToolkit.ResultFront(
                archive,
                problem.ObjectiveSenses),
            evaluations,
            parameters.MaximumGenerations,
            seed);
    } // End the run after its result or stopping path has been resolved.

    private static void AssignFitness(
        IReadOnlyList<MoCandidate> candidates,
        IReadOnlyList<OptimizationSense> senses)
    {
        int n = candidates.Count;
        int[] strength = new int[n];

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
            for (int j = 0; j < n; j++)
                if (i != j &&
                    ParetoDominance.Compare(
                        candidates[i].Objectives,
                        candidates[j].Objectives,
                        senses) < 0)
                    strength[i]++;

        // Array-backed senses have no user-defined indexer. Keep the original
        // distance path for custom collections.
        double[][]? normalized = null;
        if (n > 1 && senses is OptimizationSense[])
        {
            normalized = new double[n][];
            for (int i = 0; i < n; i++) // Process all n indexed items in order.
                normalized[i] = MultiobjectiveAdvancedToolkit.NormalizeObjectives(
                    candidates[i], candidates, senses);
        }


        int k =
            Math.Max(
                1,
                (int)Math.Sqrt(n));

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            double raw = 0.0;

            for (int j = 0; j < n; j++)
                if (i != j &&
                    ParetoDominance.Compare(
                        candidates[j].Objectives,
                        candidates[i].Objectives,
                        senses) < 0)
                    raw += strength[j];

            List<double> distances = new();

            for (int j = 0; j < n; j++)
            { // Process the current item selected by the j index.
                if (i == j)
                    continue;

                distances.Add(
                    normalized is null
                        ? MultiobjectiveAdvancedToolkit.ObjectiveDistance(
                            candidates[i], candidates[j], candidates, senses)
                        : MultiobjectiveAdvancedToolkit.DecisionDistance(
                            normalized[i], normalized[j]));
            } // Finish the current indexed update before advancing j.

            distances.Sort();

            double sigma =
                distances.Count == 0
                    ? double.PositiveInfinity
                    : distances[
                        Math.Min(
                            k - 1,
                            distances.Count - 1)];

            double density =
                1.0 /
                (sigma + 2.0);

            candidates[i].Fitness =
                raw + density;
        } // Finish the current indexed update before advancing i.
    }

    private static List<MoCandidate> EnvironmentalSelection(
        IReadOnlyList<MoCandidate> union,
        int archiveSize,
        IReadOnlyList<OptimizationSense> senses)
    {
        List<MoCandidate> selected =
            union
                .Where(candidate => candidate.Fitness < 1.0)
                .Select(MultiobjectiveToolkit.Clone)
                .ToList();

        if (selected.Count > archiveSize)
            return MultiobjectiveAdvancedToolkit.TruncateByNearestNeighbor(
                selected,
                archiveSize,
                senses);

        if (selected.Count < archiveSize)
        {
            IEnumerable<MoCandidate> remaining =
                union
                    .Where(candidate => candidate.Fitness >= 1.0)
                    .OrderBy(candidate => candidate.Fitness);

            foreach (MoCandidate candidate in remaining)
            { // Handle the current candidate from the input sequence.
                if (selected.Count >= archiveSize)
                    break;

                selected.Add(
                    MultiobjectiveToolkit.Clone(
                        candidate));
            } // Finish the current candidate before advancing the sequence.
        }

        return selected;
    }
} // End the scope of the members that make up Spea2Optimizer.
