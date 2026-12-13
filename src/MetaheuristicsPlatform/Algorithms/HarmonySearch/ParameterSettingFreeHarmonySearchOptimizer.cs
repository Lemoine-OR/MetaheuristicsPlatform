using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Parameter-Setting-Free Harmony Search following Geem and Sim (2010).
/// </summary>
/// <remarks>
/// PSF-HS augments Harmony Memory with an Operation Type Matrix. During rehearsal,
/// HMCR and PAR are fixed at 0.5. During performance, each decision variable gets
/// its own HMCR/PAR from the operation types currently stored in the OTM.
/// </remarks>
public sealed class ParameterSettingFreeHarmonySearchOptimizer : // Keep the state and operations for ParameterSettingFreeHarmonySearchOptimizer together.
    IMetaheuristic<double[], ParameterSettingFreeHarmonySearchParameters> // Provide the IMetaheuristic<double[], ParameterSettingFreeHarmonySearchParameters> contract through this implementation.
{ // Keep the implementation and owned state for ParameterSettingFreeHarmonySearchOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.ParameterSettingFreeHarmonySearch, // Set the id for later work on this path.
            Name = "Parameter-Setting-Free Harmony Search", // Set the constructed object's name before using it.
            Acronym = "PSF-HS", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Other, // Set the constructed object's families before using it.
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.MemoryBased | // Advertise the algorithm's use of retained search history.
                MetaheuristicMechanism.Adaptive, // Include this flag alongside the other capabilities described by the mask.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
            [ // Provide the following sequence in the order expected by its consumer.
                HarmonySearchReferences.GeemSim2010ParameterSettingFree // Include this entry in the order expected by the collection's consumer.
            ] // Complete the sequence before passing its elements to the next operation.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public ParameterSettingFreeHarmonySearchParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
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
        ParameterSettingFreeHarmonySearchParameters parameters, // Algorithm-specific configuration for this run.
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
                "Parameter-Setting-Free Harmony Search requires ISpanContinuousOptimizationProblem."); // Supply this fixed value at argument 1 of NotSupportedException.
        } // Continue into the operation only when the guard permits it.

        IBoundedContinuousSearchSpace searchSpace = // Keep the search space local to the operation that uses it below.
            continuousProblem.SearchSpace; // Read the current search space into the local search space.

        int dimension = // Resolve the number of coordinates before allocating or traversing candidate storage.
            searchSpace.Dimension; // Read the current dimension into the local dimension.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Parameter-Setting-Free Harmony Search requires a positive search-space dimension."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        int harmonyMemorySize = // Keep the harmony memory size local to the operation that uses it below.
            parameters.HarmonyMemorySize; // Read the current harmony memory size into the local harmony memory size.

        int rehearsalImprovisations = // Keep the rehearsal improvisations local to the operation that uses it below.
            parameters.GetRehearsalImprovisations(); // Use the result of GetRehearsalImprovisations as the rehearsal improvisations for subsequent work.

        double[][] harmonyMemory = // Keep the harmony memory local to the operation that uses it below.
            new double[harmonyMemorySize][]; // Reserve the ordered storage for harmony memory before its entries are used.

        double[] objectiveValues = // Allocate storage for the objective coordinates before filling its entries.
            new double[harmonyMemorySize]; // Allocate the array that will hold the objective coordinates.

        var operationTypeMemory = // Keep the operation type memory local to the operation that uses it below.
            new ParameterSettingFreeHarmonySearchOperationType[ // Reserve the ordered storage for operation type memory before its entries are used.
                harmonyMemorySize, // Use the number of harmonies available for sampling or replacement.
                dimension]; // Use this size when allocating the corresponding dimension of the array.

        for (int row = 0; // Process the indexed range using row to select the current entry.
             row < harmonyMemorySize; // Keep this pass within the range ending at harmonyMemorySize.
             row++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the row index.
            harmonyMemory[row] = // Store this step's value in the selected entry of harmonyMemory.
                new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

            for (int coordinate = 0; // Index this pass using the number of decision coordinates as its boundary.
                 coordinate < dimension; // Keep this pass within the range ending at dimension.
                 coordinate++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the coordinate index.
                operationTypeMemory[row, coordinate] = // Store this step's value in the selected entry of operationTypeMemory.
                    ParameterSettingFreeHarmonySearchOperationType.RandomSelection; // Store the updated value for later work in this operation.
            } // Finish the current indexed update before advancing coordinate.
        } // Finish the current indexed update before advancing row.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<double[]>( // Create shared evaluation, stopping, and progress accounting for continuous vectors.
                Descriptor, // Supply Descriptor as input 1 to OptimizationContext<double[]>.
                problem, // Pass the problem definition to OptimizationContext<double[]>.
                solutionCloner, // Pass the solution snapshot policy to OptimizationContext<double[]>.
                stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<double[]>.
                options, // Pass the configured execution controls to OptimizationContext<double[]>.
                callback, // Pass the progress observer to OptimizationContext<double[]>.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        ParameterSettingFreeHarmonySearchState state = // Compute the current algorithm state once for the operations that follow.
            BuildState( // Compute the current algorithm state using the operation and inputs below.
                iteration: 0, // Supply the iteration value explicitly at this interface boundary.
                phase: HarmonySearchPhase.Initialization, // Set the phase input explicitly for BuildState.
                stage: ParameterSettingFreeHarmonySearchStage.RandomTuning, // Set the stage input explicitly for BuildState.
                harmonyMemorySize, // Use the number of harmonies available for sampling or replacement.
                totalImprovisations: 0, // Set the total improvisations input explicitly for BuildState.
                rehearsalImprovisations, // Carry the computed rehearsal improvisations into BuildState.
                operationTypeMemory, // Carry the computed operation type memory into BuildState.
                fixedHmcr: // Set the fixed hmcr input explicitly for BuildState.
                    ParameterSettingFreeHarmonySearchParameters // Use the parameter-setting-free harmony search configuration for this operation.
                        .RehearsalHarmonyMemoryConsiderationRate, // Read or invoke the rehearsal harmony memory consideration rate member on the value produced above.
                fixedPar: // Set the fixed par input explicitly for BuildState.
                    ParameterSettingFreeHarmonySearchParameters // Use the parameter-setting-free harmony search configuration for this operation.
                        .RehearsalPitchAdjustmentRate, // Read or invoke the rehearsal pitch adjustment rate member on the value produced above.
                replacedWorstHarmony: false, // Set the replaced worst harmony input explicitly for BuildState.
                memoryBestFitness: null, // Set the memory best fitness input explicitly for BuildState.
                memoryWorstFitness: null); // Set the memory worst fitness input explicitly for BuildState.

        context.Start(state); // Publish the initial state before advancing the search.

        for (int row = 0; // Process the indexed range using row to select the current entry.
             row < harmonyMemorySize; // Keep this pass within the range ending at harmonyMemorySize.
             row++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the row index.
            searchSpace.Sample( // Sample an initial candidate using the configured representation and bounds.
                context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                harmonyMemory[row]); // Pass the selected entry from harmonyMemory to Sample.

            objectiveValues[row] = // Write the indexed entry from the objective coordinates into its indexed slot.
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    harmonyMemory[row], // Pass the selected entry from harmonyMemory to Evaluate.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            RequireFiniteObjective( // Check that the objective can participate in comparisons with finite values.
                objectiveValues[row]); // Pass the selected entry from objectiveValues to RequireFiniteObjective.

            StoppingDecision initializationStop = // Keep the initialization stop local to the operation that uses it below.
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            if (initializationStop.ShouldStop) // Honor the stopping decision from initialization before attempting a search update.
            { // Honor the current stop decision before attempting more search work.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    initializationStop, // Supply initializationStop as input 1 to Complete.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the termination handling within the positive stop branch.
        } // Finish the current indexed update before advancing row.

        double[] candidate = // Allocate storage for the candidate solution before filling its entries.
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        var candidateOperations = // Keep the candidate operations local to the operation that uses it below.
            new ParameterSettingFreeHarmonySearchOperationType[ // Reserve the ordered storage for candidate operations before its entries are used.
                dimension]; // Use this size when allocating the corresponding dimension of the array.

        double[] hmcr = // Keep the hmcr local to the operation that uses it below.
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        double[] par = // Keep the par local to the operation that uses it below.
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        for (int improvisation = 1; // Process the indexed range using improvisation to select the current entry.
             improvisation <= parameters.MaximumImprovisations; // Keep this pass within the range ending at parameters.MaximumImprovisations.
             improvisation++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the improvisation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            ParameterSettingFreeHarmonySearchStage stage = // Keep the stage local to the operation that uses it below.
                improvisation <= rehearsalImprovisations // Resolve stage using the condition that selects the appropriate value.
                    ? ParameterSettingFreeHarmonySearchStage.Rehearsal // Use this value when the preceding condition holds.
                    : ParameterSettingFreeHarmonySearchStage.Performance; // Use this alternative when the preceding condition fails.

            if (stage == // Apply the case that requires these values to match.
                ParameterSettingFreeHarmonySearchStage.Rehearsal) // Compare the preceding value against this reference.
            { // Keep the work that requires this condition separate from its alternative.
                Array.Fill( // Initialize the selected region with a uniform value.
                    hmcr, // Supply hmcr as input 1 to Fill.
                    ParameterSettingFreeHarmonySearchParameters // Use ParameterSettingFreeHarmonySearchParameters's rehearsal harmony memory consideration rate as an input to Fill.
                        .RehearsalHarmonyMemoryConsiderationRate); // Read or invoke the rehearsal harmony memory consideration rate member on the value produced above.

                Array.Fill( // Initialize the selected region with a uniform value.
                    par, // Supply par as input 1 to Fill.
                    ParameterSettingFreeHarmonySearchParameters // Use ParameterSettingFreeHarmonySearchParameters's rehearsal pitch adjustment rate as an input to Fill.
                        .RehearsalPitchAdjustmentRate); // Read or invoke the rehearsal pitch adjustment rate member on the value produced above.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                CalculateAdaptiveRates( // Perform the calculate adaptive rates operation before continuing with this path.
                    operationTypeMemory, // Supply operationTypeMemory as input 1 to CalculateAdaptiveRates.
                    hmcr, // Supply hmcr as input 2 to CalculateAdaptiveRates.
                    par); // Supply par as input 3 to CalculateAdaptiveRates.
            } // Finish the alternative path before continuing.

            int worstIndex = // Record the worst index for later lookup or update.
                FindWorstIndex( // Compute worst index from the inputs supplied in the following call.
                    objectiveValues, // Pass the objective coordinates to FindWorstIndex.
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                BuildState( // Use the result of BuildState to refresh the state.
                    iteration: improvisation - 1, // Supply the iteration value explicitly at this interface boundary.
                    phase: HarmonySearchPhase.Improvisation, // Set the phase input explicitly for BuildState.
                    stage, // Carry the computed stage into BuildState.
                    harmonyMemorySize, // Use the number of harmonies available for sampling or replacement.
                    totalImprovisations: improvisation - 1, // Set the total improvisations input explicitly for BuildState.
                    rehearsalImprovisations, // Carry the computed rehearsal improvisations into BuildState.
                    operationTypeMemory, // Carry the computed operation type memory into BuildState.
                    hmcr, // Carry the computed hmcr into BuildState.
                    par, // Carry the computed par into BuildState.
                    replacedWorstHarmony: false, // Set the replaced worst harmony input explicitly for BuildState.
                    memoryBestFitness: // Capture the indexed entry from the objective coordinates in the state snapshot.
                        objectiveValues[ // Resolve the indexed position before reading or writing this collection entry.
                            FindBestIndex( // Use the value computed by FindBestIndex as argument 1.
                                objectiveValues, // Pass the objective coordinates to FindBestIndex.
                                problem.Sense)], // Carry the problem's minimize or maximize direction into this operation.
                    memoryWorstFitness: // Capture the indexed entry from the objective coordinates in the state snapshot.
                        objectiveValues[worstIndex]); // Use the objective associated with the selected worst candidate.

            ImproviseHarmony( // Construct a new harmony from the configured memory and variation rules.
                harmonyMemory, // Supply harmonyMemory as input 1 to ImproviseHarmony.
                candidate, // Pass the candidate solution to ImproviseHarmony.
                candidateOperations, // Supply candidateOperations as input 3 to ImproviseHarmony.
                hmcr, // Supply hmcr as input 4 to ImproviseHarmony.
                par, // Supply par as input 5 to ImproviseHarmony.
                parameters.PitchAdjustmentBandwidthFractionOfRange, // Use the configured pitch adjustment bandwidth fraction of range for this operation.
                searchSpace, // Pass the search-space representation and bounds to ImproviseHarmony.
                context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

            double candidateObjective = // Compute the proposed candidate objective once for the operations that follow.
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    candidate, // Evaluate the proposed candidate through the run's accounting context.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            RequireFiniteObjective( // Check that the objective can participate in comparisons with finite values.
                candidateObjective); // Pass the proposed candidate objective to RequireFiniteObjective.

            worstIndex = // Refresh the worst index before downstream comparisons or updates.
                FindWorstIndex( // Use the result of FindWorstIndex to refresh the worst index.
                    objectiveValues, // Pass the objective coordinates to FindWorstIndex.
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            bool replacedWorst = // Keep the replaced worst local to the operation that uses it below.
                problem.Sense.IsBetter( // Compute replaced worst from the inputs supplied in the following call.
                    candidateObjective, // Pass the proposed candidate objective to IsBetter.
                    objectiveValues[worstIndex]); // Interpret the indexed entry from the objective coordinates in the comparison without recomputing it.

            if (replacedWorst) // Use the replaced worst flag to select this path.
            { // Keep the work that depends on this condition within the guarded path.
                candidate.AsSpan().CopyTo( // Supply the final input to CopyTo before using its outcome.
                    harmonyMemory[worstIndex]); // Write the copied values into this destination while preserving source order.

                objectiveValues[worstIndex] = // Write the indexed entry from the objective coordinates into its indexed slot.
                    candidateObjective; // Store the updated value for later work in this operation.

                for (int coordinate = 0; // Index this pass using the number of decision coordinates as its boundary.
                     coordinate < dimension; // Keep this pass within the range ending at dimension.
                     coordinate++) // Advance the traversal index only after processing the current entry.
                { // Process the current item selected by the coordinate index.
                    operationTypeMemory[worstIndex, coordinate] = // Store this step's value in the selected entry of operationTypeMemory.
                        candidateOperations[coordinate]; // Read the selected indexed value into the selected buffer entry.
                } // Finish the current indexed update before advancing coordinate.
            } // Rejoin the enclosing operation after handling this condition.

            int bestIndex = // Keep the best index available while comparing subsequent candidates.
                FindBestIndex( // Compute best index from the inputs supplied in the following call.
                    objectiveValues, // Pass the objective coordinates to FindBestIndex.
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            worstIndex = // Refresh the worst index before downstream comparisons or updates.
                FindWorstIndex( // Use the result of FindWorstIndex to refresh the worst index.
                    objectiveValues, // Pass the objective coordinates to FindWorstIndex.
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            if (stage == // Apply the case that requires these values to match.
                ParameterSettingFreeHarmonySearchStage.Performance) // Compare the preceding value against this reference.
            { // Keep the work that depends on this condition within the guarded path.
                CalculateAdaptiveRates( // Perform the calculate adaptive rates operation before continuing with this path.
                    operationTypeMemory, // Supply operationTypeMemory as input 1 to CalculateAdaptiveRates.
                    hmcr, // Supply hmcr as input 2 to CalculateAdaptiveRates.
                    par); // Supply par as input 3 to CalculateAdaptiveRates.
            } // Rejoin the enclosing operation after handling this condition.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                BuildState( // Use the result of BuildState to refresh the state.
                    iteration: improvisation, // Supply the iteration value explicitly at this interface boundary.
                    phase: HarmonySearchPhase.CompletedImprovisation, // Set the phase input explicitly for BuildState.
                    stage, // Carry the computed stage into BuildState.
                    harmonyMemorySize, // Use the number of harmonies available for sampling or replacement.
                    totalImprovisations: improvisation, // Set the total improvisations input explicitly for BuildState.
                    rehearsalImprovisations, // Carry the computed rehearsal improvisations into BuildState.
                    operationTypeMemory, // Carry the computed operation type memory into BuildState.
                    hmcr, // Carry the computed hmcr into BuildState.
                    par, // Carry the computed par into BuildState.
                    replacedWorstHarmony: replacedWorst, // Set the replaced worst harmony input explicitly for BuildState.
                    memoryBestFitness: // Capture the indexed entry from the objective coordinates in the state snapshot.
                        objectiveValues[bestIndex], // Use the objective associated with the selected best candidate.
                    memoryWorstFitness: // Capture the indexed entry from the objective coordinates in the state snapshot.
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
                "MaximumParameterSettingFreeHarmonySearchImprovisations", // Supply the literal text used by Stop on this path.
                "The configured Parameter-Setting-Free Harmony Search improvisation limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static void CalculateAdaptiveRates( // Perform calculate adaptive rates using the supplied inputs.
        ParameterSettingFreeHarmonySearchOperationType[,] operationTypeMemory, // Receive the operation type memory through the ParameterSettingFreeHarmonySearchOperationType[,] contract.
        Span<double> hmcr, // Receive the hmcr through the Span<double> contract.
        Span<double> par) // Receive the par through the Span<double> contract.
    { // Perform this calculation using local intermediate values.
        int rows = // Keep the rows local to the operation that uses it below.
            operationTypeMemory.GetLength(0); // Use the result of GetLength as the rows for subsequent work.

        int dimension = // Compute the number of decision coordinates once for the operations that follow.
            operationTypeMemory.GetLength(1); // Compute the number of decision coordinates using the operation and inputs below.

        for (int coordinate = 0; // Index this pass using the number of decision coordinates as its boundary.
             coordinate < dimension; // Keep this pass within the range ending at dimension.
             coordinate++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the coordinate index.
            int memoryCount = 0; // Track the memory count separately from the candidate data.
            int pitchCount = 0; // Track the pitch count separately from the candidate data.

            for (int row = 0; // Process the indexed range using row to select the current entry.
                 row < rows; // Keep this pass within the range ending at rows.
                 row++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the row index.
                switch (operationTypeMemory[row, coordinate]) // Select the case or result associated with the current selector value.
                { // Dispatch the work using the requested mode or representation.
                    case ParameterSettingFreeHarmonySearchOperationType.MemoryConsideration: // Select this branch when the selector matches the specified value.
                        memoryCount++; // Advance the memory count before processing the next candidate.
                        break; // Leave this selector case before resuming the surrounding operation.

                    case ParameterSettingFreeHarmonySearchOperationType.PitchAdjustment: // Select this branch when the selector matches the specified value.
                        pitchCount++; // Advance the pitch count before processing the next candidate.
                        break; // Leave this selector case before resuming the surrounding operation.
                } // Rejoin the common path after the selected case finishes.
            } // Finish the current indexed update before advancing row.

            int memoryOrPitch = // Keep the memory or pitch local to the operation that uses it below.
                memoryCount + // Include the memory count in the accumulated sum.
                pitchCount; // Include the pitch count in the accumulated sum.

            hmcr[coordinate] = // Store this step's value in the selected entry of hmcr.
                (double)memoryOrPitch / // Use this value as the numerator.
                rows; // Use this denominator to scale the numerator.

            // The paper's PAR denominator is count(Memory or Pitch).
            // If that count is zero, HMCR is exactly zero and the pitch branch
            // is unreachable. PAR=0 is the platform's explicit defensive
            // completion of this otherwise undefined 0/0 corner case.
            par[coordinate] = // Store this step's value in the selected entry of par.
                memoryOrPitch == 0 // Select the next selected buffer entry through the condition below.
                    ? 0.0 // Use this value when the preceding condition holds.
                    : (double)pitchCount / // Use this alternative when the preceding condition fails.
                      memoryOrPitch; // Use this denominator to scale the numerator.
        } // Finish the current indexed update before advancing coordinate.
    } // Complete the calculation before returning to the surrounding algorithm.

    private static void ImproviseHarmony( // Construct a new harmony using the current memory and candidate-generation rules.
        double[][] harmonyMemory, // Receive the harmony memory through the double[][] contract.
        Span<double> destination, // Receive the destination through the Span<double> contract.
        Span<ParameterSettingFreeHarmonySearchOperationType> operations, // Receive the operations through the Span<ParameterSettingFreeHarmonySearchOperationType> contract.
        ReadOnlySpan<double> hmcr, // Receive the hmcr through the ReadOnlySpan<double> contract.
        ReadOnlySpan<double> par, // Receive the par through the ReadOnlySpan<double> contract.
        double bandwidthFraction, // Receive the bandwidth fraction through the double contract.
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
            double lower = // Read the lower bound from the relevant indexed position.
                lowerBounds[coordinate]; // Provide the initial value for the lower.

            double upper = // Read the upper bound from the relevant indexed position.
                upperBounds[coordinate]; // Provide the initial value for the upper.

            double value; // Reserve the local value for the value established below.

            if (random.NextDouble() < // Enter this case when the value reaches the lower side of the comparison boundary.
                hmcr[coordinate]) // Use this value on the right side of the range comparison.
            { // Keep the work that requires this condition separate from its alternative.
                int sourceHarmony = // Keep the source harmony local to the operation that uses it below.
                    random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                        harmonyMemory.Length); // Set the exclusive upper endpoint of the integer draw.

                value = // Refresh the value from the selected indexed value.
                    harmonyMemory[sourceHarmony][coordinate]; // Read the selected indexed value into the value.

                if (random.NextDouble() < // Enter this case when the value reaches the lower side of the comparison boundary.
                    par[coordinate]) // Use this value on the right side of the range comparison.
                { // Keep the work that requires this condition separate from its alternative.
                    double bandwidth = // Keep the bandwidth local to the operation that uses it below.
                        bandwidthFraction * // Use the bandwidth fraction as a factor in the product.
                        (upper - lower); // Use this value as a factor in the product.

                    value += // Accumulate this contribution in the value.
                        ((2.0 * random.NextDouble()) - 1.0) * // Use this value as a factor in the product.
                        bandwidth; // Use the bandwidth as a factor in the product.

                    operations[coordinate] = // Store this step's value in the selected entry of operations.
                        ParameterSettingFreeHarmonySearchOperationType.PitchAdjustment; // Store the updated value for later work in this operation.
                } // Finish the selected case before the common continuation.
                else // Select the alternative path when the preceding guard does not hold.
                { // Handle the complementary case after the preceding condition failed.
                    operations[coordinate] = // Store this step's value in the selected entry of operations.
                        ParameterSettingFreeHarmonySearchOperationType.MemoryConsideration; // Store the updated value for later work in this operation.
                } // Finish the alternative path before continuing.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                value = // Set the value for later work on this path.
                    lower + // Include the lower bound as an additive contribution.
                    (random.NextDouble() * // Include this value in the accumulated sum.
                     (upper - lower)); // Use this value as a factor in the product.

                operations[coordinate] = // Store this step's value in the selected entry of operations.
                    ParameterSettingFreeHarmonySearchOperationType.RandomSelection; // Store the updated value for later work in this operation.
            } // Finish the alternative path before continuing.

            if (!double.IsFinite(value)) // Guard against NaN or infinite values before subsequent numerical work.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Parameter-Setting-Free Harmony Search produced a non-finite coordinate."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Keep the validation failure inside the guard condition.

            destination[coordinate] = // Store this step's value in the selected entry of destination.
                value; // Store the updated value for later work in this operation.
        } // Finish the current indexed update before advancing coordinate.

        searchSpace.Clamp( // Project the proposed coordinates into the search space before using them.
            destination); // Project this proposed value into the permitted interval.
    } // Return control to the caller after ImproviseHarmony completes.

    private static ParameterSettingFreeHarmonySearchState BuildState( // Expose the result of build state through the ParameterSettingFreeHarmonySearchState contract.
        int iteration, // Use the current iteration index supplied by the caller.
        HarmonySearchPhase phase, // Receive the phase through the HarmonySearchPhase contract.
        ParameterSettingFreeHarmonySearchStage stage, // Receive the stage through the ParameterSettingFreeHarmonySearchStage contract.
        int harmonyMemorySize, // Use the caller's harmony memory size to scope this operation.
        int totalImprovisations, // Receive the total improvisations through the int contract.
        int rehearsalImprovisations, // Receive the rehearsal improvisations through the int contract.
        ParameterSettingFreeHarmonySearchOperationType[,] operationTypeMemory, // Receive the operation type memory through the ParameterSettingFreeHarmonySearchOperationType[,] contract.
        double fixedHmcr, // Receive the fixed hmcr through the double contract.
        double fixedPar, // Receive the fixed par through the double contract.
        bool replacedWorstHarmony, // Receive the replaced worst harmony through the bool contract.
        double? memoryBestFitness, // Receive the memory best fitness through the double? contract.
        double? memoryWorstFitness) // Receive the memory worst fitness through the double? contract.
    { // Prepare the local state needed to produce the result of BuildState.
        return BuildState( // Return the result of the operation configured by the following arguments.
            iteration, // Capture the current iteration index in the state snapshot.
            phase, // Carry the computed phase into BuildState.
            stage, // Carry the computed stage into BuildState.
            harmonyMemorySize, // Use the number of harmonies available for sampling or replacement.
            totalImprovisations, // Carry the computed total improvisations into BuildState.
            rehearsalImprovisations, // Carry the computed rehearsal improvisations into BuildState.
            operationTypeMemory, // Carry the computed operation type memory into BuildState.
            ReadOnlySpan<double>.Empty, // Read the empty value for BuildState.
            ReadOnlySpan<double>.Empty, // Read the empty value for BuildState.
            replacedWorstHarmony, // Carry the computed replaced worst harmony into BuildState.
            memoryBestFitness, // Carry the computed memory best fitness into BuildState.
            memoryWorstFitness, // Carry the computed memory worst fitness into BuildState.
            fixedHmcr, // Carry the computed fixed hmcr into BuildState.
            fixedPar); // Carry the computed fixed par into BuildState.
    } // End BuildState after resolving its result or failure path.

    private static ParameterSettingFreeHarmonySearchState BuildState( // Expose the result of build state through the ParameterSettingFreeHarmonySearchState contract.
        int iteration, // Use the current iteration index supplied by the caller.
        HarmonySearchPhase phase, // Receive the phase through the HarmonySearchPhase contract.
        ParameterSettingFreeHarmonySearchStage stage, // Receive the stage through the ParameterSettingFreeHarmonySearchStage contract.
        int harmonyMemorySize, // Use the caller's harmony memory size to scope this operation.
        int totalImprovisations, // Receive the total improvisations through the int contract.
        int rehearsalImprovisations, // Receive the rehearsal improvisations through the int contract.
        ParameterSettingFreeHarmonySearchOperationType[,] operationTypeMemory, // Receive the operation type memory through the ParameterSettingFreeHarmonySearchOperationType[,] contract.
        ReadOnlySpan<double> hmcr, // Receive the hmcr through the ReadOnlySpan<double> contract.
        ReadOnlySpan<double> par, // Receive the par through the ReadOnlySpan<double> contract.
        bool replacedWorstHarmony, // Receive the replaced worst harmony through the bool contract.
        double? memoryBestFitness, // Receive the memory best fitness through the double? contract.
        double? memoryWorstFitness, // Receive the memory worst fitness through the double? contract.
        double? fixedHmcr = null, // Receive the fixed hmcr through the double? contract.
        double? fixedPar = null) // Receive the fixed par through the double? contract.
    { // Prepare the local state needed to produce the result of BuildState.
        int randomCount = 0; // Track the random count separately from the candidate data.
        int memoryCount = 0; // Track the memory count separately from the candidate data.
        int pitchCount = 0; // Track the pitch count separately from the candidate data.

        foreach (ParameterSettingFreeHarmonySearchOperationType operation // Process each operation from the supplied sequence.
                 in operationTypeMemory) // Finish specifying the input sequence before processing its entries.
        { // Handle the current operation from the input sequence.
            switch (operation) // Select the case or result associated with the current selector value.
            { // Dispatch the work using the requested mode or representation.
                case ParameterSettingFreeHarmonySearchOperationType.RandomSelection: // Select this branch when the selector matches the specified value.
                    randomCount++; // Advance the random count before processing the next candidate.
                    break; // Leave this selector case before resuming the surrounding operation.

                case ParameterSettingFreeHarmonySearchOperationType.MemoryConsideration: // Select this branch when the selector matches the specified value.
                    memoryCount++; // Advance the memory count before processing the next candidate.
                    break; // Leave this selector case before resuming the surrounding operation.

                case ParameterSettingFreeHarmonySearchOperationType.PitchAdjustment: // Select this branch when the selector matches the specified value.
                    pitchCount++; // Advance the pitch count before processing the next candidate.
                    break; // Leave this selector case before resuming the surrounding operation.
            } // Rejoin the common path after the selected case finishes.
        } // Finish the current operation before advancing the sequence.

        double minimumHmcr = // Keep the minimum hmcr local to the operation that uses it below.
            fixedHmcr ?? // Provide the initial value for the minimum hmcr.
            (hmcr.Length == 0 // Supply the fallback when the preferred value is unavailable.
                ? 0.0 // Use this value when the preceding condition holds.
                : Minimum(hmcr)); // Use this alternative when the preceding condition fails.

        double maximumHmcr = // Keep the maximum hmcr local to the operation that uses it below.
            fixedHmcr ?? // Provide the initial value for the maximum hmcr.
            (hmcr.Length == 0 // Supply the fallback when the preferred value is unavailable.
                ? 0.0 // Use this value when the preceding condition holds.
                : Maximum(hmcr)); // Use this alternative when the preceding condition fails.

        double minimumPar = // Keep the minimum par local to the operation that uses it below.
            fixedPar ?? // Provide the initial value for the minimum par.
            (par.Length == 0 // Supply the fallback when the preferred value is unavailable.
                ? 0.0 // Use this value when the preceding condition holds.
                : Minimum(par)); // Use this alternative when the preceding condition fails.

        double maximumPar = // Keep the maximum par local to the operation that uses it below.
            fixedPar ?? // Provide the initial value for the maximum par.
            (par.Length == 0 // Supply the fallback when the preferred value is unavailable.
                ? 0.0 // Use this value when the preceding condition holds.
                : Maximum(par)); // Use this alternative when the preceding condition fails.

        return new ParameterSettingFreeHarmonySearchState( // Package this path's result using ParameterSettingFreeHarmonySearchState.
            Iteration: iteration, // Capture the current iteration index in the state snapshot.
            Phase: phase, // Set the phase input explicitly for ParameterSettingFreeHarmonySearchState.
            Stage: stage, // Set the stage input explicitly for ParameterSettingFreeHarmonySearchState.
            HarmonyMemorySize: harmonyMemorySize, // Set the harmony memory size input explicitly for ParameterSettingFreeHarmonySearchState.
            TotalImprovisations: totalImprovisations, // Set the total improvisations input explicitly for ParameterSettingFreeHarmonySearchState.
            RehearsalImprovisations: rehearsalImprovisations, // Set the rehearsal improvisations input explicitly for ParameterSettingFreeHarmonySearchState.
            RandomOperationCount: randomCount, // Set the random operation count input explicitly for ParameterSettingFreeHarmonySearchState.
            MemoryOperationCount: memoryCount, // Set the memory operation count input explicitly for ParameterSettingFreeHarmonySearchState.
            PitchOperationCount: pitchCount, // Set the pitch operation count input explicitly for ParameterSettingFreeHarmonySearchState.
            MinimumHarmonyMemoryConsiderationRate: minimumHmcr, // Set the minimum harmony memory consideration rate input explicitly for ParameterSettingFreeHarmonySearchState.
            MaximumHarmonyMemoryConsiderationRate: maximumHmcr, // Set the maximum harmony memory consideration rate input explicitly for ParameterSettingFreeHarmonySearchState.
            MinimumPitchAdjustmentRate: minimumPar, // Set the minimum pitch adjustment rate input explicitly for ParameterSettingFreeHarmonySearchState.
            MaximumPitchAdjustmentRate: maximumPar, // Set the maximum pitch adjustment rate input explicitly for ParameterSettingFreeHarmonySearchState.
            ReplacedWorstHarmony: replacedWorstHarmony, // Set the replaced worst harmony input explicitly for ParameterSettingFreeHarmonySearchState.
            MemoryBestFitness: memoryBestFitness, // Set the memory best fitness input explicitly for ParameterSettingFreeHarmonySearchState.
            MemoryWorstFitness: memoryWorstFitness); // Set the memory worst fitness input explicitly for ParameterSettingFreeHarmonySearchState.
    } // End BuildState after resolving its result or failure path.

    private static double Minimum( // Expose the result of minimum through the double contract.
        ReadOnlySpan<double> values) // Use the coordinate values supplied by the caller.
    { // Prepare the local state needed to produce the result of Minimum.
        double result = // Keep the result local to the operation that uses it below.
            values[0]; // Provide the initial value for the result.

        for (int i = 1; // Process the indexed range using i to select the current entry.
             i < values.Length; // Keep this pass within the range ending at values.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            result = // Replace the result with the value returned by Min.
                Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                    result, // Use this as the first value in the min comparison.
                    values[i]); // Compare against this second value before choosing the min.
        } // Finish the current indexed update before advancing i.

        return result; // Pass the resulting result back to the caller.
    } // End Minimum after resolving its result or failure path.

    private static double Maximum( // Expose the result of maximum through the double contract.
        ReadOnlySpan<double> values) // Use the coordinate values supplied by the caller.
    { // Prepare the local state needed to produce the result of Maximum.
        double result = // Keep the result local to the operation that uses it below.
            values[0]; // Provide the initial value for the result.

        for (int i = 1; // Process the indexed range using i to select the current entry.
             i < values.Length; // Keep this pass within the range ending at values.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            result = // Replace the result with the value returned by Max.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    result, // Use this as the first value in the max comparison.
                    values[i]); // Compare against this second value before choosing the max.
        } // Finish the current indexed update before advancing i.

        return result; // Pass the resulting result back to the caller.
    } // End Maximum after resolving its result or failure path.

    private static int FindBestIndex( // Locate the candidate with the best score under the requested objective direction.
        ReadOnlySpan<double> objectiveValues, // Use the objective coordinates supplied by the caller.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of FindBestIndex.
        int bestIndex = 0; // Keep the best index available while comparing subsequent candidates.

        for (int i = 1; // Process the indexed range using i to select the current entry.
             i < objectiveValues.Length; // Keep this pass within the range ending at objectiveValues.Length.
             i++) // Advance the traversal index only after processing the current entry.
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

        for (int i = 1; // Process the indexed range using i to select the current entry.
             i < objectiveValues.Length; // Keep this pass within the range ending at objectiveValues.Length.
             i++) // Advance the traversal index only after processing the current entry.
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

    private static void RequireFiniteObjective( // Guard objective processing against NaN and infinite scores.
        double objective) // Use the objective value supplied by the caller.
    { // Limit intermediate state for RequireFiniteObjective to the current operation.
        if (!double.IsFinite(objective)) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Parameter-Setting-Free Harmony Search requires finite objective values."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.
    } // Return control to the caller after RequireFiniteObjective completes.
} // End the scope of the members that make up ParameterSettingFreeHarmonySearchOptimizer.
