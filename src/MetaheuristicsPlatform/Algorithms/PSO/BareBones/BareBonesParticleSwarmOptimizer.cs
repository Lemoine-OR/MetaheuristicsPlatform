using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.PSO.BareBones; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.BareBones namespace.

/// <summary>Implements Bare Bones Particle Swarm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous optimization using velocity-free Gaussian sampling around personal/global best positions</remarks>
public sealed class BareBonesParticleSwarmOptimizer : // Keep the state and operations for BareBonesParticleSwarmOptimizer together.
    IMetaheuristic<double[], BareBonesPsoParameters> // Provide the IMetaheuristic<double[], BareBonesPsoParameters> contract through this implementation.
{ // Keep the implementation and owned state for BareBonesParticleSwarmOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.BareBonesParticleSwarm, // Set the id for later work on this path.
            Name = "Bare Bones Particle Swarm", // Set the constructed object's name before using it.
            Acronym = "BBPSO", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence, // Classify the implementation as a swarm intelligence method.
            Mechanisms = MetaheuristicMechanism.Swarm, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [BareBonesPsoReferences.Kennedy2003] // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public BareBonesPsoParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        BareBonesPsoParameters parameters, // Algorithm-specific configuration for this run.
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
            throw new NotSupportedException("Bare Bones PSO requires ISpanContinuousOptimizationProblem."); // Stop this path and report the exception instead of returning a partial result.

        IBoundedContinuousSearchSpace searchSpace = continuousProblem.SearchSpace; // Use the checked continuous problem's search space for coordinate operations.
        int dimension = searchSpace.Dimension; // Use the representation's dimension to keep candidate storage aligned with the bounds.
        int n = parameters.SwarmSize; // Keep the n local to the operation that uses it below.

        double[][] positions = CreateMatrix(n, dimension); // Compute the particle coordinates once for the operations that follow.
        double[][] personalBest = CreateMatrix(n, dimension); // Compute the particle's historical best state once for the operations that follow.
        double[] personalBestFitness = new double[n]; // Keep the personal best fitness local to the operation that uses it below.
        double[] globalBest = new double[dimension]; // Allocate storage for the global best solution before filling its entries.
        double[] candidate = new double[dimension]; // Allocate storage for the candidate solution before filling its entries.

        var context = new OptimizationContext<double[]>( // Keep the context local to the operation that uses it below.
            Descriptor, problem, solutionCloner, stoppingCriterion, // Supply Descriptor as input 1 to OptimizationContext<double[]>.
            options, callback, cancellationToken); // Pass the configured execution controls to OptimizationContext<double[]>.

        var state = new BareBonesPsoState(0, n, null); // Keep the state local to the operation that uses it below.
        context.Start(state); // Publish the initial state before advancing the search.

        for (int particle = 0; particle < n; particle++) // Process the particle at the current swarm index.
        { // Process the current item selected by the particle index.
            searchSpace.Sample(context.Random, positions[particle]); // Perform the sample operation before continuing with this path.
            double fitness = context.Evaluate(positions[particle], state); // Compute the fitness data once for the operations that follow.
            RequireFinite(fitness); // Exclude nonfinite scores before they enter selection and accounting.
            personalBestFitness[particle] = fitness; // Store this step's value in the selected entry of personalBestFitness.
            Array.Copy(positions[particle], personalBest[particle], dimension); // Take a coordinate snapshot when the current position replaces this particle's historical best.

            StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
            if (stop.ShouldStop) return context.Complete(stop, state); // Finalize with the last search state as soon as the checkpoint requires stopping.
        } // Finish the current indexed update before advancing particle.

        for (int iteration = 1; iteration <= parameters.MaximumIterations; iteration++) // Index this pass using the configured iteration limit as its boundary.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int globalBestIndex = BestIndex(personalBestFitness, problem.Sense); // Record the global best index for later lookup or update.
            Array.Copy(personalBest[globalBestIndex], globalBest, dimension); // Perform the copy operation before continuing with this path.

            state = new BareBonesPsoState( // Update the current algorithm state for the current search step.
                iteration - 1, n, personalBestFitness[globalBestIndex]); // Pass the difference of these values to BareBonesPsoState.

            for (int particle = 0; particle < n; particle++) // Process the particle at the current swarm index.
            { // Process the current item selected by the particle index.
                for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                { // Process the current item selected by the d index.
                    BareBonesPsoDistribution distribution = // Keep the distribution local to the operation that uses it below.
                        BareBonesPsoDistribution.From( // Compute distribution from the inputs supplied in the following call.
                            personalBest[particle][d], // Pass the selected entry from personalBest[particle] to From.
                            globalBest[d]); // Pass the selected entry from globalBest to From.

                    candidate[d] = // Write the indexed entry from the candidate solution into its indexed slot.
                        distribution.Mean + // Include this value in the accumulated sum.
                        distribution.StandardDeviation * // Use this value as a factor in the product.
                        NextStandardNormal(context.Random.NextDouble(), context.Random.NextDouble()); // Use this value as a factor in the product.
                } // Finish the current indexed update before advancing d.

                searchSpace.Clamp(candidate); // Project the proposed coordinates into the search space before using them.
                Array.Copy(candidate, positions[particle], dimension); // Perform the copy operation before continuing with this path.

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
            state = new BareBonesPsoState( // Update the current algorithm state for the current search step.
                iteration, n, personalBestFitness[globalBestIndex]); // Capture the current iteration index in the state snapshot.
            context.CompleteIteration(personalBestFitness[globalBestIndex], state); // Perform the complete iteration operation before continuing with this path.

            StoppingDecision iterationStop = context.EvaluateStopping(state); // Check the stopping policy against the state reached at this iteration boundary.
            if (iterationStop.ShouldStop) return context.Complete(iterationStop, state); // Finalize immediately with the current state when the iteration checkpoint requires it.
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop("MaximumBareBonesIterations", "The configured Bare Bones PSO iteration limit was reached."), // Use the value computed by Stop as an input to Complete.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static double NextStandardNormal(double u1, double u2) // Expose the result of next standard normal through the double contract.
    { // Prepare the local state needed to produce the result of NextStandardNormal.
        double safeU1 = Math.Max(u1, double.Epsilon); // Keep the safe u1 local to the operation that uses it below.
        return Math.Sqrt(-2.0 * Math.Log(safeU1)) * Math.Cos(2.0 * Math.PI * u2); // Return the computed value without retaining local intermediate state.
    } // End NextStandardNormal after resolving its result or failure path.

    private static double[][] CreateMatrix(int rows, int columns) // Construct the matrix consumed by the caller.
    { // Prepare the inputs and configuration assembled by CreateMatrix.
        double[][] result = new double[rows][]; // Keep the result local to the operation that uses it below.
        for (int row = 0; row < rows; row++) result[row] = new double[columns]; // Process the indexed range using row to select the current entry.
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
            throw new InvalidOperationException("Bare Bones PSO requires finite objective values."); // Stop this path and report the exception instead of returning a partial result.
    } // Return control to the caller after RequireFinite completes.
} // End the scope of the members that make up BareBonesParticleSwarmOptimizer.
