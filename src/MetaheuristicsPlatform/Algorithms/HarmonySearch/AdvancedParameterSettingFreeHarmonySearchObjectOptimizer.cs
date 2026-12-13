using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Object-dependent Advanced Parameter-Setting-Free Harmony Search
/// following Jeong, Park, Geem and Sim (2020).
/// </summary>
/// <remarks>
/// This identity implements Equations (7), (8) and the adaptive bandwidth
/// Equation (9). It is intentionally minimization-only because Equation (7)
/// is published for finding the global minimum.
/// </remarks>
public sealed class AdvancedParameterSettingFreeHarmonySearchObjectOptimizer : // Keep the state and operations for AdvancedParameterSettingFreeHarmonySearchObjectOptimizer together.
    IMetaheuristic< // Supply the type arguments used by IMetaheuristic.
        double[], // Bind IMetaheuristic's generic slot 1 to double[].
        AdvancedParameterSettingFreeHarmonySearchObjectParameters> // Bind IMetaheuristic's generic slot 2 to AdvancedParameterSettingFreeHarmonySearchObjectParameters.
{ // Keep the implementation and owned state for AdvancedParameterSettingFreeHarmonySearchObjectOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = // Set the id for later work on this path.
                MetaheuristicAlgorithmIds // Use this value for the id update.
                    .AdvancedParameterSettingFreeHarmonySearchObject, // Read or invoke the advanced parameter setting free harmony search object member on the value produced above.
            Name = // Set the constructed object's name before using it.
                "Advanced Parameter-Setting-Free Harmony Search - Object Scheme", // Use this value for the name update.
            Acronym = "APSF-HS-O", // Set the constructed object's acronym before using it.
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
    public AdvancedParameterSettingFreeHarmonySearchObjectParameters // Expose the default configuration separately from the active run.
        CreateDefaultParameters() => // Expose the result of create default parameters through the AdvancedParameterSettingFreeHarmonySearchObjectParameters contract.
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
        AdvancedParameterSettingFreeHarmonySearchObjectParameters parameters, // Algorithm-specific configuration for this run.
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

        if (problem.Sense != // Reject the invalid input or state before the remaining operation can use it.
            OptimizationSense.Minimize) // Compare the preceding value against this reference.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new NotSupportedException( // Reject an operation outside the contract supported by this implementation.
                "The published Object PSF-HS Equation (7) is minimization-only."); // Supply this fixed value at argument 1 of NotSupportedException.
        } // Continue into the operation only when the guard permits it.

        if (problem is not ISpanContinuousOptimizationProblem continuousProblem) // Require the bounded continuous span contract before using its representation-specific path.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new NotSupportedException( // Reject an operation outside the contract supported by this implementation.
                "Object Advanced PSF-HS requires ISpanContinuousOptimizationProblem."); // Supply this fixed value at argument 1 of NotSupportedException.
        } // Continue into the operation only when the guard permits it.

        IBoundedContinuousSearchSpace searchSpace = // Keep the search space local to the operation that uses it below.
            continuousProblem.SearchSpace; // Read the current search space into the local search space.

        int dimension = // Resolve the number of coordinates before allocating or traversing candidate storage.
            searchSpace.Dimension; // Read the current dimension into the local dimension.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Object Advanced PSF-HS requires positive dimension."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        ValidateFinitePositiveSpans( // Check the preconditions enforced by ValidateFinitePositiveSpans before continuing.
            searchSpace); // Pass the search-space representation and bounds to ValidateFinitePositiveSpans.

        int hms = // Keep the hms local to the operation that uses it below.
            parameters.HarmonyMemorySize; // Read the current harmony memory size into the local hms.

        double[][] harmonyMemory = // Keep the harmony memory local to the operation that uses it below.
            new double[hms][]; // Reserve the ordered storage for harmony memory before its entries are used.

        double[] objectiveValues = // Allocate storage for the objective coordinates before filling its entries.
            new double[hms]; // Allocate the array that will hold the objective coordinates.

        for (int row = 0; // Process the indexed range using row to select the current entry.
             row < hms; // Keep this pass within the range ending at hms.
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

        double bandwidthFraction = // Keep the bandwidth fraction local to the operation that uses it below.
            parameters.InitialPitchAdjustmentBandwidthFractionOfRange; // Read the current initial pitch adjustment bandwidth fraction of range into the local bandwidth fraction.

        AdvancedParameterSettingFreeHarmonySearchObjectState state = // Compute the current algorithm state once for the operations that follow.
            BuildState( // Compute the current algorithm state using the operation and inputs below.
                iteration: 0, // Supply the iteration value explicitly at this interface boundary.
                phase: HarmonySearchPhase.Initialization, // Set the phase input explicitly for BuildState.
                isRehearsal: true, // Set the is rehearsal input explicitly for BuildState.
                hms, // Carry the computed hms into BuildState.
                totalImprovisations: 0, // Set the total improvisations input explicitly for BuildState.
                completedBandwidthBlocks: 0, // Set the completed bandwidth blocks input explicitly for BuildState.
                parameters.TargetObjective, // Use the configured target objective for this operation.
                hmcr: parameters.RehearsalHarmonyMemoryConsiderationRate, // Use the configured rehearsal harmony memory consideration rate for this operation.
                par: parameters.RehearsalPitchAdjustmentRate, // Use the configured rehearsal pitch adjustment rate for this operation.
                mean: double.NaN, // Set the mean input explicitly for BuildState.
                lossStart: null, // Set the loss start input explicitly for BuildState.
                bandwidthFraction, // Carry the computed bandwidth fraction into BuildState.
                replacedWorst: false, // Set the replaced worst input explicitly for BuildState.
                best: null, // Set the best input explicitly for BuildState.
                worst: null); // Set the worst input explicitly for BuildState.

        context.Start( // Publish the initial state before recording iteration progress.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.

        for (int row = 0; // Process the indexed range using row to select the current entry.
             row < hms; // Keep this pass within the range ending at hms.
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

            int bestIndex = // Keep the best index available while comparing subsequent candidates.
                FindBestIndex( // Compute best index from the inputs supplied in the following call.
                    objectiveValues.AsSpan(0, row + 1)); // Use the value computed by AsSpan as an input to FindBestIndex.

            if (objectiveValues[bestIndex] <= // Enter this case when the value reaches the lower side of the comparison boundary.
                parameters.TargetObjective) // Use this value on the right side of the range comparison.
            { // Resolve this case immediately instead of running the rest of the operation.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                        "AdvancedParameterSettingFreeHarmonySearchObjectTarget", // Supply the literal text used by Stop on this path.
                        "Object PSF-HS reached its target objective during initialization."), // Supply the literal text used by Stop on this path.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Continue into the remaining work only when this early-return condition does not hold.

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

        // Paper: perform HMS improvisations with fixed HMCR/PAR before Loss_start.
        int totalImprovisations = 0; // Keep the total improvisations local to the operation that uses it below.

        for (int rehearsal = 1; // Process the indexed range using rehearsal to select the current entry.
             rehearsal <= hms && // Keep this pass within the range ending at totalImprovisations < parameters.MaximumImprovisations.
             totalImprovisations < parameters.MaximumImprovisations; // Limit improvisation to the configured total budget.
             rehearsal++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the rehearsal index.
            totalImprovisations++; // Advance the total improvisations after processing the current value.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                RunOneImprovisation( // Use the result of RunOneImprovisation to refresh the state.
                    context, // Pass the context carrying run state and services to RunOneImprovisation.
                    searchSpace, // Pass the search-space representation and bounds to RunOneImprovisation.
                    harmonyMemory, // Supply harmonyMemory as input 3 to RunOneImprovisation.
                    objectiveValues, // Pass the objective coordinates to RunOneImprovisation.
                    candidate, // Pass the candidate solution to RunOneImprovisation.
                    parameters.RehearsalHarmonyMemoryConsiderationRate, // Use the configured rehearsal harmony memory consideration rate for this operation.
                    parameters.RehearsalPitchAdjustmentRate, // Use the configured rehearsal pitch adjustment rate for this operation.
                    bandwidthFraction, // Supply bandwidthFraction as input 8 to RunOneImprovisation.
                    parameters, // Pass the method-specific settings to RunOneImprovisation.
                    totalImprovisations, // Supply totalImprovisations as input 10 to RunOneImprovisation.
                    isRehearsal: true, // Set the is rehearsal input explicitly for RunOneImprovisation.
                    completedBandwidthBlocks: 0, // Set the completed bandwidth blocks input explicitly for RunOneImprovisation.
                    lossStart: null); // Set the loss start input explicitly for RunOneImprovisation.

            if (state.MemoryBestFitness <= // Enter this case when the value reaches the lower side of the comparison boundary.
                parameters.TargetObjective) // Use this value on the right side of the range comparison.
            { // Resolve this case immediately instead of running the rest of the operation.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                        "AdvancedParameterSettingFreeHarmonySearchObjectTarget", // Supply the literal text used by Stop on this path.
                        "Object PSF-HS reached its target objective during rehearsal."), // Supply the literal text used by Stop on this path.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Continue into the remaining work only when this early-return condition does not hold.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                state.MemoryBestFitness!.Value, // Read the value value for CompleteIteration.
                state); // Publish the algorithm-specific state after completing this iteration.

            StoppingDecision rehearsalStop = // Keep the rehearsal stop local to the operation that uses it below.
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            if (rehearsalStop.ShouldStop) // Use the configured stopping decision before performing more search work.
            { // Honor the current stop decision before attempting more search work.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    rehearsalStop, // Supply rehearsalStop as input 1 to Complete.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the termination handling within the positive stop branch.
        } // Finish the current indexed update before advancing rehearsal.

        if (totalImprovisations >= // Enter this case when the value reaches the upper side of the comparison boundary.
            parameters.MaximumImprovisations) // Use this value on the right side of the range comparison.
        { // Resolve this case immediately instead of running the rest of the operation.
            return context.Complete( // Finalize the run using the stop decision and state supplied below.
                StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                    "MaximumAdvancedParameterSettingFreeHarmonySearchObjectImprovisations", // Supply the literal text used by Stop on this path.
                    "The configured Object Advanced PSF-HS safety limit was reached during rehearsal."), // Supply the literal text used by Stop on this path.
                state); // Supply the algorithm's state snapshot for this lifecycle operation.
        } // Continue into the remaining work only when this early-return condition does not hold.

        double lossStart = // Keep the loss start local to the operation that uses it below.
            Mean( // Compute loss start from the inputs supplied in the following call.
                objectiveValues); // Pass the objective coordinates to Mean.

        if (!(lossStart > // Handle the case rejected by the predicate.
              parameters.TargetObjective)) // Use this value on the right side of the range comparison.
        { // Resolve this case immediately instead of running the rest of the operation.
            return context.Complete( // Finalize the run using the stop decision and state supplied below.
                StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                    "AdvancedParameterSettingFreeHarmonySearchObjectTarget", // Supply the literal text used by Stop on this path.
                    "Object PSF-HS reached its target objective at Loss_start."), // Supply the literal text used by Stop on this path.
                state); // Supply the algorithm's state snapshot for this lifecycle operation.
        } // Continue into the remaining work only when this early-return condition does not hold.

        double previousBlockMean = // Keep the previous block mean local to the operation that uses it below.
            lossStart; // Keep lossStart as the initial previous block mean for this operation.

        int completedBandwidthBlocks = 0; // Keep the completed bandwidth blocks local to the operation that uses it below.
        int positionInBlock = 0; // Keep the position in block local to the operation that uses it below.

        while (totalImprovisations < // Recheck the continuation condition before performing another pass.
               parameters.MaximumImprovisations) // Use this value on the right side of the range comparison.
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            double currentMean = // Keep the current mean local to the operation that uses it below.
                Mean( // Compute current mean from the inputs supplied in the following call.
                    objectiveValues); // Pass the objective coordinates to Mean.

            double hmcr = // Keep the hmcr local to the operation that uses it below.
                parameters.GetObjectHarmonyMemoryConsiderationRate( // Compute hmcr from the inputs supplied in the following call.
                    currentMean, // Supply currentMean as input 1 to GetObjectHarmonyMemoryConsiderationRate.
                    lossStart, // Supply lossStart as input 2 to GetObjectHarmonyMemoryConsiderationRate.
                    dimension); // Pass the number of decision coordinates to GetObjectHarmonyMemoryConsiderationRate.

            double par = // Keep the par local to the operation that uses it below.
                AdvancedParameterSettingFreeHarmonySearchObjectParameters // Use the result of GetPitchAdjustmentRate as the par for subsequent work.
                    .GetPitchAdjustmentRate( // Read or invoke the get pitch adjustment rate member on the value produced above.
                        hmcr, // Supply hmcr as input 1 to GetPitchAdjustmentRate.
                        dimension); // Pass the number of decision coordinates to GetPitchAdjustmentRate.

            totalImprovisations++; // Advance the total improvisations after processing the current value.
            positionInBlock++; // Advance the position in block after processing the current value.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                RunOneImprovisation( // Use the result of RunOneImprovisation to refresh the state.
                    context, // Pass the context carrying run state and services to RunOneImprovisation.
                    searchSpace, // Pass the search-space representation and bounds to RunOneImprovisation.
                    harmonyMemory, // Supply harmonyMemory as input 3 to RunOneImprovisation.
                    objectiveValues, // Pass the objective coordinates to RunOneImprovisation.
                    candidate, // Pass the candidate solution to RunOneImprovisation.
                    hmcr, // Supply hmcr as input 6 to RunOneImprovisation.
                    par, // Supply par as input 7 to RunOneImprovisation.
                    bandwidthFraction, // Supply bandwidthFraction as input 8 to RunOneImprovisation.
                    parameters, // Pass the method-specific settings to RunOneImprovisation.
                    totalImprovisations, // Supply totalImprovisations as input 10 to RunOneImprovisation.
                    isRehearsal: false, // Set the is rehearsal input explicitly for RunOneImprovisation.
                    completedBandwidthBlocks, // Supply completedBandwidthBlocks as input 12 to RunOneImprovisation.
                    lossStart); // Supply lossStart as input 13 to RunOneImprovisation.

            if (state.MemoryBestFitness <= // Enter this case when the value reaches the lower side of the comparison boundary.
                parameters.TargetObjective) // Use this value on the right side of the range comparison.
            { // Keep the work that depends on this condition within the guarded path.
                context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                    state.MemoryBestFitness.Value, // Read the value value for CompleteIteration.
                    state); // Publish the algorithm-specific state after completing this iteration.

                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                        "AdvancedParameterSettingFreeHarmonySearchObjectTarget", // Supply the literal text used by Stop on this path.
                        "Object PSF-HS reached its target objective."), // Supply the literal text used by Stop on this path.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Rejoin the enclosing operation after handling this condition.

            if (positionInBlock == hms) // Apply the case that requires these values to match.
            { // Keep the work that depends on this condition within the guarded path.
                double blockMean = // Keep the block mean local to the operation that uses it below.
                    Mean( // Compute block mean from the inputs supplied in the following call.
                        objectiveValues); // Pass the objective coordinates to Mean.

                bandwidthFraction = // Replace the bandwidth fraction with the value returned by GetAdaptiveBandwidthFraction.
                    parameters.GetAdaptiveBandwidthFraction( // Use the result of GetAdaptiveBandwidthFraction to refresh the bandwidth fraction.
                        previousBlockMean, // Supply previousBlockMean as input 1 to GetAdaptiveBandwidthFraction.
                        blockMean, // Supply blockMean as input 2 to GetAdaptiveBandwidthFraction.
                        lossStart); // Supply lossStart as input 3 to GetAdaptiveBandwidthFraction.

                if (!double.IsFinite(bandwidthFraction) || // Reject the invalid input or state before the remaining operation can use it.
                    bandwidthFraction < 0.0) // Allow this final alternative to satisfy the branch condition.
                { // Reject values that fail the numeric validity check before further arithmetic.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "Object PSF-HS Equation (9) produced an invalid bandwidth fraction."); // Supply this fixed value at argument 1 of InvalidOperationException.
                } // Keep the validation failure inside the guard condition.

                previousBlockMean = // Set the previous block mean for later work on this path.
                    blockMean; // Use this value for the previous block mean update.

                positionInBlock = 0; // Set the position in block for later work on this path.
                completedBandwidthBlocks++; // Advance the completed bandwidth blocks after processing the current value.
            } // Rejoin the enclosing operation after handling this condition.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                state with // Produce the next snapshot by overriding selected fields of the current state.
                { // Select the fields overridden in the next snapshot.
                    CompletedAdaptiveBandwidthBlocks = // Set the constructed object's completed adaptive bandwidth blocks before using it.
                        completedBandwidthBlocks, // Use this value for the completed adaptive bandwidth blocks update.
                    CurrentBandwidthFractionOfRange = // Set the constructed object's current bandwidth fraction of range before using it.
                        bandwidthFraction, // Use this value for the current bandwidth fraction of range update.
                    CurrentHarmonyMemoryMean = // Set the constructed object's current harmony memory mean before using it.
                        Mean(objectiveValues) // Use the result of Mean to refresh the current harmony memory mean.
                }; // Complete the initialized value before exposing it to subsequent work.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                state.MemoryBestFitness!.Value, // Read the value value for CompleteIteration.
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
        } // Return to the condition before attempting another pass.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumAdvancedParameterSettingFreeHarmonySearchObjectImprovisations", // Supply the literal text used by Stop on this path.
                "The configured Object Advanced PSF-HS safety limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static AdvancedParameterSettingFreeHarmonySearchObjectState // Build the state snapshot that exposes the object-level adaptation data.
        RunOneImprovisation( // Expose the result of run one improvisation through the AdvancedParameterSettingFreeHarmonySearchObjectState contract.
            OptimizationContext<double[]> context, // Use the context carrying run state and services supplied by the caller.
            IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
            double[][] harmonyMemory, // Receive the harmony memory through the double[][] contract.
            double[] objectiveValues, // Use the objective coordinates supplied by the caller.
            double[] candidate, // Use the candidate solution supplied by the caller.
            double hmcr, // Receive the hmcr through the double contract.
            double par, // Receive the par through the double contract.
            double bandwidthFraction, // Receive the bandwidth fraction through the double contract.
            AdvancedParameterSettingFreeHarmonySearchObjectParameters parameters, // Use the method-specific settings supplied by the caller.
            int totalImprovisations, // Receive the total improvisations through the int contract.
            bool isRehearsal, // Receive the is rehearsal through the bool contract.
            int completedBandwidthBlocks, // Receive the completed bandwidth blocks through the int contract.
            double? lossStart) // Receive the loss start through the double? contract.
    { // Prepare the local state needed to produce the result of RunOneImprovisation.
        int bestIndex = // Keep the best index available while comparing subsequent candidates.
            FindBestIndex( // Compute best index from the inputs supplied in the following call.
                objectiveValues); // Pass the objective coordinates to FindBestIndex.

        int worstIndex = // Record the worst index for later lookup or update.
            FindWorstIndex( // Compute worst index from the inputs supplied in the following call.
                objectiveValues); // Pass the objective coordinates to FindWorstIndex.

        double currentMean = // Keep the current mean local to the operation that uses it below.
            Mean( // Compute current mean from the inputs supplied in the following call.
                objectiveValues); // Pass the objective coordinates to Mean.

        AdvancedParameterSettingFreeHarmonySearchObjectState state = // Compute the current algorithm state once for the operations that follow.
            BuildState( // Compute the current algorithm state using the operation and inputs below.
                iteration: totalImprovisations - 1, // Supply the iteration value explicitly at this interface boundary.
                phase: HarmonySearchPhase.Improvisation, // Set the phase input explicitly for BuildState.
                isRehearsal, // Carry the computed is rehearsal into BuildState.
                harmonyMemory.Length, // Use harmonyMemory's length as an input to BuildState.
                totalImprovisations: totalImprovisations - 1, // Set the total improvisations input explicitly for BuildState.
                completedBandwidthBlocks, // Carry the computed completed bandwidth blocks into BuildState.
                parameters.TargetObjective, // Use the configured target objective for this operation.
                hmcr, // Carry the computed hmcr into BuildState.
                par, // Carry the computed par into BuildState.
                currentMean, // Carry the computed current mean into BuildState.
                lossStart, // Carry the computed loss start into BuildState.
                bandwidthFraction, // Carry the computed bandwidth fraction into BuildState.
                replacedWorst: false, // Set the replaced worst input explicitly for BuildState.
                best: objectiveValues[bestIndex], // Capture the indexed entry from the objective coordinates in the state snapshot.
                worst: objectiveValues[worstIndex]); // Capture the indexed entry from the objective coordinates in the state snapshot.

        ImproviseHarmony( // Construct a new harmony from the configured memory and variation rules.
            harmonyMemory, // Supply harmonyMemory as input 1 to ImproviseHarmony.
            candidate, // Pass the candidate solution to ImproviseHarmony.
            hmcr, // Supply hmcr as input 3 to ImproviseHarmony.
            par, // Supply par as input 4 to ImproviseHarmony.
            bandwidthFraction, // Supply bandwidthFraction as input 5 to ImproviseHarmony.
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
                objectiveValues); // Pass the objective coordinates to FindWorstIndex.

        bool replacedWorst = // Keep the replaced worst local to the operation that uses it below.
            candidateObjective < // Use the proposed candidate objective on the left side of the range comparison.
            objectiveValues[worstIndex]; // Use the indexed entry from the objective coordinates on the right side of the range comparison.

        if (replacedWorst) // Use the replaced worst flag to select this path.
        { // Keep the work that depends on this condition within the guarded path.
            candidate.AsSpan().CopyTo( // Supply the final input to CopyTo before using its outcome.
                harmonyMemory[worstIndex]); // Write the copied values into this destination while preserving source order.

            objectiveValues[worstIndex] = // Write the indexed entry from the objective coordinates into its indexed slot.
                candidateObjective; // Store the updated value for later work in this operation.
        } // Rejoin the enclosing operation after handling this condition.

        bestIndex = // Refresh the best index before downstream comparisons or updates.
            FindBestIndex( // Use the result of FindBestIndex to refresh the best index.
                objectiveValues); // Pass the objective coordinates to FindBestIndex.

        worstIndex = // Refresh the worst index before downstream comparisons or updates.
            FindWorstIndex( // Use the result of FindWorstIndex to refresh the worst index.
                objectiveValues); // Pass the objective coordinates to FindWorstIndex.

        return // Return the result produced by BuildState directly to the caller.
            BuildState( // Compute the value returned to the caller at this exit point.
                iteration: totalImprovisations, // Supply the iteration value explicitly at this interface boundary.
                phase: HarmonySearchPhase.CompletedImprovisation, // Set the phase input explicitly for BuildState.
                isRehearsal, // Carry the computed is rehearsal into BuildState.
                harmonyMemory.Length, // Use harmonyMemory's length as an input to BuildState.
                totalImprovisations, // Carry the computed total improvisations into BuildState.
                completedBandwidthBlocks, // Carry the computed completed bandwidth blocks into BuildState.
                parameters.TargetObjective, // Use the configured target objective for this operation.
                hmcr, // Carry the computed hmcr into BuildState.
                par, // Carry the computed par into BuildState.
                Mean(objectiveValues), // Use the value computed by Mean as an input to BuildState.
                lossStart, // Carry the computed loss start into BuildState.
                bandwidthFraction, // Carry the computed bandwidth fraction into BuildState.
                replacedWorst, // Carry the computed replaced worst into BuildState.
                objectiveValues[bestIndex], // Capture the indexed entry from the objective coordinates in the state snapshot.
                objectiveValues[worstIndex]); // Capture the indexed entry from the objective coordinates in the state snapshot.
    } // End RunOneImprovisation after resolving its result or failure path.

    private static void ImproviseHarmony( // Construct a new harmony using the current memory and candidate-generation rules.
        double[][] harmonyMemory, // Receive the harmony memory through the double[][] contract.
        Span<double> destination, // Receive the destination through the Span<double> contract.
        double hmcr, // Receive the hmcr through the double contract.
        double par, // Receive the par through the double contract.
        double bandwidthFraction, // Receive the bandwidth fraction through the double contract.
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Limit intermediate state for ImproviseHarmony to the current operation.
        ReadOnlySpan<double> lower = // Read the lower endpoints through a non-owning view of the configured bounds.
            searchSpace.LowerBounds; // Read the current lower bounds into the local lower.

        ReadOnlySpan<double> upper = // Read the upper endpoints through a non-owning view of the configured bounds.
            searchSpace.UpperBounds; // Read the current upper bounds into the local upper.

        for (int coordinate = 0; // Walk the decision coordinates in representation order.
             coordinate < destination.Length; // Keep this pass within the range ending at destination.Length.
             coordinate++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the coordinate index.
            double value; // Reserve the local value for the value established below.

            if (random.NextDouble() < // Enter this case when the value reaches the lower side of the comparison boundary.
                hmcr) // Use the hmcr on the right side of the range comparison.
            { // Keep the work that requires this condition separate from its alternative.
                int source = // Keep the source local to the operation that uses it below.
                    random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                        harmonyMemory.Length); // Set the exclusive upper endpoint of the integer draw.

                value = // Refresh the value from the selected indexed value.
                    harmonyMemory[source][coordinate]; // Read the selected indexed value into the value.

                if (random.NextDouble() < // Enter this case when the value reaches the lower side of the comparison boundary.
                    par) // Use the par on the right side of the range comparison.
                { // Keep the work that depends on this condition within the guarded path.
                    double bandwidth = // Keep the bandwidth local to the operation that uses it below.
                        bandwidthFraction * // Use the bandwidth fraction as a factor in the product.
                        (upper[coordinate] - // Use this value as a factor in the product.
                         lower[coordinate]); // Use the indexed entry from the lower bound as the reference being subtracted.

                    value += // Accumulate this contribution in the value.
                        ((2.0 * random.NextDouble()) - 1.0) * // Use this value as a factor in the product.
                        bandwidth; // Use the bandwidth as a factor in the product.
                } // Rejoin the enclosing operation after handling this condition.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                value = // Set the value for later work on this path.
                    lower[coordinate] + // Include the indexed entry from the lower bound as an additive contribution.
                    random.NextDouble() * // Draw the stochastic input from the current random source.
                    (upper[coordinate] - // Use this value as a factor in the product.
                     lower[coordinate]); // Use the indexed entry from the lower bound as the reference being subtracted.
            } // Finish the alternative path before continuing.

            destination[coordinate] = // Store this step's value in the selected entry of destination.
                value; // Store the updated value for later work in this operation.
        } // Finish the current indexed update before advancing coordinate.

        searchSpace.Clamp( // Project the proposed coordinates into the search space before using them.
            destination); // Project this proposed value into the permitted interval.
    } // Return control to the caller after ImproviseHarmony completes.

    private static AdvancedParameterSettingFreeHarmonySearchObjectState // Build the state snapshot that exposes the object-level adaptation data.
        BuildState( // Expose the result of build state through the AdvancedParameterSettingFreeHarmonySearchObjectState contract.
            int iteration, // Use the current iteration index supplied by the caller.
            HarmonySearchPhase phase, // Receive the phase through the HarmonySearchPhase contract.
            bool isRehearsal, // Receive the is rehearsal through the bool contract.
            int hms, // Receive the hms through the int contract.
            int totalImprovisations, // Receive the total improvisations through the int contract.
            int completedBandwidthBlocks, // Receive the completed bandwidth blocks through the int contract.
            double target, // Use the target candidate index supplied by the caller.
            double hmcr, // Receive the hmcr through the double contract.
            double par, // Receive the par through the double contract.
            double mean, // Use the current mean supplied by the caller.
            double? lossStart, // Receive the loss start through the double? contract.
            double bandwidthFraction, // Receive the bandwidth fraction through the double contract.
            bool replacedWorst, // Receive the replaced worst through the bool contract.
            double? best, // Use the best solution retained so far supplied by the caller.
            double? worst) => // Receive the worst through the double? contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            Iteration: iteration, // Initialize the constructed value using the current iteration index.
            Phase: phase, // Set the phase input explicitly for the target-typed constructor.
            IsRehearsal: isRehearsal, // Set the is rehearsal input explicitly for the target-typed constructor.
            HarmonyMemorySize: hms, // Set the harmony memory size input explicitly for the target-typed constructor.
            TotalImprovisations: totalImprovisations, // Set the total improvisations input explicitly for the target-typed constructor.
            CompletedAdaptiveBandwidthBlocks: completedBandwidthBlocks, // Set the completed adaptive bandwidth blocks input explicitly for the target-typed constructor.
            TargetObjective: target, // Initialize the constructed value using the target candidate index.
            HarmonyMemoryConsiderationRate: hmcr, // Set the harmony memory consideration rate input explicitly for the target-typed constructor.
            PitchAdjustmentRate: par, // Set the pitch adjustment rate input explicitly for the target-typed constructor.
            CurrentHarmonyMemoryMean: mean, // Initialize the constructed value using the current mean.
            LossStart: lossStart, // Set the loss start input explicitly for the target-typed constructor.
            CurrentBandwidthFractionOfRange: bandwidthFraction, // Set the current bandwidth fraction of range input explicitly for the target-typed constructor.
            ReplacedWorstHarmony: replacedWorst, // Set the replaced worst harmony input explicitly for the target-typed constructor.
            MemoryBestFitness: best, // Initialize the constructed value using the best solution retained so far.
            MemoryWorstFitness: worst); // Set the memory worst fitness input explicitly for the target-typed constructor.

    private static double Mean( // Expose the result of mean through the double contract.
        ReadOnlySpan<double> values) // Use the coordinate values supplied by the caller.
    { // Prepare the local state needed to produce the result of Mean.
        double sum = 0.0; // Initialize the running sum before accumulating contributions.

        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < values.Length; // Keep this pass within the range ending at values.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            sum += // Accumulate this contribution in the running sum.
                values[i]; // Read the selected indexed value into the sum.
        } // Finish the current indexed update before advancing i.

        return // Return the computed value without retaining local intermediate state.
            sum / // Use the running sum as the numerator.
            values.Length; // Use this denominator to scale the numerator.
    } // End Mean after resolving its result or failure path.

    private static int FindBestIndex( // Locate the candidate with the best score under the requested objective direction.
        ReadOnlySpan<double> values) // Use the coordinate values supplied by the caller.
    { // Prepare the local state needed to produce the result of FindBestIndex.
        int index = 0; // Keep the index local to the operation that uses it below.

        for (int i = 1; // Process the indexed range using i to select the current entry.
             i < values.Length; // Keep this pass within the range ending at values.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            if (values[i] < // Take the update path when the indexed entry from the coordinate values is below the indexed entry from the coordinate values.
                values[index]) // Use the indexed entry from the coordinate values on the right side of the range comparison.
            { // Take the update path when the indexed entry from the coordinate values is below the indexed entry from the coordinate values.
                index = i; // Set the index for later work on this path.
            } // Finish this branch before rejoining the enclosing control flow.
        } // Finish the current indexed update before advancing i.

        return index; // Pass the resulting index back to the caller.
    } // End FindBestIndex after resolving its result or failure path.

    private static int FindWorstIndex( // Locate the candidate with the worst score under the requested objective direction.
        ReadOnlySpan<double> values) // Use the coordinate values supplied by the caller.
    { // Prepare the local state needed to produce the result of FindWorstIndex.
        int index = 0; // Keep the index local to the operation that uses it below.

        for (int i = 1; // Process the indexed range using i to select the current entry.
             i < values.Length; // Keep this pass within the range ending at values.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            if (values[i] > // Take the update path when the indexed entry from the coordinate values exceeds the indexed entry from the coordinate values.
                values[index]) // Use the indexed entry from the coordinate values on the right side of the range comparison.
            { // Take the update path when the indexed entry from the coordinate values exceeds the indexed entry from the coordinate values.
                index = i; // Set the index for later work on this path.
            } // Finish this branch before rejoining the enclosing control flow.
        } // Finish the current indexed update before advancing i.

        return index; // Pass the resulting index back to the caller.
    } // End FindWorstIndex after resolving its result or failure path.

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
                    "Object Advanced PSF-HS requires finite positive coordinate spans."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Keep the validation failure inside the guard condition.
        } // Finish the current indexed update before advancing i.
    } // Return normally once the applicable validation checks have passed.

    private static void RequireFiniteObjective( // Guard objective processing against NaN and infinite scores.
        double objective) // Use the objective value supplied by the caller.
    { // Limit intermediate state for RequireFiniteObjective to the current operation.
        if (!double.IsFinite(objective)) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Object Advanced PSF-HS requires finite objective values."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.
    } // Return control to the caller after RequireFiniteObjective completes.
} // End the scope of the members that make up AdvancedParameterSettingFreeHarmonySearchObjectOptimizer.
