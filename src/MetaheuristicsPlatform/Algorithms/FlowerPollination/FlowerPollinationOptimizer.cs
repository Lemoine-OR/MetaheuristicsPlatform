using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.FlowerPollination;

/// <summary>Implements Flower Pollination Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free optimization mixing global Levy pollination and local flower constancy</remarks>
public sealed class FlowerPollinationOptimizer :
    IMetaheuristic<double[], FlowerPollinationParameters>
{
    // Fixed numerical realization of the published Levy-flight operator.
    private const double MantegnaSigmaBeta15 =
        0.6965745025576968;

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.FlowerPollinationAlgorithm,
            Name = "Flower Pollination Algorithm",
            Acronym = "FPA",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence,
            Mechanisms = MetaheuristicMechanism.Swarm,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [FlowerPollinationReferences.Yang2012]
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public FlowerPollinationParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        FlowerPollinationParameters parameters, // Algorithm-specific configuration for this run.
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
                "FPA requires ISpanContinuousOptimizationProblem.");

        IBoundedContinuousSearchSpace searchSpace =
            continuousProblem.SearchSpace;

        int dimension =
            searchSpace.Dimension;

        if (dimension <= 0)
            throw new InvalidOperationException(
                "FPA requires a positive dimension.");

        int n =
            parameters.PopulationSize;

        double[][] flowers =
            new double[n][];

        double[] objectives =
            new double[n];

        for (int i = 0; i < n; i++)
            flowers[i] = new double[dimension];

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
            new FlowerPollinationState(
                0,
                FlowerPollinationPhase.Initialization,
                n,
                0,
                0,
                null);

        context.Start(state);

        for (int i = 0; i < n; i++)
        {
            searchSpace.Sample(
                context.Random,
                flowers[i]);

            objectives[i] =
                context.Evaluate(
                    flowers[i],
                    state);

            RequireFinite(objectives[i]);

            StoppingDecision stop =
                context.EvaluateStopping(state);

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        }

        int globalCount = 0;
        int localCount = 0;

        double[] candidate =
            new double[dimension];

        for (int iteration = 1;
             iteration <= parameters.MaximumIterations;
             iteration++)
        {
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int bestIndex =
                BestIndex(
                    objectives,
                    problem.Sense);

            double[] best =
                (double[])flowers[bestIndex].Clone();

            state =
                new FlowerPollinationState(
                    iteration - 1,
                    FlowerPollinationPhase.Search,
                    n,
                    globalCount,
                    localCount,
                    objectives[bestIndex]);

            for (int i = 0; i < n; i++)
            {
                if (context.Random.NextDouble() <
                    parameters.GlobalPollinationProbability)
                {
                    for (int d = 0; d < dimension; d++)
                    {
                        double levy =
                            parameters.LevyScale *
                            LevyStep(context.Random);

                        candidate[d] =
                            flowers[i][d] +
                            levy *
                            (
                                best[d] -
                                flowers[i][d]
                            );
                    }

                    globalCount++;
                }
                else
                { // Handle the complementary case after the preceding condition failed.
                    int first =
                        context.Random.NextInt32(n);

                    int second;

                    do
                    {
                        second =
                            context.Random.NextInt32(n);
                    }
                    while (second == first);

                    double epsilon =
                        context.Random.NextDouble();

                    for (int d = 0; d < dimension; d++)
                    {
                        candidate[d] =
                            flowers[i][d] +
                            epsilon *
                            (
                                flowers[first][d] -
                                flowers[second][d]
                            );
                    }

                    localCount++;
                }

                searchSpace.Clamp(
                    candidate.AsSpan());

                double candidateObjective =
                    context.Evaluate(
                        candidate,
                        state);

                RequireFinite(candidateObjective);

                if (problem.Sense.IsBetter(
                        candidateObjective,
                        objectives[i]))
                {
                    Array.Copy(
                        candidate,
                        flowers[i],
                        dimension);

                    objectives[i] =
                        candidateObjective;
                }

                state =
                    state with
                    {
                        GlobalPollinations = globalCount,
                        LocalPollinations = localCount
                    };

                StoppingDecision stop =
                    context.EvaluateStopping(state);

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            }

            bestIndex =
                BestIndex(
                    objectives,
                    problem.Sense);

            state =
                new FlowerPollinationState(
                    iteration,
                    FlowerPollinationPhase.CompletedIteration,
                    n,
                    globalCount,
                    localCount,
                    objectives[bestIndex]);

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
                "MaximumFlowerPollinationIterations",
                "The configured FPA iteration limit was reached."),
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

    private static int BestIndex(
        ReadOnlySpan<double> values,
        OptimizationSense sense)
    {
        int best = 0;

        for (int i = 1; i < values.Length; i++)
        {
            if (sense.IsBetter(
                    values[i],
                    values[best]))
            {
                best = i;
            }
        }

        return best;
    }

    private static void RequireFinite(double value)
    {
        if (!double.IsFinite(value))
        {
            throw new InvalidOperationException(
                "FPA requires finite objective values.");
        }
    }
}
