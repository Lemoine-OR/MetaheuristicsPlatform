using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Improved Harmony Search following Mahdavi, Fesanghary and Damangir (2007).
/// </summary>
/// <remarks>
/// The canonical 2001 Harmony Search optimizer remains a separate stable public identity.
/// IHS keeps HMCR fixed and dynamically schedules PAR and bw with the published equations.
/// </remarks>
public sealed class ImprovedHarmonySearchOptimizer : // Keep the state and operations for ImprovedHarmonySearchOptimizer together.
    IMetaheuristic<double[], ImprovedHarmonySearchParameters> // Provide the IMetaheuristic<double[], ImprovedHarmonySearchParameters> contract through this implementation.
{ // Keep the implementation and owned state for ImprovedHarmonySearchOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.ImprovedHarmonySearch, // Set the id for later work on this path.
            Name = "Improved Harmony Search", // Set the constructed object's name before using it.
            Acronym = "IHS", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Other, // Set the constructed object's families before using it.
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.MemoryBased | // Advertise the algorithm's use of retained search history.
                MetaheuristicMechanism.Adaptive, // Include this flag alongside the other capabilities described by the mask.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
            [ // Provide the following sequence in the order expected by its consumer.
                HarmonySearchReferences.MahdaviFesangharyDamangir2007 // Include this entry in the order expected by the collection's consumer.
            ] // Complete the sequence before passing its elements to the next operation.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public ImprovedHarmonySearchParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
        new(); // Start with a freshly constructed value using its default configuration.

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
        ImprovedHarmonySearchParameters parameters, // Algorithm-specific configuration for this run.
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
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new NotSupportedException( // Reject an operation outside the contract supported by this implementation.
                "Improved Harmony Search requires ISpanContinuousOptimizationProblem."); // Supply this fixed value at argument 1 of NotSupportedException.
        } // Continue into the operation only when the guard permits it.

        IBoundedContinuousSearchSpace searchSpace = // Keep the search space local to the operation that uses it below.
            continuousProblem.SearchSpace; // Read the current search space into the local search space.

        int dimension = // Resolve the number of coordinates before allocating or traversing candidate storage.
            searchSpace.Dimension; // Read the current dimension into the local dimension.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Improved Harmony Search requires a positive search-space dimension."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        int harmonyMemorySize = // Keep the harmony memory size local to the operation that uses it below.
            parameters.HarmonyMemorySize; // Read the current harmony memory size into the local harmony memory size.

        double[][] harmonyMemory = // Keep the harmony memory local to the operation that uses it below.
            new double[harmonyMemorySize][]; // Reserve the ordered storage for harmony memory before its entries are used.

        double[] objectiveValues = // Allocate storage for the objective coordinates before filling its entries.
            new double[harmonyMemorySize]; // Allocate the array that will hold the objective coordinates.

        for (int i = 0; i < harmonyMemorySize; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            harmonyMemory[i] = // Store this step's value in the selected entry of harmonyMemory.
                new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.
        } // Finish the current indexed update before advancing i.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<double[]>( // Create shared evaluation, stopping, and progress accounting for continuous vectors.
                Descriptor, // Supply Descriptor as input 1 to OptimizationContext<double[]>.
                problem, // Pass the problem definition to OptimizationContext<double[]>.
                solutionCloner, // Pass the solution snapshot policy to OptimizationContext<double[]>.
                stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<double[]>.
                options, // Pass the configured execution controls to OptimizationContext<double[]>.
                callback, // Pass the progress observer to OptimizationContext<double[]>.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        HarmonySearchState state = // Keep the state local to the operation that uses it below.
            new( // Construct the value that holds the current algorithm state.
                Iteration: 0, // Supply the iteration value explicitly at this interface boundary.
                Phase: HarmonySearchPhase.Initialization, // Set the phase input explicitly for the target-typed constructor.
                HarmonyMemorySize: harmonyMemorySize, // Set the harmony memory size input explicitly for the target-typed constructor.
                TotalImprovisations: 0, // Set the total improvisations input explicitly for the target-typed constructor.
                ReplacedWorstHarmony: false, // Set the replaced worst harmony input explicitly for the target-typed constructor.
                HarmonyMemoryConsiderationRate: // Use the configured harmony memory consideration rate for this operation.
                    parameters.HarmonyMemoryConsiderationRate, // Supply the probability of taking a decision value from the harmony memory.
                PitchAdjustmentRate: // Use the configured minimum pitch adjustment rate for this operation.
                    parameters.MinimumPitchAdjustmentRate, // Complete the nested call or constructor before passing its value to the enclosing operation.
                PitchAdjustmentBandwidth: // Use the configured maximum pitch adjustment bandwidth for this operation.
                    parameters.MaximumPitchAdjustmentBandwidth, // Complete the nested call or constructor before passing its value to the enclosing operation.
                MemoryBestFitness: null, // Set the memory best fitness input explicitly for the target-typed constructor.
                MemoryWorstFitness: null); // Set the memory worst fitness input explicitly for the target-typed constructor.

        context.Start(state); // Publish the initial state before advancing the search.

        for (int i = 0; i < harmonyMemorySize; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            searchSpace.Sample( // Sample an initial candidate using the configured representation and bounds.
                context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                harmonyMemory[i]); // Pass the selected entry from harmonyMemory to Sample.

            objectiveValues[i] = // Write the indexed entry from the objective coordinates into its indexed slot.
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    harmonyMemory[i], // Pass the selected entry from harmonyMemory to Evaluate.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            RequireFiniteObjective( // Check that the objective can participate in comparisons with finite values.
                objectiveValues[i]); // Pass the selected entry from objectiveValues to RequireFiniteObjective.

            StoppingDecision initializationStop = // Keep the initialization stop local to the operation that uses it below.
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            if (initializationStop.ShouldStop) // Honor the stopping decision from initialization before attempting a search update.
            { // Honor the current stop decision before attempting more search work.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    initializationStop, // Supply initializationStop as input 1 to Complete.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the termination handling within the positive stop branch.
        } // Finish the current indexed update before advancing i.

        double[] improvisedHarmony = // Keep the improvised harmony local to the operation that uses it below.
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        for (int improvisation = 1; // Process the indexed range using improvisation to select the current entry.
             improvisation <= parameters.MaximumImprovisations; // Keep this pass within the range ending at parameters.MaximumImprovisations.
             improvisation++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the improvisation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            double pitchAdjustmentRate = // Keep the pitch adjustment rate local to the operation that uses it below.
                parameters.GetPitchAdjustmentRate( // Compute pitch adjustment rate from the inputs supplied in the following call.
                    improvisation); // Supply improvisation as input 1 to GetPitchAdjustmentRate.

            double pitchAdjustmentBandwidth = // Keep the pitch adjustment bandwidth local to the operation that uses it below.
                parameters.GetPitchAdjustmentBandwidth( // Compute pitch adjustment bandwidth from the inputs supplied in the following call.
                    improvisation); // Supply improvisation as input 1 to GetPitchAdjustmentBandwidth.

            int currentWorst = // Keep the current worst local to the operation that uses it below.
                FindWorstIndex( // Compute current worst from the inputs supplied in the following call.
                    objectiveValues, // Pass the objective coordinates to FindWorstIndex.
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new HarmonySearchState( // Capture the state of the harmony memory and search progress for this checkpoint.
                    Iteration: improvisation - 1, // Supply the iteration value explicitly at this interface boundary.
                    Phase: HarmonySearchPhase.Improvisation, // Set the phase input explicitly for HarmonySearchState.
                    HarmonyMemorySize: harmonyMemorySize, // Set the harmony memory size input explicitly for HarmonySearchState.
                    TotalImprovisations: improvisation - 1, // Set the total improvisations input explicitly for HarmonySearchState.
                    ReplacedWorstHarmony: false, // Set the replaced worst harmony input explicitly for HarmonySearchState.
                    HarmonyMemoryConsiderationRate: // Use the configured harmony memory consideration rate for this operation.
                        parameters.HarmonyMemoryConsiderationRate, // Supply the probability of taking a decision value from the harmony memory.
                    PitchAdjustmentRate: // Set the pitch adjustment rate input explicitly for HarmonySearchState.
                        pitchAdjustmentRate, // Pass the conditional probability of adjusting a memory-derived coordinate.
                    PitchAdjustmentBandwidth: // Set the pitch adjustment bandwidth input explicitly for HarmonySearchState.
                        pitchAdjustmentBandwidth, // Supply the HarmonySearchState instance constructed for this argument.
                    MemoryBestFitness: // Set the memory best fitness input explicitly for HarmonySearchState.
                        FindBestObjective( // Supply the final input to FindBestObjective before using its outcome.
                            objectiveValues, // Pass the objective coordinates to FindBestObjective.
                            problem.Sense), // Carry the problem's minimize or maximize direction into this operation.
                    MemoryWorstFitness: // Capture the indexed entry from the objective coordinates in the state snapshot.
                        objectiveValues[currentWorst]); // Store the updated value for later work in this operation.

            ImproviseHarmony( // Construct a new harmony from the configured memory and variation rules.
                harmonyMemory, // Supply harmonyMemory as input 1 to ImproviseHarmony.
                improvisedHarmony, // Supply improvisedHarmony as input 2 to ImproviseHarmony.
                parameters.HarmonyMemoryConsiderationRate, // Use the configured harmony memory consideration rate for this operation.
                pitchAdjustmentRate, // Pass the conditional probability of adjusting a memory-derived coordinate.
                pitchAdjustmentBandwidth, // Supply pitchAdjustmentBandwidth as input 5 to ImproviseHarmony.
                searchSpace, // Pass the search-space representation and bounds to ImproviseHarmony.
                context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

            double candidateObjective = // Compute the proposed candidate objective once for the operations that follow.
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    improvisedHarmony, // Supply improvisedHarmony as input 1 to Evaluate.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            RequireFiniteObjective( // Check that the objective can participate in comparisons with finite values.
                candidateObjective); // Pass the proposed candidate objective to RequireFiniteObjective.

            currentWorst = // Replace the current worst with the value returned by FindWorstIndex.
                FindWorstIndex( // Use the result of FindWorstIndex to refresh the current worst.
                    objectiveValues, // Pass the objective coordinates to FindWorstIndex.
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            bool replacedWorst = // Keep the replaced worst local to the operation that uses it below.
                problem.Sense.IsBetter( // Compute replaced worst from the inputs supplied in the following call.
                    candidateObjective, // Pass the proposed candidate objective to IsBetter.
                    objectiveValues[currentWorst]); // Interpret the indexed entry from the objective coordinates in the comparison without recomputing it.

            if (replacedWorst) // Use the replaced worst flag to select this path.
            { // Keep the work that depends on this condition within the guarded path.
                improvisedHarmony.AsSpan().CopyTo( // Supply the final input to CopyTo before using its outcome.
                    harmonyMemory[currentWorst]); // Write the copied values into this destination while preserving source order.

                objectiveValues[currentWorst] = // Write the indexed entry from the objective coordinates into its indexed slot.
                    candidateObjective; // Store the updated value for later work in this operation.
            } // Rejoin the enclosing operation after handling this condition.

            int bestIndex = // Keep the best index available while comparing subsequent candidates.
                FindBestIndex( // Compute best index from the inputs supplied in the following call.
                    objectiveValues, // Pass the objective coordinates to FindBestIndex.
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            int worstIndex = // Record the worst index for later lookup or update.
                FindWorstIndex( // Compute worst index from the inputs supplied in the following call.
                    objectiveValues, // Pass the objective coordinates to FindWorstIndex.
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new HarmonySearchState( // Capture the state of the harmony memory and search progress for this checkpoint.
                    Iteration: improvisation, // Supply the iteration value explicitly at this interface boundary.
                    Phase: HarmonySearchPhase.CompletedImprovisation, // Set the phase input explicitly for HarmonySearchState.
                    HarmonyMemorySize: harmonyMemorySize, // Set the harmony memory size input explicitly for HarmonySearchState.
                    TotalImprovisations: improvisation, // Set the total improvisations input explicitly for HarmonySearchState.
                    ReplacedWorstHarmony: replacedWorst, // Set the replaced worst harmony input explicitly for HarmonySearchState.
                    HarmonyMemoryConsiderationRate: // Use the configured harmony memory consideration rate for this operation.
                        parameters.HarmonyMemoryConsiderationRate, // Supply the probability of taking a decision value from the harmony memory.
                    PitchAdjustmentRate: // Set the pitch adjustment rate input explicitly for HarmonySearchState.
                        pitchAdjustmentRate, // Pass the conditional probability of adjusting a memory-derived coordinate.
                    PitchAdjustmentBandwidth: // Set the pitch adjustment bandwidth input explicitly for HarmonySearchState.
                        pitchAdjustmentBandwidth, // Supply the HarmonySearchState instance constructed for this argument.
                    MemoryBestFitness: // Capture the indexed entry from the objective coordinates in the state snapshot.
                        objectiveValues[bestIndex], // Use the objective associated with the selected best candidate.
                    MemoryWorstFitness: // Capture the indexed entry from the objective coordinates in the state snapshot.
                        objectiveValues[worstIndex]); // Use the objective associated with the selected worst candidate.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                objectiveValues[bestIndex], // Carry the indexed entry from the objective coordinates across the search step boundary.
                state); // Publish the algorithm-specific state after completing this iteration.

            StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    stop, // Attach the current termination decision when finalizing the run.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the early return scoped to a positive stop decision.
        } // Finish the current indexed update before advancing improvisation.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumImprovedHarmonySearchImprovisations", // Supply the literal text used by Stop on this path.
                "The configured Improved Harmony Search improvisation limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static void ImproviseHarmony( // Construct a new harmony using the current memory and candidate-generation rules.
        double[][] harmonyMemory, // Receive the harmony memory through the double[][] contract.
        Span<double> destination, // Receive the destination through the Span<double> contract.
        double harmonyMemoryConsiderationRate, // Receive the harmony memory consideration rate through the double contract.
        double pitchAdjustmentRate, // Receive the pitch adjustment rate through the double contract.
        double pitchAdjustmentBandwidth, // Receive the pitch adjustment bandwidth through the double contract.
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Limit intermediate state for ImproviseHarmony to the current operation.
        ReadOnlySpan<double> lowerBounds = // Keep the lower bounds local to the operation that uses it below.
            searchSpace.LowerBounds; // Read the current lower bounds into the local lower bounds.

        ReadOnlySpan<double> upperBounds = // Keep the upper bounds local to the operation that uses it below.
            searchSpace.UpperBounds; // Read the current upper bounds into the local upper bounds.

        for (int coordinate = 0; // Walk the decision coordinates in representation order.
             coordinate < destination.Length; // Keep this pass within the range ending at destination.Length.
             coordinate++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the coordinate index.
            bool memoryConsideration = // Keep the memory consideration local to the operation that uses it below.
                random.NextDouble() < // Draw the stochastic input from the current random source.
                harmonyMemoryConsiderationRate; // Use the harmony memory consideration rate on the right side of the range comparison.

            double value; // Reserve the local value for the value established below.

            if (memoryConsideration) // Use the memory consideration flag to select this path.
            { // Keep the work that requires this condition separate from its alternative.
                int sourceHarmony = // Keep the source harmony local to the operation that uses it below.
                    random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                        harmonyMemory.Length); // Set the exclusive upper endpoint of the integer draw.

                value = // Refresh the value from the selected indexed value.
                    harmonyMemory[sourceHarmony][coordinate]; // Read the selected indexed value into the value.

                bool pitchAdjustment = // Keep the pitch adjustment local to the operation that uses it below.
                    random.NextDouble() < // Draw the stochastic input from the current random source.
                    pitchAdjustmentRate; // Use the pitch adjustment rate on the right side of the range comparison.

                if (pitchAdjustment) // Use the pitch adjustment flag to select this path.
                { // Keep the work that depends on this condition within the guarded path.
                    double direction = // Keep the direction local to the operation that uses it below.
                        random.NextDouble() < 0.5 // Resolve direction using the condition that selects the appropriate value.
                            ? -1.0 // Use this value when the preceding condition holds.
                            : 1.0; // Use this alternative when the preceding condition fails.

                    double distance = // Keep the distance local to the operation that uses it below.
                        random.NextDouble() * // Compute the computed distance using the operation and inputs below.
                        pitchAdjustmentBandwidth; // Use the pitch adjustment bandwidth as a factor in the product.

                    value += // Accumulate this contribution in the value.
                        direction * // Use the direction as a factor in the product.
                        distance; // Use the computed distance in the multiplicative term.
                } // Rejoin the enclosing operation after handling this condition.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                double lower = // Read the lower bound from the relevant indexed position.
                    lowerBounds[coordinate]; // Provide the initial value for the lower.

                double upper = // Read the upper bound from the relevant indexed position.
                    upperBounds[coordinate]; // Provide the initial value for the upper.

                value = // Set the value for later work on this path.
                    lower + // Include the lower bound as an additive contribution.
                    (random.NextDouble() * // Include this value in the accumulated sum.
                     (upper - lower)); // Use this value as a factor in the product.
            } // Finish the alternative path before continuing.

            if (!double.IsFinite(value)) // Guard against NaN or infinite values before subsequent numerical work.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Improved Harmony Search produced a non-finite improvised coordinate."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Keep the validation failure inside the guard condition.

            destination[coordinate] = // Store this step's value in the selected entry of destination.
                value; // Store the updated value for later work in this operation.
        } // Finish the current indexed update before advancing coordinate.

        searchSpace.Clamp( // Project the proposed coordinates into the search space before using them.
            destination); // Project this proposed value into the permitted interval.
    } // Return control to the caller after ImproviseHarmony completes.

    private static int FindBestIndex( // Locate the candidate with the best score under the requested objective direction.
        ReadOnlySpan<double> objectiveValues, // Use the objective coordinates supplied by the caller.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of FindBestIndex.
        int bestIndex = 0; // Keep the best index available while comparing subsequent candidates.

        for (int i = 1; i < objectiveValues.Length; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (sense.IsBetter( // Use the optimization direction to decide whether the proposed value improves the reference.
                objectiveValues[i], // Interpret the indexed entry from the objective coordinates in the comparison without recomputing it.
                objectiveValues[bestIndex])) // Interpret the indexed entry from the objective coordinates in the comparison without recomputing it.
            { // Enter the replacement path only for a better objective under the configured sense.
                bestIndex = i; // Set the best index for later work on this path.
            } // Keep the improvement update within the successful comparison branch.
        } // Finish the current indexed update before advancing i.

        return bestIndex; // Pass the resulting best index back to the caller.
    } // End FindBestIndex after resolving its result or failure path.

    private static int FindWorstIndex( // Locate the candidate with the worst score under the requested objective direction.
        ReadOnlySpan<double> objectiveValues, // Use the objective coordinates supplied by the caller.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of FindWorstIndex.
        int worstIndex = 0; // Record the worst index for later lookup or update.

        for (int i = 1; i < objectiveValues.Length; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (sense.IsBetter( // Use the optimization direction to decide whether the proposed value improves the reference.
                objectiveValues[worstIndex], // Interpret the indexed entry from the objective coordinates in the comparison without recomputing it.
                objectiveValues[i])) // Interpret the indexed entry from the objective coordinates in the comparison without recomputing it.
            { // Enter the replacement path only for a better objective under the configured sense.
                worstIndex = i; // Set the worst index for later work on this path.
            } // Keep the improvement update within the successful comparison branch.
        } // Finish the current indexed update before advancing i.

        return worstIndex; // Pass the resulting worst index back to the caller.
    } // End FindWorstIndex after resolving its result or failure path.

    private static double FindBestObjective( // Expose the result of find best objective through the double contract.
        ReadOnlySpan<double> objectiveValues, // Use the objective coordinates supplied by the caller.
        OptimizationSense sense) => // Interpret objective comparisons using the caller's direction.
        objectiveValues[ // Resolve the indexed position before reading or writing this collection entry.
            FindBestIndex( // Use the value computed by FindBestIndex as argument 1.
                objectiveValues, // Pass the objective coordinates to FindBestIndex.
                sense)]; // Pass the objective direction to FindBestIndex.

    private static void RequireFiniteObjective( // Guard objective processing against NaN and infinite scores.
        double objective) // Use the objective value supplied by the caller.
    { // Limit intermediate state for RequireFiniteObjective to the current operation.
        if (!double.IsFinite(objective)) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Improved Harmony Search requires finite objective values."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.
    } // Return control to the caller after RequireFiniteObjective completes.
} // End the scope of the members that make up ImprovedHarmonySearchOptimizer.
