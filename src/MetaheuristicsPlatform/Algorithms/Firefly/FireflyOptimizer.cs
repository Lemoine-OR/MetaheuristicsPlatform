using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.Firefly; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Firefly namespace.

/// <summary>
/// Canonical bounded-continuous Firefly Algorithm of Yang with distance-decaying
/// attractiveness and additive uniform randomization.
/// </summary>
public sealed class FireflyOptimizer : // Keep the state and operations for FireflyOptimizer together.
    IMetaheuristic<double[], FireflyParameters> // Provide the IMetaheuristic<double[], FireflyParameters> contract through this implementation.
{ // Keep the implementation and owned state for FireflyOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.Firefly, // Set the id for later work on this path.
            Name = "Firefly Algorithm", // Set the constructed object's name before using it.
            Acronym = "FA", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence, // Classify the implementation as a swarm intelligence method.
            Mechanisms = MetaheuristicMechanism.Swarm, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
            [ // Provide the following sequence in the order expected by its consumer.
                FireflyReferences.Yang2009, // Include this entry in the order expected by the collection's consumer.
                FireflyReferences.Yang2010 // Include this entry in the order expected by the collection's consumer.
            ] // Complete the sequence before passing its elements to the next operation.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public FireflyParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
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
            throw new NotSupportedException( // Reject an operation outside the contract supported by this implementation.
                "Firefly Algorithm requires ISpanContinuousOptimizationProblem."); // Supply this fixed value at argument 1 of NotSupportedException.
        } // Continue into the operation only when the guard permits it.

        IBoundedContinuousSearchSpace searchSpace = // Keep the search space local to the operation that uses it below.
            continuousProblem.SearchSpace; // Read the current search space into the local search space.

        int dimension = // Resolve the number of coordinates before allocating or traversing candidate storage.
            searchSpace.Dimension; // Read the current dimension into the local dimension.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Firefly Algorithm requires a positive search-space dimension."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        int populationSize = // Keep the population size local to the operation that uses it below.
            parameters.PopulationSize; // Read the current population size into the local population size.

        double[][] fireflies = // Keep the fireflies local to the operation that uses it below.
            new double[populationSize][]; // Reserve the ordered storage for fireflies before its entries are used.

        double[] objectiveValues = // Allocate storage for the objective coordinates before filling its entries.
            new double[populationSize]; // Allocate the array that will hold the objective coordinates.

        for (int i = 0; i < populationSize; i++) // Index this pass using the active population size as its boundary.
        { // Process the current item selected by the i index.
            fireflies[i] = // Store this step's value in the selected entry of fireflies.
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

        FireflyState state = // Keep the state local to the operation that uses it below.
            new( // Construct the value that holds the current algorithm state.
                Iteration: 0, // Supply the iteration value explicitly at this interface boundary.
                Phase: FireflyPhase.Initialization, // Set the phase input explicitly for the target-typed constructor.
                PopulationSize: populationSize, // Initialize the constructed value using the active population size.
                TotalMoves: 0, // Set the total moves input explicitly for the target-typed constructor.
                IterationMoves: 0, // Supply the iteration value explicitly at this interface boundary.
                BaseAttractiveness: parameters.BaseAttractiveness, // Use the configured base attractiveness for this operation.
                LightAbsorptionCoefficient: parameters.LightAbsorptionCoefficient, // Use the configured light absorption coefficient for this operation.
                RandomizationAmplitude: parameters.RandomizationAmplitude, // Use the configured randomization amplitude for this operation.
                IterationBestFitness: null); // Supply the iteration value explicitly at this interface boundary.

        context.Start(state); // Publish the initial state before advancing the search.

        double? initializationBest = // Keep the initialization best local to the operation that uses it below.
            null; // Provide the initial value for the initialization best.

        for (int i = 0; i < populationSize; i++) // Index this pass using the active population size as its boundary.
        { // Process the current item selected by the i index.
            searchSpace.Sample( // Sample an initial candidate using the configured representation and bounds.
                context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                fireflies[i]); // Pass the selected entry from fireflies to Sample.

            objectiveValues[i] = // Write the indexed entry from the objective coordinates into its indexed slot.
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    fireflies[i], // Pass the selected entry from fireflies to Evaluate.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            RequireFiniteObjective( // Check that the objective can participate in comparisons with finite values.
                objectiveValues[i]); // Pass the selected entry from objectiveValues to RequireFiniteObjective.

            initializationBest = // Replace the initialization best with the value returned by UpdateBest.
                UpdateBest( // Use the result of UpdateBest to refresh the initialization best.
                    problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                    initializationBest, // Carry the computed initialization best into UpdateBest.
                    objectiveValues[i]); // Pass the selected entry from objectiveValues to UpdateBest.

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

        int totalMoves = 0; // Keep the total moves local to the operation that uses it below.

        for (int iteration = 1; // Index this pass using the configured iteration limit as its boundary.
             iteration <= parameters.MaximumIterations; // Keep this pass within the range ending at parameters.MaximumIterations.
             iteration++) // Advance the current iteration index after accounting for the current item.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int iterationMoves = 0; // Keep the iteration moves local to the operation that uses it below.

            double? iterationBest = // Keep the iteration best local to the operation that uses it below.
                FindBestObjective( // Compute iteration best from the inputs supplied in the following call.
                    objectiveValues, // Pass the objective coordinates to FindBestObjective.
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new FireflyState( // Use this value for the state update.
                    Iteration: iteration - 1, // Supply the iteration value explicitly at this interface boundary.
                    Phase: FireflyPhase.AttractionMoves, // Set the phase input explicitly for FireflyState.
                    PopulationSize: populationSize, // Capture the active population size in the state snapshot.
                    TotalMoves: totalMoves, // Set the total moves input explicitly for FireflyState.
                    IterationMoves: iterationMoves, // Supply the iteration value explicitly at this interface boundary.
                    BaseAttractiveness: parameters.BaseAttractiveness, // Use the configured base attractiveness for this operation.
                    LightAbsorptionCoefficient: parameters.LightAbsorptionCoefficient, // Use the configured light absorption coefficient for this operation.
                    RandomizationAmplitude: parameters.RandomizationAmplitude, // Use the configured randomization amplitude for this operation.
                    IterationBestFitness: iterationBest); // Supply the iteration value explicitly at this interface boundary.

            for (int i = 0; i < populationSize; i++) // Index this pass using the active population size as its boundary.
            { // Process the current item selected by the i index.
                for (int j = 0; j < populationSize; j++) // Index this pass using the active population size as its boundary.
                { // Process the current item selected by the j index.
                    if (i == j || // Take this branch when any of the stated alternatives holds.
                        !problem.Sense.IsBetter( // Allow this alternative condition to satisfy the check.
                            objectiveValues[j], // Interpret the indexed entry from the objective coordinates in the comparison without recomputing it.
                            objectiveValues[i])) // Interpret the indexed entry from the objective coordinates in the comparison without recomputing it.
                    { // Enter the replacement path only for a better objective under the configured sense.
                        continue; // Leave this entry out of the remaining work for the current pass.
                    } // Keep the improvement update within the successful comparison branch.

                    MoveTowardBrighterFirefly( // Perform the move toward brighter firefly operation before continuing with this path.
                        fireflies[i], // Pass the selected entry from fireflies to MoveTowardBrighterFirefly.
                        fireflies[j], // Pass the selected entry from fireflies to MoveTowardBrighterFirefly.
                        parameters, // Pass the method-specific settings to MoveTowardBrighterFirefly.
                        searchSpace, // Pass the search-space representation and bounds to MoveTowardBrighterFirefly.
                        context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

                    double movedObjective = // Keep the moved objective local to the operation that uses it below.
                        context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                            fireflies[i], // Pass the selected entry from fireflies to Evaluate.
                            state); // Supply the algorithm's state snapshot for this lifecycle operation.

                    RequireFiniteObjective( // Check that the objective can participate in comparisons with finite values.
                        movedObjective); // Supply movedObjective as input 1 to RequireFiniteObjective.

                    objectiveValues[i] = // Write the indexed entry from the objective coordinates into its indexed slot.
                        movedObjective; // Store the updated value for later work in this operation.

                    totalMoves++; // Advance the total moves after processing the current value.
                    iterationMoves++; // Advance the iteration moves after processing the current value.

                    iterationBest = // Replace the iteration best with the value returned by UpdateBest.
                        UpdateBest( // Use the result of UpdateBest to refresh the iteration best.
                            problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                            iterationBest, // Carry the computed iteration best into UpdateBest.
                            movedObjective); // Carry the computed moved objective into UpdateBest.

                    state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                        state with // Produce the next snapshot by overriding selected fields of the current state.
                        { // Select the fields overridden in the next snapshot.
                            TotalMoves = totalMoves, // Set the constructed object's total moves before using it.
                            IterationMoves = iterationMoves, // Set the constructed object's iteration moves before using it.
                            IterationBestFitness = iterationBest // Set the constructed object's iteration best fitness before using it.
                        }; // Complete the initialized value before exposing it to subsequent work.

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
                new FireflyState( // Use this value for the state update.
                    Iteration: iteration, // Capture the current iteration index in the state snapshot.
                    Phase: FireflyPhase.CompletedIteration, // Set the phase input explicitly for FireflyState.
                    PopulationSize: populationSize, // Capture the active population size in the state snapshot.
                    TotalMoves: totalMoves, // Set the total moves input explicitly for FireflyState.
                    IterationMoves: iterationMoves, // Supply the iteration value explicitly at this interface boundary.
                    BaseAttractiveness: parameters.BaseAttractiveness, // Use the configured base attractiveness for this operation.
                    LightAbsorptionCoefficient: parameters.LightAbsorptionCoefficient, // Use the configured light absorption coefficient for this operation.
                    RandomizationAmplitude: parameters.RandomizationAmplitude, // Use the configured randomization amplitude for this operation.
                    IterationBestFitness: iterationBest); // Supply the iteration value explicitly at this interface boundary.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                iterationBest, // Supply iterationBest as input 1 to CompleteIteration.
                state); // Publish the algorithm-specific state after completing this iteration.

            StoppingDecision iterationStop = // Keep the iteration stop local to the operation that uses it below.
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            if (iterationStop.ShouldStop) // Honor the stopping decision before starting another iteration.
            { // Honor the current stop decision before attempting more search work.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    iterationStop, // Supply iterationStop as input 1 to Complete.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the termination handling within the positive stop branch.
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumFireflyIterations", // Supply the literal text used by Stop on this path.
                "The configured Firefly Algorithm iteration limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static void MoveTowardBrighterFirefly( // Perform move toward brighter firefly using the supplied inputs.
        double[] current, // Use the incumbent solution supplied by the caller.
        ReadOnlySpan<double> brighter, // Receive the brighter through the ReadOnlySpan<double> contract.
        FireflyParameters parameters, // Use the method-specific settings supplied by the caller.
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Limit intermediate state for MoveTowardBrighterFirefly to the current operation.
        double distanceSquared = // Keep the distance squared local to the operation that uses it below.
            SquaredDistance( // Compute distance squared from the inputs supplied in the following call.
                current, // Use the incumbent solution as an input to the comparison.
                brighter); // Supply brighter as input 2 to SquaredDistance.

        if (!double.IsFinite(distanceSquared)) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Firefly Algorithm requires finite pairwise squared distances."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.

        double exponent = // Keep the exponent local to the operation that uses it below.
            parameters.LightAbsorptionCoefficient == 0.0 // Resolve exponent using the condition that selects the appropriate value.
                ? 0.0 // Use this value when the preceding condition holds.
                : -parameters.LightAbsorptionCoefficient * distanceSquared; // Use this alternative when the preceding condition fails.

        double attractiveness = // Keep the attractiveness local to the operation that uses it below.
            parameters.BaseAttractiveness * // Use this value as a factor in the product.
            Math.Exp(exponent); // Use this value as a factor in the product.

        if (!double.IsFinite(attractiveness)) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Firefly Algorithm produced a non-finite attractiveness value."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.

        for (int coordinate = 0; // Walk the decision coordinates in representation order.
             coordinate < current.Length; // Keep this pass within the range ending at current.Length.
             coordinate++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the coordinate index.
            double delta = // Keep the delta local to the operation that uses it below.
                brighter[coordinate] - // Use this value as the starting value of the difference.
                current[coordinate]; // Use the indexed entry from the incumbent solution as the reference being subtracted.

            double randomization = // Keep the randomization local to the operation that uses it below.
                parameters.RandomizationAmplitude * // Use this value as a factor in the product.
                (random.NextDouble() - 0.5); // Use this value as a factor in the product.

            double updated = // Keep the updated local to the operation that uses it below.
                current[coordinate] + // Include the indexed entry from the incumbent solution as an additive contribution.
                (attractiveness * delta) + // Include this value in the accumulated sum.
                randomization; // Include the randomization in the accumulated sum.

            if (!double.IsFinite(updated)) // Reject the invalid input or state before the remaining operation can use it.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Firefly Algorithm produced a non-finite moved coordinate."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Keep the validation failure inside the guard condition.

            current[coordinate] = // Write the indexed entry from the incumbent solution into its indexed slot.
                updated; // Store the updated value for later work in this operation.
        } // Finish the current indexed update before advancing coordinate.

        searchSpace.Clamp( // Project the proposed coordinates into the search space before using them.
            current.AsSpan()); // Project this proposed value into the permitted interval.
    } // Return control to the caller after MoveTowardBrighterFirefly completes.

    private static double SquaredDistance( // Expose the result of squared distance through the double contract.
        ReadOnlySpan<double> left, // Receive the left through the ReadOnlySpan<double> contract.
        ReadOnlySpan<double> right) // Receive the right through the ReadOnlySpan<double> contract.
    { // Prepare the local state needed to produce the result of SquaredDistance.
        double sum = 0.0; // Initialize the running sum before accumulating contributions.

        for (int i = 0; i < left.Length; i++) // Visit each element of left in index order.
        { // Process the current item selected by the i index.
            double delta = // Keep the delta local to the operation that uses it below.
                left[i] - // Use this value as the starting value of the difference.
                right[i]; // Subtract this value from the first term.

            sum += // Accumulate this contribution in the running sum.
                delta * // Use the delta as a factor in the product.
                delta; // Use the delta as a factor in the product.
        } // Finish the current indexed update before advancing i.

        return sum; // Return the running sum to the caller.
    } // End SquaredDistance after resolving its result or failure path.

    private static double? FindBestObjective( // Expose the result of find best objective through the double? contract.
        ReadOnlySpan<double> objectiveValues, // Use the objective coordinates supplied by the caller.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of FindBestObjective.
        double? best = null; // Start without the best solution retained so far; populate it only when the operation finds a suitable value.

        for (int i = 0; i < objectiveValues.Length; i++) // Visit each element of objectiveValues in index order.
        { // Process the current item selected by the i index.
            best = // Update the best solution retained so far for the current search step.
                UpdateBest( // Use the result of UpdateBest to refresh the best.
                    sense, // Pass the objective direction to UpdateBest.
                    best, // Pass the best solution retained so far to UpdateBest.
                    objectiveValues[i]); // Pass the selected entry from objectiveValues to UpdateBest.
        } // Finish the current indexed update before advancing i.

        return best; // Return the best solution retained so far to the caller.
    } // End FindBestObjective after resolving its result or failure path.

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

    private static void RequireFiniteObjective( // Guard objective processing against NaN and infinite scores.
        double objective) // Use the objective value supplied by the caller.
    { // Limit intermediate state for RequireFiniteObjective to the current operation.
        if (!double.IsFinite(objective)) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Firefly Algorithm requires finite objective values."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.
    } // Return control to the caller after RequireFiniteObjective completes.
} // End the scope of the members that make up FireflyOptimizer.
