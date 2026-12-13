using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.BatAlgorithm; // Keep the following types in the MetaheuristicsPlatform.Algorithms.BatAlgorithm namespace.

/// <summary>Implements Bat Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free optimization with frequency-tuned motion, pulse-rate local search and loudness acceptance</remarks>
public sealed class BatAlgorithmOptimizer : // Keep the state and operations for BatAlgorithmOptimizer together.
    IMetaheuristic<double[], BatAlgorithmParameters> // Provide the IMetaheuristic<double[], BatAlgorithmParameters> contract through this implementation.
{ // Keep the implementation and owned state for BatAlgorithmOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.BatAlgorithm, // Set the id for later work on this path.
            Name = "Bat Algorithm", // Set the constructed object's name before using it.
            Acronym = "BA", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence, // Classify the implementation as a swarm intelligence method.
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.Swarm | // Compute the next mechanisms from the following expression.
                MetaheuristicMechanism.Adaptive, // Include this flag alongside the other capabilities described by the mask.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [BatAlgorithmReferences.Yang2010] // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public BatAlgorithmParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        BatAlgorithmParameters parameters, // Algorithm-specific configuration for this run.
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
            throw new NotSupportedException( // Reject an operation outside the contract supported by this implementation.
                "Bat Algorithm requires ISpanContinuousOptimizationProblem."); // Supply this fixed value at argument 1 of NotSupportedException.

        IBoundedContinuousSearchSpace searchSpace = // Keep the search space local to the operation that uses it below.
            continuousProblem.SearchSpace; // Read the current search space into the local search space.

        int dimension = // Resolve the number of coordinates before allocating or traversing candidate storage.
            searchSpace.Dimension; // Read the current dimension into the local dimension.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Bat Algorithm requires a positive dimension."); // Supply this fixed value at argument 1 of InvalidOperationException.

        int n = // Keep the n local to the operation that uses it below.
            parameters.PopulationSize; // Read the current population size into the local n.

        double[][] positions = // Allocate storage for the particle coordinates before filling its entries.
            new double[n][]; // Allocate the array that will hold the particle coordinates.

        double[][] velocities = // Allocate storage for the particle velocity data before filling its entries.
            new double[n][]; // Allocate the array that will hold the particle velocity data.

        double[] objectives = // Allocate storage for the objective coordinates before filling its entries.
            new double[n]; // Allocate the array that will hold the objective coordinates.

        double[] loudness = // Keep the loudness local to the operation that uses it below.
            Enumerable.Repeat( // Compute loudness from the inputs supplied in the following call.
                parameters.InitialLoudness, // Use the configured initial loudness for this operation.
                n).ToArray(); // Supply n as input 2 to Repeat.

        double[] pulseRates = // Keep the pulse rates local to the operation that uses it below.
            Enumerable.Repeat( // Compute pulse rates from the inputs supplied in the following call.
                parameters.InitialPulseRate, // Use the configured initial pulse rate for this operation.
                n).ToArray(); // Supply n as input 2 to Repeat.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            positions[i] = // Write the indexed entry from the particle coordinates into its indexed slot.
                new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

            velocities[i] = // Write the indexed entry from the particle velocity data into its indexed slot.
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

        var state = // Keep the state local to the operation that uses it below.
            new BatAlgorithmState( // Construct the value used for the current algorithm state before invoking its consumers.
                0, // Supply this fixed value at argument 1 of BatAlgorithmState.
                BatAlgorithmPhase.Initialization, // Read the initialization value for BatAlgorithmState.
                n, // Carry the computed n into BatAlgorithmState.
                0, // Supply this fixed value at argument 4 of BatAlgorithmState.
                parameters.InitialLoudness, // Use the configured initial loudness for this operation.
                null); // Supply this fixed value at argument 6 of BatAlgorithmState.

        context.Start(state); // Publish the initial state before advancing the search.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            searchSpace.Sample( // Sample an initial candidate using the configured representation and bounds.
                context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                positions[i]); // Use the indexed entry from the particle coordinates when determining the next selection.

            objectives[i] = // Write the indexed entry from the objective coordinates into its indexed slot.
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    positions[i], // Supply the indexed entry from the particle coordinates to the evaluation operation.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            RequireFinite(objectives[i]); // Validate the current objective before it can affect ranking or selection.

            StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        } // Finish the current indexed update before advancing i.

        int acceptedMoves = 0; // Initialize the accepted-move count before accumulating contributions.

        double[] candidate = // Allocate storage for the candidate solution before filling its entries.
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        for (int iteration = 1; // Index this pass using the configured iteration limit as its boundary.
             iteration <= parameters.MaximumIterations; // Keep this pass within the range ending at parameters.MaximumIterations.
             iteration++) // Advance the current iteration index after accounting for the current item.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int bestIndex = // Keep the best index available while comparing subsequent candidates.
                BestIndex( // Compute best index from the inputs supplied in the following call.
                    objectives, // Pass the objective coordinates to BestIndex.
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            double[] best = // Keep the best available while comparing subsequent candidates.
                (double[])positions[bestIndex].Clone(); // Provide the initial value for the best.

            double bestObjective = // Read the best objective recorded so far from the relevant indexed position.
                objectives[bestIndex]; // Provide the initial value for the best objective.

            double meanLoudness = // Keep the mean loudness local to the operation that uses it below.
                loudness.Average(); // Use the result of Average as the mean loudness for subsequent work.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new BatAlgorithmState( // Use this value for the state update.
                    iteration - 1, // Pass the difference of these values to BatAlgorithmState.
                    BatAlgorithmPhase.Search, // Read the search value for BatAlgorithmState.
                    n, // Carry the computed n into BatAlgorithmState.
                    acceptedMoves, // Capture the accepted-move count in the state snapshot.
                    meanLoudness, // Carry the computed mean loudness into BatAlgorithmState.
                    objectives[bestIndex]); // Capture the indexed entry from the objective coordinates in the state snapshot.

            for (int i = 0; i < n; i++) // Process all n indexed items in order.
            { // Process the current item selected by the i index.
                double frequency = // Keep the frequency local to the operation that uses it below.
                    parameters.MinimumFrequency + // Include this value in the accumulated sum.
                    ( // Use this value as a factor in the product.
                        parameters.MaximumFrequency - // Use this value as the starting value of the difference.
                        parameters.MinimumFrequency // Subtract this value from the first term.
                    ) * // Include this contribution in the product.
                    context.Random.NextDouble(); // Draw the stochastic input from the current random source.

                for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                { // Process the current item selected by the d index.
                    velocities[i][d] += // Accumulate this contribution in the indexed entry from the indexed entry from the particle velocity data.
                        ( // Use this value as a factor in the product.
                            positions[i][d] - // Use the indexed entry from the indexed entry from the particle coordinates as the starting value of the difference.
                            best[d] // Use the indexed entry from the best solution retained so far as the reference being subtracted.
                        ) * // Include this contribution in the product.
                        frequency; // Use the frequency as a factor in the product.

                    candidate[d] = // Write the indexed entry from the candidate solution into its indexed slot.
                        positions[i][d] + // Include the indexed entry from the indexed entry from the particle coordinates as an additive contribution.
                        velocities[i][d]; // Include the indexed entry from the indexed entry from the particle velocity data as an additive contribution.
                } // Finish the current indexed update before advancing d.

                if (context.Random.NextDouble() > // Enter this case when the value reaches the upper side of the comparison boundary.
                    pulseRates[i]) // Use this value on the right side of the range comparison.
                { // Keep the work that depends on this condition within the guarded path.
                    double epsilon = // Keep the epsilon local to the operation that uses it below.
                        ( // Use this value as the starting value of the difference.
                            2.0 * // Use this value as a factor in the product.
                            context.Random.NextDouble() // Draw the stochastic input from the current random source.
                        ) - // Use this value to compute the difference.
                        1.0; // Subtract this value from the first term.

                    for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                    { // Process the current item selected by the d index.
                        candidate[d] = // Write the indexed entry from the candidate solution into its indexed slot.
                            best[d] + // Include the indexed entry from the best solution retained so far as an additive contribution.
                            epsilon * // Use the epsilon as a factor in the product.
                            meanLoudness; // Use the mean loudness as a factor in the product.
                    } // Finish the current indexed update before advancing d.
                } // Rejoin the enclosing operation after handling this condition.

                searchSpace.Clamp( // Project the proposed coordinates into the search space before using them.
                    candidate.AsSpan()); // Project this proposed value into the permitted interval.

                double candidateObjective = // Compute the proposed candidate objective once for the operations that follow.
                    context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                        candidate, // Evaluate the proposed candidate through the run's accounting context.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                RequireFinite(candidateObjective); // Exclude nonfinite scores before they enter selection and accounting.

                bool improvesGlobalBest = // Keep the improves global best local to the operation that uses it below.
                    problem.Sense.IsBetter( // Compute improves global best from the inputs supplied in the following call.
                        candidateObjective, // Pass the proposed candidate objective to IsBetter.
                        bestObjective); // Pass the best objective recorded so far to IsBetter.

                if (context.Random.NextDouble() < // Require all the stated predicates before taking this branch.
                        loudness[i] && // Use this value on the right side of the range comparison.
                    improvesGlobalBest) // Require this additional condition before taking the guarded path.
                { // Keep the work that depends on this condition within the guarded path.
                    Array.Copy( // Perform the copy operation before continuing with this path.
                        candidate, // Pass the candidate solution to Copy.
                        positions[i], // Pass the selected entry from positions to Copy.
                        dimension); // Pass the number of decision coordinates to Copy.

                    objectives[i] = // Write the indexed entry from the objective coordinates into its indexed slot.
                        candidateObjective; // Store the updated value for later work in this operation.

                    bestObjective = // Update the best objective recorded so far for the current search step.
                        candidateObjective; // Use this value for the best objective update.

                    loudness[i] *= // Scale the selected entry of loudness in place.
                        parameters.LoudnessDecay; // Store the updated value for later work in this operation.

                    pulseRates[i] = // Store this step's value in the selected entry of pulseRates.
                        parameters.InitialPulseRate * // Use this value as a factor in the product.
                        ( // Use this value as a factor in the product.
                            1.0 - // Use this value as the starting value of the difference.
                            Math.Exp( // Subtract this value from the first term.
                                -parameters.PulseGrowth * // Use this value as a factor in the product.
                                iteration) // Use the current iteration index in the multiplicative term.
                        ); // Store the updated value for later work in this operation.

                    acceptedMoves++; // Advance the accepted-move count after accounting for the current item.
                } // Rejoin the enclosing operation after handling this condition.

                state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                    state with // Produce the next snapshot by overriding selected fields of the current state.
                    { // Select the fields overridden in the next snapshot.
                        AcceptedMoves = acceptedMoves, // Set the constructed object's accepted moves before using it.
                        MeanLoudness = loudness.Average() // Set the constructed object's mean loudness before using it.
                    }; // Complete the initialized value before exposing it to subsequent work.

                StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                    context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Finish the current indexed update before advancing i.

            bestIndex = // Refresh the best index before downstream comparisons or updates.
                BestIndex( // Use the result of BestIndex to refresh the best index.
                    objectives, // Pass the objective coordinates to BestIndex.
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new BatAlgorithmState( // Use this value for the state update.
                    iteration, // Capture the current iteration index in the state snapshot.
                    BatAlgorithmPhase.CompletedIteration, // Read the completed iteration value for BatAlgorithmState.
                    n, // Carry the computed n into BatAlgorithmState.
                    acceptedMoves, // Capture the accepted-move count in the state snapshot.
                    loudness.Average(), // Use the value computed by Average as an input to BatAlgorithmState.
                    objectives[bestIndex]); // Capture the indexed entry from the objective coordinates in the state snapshot.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                state.IterationBestFitness, // Use state's iteration best fitness as an input to CompleteIteration.
                state); // Publish the algorithm-specific state after completing this iteration.

            StoppingDecision iterationStop = // Keep the iteration stop local to the operation that uses it below.
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (iterationStop.ShouldStop) // Honor the stopping decision before starting another iteration.
                return context.Complete(iterationStop, state); // Finalize optimization through the shared context so its accounting is retained.
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumBatAlgorithmIterations", // Supply the literal text used by Stop on this path.
                "The configured Bat Algorithm iteration limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static int BestIndex( // Locate the candidate with the best score under the requested objective direction.
        ReadOnlySpan<double> values, // Use the coordinate values supplied by the caller.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of BestIndex.
        int best = 0; // Initialize the best solution retained so far before accumulating contributions.

        for (int i = 1; i < values.Length; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (sense.IsBetter( // Use the optimization direction to decide whether the proposed value improves the reference.
                    values[i], // Interpret the indexed entry from the coordinate values in the comparison without recomputing it.
                    values[best])) // Interpret the indexed entry from the coordinate values in the comparison without recomputing it.
            { // Enter the replacement path only for a better objective under the configured sense.
                best = i; // Update the best solution retained so far for the current search step.
            } // Keep the improvement update within the successful comparison branch.
        } // Finish the current indexed update before advancing i.

        return best; // Return the best solution retained so far to the caller.
    } // End BestIndex after resolving its result or failure path.

    private static void RequireFinite(double value) // Guard this numerical path against NaN and infinite input.
    { // Limit intermediate state for RequireFinite to the current operation.
        if (!double.IsFinite(value)) // Guard against NaN or infinite values before subsequent numerical work.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Bat Algorithm requires finite objective values."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.
    } // Return control to the caller after RequireFinite completes.
} // End the scope of the members that make up BatAlgorithmOptimizer.
