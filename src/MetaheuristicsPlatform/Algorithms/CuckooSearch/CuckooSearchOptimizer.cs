using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.CuckooSearch;

/// <summary>Implements Cuckoo Search via Levy Flights for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free optimization with Levy-flight exploration and nest abandonment</remarks>
public sealed class CuckooSearchOptimizer :
    IMetaheuristic<double[], CuckooSearchParameters>
{
    // Fixed numerical realization of the published Levy-flight operator.
    private const double MantegnaSigmaBeta15 =
        0.6965745025576968;

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.CuckooSearch,
            Name = "Cuckoo Search via Levy Flights",
            Acronym = "CS",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence,
            Mechanisms = MetaheuristicMechanism.Swarm,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [CuckooSearchReferences.YangDeb2009]
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public CuckooSearchParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

    /// <summary>Runs this optimizer against the supplied problem using the configured search and stopping policies.</summary>
    /// <param name="problem">Problem that supplies the objective and its optimization direction.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="solutionCloner">Cloner used to capture independent solution snapshots.</param>
    /// <param name="stoppingCriterion">Criterion evaluated at the checkpoints defined by the implementation.</param>
    /// <param name="options">Optional run-wide settings such as the random seed.</param>
    /// <param name="callback">Optional observer of the optimization lifecycle.</param>
    /// <param name="cancellationToken">Token the run can observe when cancellation is requested.</param>
    /// <returns>The optimization result, including the best solution tracked by the run.</returns>
    public OptimizationResult<double[]> Optimize( // Start the platform lifecycle with the problem and policies chosen by the caller.
        IOptimizationProblem<double[]> problem, // Problem that supplies the objective and its optimization direction.
        CuckooSearchParameters parameters, // Algorithm-specific configuration for this run.
        ISolutionCloner<double[]> solutionCloner, // Cloner used to capture independent solution snapshots.
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        IOptimizationCallback<double[]>? callback = null, // Optional observer of the optimization lifecycle.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    {
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.
        ArgumentNullException.ThrowIfNull(stoppingCriterion); // Require the policy that controls termination at search checkpoints.
        parameters.Validate(); // Reject inconsistent search settings before using them.

        if (problem is not ISpanContinuousOptimizationProblem continuousProblem)
            throw new NotSupportedException(
                "Cuckoo Search requires ISpanContinuousOptimizationProblem.");

        IBoundedContinuousSearchSpace searchSpace =
            continuousProblem.SearchSpace;

        int dimension =
            searchSpace.Dimension;

        if (dimension <= 0)
            throw new InvalidOperationException(
                "Cuckoo Search requires a positive dimension.");

        int n =
            parameters.NestCount;

        double[][] nests =
            new double[n][];

        double[] objectives =
            new double[n];

        for (int i = 0; i < n; i++)
            nests[i] = new double[dimension];

        var context =
            new OptimizationContext<double[]>(
                Descriptor,
                problem,
                solutionCloner,
                stoppingCriterion,
                options,
                callback,
                cancellationToken);

        var state =
            new CuckooSearchState(
                0,
                CuckooSearchPhase.Initialization,
                n,
                0,
                0,
                null);

        context.Start(state);

        for (int i = 0; i < n; i++)
        {
            searchSpace.Sample(
                context.Random,
                nests[i]);

            objectives[i] =
                context.Evaluate(
                    nests[i],
                    state);

            RequireFinite(objectives[i]);

            StoppingDecision stop =
                context.EvaluateStopping(state);

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        }

        int levyFlights = 0;
        int abandonedNests = 0;

        double[] candidate =
            new double[dimension];

        for (int iteration = 1;
             iteration <= parameters.MaximumIterations;
             iteration++)
        {
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            state =
                new CuckooSearchState(
                    iteration - 1,
                    CuckooSearchPhase.Search,
                    n,
                    levyFlights,
                    abandonedNests,
                    BestObjective(objectives, problem.Sense));

            int cuckoo =
                context.Random.NextInt32(n);

            for (int d = 0; d < dimension; d++)
            {
                candidate[d] =
                    nests[cuckoo][d] +
                    parameters.LevyScale *
                    LevyStep(context.Random);
            }

            searchSpace.Clamp(
                candidate.AsSpan());

            double candidateObjective =
                context.Evaluate(
                    candidate,
                    state);

            RequireFinite(candidateObjective);

            levyFlights++;

            int target =
                context.Random.NextInt32(n);

            if (problem.Sense.IsBetter(
                    candidateObjective,
                    objectives[target]))
            {
                Array.Copy(
                    candidate,
                    nests[target],
                    dimension);

                objectives[target] =
                    candidateObjective;
            }

            state =
                state with
                {
                    LevyFlights = levyFlights
                };

            StoppingDecision cuckooStop =
                context.EvaluateStopping(state);

            if (cuckooStop.ShouldStop)
                return context.Complete(cuckooStop, state);

            int abandonCount =
                Math.Max(
                    1,
                    (int)Math.Ceiling(
                        parameters.DiscoveryProbability * n));

            int[] worstFirst =
                RankWorstFirst(
                    objectives,
                    problem.Sense);

            for (int k = 0; k < abandonCount; k++)
            {
                int index =
                    worstFirst[k];

                searchSpace.Sample(
                    context.Random,
                    nests[index]);

                objectives[index] =
                    context.Evaluate(
                        nests[index],
                        state);

                RequireFinite(objectives[index]);

                abandonedNests++;

                state =
                    state with
                    {
                        AbandonedNests = abandonedNests
                    };

                StoppingDecision stop =
                    context.EvaluateStopping(state);

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            }

            state =
                new CuckooSearchState(
                    iteration,
                    CuckooSearchPhase.CompletedIteration,
                    n,
                    levyFlights,
                    abandonedNests,
                    BestObjective(objectives, problem.Sense));

            context.CompleteIteration(
                state.IterationBestFitness,
                state);

            StoppingDecision iterationStop =
                context.EvaluateStopping(state);

            if (iterationStop.ShouldStop)
                return context.Complete(iterationStop, state);
        }

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumCuckooSearchIterations",
                "The configured Cuckoo Search iteration limit was reached."),
            state);
    }

    private static double LevyStep(
        IRandomSource random)
    {
        double u =
            MantegnaSigmaBeta15 *
            StandardNormal(random);

        double v =
            StandardNormal(random);

        double denominator =
            Math.Pow(
                Math.Abs(v),
                2.0 / 3.0);

        if (denominator < 1e-15)
            denominator = 1e-15;

        return u / denominator;
    }

    private static double StandardNormal(
        IRandomSource random)
    {
        double u1 =
            Math.Max(
                random.NextDouble(),
                1e-15);

        double u2 =
            random.NextDouble();

        return
            Math.Sqrt(
                -2.0 * Math.Log(u1)) *
            Math.Cos(
                2.0 * Math.PI * u2);
    }

    private static int[] RankWorstFirst(
        ReadOnlySpan<double> values,
        OptimizationSense sense)
    {
        int[] order =
            Enumerable.Range(
                0,
                values.Length).ToArray();

        double[] snapshot =
            values.ToArray();

        Array.Sort(
            order,
            (left, right) =>
            {
                if (snapshot[left] == snapshot[right])
                    return left.CompareTo(right);

                return sense.IsBetter(
                    snapshot[left],
                    snapshot[right])
                    ? 1
                    : -1;
            });

        return order;
    }

    private static double BestObjective(
        ReadOnlySpan<double> values,
        OptimizationSense sense)
    {
        double best =
            values[0];

        for (int i = 1; i < values.Length; i++)
        {
            if (sense.IsBetter(values[i], best))
                best = values[i];
        }

        return best;
    }

    private static void RequireFinite(double value)
    {
        if (!double.IsFinite(value))
        {
            throw new InvalidOperationException(
                "Cuckoo Search requires finite objective values.");
        }
    }
}
