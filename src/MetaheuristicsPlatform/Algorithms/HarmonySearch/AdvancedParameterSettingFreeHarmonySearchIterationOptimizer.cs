using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Iteration-dependent Advanced Parameter-Setting-Free Harmony Search
/// following Jeong, Park, Geem and Sim (2020).
/// </summary>
/// <remarks>
/// This public identity implements only the paper's iteration PSF scheme:
/// HMCR follows Equation (5), PAR follows Equation (8), and no Operation
/// Type Matrix is used. The paper's object-dependent HMCR/bandwidth scheme
/// is deliberately reserved for a separate public identity.
/// </remarks>
public sealed class AdvancedParameterSettingFreeHarmonySearchIterationOptimizer : // Keep the state and operations for AdvancedParameterSettingFreeHarmonySearchIterationOptimizer together.
    IMetaheuristic< // Supply the type arguments used by IMetaheuristic.
        double[], // Bind IMetaheuristic's generic slot 1 to double[].
        AdvancedParameterSettingFreeHarmonySearchIterationParameters> // Bind IMetaheuristic's generic slot 2 to AdvancedParameterSettingFreeHarmonySearchIterationParameters.
{ // Keep the implementation and owned state for AdvancedParameterSettingFreeHarmonySearchIterationOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = // Set the id for later work on this path.
                MetaheuristicAlgorithmIds // Use this value for the id update.
                    .AdvancedParameterSettingFreeHarmonySearchIteration, // Read or invoke the advanced parameter setting free harmony search iteration member on the value produced above.
            Name = // Set the constructed object's name before using it.
                "Advanced Parameter-Setting-Free Harmony Search - Iteration Scheme", // Use this value for the name update.
            Acronym = "APSF-HS-I", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Other, // Set the constructed object's families before using it.
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.MemoryBased | // Advertise the algorithm's use of retained search history.
                MetaheuristicMechanism.Adaptive, // Include this flag alongside the other capabilities described by the mask.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
            [ // Provide the following sequence in the order expected by its consumer.
                HarmonySearchReferences // Include this entry in the order expected by the collection's consumer.
                    .JeongParkGeemSim2020AdvancedParameterSettingFree // Read or invoke the jeong park geem sim2020 advanced parameter setting free member on the value produced above.
            ] // Complete the sequence before passing its elements to the next operation.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public AdvancedParameterSettingFreeHarmonySearchIterationParameters // Expose the default configuration separately from the active run.
        CreateDefaultParameters() => // Expose the result of create default parameters through the AdvancedParameterSettingFreeHarmonySearchIterationParameters contract.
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
        AdvancedParameterSettingFreeHarmonySearchIterationParameters parameters, // Algorithm-specific configuration for this run.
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
                "Iteration Advanced PSF-HS requires ISpanContinuousOptimizationProblem."); // Supply this fixed value at argument 1 of NotSupportedException.
        } // Continue into the operation only when the guard permits it.

        IBoundedContinuousSearchSpace searchSpace = // Keep the search space local to the operation that uses it below.
            continuousProblem.SearchSpace; // Read the current search space into the local search space.

        int dimension = // Resolve the number of coordinates before allocating or traversing candidate storage.
            searchSpace.Dimension; // Read the current dimension into the local dimension.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Iteration Advanced PSF-HS requires a positive dimension."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        ValidateFinitePositiveSpans( // Check the preconditions enforced by ValidateFinitePositiveSpans before continuing.
            searchSpace); // Pass the search-space representation and bounds to ValidateFinitePositiveSpans.

        int harmonyMemorySize = // Keep the harmony memory size local to the operation that uses it below.
            parameters.HarmonyMemorySize; // Read the current harmony memory size into the local harmony memory size.

        double[][] harmonyMemory = // Keep the harmony memory local to the operation that uses it below.
            new double[harmonyMemorySize][]; // Reserve the ordered storage for harmony memory before its entries are used.

        double[] objectiveValues = // Allocate storage for the objective coordinates before filling its entries.
            new double[harmonyMemorySize]; // Allocate the array that will hold the objective coordinates.

        for (int row = 0; // Process the indexed range using row to select the current entry.
             row < harmonyMemorySize; // Keep this pass within the range ending at harmonyMemorySize.
             row++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the row index.
            harmonyMemory[row] = // Store this step's value in the selected entry of harmonyMemory.
                new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.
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

        GetBandwidthRange( // Perform the get bandwidth range operation before continuing with this path.
            searchSpace, // Pass the search-space representation and bounds to GetBandwidthRange.
            parameters.PitchAdjustmentBandwidthFractionOfRange, // Use the configured pitch adjustment bandwidth fraction of range for this operation.
            out double minimumBandwidth, // Receive the minimum bandwidth produced by GetBandwidthRange in this scope.
            out double maximumBandwidth); // Receive the maximum bandwidth produced by GetBandwidthRange in this scope.

        AdvancedParameterSettingFreeHarmonySearchIterationState state = // Keep the state local to the operation that uses it below.
            new( // Construct the value that holds the current algorithm state.
                Iteration: 0, // Supply the iteration value explicitly at this interface boundary.
                Phase: HarmonySearchPhase.Initialization, // Set the phase input explicitly for the target-typed constructor.
                HarmonyMemorySize: harmonyMemorySize, // Set the harmony memory size input explicitly for the target-typed constructor.
                TotalImprovisations: 0, // Set the total improvisations input explicitly for the target-typed constructor.
                HarmonyMemoryConsiderationRate: 0.0, // Set the harmony memory consideration rate input explicitly for the target-typed constructor.
                PitchAdjustmentRate: 0.0, // Set the pitch adjustment rate input explicitly for the target-typed constructor.
                MinimumPitchAdjustmentBandwidth: minimumBandwidth, // Set the minimum pitch adjustment bandwidth input explicitly for the target-typed constructor.
                MaximumPitchAdjustmentBandwidth: maximumBandwidth, // Set the maximum pitch adjustment bandwidth input explicitly for the target-typed constructor.
                ReplacedWorstHarmony: false, // Set the replaced worst harmony input explicitly for the target-typed constructor.
                MemoryBestFitness: null, // Set the memory best fitness input explicitly for the target-typed constructor.
                MemoryWorstFitness: null); // Set the memory worst fitness input explicitly for the target-typed constructor.

        context.Start( // Publish the initial state before recording iteration progress.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.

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

        for (int improvisation = 1; // Process the indexed range using improvisation to select the current entry.
             improvisation <= parameters.MaximumImprovisations; // Keep this pass within the range ending at parameters.MaximumImprovisations.
             improvisation++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the improvisation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            double hmcr = // Keep the hmcr local to the operation that uses it below.
                parameters.GetHarmonyMemoryConsiderationRate( // Compute hmcr from the inputs supplied in the following call.
                    improvisation, // Supply improvisation as input 1 to GetHarmonyMemoryConsiderationRate.
                    dimension); // Pass the number of decision coordinates to GetHarmonyMemoryConsiderationRate.

            double par = // Keep the par local to the operation that uses it below.
                AdvancedParameterSettingFreeHarmonySearchIterationParameters // Use the result of GetPitchAdjustmentRate as the par for subsequent work.
                    .GetPitchAdjustmentRate( // Read or invoke the get pitch adjustment rate member on the value produced above.
                        hmcr, // Supply hmcr as input 1 to GetPitchAdjustmentRate.
                        dimension); // Pass the number of decision coordinates to GetPitchAdjustmentRate.

            int bestIndex = // Keep the best index available while comparing subsequent candidates.
                FindBestIndex( // Compute best index from the inputs supplied in the following call.
                    objectiveValues, // Pass the objective coordinates to FindBestIndex.
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            int worstIndex = // Record the worst index for later lookup or update.
                FindWorstIndex( // Compute worst index from the inputs supplied in the following call.
                    objectiveValues, // Pass the objective coordinates to FindWorstIndex.
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new AdvancedParameterSettingFreeHarmonySearchIterationState( // Use this value for the state update.
                    Iteration: improvisation - 1, // Supply the iteration value explicitly at this interface boundary.
                    Phase: HarmonySearchPhase.Improvisation, // Set the phase input explicitly for AdvancedParameterSettingFreeHarmonySearchIterationState.
                    HarmonyMemorySize: harmonyMemorySize, // Set the harmony memory size input explicitly for AdvancedParameterSettingFreeHarmonySearchIterationState.
                    TotalImprovisations: improvisation - 1, // Set the total improvisations input explicitly for AdvancedParameterSettingFreeHarmonySearchIterationState.
                    HarmonyMemoryConsiderationRate: hmcr, // Set the harmony memory consideration rate input explicitly for AdvancedParameterSettingFreeHarmonySearchIterationState.
                    PitchAdjustmentRate: par, // Set the pitch adjustment rate input explicitly for AdvancedParameterSettingFreeHarmonySearchIterationState.
                    MinimumPitchAdjustmentBandwidth: minimumBandwidth, // Set the minimum pitch adjustment bandwidth input explicitly for AdvancedParameterSettingFreeHarmonySearchIterationState.
                    MaximumPitchAdjustmentBandwidth: maximumBandwidth, // Set the maximum pitch adjustment bandwidth input explicitly for AdvancedParameterSettingFreeHarmonySearchIterationState.
                    ReplacedWorstHarmony: false, // Set the replaced worst harmony input explicitly for AdvancedParameterSettingFreeHarmonySearchIterationState.
                    MemoryBestFitness: objectiveValues[bestIndex], // Capture the indexed entry from the objective coordinates in the state snapshot.
                    MemoryWorstFitness: objectiveValues[worstIndex]); // Capture the indexed entry from the objective coordinates in the state snapshot.

            ImproviseHarmony( // Construct a new harmony from the configured memory and variation rules.
                harmonyMemory, // Supply harmonyMemory as input 1 to ImproviseHarmony.
                candidate, // Pass the candidate solution to ImproviseHarmony.
                hmcr, // Supply hmcr as input 3 to ImproviseHarmony.
                par, // Supply par as input 4 to ImproviseHarmony.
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
            } // Rejoin the enclosing operation after handling this condition.

            bestIndex = // Refresh the best index before downstream comparisons or updates.
                FindBestIndex( // Use the result of FindBestIndex to refresh the best index.
                    objectiveValues, // Pass the objective coordinates to FindBestIndex.
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            worstIndex = // Refresh the worst index before downstream comparisons or updates.
                FindWorstIndex( // Use the result of FindWorstIndex to refresh the worst index.
                    objectiveValues, // Pass the objective coordinates to FindWorstIndex.
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new AdvancedParameterSettingFreeHarmonySearchIterationState( // Use this value for the state update.
                    Iteration: improvisation, // Supply the iteration value explicitly at this interface boundary.
                    Phase: HarmonySearchPhase.CompletedImprovisation, // Set the phase input explicitly for AdvancedParameterSettingFreeHarmonySearchIterationState.
                    HarmonyMemorySize: harmonyMemorySize, // Set the harmony memory size input explicitly for AdvancedParameterSettingFreeHarmonySearchIterationState.
                    TotalImprovisations: improvisation, // Set the total improvisations input explicitly for AdvancedParameterSettingFreeHarmonySearchIterationState.
                    HarmonyMemoryConsiderationRate: hmcr, // Set the harmony memory consideration rate input explicitly for AdvancedParameterSettingFreeHarmonySearchIterationState.
                    PitchAdjustmentRate: par, // Set the pitch adjustment rate input explicitly for AdvancedParameterSettingFreeHarmonySearchIterationState.
                    MinimumPitchAdjustmentBandwidth: minimumBandwidth, // Set the minimum pitch adjustment bandwidth input explicitly for AdvancedParameterSettingFreeHarmonySearchIterationState.
                    MaximumPitchAdjustmentBandwidth: maximumBandwidth, // Set the maximum pitch adjustment bandwidth input explicitly for AdvancedParameterSettingFreeHarmonySearchIterationState.
                    ReplacedWorstHarmony: replacedWorst, // Set the replaced worst harmony input explicitly for AdvancedParameterSettingFreeHarmonySearchIterationState.
                    MemoryBestFitness: objectiveValues[bestIndex], // Capture the indexed entry from the objective coordinates in the state snapshot.
                    MemoryWorstFitness: objectiveValues[worstIndex]); // Capture the indexed entry from the objective coordinates in the state snapshot.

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
                "MaximumAdvancedParameterSettingFreeHarmonySearchIterationImprovisations", // Supply the literal text used by Stop on this path.
                "The configured iteration Advanced PSF-HS improvisation limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static void ImproviseHarmony( // Construct a new harmony using the current memory and candidate-generation rules.
        double[][] harmonyMemory, // Receive the harmony memory through the double[][] contract.
        Span<double> destination, // Receive the destination through the Span<double> contract.
        double hmcr, // Receive the hmcr through the double contract.
        double par, // Receive the par through the double contract.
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
                hmcr) // Use the hmcr on the right side of the range comparison.
            { // Keep the work that requires this condition separate from its alternative.
                int sourceHarmony = // Keep the source harmony local to the operation that uses it below.
                    random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                        harmonyMemory.Length); // Set the exclusive upper endpoint of the integer draw.

                value = // Refresh the value from the selected indexed value.
                    harmonyMemory[sourceHarmony][coordinate]; // Read the selected indexed value into the value.

                if (random.NextDouble() < // Enter this case when the value reaches the lower side of the comparison boundary.
                    par) // Use the par on the right side of the range comparison.
                { // Keep the work that depends on this condition within the guarded path.
                    double bandwidth = // Keep the bandwidth local to the operation that uses it below.
                        bandwidthFraction * // Use the bandwidth fraction as a factor in the product.
                        (upper - lower); // Use this value as a factor in the product.

                    value += // Accumulate this contribution in the value.
                        ((2.0 * random.NextDouble()) - 1.0) * // Use this value as a factor in the product.
                        bandwidth; // Use the bandwidth as a factor in the product.
                } // Rejoin the enclosing operation after handling this condition.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                value = // Set the value for later work on this path.
                    lower + // Include the lower bound as an additive contribution.
                    (random.NextDouble() * // Include this value in the accumulated sum.
                     (upper - lower)); // Use this value as a factor in the product.
            } // Finish the alternative path before continuing.

            if (!double.IsFinite(value)) // Guard against NaN or infinite values before subsequent numerical work.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Iteration Advanced PSF-HS produced a non-finite coordinate."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Keep the validation failure inside the guard condition.

            destination[coordinate] = // Store this step's value in the selected entry of destination.
                value; // Store the updated value for later work in this operation.
        } // Finish the current indexed update before advancing coordinate.

        searchSpace.Clamp( // Project the proposed coordinates into the search space before using them.
            destination); // Project this proposed value into the permitted interval.
    } // Return control to the caller after ImproviseHarmony completes.

    private static void ValidateFinitePositiveSpans( // Check the supplied state or options before letting downstream operations use them.
        IBoundedContinuousSearchSpace searchSpace) // Use the bounds and dimension from the supplied continuous representation.
    { // Check the preconditions handled by ValidateFinitePositiveSpans.
        ReadOnlySpan<double> lower = // Read the lower endpoints through a non-owning view of the configured bounds.
            searchSpace.LowerBounds; // Read the current lower bounds into the local lower.

        ReadOnlySpan<double> upper = // Read the upper endpoints through a non-owning view of the configured bounds.
            searchSpace.UpperBounds; // Read the current upper bounds into the local upper.

        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < lower.Length; // Keep this pass within the range ending at lower.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            double span = // Keep the span local to the operation that uses it below.
                upper[i] - // Use the indexed entry from the upper bound as the starting value of the difference.
                lower[i]; // Use the indexed entry from the lower bound as the reference being subtracted.

            if (!double.IsFinite(span) || // Reject the invalid input or state before the remaining operation can use it.
                span <= 0.0) // Allow this final alternative to satisfy the branch condition.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Iteration Advanced PSF-HS requires finite positive coordinate spans."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Keep the validation failure inside the guard condition.
        } // Finish the current indexed update before advancing i.
    } // Return normally once the applicable validation checks have passed.

    private static void GetBandwidthRange( // Perform get bandwidth range using the supplied inputs.
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        double bandwidthFraction, // Receive the bandwidth fraction through the double contract.
        out double minimum, // Return the minimum through this output parameter.
        out double maximum) // Return the maximum through this output parameter.
    { // Resolve the requested value from the available inputs and state.
        ReadOnlySpan<double> lower = // Read the lower endpoints through a non-owning view of the configured bounds.
            searchSpace.LowerBounds; // Read the current lower bounds into the local lower.

        ReadOnlySpan<double> upper = // Read the upper endpoints through a non-owning view of the configured bounds.
            searchSpace.UpperBounds; // Read the current upper bounds into the local upper.

        minimum = // Set the minimum for later work on this path.
            double.PositiveInfinity; // Use this value for the minimum update.

        maximum = // Set the maximum for later work on this path.
            double.NegativeInfinity; // Use this value for the maximum update.

        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < lower.Length; // Keep this pass within the range ending at lower.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            double bandwidth = // Keep the bandwidth local to the operation that uses it below.
                bandwidthFraction * // Use the bandwidth fraction as a factor in the product.
                (upper[i] - lower[i]); // Use this value as a factor in the product.

            minimum = // Replace the minimum with the value returned by Min.
                Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                    minimum, // Use this as the first value in the min comparison.
                    bandwidth); // Compare against this second value before choosing the min.

            maximum = // Replace the maximum with the value returned by Max.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    maximum, // Use this as the first value in the max comparison.
                    bandwidth); // Compare against this second value before choosing the max.
        } // Finish the current indexed update before advancing i.
    } // End the lookup after resolving the requested value or its failure path.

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
                "Iteration Advanced PSF-HS requires finite objective values."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.
    } // Return control to the caller after RequireFiniteObjective completes.
} // End the scope of the members that make up AdvancedParameterSettingFreeHarmonySearchIterationOptimizer.
