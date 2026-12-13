using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.WhaleOptimization; // Keep the following types in the MetaheuristicsPlatform.Algorithms.WhaleOptimization namespace.

/// <summary>Implements Whale Optimization Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free optimization with encircling, random-prey exploration and logarithmic bubble-net spirals</remarks>
public sealed class WhaleOptimizationAlgorithmOptimizer : // Keep the state and operations for WhaleOptimizationAlgorithmOptimizer together.
    IMetaheuristic<double[], WhaleOptimizationAlgorithmParameters> // Provide the IMetaheuristic<double[], WhaleOptimizationAlgorithmParameters> contract through this implementation.
{ // Keep the implementation and owned state for WhaleOptimizationAlgorithmOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.WhaleOptimizationAlgorithm, // Set the id for later work on this path.
            Name = "Whale Optimization Algorithm", // Set the constructed object's name before using it.
            Acronym = "WOA", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence, // Classify the implementation as a swarm intelligence method.
            Mechanisms = MetaheuristicMechanism.Swarm, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [WhaleOptimizationAlgorithmReferences.MirjaliliLewis2016] // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public WhaleOptimizationAlgorithmParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        WhaleOptimizationAlgorithmParameters parameters, // Algorithm-specific configuration for this run.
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
            throw new NotSupportedException("WOA requires ISpanContinuousOptimizationProblem."); // Stop this path and report the exception instead of returning a partial result.

        IBoundedContinuousSearchSpace searchSpace = continuousProblem.SearchSpace; // Use the checked continuous problem's search space for coordinate operations.
        int dimension = searchSpace.Dimension; // Use the representation's dimension to keep candidate storage aligned with the bounds.
        int n = parameters.PopulationSize; // Keep the n local to the operation that uses it below.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
            throw new InvalidOperationException("WOA requires a positive dimension."); // Stop this path and report the exception instead of returning a partial result.

        double[][] whales = CreatePopulation(n, dimension); // Keep the whales local to the operation that uses it below.
        double[][] next = CreatePopulation(n, dimension); // Keep the next local to the operation that uses it below.
        double[] objectives = new double[n]; // Allocate storage for the objective coordinates before filling its entries.

        var context = new OptimizationContext<double[]>( // Keep the context local to the operation that uses it below.
            Descriptor, // Supply Descriptor as input 1 to OptimizationContext<double[]>.
            problem, // Pass the problem definition to OptimizationContext<double[]>.
            solutionCloner, // Pass the solution snapshot policy to OptimizationContext<double[]>.
            stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<double[]>.
            options, // Pass the configured execution controls to OptimizationContext<double[]>.
            callback, // Pass the progress observer to OptimizationContext<double[]>.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        var state = new WhaleOptimizationAlgorithmState( // Keep the state local to the operation that uses it below.
            0, // Supply this fixed value at argument 1 of WhaleOptimizationAlgorithmState.
            WhaleOptimizationAlgorithmPhase.Initialization, // Read the initialization value for WhaleOptimizationAlgorithmState.
            n, // Carry the computed n into WhaleOptimizationAlgorithmState.
            2.0, // Supply this fixed value at argument 4 of WhaleOptimizationAlgorithmState.
            null); // Supply this fixed value at argument 5 of WhaleOptimizationAlgorithmState.

        context.Start(state); // Publish the initial state before advancing the search.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            searchSpace.Sample(context.Random, whales[i]); // Perform the sample operation before continuing with this path.
            objectives[i] = context.Evaluate(whales[i], state); // Write the indexed entry from the objective coordinates into its indexed slot.
            RequireFinite(objectives[i]); // Validate the current objective before it can affect ranking or selection.

            StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        } // Finish the current indexed update before advancing i.

        for (int iteration = 1; // Index this pass using the configured iteration limit as its boundary.
             iteration <= parameters.MaximumIterations; // Keep this pass within the range ending at parameters.MaximumIterations.
             iteration++) // Advance the current iteration index after accounting for the current item.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int bestIndex = BestIndex(objectives, problem.Sense); // Keep the best index available while comparing subsequent candidates.
            double[] leader = (double[])whales[bestIndex].Clone(); // Keep the leader local to the operation that uses it below.

            double sourceTime = iteration - 1.0; // Keep the source time local to the operation that uses it below.
            double a = // Keep the a local to the operation that uses it below.
                2.0 - // Use this value as the starting value of the difference.
                sourceTime * // Use the source time as a factor in the product.
                (2.0 / parameters.MaximumIterations); // Use this value as a factor in the product.

            double a2 = // Keep the a2 local to the operation that uses it below.
                -1.0 - // Use this value as the starting value of the difference.
                sourceTime / // Use the source time as the numerator.
                parameters.MaximumIterations; // Use the configured iteration limit as the normalization divisor.

            state = new WhaleOptimizationAlgorithmState( // Update the current algorithm state for the current search step.
                iteration - 1, // Pass the difference of these values to WhaleOptimizationAlgorithmState.
                WhaleOptimizationAlgorithmPhase.Search, // Read the search value for WhaleOptimizationAlgorithmState.
                n, // Carry the computed n into WhaleOptimizationAlgorithmState.
                a, // Supply a as input 4 to WhaleOptimizationAlgorithmState.
                objectives[bestIndex]); // Capture the indexed entry from the objective coordinates in the state snapshot.

            for (int i = 0; i < n; i++) // Process all n indexed items in order.
            { // Process the current item selected by the i index.
                double r1 = context.Random.NextDouble(); // Keep the r1 local to the operation that uses it below.
                double r2 = context.Random.NextDouble(); // Keep the r2 local to the operation that uses it below.
                double coefficientA = 2.0 * a * r1 - a; // Keep the coefficient a local to the operation that uses it below.
                double coefficientC = 2.0 * r2; // Keep the coefficient c local to the operation that uses it below.
                double l = // Keep the l local to the operation that uses it below.
                    (a2 - 1.0) * // Use this value as a factor in the product.
                    context.Random.NextDouble() + // Draw the stochastic input from the current random source.
                    1.0; // Include this value in the accumulated sum.
                double p = context.Random.NextDouble(); // Keep the p local to the operation that uses it below.

                for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                { // Process the current item selected by the d index.
                    if (p < 0.5) // Enter this case when the value reaches the lower side of the comparison boundary.
                    { // Keep the work that requires this condition separate from its alternative.
                        if (Math.Abs(coefficientA) >= 1.0) // Enter this case when the value reaches the upper side of the comparison boundary.
                        { // Keep the work that requires this condition separate from its alternative.
                            int randomIndex = context.Random.NextInt32(n); // Record the random index for later lookup or update.
                            double randomLeader = whales[randomIndex][d]; // Keep the random leader local to the operation that uses it below.
                            double distance = Math.Abs( // Compute the computed distance once for the operations that follow.
                                coefficientC * randomLeader - whales[i][d]); // Pass the difference of these values to Abs.

                            next[i][d] = // Store this step's value in the selected entry of next[i].
                                randomLeader - // Use the random leader as the starting value of the difference.
                                coefficientA * distance; // Deduct this term from the preceding value.
                        } // Finish the selected case before the common continuation.
                        else // Select the alternative path when the preceding guard does not hold.
                        { // Handle the complementary case after the preceding condition failed.
                            double distance = Math.Abs( // Compute the computed distance once for the operations that follow.
                                coefficientC * leader[d] - whales[i][d]); // Pass the difference of these values to Abs.

                            next[i][d] = // Store this step's value in the selected entry of next[i].
                                leader[d] - // Use this value as the starting value of the difference.
                                coefficientA * distance; // Deduct this term from the preceding value.
                        } // Finish the alternative path before continuing.
                    } // Finish the selected case before the common continuation.
                    else // Select the alternative path when the preceding guard does not hold.
                    { // Handle the complementary case after the preceding condition failed.
                        double distance = Math.Abs(leader[d] - whales[i][d]); // Compute the computed distance once for the operations that follow.

                        next[i][d] = // Store this step's value in the selected entry of next[i].
                            distance * // Use the computed distance in the multiplicative term.
                            Math.Exp(parameters.SpiralConstant * l) * // Use this value as a factor in the product.
                            Math.Cos(2.0 * Math.PI * l) + // Use this value as a factor in the product.
                            leader[d]; // Include this value in the accumulated sum.
                    } // Finish the alternative path before continuing.
                } // Finish the current indexed update before advancing d.

                searchSpace.Clamp(next[i]); // Perform the clamp operation before continuing with this path.
                objectives[i] = context.Evaluate(next[i], state); // Write the indexed entry from the objective coordinates into its indexed slot.
                RequireFinite(objectives[i]); // Validate the current objective before it can affect ranking or selection.

                StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Finish the current indexed update before advancing i.

            (whales, next) = (next, whales); // Store the updated value for later work in this operation.
            bestIndex = BestIndex(objectives, problem.Sense); // Refresh the best index before downstream comparisons or updates.

            state = new WhaleOptimizationAlgorithmState( // Update the current algorithm state for the current search step.
                iteration, // Capture the current iteration index in the state snapshot.
                WhaleOptimizationAlgorithmPhase.CompletedIteration, // Read the completed iteration value for WhaleOptimizationAlgorithmState.
                n, // Carry the computed n into WhaleOptimizationAlgorithmState.
                a, // Supply a as input 4 to WhaleOptimizationAlgorithmState.
                objectives[bestIndex]); // Capture the indexed entry from the objective coordinates in the state snapshot.

            context.CompleteIteration(state.BestFitness, state); // Perform the complete iteration operation before continuing with this path.

            StoppingDecision iterationStop = context.EvaluateStopping(state); // Check the stopping policy against the state reached at this iteration boundary.
            if (iterationStop.ShouldStop) // Honor the stopping decision before starting another iteration.
                return context.Complete(iterationStop, state); // Finalize optimization through the shared context so its accounting is retained.
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumWhaleOptimizationIterations", // Supply the literal text used by Stop on this path.
                "The configured WOA iteration limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static double[][] CreatePopulation(int count, int dimension) // Construct the population consumed by the caller.
    { // Prepare the inputs and configuration assembled by CreatePopulation.
        double[][] population = new double[count][]; // Allocate storage for the parent population before filling its entries.
        for (int i = 0; i < count; i++) // Process the indexed range using i to select the current entry.
            population[i] = new double[dimension]; // Write the indexed entry from the parent population into its indexed slot.
        return population; // Return the parent population to the caller.
    } // Finish construction before returning the requested component or value.

    private static int BestIndex(ReadOnlySpan<double> values, OptimizationSense sense) // Locate the candidate with the best score under the requested objective direction.
    { // Prepare the local state needed to produce the result of BestIndex.
        int best = 0; // Initialize the best solution retained so far before accumulating contributions.
        for (int i = 1; i < values.Length; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (sense.IsBetter(values[i], values[best])) // Use the predicate's outcome to decide whether to enter the guarded work.
                best = i; // Update the best solution retained so far for the current search step.
        } // Finish the current indexed update before advancing i.
        return best; // Return the best solution retained so far to the caller.
    } // End BestIndex after resolving its result or failure path.

    private static void RequireFinite(double value) // Guard this numerical path against NaN and infinite input.
    { // Limit intermediate state for RequireFinite to the current operation.
        if (!double.IsFinite(value)) // Guard against NaN or infinite values before subsequent numerical work.
            throw new InvalidOperationException("WOA requires finite objective values."); // Stop this path and report the exception instead of returning a partial result.
    } // Return control to the caller after RequireFinite completes.
} // End the scope of the members that make up WhaleOptimizationAlgorithmOptimizer.
