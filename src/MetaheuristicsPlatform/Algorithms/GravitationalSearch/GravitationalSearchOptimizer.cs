using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.GravitationalSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.GravitationalSearch namespace.

/// <summary>Implements Gravitational Search Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free optimization using fitness-dependent masses, decaying gravitational attraction and velocity updates</remarks>
public sealed class GravitationalSearchOptimizer : // Keep the state and operations for GravitationalSearchOptimizer together.
    IMetaheuristic<double[], GravitationalSearchParameters> // Provide the IMetaheuristic<double[], GravitationalSearchParameters> contract through this implementation.
{ // Keep the implementation and owned state for GravitationalSearchOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.GravitationalSearch, // Set the id for later work on this path.
            Name = "Gravitational Search Algorithm", // Set the constructed object's name before using it.
            Acronym = "GSA", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence, // Classify the implementation as a swarm intelligence method.
            Mechanisms = MetaheuristicMechanism.Swarm | MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [GravitationalSearchReferences.RashediNezamabadiPourSaryazdi2009] // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public GravitationalSearchParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        GravitationalSearchParameters parameters, // Algorithm-specific configuration for this run.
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
            throw new NotSupportedException("GSA requires ISpanContinuousOptimizationProblem."); // Stop this path and report the exception instead of returning a partial result.

        IBoundedContinuousSearchSpace searchSpace = continuousProblem.SearchSpace; // Use the checked continuous problem's search space for coordinate operations.
        int dimension = searchSpace.Dimension; // Use the representation's dimension to keep candidate storage aligned with the bounds.
        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
            throw new InvalidOperationException("GSA requires a positive dimension."); // Stop this path and report the exception instead of returning a partial result.

        int n = parameters.PopulationSize; // Keep the n local to the operation that uses it below.
        double[][] positions = CreatePopulation(n, dimension); // Compute the particle coordinates once for the operations that follow.
        double[][] nextPositions = CreatePopulation(n, dimension); // Keep the next positions local to the operation that uses it below.
        double[][] velocities = CreatePopulation(n, dimension); // Compute the particle velocity data once for the operations that follow.
        double[][] nextVelocities = CreatePopulation(n, dimension); // Keep the next velocities local to the operation that uses it below.
        double[] objectives = new double[n]; // Allocate storage for the objective coordinates before filling its entries.
        double[] nextObjectives = new double[n]; // Keep the next objectives local to the operation that uses it below.
        double[] masses = new double[n]; // Keep the masses local to the operation that uses it below.
        double[][] accelerations = CreatePopulation(n, dimension); // Keep the accelerations local to the operation that uses it below.

        var context = new OptimizationContext<double[]>( // Keep the context local to the operation that uses it below.
            Descriptor, problem, solutionCloner, stoppingCriterion, // Supply Descriptor as input 1 to OptimizationContext<double[]>.
            options, callback, cancellationToken); // Pass the configured execution controls to OptimizationContext<double[]>.

        var state = new GravitationalSearchState( // Keep the state local to the operation that uses it below.
            0, GravitationalSearchPhase.Initialization, n, n, // Supply this fixed value at argument 1 of GravitationalSearchState.
            parameters.InitialGravitationalConstant, null); // Use the configured initial gravitational constant for this operation.
        context.Start(state); // Publish the initial state before advancing the search.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            searchSpace.Sample(context.Random, positions[i]); // Perform the sample operation before continuing with this path.
            objectives[i] = context.Evaluate(positions[i], state); // Write the indexed entry from the objective coordinates into its indexed slot.
            RequireFinite(objectives[i]); // Validate the current objective before it can affect ranking or selection.
            StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        } // Finish the current indexed update before advancing i.

        for (int iteration = 1; iteration <= parameters.MaximumIterations; iteration++) // Index this pass using the configured iteration limit as its boundary.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            double gravity = // Keep the gravity local to the operation that uses it below.
                parameters.InitialGravitationalConstant * // Use this value as a factor in the product.
                Math.Exp(-parameters.GravityDecay * iteration / parameters.MaximumIterations); // Use this value as a factor in the product.

            int kBest = Math.Clamp( // Keep the k best local to the operation that uses it below.
                (int)Math.Round( // Project this proposed value into the permitted interval.
                    n * (2.0 + (1.0 - (double)iteration / parameters.MaximumIterations) * 98.0) / 100.0, // Use the normalized result as input 1 to Round.
                    MidpointRounding.AwayFromZero), // Use MidpointRounding's away from zero as an input to Round.
                1, // Supply the smallest value admitted by the projection.
                n); // Supply the largest value admitted by the projection.

            ComputeNormalizedMasses(objectives, problem.Sense, masses); // Perform the compute normalized masses operation before continuing with this path.
            int[] massOrder = RankMassesDescending(masses); // Keep the mass order local to the operation that uses it below.

            for (int i = 0; i < n; i++) // Process all n indexed items in order.
                Array.Clear(accelerations[i], 0, dimension); // Discard the previous contents before this storage is reused.

            for (int i = 0; i < n; i++) // Process all n indexed items in order.
            { // Process the current item selected by the i index.
                for (int rank = 0; rank < kBest; rank++) // Process the indexed range using rank to select the current entry.
                { // Process the current item selected by the rank index.
                    int j = massOrder[rank]; // Keep the j local to the operation that uses it below.
                    if (j == i) continue; // Apply the case that requires these values to match.

                    double distanceSquared = 0.0; // Keep the distance squared local to the operation that uses it below.
                    for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                    { // Process the current item selected by the d index.
                        double delta = positions[j][d] - positions[i][d]; // Keep the delta local to the operation that uses it below.
                        distanceSquared += delta * delta; // Accumulate this contribution in the distance squared.
                    } // Finish the current indexed update before advancing d.

                    double distance = Math.Sqrt(distanceSquared); // Compute the computed distance once for the operations that follow.
                    double randomWeight = context.Random.NextDouble(); // Keep the random weight local to the operation that uses it below.
                    double coefficient = // Keep the coefficient local to the operation that uses it below.
                        randomWeight * gravity * masses[j] / // Provide the initial value for the coefficient.
                        (distance + parameters.DistanceEpsilon); // Use this denominator to scale the numerator.

                    for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                        accelerations[i][d] += coefficient * (positions[j][d] - positions[i][d]); // Accumulate the contribution in the selected entry of accelerations[i].
                } // Finish the current indexed update before advancing rank.
            } // Finish the current indexed update before advancing i.

            state = new GravitationalSearchState( // Update the current algorithm state for the current search step.
                iteration - 1, // Pass the difference of these values to GravitationalSearchState.
                GravitationalSearchPhase.Search, // Read the search value for GravitationalSearchState.
                n, // Carry the computed n into GravitationalSearchState.
                kBest, // Carry the computed k best into GravitationalSearchState.
                gravity, // Carry the computed gravity into GravitationalSearchState.
                BestObjective(objectives, problem.Sense)); // Use the value computed by BestObjective as an input to GravitationalSearchState.

            for (int i = 0; i < n; i++) // Process all n indexed items in order.
            { // Process the current item selected by the i index.
                double inertiaRandom = context.Random.NextDouble(); // Keep the inertia random local to the operation that uses it below.
                for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                { // Process the current item selected by the d index.
                    nextVelocities[i][d] = // Store this step's value in the selected entry of nextVelocities[i].
                        inertiaRandom * velocities[i][d] + accelerations[i][d]; // Compute the next selected buffer entry from the following expression.
                    nextPositions[i][d] = // Store this step's value in the selected entry of nextPositions[i].
                        positions[i][d] + nextVelocities[i][d]; // Include the indexed entry from the indexed entry from the particle coordinates as an additive contribution.
                } // Finish the current indexed update before advancing d.

                searchSpace.Clamp(nextPositions[i]); // Perform the clamp operation before continuing with this path.
                nextObjectives[i] = context.Evaluate(nextPositions[i], state); // Store this step's value in the selected entry of nextObjectives.
                RequireFinite(nextObjectives[i]); // Enforce the constraint checked by RequireFinite before using the value below.

                StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Finish the current indexed update before advancing i.

            (positions, nextPositions) = (nextPositions, positions); // Store the updated value for later work in this operation.
            (velocities, nextVelocities) = (nextVelocities, velocities); // Store the updated value for later work in this operation.
            (objectives, nextObjectives) = (nextObjectives, objectives); // Store the updated value for later work in this operation.

            state = new GravitationalSearchState( // Update the current algorithm state for the current search step.
                iteration, // Capture the current iteration index in the state snapshot.
                GravitationalSearchPhase.CompletedIteration, // Read the completed iteration value for GravitationalSearchState.
                n, // Carry the computed n into GravitationalSearchState.
                kBest, // Carry the computed k best into GravitationalSearchState.
                gravity, // Carry the computed gravity into GravitationalSearchState.
                BestObjective(objectives, problem.Sense)); // Use the value computed by BestObjective as an input to GravitationalSearchState.

            context.CompleteIteration(state.BestFitness, state); // Perform the complete iteration operation before continuing with this path.
            StoppingDecision iterationStop = context.EvaluateStopping(state); // Check the stopping policy against the state reached at this iteration boundary.
            if (iterationStop.ShouldStop) // Honor the stopping decision before starting another iteration.
                return context.Complete(iterationStop, state); // Finalize optimization through the shared context so its accounting is retained.
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumGravitationalSearchIterations", // Supply the literal text used by Stop on this path.
                "The configured GSA iteration limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static double[][] CreatePopulation(int count, int dimension) // Construct the population consumed by the caller.
    { // Prepare the inputs and configuration assembled by CreatePopulation.
        double[][] result = new double[count][]; // Keep the result local to the operation that uses it below.
        for (int i = 0; i < count; i++) result[i] = new double[dimension]; // Process the indexed range using i to select the current entry.
        return result; // Pass the resulting result back to the caller.
    } // Finish construction before returning the requested component or value.

    private static void ComputeNormalizedMasses( // Calculate the normalized masses from the supplied inputs.
        ReadOnlySpan<double> objectives, // Use the objective coordinates supplied by the caller.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        Span<double> masses) // Receive the masses through the Span<double> contract.
    { // Perform this calculation using local intermediate values.
        double best = objectives[0]; // Read the best solution retained so far from the relevant indexed position.
        double worst = objectives[0]; // Keep the worst local to the operation that uses it below.
        for (int i = 1; i < objectives.Length; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (sense.IsBetter(objectives[i], best)) best = objectives[i]; // Use the predicate's outcome to decide whether to enter the guarded work.
            if (sense.IsBetter(worst, objectives[i])) worst = objectives[i]; // Use the predicate's outcome to decide whether to enter the guarded work.
        } // Finish the current indexed update before advancing i.

        double denominator = best - worst; // Keep the denominator local to the operation that uses it below.
        if (Math.Abs(denominator) <= 1e-15) // Enter this case when the value reaches the lower side of the comparison boundary.
        { // Keep the work that depends on this condition within the guarded path.
            double uniform = 1.0 / objectives.Length; // Keep the uniform local to the operation that uses it below.
            for (int i = 0; i < masses.Length; i++) masses[i] = uniform; // Process the indexed range using i to select the current entry.
            return; // Exit this path before performing the remaining work of the operation.
        } // Rejoin the enclosing operation after handling this condition.

        double sum = 0.0; // Initialize the running sum before accumulating contributions.
        for (int i = 0; i < objectives.Length; i++) // Visit each element of objectives in index order.
        { // Process the current item selected by the i index.
            masses[i] = (objectives[i] - worst) / denominator; // Store this step's value in the selected entry of masses.
            if (masses[i] < 0.0 && masses[i] > -1e-12) masses[i] = 0.0; // Require all the stated predicates before taking this branch.
            sum += masses[i]; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing i.

        if (!(sum > 0.0) || !double.IsFinite(sum)) // Reject the invalid input or state before the remaining operation can use it.
            throw new InvalidOperationException("GSA mass normalization failed."); // Stop this path and report the exception instead of returning a partial result.

        for (int i = 0; i < masses.Length; i++) masses[i] /= sum; // Process the indexed range using i to select the current entry.
    } // Complete the calculation before returning to the surrounding algorithm.

    private static int[] RankMassesDescending(ReadOnlySpan<double> masses) // Expose the result of rank masses descending through the int[] contract.
    { // Prepare the local state needed to produce the result of RankMassesDescending.
        int[] order = Enumerable.Range(0, masses.Length).ToArray(); // Keep the order local to the operation that uses it below.
        double[] snapshot = masses.ToArray(); // Keep the snapshot local to the operation that uses it below.
        Array.Sort(order, (left, right) => // Order the supplied entries before the next selection or lookup.
        { // Keep the callback's work scoped to the current invocation.
            int cmp = snapshot[right].CompareTo(snapshot[left]); // Keep the cmp local to the operation that uses it below.
            return cmp != 0 ? cmp : left.CompareTo(right); // Choose the caller-visible result according to the condition below.
        }); // Finish supplying the callback before returning from the enclosing call.
        return order; // Pass the resulting order back to the caller.
    } // End RankMassesDescending after resolving its result or failure path.

    private static double BestObjective(ReadOnlySpan<double> values, OptimizationSense sense) // Expose the result of best objective through the double contract.
    { // Prepare the local state needed to produce the result of BestObjective.
        double best = values[0]; // Read the best solution retained so far from the relevant indexed position.
        for (int i = 1; i < values.Length; i++) // Process the indexed range using i to select the current entry.
            if (sense.IsBetter(values[i], best)) best = values[i]; // Use the predicate's outcome to decide whether to enter the guarded work.
        return best; // Return the best solution retained so far to the caller.
    } // End BestObjective after resolving its result or failure path.

    private static void RequireFinite(double value) // Guard this numerical path against NaN and infinite input.
    { // Limit intermediate state for RequireFinite to the current operation.
        if (!double.IsFinite(value)) // Guard against NaN or infinite values before subsequent numerical work.
            throw new InvalidOperationException("GSA requires finite objective values."); // Stop this path and report the exception instead of returning a partial result.
    } // Return control to the caller after RequireFinite completes.
} // End the scope of the members that make up GravitationalSearchOptimizer.
