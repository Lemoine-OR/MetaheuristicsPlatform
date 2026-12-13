using MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced;
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.MoeadDe;

/// <summary>Implements MOEA/D-DE for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class MoeadDeOptimizer :
    IMultiobjectiveOptimizer<MoeadDeParameters>
{ // Keep the implementation and owned state for MoeadDeOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.MoeadDe,
            Name = "MOEA/D-DE",
            Acronym = "MOEA/D-DE",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary,
            Mechanisms = MetaheuristicMechanism.Adaptive,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = new[] { MoeadDeReferences.LiZhang2009 }
        };

    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultiobjectiveOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        MoeadDeParameters parameters, // Algorithm-specific configuration for this run.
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
        int n = parameters.PopulationSize;
        int d = problem.SearchSpace.Dimension;

        List<MoCandidate> population =
            MultiobjectiveToolkit.Initialize(
                problem,
                n,
                random,
                ref evaluations);

        double[][] weights =
            CreateWeights(
                n,
                problem.ObjectiveCount,
                random); // Continue sampling from the stream supplied by the caller.

        int[][] neighborhoods =
            CreateNeighborhoods(
                weights,
                parameters.NeighborhoodSize);

        double[] ideal =
            MultiobjectiveAdvancedToolkit.IdealPoint(
                population,
                problem.ObjectiveSenses);

        int[] allIndices =
            Enumerable.Range(0, n)
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        for (int generation = 0;
             generation < parameters.MaximumGenerations;
             generation++)
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            for (int subproblem = 0;
                 subproblem < n;
                 subproblem++)
            { // Process the current item selected by the subproblem index.
                int[] pool =
                    random.NextDouble() <
                    parameters.NeighborhoodMatingProbability
                        ? neighborhoods[subproblem]
                        : allIndices;

                int first =
                    pool[
                        random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                            pool.Length)];

                int second =
                    pool[
                        random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                            pool.Length)];

                while (second == first)
                    second =
                        pool[
                            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                                pool.Length)];

                double[] child =
                    (double[])population[subproblem].Position.Clone();

                int forced =
                    random.NextInt32(d);

                for (int coordinate = 0;
                     coordinate < d;
                     coordinate++)
                { // Process the current item selected by the coordinate index.
                    if (coordinate == forced ||
                        random.NextDouble() <
                        parameters.CrossoverProbability)
                        child[coordinate] =
                            population[subproblem].Position[coordinate] +
                            parameters.DifferentialWeight *
                            (
                                population[first].Position[coordinate] -
                                population[second].Position[coordinate]);
                } // Finish the current indexed update before advancing coordinate.

                problem.SearchSpace.Clamp(child);

                MoCandidate candidate =
                    MultiobjectiveToolkit.Evaluate(
                        problem,
                        child,
                        ref evaluations);

                for (int objective = 0;
                     objective < ideal.Length;
                     objective++)
                    ideal[objective] =
                        Math.Min(
                            ideal[objective],
                            MultiobjectiveToolkit.Normalize(
                                candidate.Objectives[objective],
                                problem.ObjectiveSenses[objective]));

                int replacements = 0;

                foreach (int neighbor in neighborhoods[subproblem])
                { // Handle the current neighbor from the input sequence.
                    if (replacements >=
                        parameters.MaximumReplacements)
                        break;

                    double candidateValue =
                        MultiobjectiveToolkit.Tchebycheff(
                            candidate.Objectives,
                            weights[neighbor],
                            ideal,
                            problem.ObjectiveSenses);

                    double currentValue =
                        MultiobjectiveToolkit.Tchebycheff(
                            population[neighbor].Objectives,
                            weights[neighbor],
                            ideal,
                            problem.ObjectiveSenses);

                    if (candidateValue <= currentValue)
                    {
                        population[neighbor] =
                            MultiobjectiveToolkit.Clone(
                                candidate);

                        replacements++;
                    }
                } // Finish the current neighbor before advancing the sequence.
            } // Finish the current indexed update before advancing subproblem.
        } // Finish the current indexed update before advancing generation.

        return new MultiobjectiveOptimizationResult(
            MultiobjectiveToolkit.ResultFront(
                population,
                problem.ObjectiveSenses),
            evaluations,
            parameters.MaximumGenerations,
            seed);
    } // End the run after its result or stopping path has been resolved.

    private static double[][] CreateWeights(
        int count,
        int objectives,
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the inputs and configuration assembled by CreateWeights.
        double[][] weights =
            new double[count][];

        for (int i = 0; i < count; i++)
        { // Process the current item selected by the i index.
            if (objectives == 2)
            {
                double first =
                    i /
                    (double)Math.Max(
                        count - 1,
                        1);

                weights[i] =
                    new[]
                    { // List the values in the order expected by the receiving operation.
                        first,
                        1.0 - first
                    };
            }
            else
                weights[i] =
                    MultiobjectiveAdvancedToolkit.RandomWeights(
                        objectives,
                        random);
        } // Finish the current indexed update before advancing i.

        return weights;
    } // Finish construction before returning the requested component or value.

    private static int[][] CreateNeighborhoods(
        double[][] weights,
        int size)
    { // Prepare the inputs and configuration assembled by CreateNeighborhoods.
        int n = weights.Length;
        int[][] result = new int[n][];

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            int index = i;

            result[i] =
                Enumerable.Range(0, n)
                    .OrderBy(
                        other =>
                            DistanceSquared(
                                weights[index],
                                weights[other]))
                    .Take(size)
                    .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.
        } // Finish the current indexed update before advancing i.

        return result;
    } // Finish construction before returning the requested component or value.

    private static double DistanceSquared(
        ReadOnlySpan<double> first,
        ReadOnlySpan<double> second)
    {
        double sum = 0.0;

        for (int i = 0; i < first.Length; i++) // Visit each element of first in index order.
        { // Process the current item selected by the i index.
            double delta = first[i] - second[i];
            sum += delta * delta;
        } // Finish the current indexed update before advancing i.

        return sum;
    }
} // End the scope of the members that make up MoeadDeOptimizer.
