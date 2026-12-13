using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.CuckooSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.CuckooSearch namespace.

/// <summary>Implements Cuckoo Search via Levy Flights for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free optimization with Levy-flight exploration and nest abandonment</remarks>
public sealed class CuckooSearchOptimizer : // Keep the state and operations for CuckooSearchOptimizer together.
    IMetaheuristic<double[], CuckooSearchParameters> // Provide the IMetaheuristic<double[], CuckooSearchParameters> contract through this implementation.
{ // Keep the implementation and owned state for CuckooSearchOptimizer within this type.
    // Fixed numerical realization of the published Levy-flight operator.
    private const double MantegnaSigmaBeta15 = // Keep the mantegna sigma beta15 as state owned by this type.
        0.6965745025576968; // Provide the initial value for the mantegna sigma beta15.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.CuckooSearch, // Set the id for later work on this path.
            Name = "Cuckoo Search via Levy Flights", // Set the constructed object's name before using it.
            Acronym = "CS", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence, // Classify the implementation as a swarm intelligence method.
            Mechanisms = MetaheuristicMechanism.Swarm, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [CuckooSearchReferences.YangDeb2009] // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public CuckooSearchParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        CuckooSearchParameters parameters, // Algorithm-specific configuration for this run.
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
                "Cuckoo Search requires ISpanContinuousOptimizationProblem."); // Supply this fixed value at argument 1 of NotSupportedException.

        IBoundedContinuousSearchSpace searchSpace = // Keep the search space local to the operation that uses it below.
            continuousProblem.SearchSpace; // Read the current search space into the local search space.

        int dimension = // Resolve the number of coordinates before allocating or traversing candidate storage.
            searchSpace.Dimension; // Read the current dimension into the local dimension.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Cuckoo Search requires a positive dimension."); // Supply this fixed value at argument 1 of InvalidOperationException.

        int n = // Keep the n local to the operation that uses it below.
            parameters.NestCount; // Read the current nest count into the local n.

        double[][] nests = // Keep the nests local to the operation that uses it below.
            new double[n][]; // Reserve the ordered storage for nests before its entries are used.

        double[] objectives = // Allocate storage for the objective coordinates before filling its entries.
            new double[n]; // Allocate the array that will hold the objective coordinates.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
            nests[i] = new double[dimension]; // Store this step's value in the selected entry of nests.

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
            new CuckooSearchState( // Construct the value used for the current algorithm state before invoking its consumers.
                0, // Supply this fixed value at argument 1 of CuckooSearchState.
                CuckooSearchPhase.Initialization, // Read the initialization value for CuckooSearchState.
                n, // Carry the computed n into CuckooSearchState.
                0, // Supply this fixed value at argument 4 of CuckooSearchState.
                0, // Supply this fixed value at argument 5 of CuckooSearchState.
                null); // Supply this fixed value at argument 6 of CuckooSearchState.

        context.Start(state); // Publish the initial state before advancing the search.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            searchSpace.Sample( // Sample an initial candidate using the configured representation and bounds.
                context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                nests[i]); // Pass the selected entry from nests to Sample.

            objectives[i] = // Write the indexed entry from the objective coordinates into its indexed slot.
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    nests[i], // Pass the selected entry from nests to Evaluate.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            RequireFinite(objectives[i]); // Validate the current objective before it can affect ranking or selection.

            StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        } // Finish the current indexed update before advancing i.

        int levyFlights = 0; // Keep the levy flights local to the operation that uses it below.
        int abandonedNests = 0; // Keep the abandoned nests local to the operation that uses it below.

        double[] candidate = // Allocate storage for the candidate solution before filling its entries.
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        for (int iteration = 1; // Index this pass using the configured iteration limit as its boundary.
             iteration <= parameters.MaximumIterations; // Keep this pass within the range ending at parameters.MaximumIterations.
             iteration++) // Advance the current iteration index after accounting for the current item.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new CuckooSearchState( // Use this value for the state update.
                    iteration - 1, // Pass the difference of these values to CuckooSearchState.
                    CuckooSearchPhase.Search, // Read the search value for CuckooSearchState.
                    n, // Carry the computed n into CuckooSearchState.
                    levyFlights, // Carry the computed levy flights into CuckooSearchState.
                    abandonedNests, // Carry the computed abandoned nests into CuckooSearchState.
                    BestObjective(objectives, problem.Sense)); // Use the value computed by BestObjective as an input to CuckooSearchState.

            int cuckoo = // Keep the cuckoo local to the operation that uses it below.
                context.Random.NextInt32(n); // Draw an integer from the current random source.

            for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
            { // Process the current item selected by the d index.
                candidate[d] = // Write the indexed entry from the candidate solution into its indexed slot.
                    nests[cuckoo][d] + // Include this value in the accumulated sum.
                    parameters.LevyScale * // Use this value as a factor in the product.
                    LevyStep(context.Random); // Use this value as a factor in the product.
            } // Finish the current indexed update before advancing d.

            searchSpace.Clamp( // Project the proposed coordinates into the search space before using them.
                candidate.AsSpan()); // Project this proposed value into the permitted interval.

            double candidateObjective = // Compute the proposed candidate objective once for the operations that follow.
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    candidate, // Evaluate the proposed candidate through the run's accounting context.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            RequireFinite(candidateObjective); // Exclude nonfinite scores before they enter selection and accounting.

            levyFlights++; // Advance the levy flights after processing the current value.

            int target = // Compute the target candidate index once for the operations that follow.
                context.Random.NextInt32(n); // Compute the target candidate index using the operation and inputs below.

            if (problem.Sense.IsBetter( // Use the predicate's outcome to decide whether to enter the guarded work.
                    candidateObjective, // Pass the proposed candidate objective to IsBetter.
                    objectives[target])) // Interpret the indexed entry from the objective coordinates in the comparison without recomputing it.
            { // Enter the replacement path only for a better objective under the configured sense.
                Array.Copy( // Perform the copy operation before continuing with this path.
                    candidate, // Pass the candidate solution to Copy.
                    nests[target], // Pass the selected entry from nests to Copy.
                    dimension); // Pass the number of decision coordinates to Copy.

                objectives[target] = // Write the indexed entry from the objective coordinates into its indexed slot.
                    candidateObjective; // Store the updated value for later work in this operation.
            } // Keep the improvement update within the successful comparison branch.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                state with // Produce the next snapshot by overriding selected fields of the current state.
                { // Select the fields overridden in the next snapshot.
                    LevyFlights = levyFlights // Set the constructed object's levy flights before using it.
                }; // Complete the initialized value before exposing it to subsequent work.

            StoppingDecision cuckooStop = // Keep the cuckoo stop local to the operation that uses it below.
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (cuckooStop.ShouldStop) // Use the configured stopping decision before performing more search work.
                return context.Complete(cuckooStop, state); // Finalize optimization through the shared context so its accounting is retained.

            int abandonCount = // Track the abandon count separately from the candidate data.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    1, // Use this as the first value in the max comparison.
                    (int)Math.Ceiling( // Compare against this second value before choosing the max.
                        parameters.DiscoveryProbability * n)); // Use the scaled result as input 1 to Ceiling.

            int[] worstFirst = // Keep the worst first local to the operation that uses it below.
                RankWorstFirst( // Compute worst first from the inputs supplied in the following call.
                    objectives, // Pass the objective coordinates to RankWorstFirst.
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            for (int k = 0; k < abandonCount; k++) // Process the indexed range using k to select the current entry.
            { // Process the current item selected by the k index.
                int index = // Keep the index local to the operation that uses it below.
                    worstFirst[k]; // Provide the initial value for the index.

                searchSpace.Sample( // Sample an initial candidate using the configured representation and bounds.
                    context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                    nests[index]); // Pass the selected entry from nests to Sample.

                objectives[index] = // Write the indexed entry from the objective coordinates into its indexed slot.
                    context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                        nests[index], // Pass the selected entry from nests to Evaluate.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                RequireFinite(objectives[index]); // Enforce the constraint checked by RequireFinite before using the value below.

                abandonedNests++; // Advance the abandoned nests after processing the current value.

                state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                    state with // Produce the next snapshot by overriding selected fields of the current state.
                    { // Select the fields overridden in the next snapshot.
                        AbandonedNests = abandonedNests // Set the constructed object's abandoned nests before using it.
                    }; // Complete the initialized value before exposing it to subsequent work.

                StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                    context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Finish the current indexed update before advancing k.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new CuckooSearchState( // Use this value for the state update.
                    iteration, // Capture the current iteration index in the state snapshot.
                    CuckooSearchPhase.CompletedIteration, // Read the completed iteration value for CuckooSearchState.
                    n, // Carry the computed n into CuckooSearchState.
                    levyFlights, // Carry the computed levy flights into CuckooSearchState.
                    abandonedNests, // Carry the computed abandoned nests into CuckooSearchState.
                    BestObjective(objectives, problem.Sense)); // Use the value computed by BestObjective as an input to CuckooSearchState.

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
                "MaximumCuckooSearchIterations", // Supply the literal text used by Stop on this path.
                "The configured Cuckoo Search iteration limit was reached."), // Supply the literal text used by Stop on this path.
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

    private static int[] RankWorstFirst( // Expose the result of rank worst first through the int[] contract.
        ReadOnlySpan<double> values, // Use the coordinate values supplied by the caller.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of RankWorstFirst.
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
                    ? 1 // Use this value when the preceding condition holds.
                    : -1; // Use this alternative when the preceding condition fails.
            }); // Finish supplying the callback before returning from the enclosing call.

        return order; // Pass the resulting order back to the caller.
    } // End RankWorstFirst after resolving its result or failure path.

    private static double BestObjective( // Expose the result of best objective through the double contract.
        ReadOnlySpan<double> values, // Use the coordinate values supplied by the caller.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of BestObjective.
        double best = // Read the best solution retained so far from the relevant indexed position.
            values[0]; // Provide the initial value for the best.

        for (int i = 1; i < values.Length; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (sense.IsBetter(values[i], best)) // Use the predicate's outcome to decide whether to enter the guarded work.
                best = values[i]; // Load the best solution retained so far from the selected buffer position.
        } // Finish the current indexed update before advancing i.

        return best; // Return the best solution retained so far to the caller.
    } // End BestObjective after resolving its result or failure path.

    private static void RequireFinite(double value) // Guard this numerical path against NaN and infinite input.
    { // Limit intermediate state for RequireFinite to the current operation.
        if (!double.IsFinite(value)) // Guard against NaN or infinite values before subsequent numerical work.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Cuckoo Search requires finite objective values."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.
    } // Return control to the caller after RequireFinite completes.
} // End the scope of the members that make up CuckooSearchOptimizer.
