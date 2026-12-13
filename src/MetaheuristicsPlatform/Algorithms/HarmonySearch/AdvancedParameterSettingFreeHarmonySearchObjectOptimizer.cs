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
public sealed class AdvancedParameterSettingFreeHarmonySearchObjectOptimizer :
    IMetaheuristic<
        double[],
        AdvancedParameterSettingFreeHarmonySearchObjectParameters>
{ // Keep the implementation and owned state for AdvancedParameterSettingFreeHarmonySearchObjectOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id =
                MetaheuristicAlgorithmIds
                    .AdvancedParameterSettingFreeHarmonySearchObject,
            Name =
                "Advanced Parameter-Setting-Free Harmony Search - Object Scheme",
            Acronym = "APSF-HS-O",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Other,
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.MemoryBased | // Advertise the algorithm's use of retained search history.
                MetaheuristicMechanism.Adaptive,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
            [ // Provide the following sequence in the order expected by its consumer.
                HarmonySearchReferences
                    .JeongParkGeemSim2020AdvancedParameterSettingFree
            ] // Complete the sequence before passing its elements to the next operation.
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public AdvancedParameterSettingFreeHarmonySearchObjectParameters // Expose the default configuration separately from the active run.
        CreateDefaultParameters() =>
        new();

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

        if (problem.Sense !=
            OptimizationSense.Minimize)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new NotSupportedException( // Reject an operation outside the contract supported by this implementation.
                "The published Object PSF-HS Equation (7) is minimization-only.");
        } // Continue into the operation only when the guard permits it.

        if (problem is not ISpanContinuousOptimizationProblem continuousProblem) // Require the bounded continuous span contract before using its representation-specific path.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new NotSupportedException( // Reject an operation outside the contract supported by this implementation.
                "Object Advanced PSF-HS requires ISpanContinuousOptimizationProblem.");
        } // Continue into the operation only when the guard permits it.

        IBoundedContinuousSearchSpace searchSpace =
            continuousProblem.SearchSpace;

        int dimension =
            searchSpace.Dimension;

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Object Advanced PSF-HS requires positive dimension.");
        } // Continue into the operation only when the guard permits it.

        ValidateFinitePositiveSpans(
            searchSpace); // Pass the search-space representation and bounds to ValidateFinitePositiveSpans.

        int hms =
            parameters.HarmonyMemorySize;

        double[][] harmonyMemory =
            new double[hms][];

        double[] objectiveValues = // Allocate storage for the objective coordinates before filling its entries.
            new double[hms]; // Allocate the array that will hold the objective coordinates.

        for (int row = 0;
             row < hms;
             row++)
        { // Process the current item selected by the row index.
            harmonyMemory[row] =
                new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.
        } // Finish the current indexed update before advancing row.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<double[]>( // Create shared evaluation, stopping, and progress accounting for continuous vectors.
                Descriptor,
                problem, // Pass the problem definition to OptimizationContext<double[]>.
                solutionCloner, // Pass the solution snapshot policy to OptimizationContext<double[]>.
                stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<double[]>.
                options, // Pass the configured execution controls to OptimizationContext<double[]>.
                callback, // Pass the progress observer to OptimizationContext<double[]>.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        double bandwidthFraction =
            parameters.InitialPitchAdjustmentBandwidthFractionOfRange;

        AdvancedParameterSettingFreeHarmonySearchObjectState state = // Compute the current algorithm state once for the operations that follow.
            BuildState( // Compute the current algorithm state using the operation and inputs below.
                iteration: 0, // Supply the iteration value explicitly at this interface boundary.
                phase: HarmonySearchPhase.Initialization,
                isRehearsal: true,
                hms,
                totalImprovisations: 0,
                completedBandwidthBlocks: 0,
                parameters.TargetObjective, // Use the configured target objective for this operation.
                hmcr: parameters.RehearsalHarmonyMemoryConsiderationRate, // Use the configured rehearsal harmony memory consideration rate for this operation.
                par: parameters.RehearsalPitchAdjustmentRate, // Use the configured rehearsal pitch adjustment rate for this operation.
                mean: double.NaN,
                lossStart: null,
                bandwidthFraction,
                replacedWorst: false,
                best: null,
                worst: null);

        context.Start(
            state); // Supply the algorithm's state snapshot for this lifecycle operation.

        for (int row = 0;
             row < hms;
             row++)
        { // Process the current item selected by the row index.
            searchSpace.Sample(
                context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                harmonyMemory[row]);

            objectiveValues[row] = // Write the indexed entry from the objective coordinates into its indexed slot.
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    harmonyMemory[row],
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            RequireFiniteObjective(
                objectiveValues[row]);

            int bestIndex = // Keep the best index available while comparing subsequent candidates.
                FindBestIndex(
                    objectiveValues.AsSpan(0, row + 1));

            if (objectiveValues[bestIndex] <=
                parameters.TargetObjective)
            {
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    StoppingDecision.Stop(
                        "AdvancedParameterSettingFreeHarmonySearchObjectTarget",
                        "Object PSF-HS reached its target objective during initialization."),
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            }

            StoppingDecision initializationStop =
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            if (initializationStop.ShouldStop)
            { // Honor the current stop decision before attempting more search work.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    initializationStop,
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the termination handling within the positive stop branch.
        } // Finish the current indexed update before advancing row.

        double[] candidate = // Allocate storage for the candidate solution before filling its entries.
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        // Paper: perform HMS improvisations with fixed HMCR/PAR before Loss_start.
        int totalImprovisations = 0;

        for (int rehearsal = 1;
             rehearsal <= hms &&
             totalImprovisations < parameters.MaximumImprovisations;
             rehearsal++)
        { // Process the current item selected by the rehearsal index.
            totalImprovisations++;

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                RunOneImprovisation(
                    context, // Pass the context carrying run state and services to RunOneImprovisation.
                    searchSpace, // Pass the search-space representation and bounds to RunOneImprovisation.
                    harmonyMemory,
                    objectiveValues, // Pass the objective coordinates to RunOneImprovisation.
                    candidate, // Pass the candidate solution to RunOneImprovisation.
                    parameters.RehearsalHarmonyMemoryConsiderationRate, // Use the configured rehearsal harmony memory consideration rate for this operation.
                    parameters.RehearsalPitchAdjustmentRate, // Use the configured rehearsal pitch adjustment rate for this operation.
                    bandwidthFraction,
                    parameters, // Pass the method-specific settings to RunOneImprovisation.
                    totalImprovisations,
                    isRehearsal: true,
                    completedBandwidthBlocks: 0,
                    lossStart: null);

            if (state.MemoryBestFitness <=
                parameters.TargetObjective)
            {
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    StoppingDecision.Stop(
                        "AdvancedParameterSettingFreeHarmonySearchObjectTarget",
                        "Object PSF-HS reached its target objective during rehearsal."),
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            }

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                state.MemoryBestFitness!.Value,
                state); // Publish the algorithm-specific state after completing this iteration.

            StoppingDecision rehearsalStop =
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            if (rehearsalStop.ShouldStop)
            { // Honor the current stop decision before attempting more search work.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    rehearsalStop,
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the termination handling within the positive stop branch.
        } // Finish the current indexed update before advancing rehearsal.

        if (totalImprovisations >=
            parameters.MaximumImprovisations)
        {
            return context.Complete( // Finalize the run using the stop decision and state supplied below.
                StoppingDecision.Stop(
                    "MaximumAdvancedParameterSettingFreeHarmonySearchObjectImprovisations",
                    "The configured Object Advanced PSF-HS safety limit was reached during rehearsal."),
                state); // Supply the algorithm's state snapshot for this lifecycle operation.
        }

        double lossStart =
            Mean(
                objectiveValues); // Pass the objective coordinates to Mean.

        if (!(lossStart >
              parameters.TargetObjective))
        {
            return context.Complete( // Finalize the run using the stop decision and state supplied below.
                StoppingDecision.Stop(
                    "AdvancedParameterSettingFreeHarmonySearchObjectTarget",
                    "Object PSF-HS reached its target objective at Loss_start."),
                state); // Supply the algorithm's state snapshot for this lifecycle operation.
        }

        double previousBlockMean =
            lossStart;

        int completedBandwidthBlocks = 0;
        int positionInBlock = 0;

        while (totalImprovisations <
               parameters.MaximumImprovisations)
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            double currentMean =
                Mean(
                    objectiveValues); // Pass the objective coordinates to Mean.

            double hmcr =
                parameters.GetObjectHarmonyMemoryConsiderationRate(
                    currentMean,
                    lossStart,
                    dimension); // Pass the number of decision coordinates to GetObjectHarmonyMemoryConsiderationRate.

            double par =
                AdvancedParameterSettingFreeHarmonySearchObjectParameters
                    .GetPitchAdjustmentRate(
                        hmcr,
                        dimension); // Pass the number of decision coordinates to GetPitchAdjustmentRate.

            totalImprovisations++;
            positionInBlock++;

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                RunOneImprovisation(
                    context, // Pass the context carrying run state and services to RunOneImprovisation.
                    searchSpace, // Pass the search-space representation and bounds to RunOneImprovisation.
                    harmonyMemory,
                    objectiveValues, // Pass the objective coordinates to RunOneImprovisation.
                    candidate, // Pass the candidate solution to RunOneImprovisation.
                    hmcr,
                    par,
                    bandwidthFraction,
                    parameters, // Pass the method-specific settings to RunOneImprovisation.
                    totalImprovisations,
                    isRehearsal: false,
                    completedBandwidthBlocks,
                    lossStart);

            if (state.MemoryBestFitness <=
                parameters.TargetObjective)
            {
                context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                    state.MemoryBestFitness.Value,
                    state); // Publish the algorithm-specific state after completing this iteration.

                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    StoppingDecision.Stop(
                        "AdvancedParameterSettingFreeHarmonySearchObjectTarget",
                        "Object PSF-HS reached its target objective."),
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            }

            if (positionInBlock == hms)
            {
                double blockMean =
                    Mean(
                        objectiveValues); // Pass the objective coordinates to Mean.

                bandwidthFraction =
                    parameters.GetAdaptiveBandwidthFraction(
                        previousBlockMean,
                        blockMean,
                        lossStart);

                if (!double.IsFinite(bandwidthFraction) ||
                    bandwidthFraction < 0.0)
                { // Reject values that fail the numeric validity check before further arithmetic.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "Object PSF-HS Equation (9) produced an invalid bandwidth fraction.");
                } // Keep the validation failure inside the guard condition.

                previousBlockMean =
                    blockMean;

                positionInBlock = 0;
                completedBandwidthBlocks++;
            }

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                state with
                {
                    CompletedAdaptiveBandwidthBlocks =
                        completedBandwidthBlocks,
                    CurrentBandwidthFractionOfRange =
                        bandwidthFraction,
                    CurrentHarmonyMemoryMean =
                        Mean(objectiveValues)
                };

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                state.MemoryBestFitness!.Value,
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
            StoppingDecision.Stop(
                "MaximumAdvancedParameterSettingFreeHarmonySearchObjectImprovisations",
                "The configured Object Advanced PSF-HS safety limit was reached."),
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static AdvancedParameterSettingFreeHarmonySearchObjectState
        RunOneImprovisation(
            OptimizationContext<double[]> context,
            IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
            double[][] harmonyMemory,
            double[] objectiveValues,
            double[] candidate,
            double hmcr,
            double par,
            double bandwidthFraction,
            AdvancedParameterSettingFreeHarmonySearchObjectParameters parameters,
            int totalImprovisations,
            bool isRehearsal,
            int completedBandwidthBlocks,
            double? lossStart)
    { // Prepare the local state needed to produce the result of RunOneImprovisation.
        int bestIndex = // Keep the best index available while comparing subsequent candidates.
            FindBestIndex(
                objectiveValues); // Pass the objective coordinates to FindBestIndex.

        int worstIndex = // Record the worst index for later lookup or update.
            FindWorstIndex(
                objectiveValues); // Pass the objective coordinates to FindWorstIndex.

        double currentMean =
            Mean(
                objectiveValues); // Pass the objective coordinates to Mean.

        AdvancedParameterSettingFreeHarmonySearchObjectState state = // Compute the current algorithm state once for the operations that follow.
            BuildState( // Compute the current algorithm state using the operation and inputs below.
                iteration: totalImprovisations - 1, // Supply the iteration value explicitly at this interface boundary.
                phase: HarmonySearchPhase.Improvisation,
                isRehearsal,
                harmonyMemory.Length,
                totalImprovisations: totalImprovisations - 1,
                completedBandwidthBlocks,
                parameters.TargetObjective, // Use the configured target objective for this operation.
                hmcr,
                par,
                currentMean,
                lossStart,
                bandwidthFraction,
                replacedWorst: false,
                best: objectiveValues[bestIndex], // Capture the indexed entry from the objective coordinates in the state snapshot.
                worst: objectiveValues[worstIndex]); // Capture the indexed entry from the objective coordinates in the state snapshot.

        ImproviseHarmony(
            harmonyMemory,
            candidate, // Pass the candidate solution to ImproviseHarmony.
            hmcr,
            par,
            bandwidthFraction,
            searchSpace, // Pass the search-space representation and bounds to ImproviseHarmony.
            context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

        double candidateObjective = // Compute the proposed candidate objective once for the operations that follow.
            context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                candidate, // Evaluate the proposed candidate through the run's accounting context.
                state); // Supply the algorithm's state snapshot for this lifecycle operation.

        RequireFiniteObjective(
            candidateObjective); // Pass the proposed candidate objective to RequireFiniteObjective.

        worstIndex =
            FindWorstIndex(
                objectiveValues); // Pass the objective coordinates to FindWorstIndex.

        bool replacedWorst =
            candidateObjective <
            objectiveValues[worstIndex];

        if (replacedWorst)
        {
            candidate.AsSpan().CopyTo(
                harmonyMemory[worstIndex]);

            objectiveValues[worstIndex] = // Write the indexed entry from the objective coordinates into its indexed slot.
                candidateObjective;
        }

        bestIndex =
            FindBestIndex(
                objectiveValues); // Pass the objective coordinates to FindBestIndex.

        worstIndex =
            FindWorstIndex(
                objectiveValues); // Pass the objective coordinates to FindWorstIndex.

        return
            BuildState(
                iteration: totalImprovisations, // Supply the iteration value explicitly at this interface boundary.
                phase: HarmonySearchPhase.CompletedImprovisation,
                isRehearsal,
                harmonyMemory.Length,
                totalImprovisations,
                completedBandwidthBlocks,
                parameters.TargetObjective, // Use the configured target objective for this operation.
                hmcr,
                par,
                Mean(objectiveValues),
                lossStart,
                bandwidthFraction,
                replacedWorst,
                objectiveValues[bestIndex], // Capture the indexed entry from the objective coordinates in the state snapshot.
                objectiveValues[worstIndex]); // Capture the indexed entry from the objective coordinates in the state snapshot.
    } // End RunOneImprovisation after resolving its result or failure path.

    private static void ImproviseHarmony(
        double[][] harmonyMemory,
        Span<double> destination,
        double hmcr,
        double par,
        double bandwidthFraction,
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Limit intermediate state for ImproviseHarmony to the current operation.
        ReadOnlySpan<double> lower =
            searchSpace.LowerBounds;

        ReadOnlySpan<double> upper =
            searchSpace.UpperBounds;

        for (int coordinate = 0; // Walk the decision coordinates in representation order.
             coordinate < destination.Length;
             coordinate++)
        { // Process the current item selected by the coordinate index.
            double value;

            if (random.NextDouble() <
                hmcr)
            { // Keep the work that requires this condition separate from its alternative.
                int source =
                    random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                        harmonyMemory.Length);

                value =
                    harmonyMemory[source][coordinate];

                if (random.NextDouble() <
                    par)
                {
                    double bandwidth =
                        bandwidthFraction *
                        (upper[coordinate] -
                         lower[coordinate]); // Use the indexed entry from the lower bound as the reference being subtracted.

                    value +=
                        ((2.0 * random.NextDouble()) - 1.0) *
                        bandwidth;
                }
            } // Finish the selected case before the common continuation.
            else
            { // Handle the complementary case after the preceding condition failed.
                value =
                    lower[coordinate] + // Include the indexed entry from the lower bound as an additive contribution.
                    random.NextDouble() *
                    (upper[coordinate] -
                     lower[coordinate]); // Use the indexed entry from the lower bound as the reference being subtracted.
            } // Finish the alternative path before continuing.

            destination[coordinate] =
                value;
        } // Finish the current indexed update before advancing coordinate.

        searchSpace.Clamp(
            destination);
    } // Return control to the caller after ImproviseHarmony completes.

    private static AdvancedParameterSettingFreeHarmonySearchObjectState
        BuildState(
            int iteration,
            HarmonySearchPhase phase,
            bool isRehearsal,
            int hms,
            int totalImprovisations,
            int completedBandwidthBlocks,
            double target,
            double hmcr,
            double par,
            double mean,
            double? lossStart,
            double bandwidthFraction,
            bool replacedWorst,
            double? best,
            double? worst) =>
        new(
            Iteration: iteration, // Initialize the constructed value using the current iteration index.
            Phase: phase,
            IsRehearsal: isRehearsal,
            HarmonyMemorySize: hms,
            TotalImprovisations: totalImprovisations,
            CompletedAdaptiveBandwidthBlocks: completedBandwidthBlocks,
            TargetObjective: target, // Initialize the constructed value using the target candidate index.
            HarmonyMemoryConsiderationRate: hmcr,
            PitchAdjustmentRate: par,
            CurrentHarmonyMemoryMean: mean, // Initialize the constructed value using the current mean.
            LossStart: lossStart,
            CurrentBandwidthFractionOfRange: bandwidthFraction,
            ReplacedWorstHarmony: replacedWorst,
            MemoryBestFitness: best, // Initialize the constructed value using the best solution retained so far.
            MemoryWorstFitness: worst);

    private static double Mean(
        ReadOnlySpan<double> values)
    { // Prepare the local state needed to produce the result of Mean.
        double sum = 0.0; // Initialize the running sum before accumulating contributions.

        for (int i = 0;
             i < values.Length;
             i++)
        { // Process the current item selected by the i index.
            sum += // Accumulate this contribution in the running sum.
                values[i];
        } // Finish the current indexed update before advancing i.

        return
            sum /
            values.Length;
    } // End Mean after resolving its result or failure path.

    private static int FindBestIndex(
        ReadOnlySpan<double> values)
    { // Prepare the local state needed to produce the result of FindBestIndex.
        int index = 0;

        for (int i = 1;
             i < values.Length;
             i++)
        { // Process the current item selected by the i index.
            if (values[i] < // Take the update path when the indexed entry from the coordinate values is below the indexed entry from the coordinate values.
                values[index])
            { // Take the update path when the indexed entry from the coordinate values is below the indexed entry from the coordinate values.
                index = i;
            } // Finish this branch before rejoining the enclosing control flow.
        } // Finish the current indexed update before advancing i.

        return index;
    } // End FindBestIndex after resolving its result or failure path.

    private static int FindWorstIndex(
        ReadOnlySpan<double> values)
    { // Prepare the local state needed to produce the result of FindWorstIndex.
        int index = 0;

        for (int i = 1;
             i < values.Length;
             i++)
        { // Process the current item selected by the i index.
            if (values[i] > // Take the update path when the indexed entry from the coordinate values exceeds the indexed entry from the coordinate values.
                values[index])
            { // Take the update path when the indexed entry from the coordinate values exceeds the indexed entry from the coordinate values.
                index = i;
            } // Finish this branch before rejoining the enclosing control flow.
        } // Finish the current indexed update before advancing i.

        return index;
    } // End FindWorstIndex after resolving its result or failure path.

    private static void ValidateFinitePositiveSpans(
        IBoundedContinuousSearchSpace searchSpace) // Use the bounds and dimension from the supplied continuous representation.
    { // Check the preconditions handled by ValidateFinitePositiveSpans.
        ReadOnlySpan<double> lower =
            searchSpace.LowerBounds;

        ReadOnlySpan<double> upper =
            searchSpace.UpperBounds;

        for (int i = 0;
             i < lower.Length;
             i++)
        { // Process the current item selected by the i index.
            double span =
                upper[i] -
                lower[i]; // Use the indexed entry from the lower bound as the reference being subtracted.

            if (!double.IsFinite(span) ||
                span <= 0.0)
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Object Advanced PSF-HS requires finite positive coordinate spans.");
            } // Keep the validation failure inside the guard condition.
        } // Finish the current indexed update before advancing i.
    } // Return normally once the applicable validation checks have passed.

    private static void RequireFiniteObjective(
        double objective)
    { // Limit intermediate state for RequireFiniteObjective to the current operation.
        if (!double.IsFinite(objective))
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Object Advanced PSF-HS requires finite objective values.");
        } // Keep the validation failure inside the guard condition.
    } // Return control to the caller after RequireFiniteObjective completes.
} // End the scope of the members that make up AdvancedParameterSettingFreeHarmonySearchObjectOptimizer.
