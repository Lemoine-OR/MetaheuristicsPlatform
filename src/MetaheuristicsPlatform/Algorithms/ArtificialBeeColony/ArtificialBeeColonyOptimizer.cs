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
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.ArtificialBeeColony,
            Name = "Artificial Bee Colony",
            Acronym = "ABC",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence, // Classify the implementation as a swarm intelligence method.
            Mechanisms = MetaheuristicMechanism.Swarm,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
            [ // Provide the following sequence in the order expected by its consumer.
                ArtificialBeeColonyReferences.KarabogaBasturk2007,
                ArtificialBeeColonyReferences.KarabogaBasturk2008
            ] // Complete the sequence before passing its elements to the next operation.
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

        if (problem is not ISpanContinuousOptimizationProblem continuousProblem) // Require the bounded continuous span contract before using its representation-specific path.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new NotSupportedException( // Reject an operation outside the contract supported by this implementation.
                "Artificial Bee Colony requires ISpanContinuousOptimizationProblem.");
        } // Continue into the operation only when the guard permits it.

        int dimension =
            continuousProblem.SearchSpace.Dimension;

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Artificial Bee Colony requires a positive search-space dimension.");
        } // Continue into the operation only when the guard permits it.

        int sourceCount = // Track the source count separately from the candidate data.
            parameters.FoodSourceCount;

        int abandonmentLimit =
            ResolveAbandonmentLimit(
                parameters, // Pass the method-specific settings to ResolveAbandonmentLimit.
                sourceCount,
                dimension); // Pass the number of decision coordinates to ResolveAbandonmentLimit.

        double[][] sources =
            new double[sourceCount][];

        double[] objectiveValues = // Allocate storage for the objective coordinates before filling its entries.
            new double[sourceCount]; // Allocate the array that will hold the objective coordinates.

        int[] trials = // Allocate storage for the trial population before filling its entries.
            new int[sourceCount]; // Allocate the array that will hold the trial population.

        double[] selectionWeights =
            new double[sourceCount];

        double[] candidate = // Allocate storage for the candidate solution before filling its entries.
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        for (int i = 0; i < sourceCount; i++)
        { // Process the current item selected by the i index.
            sources[i] =
                new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.
        } // Finish the current indexed update before advancing i.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<double[]>( // Create shared evaluation, stopping, and progress accounting for continuous vectors.
                Descriptor,
                problem, // Pass the problem definition to OptimizationContext<double[]>.
                solutionCloner, // Pass the solution snapshot policy to OptimizationContext<double[]>.
                stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<double[]>.
                options, // Pass the configured execution controls to OptimizationContext<double[]>.
                callback, // Pass the progress observer to OptimizationContext<double[]>.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        ArtificialBeeColonyState state =
            new( // Construct the value that holds the current algorithm state.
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
                context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                sources[i]);

            objectiveValues[i] = // Write the indexed entry from the objective coordinates into its indexed slot.
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    sources[i],
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            RequireFinite(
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

        int scoutReinitializations = 0;

        for (int cycle = 1;
             cycle <= parameters.MaximumCycles;
             cycle++)
        { // Process the current item selected by the cycle index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            double? cycleBest = null;

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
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
                    candidate, // Pass the candidate solution to BuildNeighborCandidate.
                    continuousProblem.SearchSpace, // Use the dimension and bounds from the checked continuous problem contract.
                    context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

                double candidateObjective = // Compute the proposed candidate objective once for the operations that follow.
                    context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                        candidate, // Evaluate the proposed candidate through the run's accounting context.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                RequireFinite(
                    candidateObjective); // Pass the proposed candidate objective to RequireFinite.

                cycleBest =
                    UpdateBest(
                        problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                        cycleBest,
                        candidateObjective); // Pass the proposed candidate objective to UpdateBest.

                GreedySelection(
                    problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                    sources[source],
                    ref objectiveValues[source], // Use the indexed entry from the objective coordinates when determining the next selection.
                    ref trials[source], // Use the indexed entry from the trial population when determining the next selection.
                    candidate, // Use the candidate solution when determining the next selection.
                    candidateObjective); // Use the proposed candidate objective when determining the next selection.

                StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                    context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        stop, // Attach the current termination decision when finalizing the run.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.
                } // Keep the early return scoped to a positive stop decision.
            } // Finish the current indexed update before advancing source.

            BuildSelectionWeights(
                objectiveValues, // Use the objective coordinates when determining the next selection.
                problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                selectionWeights);

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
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
                        context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

                BuildNeighborCandidate(
                    sources,
                    source,
                    candidate, // Pass the candidate solution to BuildNeighborCandidate.
                    continuousProblem.SearchSpace, // Use the dimension and bounds from the checked continuous problem contract.
                    context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

                double candidateObjective = // Compute the proposed candidate objective once for the operations that follow.
                    context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                        candidate, // Evaluate the proposed candidate through the run's accounting context.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                RequireFinite(
                    candidateObjective); // Pass the proposed candidate objective to RequireFinite.

                cycleBest =
                    UpdateBest(
                        problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                        cycleBest,
                        candidateObjective); // Pass the proposed candidate objective to UpdateBest.

                GreedySelection(
                    problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                    sources[source],
                    ref objectiveValues[source], // Use the indexed entry from the objective coordinates when determining the next selection.
                    ref trials[source], // Use the indexed entry from the trial population when determining the next selection.
                    candidate, // Use the candidate solution when determining the next selection.
                    candidateObjective); // Use the proposed candidate objective when determining the next selection.

                StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                    context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        stop, // Attach the current termination decision when finalizing the run.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.
                } // Keep the early return scoped to a positive stop decision.
            } // Finish the current indexed update before advancing onlooker.

            int scoutIndex = // Record the scout index for later lookup or update.
                FindAbandonedSource(
                    trials, // Pass the trial population to FindAbandonedSource.
                    abandonmentLimit);

            if (scoutIndex >= 0)
            {
                state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                    state with
                    {
                        Phase =
                            ArtificialBeeColonyPhase.Scout,
                        CycleBestFitness =
                            cycleBest
                    };

                continuousProblem.SearchSpace.Sample(
                    context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                    sources[scoutIndex]);

                objectiveValues[scoutIndex] = // Write the indexed entry from the objective coordinates into its indexed slot.
                    context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                        sources[scoutIndex],
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                RequireFinite(
                    objectiveValues[scoutIndex]);

                trials[scoutIndex] = 0; // Write the indexed entry from the trial population into its indexed slot.
                scoutReinitializations++;

                cycleBest =
                    UpdateBest(
                        problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                        cycleBest,
                        objectiveValues[scoutIndex]);

                StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                    context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        stop, // Attach the current termination decision when finalizing the run.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.
                } // Keep the early return scoped to a positive stop decision.
            }

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new ArtificialBeeColonyState(
                    Cycle: cycle,
                    Phase: ArtificialBeeColonyPhase.CompletedCycle,
                    FoodSourceCount: sourceCount,
                    AbandonmentLimit: abandonmentLimit,
                    ScoutReinitializations: scoutReinitializations,
                    CycleBestFitness: cycleBest);

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                cycleBest,
                state); // Publish the algorithm-specific state after completing this iteration.

            StoppingDecision cycleStop =
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            if (cycleStop.ShouldStop)
            { // Honor the current stop decision before attempting more search work.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    cycleStop,
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the termination handling within the positive stop branch.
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
        int dimension) // Use the coordinate count of the representation processed by this operation.
    { // Resolve the requested value from the available inputs and state.
        if (parameters.AbandonmentLimit > 0)
        {
            return parameters.AbandonmentLimit;
        }

        long derived =
            (long)sourceCount *
            dimension; // Use the number of decision coordinates in the multiplicative term.

        if (derived > int.MaxValue)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Derived ABC abandonment limit exceeds Int32 capacity.");
        } // Continue into the operation only when the guard permits it.

        return checked((int)derived);
    } // End the lookup after resolving the requested value or its failure path.

    private static void BuildNeighborCandidate(
        double[][] sources,
        int sourceIndex,
        double[] candidate,
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Limit intermediate state for BuildNeighborCandidate to the current operation.
        int sourceCount = // Track the source count separately from the candidate data.
            sources.Length;

        int dimension =
            searchSpace.Dimension;

        Array.Copy(
            sources[sourceIndex],
            candidate, // Pass the candidate solution to Copy.
            dimension); // Pass the number of decision coordinates to Copy.

        int partner =
            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                sourceCount - 1);

        if (partner >= sourceIndex)
        {
            partner++;
        }

        int coordinate =
            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                dimension); // Pass the number of decision coordinates to NextInt32.

        double phi =
            (2.0 *
             random.NextDouble()) -
            1.0;

        candidate[coordinate] = // Write the indexed entry from the candidate solution into its indexed slot.
            sources[sourceIndex][coordinate] +
            (phi *
             (sources[sourceIndex][coordinate] -
              sources[partner][coordinate]));

        searchSpace.Clamp(
            candidate.AsSpan());
    } // Return control to the caller after BuildNeighborCandidate completes.

    private static void GreedySelection(
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double[] source,
        ref double sourceObjective,
        ref int trialCount,
        double[] candidate,
        double candidateObjective)
    { // Limit intermediate state for GreedySelection to the current operation.
        if (sense.IsBetter( // Use the optimization direction to decide whether the proposed value improves the reference.
            candidateObjective, // Pass the proposed candidate objective to IsBetter.
            sourceObjective))
        { // Enter the replacement path only for a better objective under the configured sense.
            Array.Copy(
                candidate, // Pass the candidate solution to Copy.
                source,
                source.Length);

            sourceObjective =
                candidateObjective;

            trialCount = 0;
        } // Keep the improvement update within the successful comparison branch.
        else
        { // Handle the complementary case after the preceding condition failed.
            if (trialCount < int.MaxValue)
            { // Apply the case selected by the size of the inputs or current state.
                trialCount++; // Advance the trial count before processing the next candidate.
            } // Finish processing the size-dependent case.
        } // Finish the alternative path before continuing.
    } // Return control to the caller after GreedySelection completes.

    private static void BuildSelectionWeights(
        ReadOnlySpan<double> objectiveValues,
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        Span<double> weights)
    { // Limit intermediate state for BuildSelectionWeights to the current operation.
        double maxFitness = 0.0;

        for (int i = 0;
             i < objectiveValues.Length;
             i++)
        { // Process the current item selected by the i index.
            double fitness = // Compute the fitness data once for the operations that follow.
                CanonicalFitness( // Compute the fitness data using the operation and inputs below.
                    objectiveValues[i], // Supply the indexed entry from the objective coordinates to the evaluation operation.
                    sense); // Supply the objective direction to the evaluation operation.

            weights[i] = // Write the indexed entry from the configured weight data into its indexed slot.
                fitness;

            maxFitness =
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    maxFitness,
                    fitness); // Pass the fitness data to Max.
        } // Finish the current indexed update before advancing i.

        if (!double.IsFinite(maxFitness) ||
            maxFitness <= 0.0)
        { // Handle the relevant numerical validity case before proceeding.
            weights.Fill(1.0);
            return;
        } // Finish handling numerical validity before rejoining the common path.

        double scaledSum = 0.0;

        for (int i = 0;
             i < weights.Length;
             i++)
        { // Process the current item selected by the i index.
            weights[i] /= // Normalize the indexed entry from the configured weight data by the supplied divisor.
                maxFitness;

            scaledSum +=
                weights[i];
        } // Finish the current indexed update before advancing i.

        if (!double.IsFinite(scaledSum) ||
            scaledSum <= 0.0)
        { // Handle the relevant numerical validity case before proceeding.
            weights.Fill(1.0);
        } // Finish handling numerical validity before rejoining the common path.
    } // Return control to the caller after BuildSelectionWeights completes.

    private static double CanonicalFitness(
        double objective,
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of CanonicalFitness.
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
    } // End CanonicalFitness after resolving its result or failure path.

    private static int SelectSource(
        ReadOnlySpan<double> weights,
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        double sum = 0.0; // Initialize the running sum before accumulating contributions.

        for (int i = 0;
             i < weights.Length;
             i++)
        { // Process the current item selected by the i index.
            sum += // Accumulate this contribution in the running sum.
                weights[i];
        } // Finish the current indexed update before advancing i.

        if (!double.IsFinite(sum) ||
            sum <= 0.0)
        { // Handle the relevant numerical validity case before proceeding.
            return random.NextInt32(
                weights.Length);
        } // Finish handling numerical validity before rejoining the common path.

        double threshold =
            random.NextDouble() * // Compute the decision threshold using the operation and inputs below.
            sum; // Use the running sum in the multiplicative term.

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
    } // Return the selected item or outcome before the caller applies the next update.

    private static int FindAbandonedSource(
        ReadOnlySpan<int> trials,
        int limit)
    { // Prepare the local state needed to produce the result of FindAbandonedSource.
        int bestIndex = -1; // Keep the best index available while comparing subsequent candidates.
        int bestTrials = limit - 1; // Keep the best trials available while comparing subsequent candidates.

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
    } // End FindAbandonedSource after resolving its result or failure path.

    private static double? UpdateBest(
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double? current,
        double candidate)
    { // Keep the intermediate state for UpdateBest local to this update.
        if (!current.HasValue ||
            sense.IsBetter(
                candidate, // Pass the candidate solution to IsBetter.
                current.Value))
        { // Enter the replacement path only for a better objective under the configured sense.
            return candidate; // Return the candidate solution to the caller.
        } // Keep the improvement update within the successful comparison branch.

        return current; // Return the incumbent solution to the caller.
    } // Finish the update before the next search step observes the resulting state.

    private static void RequireFinite(
        double objective)
    { // Limit intermediate state for RequireFinite to the current operation.
        if (!double.IsFinite(objective))
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Artificial Bee Colony requires finite objective values.");
        } // Keep the validation failure inside the guard condition.
    } // Return control to the caller after RequireFinite completes.
} // End the scope of the members that make up ArtificialBeeColonyOptimizer.
