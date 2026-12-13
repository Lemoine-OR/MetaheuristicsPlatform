using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.PSO.Cooperative; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Cooperative namespace.

/// <summary>
/// Cooperative PSO using the CPSO-SK component decomposition of
/// van den Bergh and Engelbrecht (2004).
/// </summary>
public sealed class CooperativeParticleSwarmOptimizer : // Keep the state and operations for CooperativeParticleSwarmOptimizer together.
    IMetaheuristic<double[], CooperativePsoParameters> // Provide the IMetaheuristic<double[], CooperativePsoParameters> contract through this implementation.
{ // Keep the implementation and owned state for CooperativeParticleSwarmOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.CooperativeParticleSwarm, // Set the id for later work on this path.
            Name = "Cooperative Particle Swarm Optimization (CPSO-SK)", // Set the constructed object's name before using it.
            Acronym = "CPSO-SK", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence, // Classify the implementation as a swarm intelligence method.
            Mechanisms = MetaheuristicMechanism.Swarm, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [CooperativePsoReferences.VanDenBerghEngelbrecht2004] // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public CooperativePsoParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        CooperativePsoParameters parameters, // Algorithm-specific configuration for this run.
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
            throw new NotSupportedException("CPSO-SK requires ISpanContinuousOptimizationProblem."); // Stop this path and report the exception instead of returning a partial result.

        IBoundedContinuousSearchSpace searchSpace = continuousProblem.SearchSpace; // Use the checked continuous problem's search space for coordinate operations.
        int dimension = searchSpace.Dimension; // Use the representation's dimension to keep candidate storage aligned with the bounds.
        int subSwarmCount = Math.Min(parameters.SubswarmCount, dimension); // Track the sub swarm count separately from the candidate data.
        int subSwarmSize = parameters.SubswarmSize; // Keep the sub swarm size local to the operation that uses it below.

        int[] starts = new int[subSwarmCount]; // Keep the starts local to the operation that uses it below.
        int[] lengths = new int[subSwarmCount]; // Keep the lengths local to the operation that uses it below.
        BuildBalancedPartition(dimension, subSwarmCount, starts, lengths); // Perform the build balanced partition operation before continuing with this path.

        double[] lower = searchSpace.LowerBounds.ToArray(); // Compute the lower bound once for the operations that follow.
        double[] upper = searchSpace.UpperBounds.ToArray(); // Compute the upper bound once for the operations that follow.

        double[][][] positions = new double[subSwarmCount][][]; // Allocate storage for the particle coordinates before filling its entries.
        double[][][] velocities = new double[subSwarmCount][][]; // Allocate storage for the particle velocity data before filling its entries.
        double[][][] personalBest = new double[subSwarmCount][][]; // Allocate storage for the particle's historical best state before filling its entries.
        double[][] personalBestFitness = new double[subSwarmCount][]; // Keep the personal best fitness local to the operation that uses it below.
        double[][] bestComponent = new double[subSwarmCount][]; // Keep the best component available while comparing subsequent candidates.
        double[] contextVector = new double[dimension]; // Keep the context vector local to the operation that uses it below.
        double[] candidate = new double[dimension]; // Allocate storage for the candidate solution before filling its entries.

        var context = new OptimizationContext<double[]>( // Keep the context local to the operation that uses it below.
            Descriptor, problem, solutionCloner, stoppingCriterion, // Supply Descriptor as input 1 to OptimizationContext<double[]>.
            options, callback, cancellationToken); // Pass the configured execution controls to OptimizationContext<double[]>.

        var state = new CooperativePsoState(0, subSwarmCount, subSwarmSize, null); // Keep the state local to the operation that uses it below.
        context.Start(state); // Publish the initial state before advancing the search.

        searchSpace.Sample(context.Random, contextVector); // Perform the sample operation before continuing with this path.

        for (int s = 0; s < subSwarmCount; s++) // Process the indexed range using s to select the current entry.
        { // Process the current item selected by the s index.
            int length = lengths[s]; // Keep the length local to the operation that uses it below.
            positions[s] = CreateMatrix(subSwarmSize, length); // Write the indexed entry from the particle coordinates into its indexed slot.
            velocities[s] = CreateMatrix(subSwarmSize, length); // Write the indexed entry from the particle velocity data into its indexed slot.
            personalBest[s] = CreateMatrix(subSwarmSize, length); // Write the indexed entry from the particle's historical best state into its indexed slot.
            personalBestFitness[s] = new double[subSwarmSize]; // Store this step's value in the selected entry of personalBestFitness.
            bestComponent[s] = new double[length]; // Store this step's value in the selected entry of bestComponent.

            for (int p = 0; p < subSwarmSize; p++) // Process the indexed range using p to select the current entry.
            { // Process the current item selected by the p index.
                for (int d = 0; d < length; d++) // Process the indexed range using d to select the current entry.
                { // Process the current item selected by the d index.
                    int globalD = starts[s] + d; // Keep the global d local to the operation that uses it below.
                    positions[s][p][d] = // Write the indexed entry from the indexed entry from the indexed entry from the particle coordinates into its indexed slot.
                        lower[globalD] + // Include the indexed entry from the lower bound as an additive contribution.
                        context.Random.NextDouble() * // Draw the stochastic input from the current random source.
                        (upper[globalD] - lower[globalD]); // Use this value as a factor in the product.

                    double vmax = // Keep the vmax local to the operation that uses it below.
                        (upper[globalD] - lower[globalD]) * // Use this value as a factor in the product.
                        parameters.InitialVelocityRangeFraction; // Use this value as a factor in the product.

                    velocities[s][p][d] = // Write the indexed entry from the indexed entry from the indexed entry from the particle velocity data into its indexed slot.
                        (2.0 * context.Random.NextDouble() - 1.0) * vmax; // Compute the next selected buffer entry from the following expression.
                } // Finish the current indexed update before advancing d.

                Compose(candidate, contextVector, positions[s][p], starts[s], length); // Perform the compose operation before continuing with this path.
                double fitness = context.Evaluate(candidate, state); // Compute the fitness data once for the operations that follow.
                RequireFinite(fitness); // Exclude nonfinite scores before they enter selection and accounting.
                personalBestFitness[s][p] = fitness; // Store this step's value in the selected entry of personalBestFitness[s].
                Array.Copy(positions[s][p], personalBest[s][p], length); // Perform the copy operation before continuing with this path.

                StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
                if (stop.ShouldStop) return context.Complete(stop, state); // Finalize with the last search state as soon as the checkpoint requires stopping.
            } // Finish the current indexed update before advancing p.

            int best = BestIndex(personalBestFitness[s], problem.Sense); // Compute the best solution retained so far once for the operations that follow.
            Array.Copy(personalBest[s][best], bestComponent[s], length); // Perform the copy operation before continuing with this path.
            CopyComponent(bestComponent[s], contextVector, starts[s], length); // Perform the copy component operation before continuing with this path.
        } // Finish the current indexed update before advancing s.

        double contextFitness = EvaluateContext(contextVector, context, state); // Keep the context fitness local to the operation that uses it below.

        for (int iteration = 1; iteration <= parameters.MaximumIterations; iteration++) // Index this pass using the configured iteration limit as its boundary.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            state = new CooperativePsoState( // Update the current algorithm state for the current search step.
                iteration - 1, subSwarmCount, subSwarmSize, contextFitness); // Pass the difference of these values to CooperativePsoState.

            for (int s = 0; s < subSwarmCount; s++) // Process the indexed range using s to select the current entry.
            { // Process the current item selected by the s index.
                int length = lengths[s]; // Keep the length local to the operation that uses it below.
                int best = BestIndex(personalBestFitness[s], problem.Sense); // Compute the best solution retained so far once for the operations that follow.
                Array.Copy(personalBest[s][best], bestComponent[s], length); // Perform the copy operation before continuing with this path.

                for (int p = 0; p < subSwarmSize; p++) // Process the indexed range using p to select the current entry.
                { // Process the current item selected by the p index.
                    for (int d = 0; d < length; d++) // Process the indexed range using d to select the current entry.
                    { // Process the current item selected by the d index.
                        velocities[s][p][d] = // Write the indexed entry from the indexed entry from the indexed entry from the particle velocity data into its indexed slot.
                            parameters.InertiaWeight * velocities[s][p][d] + // Compute the next selected buffer entry from the following expression.
                            parameters.CognitiveCoefficient * // Use this value as a factor in the product.
                                context.Random.NextDouble() * // Draw the stochastic input from the current random source.
                                (personalBest[s][p][d] - positions[s][p][d]) + // Use this value as a factor in the product.
                            parameters.SocialCoefficient * // Use this value as a factor in the product.
                                context.Random.NextDouble() * // Draw the stochastic input from the current random source.
                                (bestComponent[s][d] - positions[s][p][d]); // Use this value as a factor in the product.

                        positions[s][p][d] += velocities[s][p][d]; // Accumulate this contribution in the indexed entry from the indexed entry from the indexed entry from the particle coordinates.

                        int globalD = starts[s] + d; // Keep the global d local to the operation that uses it below.
                        positions[s][p][d] = // Write the indexed entry from the indexed entry from the indexed entry from the particle coordinates into its indexed slot.
                            Math.Clamp(positions[s][p][d], lower[globalD], upper[globalD]); // Use the result of Clamp to refresh the selected buffer entry.
                    } // Finish the current indexed update before advancing d.

                    Compose(candidate, contextVector, positions[s][p], starts[s], length); // Perform the compose operation before continuing with this path.
                    double fitness = context.Evaluate(candidate, state); // Compute the fitness data once for the operations that follow.
                    RequireFinite(fitness); // Exclude nonfinite scores before they enter selection and accounting.

                    if (problem.Sense.IsBetter(fitness, personalBestFitness[s][p])) // Use the predicate's outcome to decide whether to enter the guarded work.
                    { // Enter the replacement path only for a better objective under the configured sense.
                        personalBestFitness[s][p] = fitness; // Store this step's value in the selected entry of personalBestFitness[s].
                        Array.Copy(positions[s][p], personalBest[s][p], length); // Perform the copy operation before continuing with this path.
                    } // Keep the improvement update within the successful comparison branch.

                    StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
                    if (stop.ShouldStop) return context.Complete(stop, state); // Finalize with the last search state as soon as the checkpoint requires stopping.
                } // Finish the current indexed update before advancing p.

                best = BestIndex(personalBestFitness[s], problem.Sense); // Update the best solution retained so far for the current search step.
                Array.Copy(personalBest[s][best], bestComponent[s], length); // Perform the copy operation before continuing with this path.
                CopyComponent(bestComponent[s], contextVector, starts[s], length); // Perform the copy component operation before continuing with this path.
                contextFitness = EvaluateContext(contextVector, context, state); // Refresh the context fitness before downstream comparisons or updates.

                StoppingDecision contextStop = context.EvaluateStopping(state); // Keep the context stop local to the operation that uses it below.
                if (contextStop.ShouldStop) return context.Complete(contextStop, state); // Use the configured stopping decision before performing more search work.
            } // Finish the current indexed update before advancing s.

            state = new CooperativePsoState( // Update the current algorithm state for the current search step.
                iteration, subSwarmCount, subSwarmSize, contextFitness); // Capture the current iteration index in the state snapshot.
            context.CompleteIteration(contextFitness, state); // Perform the complete iteration operation before continuing with this path.

            StoppingDecision iterationStop = context.EvaluateStopping(state); // Check the stopping policy against the state reached at this iteration boundary.
            if (iterationStop.ShouldStop) return context.Complete(iterationStop, state); // Finalize immediately with the current state when the iteration checkpoint requires it.
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumCpsoIterations", // Supply the literal text used by Stop on this path.
                "The configured CPSO-SK iteration limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static double EvaluateContext( // Expose the result of evaluate context through the double contract.
        double[] vector, // Receive the vector through the double[] contract.
        OptimizationContext<double[]> context, // Use the context carrying run state and services supplied by the caller.
        CooperativePsoState state) // Use the current algorithm state supplied by the caller.
    { // Keep the evaluation state and temporary results scoped to this call.
        double value = context.Evaluate(vector, state); // Keep the value local to the operation that uses it below.
        RequireFinite(value); // Enforce the constraint checked by RequireFinite before using the value below.
        return value; // Pass the resulting value back to the caller.
    } // Finish this evaluation path before returning control to the caller.

    private static void BuildBalancedPartition( // Perform build balanced partition using the supplied inputs.
        int dimension, // Use the coordinate count of the representation processed by this operation.
        int groups, // Receive the groups through the int contract.
        int[] starts, // Receive the starts through the int[] contract.
        int[] lengths) // Receive the lengths through the int[] contract.
    { // Limit intermediate state for BuildBalancedPartition to the current operation.
        int baseLength = dimension / groups; // Keep the base length local to the operation that uses it below.
        int remainder = dimension % groups; // Keep the remainder local to the operation that uses it below.
        int offset = 0; // Keep the offset local to the operation that uses it below.

        for (int group = 0; group < groups; group++) // Process the indexed range using group to select the current entry.
        { // Process the current item selected by the group index.
            int length = baseLength + (group < remainder ? 1 : 0); // Keep the length local to the operation that uses it below.
            starts[group] = offset; // Store this step's value in the selected entry of starts.
            lengths[group] = length; // Store this step's value in the selected entry of lengths.
            offset += length; // Accumulate this contribution in the offset.
        } // Finish the current indexed update before advancing group.
    } // Return control to the caller after BuildBalancedPartition completes.

    private static void Compose( // Perform compose using the supplied inputs.
        double[] destination, // Receive the destination through the double[] contract.
        double[] context, // Use the context carrying run state and services supplied by the caller.
        double[] component, // Receive the component through the double[] contract.
        int start, // Receive the start through the int contract.
        int length) // Receive the length through the int contract.
    { // Limit intermediate state for Compose to the current operation.
        Array.Copy(context, destination, context.Length); // Perform the copy operation before continuing with this path.
        Array.Copy(component, 0, destination, start, length); // Perform the copy operation before continuing with this path.
    } // Return control to the caller after Compose completes.

    private static void CopyComponent( // Perform copy component using the supplied inputs.
        double[] component, // Receive the component through the double[] contract.
        double[] context, // Use the context carrying run state and services supplied by the caller.
        int start, // Receive the start through the int contract.
        int length) => // Receive the length through the int contract.
        Array.Copy(component, 0, context, start, length); // Produce the result of CopyComponent from this expression.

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
            throw new InvalidOperationException("CPSO-SK requires finite objective values."); // Stop this path and report the exception instead of returning a partial result.
    } // Return control to the caller after RequireFinite completes.
} // End the scope of the members that make up CooperativeParticleSwarmOptimizer.
