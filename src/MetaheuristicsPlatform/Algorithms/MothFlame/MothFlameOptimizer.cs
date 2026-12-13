using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.MothFlame; // Keep the following types in the MetaheuristicsPlatform.Algorithms.MothFlame namespace.

/// <summary>Implements Moth-Flame Optimization for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free optimization with logarithmic moth-to-flame spirals and a linearly decreasing flame count</remarks>
public sealed class MothFlameOptimizer : // Keep the state and operations for MothFlameOptimizer together.
    IMetaheuristic<double[], MothFlameOptimizerParameters> // Provide the IMetaheuristic<double[], MothFlameOptimizerParameters> contract through this implementation.
{ // Keep the implementation and owned state for MothFlameOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.MothFlameOptimization, // Set the id for later work on this path.
            Name = "Moth-Flame Optimization", // Set the constructed object's name before using it.
            Acronym = "MFO", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence, // Classify the implementation as a swarm intelligence method.
            Mechanisms = MetaheuristicMechanism.Swarm, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [MothFlameOptimizerReferences.Mirjalili2015] // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public MothFlameOptimizerParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        MothFlameOptimizerParameters parameters, // Algorithm-specific configuration for this run.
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
                "MFO requires ISpanContinuousOptimizationProblem."); // Supply this fixed value at argument 1 of NotSupportedException.

        IBoundedContinuousSearchSpace searchSpace = // Keep the search space local to the operation that uses it below.
            continuousProblem.SearchSpace; // Read the current search space into the local search space.

        int dimension = searchSpace.Dimension; // Use the representation's dimension to keep candidate storage aligned with the bounds.
        int n = parameters.PopulationSize; // Keep the n local to the operation that uses it below.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
            throw new InvalidOperationException("MFO requires a positive dimension."); // Stop this path and report the exception instead of returning a partial result.

        double[][] moths = CreatePopulation(n, dimension); // Keep the moths local to the operation that uses it below.
        double[][] nextMoths = CreatePopulation(n, dimension); // Keep the next moths local to the operation that uses it below.
        double[][] flames = CreatePopulation(n, dimension); // Keep the flames local to the operation that uses it below.
        double[][] merged = CreatePopulation(2 * n, dimension); // Keep the merged local to the operation that uses it below.
        double[] objectives = new double[n]; // Allocate storage for the objective coordinates before filling its entries.
        double[] flameObjectives = new double[n]; // Keep the flame objectives local to the operation that uses it below.
        double[] mergedObjectives = new double[2 * n]; // Keep the merged objectives local to the operation that uses it below.

        var context = new OptimizationContext<double[]>( // Keep the context local to the operation that uses it below.
            Descriptor, // Supply Descriptor as input 1 to OptimizationContext<double[]>.
            problem, // Pass the problem definition to OptimizationContext<double[]>.
            solutionCloner, // Pass the solution snapshot policy to OptimizationContext<double[]>.
            stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<double[]>.
            options, // Pass the configured execution controls to OptimizationContext<double[]>.
            callback, // Pass the progress observer to OptimizationContext<double[]>.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        var state = new MothFlameOptimizerState( // Keep the state local to the operation that uses it below.
            0, // Supply this fixed value at argument 1 of MothFlameOptimizerState.
            MothFlameOptimizerPhase.Initialization, // Read the initialization value for MothFlameOptimizerState.
            n, // Carry the computed n into MothFlameOptimizerState.
            n, // Carry the computed n into MothFlameOptimizerState.
            -1.0, // Supply this fixed value at argument 5 of MothFlameOptimizerState.
            null); // Supply this fixed value at argument 6 of MothFlameOptimizerState.

        context.Start(state); // Publish the initial state before advancing the search.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            searchSpace.Sample(context.Random, moths[i]); // Perform the sample operation before continuing with this path.
            objectives[i] = context.Evaluate(moths[i], state); // Write the indexed entry from the objective coordinates into its indexed slot.
            RequireFinite(objectives[i]); // Validate the current objective before it can affect ranking or selection.

            StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        } // Finish the current indexed update before advancing i.

        InitializeFlames( // Prepare state through InitializeFlames before consuming it.
            moths, // Supply moths as input 1 to InitializeFlames.
            objectives, // Use the objective coordinates when building the requested state or component.
            flames, // Supply flames as input 3 to InitializeFlames.
            flameObjectives, // Supply flameObjectives as input 4 to InitializeFlames.
            problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
            dimension); // Use the number of decision coordinates when building the requested state or component.

        for (int iteration = 1; // Index this pass using the configured iteration limit as its boundary.
             iteration <= parameters.MaximumIterations; // Keep this pass within the range ending at parameters.MaximumIterations.
             iteration++) // Advance the current iteration index after accounting for the current item.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int flameCount = Math.Clamp( // Track the flame count separately from the candidate data.
                (int)Math.Round( // Project this proposed value into the permitted interval.
                    n - // Use this value as the starting value of the difference.
                    iteration * // Use the current iteration index in the multiplicative term.
                    ((n - 1.0) / parameters.MaximumIterations), // Use this value as a factor in the product.
                    MidpointRounding.AwayFromZero), // Use MidpointRounding's away from zero as an input to Round.
                1, // Supply the smallest value admitted by the projection.
                n); // Supply the largest value admitted by the projection.

            double a = // Keep the a local to the operation that uses it below.
                -1.0 - // Use this value as the starting value of the difference.
                (double)iteration / // Use this value as the numerator.
                parameters.MaximumIterations; // Use the configured iteration limit as the normalization divisor.

            state = new MothFlameOptimizerState( // Update the current algorithm state for the current search step.
                iteration - 1, // Pass the difference of these values to MothFlameOptimizerState.
                MothFlameOptimizerPhase.Search, // Read the search value for MothFlameOptimizerState.
                n, // Carry the computed n into MothFlameOptimizerState.
                flameCount, // Use the current flame count for MothFlameOptimizerState.
                a, // Supply a as input 5 to MothFlameOptimizerState.
                flameObjectives[0]); // Read the selected entry for input 6 to MothFlameOptimizerState.

            for (int i = 0; i < n; i++) // Process all n indexed items in order.
            { // Process the current item selected by the i index.
                int flameIndex = // Record the flame index for later lookup or update.
                    Math.Min(i, flameCount - 1); // Use the result of Min as the flame index for subsequent work.

                for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                { // Process the current item selected by the d index.
                    double distance = // Compute the computed distance once for the operations that follow.
                        Math.Abs( // Compute the computed distance using the operation and inputs below.
                            flames[flameIndex][d] - // Use this value as the starting value of the difference.
                            moths[i][d]); // Subtract this value from the first term.

                    double tau = // Keep the tau local to the operation that uses it below.
                        (a - 1.0) * // Use this value as a factor in the product.
                        context.Random.NextDouble() + // Draw the stochastic input from the current random source.
                        1.0; // Include this value in the accumulated sum.

                    nextMoths[i][d] = // Store this step's value in the selected entry of nextMoths[i].
                        distance * // Use the computed distance in the multiplicative term.
                        Math.Exp(parameters.SpiralConstant * tau) * // Use this value as a factor in the product.
                        Math.Cos(2.0 * Math.PI * tau) + // Use this value as a factor in the product.
                        flames[flameIndex][d]; // Include this value in the accumulated sum.
                } // Finish the current indexed update before advancing d.

                searchSpace.Clamp(nextMoths[i]); // Perform the clamp operation before continuing with this path.

                objectives[i] = // Write the indexed entry from the objective coordinates into its indexed slot.
                    context.Evaluate(nextMoths[i], state); // Use the result of Evaluate to refresh the selected buffer entry.

                RequireFinite(objectives[i]); // Validate the current objective before it can affect ranking or selection.

                StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Finish the current indexed update before advancing i.

            MergeAndSelectFlames( // Perform the merge and select flames operation before continuing with this path.
                nextMoths, // Supply nextMoths as input 1 to MergeAndSelectFlames.
                objectives, // Use the objective coordinates when determining the next selection.
                flames, // Supply flames as input 3 to MergeAndSelectFlames.
                flameObjectives, // Supply flameObjectives as input 4 to MergeAndSelectFlames.
                merged, // Supply merged as input 5 to MergeAndSelectFlames.
                mergedObjectives, // Supply mergedObjectives as input 6 to MergeAndSelectFlames.
                problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                dimension); // Use the number of decision coordinates when determining the next selection.

            (moths, nextMoths) = // Assign the returned values to their respective local slots.
                (nextMoths, moths); // Store the updated value for later work in this operation.

            state = new MothFlameOptimizerState( // Update the current algorithm state for the current search step.
                iteration, // Capture the current iteration index in the state snapshot.
                MothFlameOptimizerPhase.CompletedIteration, // Read the completed iteration value for MothFlameOptimizerState.
                n, // Carry the computed n into MothFlameOptimizerState.
                flameCount, // Use the current flame count for MothFlameOptimizerState.
                a, // Supply a as input 5 to MothFlameOptimizerState.
                flameObjectives[0]); // Read the selected entry for input 6 to MothFlameOptimizerState.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                state.BestFlameFitness, // Use state's best flame fitness as an input to CompleteIteration.
                state); // Publish the algorithm-specific state after completing this iteration.

            StoppingDecision iterationStop = // Keep the iteration stop local to the operation that uses it below.
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (iterationStop.ShouldStop) // Honor the stopping decision before starting another iteration.
                return context.Complete(iterationStop, state); // Finalize optimization through the shared context so its accounting is retained.
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumMothFlameIterations", // Supply the literal text used by Stop on this path.
                "The configured MFO iteration limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static double[][] CreatePopulation(int count, int dimension) // Construct the population consumed by the caller.
    { // Prepare the inputs and configuration assembled by CreatePopulation.
        double[][] population = new double[count][]; // Allocate storage for the parent population before filling its entries.
        for (int i = 0; i < count; i++) // Process the indexed range using i to select the current entry.
            population[i] = new double[dimension]; // Write the indexed entry from the parent population into its indexed slot.
        return population; // Return the parent population to the caller.
    } // Finish construction before returning the requested component or value.

    private static void InitializeFlames( // Perform initialize flames using the supplied inputs.
        double[][] moths, // Receive the moths through the double[][] contract.
        double[] objectives, // Use the objective coordinates supplied by the caller.
        double[][] flames, // Receive the flames through the double[][] contract.
        double[] flameObjectives, // Receive the flame objectives through the double[] contract.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        int dimension) // Use the coordinate count of the representation processed by this operation.
    { // Prepare the state consumed by the first search update.
        int[] order = RankBestFirst(objectives, sense); // Keep the order local to the operation that uses it below.

        for (int rank = 0; rank < order.Length; rank++) // Visit each element of order in index order.
        { // Process the current item selected by the rank index.
            int source = order[rank]; // Keep the source local to the operation that uses it below.
            Array.Copy(moths[source], flames[rank], dimension); // Perform the copy operation before continuing with this path.
            flameObjectives[rank] = objectives[source]; // Store this step's value in the selected entry of flameObjectives.
        } // Finish the current indexed update before advancing rank.
    } // End initialization after setting up the initial search state.

    private static void MergeAndSelectFlames( // Perform merge and select flames using the supplied inputs.
        double[][] moths, // Receive the moths through the double[][] contract.
        double[] objectives, // Use the objective coordinates supplied by the caller.
        double[][] flames, // Receive the flames through the double[][] contract.
        double[] flameObjectives, // Receive the flame objectives through the double[] contract.
        double[][] merged, // Receive the merged through the double[][] contract.
        double[] mergedObjectives, // Receive the merged objectives through the double[] contract.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        int dimension) // Use the coordinate count of the representation processed by this operation.
    { // Limit intermediate state for MergeAndSelectFlames to the current operation.
        int n = moths.Length; // Keep the n local to the operation that uses it below.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            Array.Copy(moths[i], merged[i], dimension); // Perform the copy operation before continuing with this path.
            mergedObjectives[i] = objectives[i]; // Store this step's value in the selected entry of mergedObjectives.
            Array.Copy(flames[i], merged[n + i], dimension); // Perform the copy operation before continuing with this path.
            mergedObjectives[n + i] = flameObjectives[i]; // Store this step's value in the selected entry of mergedObjectives.
        } // Finish the current indexed update before advancing i.

        int[] order = RankBestFirst(mergedObjectives, sense); // Keep the order local to the operation that uses it below.

        for (int rank = 0; rank < n; rank++) // Process the indexed range using rank to select the current entry.
        { // Process the current item selected by the rank index.
            int source = order[rank]; // Keep the source local to the operation that uses it below.
            Array.Copy(merged[source], flames[rank], dimension); // Perform the copy operation before continuing with this path.
            flameObjectives[rank] = mergedObjectives[source]; // Store this step's value in the selected entry of flameObjectives.
        } // Finish the current indexed update before advancing rank.
    } // Return control to the caller after MergeAndSelectFlames completes.

    private static int[] RankBestFirst( // Expose the result of rank best first through the int[] contract.
        ReadOnlySpan<double> values, // Use the coordinate values supplied by the caller.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of RankBestFirst.
        int[] order = Enumerable.Range(0, values.Length).ToArray(); // Keep the order local to the operation that uses it below.
        double[] snapshot = values.ToArray(); // Keep the snapshot local to the operation that uses it below.

        Array.Sort( // Order the supplied entries before the next selection or lookup.
            order, // Supply order as input 1 to Sort.
            (left, right) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                if (snapshot[left] == snapshot[right]) // Apply the case that requires these values to match.
                    return left.CompareTo(right); // Return the result produced by CompareTo directly to the caller.

                return sense.IsBetter(snapshot[left], snapshot[right]) // Choose the caller-visible result according to the condition below.
                    ? -1 // Use this value when the preceding condition holds.
                    : 1; // Use this alternative when the preceding condition fails.
            }); // Finish supplying the callback before returning from the enclosing call.

        return order; // Pass the resulting order back to the caller.
    } // End RankBestFirst after resolving its result or failure path.

    private static void RequireFinite(double value) // Guard this numerical path against NaN and infinite input.
    { // Limit intermediate state for RequireFinite to the current operation.
        if (!double.IsFinite(value)) // Guard against NaN or infinite values before subsequent numerical work.
            throw new InvalidOperationException("MFO requires finite objective values."); // Stop this path and report the exception instead of returning a partial result.
    } // Return control to the caller after RequireFinite completes.
} // End the scope of the members that make up MothFlameOptimizer.
