using MetaheuristicsPlatform.Callbacks;
using MetaheuristicsPlatform.Catalog;
using MetaheuristicsPlatform.Classification;
using MetaheuristicsPlatform.Core;
using MetaheuristicsPlatform.Random;
using MetaheuristicsPlatform.SearchSpaces.Continuous;
using MetaheuristicsPlatform.Stopping;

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
            SolutionModel = MetaheuristicSolutionModel.Population,
            Families = MetaheuristicFamily.SwarmIntelligence,
            Mechanisms = MetaheuristicMechanism.Swarm,
            SearchSpaces = SearchSpaceKind.Continuous,
            IsStochastic = true,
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
        IOptimizationProblem<double[]> problem,
        FlowerPollinationParameters parameters,
        ISolutionCloner<double[]> solutionCloner,
        IStoppingCriterion stoppingCriterion,
        OptimizationOptions? options = null,
        IOptimizationCallback<double[]>? callback = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(problem);
        ArgumentNullException.ThrowIfNull(parameters);
        ArgumentNullException.ThrowIfNull(solutionCloner);
        ArgumentNullException.ThrowIfNull(stoppingCriterion);
        parameters.Validate();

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

            if (stop.ShouldStop)
                return context.Complete(stop, state);
        }

        int globalCount = 0;
        int localCount = 0;

        double[] candidate =
            new double[dimension];

        for (int iteration = 1;
             iteration <= parameters.MaximumIterations;
             iteration++)
        {
            cancellationToken.ThrowIfCancellationRequested();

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
                {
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

                if (stop.ShouldStop)
                    return context.Complete(stop, state);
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

        return context.Complete(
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
