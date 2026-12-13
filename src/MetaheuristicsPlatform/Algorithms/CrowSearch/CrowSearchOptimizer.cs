using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.CrowSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.CrowSearch namespace.

/// <summary>Implements Crow Search Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free optimization using personal hiding-place memory, crow following, flight length and awareness-controlled random relocation</remarks>
public sealed class CrowSearchOptimizer : // Keep the state and operations for CrowSearchOptimizer together.
    IMetaheuristic<double[], CrowSearchParameters> // Provide the IMetaheuristic<double[], CrowSearchParameters> contract through this implementation.
{ // Keep the implementation and owned state for CrowSearchOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.CrowSearch, // Set the id for later work on this path.
            Name = "Crow Search Algorithm", // Set the constructed object's name before using it.
            Acronym = "CSA", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence, // Classify the implementation as a swarm intelligence method.
            Mechanisms = MetaheuristicMechanism.Swarm | MetaheuristicMechanism.MemoryBased, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [CrowSearchReferences.Askarzadeh2016] // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public CrowSearchParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        CrowSearchParameters parameters, // Algorithm-specific configuration for this run.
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
            throw new NotSupportedException("CSA requires ISpanContinuousOptimizationProblem."); // Stop this path and report the exception instead of returning a partial result.

        IBoundedContinuousSearchSpace searchSpace = continuousProblem.SearchSpace; // Use the checked continuous problem's search space for coordinate operations.
        int dimension = searchSpace.Dimension; // Use the representation's dimension to keep candidate storage aligned with the bounds.
        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
            throw new InvalidOperationException("CSA requires a positive dimension."); // Stop this path and report the exception instead of returning a partial result.

        int n = parameters.PopulationSize; // Keep the n local to the operation that uses it below.
        double[][] positions = CreatePopulation(n, dimension); // Compute the particle coordinates once for the operations that follow.
        double[][] nextPositions = CreatePopulation(n, dimension); // Keep the next positions local to the operation that uses it below.
        double[][] memories = CreatePopulation(n, dimension); // Keep the memories local to the operation that uses it below.
        double[] objectives = new double[n]; // Allocate storage for the objective coordinates before filling its entries.
        double[] nextObjectives = new double[n]; // Keep the next objectives local to the operation that uses it below.
        double[] memoryObjectives = new double[n]; // Keep the memory objectives local to the operation that uses it below.

        var context = new OptimizationContext<double[]>( // Keep the context local to the operation that uses it below.
            Descriptor, problem, solutionCloner, stoppingCriterion, // Supply Descriptor as input 1 to OptimizationContext<double[]>.
            options, callback, cancellationToken); // Pass the configured execution controls to OptimizationContext<double[]>.

        var state = new CrowSearchState( // Keep the state local to the operation that uses it below.
            0, CrowSearchPhase.Initialization, n, 0, null); // Supply this fixed value at argument 1 of CrowSearchState.
        context.Start(state); // Publish the initial state before advancing the search.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            searchSpace.Sample(context.Random, positions[i]); // Perform the sample operation before continuing with this path.
            objectives[i] = context.Evaluate(positions[i], state); // Write the indexed entry from the objective coordinates into its indexed slot.
            RequireFinite(objectives[i]); // Validate the current objective before it can affect ranking or selection.
            Array.Copy(positions[i], memories[i], dimension); // Perform the copy operation before continuing with this path.
            memoryObjectives[i] = objectives[i]; // Store this step's value in the selected entry of memoryObjectives.
            StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        } // Finish the current indexed update before advancing i.

        int randomRelocations = 0; // Keep the random relocations local to the operation that uses it below.
        for (int iteration = 1; iteration <= parameters.MaximumIterations; iteration++) // Index this pass using the configured iteration limit as its boundary.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            state = new CrowSearchState( // Update the current algorithm state for the current search step.
                iteration - 1, // Pass the difference of these values to CrowSearchState.
                CrowSearchPhase.Search, // Read the search value for CrowSearchState.
                n, // Carry the computed n into CrowSearchState.
                randomRelocations, // Carry the computed random relocations into CrowSearchState.
                BestObjective(memoryObjectives, problem.Sense)); // Use the value computed by BestObjective as an input to CrowSearchState.

            for (int i = 0; i < n; i++) // Process all n indexed items in order.
            { // Process the current item selected by the i index.
                int followedCrow; // Reserve the local followed crow for the value established below.
                do { followedCrow = context.Random.NextInt32(n); } while (followedCrow == i); // Finish the current pass before deciding whether it must repeat.

                double awarenessDraw = context.Random.NextDouble(); // Keep the awareness draw local to the operation that uses it below.
                if (awarenessDraw >= parameters.AwarenessProbability) // Enter this case when the value reaches the upper side of the comparison boundary.
                { // Keep the work that requires this condition separate from its alternative.
                    double r = context.Random.NextDouble(); // Keep the r local to the operation that uses it below.
                    for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                    { // Process the current item selected by the d index.
                        nextPositions[i][d] = // Store this step's value in the selected entry of nextPositions[i].
                            positions[i][d] + // Include the indexed entry from the indexed entry from the particle coordinates as an additive contribution.
                            r * parameters.FlightLength * // Add this contribution to the preceding terms.
                            (memories[followedCrow][d] - positions[i][d]); // Use this value as a factor in the product.
                    } // Finish the current indexed update before advancing d.
                } // Finish the selected case before the common continuation.
                else // Select the alternative path when the preceding guard does not hold.
                { // Handle the complementary case after the preceding condition failed.
                    searchSpace.Sample(context.Random, nextPositions[i]); // Perform the sample operation before continuing with this path.
                    randomRelocations++; // Advance the random relocations after processing the current value.
                } // Finish the alternative path before continuing.

                searchSpace.Clamp(nextPositions[i]); // Perform the clamp operation before continuing with this path.
                nextObjectives[i] = context.Evaluate(nextPositions[i], state); // Store this step's value in the selected entry of nextObjectives.
                RequireFinite(nextObjectives[i]); // Enforce the constraint checked by RequireFinite before using the value below.

                if (problem.Sense.IsBetter(nextObjectives[i], memoryObjectives[i])) // Use the predicate's outcome to decide whether to enter the guarded work.
                { // Enter the replacement path only for a better objective under the configured sense.
                    Array.Copy(nextPositions[i], memories[i], dimension); // Perform the copy operation before continuing with this path.
                    memoryObjectives[i] = nextObjectives[i]; // Store this step's value in the selected entry of memoryObjectives.
                } // Keep the improvement update within the successful comparison branch.

                StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Finish the current indexed update before advancing i.

            (positions, nextPositions) = (nextPositions, positions); // Store the updated value for later work in this operation.
            (objectives, nextObjectives) = (nextObjectives, objectives); // Store the updated value for later work in this operation.

            double bestMemory = BestObjective(memoryObjectives, problem.Sense); // Keep the best memory available while comparing subsequent candidates.
            state = new CrowSearchState( // Update the current algorithm state for the current search step.
                iteration, // Capture the current iteration index in the state snapshot.
                CrowSearchPhase.CompletedIteration, // Read the completed iteration value for CrowSearchState.
                n, // Carry the computed n into CrowSearchState.
                randomRelocations, // Carry the computed random relocations into CrowSearchState.
                bestMemory); // Carry the computed best memory into CrowSearchState.

            context.CompleteIteration(bestMemory, state); // Perform the complete iteration operation before continuing with this path.
            StoppingDecision iterationStop = context.EvaluateStopping(state); // Check the stopping policy against the state reached at this iteration boundary.
            if (iterationStop.ShouldStop) // Honor the stopping decision before starting another iteration.
                return context.Complete(iterationStop, state); // Finalize optimization through the shared context so its accounting is retained.
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumCrowSearchIterations", // Supply the literal text used by Stop on this path.
                "The configured CSA iteration limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static double[][] CreatePopulation(int count, int dimension) // Construct the population consumed by the caller.
    { // Prepare the inputs and configuration assembled by CreatePopulation.
        double[][] result = new double[count][]; // Keep the result local to the operation that uses it below.
        for (int i = 0; i < count; i++) result[i] = new double[dimension]; // Process the indexed range using i to select the current entry.
        return result; // Pass the resulting result back to the caller.
    } // Finish construction before returning the requested component or value.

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
            throw new InvalidOperationException("CSA requires finite objective values."); // Stop this path and report the exception instead of returning a partial result.
    } // Return control to the caller after RequireFinite completes.
} // End the scope of the members that make up CrowSearchOptimizer.
