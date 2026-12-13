using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.GreyWolf;

/// <summary>Implements Grey Wolf Optimizer for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free optimization using alpha/beta/delta leadership and encircling dynamics</remarks>
public sealed class GreyWolfOptimizer :
    IMetaheuristic<double[], GreyWolfOptimizerParameters>
{
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.GreyWolfOptimizer,
            Name = "Grey Wolf Optimizer",
            Acronym = "GWO",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence,
            Mechanisms = MetaheuristicMechanism.Swarm,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [GreyWolfOptimizerReferences.MirjaliliMirjaliliLewis2014]
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public GreyWolfOptimizerParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        GreyWolfOptimizerParameters parameters, // Algorithm-specific configuration for this run.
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
                "GWO requires ISpanContinuousOptimizationProblem.");

        IBoundedContinuousSearchSpace searchSpace =
            continuousProblem.SearchSpace;

        int dimension =
            searchSpace.Dimension;

        if (dimension <= 0)
            throw new InvalidOperationException(
                "GWO requires a positive dimension.");

        int n =
            parameters.PopulationSize;

        double[][] wolves =
            new double[n][];

        double[][] next =
            new double[n][];

        double[] objectives =
            new double[n];

        for (int i = 0; i < n; i++)
        {
            wolves[i] =
                new double[dimension];

            next[i] =
                new double[dimension];
        }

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
            new GreyWolfOptimizerState(
                0,
                GreyWolfOptimizerPhase.Initialization,
                n,
                2.0,
                null,
                null,
                null);

        context.Start(state);

        for (int i = 0; i < n; i++)
        {
            searchSpace.Sample(
                context.Random,
                wolves[i]);

            objectives[i] =
                context.Evaluate(
                    wolves[i],
                    state);

            RequireFinite(objectives[i]);

            StoppingDecision stop =
                context.EvaluateStopping(state);

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        }

        for (int iteration = 1;
             iteration <= parameters.MaximumIterations;
             iteration++)
        {
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int[] leaders =
                BestThree(
                    objectives,
                    problem.Sense);

            double[] alpha =
                wolves[leaders[0]];

            double[] beta =
                wolves[leaders[1]];

            double[] delta =
                wolves[leaders[2]];

            double a =
                parameters.MaximumIterations == 1
                    ? 0.0
                    : 2.0 -
                      (
                          2.0 *
                          (iteration - 1.0) /
                          (parameters.MaximumIterations - 1.0)
                      );

            state =
                new GreyWolfOptimizerState(
                    iteration - 1,
                    GreyWolfOptimizerPhase.Search,
                    n,
                    a,
                    objectives[leaders[0]],
                    objectives[leaders[1]],
                    objectives[leaders[2]]);

            for (int i = 0; i < n; i++)
            {
                for (int d = 0; d < dimension; d++)
                {
                    double x1 =
                        Encircle(
                            alpha[d],
                            wolves[i][d],
                            a,
                            context.Random.NextDouble(),
                            context.Random.NextDouble());

                    double x2 =
                        Encircle(
                            beta[d],
                            wolves[i][d],
                            a,
                            context.Random.NextDouble(),
                            context.Random.NextDouble());

                    double x3 =
                        Encircle(
                            delta[d],
                            wolves[i][d],
                            a,
                            context.Random.NextDouble(),
                            context.Random.NextDouble());

                    next[i][d] =
                        (x1 + x2 + x3) /
                        3.0;
                }

                searchSpace.Clamp(
                    next[i].AsSpan());

                double nextObjective =
                    context.Evaluate(
                        next[i],
                        state);

                RequireFinite(nextObjective);

                objectives[i] =
                    nextObjective;

                StoppingDecision stop =
                    context.EvaluateStopping(state);

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            }

            (wolves, next) =
                (next, wolves);

            leaders =
                BestThree(
                    objectives,
                    problem.Sense);

            state =
                new GreyWolfOptimizerState(
                    iteration,
                    GreyWolfOptimizerPhase.CompletedIteration,
                    n,
                    a,
                    objectives[leaders[0]],
                    objectives[leaders[1]],
                    objectives[leaders[2]]);

            context.CompleteIteration(
                state.AlphaFitness,
                state);

            StoppingDecision iterationStop =
                context.EvaluateStopping(state);

            if (iterationStop.ShouldStop)
                return context.Complete(iterationStop, state);
        }

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumGreyWolfIterations",
                "The configured GWO iteration limit was reached."),
            state);
    }

    private static double Encircle(
        double leader,
        double current,
        double a,
        double r1,
        double r2)
    {
        double coefficientA =
            (2.0 * a * r1) -
            a;

        double coefficientC =
            2.0 * r2;

        double distance =
            Math.Abs(
                (coefficientC * leader) -
                current);

        return
            leader -
            (coefficientA * distance);
    }

    private static int[] BestThree(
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
                    ? -1
                    : 1;
            });

        return
        [
            order[0],
            order[1],
            order[2]
        ];
    }

    private static void RequireFinite(double value)
    {
        if (!double.IsFinite(value))
        {
            throw new InvalidOperationException(
                "GWO requires finite objective values.");
        }
    }
}
