using MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced;
using MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaIII;
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.ThetaDea;

/// <summary>Implements Theta-Dominance Evolutionary Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class ThetaDeaOptimizer :
    IMultiobjectiveOptimizer<ThetaDeaParameters>
{ // Keep the implementation and owned state for ThetaDeaOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.ThetaDea,
            Name = "Theta-Dominance Evolutionary Algorithm",
            Acronym = "theta-DEA",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary,
            Mechanisms = MetaheuristicMechanism.Adaptive,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = new[] { ThetaDeaReferences.YuanXuWangYao2016 }
        };

    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultiobjectiveOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        ThetaDeaParameters parameters, // Algorithm-specific configuration for this run.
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

            AssignThetaFitness(
                population,
                references,
                parameters.Theta,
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

            AssignThetaFitness(
                union,
                references,
                parameters.Theta,
                problem.ObjectiveSenses);

            population =
                union
                    .OrderBy(candidate => candidate.Fitness)
                    .Take(parameters.PopulationSize)
                    .Select(MultiobjectiveToolkit.Clone)
                    .ToList();
        } // Finish the current indexed update before advancing generation.

        return new MultiobjectiveOptimizationResult(
            MultiobjectiveToolkit.ResultFront(
                population,
                problem.ObjectiveSenses),
            evaluations,
            parameters.MaximumGenerations,
            seed);
    } // End the run after its result or stopping path has been resolved.

    private static void AssignThetaFitness(
        IReadOnlyList<MoCandidate> candidates,
        double[][] references,
        double theta,
        IReadOnlyList<OptimizationSense> senses)
    {
        double[][] normalized =
            candidates
                .Select(
                    candidate =>
                        MultiobjectiveAdvancedToolkit.NormalizeObjectives(
                            candidate,
                            candidates,
                            senses))
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        Dictionary<int, List<int>> clusters = new();
        double[] pbi = new double[candidates.Count];

        for (int i = 0; i < candidates.Count; i++)
        { // Process the current item selected by the i index.
            var association =
                ReferenceDirectionUtilities.Associate(
                    normalized[i],
                    references);

            pbi[i] =
                MultiobjectiveAdvancedToolkit.Pbi(
                    normalized[i],
                    references[association.Reference],
                    theta);

            if (!clusters.TryGetValue(
                    association.Reference,
                    out List<int>? indices))
            {
                indices = new();
                clusters[association.Reference] = indices;
            }

            indices.Add(i);
        } // Finish the current indexed update before advancing i.

        foreach (List<int> cluster in clusters.Values)
        { // Handle the current cluster from the input sequence.
            int rank = 0;

            foreach (int index in
                cluster.OrderBy(
                    value => pbi[value]))
            { // Handle the current index from the input sequence.
                candidates[index].Fitness =
                    rank +
                    pbi[index] /
                    (1.0 + pbi[index]);

                rank++;
            } // Finish the current index before advancing the sequence.
        } // Finish the current cluster before advancing the sequence.
    }
} // End the scope of the members that make up ThetaDeaOptimizer.
