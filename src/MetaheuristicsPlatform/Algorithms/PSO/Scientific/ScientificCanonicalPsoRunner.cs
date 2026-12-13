using MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Bring the MetaheuristicsPlatform.Algorithms.PSO.Dynamics contracts into scope for this file.
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.PSO.Scientific; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Scientific namespace.

internal static class ScientificCanonicalPsoRunner // Keep the state and operations for ScientificCanonicalPsoRunner together.
{ // Keep the implementation and owned state for ScientificCanonicalPsoRunner within this type.
    internal static OptimizationResult<double[]> Optimize( // Run the configured search using the objective, representation, and controls provided by the caller.
        MetaheuristicDescriptor descriptor, // Use the implementation descriptor supplied by the caller.
        string variant, // Receive the variant through the string contract.
        IOptimizationProblem<double[]> problem, // Use the problem definition supplied by the caller.
        int swarmSize, // Use the number of particles in the swarm supplied by the caller.
        int maximumIterations, // Use the iteration limit supplied by the caller.
        double cognitiveCoefficient, // Receive the cognitive coefficient through the double contract.
        double socialCoefficient, // Receive the social coefficient through the double contract.
        double initialVelocityRangeFraction, // Receive the initial velocity range fraction through the double contract.
        IPsoVelocityDynamics dynamics, // Receive the dynamics through the IPsoVelocityDynamics contract.
        ISolutionCloner<double[]> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options, // Use the configured execution controls supplied by the caller.
        IOptimizationCallback<double[]>? callback, // Use the progress observer supplied by the caller.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(descriptor); // Require the metadata record before resolving the catalog entry.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(dynamics); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.
        ArgumentNullException.ThrowIfNull(stoppingCriterion); // Require the policy that controls termination at search checkpoints.

        if (problem is not ISpanContinuousOptimizationProblem continuousProblem) // Require the bounded continuous span contract before using its representation-specific path.
            throw new NotSupportedException("Scientific PSO variants require ISpanContinuousOptimizationProblem."); // Stop this path and report the exception instead of returning a partial result.

        IBoundedContinuousSearchSpace searchSpace = continuousProblem.SearchSpace; // Use the checked continuous problem's search space for coordinate operations.
        int dimension = searchSpace.Dimension; // Use the representation's dimension to keep candidate storage aligned with the bounds.
        double[] lower = searchSpace.LowerBounds.ToArray(); // Compute the lower bound once for the operations that follow.
        double[] upper = searchSpace.UpperBounds.ToArray(); // Compute the upper bound once for the operations that follow.

        double[][] positions = CreateMatrix(swarmSize, dimension); // Compute the particle coordinates once for the operations that follow.
        double[][] velocities = CreateMatrix(swarmSize, dimension); // Compute the particle velocity data once for the operations that follow.
        double[][] personalBest = CreateMatrix(swarmSize, dimension); // Compute the particle's historical best state once for the operations that follow.
        double[] personalBestFitness = new double[swarmSize]; // Keep the personal best fitness local to the operation that uses it below.

        var context = new OptimizationContext<double[]>( // Keep the context local to the operation that uses it below.
            descriptor, // Pass the implementation descriptor to OptimizationContext<double[]>.
            problem, // Pass the problem definition to OptimizationContext<double[]>.
            solutionCloner, // Pass the solution snapshot policy to OptimizationContext<double[]>.
            stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<double[]>.
            options, // Pass the configured execution controls to OptimizationContext<double[]>.
            callback, // Pass the progress observer to OptimizationContext<double[]>.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        var state = new ScientificCanonicalPsoState(0, variant, swarmSize, null); // Keep the state local to the operation that uses it below.
        context.Start(state); // Publish the initial state before advancing the search.

        for (int particle = 0; particle < swarmSize; particle++) // Index this pass using the number of particles in the swarm as its boundary.
        { // Process the current item selected by the particle index.
            searchSpace.Sample(context.Random, positions[particle]); // Perform the sample operation before continuing with this path.

            for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
            { // Process the current item selected by the d index.
                double maxVelocity = // Keep the max velocity local to the operation that uses it below.
                    (upper[d] - lower[d]) * // Use this value as a factor in the product.
                    initialVelocityRangeFraction; // Use the initial velocity range fraction as a factor in the product.

                velocities[particle][d] = // Write the indexed entry from the indexed entry from the particle velocity data into its indexed slot.
                    (2.0 * context.Random.NextDouble() - 1.0) * // Use this value as a factor in the product.
                    maxVelocity; // Use the max velocity as a factor in the product.
            } // Finish the current indexed update before advancing d.

            double fitness = context.Evaluate(positions[particle], state); // Compute the fitness data once for the operations that follow.
            RequireFinite(fitness); // Exclude nonfinite scores before they enter selection and accounting.
            personalBestFitness[particle] = fitness; // Store this step's value in the selected entry of personalBestFitness.
            Array.Copy(positions[particle], personalBest[particle], dimension); // Take a coordinate snapshot when the current position replaces this particle's historical best.

            StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        } // Finish the current indexed update before advancing particle.

        double[] globalBest = new double[dimension]; // Allocate storage for the global best solution before filling its entries.

        for (int iteration = 1; iteration <= maximumIterations; iteration++) // Index this pass using the iteration limit as its boundary.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int bestIndex = BestIndex(personalBestFitness, problem.Sense); // Keep the best index available while comparing subsequent candidates.
            Array.Copy(personalBest[bestIndex], globalBest, dimension); // Perform the copy operation before continuing with this path.

            PsoVelocityCoefficients coefficients = // Keep the coefficients local to the operation that uses it below.
                dynamics.GetCoefficients(iteration - 1L); // Use the result of GetCoefficients as the coefficients for subsequent work.

            state = new ScientificCanonicalPsoState( // Update the current algorithm state for the current search step.
                iteration - 1, // Pass the difference of these values to ScientificCanonicalPsoState.
                variant, // Carry the computed variant into ScientificCanonicalPsoState.
                swarmSize, // Capture the number of particles in the swarm in the state snapshot.
                personalBestFitness[bestIndex]); // Read the selected entry for input 4 to ScientificCanonicalPsoState.

            for (int particle = 0; particle < swarmSize; particle++) // Index this pass using the number of particles in the swarm as its boundary.
            { // Process the current item selected by the particle index.
                for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                { // Process the current item selected by the d index.
                    double attraction = // Keep the attraction local to the operation that uses it below.
                        cognitiveCoefficient * // Use the cognitive coefficient as a factor in the product.
                            context.Random.NextDouble() * // Draw the stochastic input from the current random source.
                            (personalBest[particle][d] - positions[particle][d]) + // Use this value as a factor in the product.
                        socialCoefficient * // Use the social coefficient as a factor in the product.
                            context.Random.NextDouble() * // Draw the stochastic input from the current random source.
                            (globalBest[d] - positions[particle][d]); // Use this value as a factor in the product.

                    velocities[particle][d] = // Write the indexed entry from the indexed entry from the particle velocity data into its indexed slot.
                        coefficients.PreviousVelocityMultiplier * // Use this value as a factor in the product.
                            velocities[particle][d] + // Use the indexed entry from the indexed entry from the particle velocity data in the multiplicative term.
                        coefficients.AttractionMultiplier * // Use this value as a factor in the product.
                            attraction; // Use the attraction as a factor in the product.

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
                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Finish the current indexed update before advancing particle.

            bestIndex = BestIndex(personalBestFitness, problem.Sense); // Refresh the best index before downstream comparisons or updates.
            state = new ScientificCanonicalPsoState( // Update the current algorithm state for the current search step.
                iteration, // Capture the current iteration index in the state snapshot.
                variant, // Carry the computed variant into ScientificCanonicalPsoState.
                swarmSize, // Capture the number of particles in the swarm in the state snapshot.
                personalBestFitness[bestIndex]); // Read the selected entry for input 4 to ScientificCanonicalPsoState.

            context.CompleteIteration(personalBestFitness[bestIndex], state); // Perform the complete iteration operation before continuing with this path.

            StoppingDecision iterationStop = context.EvaluateStopping(state); // Check the stopping policy against the state reached at this iteration boundary.
            if (iterationStop.ShouldStop) // Honor the stopping decision before starting another iteration.
                return context.Complete(iterationStop, state); // Finalize optimization through the shared context so its accounting is retained.
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumScientificPsoIterations", // Supply the literal text used by Stop on this path.
                "The configured scientific PSO iteration limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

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
            throw new InvalidOperationException("Scientific PSO variants require finite objective values."); // Stop this path and report the exception instead of returning a partial result.
    } // Return control to the caller after RequireFinite completes.
} // End the scope of the members that make up ScientificCanonicalPsoRunner.
