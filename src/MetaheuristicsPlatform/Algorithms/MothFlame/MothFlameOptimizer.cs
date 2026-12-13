using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.MothFlame;

/// <summary>Implements Moth-Flame Optimization for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free optimization with logarithmic moth-to-flame spirals and a linearly decreasing flame count</remarks>
public sealed class MothFlameOptimizer :
    IMetaheuristic<double[], MothFlameOptimizerParameters>
{
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.MothFlameOptimization,
            Name = "Moth-Flame Optimization",
            Acronym = "MFO",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence,
            Mechanisms = MetaheuristicMechanism.Swarm,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [MothFlameOptimizerReferences.Mirjalili2015]
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public MothFlameOptimizerParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        MothFlameOptimizerParameters parameters, // Algorithm-specific configuration for this run.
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
                "MFO requires ISpanContinuousOptimizationProblem.");

        IBoundedContinuousSearchSpace searchSpace =
            continuousProblem.SearchSpace;

        int dimension = searchSpace.Dimension;
        int n = parameters.PopulationSize;

        if (dimension <= 0)
            throw new InvalidOperationException("MFO requires a positive dimension.");

        double[][] moths = CreatePopulation(n, dimension);
        double[][] nextMoths = CreatePopulation(n, dimension);
        double[][] flames = CreatePopulation(n, dimension);
        double[][] merged = CreatePopulation(2 * n, dimension);
        double[] objectives = new double[n];
        double[] flameObjectives = new double[n];
        double[] mergedObjectives = new double[2 * n];

        var context = new OptimizationContext<double[]>(
            Descriptor,
            problem,
            solutionCloner,
            stoppingCriterion,
            options,
            callback,
            cancellationToken);

        var state = new MothFlameOptimizerState(
            0,
            MothFlameOptimizerPhase.Initialization,
            n,
            n,
            -1.0,
            null);

        context.Start(state);

        for (int i = 0; i < n; i++)
        {
            searchSpace.Sample(context.Random, moths[i]);
            objectives[i] = context.Evaluate(moths[i], state);
            RequireFinite(objectives[i]);

            StoppingDecision stop = context.EvaluateStopping(state);
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        }

        InitializeFlames(
            moths,
            objectives,
            flames,
            flameObjectives,
            problem.Sense,
            dimension);

        for (int iteration = 1;
             iteration <= parameters.MaximumIterations;
             iteration++)
        {
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int flameCount = Math.Clamp(
                (int)Math.Round(
                    n -
                    iteration *
                    ((n - 1.0) / parameters.MaximumIterations),
                    MidpointRounding.AwayFromZero),
                1,
                n);

            double a =
                -1.0 -
                (double)iteration /
                parameters.MaximumIterations;

            state = new MothFlameOptimizerState(
                iteration - 1,
                MothFlameOptimizerPhase.Search,
                n,
                flameCount,
                a,
                flameObjectives[0]);

            for (int i = 0; i < n; i++)
            {
                int flameIndex =
                    Math.Min(i, flameCount - 1);

                for (int d = 0; d < dimension; d++)
                {
                    double distance =
                        Math.Abs(
                            flames[flameIndex][d] -
                            moths[i][d]);

                    double tau =
                        (a - 1.0) *
                        context.Random.NextDouble() +
                        1.0;

                    nextMoths[i][d] =
                        distance *
                        Math.Exp(parameters.SpiralConstant * tau) *
                        Math.Cos(2.0 * Math.PI * tau) +
                        flames[flameIndex][d];
                }

                searchSpace.Clamp(nextMoths[i]);

                objectives[i] =
                    context.Evaluate(nextMoths[i], state);

                RequireFinite(objectives[i]);

                StoppingDecision stop = context.EvaluateStopping(state);
                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            }

            MergeAndSelectFlames(
                nextMoths,
                objectives,
                flames,
                flameObjectives,
                merged,
                mergedObjectives,
                problem.Sense,
                dimension);

            (moths, nextMoths) =
                (nextMoths, moths);

            state = new MothFlameOptimizerState(
                iteration,
                MothFlameOptimizerPhase.CompletedIteration,
                n,
                flameCount,
                a,
                flameObjectives[0]);

            context.CompleteIteration(
                state.BestFlameFitness,
                state);

            StoppingDecision iterationStop =
                context.EvaluateStopping(state);

            if (iterationStop.ShouldStop)
                return context.Complete(iterationStop, state);
        }

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumMothFlameIterations",
                "The configured MFO iteration limit was reached."),
            state);
    }

    private static double[][] CreatePopulation(int count, int dimension)
    {
        double[][] population = new double[count][];
        for (int i = 0; i < count; i++)
            population[i] = new double[dimension];
        return population;
    }

    private static void InitializeFlames(
        double[][] moths,
        double[] objectives,
        double[][] flames,
        double[] flameObjectives,
        OptimizationSense sense,
        int dimension)
    {
        int[] order = RankBestFirst(objectives, sense);

        for (int rank = 0; rank < order.Length; rank++) // Visit each element of order in index order.
        {
            int source = order[rank];
            Array.Copy(moths[source], flames[rank], dimension);
            flameObjectives[rank] = objectives[source];
        }
    }

    private static void MergeAndSelectFlames(
        double[][] moths,
        double[] objectives,
        double[][] flames,
        double[] flameObjectives,
        double[][] merged,
        double[] mergedObjectives,
        OptimizationSense sense,
        int dimension)
    {
        int n = moths.Length;

        for (int i = 0; i < n; i++)
        {
            Array.Copy(moths[i], merged[i], dimension);
            mergedObjectives[i] = objectives[i];
            Array.Copy(flames[i], merged[n + i], dimension);
            mergedObjectives[n + i] = flameObjectives[i];
        }

        int[] order = RankBestFirst(mergedObjectives, sense);

        for (int rank = 0; rank < n; rank++)
        {
            int source = order[rank];
            Array.Copy(merged[source], flames[rank], dimension);
            flameObjectives[rank] = mergedObjectives[source];
        }
    }

    private static int[] RankBestFirst(
        ReadOnlySpan<double> values,
        OptimizationSense sense)
    {
        int[] order = Enumerable.Range(0, values.Length).ToArray();
        double[] snapshot = values.ToArray();

        Array.Sort(
            order,
            (left, right) =>
            {
                if (snapshot[left] == snapshot[right])
                    return left.CompareTo(right);

                return sense.IsBetter(snapshot[left], snapshot[right])
                    ? -1
                    : 1;
            });

        return order;
    }

    private static void RequireFinite(double value)
    {
        if (!double.IsFinite(value))
            throw new InvalidOperationException("MFO requires finite objective values.");
    }
}
