using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.PSO.ComprehensiveLearning; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.ComprehensiveLearning namespace.

/// <summary>Implements Comprehensive Learning Particle Swarm Optimizer for the platform.</summary>
/// <remarks>Catalog applicability: Multimodal bounded continuous global optimization using dimension-wise exemplars learned from different particles</remarks>
public sealed class ComprehensiveLearningParticleSwarmOptimizer : // Keep the state and operations for ComprehensiveLearningParticleSwarmOptimizer together.
    IMetaheuristic<double[], ComprehensiveLearningPsoParameters> // Provide the IMetaheuristic<double[], ComprehensiveLearningPsoParameters> contract through this implementation.
{ // Keep the implementation and owned state for ComprehensiveLearningParticleSwarmOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.ComprehensiveLearningParticleSwarm, // Set the id for later work on this path.
            Name = "Comprehensive Learning Particle Swarm Optimizer", // Set the constructed object's name before using it.
            Acronym = "CLPSO", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence, // Classify the implementation as a swarm intelligence method.
            Mechanisms = MetaheuristicMechanism.Swarm | MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [ComprehensiveLearningPsoReferences.LiangQinSuganthanBaskar2006] // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public ComprehensiveLearningPsoParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        ComprehensiveLearningPsoParameters parameters, // Algorithm-specific configuration for this run.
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
            throw new NotSupportedException("CLPSO requires ISpanContinuousOptimizationProblem."); // Stop this path and report the exception instead of returning a partial result.

        IBoundedContinuousSearchSpace searchSpace = continuousProblem.SearchSpace; // Use the checked continuous problem's search space for coordinate operations.
        int dimension = searchSpace.Dimension; // Use the representation's dimension to keep candidate storage aligned with the bounds.
        int n = parameters.SwarmSize; // Keep the n local to the operation that uses it below.
        double[] lower = searchSpace.LowerBounds.ToArray(); // Compute the lower bound once for the operations that follow.
        double[] upper = searchSpace.UpperBounds.ToArray(); // Compute the upper bound once for the operations that follow.

        double[][] positions = CreateMatrix(n, dimension); // Compute the particle coordinates once for the operations that follow.
        double[][] velocities = CreateMatrix(n, dimension); // Compute the particle velocity data once for the operations that follow.
        double[][] personalBest = CreateMatrix(n, dimension); // Compute the particle's historical best state once for the operations that follow.
        double[] personalBestFitness = new double[n]; // Keep the personal best fitness local to the operation that uses it below.
        int[][] exemplar = CreateIndexMatrix(n, dimension); // Keep the exemplar local to the operation that uses it below.
        int[] stagnation = new int[n]; // Keep the stagnation local to the operation that uses it below.

        var context = new OptimizationContext<double[]>( // Keep the context local to the operation that uses it below.
            Descriptor, problem, solutionCloner, stoppingCriterion, // Supply Descriptor as input 1 to OptimizationContext<double[]>.
            options, callback, cancellationToken); // Pass the configured execution controls to OptimizationContext<double[]>.

        var state = new ComprehensiveLearningPsoState(0, n, null); // Keep the state local to the operation that uses it below.
        context.Start(state); // Publish the initial state before advancing the search.

        for (int particle = 0; particle < n; particle++) // Process the particle at the current swarm index.
        { // Process the current item selected by the particle index.
            searchSpace.Sample(context.Random, positions[particle]); // Perform the sample operation before continuing with this path.

            for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
            { // Process the current item selected by the d index.
                double maxVelocity = // Keep the max velocity local to the operation that uses it below.
                    (upper[d] - lower[d]) * // Use this value as a factor in the product.
                    parameters.InitialVelocityRangeFraction; // Use this value as a factor in the product.

                velocities[particle][d] = // Write the indexed entry from the indexed entry from the particle velocity data into its indexed slot.
                    (2.0 * context.Random.NextDouble() - 1.0) * // Use this value as a factor in the product.
                    maxVelocity; // Use the max velocity as a factor in the product.
            } // Finish the current indexed update before advancing d.

            double fitness = context.Evaluate(positions[particle], state); // Compute the fitness data once for the operations that follow.
            RequireFinite(fitness); // Exclude nonfinite scores before they enter selection and accounting.
            personalBestFitness[particle] = fitness; // Store this step's value in the selected entry of personalBestFitness.
            Array.Copy(positions[particle], personalBest[particle], dimension); // Take a coordinate snapshot when the current position replaces this particle's historical best.

            StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
            if (stop.ShouldStop) return context.Complete(stop, state); // Finalize with the last search state as soon as the checkpoint requires stopping.
        } // Finish the current indexed update before advancing particle.

        for (int particle = 0; particle < n; particle++) // Process the particle at the current swarm index.
            RefreshExemplars( // Perform the refresh exemplars operation before continuing with this path.
                particle, exemplar[particle], personalBestFitness, // Pass the index of the particle being processed to RefreshExemplars.
                problem.Sense, context, n, dimension); // Carry the problem's minimize or maximize direction into this operation.

        for (int iteration = 1; iteration <= parameters.MaximumIterations; iteration++) // Index this pass using the configured iteration limit as its boundary.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            double inertia = // Keep the inertia local to the operation that uses it below.
                ComprehensiveLearningPsoSchedule.InertiaWeight( // Compute inertia from the inputs supplied in the following call.
                    iteration - 1, // Pass the difference of these values to InertiaWeight.
                    parameters.MaximumIterations, // Pass the configured iteration limit to InertiaWeight.
                    parameters.InitialInertiaWeight, // Use the configured initial inertia weight for this operation.
                    parameters.FinalInertiaWeight); // Use the configured final inertia weight for this operation.

            int bestIndex = BestIndex(personalBestFitness, problem.Sense); // Keep the best index available while comparing subsequent candidates.
            state = new ComprehensiveLearningPsoState( // Update the current algorithm state for the current search step.
                iteration - 1, n, personalBestFitness[bestIndex]); // Pass the difference of these values to ComprehensiveLearningPsoState.

            for (int particle = 0; particle < n; particle++) // Process the particle at the current swarm index.
            { // Process the current item selected by the particle index.
                if (stagnation[particle] >= parameters.RefreshingGap) // Enter this case when the value reaches the upper side of the comparison boundary.
                { // Keep the work that depends on this condition within the guarded path.
                    RefreshExemplars( // Perform the refresh exemplars operation before continuing with this path.
                        particle, exemplar[particle], personalBestFitness, // Pass the index of the particle being processed to RefreshExemplars.
                        problem.Sense, context, n, dimension); // Carry the problem's minimize or maximize direction into this operation.
                    stagnation[particle] = 0; // Store this step's value in the selected entry of stagnation.
                } // Rejoin the enclosing operation after handling this condition.

                for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                { // Process the current item selected by the d index.
                    int guide = exemplar[particle][d]; // Keep the guide local to the operation that uses it below.
                    velocities[particle][d] = // Write the indexed entry from the indexed entry from the particle velocity data into its indexed slot.
                        inertia * velocities[particle][d] + // Compute the next selected buffer entry from the following expression.
                        parameters.AccelerationCoefficient * // Use this value as a factor in the product.
                        context.Random.NextDouble() * // Draw the stochastic input from the current random source.
                        (personalBest[guide][d] - positions[particle][d]); // Use this value as a factor in the product.

                    positions[particle][d] += velocities[particle][d]; // Accumulate this contribution in the indexed entry from the indexed entry from the particle coordinates.
                } // Finish the current indexed update before advancing d.

                searchSpace.Clamp(positions[particle]); // Perform the clamp operation before continuing with this path.
                double fitness = context.Evaluate(positions[particle], state); // Compute the fitness data once for the operations that follow.
                RequireFinite(fitness); // Exclude nonfinite scores before they enter selection and accounting.

                if (problem.Sense.IsBetter(fitness, personalBestFitness[particle])) // Use the predicate's outcome to decide whether to enter the guarded work.
                { // Enter the replacement path only for a better objective under the configured sense.
                    personalBestFitness[particle] = fitness; // Store this step's value in the selected entry of personalBestFitness.
                    Array.Copy(positions[particle], personalBest[particle], dimension); // Take a coordinate snapshot when the current position replaces this particle's historical best.
                    stagnation[particle] = 0; // Store this step's value in the selected entry of stagnation.
                } // Keep the improvement update within the successful comparison branch.
                else // Select the alternative path when the preceding guard does not hold.
                { // Handle the complementary case after the preceding condition failed.
                    stagnation[particle]++; // Advance the count or index after processing the current entry.
                } // Finish the alternative path before continuing.

                StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
                if (stop.ShouldStop) return context.Complete(stop, state); // Finalize with the last search state as soon as the checkpoint requires stopping.
            } // Finish the current indexed update before advancing particle.

            bestIndex = BestIndex(personalBestFitness, problem.Sense); // Refresh the best index before downstream comparisons or updates.
            state = new ComprehensiveLearningPsoState(iteration, n, personalBestFitness[bestIndex]); // Update the current algorithm state for the current search step.
            context.CompleteIteration(personalBestFitness[bestIndex], state); // Perform the complete iteration operation before continuing with this path.

            StoppingDecision iterationStop = context.EvaluateStopping(state); // Check the stopping policy against the state reached at this iteration boundary.
            if (iterationStop.ShouldStop) return context.Complete(iterationStop, state); // Finalize immediately with the current state when the iteration checkpoint requires it.
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop("MaximumClpsoIterations", "The configured CLPSO iteration limit was reached."), // Use the value computed by Stop as an input to Complete.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static void RefreshExemplars( // Perform refresh exemplars using the supplied inputs.
        int particle, // Use the index of the particle being processed supplied by the caller.
        int[] destination, // Receive the destination through the int[] contract.
        ReadOnlySpan<double> personalBestFitness, // Receive the personal best fitness through the ReadOnlySpan<double> contract.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        OptimizationContext<double[]> context, // Use the context carrying run state and services supplied by the caller.
        int swarmSize, // Use the number of particles in the swarm supplied by the caller.
        int dimension) // Use the coordinate count of the representation processed by this operation.
    { // Limit intermediate state for RefreshExemplars to the current operation.
        double pc = // Keep the pc local to the operation that uses it below.
            ComprehensiveLearningPsoSchedule.LearningProbability( // Use the result of LearningProbability as the pc for subsequent work.
                particle, swarmSize); // Pass the index of the particle being processed to LearningProbability.

        bool learnsFromOther = false; // Keep the learns from other local to the operation that uses it below.

        for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
        { // Process the current item selected by the d index.
            if (context.Random.NextDouble() < pc) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Keep the work that requires this condition separate from its alternative.
                int first = RandomOtherParticle(particle, swarmSize, context); // Keep the first local to the operation that uses it below.
                int second = RandomOtherParticle(particle, swarmSize, context); // Keep the second local to the operation that uses it below.
                while (second == first) // Recheck the continuation condition before performing another pass.
                    second = RandomOtherParticle(particle, swarmSize, context); // Replace the second with the value returned by RandomOtherParticle.

                destination[d] = // Store this step's value in the selected entry of destination.
                    sense.IsBetter( // Select the next selected buffer entry through the condition below.
                        personalBestFitness[first], // Pass the selected entry from personalBestFitness to IsBetter.
                        personalBestFitness[second]) // Pass the selected entry from personalBestFitness to IsBetter.
                        ? first // Use this value when the preceding condition holds.
                        : second; // Use this alternative when the preceding condition fails.

                learnsFromOther = true; // Set the learns from other for later work on this path.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                destination[d] = particle; // Store this step's value in the selected entry of destination.
            } // Finish the alternative path before continuing.
        } // Finish the current indexed update before advancing d.

        if (!learnsFromOther) // Handle the case rejected by the predicate.
        { // Keep the work that depends on this condition within the guarded path.
            int d = (int)(context.Random.NextDouble() * dimension); // Keep the d local to the operation that uses it below.
            if (d >= dimension) d = dimension - 1; // Enter this case when the value reaches the upper side of the comparison boundary.

            int first = RandomOtherParticle(particle, swarmSize, context); // Keep the first local to the operation that uses it below.
            int second = RandomOtherParticle(particle, swarmSize, context); // Keep the second local to the operation that uses it below.
            while (second == first) // Recheck the continuation condition before performing another pass.
                second = RandomOtherParticle(particle, swarmSize, context); // Replace the second with the value returned by RandomOtherParticle.

            destination[d] = // Store this step's value in the selected entry of destination.
                sense.IsBetter( // Select the next selected buffer entry through the condition below.
                    personalBestFitness[first], // Pass the selected entry from personalBestFitness to IsBetter.
                    personalBestFitness[second]) // Pass the selected entry from personalBestFitness to IsBetter.
                    ? first // Use this value when the preceding condition holds.
                    : second; // Use this alternative when the preceding condition fails.
        } // Rejoin the enclosing operation after handling this condition.
    } // Return control to the caller after RefreshExemplars completes.

    private static int RandomOtherParticle( // Expose the result of random other particle through the int contract.
        int particle, // Use the index of the particle being processed supplied by the caller.
        int swarmSize, // Use the number of particles in the swarm supplied by the caller.
        OptimizationContext<double[]> context) // Use the context carrying run state and services supplied by the caller.
    { // Prepare the local state needed to produce the result of RandomOtherParticle.
        int candidate; // Reserve the local candidate for the value established below.
        do // Run the search or sampling step once before checking whether it must repeat.
        { // Attempt the work before checking whether another pass is needed.
            candidate = (int)(context.Random.NextDouble() * swarmSize); // Update the candidate solution for the current search step.
            if (candidate >= swarmSize) candidate = swarmSize - 1; // Enter this case when the value reaches the upper side of the comparison boundary.
        } // Evaluate the continuation rule after completing this attempt.
        while (candidate == particle); // Use the condition to decide whether to repeat after the completed pass.

        return candidate; // Return the candidate solution to the caller.
    } // End RandomOtherParticle after resolving its result or failure path.

    private static double[][] CreateMatrix(int rows, int columns) // Construct the matrix consumed by the caller.
    { // Prepare the inputs and configuration assembled by CreateMatrix.
        double[][] result = new double[rows][]; // Keep the result local to the operation that uses it below.
        for (int row = 0; row < rows; row++) result[row] = new double[columns]; // Process the indexed range using row to select the current entry.
        return result; // Pass the resulting result back to the caller.
    } // Finish construction before returning the requested component or value.

    private static int[][] CreateIndexMatrix(int rows, int columns) // Construct the index matrix consumed by the caller.
    { // Prepare the inputs and configuration assembled by CreateIndexMatrix.
        int[][] result = new int[rows][]; // Keep the result local to the operation that uses it below.
        for (int row = 0; row < rows; row++) result[row] = new int[columns]; // Process the indexed range using row to select the current entry.
        return result; // Pass the resulting result back to the caller.
    } // Finish construction before returning the requested component or value.

    private static int BestIndex(ReadOnlySpan<double> values, OptimizationSense sense) // Locate the candidate with the best score under the requested objective direction.
    { // Prepare the local state needed to produce the result of BestIndex.
        int best = 0; // Initialize the best solution retained so far before accumulating contributions.
        for (int i = 1; i < values.Length; i++) // Process the indexed range using i to select the current entry.
            if (sense.IsBetter(values[i], values[best])) best = i; // Use the predicate's outcome to decide whether to enter the guarded work.
        return best; // Return the best solution retained so far to the caller.
    } // End BestIndex after resolving its result or failure path.

    private static void RequireFinite(double value) // Guard this numerical path against NaN and infinite input.
    { // Limit intermediate state for RequireFinite to the current operation.
        if (!double.IsFinite(value)) // Guard against NaN or infinite values before subsequent numerical work.
            throw new InvalidOperationException("CLPSO requires finite objective values."); // Stop this path and report the exception instead of returning a partial result.
    } // Return control to the caller after RequireFinite completes.
} // End the scope of the members that make up ComprehensiveLearningParticleSwarmOptimizer.
