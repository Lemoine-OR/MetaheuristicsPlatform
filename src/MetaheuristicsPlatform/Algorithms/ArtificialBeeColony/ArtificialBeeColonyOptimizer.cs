using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.ArtificialBeeColony; // Keep the following types in the MetaheuristicsPlatform.Algorithms.ArtificialBeeColony namespace.

/// <summary>
/// Canonical continuous Artificial Bee Colony algorithm of Karaboga and Basturk.
/// </summary>
public sealed class ArtificialBeeColonyOptimizer : // Keep the state and operations for ArtificialBeeColonyOptimizer together.
    IMetaheuristic<double[], ArtificialBeeColonyParameters> // Provide the IMetaheuristic<double[], ArtificialBeeColonyParameters> contract through this implementation.
{ // Keep the implementation and owned state for ArtificialBeeColonyOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.ArtificialBeeColony, // Set the id for later work on this path.
            Name = "Artificial Bee Colony", // Set the constructed object's name before using it.
            Acronym = "ABC", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence, // Classify the implementation as a swarm intelligence method.
            Mechanisms = MetaheuristicMechanism.Swarm, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
            [ // Provide the following sequence in the order expected by its consumer.
                ArtificialBeeColonyReferences.KarabogaBasturk2007, // Include this entry in the order expected by the collection's consumer.
                ArtificialBeeColonyReferences.KarabogaBasturk2008 // Include this entry in the order expected by the collection's consumer.
            ] // Complete the sequence before passing its elements to the next operation.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public ArtificialBeeColonyParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
        new(); // Start with a freshly constructed value using its default configuration.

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
                "Artificial Bee Colony requires ISpanContinuousOptimizationProblem."); // Supply this fixed value at argument 1 of NotSupportedException.
        } // Continue into the operation only when the guard permits it.

        int dimension = // Resolve the number of coordinates before allocating or traversing candidate storage.
            continuousProblem.SearchSpace.Dimension; // Read the current dimension into the local dimension.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Artificial Bee Colony requires a positive search-space dimension."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        int sourceCount = // Track the source count separately from the candidate data.
            parameters.FoodSourceCount; // Read the current food source count into the local source count.

        int abandonmentLimit = // Keep the abandonment limit local to the operation that uses it below.
            ResolveAbandonmentLimit( // Compute abandonment limit from the inputs supplied in the following call.
                parameters, // Pass the method-specific settings to ResolveAbandonmentLimit.
                sourceCount, // Use the current source count for ResolveAbandonmentLimit.
                dimension); // Pass the number of decision coordinates to ResolveAbandonmentLimit.

        double[][] sources = // Keep the sources local to the operation that uses it below.
            new double[sourceCount][]; // Reserve the ordered storage for sources before its entries are used.

        double[] objectiveValues = // Allocate storage for the objective coordinates before filling its entries.
            new double[sourceCount]; // Allocate the array that will hold the objective coordinates.

        int[] trials = // Allocate storage for the trial population before filling its entries.
            new int[sourceCount]; // Allocate the array that will hold the trial population.

        double[] selectionWeights = // Keep the selection weights local to the operation that uses it below.
            new double[sourceCount]; // Reserve the ordered storage for selection weights before its entries are used.

        double[] candidate = // Allocate storage for the candidate solution before filling its entries.
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        for (int i = 0; i < sourceCount; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            sources[i] = // Store this step's value in the selected entry of sources.
                new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.
        } // Finish the current indexed update before advancing i.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<double[]>( // Create shared evaluation, stopping, and progress accounting for continuous vectors.
                Descriptor, // Supply Descriptor as input 1 to OptimizationContext<double[]>.
                problem, // Pass the problem definition to OptimizationContext<double[]>.
                solutionCloner, // Pass the solution snapshot policy to OptimizationContext<double[]>.
                stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<double[]>.
                options, // Pass the configured execution controls to OptimizationContext<double[]>.
                callback, // Pass the progress observer to OptimizationContext<double[]>.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        ArtificialBeeColonyState state = // Keep the state local to the operation that uses it below.
            new( // Construct the value that holds the current algorithm state.
                Cycle: 0, // Set the cycle input explicitly for the target-typed constructor.
                Phase: ArtificialBeeColonyPhase.Initialization, // Set the phase input explicitly for the target-typed constructor.
                FoodSourceCount: sourceCount, // Set the food source count input explicitly for the target-typed constructor.
                AbandonmentLimit: abandonmentLimit, // Set the abandonment limit input explicitly for the target-typed constructor.
                ScoutReinitializations: 0, // Set the scout reinitializations input explicitly for the target-typed constructor.
                CycleBestFitness: null); // Set the cycle best fitness input explicitly for the target-typed constructor.

        context.Start(state); // Publish the initial state before advancing the search.

        for (int i = 0; i < sourceCount; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            continuousProblem.SearchSpace.Sample( // Perform the sample operation before continuing with this path.
                context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                sources[i]); // Pass the selected entry from sources to Sample.

            objectiveValues[i] = // Write the indexed entry from the objective coordinates into its indexed slot.
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    sources[i], // Pass the selected entry from sources to Evaluate.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            RequireFinite( // Enforce the constraint checked by RequireFinite before using the value below.
                objectiveValues[i]); // Pass the selected entry from objectiveValues to RequireFinite.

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

        int scoutReinitializations = 0; // Keep the scout reinitializations local to the operation that uses it below.

        for (int cycle = 1; // Process the indexed range using cycle to select the current entry.
             cycle <= parameters.MaximumCycles; // Keep this pass within the range ending at parameters.MaximumCycles.
             cycle++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the cycle index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            double? cycleBest = null; // Keep the cycle best local to the operation that uses it below.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new ArtificialBeeColonyState( // Use this value for the state update.
                    Cycle: cycle - 1, // Set the cycle input explicitly for ArtificialBeeColonyState.
                    Phase: ArtificialBeeColonyPhase.EmployedBees, // Set the phase input explicitly for ArtificialBeeColonyState.
                    FoodSourceCount: sourceCount, // Set the food source count input explicitly for ArtificialBeeColonyState.
                    AbandonmentLimit: abandonmentLimit, // Set the abandonment limit input explicitly for ArtificialBeeColonyState.
                    ScoutReinitializations: scoutReinitializations, // Set the scout reinitializations input explicitly for ArtificialBeeColonyState.
                    CycleBestFitness: cycleBest); // Set the cycle best fitness input explicitly for ArtificialBeeColonyState.

            for (int source = 0; // Process the indexed range using source to select the current entry.
                 source < sourceCount; // Keep this pass within the range ending at sourceCount.
                 source++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the source index.
                BuildNeighborCandidate( // Perform the build neighbor candidate operation before continuing with this path.
                    sources, // Supply sources as input 1 to BuildNeighborCandidate.
                    source, // Supply source as input 2 to BuildNeighborCandidate.
                    candidate, // Pass the candidate solution to BuildNeighborCandidate.
                    continuousProblem.SearchSpace, // Use the dimension and bounds from the checked continuous problem contract.
                    context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

                double candidateObjective = // Compute the proposed candidate objective once for the operations that follow.
                    context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                        candidate, // Evaluate the proposed candidate through the run's accounting context.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                RequireFinite( // Enforce the constraint checked by RequireFinite before using the value below.
                    candidateObjective); // Pass the proposed candidate objective to RequireFinite.

                cycleBest = // Replace the cycle best with the value returned by UpdateBest.
                    UpdateBest( // Use the result of UpdateBest to refresh the cycle best.
                        problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                        cycleBest, // Carry the computed cycle best into UpdateBest.
                        candidateObjective); // Pass the proposed candidate objective to UpdateBest.

                GreedySelection( // Perform the greedy selection operation before continuing with this path.
                    problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                    sources[source], // Pass the selected entry from sources to GreedySelection.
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

            BuildSelectionWeights( // Perform the build selection weights operation before continuing with this path.
                objectiveValues, // Use the objective coordinates when determining the next selection.
                problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                selectionWeights); // Supply selectionWeights as input 3 to BuildSelectionWeights.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                state with // Produce the next snapshot by overriding selected fields of the current state.
                { // Select the fields overridden in the next snapshot.
                    Phase = // Set the constructed object's phase before using it.
                        ArtificialBeeColonyPhase.OnlookerBees, // Use this value for the phase update.
                    CycleBestFitness = // Set the constructed object's cycle best fitness before using it.
                        cycleBest // Use this value for the cycle best fitness update.
                }; // Complete the initialized value before exposing it to subsequent work.

            for (int onlooker = 0; // Process the indexed range using onlooker to select the current entry.
                 onlooker < sourceCount; // Keep this pass within the range ending at sourceCount.
                 onlooker++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the onlooker index.
                int source = // Keep the source local to the operation that uses it below.
                    SelectSource( // Compute source from the inputs supplied in the following call.
                        selectionWeights, // Carry the computed selection weights into SelectSource.
                        context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

                BuildNeighborCandidate( // Perform the build neighbor candidate operation before continuing with this path.
                    sources, // Supply sources as input 1 to BuildNeighborCandidate.
                    source, // Supply source as input 2 to BuildNeighborCandidate.
                    candidate, // Pass the candidate solution to BuildNeighborCandidate.
                    continuousProblem.SearchSpace, // Use the dimension and bounds from the checked continuous problem contract.
                    context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

                double candidateObjective = // Compute the proposed candidate objective once for the operations that follow.
                    context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                        candidate, // Evaluate the proposed candidate through the run's accounting context.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                RequireFinite( // Enforce the constraint checked by RequireFinite before using the value below.
                    candidateObjective); // Pass the proposed candidate objective to RequireFinite.

                cycleBest = // Replace the cycle best with the value returned by UpdateBest.
                    UpdateBest( // Use the result of UpdateBest to refresh the cycle best.
                        problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                        cycleBest, // Carry the computed cycle best into UpdateBest.
                        candidateObjective); // Pass the proposed candidate objective to UpdateBest.

                GreedySelection( // Perform the greedy selection operation before continuing with this path.
                    problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                    sources[source], // Pass the selected entry from sources to GreedySelection.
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
                FindAbandonedSource( // Compute scout index from the inputs supplied in the following call.
                    trials, // Pass the trial population to FindAbandonedSource.
                    abandonmentLimit); // Supply abandonmentLimit as input 2 to FindAbandonedSource.

            if (scoutIndex >= 0) // Enter this case when the value reaches the upper side of the comparison boundary.
            { // Keep the work that depends on this condition within the guarded path.
                state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                    state with // Produce the next snapshot by overriding selected fields of the current state.
                    { // Select the fields overridden in the next snapshot.
                        Phase = // Set the constructed object's phase before using it.
                            ArtificialBeeColonyPhase.Scout, // Use this value for the phase update.
                        CycleBestFitness = // Set the constructed object's cycle best fitness before using it.
                            cycleBest // Use this value for the cycle best fitness update.
                    }; // Complete the initialized value before exposing it to subsequent work.

                continuousProblem.SearchSpace.Sample( // Perform the sample operation before continuing with this path.
                    context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                    sources[scoutIndex]); // Pass the selected entry from sources to Sample.

                objectiveValues[scoutIndex] = // Write the indexed entry from the objective coordinates into its indexed slot.
                    context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                        sources[scoutIndex], // Pass the selected entry from sources to Evaluate.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                RequireFinite( // Enforce the constraint checked by RequireFinite before using the value below.
                    objectiveValues[scoutIndex]); // Pass the selected entry from objectiveValues to RequireFinite.

                trials[scoutIndex] = 0; // Write the indexed entry from the trial population into its indexed slot.
                scoutReinitializations++; // Advance the scout reinitializations after processing the current value.

                cycleBest = // Replace the cycle best with the value returned by UpdateBest.
                    UpdateBest( // Use the result of UpdateBest to refresh the cycle best.
                        problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                        cycleBest, // Carry the computed cycle best into UpdateBest.
                        objectiveValues[scoutIndex]); // Pass the selected entry from objectiveValues to UpdateBest.

                StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                    context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        stop, // Attach the current termination decision when finalizing the run.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.
                } // Keep the early return scoped to a positive stop decision.
            } // Rejoin the enclosing operation after handling this condition.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new ArtificialBeeColonyState( // Use this value for the state update.
                    Cycle: cycle, // Set the cycle input explicitly for ArtificialBeeColonyState.
                    Phase: ArtificialBeeColonyPhase.CompletedCycle, // Set the phase input explicitly for ArtificialBeeColonyState.
                    FoodSourceCount: sourceCount, // Set the food source count input explicitly for ArtificialBeeColonyState.
                    AbandonmentLimit: abandonmentLimit, // Set the abandonment limit input explicitly for ArtificialBeeColonyState.
                    ScoutReinitializations: scoutReinitializations, // Set the scout reinitializations input explicitly for ArtificialBeeColonyState.
                    CycleBestFitness: cycleBest); // Set the cycle best fitness input explicitly for ArtificialBeeColonyState.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                cycleBest, // Supply cycleBest as input 1 to CompleteIteration.
                state); // Publish the algorithm-specific state after completing this iteration.

            StoppingDecision cycleStop = // Keep the cycle stop local to the operation that uses it below.
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            if (cycleStop.ShouldStop) // Use the configured stopping decision before performing more search work.
            { // Honor the current stop decision before attempting more search work.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    cycleStop, // Supply cycleStop as input 1 to Complete.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the termination handling within the positive stop branch.
        } // Finish the current indexed update before advancing cycle.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumArtificialBeeColonyCycles", // Supply the literal text used by Stop on this path.
                "The configured Artificial Bee Colony cycle limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static int ResolveAbandonmentLimit( // Expose the result of resolve abandonment limit through the int contract.
        ArtificialBeeColonyParameters parameters, // Use the method-specific settings supplied by the caller.
        int sourceCount, // Use the caller's source count to scope this operation.
        int dimension) // Use the coordinate count of the representation processed by this operation.
    { // Resolve the requested value from the available inputs and state.
        if (parameters.AbandonmentLimit > 0) // Enter this case when the value reaches the upper side of the comparison boundary.
        { // Resolve this case immediately instead of running the rest of the operation.
            return parameters.AbandonmentLimit; // Expose the resulting abandonment limit to the caller.
        } // Continue into the remaining work only when this early-return condition does not hold.

        long derived = // Keep the derived local to the operation that uses it below.
            (long)sourceCount * // Use this value as a factor in the product.
            dimension; // Use the number of decision coordinates in the multiplicative term.

        if (derived > int.MaxValue) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Derived ABC abandonment limit exceeds Int32 capacity."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        return checked((int)derived); // Return the result of this expression to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    private static void BuildNeighborCandidate( // Perform build neighbor candidate using the supplied inputs.
        double[][] sources, // Receive the sources through the double[][] contract.
        int sourceIndex, // Use the caller's source index to scope this operation.
        double[] candidate, // Use the candidate solution supplied by the caller.
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Limit intermediate state for BuildNeighborCandidate to the current operation.
        int sourceCount = // Track the source count separately from the candidate data.
            sources.Length; // Read the current length into the local source count.

        int dimension = // Resolve the number of coordinates before allocating or traversing candidate storage.
            searchSpace.Dimension; // Read the current dimension into the local dimension.

        Array.Copy( // Perform the copy operation before continuing with this path.
            sources[sourceIndex], // Pass the selected entry from sources to Copy.
            candidate, // Pass the candidate solution to Copy.
            dimension); // Pass the number of decision coordinates to Copy.

        int partner = // Keep the partner local to the operation that uses it below.
            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                sourceCount - 1); // Set the exclusive upper endpoint of the integer draw.

        if (partner >= sourceIndex) // Enter this case when the value reaches the upper side of the comparison boundary.
        { // Keep the work that depends on this condition within the guarded path.
            partner++; // Advance the partner after processing the current value.
        } // Rejoin the enclosing operation after handling this condition.

        int coordinate = // Keep the coordinate local to the operation that uses it below.
            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                dimension); // Pass the number of decision coordinates to NextInt32.

        double phi = // Keep the phi local to the operation that uses it below.
            (2.0 * // Use this value as the starting value of the difference.
             random.NextDouble()) - // Draw the stochastic input from the current random source.
            1.0; // Subtract this value from the first term.

        candidate[coordinate] = // Write the indexed entry from the candidate solution into its indexed slot.
            sources[sourceIndex][coordinate] + // Include this value in the accumulated sum.
            (phi * // Include this value in the accumulated sum.
             (sources[sourceIndex][coordinate] - // Use this value as a factor in the product.
              sources[partner][coordinate])); // Subtract this value from the first term.

        searchSpace.Clamp( // Project the proposed coordinates into the search space before using them.
            candidate.AsSpan()); // Project this proposed value into the permitted interval.
    } // Return control to the caller after BuildNeighborCandidate completes.

    private static void GreedySelection( // Perform greedy selection using the supplied inputs.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double[] source, // Receive the source through the double[] contract.
        ref double sourceObjective, // Receive the source objective through the double contract.
        ref int trialCount, // Use the caller's trial count to scope this operation.
        double[] candidate, // Use the candidate solution supplied by the caller.
        double candidateObjective) // Use the proposed candidate objective supplied by the caller.
    { // Limit intermediate state for GreedySelection to the current operation.
        if (sense.IsBetter( // Use the optimization direction to decide whether the proposed value improves the reference.
            candidateObjective, // Pass the proposed candidate objective to IsBetter.
            sourceObjective)) // Supply sourceObjective as input 2 to IsBetter.
        { // Enter the replacement path only for a better objective under the configured sense.
            Array.Copy( // Perform the copy operation before continuing with this path.
                candidate, // Pass the candidate solution to Copy.
                source, // Supply source as input 2 to Copy.
                source.Length); // Use source's length as an input to Copy.

            sourceObjective = // Set the source objective for later work on this path.
                candidateObjective; // Use this value for the source objective update.

            trialCount = 0; // Set the trial count for later work on this path.
        } // Keep the improvement update within the successful comparison branch.
        else // Select the alternative path when the preceding guard does not hold.
        { // Handle the complementary case after the preceding condition failed.
            if (trialCount < int.MaxValue) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Apply the case selected by the size of the inputs or current state.
                trialCount++; // Advance the trial count before processing the next candidate.
            } // Finish processing the size-dependent case.
        } // Finish the alternative path before continuing.
    } // Return control to the caller after GreedySelection completes.

    private static void BuildSelectionWeights( // Perform build selection weights using the supplied inputs.
        ReadOnlySpan<double> objectiveValues, // Use the objective coordinates supplied by the caller.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        Span<double> weights) // Use the configured weight data supplied by the caller.
    { // Limit intermediate state for BuildSelectionWeights to the current operation.
        double maxFitness = 0.0; // Keep the max fitness local to the operation that uses it below.

        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < objectiveValues.Length; // Keep this pass within the range ending at objectiveValues.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            double fitness = // Compute the fitness data once for the operations that follow.
                CanonicalFitness( // Compute the fitness data using the operation and inputs below.
                    objectiveValues[i], // Supply the indexed entry from the objective coordinates to the evaluation operation.
                    sense); // Supply the objective direction to the evaluation operation.

            weights[i] = // Write the indexed entry from the configured weight data into its indexed slot.
                fitness; // Store the updated value for later work in this operation.

            maxFitness = // Refresh the max fitness before downstream comparisons or updates.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    maxFitness, // Use this as the first value in the max comparison.
                    fitness); // Pass the fitness data to Max.
        } // Finish the current indexed update before advancing i.

        if (!double.IsFinite(maxFitness) || // Take this branch when any of the stated alternatives holds.
            maxFitness <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Handle the relevant numerical validity case before proceeding.
            weights.Fill(1.0); // Initialize the selected region with a uniform value.
            return; // Exit this path before performing the remaining work of the operation.
        } // Finish handling numerical validity before rejoining the common path.

        double scaledSum = 0.0; // Keep the scaled sum local to the operation that uses it below.

        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < weights.Length; // Keep this pass within the range ending at weights.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            weights[i] /= // Normalize the indexed entry from the configured weight data by the supplied divisor.
                maxFitness; // Store the updated value for later work in this operation.

            scaledSum += // Accumulate this contribution in the scaled sum.
                weights[i]; // Read the selected indexed value into the scaled sum.
        } // Finish the current indexed update before advancing i.

        if (!double.IsFinite(scaledSum) || // Take this branch when any of the stated alternatives holds.
            scaledSum <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Handle the relevant numerical validity case before proceeding.
            weights.Fill(1.0); // Initialize the selected region with a uniform value.
        } // Finish handling numerical validity before rejoining the common path.
    } // Return control to the caller after BuildSelectionWeights completes.

    private static double CanonicalFitness( // Expose the result of canonical fitness through the double contract.
        double objective, // Use the objective value supplied by the caller.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of CanonicalFitness.
        double cost = // Keep the cost local to the operation that uses it below.
            sense == OptimizationSense.Minimize // Resolve cost using the condition that selects the appropriate value.
                ? objective // Use this value when the preceding condition holds.
                : -objective; // Use this alternative when the preceding condition fails.

        if (cost >= 0.0) // Enter this case when the value reaches the upper side of the comparison boundary.
        { // Resolve this case immediately instead of running the rest of the operation.
            return // Return the computed value without retaining local intermediate state.
                1.0 / // Use this value as the numerator.
                (1.0 + cost); // Use this denominator to scale the numerator.
        } // Continue into the remaining work only when this early-return condition does not hold.

        return // Return the computed value without retaining local intermediate state.
            1.0 + // Include this value in the accumulated sum.
            Math.Abs(cost); // Use the magnitude so the sign does not affect this quantity.
    } // End CanonicalFitness after resolving its result or failure path.

    private static int SelectSource( // Expose the result of select source through the int contract.
        ReadOnlySpan<double> weights, // Use the configured weight data supplied by the caller.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        double sum = 0.0; // Initialize the running sum before accumulating contributions.

        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < weights.Length; // Keep this pass within the range ending at weights.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            sum += // Accumulate this contribution in the running sum.
                weights[i]; // Read the selected indexed value into the sum.
        } // Finish the current indexed update before advancing i.

        if (!double.IsFinite(sum) || // Take this branch when any of the stated alternatives holds.
            sum <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Handle the relevant numerical validity case before proceeding.
            return random.NextInt32( // Return the result of the operation configured by the following arguments.
                weights.Length); // Set the exclusive upper endpoint of the integer draw.
        } // Finish handling numerical validity before rejoining the common path.

        double threshold = // Keep the threshold local to the operation that uses it below.
            random.NextDouble() * // Compute the decision threshold using the operation and inputs below.
            sum; // Use the running sum in the multiplicative term.

        double cumulative = 0.0; // Keep the cumulative local to the operation that uses it below.

        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < weights.Length; // Keep this pass within the range ending at weights.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            cumulative += // Accumulate this contribution in the cumulative.
                weights[i]; // Read the selected indexed value into the cumulative.

            if (threshold < cumulative) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Resolve this case immediately instead of running the rest of the operation.
                return i; // Return the i established by this path.
            } // Continue into the remaining work only when this early-return condition does not hold.
        } // Finish the current indexed update before advancing i.

        return weights.Length - 1; // Return the computed value without retaining local intermediate state.
    } // Return the selected item or outcome before the caller applies the next update.

    private static int FindAbandonedSource( // Expose the result of find abandoned source through the int contract.
        ReadOnlySpan<int> trials, // Use the trial population supplied by the caller.
        int limit) // Receive the limit through the int contract.
    { // Prepare the local state needed to produce the result of FindAbandonedSource.
        int bestIndex = -1; // Keep the best index available while comparing subsequent candidates.
        int bestTrials = limit - 1; // Keep the best trials available while comparing subsequent candidates.

        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < trials.Length; // Keep this pass within the range ending at trials.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            if (trials[i] > bestTrials) // Enter this case when the value reaches the upper side of the comparison boundary.
            { // Keep the work that depends on this condition within the guarded path.
                bestTrials = // Refresh the best trials from the selected indexed value.
                    trials[i]; // Read the selected indexed value into the best trials.

                bestIndex = i; // Set the best index for later work on this path.
            } // Rejoin the enclosing operation after handling this condition.
        } // Finish the current indexed update before advancing i.

        return bestIndex; // Pass the resulting best index back to the caller.
    } // End FindAbandonedSource after resolving its result or failure path.

    private static double? UpdateBest( // Apply the next best update within this operation.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double? current, // Use the incumbent solution supplied by the caller.
        double candidate) // Use the candidate solution supplied by the caller.
    { // Keep the intermediate state for UpdateBest local to this update.
        if (!current.HasValue || // Take this branch when any of the stated alternatives holds.
            sense.IsBetter( // Allow this alternative condition to satisfy the check.
                candidate, // Pass the candidate solution to IsBetter.
                current.Value)) // Use current's value as an input to IsBetter.
        { // Enter the replacement path only for a better objective under the configured sense.
            return candidate; // Return the candidate solution to the caller.
        } // Keep the improvement update within the successful comparison branch.

        return current; // Return the incumbent solution to the caller.
    } // Finish the update before the next search step observes the resulting state.

    private static void RequireFinite( // Perform require finite using the supplied inputs.
        double objective) // Use the objective value supplied by the caller.
    { // Limit intermediate state for RequireFinite to the current operation.
        if (!double.IsFinite(objective)) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Artificial Bee Colony requires finite objective values."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.
    } // Return control to the caller after RequireFinite completes.
} // End the scope of the members that make up ArtificialBeeColonyOptimizer.
