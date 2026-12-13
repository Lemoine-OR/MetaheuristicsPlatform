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
{ // Keep the implementation and owned state for FireflyOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.Firefly,
            Name = "Firefly Algorithm",
            Acronym = "FA",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence,
            Mechanisms = MetaheuristicMechanism.Swarm,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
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
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.
        ArgumentNullException.ThrowIfNull(stoppingCriterion); // Require the policy that controls termination at search checkpoints.

        parameters.Validate(); // Reject inconsistent search settings before using them.

        if (problem is not ISpanContinuousOptimizationProblem continuousProblem) // Require the bounded continuous span contract before using its representation-specific path.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new NotSupportedException(
                "Firefly Algorithm requires ISpanContinuousOptimizationProblem.");
        } // Continue into the operation only when the guard permits it.

        IBoundedContinuousSearchSpace searchSpace =
            continuousProblem.SearchSpace;

        int dimension =
            searchSpace.Dimension;

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Firefly Algorithm requires a positive search-space dimension.");
        } // Continue into the operation only when the guard permits it.

        int populationSize =
            parameters.PopulationSize;

        double[][] fireflies =
            new double[populationSize][];

        double[] objectiveValues =
            new double[populationSize];

        for (int i = 0; i < populationSize; i++)
        { // Process the current item selected by the i index.
            fireflies[i] =
                new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.
        } // Finish the current indexed update before advancing i.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<double[]>(
                Descriptor,
                problem,
                solutionCloner,
                stoppingCriterion,
                options,
                callback,
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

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

        context.Start(state); // Publish the initial state before advancing the search.

        double? initializationBest =
            null;

        for (int i = 0; i < populationSize; i++)
        { // Process the current item selected by the i index.
            searchSpace.Sample(
                context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                fireflies[i]);

            objectiveValues[i] =
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    fireflies[i],
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            RequireFiniteObjective(
                objectiveValues[i]);

            initializationBest =
                UpdateBest(
                    problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                    initializationBest,
                    objectiveValues[i]);

            StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    stop, // Attach the current termination decision when finalizing the run.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the early return scoped to a positive stop decision.
        } // Finish the current indexed update before advancing i.

        int totalMoves = 0;

        for (int iteration = 1;
             iteration <= parameters.MaximumIterations;
             iteration++)
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int iterationMoves = 0;

            double? iterationBest =
                FindBestObjective(
                    objectiveValues,
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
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
            { // Process the current item selected by the i index.
                for (int j = 0; j < populationSize; j++)
                { // Process the current item selected by the j index.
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
                        context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

                    double movedObjective =
                        context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                            fireflies[i],
                            state); // Supply the algorithm's state snapshot for this lifecycle operation.

                    RequireFiniteObjective(
                        movedObjective);

                    objectiveValues[i] =
                        movedObjective;

                    totalMoves++;
                    iterationMoves++;

                    iterationBest =
                        UpdateBest(
                            problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                            iterationBest,
                            movedObjective);

                    state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                        state with
                        {
                            TotalMoves = totalMoves,
                            IterationMoves = iterationMoves,
                            IterationBestFitness = iterationBest
                        };

                    StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                        context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                            state); // Supply the algorithm's state snapshot for this lifecycle operation.

                    if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                    { // Take the requested termination path before starting another search step.
                        // A partial pairwise sweep is observable but is not a
                        // completed Firefly iteration.
                        return context.Complete( // Finalize the run using the stop decision and state supplied below.
                            stop, // Attach the current termination decision when finalizing the run.
                            state); // Supply the algorithm's state snapshot for this lifecycle operation.
                    } // Keep the early return scoped to a positive stop decision.
                } // Finish the current indexed update before advancing j.
            } // Finish the current indexed update before advancing i.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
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

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                iterationBest,
                state); // Publish the algorithm-specific state after completing this iteration.

            StoppingDecision iterationStop =
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            if (iterationStop.ShouldStop)
            {
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    iterationStop,
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            }
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumFireflyIterations",
                "The configured Firefly Algorithm iteration limit was reached."),
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static void MoveTowardBrighterFirefly(
        double[] current,
        ReadOnlySpan<double> brighter,
        FireflyParameters parameters,
        IBoundedContinuousSearchSpace searchSpace,
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    {
        double distanceSquared =
            SquaredDistance(
                current,
                brighter);

        if (!double.IsFinite(distanceSquared))
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Firefly Algorithm requires finite pairwise squared distances.");
        } // Keep the validation failure inside the guard condition.

        double exponent =
            parameters.LightAbsorptionCoefficient == 0.0
                ? 0.0
                : -parameters.LightAbsorptionCoefficient * distanceSquared;

        double attractiveness =
            parameters.BaseAttractiveness *
            Math.Exp(exponent);

        if (!double.IsFinite(attractiveness))
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Firefly Algorithm produced a non-finite attractiveness value.");
        } // Keep the validation failure inside the guard condition.

        for (int coordinate = 0;
             coordinate < current.Length;
             coordinate++)
        { // Process the current item selected by the coordinate index.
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
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Firefly Algorithm produced a non-finite moved coordinate.");
            } // Keep the validation failure inside the guard condition.

            current[coordinate] =
                updated;
        } // Finish the current indexed update before advancing coordinate.

        searchSpace.Clamp(
            current.AsSpan());
    }

    private static double SquaredDistance(
        ReadOnlySpan<double> left,
        ReadOnlySpan<double> right)
    {
        double sum = 0.0;

        for (int i = 0; i < left.Length; i++) // Visit each element of left in index order.
        { // Process the current item selected by the i index.
            double delta =
                left[i] -
                right[i];

            sum +=
                delta *
                delta;
        } // Finish the current indexed update before advancing i.

        return sum;
    }

    private static double? FindBestObjective(
        ReadOnlySpan<double> objectiveValues,
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    {
        double? best = null;

        for (int i = 0; i < objectiveValues.Length; i++) // Visit each element of objectiveValues in index order.
        { // Process the current item selected by the i index.
            best =
                UpdateBest(
                    sense,
                    best,
                    objectiveValues[i]);
        } // Finish the current indexed update before advancing i.

        return best;
    }

    private static double? UpdateBest(
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double? current,
        double candidate)
    { // Keep the intermediate state for UpdateBest local to this update.
        if (!current.HasValue ||
            sense.IsBetter(
                candidate,
                current.Value))
        {
            return candidate;
        }

        return current;
    } // Finish the update before the next search step observes the resulting state.

    private static void RequireFiniteObjective(
        double objective)
    {
        if (!double.IsFinite(objective))
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Firefly Algorithm requires finite objective values.");
        } // Keep the validation failure inside the guard condition.
    }
} // End the scope of the members that make up FireflyOptimizer.
