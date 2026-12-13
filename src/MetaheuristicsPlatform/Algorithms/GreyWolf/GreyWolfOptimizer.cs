using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.GreyWolf; // Keep the following types in the MetaheuristicsPlatform.Algorithms.GreyWolf namespace.

/// <summary>Implements Grey Wolf Optimizer for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free optimization using alpha/beta/delta leadership and encircling dynamics</remarks>
public sealed class GreyWolfOptimizer : // Keep the state and operations for GreyWolfOptimizer together.
    IMetaheuristic<double[], GreyWolfOptimizerParameters> // Provide the IMetaheuristic<double[], GreyWolfOptimizerParameters> contract through this implementation.
{ // Keep the implementation and owned state for GreyWolfOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.GreyWolfOptimizer, // Set the id for later work on this path.
            Name = "Grey Wolf Optimizer", // Set the constructed object's name before using it.
            Acronym = "GWO", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence, // Classify the implementation as a swarm intelligence method.
            Mechanisms = MetaheuristicMechanism.Swarm, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [GreyWolfOptimizerReferences.MirjaliliMirjaliliLewis2014] // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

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
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.
        ArgumentNullException.ThrowIfNull(stoppingCriterion); // Require the policy that controls termination at search checkpoints.
        parameters.Validate(); // Reject inconsistent search settings before using them.

        if (problem is not ISpanContinuousOptimizationProblem continuousProblem) // Require the bounded continuous span contract before using its representation-specific path.
            throw new NotSupportedException( // Reject an operation outside the contract supported by this implementation.
                "GWO requires ISpanContinuousOptimizationProblem."); // Supply this fixed value at argument 1 of NotSupportedException.

        IBoundedContinuousSearchSpace searchSpace = // Keep the search space local to the operation that uses it below.
            continuousProblem.SearchSpace; // Read the current search space into the local search space.

        int dimension = // Resolve the number of coordinates before allocating or traversing candidate storage.
            searchSpace.Dimension; // Read the current dimension into the local dimension.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "GWO requires a positive dimension."); // Supply this fixed value at argument 1 of InvalidOperationException.

        int n = // Keep the n local to the operation that uses it below.
            parameters.PopulationSize; // Read the current population size into the local n.

        double[][] wolves = // Keep the wolves local to the operation that uses it below.
            new double[n][]; // Reserve the ordered storage for wolves before its entries are used.

        double[][] next = // Keep the next local to the operation that uses it below.
            new double[n][]; // Reserve the ordered storage for next before its entries are used.

        double[] objectives = // Allocate storage for the objective coordinates before filling its entries.
            new double[n]; // Allocate the array that will hold the objective coordinates.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            wolves[i] = // Store this step's value in the selected entry of wolves.
                new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

            next[i] = // Store this step's value in the selected entry of next.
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
            new GreyWolfOptimizerState( // Construct the value used for the current algorithm state before invoking its consumers.
                0, // Supply this fixed value at argument 1 of GreyWolfOptimizerState.
                GreyWolfOptimizerPhase.Initialization, // Read the initialization value for GreyWolfOptimizerState.
                n, // Carry the computed n into GreyWolfOptimizerState.
                2.0, // Supply this fixed value at argument 4 of GreyWolfOptimizerState.
                null, // Supply this fixed value at argument 5 of GreyWolfOptimizerState.
                null, // Supply this fixed value at argument 6 of GreyWolfOptimizerState.
                null); // Supply this fixed value at argument 7 of GreyWolfOptimizerState.

        context.Start(state); // Publish the initial state before advancing the search.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            searchSpace.Sample( // Sample an initial candidate using the configured representation and bounds.
                context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                wolves[i]); // Pass the selected entry from wolves to Sample.

            objectives[i] = // Write the indexed entry from the objective coordinates into its indexed slot.
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    wolves[i], // Pass the selected entry from wolves to Evaluate.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            RequireFinite(objectives[i]); // Validate the current objective before it can affect ranking or selection.

            StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        } // Finish the current indexed update before advancing i.

        for (int iteration = 1; // Index this pass using the configured iteration limit as its boundary.
             iteration <= parameters.MaximumIterations; // Keep this pass within the range ending at parameters.MaximumIterations.
             iteration++) // Advance the current iteration index after accounting for the current item.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int[] leaders = // Keep the leaders local to the operation that uses it below.
                BestThree( // Compute leaders from the inputs supplied in the following call.
                    objectives, // Pass the objective coordinates to BestThree.
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            double[] alpha = // Keep the alpha local to the operation that uses it below.
                wolves[leaders[0]]; // Provide the initial value for the alpha.

            double[] beta = // Keep the beta local to the operation that uses it below.
                wolves[leaders[1]]; // Provide the initial value for the beta.

            double[] delta = // Keep the delta local to the operation that uses it below.
                wolves[leaders[2]]; // Provide the initial value for the delta.

            double a = // Keep the a local to the operation that uses it below.
                parameters.MaximumIterations == 1 // Provide the initial value for the a.
                    ? 0.0 // Use this value when the preceding condition holds.
                    : 2.0 - // Use this alternative when the preceding condition fails.
                      ( // Subtract this value from the first term.
                          2.0 * // Use this value as a factor in the product.
                          (iteration - 1.0) / // Use this value as a factor in the product.
                          (parameters.MaximumIterations - 1.0) // Use this denominator to scale the numerator.
                      ); // Finish establishing the local a before using it below.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new GreyWolfOptimizerState( // Use this value for the state update.
                    iteration - 1, // Pass the difference of these values to GreyWolfOptimizerState.
                    GreyWolfOptimizerPhase.Search, // Read the search value for GreyWolfOptimizerState.
                    n, // Carry the computed n into GreyWolfOptimizerState.
                    a, // Supply a as input 4 to GreyWolfOptimizerState.
                    objectives[leaders[0]], // Capture the indexed entry from the objective coordinates in the state snapshot.
                    objectives[leaders[1]], // Capture the indexed entry from the objective coordinates in the state snapshot.
                    objectives[leaders[2]]); // Capture the indexed entry from the objective coordinates in the state snapshot.

            for (int i = 0; i < n; i++) // Process all n indexed items in order.
            { // Process the current item selected by the i index.
                for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                { // Process the current item selected by the d index.
                    double x1 = // Keep the x1 local to the operation that uses it below.
                        Encircle( // Use the result of Encircle as the x1 for subsequent work.
                            alpha[d], // Pass the selected entry from alpha to Encircle.
                            wolves[i][d], // Pass the selected entry from wolves[i] to Encircle.
                            a, // Supply a as input 3 to Encircle.
                            context.Random.NextDouble(), // Draw the stochastic input from the current random source.
                            context.Random.NextDouble()); // Draw the stochastic input from the current random source.

                    double x2 = // Keep the x2 local to the operation that uses it below.
                        Encircle( // Use the result of Encircle as the x2 for subsequent work.
                            beta[d], // Pass the selected entry from beta to Encircle.
                            wolves[i][d], // Pass the selected entry from wolves[i] to Encircle.
                            a, // Supply a as input 3 to Encircle.
                            context.Random.NextDouble(), // Draw the stochastic input from the current random source.
                            context.Random.NextDouble()); // Draw the stochastic input from the current random source.

                    double x3 = // Keep the x3 local to the operation that uses it below.
                        Encircle( // Use the result of Encircle as the x3 for subsequent work.
                            delta[d], // Pass the selected entry from delta to Encircle.
                            wolves[i][d], // Pass the selected entry from wolves[i] to Encircle.
                            a, // Supply a as input 3 to Encircle.
                            context.Random.NextDouble(), // Draw the stochastic input from the current random source.
                            context.Random.NextDouble()); // Draw the stochastic input from the current random source.

                    next[i][d] = // Store this step's value in the selected entry of next[i].
                        (x1 + x2 + x3) / // Use this value as the numerator.
                        3.0; // Use this denominator to scale the numerator.
                } // Finish the current indexed update before advancing d.

                searchSpace.Clamp( // Project the proposed coordinates into the search space before using them.
                    next[i].AsSpan()); // Project this proposed value into the permitted interval.

                double nextObjective = // Keep the next objective local to the operation that uses it below.
                    context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                        next[i], // Pass the selected entry from next to Evaluate.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                RequireFinite(nextObjective); // Enforce the constraint checked by RequireFinite before using the value below.

                objectives[i] = // Write the indexed entry from the objective coordinates into its indexed slot.
                    nextObjective; // Store the updated value for later work in this operation.

                StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                    context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Finish the current indexed update before advancing i.

            (wolves, next) = // Assign the returned values to their respective local slots.
                (next, wolves); // Store the updated value for later work in this operation.

            leaders = // Replace the leaders with the value returned by BestThree.
                BestThree( // Use the result of BestThree to refresh the leaders.
                    objectives, // Pass the objective coordinates to BestThree.
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new GreyWolfOptimizerState( // Use this value for the state update.
                    iteration, // Capture the current iteration index in the state snapshot.
                    GreyWolfOptimizerPhase.CompletedIteration, // Read the completed iteration value for GreyWolfOptimizerState.
                    n, // Carry the computed n into GreyWolfOptimizerState.
                    a, // Supply a as input 4 to GreyWolfOptimizerState.
                    objectives[leaders[0]], // Capture the indexed entry from the objective coordinates in the state snapshot.
                    objectives[leaders[1]], // Capture the indexed entry from the objective coordinates in the state snapshot.
                    objectives[leaders[2]]); // Capture the indexed entry from the objective coordinates in the state snapshot.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                state.AlphaFitness, // Use state's alpha fitness as an input to CompleteIteration.
                state); // Publish the algorithm-specific state after completing this iteration.

            StoppingDecision iterationStop = // Keep the iteration stop local to the operation that uses it below.
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (iterationStop.ShouldStop) // Honor the stopping decision before starting another iteration.
                return context.Complete(iterationStop, state); // Finalize optimization through the shared context so its accounting is retained.
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumGreyWolfIterations", // Supply the literal text used by Stop on this path.
                "The configured GWO iteration limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static double Encircle( // Expose the result of encircle through the double contract.
        double leader, // Receive the leader through the double contract.
        double current, // Use the incumbent solution supplied by the caller.
        double a, // Expose the result of encircle through the double contract.
        double r1, // Expose the result of encircle through the double contract.
        double r2) // Expose the result of encircle through the double contract.
    { // Prepare the local state needed to produce the result of Encircle.
        double coefficientA = // Keep the coefficient a local to the operation that uses it below.
            (2.0 * a * r1) - // Use this value as the starting value of the difference.
            a; // Subtract this value from the first term.

        double coefficientC = // Keep the coefficient c local to the operation that uses it below.
            2.0 * r2; // Provide the initial value for the coefficient c.

        double distance = // Compute the computed distance once for the operations that follow.
            Math.Abs( // Compute the computed distance using the operation and inputs below.
                (coefficientC * leader) - // Use this value as the starting value of the difference.
                current); // Use the incumbent solution as the reference being subtracted.

        return // Return the computed value without retaining local intermediate state.
            leader - // Use the leader as the starting value of the difference.
            (coefficientA * distance); // Subtract this value from the first term.
    } // End Encircle after resolving its result or failure path.

    private static int[] BestThree( // Expose the result of best three through the int[] contract.
        ReadOnlySpan<double> values, // Use the coordinate values supplied by the caller.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of BestThree.
        int[] order = // Keep the order local to the operation that uses it below.
            Enumerable.Range( // Compute order from the inputs supplied in the following call.
                0, // Use this fixed numeric input at argument 1 of Range.
                values.Length).ToArray(); // Use values's length as an input to Range.

        double[] snapshot = // Keep the snapshot local to the operation that uses it below.
            values.ToArray(); // Materialize the current sequence as an array for subsequent use.

        Array.Sort( // Order the supplied entries before the next selection or lookup.
            order, // Supply order as input 1 to Sort.
            (left, right) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                if (snapshot[left] == snapshot[right]) // Apply the case that requires these values to match.
                    return left.CompareTo(right); // Return the result produced by CompareTo directly to the caller.

                return sense.IsBetter( // Choose the caller-visible result according to the condition below.
                    snapshot[left], // Pass the selected entry from snapshot to IsBetter.
                    snapshot[right]) // Pass the selected entry from snapshot to IsBetter.
                    ? -1 // Use this value when the preceding condition holds.
                    : 1; // Use this alternative when the preceding condition fails.
            }); // Finish supplying the callback before returning from the enclosing call.

        return // Return the result of this expression to the caller.
        [ // Provide the following sequence in the order expected by its consumer.
            order[0], // Include this entry in the order expected by the collection's consumer.
            order[1], // Include this entry in the order expected by the collection's consumer.
            order[2] // Include this entry in the order expected by the collection's consumer.
        ]; // Complete the sequence of values supplied as this input.
    } // End BestThree after resolving its result or failure path.

    private static void RequireFinite(double value) // Guard this numerical path against NaN and infinite input.
    { // Limit intermediate state for RequireFinite to the current operation.
        if (!double.IsFinite(value)) // Guard against NaN or infinite values before subsequent numerical work.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "GWO requires finite objective values."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.
    } // Return control to the caller after RequireFinite completes.
} // End the scope of the members that make up GreyWolfOptimizer.
