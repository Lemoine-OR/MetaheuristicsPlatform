using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.Jaya; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Jaya namespace.

/// <summary>Implements Jaya Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free population optimization that moves every variable toward the current best and away from the current worst without algorithm-specific control parameters</remarks>
public sealed class JayaOptimizer : // Keep the state and operations for JayaOptimizer together.
    IMetaheuristic<double[], JayaParameters> // Provide the IMetaheuristic<double[], JayaParameters> contract through this implementation.
{ // Keep the implementation and owned state for JayaOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.Jaya, // Set the id for later work on this path.
            Name = "Jaya Algorithm", // Set the constructed object's name before using it.
            Acronym = "Jaya", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Other, // Set the constructed object's families before using it.
            Mechanisms = MetaheuristicMechanism.Swarm, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [JayaReferences.Rao2016] // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public JayaParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        JayaParameters parameters, // Algorithm-specific configuration for this run.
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
            throw new NotSupportedException("Jaya requires ISpanContinuousOptimizationProblem."); // Stop this path and report the exception instead of returning a partial result.

        IBoundedContinuousSearchSpace searchSpace = continuousProblem.SearchSpace; // Use the checked continuous problem's search space for coordinate operations.
        int dimension = searchSpace.Dimension; // Use the representation's dimension to keep candidate storage aligned with the bounds.
        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
            throw new InvalidOperationException("Jaya requires a positive dimension."); // Stop this path and report the exception instead of returning a partial result.

        int n = parameters.PopulationSize; // Keep the n local to the operation that uses it below.
        double[][] population = CreatePopulation(n, dimension); // Compute the parent population once for the operations that follow.
        double[] objectives = new double[n]; // Allocate storage for the objective coordinates before filling its entries.
        double[] best = new double[dimension]; // Allocate storage for the best solution retained so far before filling its entries.
        double[] worst = new double[dimension]; // Keep the worst local to the operation that uses it below.
        double[] candidate = new double[dimension]; // Allocate storage for the candidate solution before filling its entries.

        var context = new OptimizationContext<double[]>( // Keep the context local to the operation that uses it below.
            Descriptor, problem, solutionCloner, stoppingCriterion, // Supply Descriptor as input 1 to OptimizationContext<double[]>.
            options, callback, cancellationToken); // Pass the configured execution controls to OptimizationContext<double[]>.

        var state = new JayaState(0, JayaPhase.Initialization, n, null, null); // Keep the state local to the operation that uses it below.
        context.Start(state); // Publish the initial state before advancing the search.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            searchSpace.Sample(context.Random, population[i]); // Perform the sample operation before continuing with this path.
            objectives[i] = context.Evaluate(population[i], state); // Write the indexed entry from the objective coordinates into its indexed slot.
            RequireFinite(objectives[i]); // Validate the current objective before it can affect ranking or selection.
            StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        } // Finish the current indexed update before advancing i.

        for (int iteration = 1; iteration <= parameters.MaximumIterations; iteration++) // Index this pass using the configured iteration limit as its boundary.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int bestIndex = BestIndex(objectives, problem.Sense); // Keep the best index available while comparing subsequent candidates.
            int worstIndex = WorstIndex(objectives, problem.Sense); // Record the worst index for later lookup or update.
            Array.Copy(population[bestIndex], best, dimension); // Perform the copy operation before continuing with this path.
            Array.Copy(population[worstIndex], worst, dimension); // Perform the copy operation before continuing with this path.

            state = new JayaState( // Update the current algorithm state for the current search step.
                iteration - 1, // Pass the difference of these values to JayaState.
                JayaPhase.Search, // Read the search value for JayaState.
                n, // Carry the computed n into JayaState.
                objectives[bestIndex], // Capture the indexed entry from the objective coordinates in the state snapshot.
                objectives[worstIndex]); // Capture the indexed entry from the objective coordinates in the state snapshot.

            for (int i = 0; i < n; i++) // Process all n indexed items in order.
            { // Process the current item selected by the i index.
                for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                { // Process the current item selected by the d index.
                    double r1 = context.Random.NextDouble(); // Keep the r1 local to the operation that uses it below.
                    double r2 = context.Random.NextDouble(); // Keep the r2 local to the operation that uses it below.
                    double magnitude = Math.Abs(population[i][d]); // Keep the magnitude local to the operation that uses it below.
                    candidate[d] = // Write the indexed entry from the candidate solution into its indexed slot.
                        population[i][d] + // Include the indexed entry from the indexed entry from the parent population as an additive contribution.
                        r1 * (best[d] - magnitude) - // Add this contribution to the preceding terms.
                        r2 * (worst[d] - magnitude); // Deduct this term from the preceding value.
                } // Finish the current indexed update before advancing d.

                searchSpace.Clamp(candidate); // Project the proposed coordinates into the search space before using them.
                double candidateObjective = context.Evaluate(candidate, state); // Compute the proposed candidate objective once for the operations that follow.
                RequireFinite(candidateObjective); // Exclude nonfinite scores before they enter selection and accounting.

                if (problem.Sense.IsBetter(candidateObjective, objectives[i])) // Use the predicate's outcome to decide whether to enter the guarded work.
                { // Enter the replacement path only for a better objective under the configured sense.
                    Array.Copy(candidate, population[i], dimension); // Perform the copy operation before continuing with this path.
                    objectives[i] = candidateObjective; // Write the indexed entry from the objective coordinates into its indexed slot.
                } // Keep the improvement update within the successful comparison branch.

                StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Finish the current indexed update before advancing i.

            bestIndex = BestIndex(objectives, problem.Sense); // Refresh the best index before downstream comparisons or updates.
            worstIndex = WorstIndex(objectives, problem.Sense); // Refresh the worst index before downstream comparisons or updates.
            state = new JayaState( // Update the current algorithm state for the current search step.
                iteration, // Capture the current iteration index in the state snapshot.
                JayaPhase.CompletedIteration, // Read the completed iteration value for JayaState.
                n, // Carry the computed n into JayaState.
                objectives[bestIndex], // Capture the indexed entry from the objective coordinates in the state snapshot.
                objectives[worstIndex]); // Capture the indexed entry from the objective coordinates in the state snapshot.

            context.CompleteIteration(state.BestFitness, state); // Perform the complete iteration operation before continuing with this path.
            StoppingDecision iterationStop = context.EvaluateStopping(state); // Check the stopping policy against the state reached at this iteration boundary.
            if (iterationStop.ShouldStop) // Honor the stopping decision before starting another iteration.
                return context.Complete(iterationStop, state); // Finalize optimization through the shared context so its accounting is retained.
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumJayaIterations", // Supply the literal text used by Stop on this path.
                "The configured Jaya iteration limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static double[][] CreatePopulation(int count, int dimension) // Construct the population consumed by the caller.
    { // Prepare the inputs and configuration assembled by CreatePopulation.
        double[][] result = new double[count][]; // Keep the result local to the operation that uses it below.
        for (int i = 0; i < count; i++) result[i] = new double[dimension]; // Process the indexed range using i to select the current entry.
        return result; // Pass the resulting result back to the caller.
    } // Finish construction before returning the requested component or value.

    private static int BestIndex(ReadOnlySpan<double> values, OptimizationSense sense) // Locate the candidate with the best score under the requested objective direction.
    { // Prepare the local state needed to produce the result of BestIndex.
        int index = 0; // Keep the index local to the operation that uses it below.
        for (int i = 1; i < values.Length; i++) // Process the indexed range using i to select the current entry.
            if (sense.IsBetter(values[i], values[index])) index = i; // Use the predicate's outcome to decide whether to enter the guarded work.
        return index; // Pass the resulting index back to the caller.
    } // End BestIndex after resolving its result or failure path.

    private static int WorstIndex(ReadOnlySpan<double> values, OptimizationSense sense) // Locate the candidate with the worst score under the requested objective direction.
    { // Prepare the local state needed to produce the result of WorstIndex.
        int index = 0; // Keep the index local to the operation that uses it below.
        for (int i = 1; i < values.Length; i++) // Process the indexed range using i to select the current entry.
            if (sense.IsBetter(values[index], values[i])) index = i; // Use the predicate's outcome to decide whether to enter the guarded work.
        return index; // Pass the resulting index back to the caller.
    } // End WorstIndex after resolving its result or failure path.

    private static void RequireFinite(double value) // Guard this numerical path against NaN and infinite input.
    { // Limit intermediate state for RequireFinite to the current operation.
        if (!double.IsFinite(value)) // Guard against NaN or infinite values before subsequent numerical work.
            throw new InvalidOperationException("Jaya requires finite objective values."); // Stop this path and report the exception instead of returning a partial result.
    } // Return control to the caller after RequireFinite completes.
} // End the scope of the members that make up JayaOptimizer.
