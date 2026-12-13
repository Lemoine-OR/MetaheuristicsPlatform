using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.PSO.Standard2007; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Standard2007 namespace.

/// <summary>
/// Standard PSO 2007 with the Bratton-Kennedy parameterization and
/// adaptive random informer graph.
/// </summary>
public sealed class StandardPso2007Optimizer : // Keep the state and operations for StandardPso2007Optimizer together.
    IMetaheuristic<double[], StandardPso2007Parameters> // Provide the IMetaheuristic<double[], StandardPso2007Parameters> contract through this implementation.
{ // Keep the implementation and owned state for StandardPso2007Optimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.StandardParticleSwarm2007, // Set the id for later work on this path.
            Name = "Standard Particle Swarm Optimization 2007", // Set the constructed object's name before using it.
            Acronym = "SPSO-2007", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence, // Classify the implementation as a swarm intelligence method.
            Mechanisms = MetaheuristicMechanism.Swarm, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [StandardPso2007References.BrattonKennedy2007] // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public StandardPso2007Parameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        StandardPso2007Parameters parameters, // Algorithm-specific configuration for this run.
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
            throw new NotSupportedException("SPSO-2007 requires ISpanContinuousOptimizationProblem."); // Stop this path and report the exception instead of returning a partial result.

        IBoundedContinuousSearchSpace searchSpace = continuousProblem.SearchSpace; // Use the checked continuous problem's search space for coordinate operations.
        int dimension = searchSpace.Dimension; // Use the representation's dimension to keep candidate storage aligned with the bounds.
        int n = parameters.ResolveSwarmSize(dimension); // Keep the n local to the operation that uses it below.
        if (n <= 1) throw new InvalidOperationException("SPSO-2007 requires at least two particles."); // Reject the invalid input or state before the remaining operation can use it.

        double[] lower = searchSpace.LowerBounds.ToArray(); // Compute the lower bound once for the operations that follow.
        double[] upper = searchSpace.UpperBounds.ToArray(); // Compute the upper bound once for the operations that follow.

        double[][] positions = CreateMatrix(n, dimension); // Compute the particle coordinates once for the operations that follow.
        double[][] velocities = CreateMatrix(n, dimension); // Compute the particle velocity data once for the operations that follow.
        double[][] personalBest = CreateMatrix(n, dimension); // Compute the particle's historical best state once for the operations that follow.
        double[] personalBestFitness = new double[n]; // Keep the personal best fitness local to the operation that uses it below.
        bool[][] informs = CreateInformerGraph(n); // Keep the informs local to the operation that uses it below.

        var context = new OptimizationContext<double[]>( // Keep the context local to the operation that uses it below.
            Descriptor, problem, solutionCloner, stoppingCriterion, // Supply Descriptor as input 1 to OptimizationContext<double[]>.
            options, callback, cancellationToken); // Pass the configured execution controls to OptimizationContext<double[]>.

        var state = new StandardPso2007State( // Keep the state local to the operation that uses it below.
            0, n, parameters.ExpectedInformerCount, null); // Supply this fixed value at argument 1 of StandardPso2007State.
        context.Start(state); // Publish the initial state before advancing the search.

        for (int particle = 0; particle < n; particle++) // Process the particle at the current swarm index.
        { // Process the current item selected by the particle index.
            searchSpace.Sample(context.Random, positions[particle]); // Perform the sample operation before continuing with this path.

            for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
            { // Process the current item selected by the d index.
                velocities[particle][d] = // Write the indexed entry from the indexed entry from the particle velocity data into its indexed slot.
                    (lower[d] - positions[particle][d]) + // Include this value in the accumulated sum.
                    context.Random.NextDouble() * // Draw the stochastic input from the current random source.
                    (upper[d] - lower[d]); // Use this value as a factor in the product.
            } // Finish the current indexed update before advancing d.

            double fitness = context.Evaluate(positions[particle], state); // Compute the fitness data once for the operations that follow.
            RequireFinite(fitness); // Exclude nonfinite scores before they enter selection and accounting.
            personalBestFitness[particle] = fitness; // Store this step's value in the selected entry of personalBestFitness.
            Array.Copy(positions[particle], personalBest[particle], dimension); // Take a coordinate snapshot when the current position replaces this particle's historical best.

            StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
            if (stop.ShouldStop) return context.Complete(stop, state); // Finalize with the last search state as soon as the checkpoint requires stopping.
        } // Finish the current indexed update before advancing particle.

        RandomizeInformerGraph(informs, parameters.ExpectedInformerCount, context); // Perform the randomize informer graph operation before continuing with this path.
        double previousGlobalBest = personalBestFitness[BestIndex(personalBestFitness, problem.Sense)]; // Keep the previous global best local to the operation that uses it below.

        for (int iteration = 1; iteration <= parameters.MaximumIterations; iteration++) // Index this pass using the configured iteration limit as its boundary.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int globalBestIndex = BestIndex(personalBestFitness, problem.Sense); // Record the global best index for later lookup or update.
            double globalBestFitness = personalBestFitness[globalBestIndex]; // Keep the global best fitness local to the operation that uses it below.

            state = new StandardPso2007State( // Update the current algorithm state for the current search step.
                iteration - 1, n, parameters.ExpectedInformerCount, globalBestFitness); // Pass the difference of these values to StandardPso2007State.

            for (int particle = 0; particle < n; particle++) // Process the particle at the current swarm index.
            { // Process the current item selected by the particle index.
                int neighborhoodBest = // Keep the neighborhood best local to the operation that uses it below.
                    BestInformerForTarget( // Compute neighborhood best from the inputs supplied in the following call.
                        particle, // Pass the index of the particle being processed to BestInformerForTarget.
                        informs, // Supply informs as input 2 to BestInformerForTarget.
                        personalBestFitness, // Supply personalBestFitness as input 3 to BestInformerForTarget.
                        problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

                for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                { // Process the current item selected by the d index.
                    velocities[particle][d] = // Write the indexed entry from the indexed entry from the particle velocity data into its indexed slot.
                        parameters.InertiaWeight * velocities[particle][d] + // Compute the next selected buffer entry from the following expression.
                        parameters.AccelerationCoefficient * // Use this value as a factor in the product.
                            context.Random.NextDouble() * // Draw the stochastic input from the current random source.
                            (personalBest[particle][d] - positions[particle][d]) + // Use this value as a factor in the product.
                        parameters.AccelerationCoefficient * // Use this value as a factor in the product.
                            context.Random.NextDouble() * // Draw the stochastic input from the current random source.
                            (personalBest[neighborhoodBest][d] - positions[particle][d]); // Use this value as a factor in the product.

                    positions[particle][d] += velocities[particle][d]; // Accumulate this contribution in the indexed entry from the indexed entry from the particle coordinates.
                } // Finish the current indexed update before advancing d.

                searchSpace.Clamp(positions[particle]); // Perform the clamp operation before continuing with this path.

                double fitness = context.Evaluate(positions[particle], state); // Compute the fitness data once for the operations that follow.
                RequireFinite(fitness); // Exclude nonfinite scores before they enter selection and accounting.

                if (problem.Sense.IsBetter(fitness, personalBestFitness[particle])) // Use the predicate's outcome to decide whether to enter the guarded work.
                { // Enter the replacement path only for a better objective under the configured sense.
                    personalBestFitness[particle] = fitness; // Store this step's value in the selected entry of personalBestFitness.
                    Array.Copy(positions[particle], personalBest[particle], dimension); // Take a coordinate snapshot when the current position replaces this particle's historical best.
                } // Keep the improvement update within the successful comparison branch.

                StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
                if (stop.ShouldStop) return context.Complete(stop, state); // Finalize with the last search state as soon as the checkpoint requires stopping.
            } // Finish the current indexed update before advancing particle.

            globalBestIndex = BestIndex(personalBestFitness, problem.Sense); // Refresh the global best index before downstream comparisons or updates.
            globalBestFitness = personalBestFitness[globalBestIndex]; // Refresh the global best fitness from the selected indexed value.

            if (!problem.Sense.IsBetter(globalBestFitness, previousGlobalBest)) // Handle the case rejected by the predicate.
                RandomizeInformerGraph(informs, parameters.ExpectedInformerCount, context); // Perform the randomize informer graph operation before continuing with this path.

            previousGlobalBest = globalBestFitness; // Set the previous global best for later work on this path.

            state = new StandardPso2007State( // Update the current algorithm state for the current search step.
                iteration, n, parameters.ExpectedInformerCount, globalBestFitness); // Capture the current iteration index in the state snapshot.
            context.CompleteIteration(globalBestFitness, state); // Perform the complete iteration operation before continuing with this path.

            StoppingDecision iterationStop = context.EvaluateStopping(state); // Check the stopping policy against the state reached at this iteration boundary.
            if (iterationStop.ShouldStop) return context.Complete(iterationStop, state); // Finalize immediately with the current state when the iteration checkpoint requires it.
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumSpso2007Iterations", // Supply the literal text used by Stop on this path.
                "The configured SPSO-2007 iteration limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static void RandomizeInformerGraph( // Perform randomize informer graph using the supplied inputs.
        bool[][] informs, // Receive the informs through the bool[][] contract.
        int informingAttempts, // Receive the informing attempts through the int contract.
        OptimizationContext<double[]> context) // Use the context carrying run state and services supplied by the caller.
    { // Limit intermediate state for RandomizeInformerGraph to the current operation.
        int n = informs.Length; // Keep the n local to the operation that uses it below.

        for (int source = 0; source < n; source++) // Process the indexed range using source to select the current entry.
            Array.Clear(informs[source]); // Discard the previous contents before this storage is reused.

        for (int source = 0; source < n; source++) // Process the indexed range using source to select the current entry.
        { // Process the current item selected by the source index.
            informs[source][source] = true; // Store this step's value in the selected entry of informs[source].

            for (int attempt = 0; attempt < informingAttempts; attempt++) // Process the indexed range using attempt to select the current entry.
            { // Process the current item selected by the attempt index.
                int target = NextIndex(context, n); // Compute the target candidate index once for the operations that follow.
                informs[source][target] = true; // Store this step's value in the selected entry of informs[source].
            } // Finish the current indexed update before advancing attempt.
        } // Finish the current indexed update before advancing source.
    } // Return control to the caller after RandomizeInformerGraph completes.

    private static int NextIndex( // Expose the result of next index through the int contract.
        OptimizationContext<double[]> context, // Use the context carrying run state and services supplied by the caller.
        int count) // Receive the count through the int contract.
    { // Prepare the local state needed to produce the result of NextIndex.
        int index = // Keep the index local to the operation that uses it below.
            (int)(context.Random.NextDouble() * count); // Provide the initial value for the index.

        return index >= count // Choose the caller-visible result according to the condition below.
            ? count - 1 // Use this value when the preceding condition holds.
            : index; // Use this alternative when the preceding condition fails.
    } // End NextIndex after resolving its result or failure path.

    private static int BestInformerForTarget( // Expose the result of best informer for target through the int contract.
        int target, // Use the target candidate index supplied by the caller.
        bool[][] informs, // Receive the informs through the bool[][] contract.
        ReadOnlySpan<double> personalBestFitness, // Receive the personal best fitness through the ReadOnlySpan<double> contract.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of BestInformerForTarget.
        int best = target; // Keep the best available while comparing subsequent candidates.
        bool found = false; // Keep the found local to the operation that uses it below.

        for (int source = 0; source < informs.Length; source++) // Visit each element of informs in index order.
        { // Process the current item selected by the source index.
            if (!informs[source][target]) // Handle the case rejected by the predicate.
                continue; // Leave this entry out of the remaining work for the current pass.

            if (!found || // Take this branch when any of the stated alternatives holds.
                sense.IsBetter( // Allow this alternative condition to satisfy the check.
                    personalBestFitness[source], // Pass the selected entry from personalBestFitness to IsBetter.
                    personalBestFitness[best])) // Pass the selected entry from personalBestFitness to IsBetter.
            { // Enter the replacement path only for a better objective under the configured sense.
                best = source; // Update the best solution retained so far for the current search step.
                found = true; // Set the found for later work on this path.
            } // Keep the improvement update within the successful comparison branch.
        } // Finish the current indexed update before advancing source.

        return best; // Return the best solution retained so far to the caller.
    } // End BestInformerForTarget after resolving its result or failure path.

    private static bool[][] CreateInformerGraph(int swarmSize) // Construct the informer graph consumed by the caller.
    { // Prepare the inputs and configuration assembled by CreateInformerGraph.
        bool[][] result = new bool[swarmSize][]; // Keep the result local to the operation that uses it below.

        for (int row = 0; row < swarmSize; row++) // Index this pass using the number of particles in the swarm as its boundary.
            result[row] = new bool[swarmSize]; // Store this step's value in the selected entry of result.

        return result; // Pass the resulting result back to the caller.
    } // Finish construction before returning the requested component or value.

    private static double[][] CreateMatrix(int rows, int columns) // Construct the matrix consumed by the caller.
    { // Prepare the inputs and configuration assembled by CreateMatrix.
        double[][] result = new double[rows][]; // Keep the result local to the operation that uses it below.
        for (int row = 0; row < rows; row++) // Process the indexed range using row to select the current entry.
            result[row] = new double[columns]; // Store this step's value in the selected entry of result.
        return result; // Pass the resulting result back to the caller.
    } // Finish construction before returning the requested component or value.

    private static int BestIndex(ReadOnlySpan<double> values, OptimizationSense sense) // Locate the candidate with the best score under the requested objective direction.
    { // Prepare the local state needed to produce the result of BestIndex.
        int best = 0; // Initialize the best solution retained so far before accumulating contributions.
        for (int i = 1; i < values.Length; i++) // Process the indexed range using i to select the current entry.
            if (sense.IsBetter(values[i], values[best])) // Use the predicate's outcome to decide whether to enter the guarded work.
                best = i; // Update the best solution retained so far for the current search step.
        return best; // Return the best solution retained so far to the caller.
    } // End BestIndex after resolving its result or failure path.

    private static void RequireFinite(double value) // Guard this numerical path against NaN and infinite input.
    { // Limit intermediate state for RequireFinite to the current operation.
        if (!double.IsFinite(value)) // Guard against NaN or infinite values before subsequent numerical work.
            throw new InvalidOperationException("SPSO-2007 requires finite objective values."); // Stop this path and report the exception instead of returning a partial result.
    } // Return control to the caller after RequireFinite completes.
} // End the scope of the members that make up StandardPso2007Optimizer.
