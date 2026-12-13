using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.Firefly;

/// <summary>
/// Canonical bounded-continuous Firefly Algorithm of Yang with distance-decaying
/// attractiveness and additive uniform randomization.
/// </summary>
public sealed class FireflyOptimizer :
    IMetaheuristic<double[], FireflyParameters>
{
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.Firefly,
            Name = "Firefly Algorithm",
            Acronym = "FA",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence,
            Mechanisms = MetaheuristicMechanism.Swarm,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References =
            [
                FireflyReferences.Yang2009,
                FireflyReferences.Yang2010
            ]
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public FireflyParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
        new();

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
        FireflyParameters parameters, // Algorithm-specific configuration for this run.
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
        {
            throw new NotSupportedException(
                "Firefly Algorithm requires ISpanContinuousOptimizationProblem.");
        }

        IBoundedContinuousSearchSpace searchSpace =
            continuousProblem.SearchSpace;

        int dimension =
            searchSpace.Dimension;

        if (dimension <= 0)
        {
            throw new InvalidOperationException(
                "Firefly Algorithm requires a positive search-space dimension.");
        }

        int populationSize =
            parameters.PopulationSize;

        double[][] fireflies =
            new double[populationSize][];

        double[] objectiveValues =
            new double[populationSize];

        for (int i = 0; i < populationSize; i++)
        {
            fireflies[i] =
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

        FireflyState state =
            new(
                Iteration: 0,
                Phase: FireflyPhase.Initialization,
                PopulationSize: populationSize,
                TotalMoves: 0,
                IterationMoves: 0,
                BaseAttractiveness: parameters.BaseAttractiveness,
                LightAbsorptionCoefficient: parameters.LightAbsorptionCoefficient,
                RandomizationAmplitude: parameters.RandomizationAmplitude,
                IterationBestFitness: null);

        context.Start(state);

        double? initializationBest =
            null;

        for (int i = 0; i < populationSize; i++)
        {
            searchSpace.Sample(
                context.Random,
                fireflies[i]);

            objectiveValues[i] =
                context.Evaluate(
                    fireflies[i],
                    state);

            RequireFiniteObjective(
                objectiveValues[i]);

            initializationBest =
                UpdateBest(
                    problem.Sense,
                    initializationBest,
                    objectiveValues[i]);

            StoppingDecision stop =
                context.EvaluateStopping(
                    state);

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            {
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    stop,
                    state);
            }
        }

        int totalMoves = 0;

        for (int iteration = 1;
             iteration <= parameters.MaximumIterations;
             iteration++)
        {
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int iterationMoves = 0;

            double? iterationBest =
                FindBestObjective(
                    objectiveValues,
                    problem.Sense);

            state =
                new FireflyState(
                    Iteration: iteration - 1,
                    Phase: FireflyPhase.AttractionMoves,
                    PopulationSize: populationSize,
                    TotalMoves: totalMoves,
                    IterationMoves: iterationMoves,
                    BaseAttractiveness: parameters.BaseAttractiveness,
                    LightAbsorptionCoefficient: parameters.LightAbsorptionCoefficient,
                    RandomizationAmplitude: parameters.RandomizationAmplitude,
                    IterationBestFitness: iterationBest);

            for (int i = 0; i < populationSize; i++)
            {
                for (int j = 0; j < populationSize; j++)
                {
                    if (i == j ||
                        !problem.Sense.IsBetter(
                            objectiveValues[j],
                            objectiveValues[i]))
                    {
                        continue;
                    }

                    MoveTowardBrighterFirefly(
                        fireflies[i],
                        fireflies[j],
                        parameters,
                        searchSpace,
                        context.Random);

                    double movedObjective =
                        context.Evaluate(
                            fireflies[i],
                            state);

                    RequireFiniteObjective(
                        movedObjective);

                    objectiveValues[i] =
                        movedObjective;

                    totalMoves++;
                    iterationMoves++;

                    iterationBest =
                        UpdateBest(
                            problem.Sense,
                            iterationBest,
                            movedObjective);

                    state =
                        state with
                        {
                            TotalMoves = totalMoves,
                            IterationMoves = iterationMoves,
                            IterationBestFitness = iterationBest
                        };

                    StoppingDecision stop =
                        context.EvaluateStopping(
                            state);

                    if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                    {
                        // A partial pairwise sweep is observable but is not a
                        // completed Firefly iteration.
                        return context.Complete( // Finalize the run using the stop decision and state supplied below.
                            stop,
                            state);
                    }
                }
            }

            state =
                new FireflyState(
                    Iteration: iteration,
                    Phase: FireflyPhase.CompletedIteration,
                    PopulationSize: populationSize,
                    TotalMoves: totalMoves,
                    IterationMoves: iterationMoves,
                    BaseAttractiveness: parameters.BaseAttractiveness,
                    LightAbsorptionCoefficient: parameters.LightAbsorptionCoefficient,
                    RandomizationAmplitude: parameters.RandomizationAmplitude,
                    IterationBestFitness: iterationBest);

            context.CompleteIteration(
                iterationBest,
                state);

            StoppingDecision iterationStop =
                context.EvaluateStopping(
                    state);

            if (iterationStop.ShouldStop)
            {
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    iterationStop,
                    state);
            }
        }

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumFireflyIterations",
                "The configured Firefly Algorithm iteration limit was reached."),
            state);
    }

    private static void MoveTowardBrighterFirefly(
        double[] current,
        ReadOnlySpan<double> brighter,
        FireflyParameters parameters,
        IBoundedContinuousSearchSpace searchSpace,
        IRandomSource random)
    {
        double distanceSquared =
            SquaredDistance(
                current,
                brighter);

        if (!double.IsFinite(distanceSquared))
        {
            throw new InvalidOperationException(
                "Firefly Algorithm requires finite pairwise squared distances.");
        }

        double exponent =
            parameters.LightAbsorptionCoefficient == 0.0
                ? 0.0
                : -parameters.LightAbsorptionCoefficient * distanceSquared;

        double attractiveness =
            parameters.BaseAttractiveness *
            Math.Exp(exponent);

        if (!double.IsFinite(attractiveness))
        {
            throw new InvalidOperationException(
                "Firefly Algorithm produced a non-finite attractiveness value.");
        }

        for (int coordinate = 0;
             coordinate < current.Length;
             coordinate++)
        {
            double delta =
                brighter[coordinate] -
                current[coordinate];

            double randomization =
                parameters.RandomizationAmplitude *
                (random.NextDouble() - 0.5);

            double updated =
                current[coordinate] +
                (attractiveness * delta) +
                randomization;

            if (!double.IsFinite(updated))
            {
                throw new InvalidOperationException(
                    "Firefly Algorithm produced a non-finite moved coordinate.");
            }

            current[coordinate] =
                updated;
        }

        searchSpace.Clamp(
            current.AsSpan());
    }

    private static double SquaredDistance(
        ReadOnlySpan<double> left,
        ReadOnlySpan<double> right)
    {
        double sum = 0.0;

        for (int i = 0; i < left.Length; i++) // Visit each element of left in index order.
        {
            double delta =
                left[i] -
                right[i];

            sum +=
                delta *
                delta;
        }

        return sum;
    }

    private static double? FindBestObjective(
        ReadOnlySpan<double> objectiveValues,
        OptimizationSense sense)
    {
        double? best = null;

        for (int i = 0; i < objectiveValues.Length; i++) // Visit each element of objectiveValues in index order.
        {
            best =
                UpdateBest(
                    sense,
                    best,
                    objectiveValues[i]);
        }

        return best;
    }

    private static double? UpdateBest(
        OptimizationSense sense,
        double? current,
        double candidate)
    {
        if (!current.HasValue ||
            sense.IsBetter(
                candidate,
                current.Value))
        {
            return candidate;
        }

        return current;
    }

    private static void RequireFiniteObjective(
        double objective)
    {
        if (!double.IsFinite(objective))
        {
            throw new InvalidOperationException(
                "Firefly Algorithm requires finite objective values.");
        }
    }
}
