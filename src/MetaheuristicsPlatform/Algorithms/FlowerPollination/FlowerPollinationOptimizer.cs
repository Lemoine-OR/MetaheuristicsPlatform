using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.FlowerPollination; // Keep the following types in the MetaheuristicsPlatform.Algorithms.FlowerPollination namespace.

/// <summary>Implements Flower Pollination Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free optimization mixing global Levy pollination and local flower constancy</remarks>
public sealed class FlowerPollinationOptimizer : // Keep the state and operations for FlowerPollinationOptimizer together.
    IMetaheuristic<double[], FlowerPollinationParameters> // Provide the IMetaheuristic<double[], FlowerPollinationParameters> contract through this implementation.
{ // Keep the implementation and owned state for FlowerPollinationOptimizer within this type.
    // Fixed numerical realization of the published Levy-flight operator.
    private const double MantegnaSigmaBeta15 = // Keep the mantegna sigma beta15 as state owned by this type.
        0.6965745025576968; // Provide the initial value for the mantegna sigma beta15.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.FlowerPollinationAlgorithm, // Set the id for later work on this path.
            Name = "Flower Pollination Algorithm", // Set the constructed object's name before using it.
            Acronym = "FPA", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence, // Classify the implementation as a swarm intelligence method.
            Mechanisms = MetaheuristicMechanism.Swarm, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [FlowerPollinationReferences.Yang2012] // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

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
        IOptimizationProblem<double[]> problem, // Problem that supplies the objective and its optimization direction.
        FlowerPollinationParameters parameters, // Algorithm-specific configuration for this run.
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
                "FPA requires ISpanContinuousOptimizationProblem."); // Supply this fixed value at argument 1 of NotSupportedException.

        IBoundedContinuousSearchSpace searchSpace = // Keep the search space local to the operation that uses it below.
            continuousProblem.SearchSpace; // Read the current search space into the local search space.

        int dimension = // Resolve the number of coordinates before allocating or traversing candidate storage.
            searchSpace.Dimension; // Read the current dimension into the local dimension.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "FPA requires a positive dimension."); // Supply this fixed value at argument 1 of InvalidOperationException.

        int n = // Keep the n local to the operation that uses it below.
            parameters.PopulationSize; // Read the current population size into the local n.

        double[][] flowers = // Keep the flowers local to the operation that uses it below.
            new double[n][]; // Reserve the ordered storage for flowers before its entries are used.

        double[] objectives = // Allocate storage for the objective coordinates before filling its entries.
            new double[n]; // Allocate the array that will hold the objective coordinates.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
            flowers[i] = new double[dimension]; // Store this step's value in the selected entry of flowers.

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
            new FlowerPollinationState( // Construct the value used for the current algorithm state before invoking its consumers.
                0, // Supply this fixed value at argument 1 of FlowerPollinationState.
                FlowerPollinationPhase.Initialization, // Read the initialization value for FlowerPollinationState.
                n, // Carry the computed n into FlowerPollinationState.
                0, // Supply this fixed value at argument 4 of FlowerPollinationState.
                0, // Supply this fixed value at argument 5 of FlowerPollinationState.
                null); // Supply this fixed value at argument 6 of FlowerPollinationState.

        context.Start(state); // Publish the initial state before advancing the search.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            searchSpace.Sample( // Sample an initial candidate using the configured representation and bounds.
                context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                flowers[i]); // Pass the selected entry from flowers to Sample.

            objectives[i] = // Write the indexed entry from the objective coordinates into its indexed slot.
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    flowers[i], // Pass the selected entry from flowers to Evaluate.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            RequireFinite(objectives[i]); // Validate the current objective before it can affect ranking or selection.

            StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        } // Finish the current indexed update before advancing i.

        int globalCount = 0; // Track the global count separately from the candidate data.
        int localCount = 0; // Track the local count separately from the candidate data.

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
                (double[])flowers[bestIndex].Clone(); // Provide the initial value for the best.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new FlowerPollinationState( // Use this value for the state update.
                    iteration - 1, // Pass the difference of these values to FlowerPollinationState.
                    FlowerPollinationPhase.Search, // Read the search value for FlowerPollinationState.
                    n, // Carry the computed n into FlowerPollinationState.
                    globalCount, // Use the current global count for FlowerPollinationState.
                    localCount, // Use the current local count for FlowerPollinationState.
                    objectives[bestIndex]); // Capture the indexed entry from the objective coordinates in the state snapshot.

            for (int i = 0; i < n; i++) // Process all n indexed items in order.
            { // Process the current item selected by the i index.
                if (context.Random.NextDouble() < // Enter this case when the value reaches the lower side of the comparison boundary.
                    parameters.GlobalPollinationProbability) // Use this value on the right side of the range comparison.
                { // Keep the work that requires this condition separate from its alternative.
                    for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                    { // Process the current item selected by the d index.
                        double levy = // Keep the levy local to the operation that uses it below.
                            parameters.LevyScale * // Use this value as a factor in the product.
                            LevyStep(context.Random); // Use this value as a factor in the product.

                        candidate[d] = // Write the indexed entry from the candidate solution into its indexed slot.
                            flowers[i][d] + // Include this value in the accumulated sum.
                            levy * // Use the levy as a factor in the product.
                            ( // Use this value as a factor in the product.
                                best[d] - // Use the indexed entry from the best solution retained so far as the starting value of the difference.
                                flowers[i][d] // Subtract this value from the first term.
                            ); // Store the updated value for later work in this operation.
                    } // Finish the current indexed update before advancing d.

                    globalCount++; // Advance the global count before processing the next candidate.
                } // Finish the selected case before the common continuation.
                else // Select the alternative path when the preceding guard does not hold.
                { // Handle the complementary case after the preceding condition failed.
                    int first = // Keep the first local to the operation that uses it below.
                        context.Random.NextInt32(n); // Draw an integer from the current random source.

                    int second; // Reserve the local second for the value established below.

                    do // Run the search or sampling step once before checking whether it must repeat.
                    { // Attempt the work before checking whether another pass is needed.
                        second = // Replace the second with the value returned by NextInt32.
                            context.Random.NextInt32(n); // Draw an integer from the current random source.
                    } // Evaluate the continuation rule after completing this attempt.
                    while (second == first); // Use the condition to decide whether to repeat after the completed pass.

                    double epsilon = // Keep the epsilon local to the operation that uses it below.
                        context.Random.NextDouble(); // Draw the stochastic input from the current random source.

                    for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                    { // Process the current item selected by the d index.
                        candidate[d] = // Write the indexed entry from the candidate solution into its indexed slot.
                            flowers[i][d] + // Include this value in the accumulated sum.
                            epsilon * // Use the epsilon as a factor in the product.
                            ( // Use this value as a factor in the product.
                                flowers[first][d] - // Use this value as the starting value of the difference.
                                flowers[second][d] // Subtract this value from the first term.
                            ); // Store the updated value for later work in this operation.
                    } // Finish the current indexed update before advancing d.

                    localCount++; // Advance the local count before processing the next candidate.
                } // Finish the alternative path before continuing.

                searchSpace.Clamp( // Project the proposed coordinates into the search space before using them.
                    candidate.AsSpan()); // Project this proposed value into the permitted interval.

                double candidateObjective = // Compute the proposed candidate objective once for the operations that follow.
                    context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                        candidate, // Evaluate the proposed candidate through the run's accounting context.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                RequireFinite(candidateObjective); // Exclude nonfinite scores before they enter selection and accounting.

                if (problem.Sense.IsBetter( // Use the predicate's outcome to decide whether to enter the guarded work.
                        candidateObjective, // Pass the proposed candidate objective to IsBetter.
                        objectives[i])) // Interpret the indexed entry from the objective coordinates in the comparison without recomputing it.
                { // Enter the replacement path only for a better objective under the configured sense.
                    Array.Copy( // Perform the copy operation before continuing with this path.
                        candidate, // Pass the candidate solution to Copy.
                        flowers[i], // Pass the selected entry from flowers to Copy.
                        dimension); // Pass the number of decision coordinates to Copy.

                    objectives[i] = // Write the indexed entry from the objective coordinates into its indexed slot.
                        candidateObjective; // Store the updated value for later work in this operation.
                } // Keep the improvement update within the successful comparison branch.

                state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                    state with // Produce the next snapshot by overriding selected fields of the current state.
                    { // Select the fields overridden in the next snapshot.
                        GlobalPollinations = globalCount, // Set the constructed object's global pollinations before using it.
                        LocalPollinations = localCount // Set the constructed object's local pollinations before using it.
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
                new FlowerPollinationState( // Use this value for the state update.
                    iteration, // Capture the current iteration index in the state snapshot.
                    FlowerPollinationPhase.CompletedIteration, // Read the completed iteration value for FlowerPollinationState.
                    n, // Carry the computed n into FlowerPollinationState.
                    globalCount, // Use the current global count for FlowerPollinationState.
                    localCount, // Use the current local count for FlowerPollinationState.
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
                "MaximumFlowerPollinationIterations", // Supply the literal text used by Stop on this path.
                "The configured FPA iteration limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static double LevyStep( // Expose the result of levy step through the double contract.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the local state needed to produce the result of LevyStep.
        double u = // Keep the u local to the operation that uses it below.
            MantegnaSigmaBeta15 * // Use the mantegna sigma beta15 as a factor in the product.
            StandardNormal(random); // Use this value as a factor in the product.

        double v = // Keep the v local to the operation that uses it below.
            StandardNormal(random); // Use the result of StandardNormal as the v for subsequent work.

        double denominator = // Keep the denominator local to the operation that uses it below.
            Math.Pow( // Apply the specified exponent to the supplied base.
                Math.Abs(v), // Use the magnitude so the sign does not affect this quantity.
                2.0 / 3.0); // Use the normalized result as input 2 to Pow.

        if (denominator < 1e-15) // Enter this case when the value reaches the lower side of the comparison boundary.
            denominator = 1e-15; // Set the denominator for later work on this path.

        return u / denominator; // Return the computed value without retaining local intermediate state.
    } // End LevyStep after resolving its result or failure path.

    private static double StandardNormal( // Expose the result of standard normal through the double contract.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the local state needed to produce the result of StandardNormal.
        double u1 = // Keep the u1 local to the operation that uses it below.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                random.NextDouble(), // Use this as the first value in the max comparison.
                1e-15); // Compare against this second value before choosing the max.

        double u2 = // Keep the u2 local to the operation that uses it below.
            random.NextDouble(); // Draw the stochastic input from the current random source.

        return // Return the computed value without retaining local intermediate state.
            Math.Sqrt( // Take the square root of the expression assembled below.
                -2.0 * Math.Log(u1)) * // Use the scaled result as input 1 to Sqrt.
            Math.Cos( // Use this value as a factor in the product.
                2.0 * Math.PI * u2); // Use the scaled result as input 1 to Cos.
    } // End StandardNormal after resolving its result or failure path.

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
                "FPA requires finite objective values."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.
    } // Return control to the caller after RequireFinite completes.
} // End the scope of the members that make up FlowerPollinationOptimizer.
