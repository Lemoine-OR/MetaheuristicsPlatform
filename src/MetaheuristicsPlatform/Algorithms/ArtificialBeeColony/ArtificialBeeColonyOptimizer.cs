using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.ArtificialBeeColony;

/// <summary>
/// Canonical continuous Artificial Bee Colony algorithm of Karaboga and Basturk.
/// </summary>
public sealed class ArtificialBeeColonyOptimizer :
    IMetaheuristic<double[], ArtificialBeeColonyParameters>
{ // Keep the implementation and owned state for ArtificialBeeColonyOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.ArtificialBeeColony,
            Name = "Artificial Bee Colony",
            Acronym = "ABC",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence,
            Mechanisms = MetaheuristicMechanism.Swarm,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
            [
                ArtificialBeeColonyReferences.KarabogaBasturk2007,
                ArtificialBeeColonyReferences.KarabogaBasturk2008
            ]
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public ArtificialBeeColonyParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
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
        ArtificialBeeColonyParameters parameters, // Algorithm-specific configuration for this run.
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

        if (problem is not ISpanContinuousOptimizationProblem continuousProblem)
        {
            throw new NotSupportedException(
                "Artificial Bee Colony requires ISpanContinuousOptimizationProblem.");
        }

        int dimension =
            continuousProblem.SearchSpace.Dimension;

        if (dimension <= 0)
        {
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Artificial Bee Colony requires a positive search-space dimension.");
        }

        int sourceCount =
            parameters.FoodSourceCount;

        int abandonmentLimit =
            ResolveAbandonmentLimit(
                parameters,
                sourceCount,
                dimension);

        double[][] sources =
            new double[sourceCount][];

        double[] objectiveValues =
            new double[sourceCount];

        int[] trials =
            new int[sourceCount];

        double[] selectionWeights =
            new double[sourceCount];

        double[] candidate =
            new double[dimension];

        for (int i = 0; i < sourceCount; i++)
        { // Process the current item selected by the i index.
            sources[i] =
                new double[dimension];
        } // Finish the current indexed update before advancing i.

        var context =
            new OptimizationContext<double[]>(
                Descriptor,
                problem,
                solutionCloner,
                stoppingCriterion,
                options,
                callback,
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        ArtificialBeeColonyState state =
            new(
                Cycle: 0,
                Phase: ArtificialBeeColonyPhase.Initialization,
                FoodSourceCount: sourceCount,
                AbandonmentLimit: abandonmentLimit,
                ScoutReinitializations: 0,
                CycleBestFitness: null);

        context.Start(state); // Publish the initial state before advancing the search.

        for (int i = 0; i < sourceCount; i++)
        { // Process the current item selected by the i index.
            continuousProblem.SearchSpace.Sample(
                context.Random,
                sources[i]);

            objectiveValues[i] =
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    sources[i],
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            RequireFinite(
                objectiveValues[i]);

            StoppingDecision stop =
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            {
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    stop, // Attach the current termination decision when finalizing the run.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            }
        } // Finish the current indexed update before advancing i.

        int scoutReinitializations = 0;

        for (int cycle = 1;
             cycle <= parameters.MaximumCycles;
             cycle++)
        { // Process the current item selected by the cycle index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            double? cycleBest = null;

            state =
                new ArtificialBeeColonyState(
                    Cycle: cycle - 1,
                    Phase: ArtificialBeeColonyPhase.EmployedBees,
                    FoodSourceCount: sourceCount,
                    AbandonmentLimit: abandonmentLimit,
                    ScoutReinitializations: scoutReinitializations,
                    CycleBestFitness: cycleBest);

            for (int source = 0;
                 source < sourceCount;
                 source++)
            { // Process the current item selected by the source index.
                BuildNeighborCandidate(
                    sources,
                    source,
                    candidate,
                    continuousProblem.SearchSpace,
                    context.Random);

                double candidateObjective =
                    context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                        candidate, // Evaluate the proposed candidate through the run's accounting context.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                RequireFinite(
                    candidateObjective);

                cycleBest =
                    UpdateBest(
                        problem.Sense,
                        cycleBest,
                        candidateObjective);

                GreedySelection(
                    problem.Sense,
                    sources[source],
                    ref objectiveValues[source],
                    ref trials[source],
                    candidate,
                    candidateObjective);

                StoppingDecision stop =
                    context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                {
                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        stop, // Attach the current termination decision when finalizing the run.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.
                }
            } // Finish the current indexed update before advancing source.

            BuildSelectionWeights(
                objectiveValues,
                problem.Sense,
                selectionWeights);

            state =
                state with
                {
                    Phase =
                        ArtificialBeeColonyPhase.OnlookerBees,
                    CycleBestFitness =
                        cycleBest
                };

            for (int onlooker = 0;
                 onlooker < sourceCount;
                 onlooker++)
            { // Process the current item selected by the onlooker index.
                int source =
                    SelectSource(
                        selectionWeights,
                        context.Random);

                BuildNeighborCandidate(
                    sources,
                    source,
                    candidate,
                    continuousProblem.SearchSpace,
                    context.Random);

                double candidateObjective =
                    context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                        candidate, // Evaluate the proposed candidate through the run's accounting context.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                RequireFinite(
                    candidateObjective);

                cycleBest =
                    UpdateBest(
                        problem.Sense,
                        cycleBest,
                        candidateObjective);

                GreedySelection(
                    problem.Sense,
                    sources[source],
                    ref objectiveValues[source],
                    ref trials[source],
                    candidate,
                    candidateObjective);

                StoppingDecision stop =
                    context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                {
                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        stop, // Attach the current termination decision when finalizing the run.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.
                }
            } // Finish the current indexed update before advancing onlooker.

            int scoutIndex =
                FindAbandonedSource(
                    trials,
                    abandonmentLimit);

            if (scoutIndex >= 0)
            {
                state =
                    state with
                    {
                        Phase =
                            ArtificialBeeColonyPhase.Scout,
                        CycleBestFitness =
                            cycleBest
                    };

                continuousProblem.SearchSpace.Sample(
                    context.Random,
                    sources[scoutIndex]);

                objectiveValues[scoutIndex] =
                    context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                        sources[scoutIndex],
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                RequireFinite(
                    objectiveValues[scoutIndex]);

                trials[scoutIndex] = 0;
                scoutReinitializations++;

                cycleBest =
                    UpdateBest(
                        problem.Sense,
                        cycleBest,
                        objectiveValues[scoutIndex]);

                StoppingDecision stop =
                    context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                {
                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        stop, // Attach the current termination decision when finalizing the run.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.
                }
            }

            state =
                new ArtificialBeeColonyState(
                    Cycle: cycle,
                    Phase: ArtificialBeeColonyPhase.CompletedCycle,
                    FoodSourceCount: sourceCount,
                    AbandonmentLimit: abandonmentLimit,
                    ScoutReinitializations: scoutReinitializations,
                    CycleBestFitness: cycleBest);

            context.CompleteIteration(
                cycleBest,
                state);

            StoppingDecision cycleStop =
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            if (cycleStop.ShouldStop)
            {
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    cycleStop,
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            }
        } // Finish the current indexed update before advancing cycle.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumArtificialBeeColonyCycles",
                "The configured Artificial Bee Colony cycle limit was reached."),
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static int ResolveAbandonmentLimit(
        ArtificialBeeColonyParameters parameters,
        int sourceCount,
        int dimension)
    {
        if (parameters.AbandonmentLimit > 0)
        {
            return parameters.AbandonmentLimit;
        }

        long derived =
            (long)sourceCount *
            dimension;

        if (derived > int.MaxValue)
        {
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Derived ABC abandonment limit exceeds Int32 capacity.");
        }

        return checked((int)derived);
    }

    private static void BuildNeighborCandidate(
        double[][] sources,
        int sourceIndex,
        double[] candidate,
        IBoundedContinuousSearchSpace searchSpace,
        IRandomSource random)
    {
        int sourceCount =
            sources.Length;

        int dimension =
            searchSpace.Dimension;

        Array.Copy(
            sources[sourceIndex],
            candidate,
            dimension);

        int partner =
            random.NextInt32(
                sourceCount - 1);

        if (partner >= sourceIndex)
        {
            partner++;
        }

        int coordinate =
            random.NextInt32(
                dimension);

        double phi =
            (2.0 *
             random.NextDouble()) -
            1.0;

        candidate[coordinate] =
            sources[sourceIndex][coordinate] +
            (phi *
             (sources[sourceIndex][coordinate] -
              sources[partner][coordinate]));

        searchSpace.Clamp(
            candidate.AsSpan());
    }

    private static void GreedySelection(
        OptimizationSense sense,
        double[] source,
        ref double sourceObjective,
        ref int trialCount,
        double[] candidate,
        double candidateObjective)
    {
        if (sense.IsBetter(
            candidateObjective,
            sourceObjective))
        {
            Array.Copy(
                candidate,
                source,
                source.Length);

            sourceObjective =
                candidateObjective;

            trialCount = 0;
        }
        else
        { // Handle the complementary case after the preceding condition failed.
            if (trialCount < int.MaxValue)
            {
                trialCount++;
            }
        }
    }

    private static void BuildSelectionWeights(
        ReadOnlySpan<double> objectiveValues,
        OptimizationSense sense,
        Span<double> weights)
    {
        double maxFitness = 0.0;

        for (int i = 0;
             i < objectiveValues.Length;
             i++)
        { // Process the current item selected by the i index.
            double fitness =
                CanonicalFitness(
                    objectiveValues[i],
                    sense);

            weights[i] =
                fitness;

            maxFitness =
                Math.Max(
                    maxFitness,
                    fitness);
        } // Finish the current indexed update before advancing i.

        if (!double.IsFinite(maxFitness) ||
            maxFitness <= 0.0)
        {
            weights.Fill(1.0);
            return;
        }

        double scaledSum = 0.0;

        for (int i = 0;
             i < weights.Length;
             i++)
        { // Process the current item selected by the i index.
            weights[i] /=
                maxFitness;

            scaledSum +=
                weights[i];
        } // Finish the current indexed update before advancing i.

        if (!double.IsFinite(scaledSum) ||
            scaledSum <= 0.0)
        {
            weights.Fill(1.0);
        }
    }

    private static double CanonicalFitness(
        double objective,
        OptimizationSense sense)
    {
        double cost =
            sense == OptimizationSense.Minimize
                ? objective
                : -objective;

        if (cost >= 0.0)
        {
            return
                1.0 /
                (1.0 + cost);
        }

        return
            1.0 +
            Math.Abs(cost);
    }

    private static int SelectSource(
        ReadOnlySpan<double> weights,
        IRandomSource random)
    {
        double sum = 0.0;

        for (int i = 0;
             i < weights.Length;
             i++)
        { // Process the current item selected by the i index.
            sum +=
                weights[i];
        } // Finish the current indexed update before advancing i.

        if (!double.IsFinite(sum) ||
            sum <= 0.0)
        {
            return random.NextInt32(
                weights.Length);
        }

        double threshold =
            random.NextDouble() *
            sum;

        double cumulative = 0.0;

        for (int i = 0;
             i < weights.Length;
             i++)
        { // Process the current item selected by the i index.
            cumulative +=
                weights[i];

            if (threshold < cumulative)
            {
                return i;
            }
        } // Finish the current indexed update before advancing i.

        return weights.Length - 1;
    }

    private static int FindAbandonedSource(
        ReadOnlySpan<int> trials,
        int limit)
    {
        int bestIndex = -1;
        int bestTrials = limit - 1;

        for (int i = 0;
             i < trials.Length;
             i++)
        { // Process the current item selected by the i index.
            if (trials[i] > bestTrials)
            {
                bestTrials =
                    trials[i];

                bestIndex = i;
            }
        } // Finish the current indexed update before advancing i.

        return bestIndex;
    }

    private static double? UpdateBest(
        OptimizationSense sense,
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

    private static void RequireFinite(
        double objective)
    {
        if (!double.IsFinite(objective))
        {
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Artificial Bee Colony requires finite objective values.");
        }
    }
} // End the scope of the members that make up ArtificialBeeColonyOptimizer.
