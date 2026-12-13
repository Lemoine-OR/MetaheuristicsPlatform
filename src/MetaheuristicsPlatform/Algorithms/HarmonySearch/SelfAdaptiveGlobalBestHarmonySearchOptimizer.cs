using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Self-Adaptive Global-best Harmony Search following
/// Pan, Suganthan, Tasgetiren and Liang (2010).
/// </summary>
public sealed class SelfAdaptiveGlobalBestHarmonySearchOptimizer :
    IMetaheuristic<double[], SelfAdaptiveGlobalBestHarmonySearchParameters>
{ // Keep the implementation and owned state for SelfAdaptiveGlobalBestHarmonySearchOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.SelfAdaptiveGlobalBestHarmonySearch,
            Name = "Self-Adaptive Global-best Harmony Search",
            Acronym = "SGHS",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Other,
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.MemoryBased | // Advertise the algorithm's use of retained search history.
                MetaheuristicMechanism.Adaptive,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
            [ // Provide the following sequence in the order expected by its consumer.
                HarmonySearchReferences.PanSuganthanTasgetirenLiang2010
            ] // Complete the sequence before passing its elements to the next operation.
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public SelfAdaptiveGlobalBestHarmonySearchParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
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
        SelfAdaptiveGlobalBestHarmonySearchParameters parameters, // Algorithm-specific configuration for this run.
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
                "Self-Adaptive Global-best Harmony Search requires ISpanContinuousOptimizationProblem.");
        } // Continue into the operation only when the guard permits it.

        IBoundedContinuousSearchSpace searchSpace =
            continuousProblem.SearchSpace;

        int dimension =
            searchSpace.Dimension;

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Self-Adaptive Global-best Harmony Search requires a positive search-space dimension.");
        } // Continue into the operation only when the guard permits it.

        double[] coordinateSpans =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        double minimumMaximumBandwidth =
            double.PositiveInfinity;

        double maximumMaximumBandwidth =
            double.NegativeInfinity;

        for (int coordinate = 0; // Index this pass using the number of decision coordinates as its boundary.
             coordinate < dimension;
             coordinate++)
        { // Process the current item selected by the coordinate index.
            double span =
                searchSpace.UpperBounds[coordinate] -
                searchSpace.LowerBounds[coordinate];

            if (!double.IsFinite(span) ||
                span <= 0.0)
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "SGHS requires every continuous coordinate to have a finite positive span.");
            } // Keep the validation failure inside the guard condition.

            coordinateSpans[coordinate] =
                span;

            double maximumBandwidth =
                parameters.MaximumPitchAdjustmentBandwidthFractionOfRange *
                span;

            if (maximumBandwidth <
                parameters.MinimumPitchAdjustmentBandwidth)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "SGHS BWmin exceeds the coordinate-wise BWmax=(UB-LB)*fraction. " +
                    "Adjust the SGHS bandwidth parameters for this search space.");
            } // Continue into the operation only when the guard permits it.

            minimumMaximumBandwidth =
                Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                    minimumMaximumBandwidth,
                    maximumBandwidth);

            maximumMaximumBandwidth =
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    maximumMaximumBandwidth,
                    maximumBandwidth);
        } // Finish the current indexed update before advancing coordinate.

        int harmonyMemorySize =
            parameters.HarmonyMemorySize;

        double[][] harmonyMemory =
            new double[harmonyMemorySize][];

        double[] objectiveValues = // Allocate storage for the objective coordinates before filling its entries.
            new double[harmonyMemorySize]; // Allocate the array that will hold the objective coordinates.

        for (int i = 0; i < harmonyMemorySize; i++)
        { // Process the current item selected by the i index.
            harmonyMemory[i] =
                new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.
        } // Finish the current indexed update before advancing i.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<double[]>( // Create shared evaluation, stopping, and progress accounting for continuous vectors.
                Descriptor,
                problem, // Pass the problem definition to OptimizationContext<double[]>.
                solutionCloner, // Pass the solution snapshot policy to OptimizationContext<double[]>.
                stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<double[]>.
                options, // Pass the configured execution controls to OptimizationContext<double[]>.
                callback, // Pass the progress observer to OptimizationContext<double[]>.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        double meanHmcr =
            parameters.InitialMeanHarmonyMemoryConsiderationRate;

        double meanPar =
            parameters.InitialMeanPitchAdjustmentRate;

        var successfulHmcr =
            new List<double>(
                parameters.LearningPeriod); // Use the configured learning period for this operation.

        var successfulPar =
            new List<double>(
                parameters.LearningPeriod); // Use the configured learning period for this operation.

        int learningPeriodPosition = 0;
        int learningUpdates = 0;
        int lastCompletedLearningPeriodSuccessfulSamples = 0;

        SelfAdaptiveGlobalBestHarmonySearchState state =
            new( // Construct the value that holds the current algorithm state.
                Iteration: 0, // Supply the iteration value explicitly at this interface boundary.
                Phase: HarmonySearchPhase.Initialization,
                HarmonyMemorySize: harmonyMemorySize,
                TotalImprovisations: 0,
                ReplacedWorstHarmony: false,
                HarmonyMemoryConsiderationRate: meanHmcr,
                PitchAdjustmentRate: meanPar,
                MeanHarmonyMemoryConsiderationRate: meanHmcr,
                MeanPitchAdjustmentRate: meanPar,
                LearningPeriodPosition: 0,
                SuccessfulSamplesInCurrentLearningPeriod: 0,
                LearningUpdates: 0,
                LastCompletedLearningPeriodSuccessfulSamples: 0,
                MinimumCurrentBandwidth: // Use the configured minimum pitch adjustment bandwidth for this operation.
                    parameters.MinimumPitchAdjustmentBandwidth,
                MaximumCurrentBandwidth:
                    maximumMaximumBandwidth,
                MemoryBestFitness: null,
                MemoryWorstFitness: null);

        context.Start(state); // Publish the initial state before advancing the search.

        for (int i = 0; i < harmonyMemorySize; i++)
        { // Process the current item selected by the i index.
            searchSpace.Sample(
                context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                harmonyMemory[i]);

            objectiveValues[i] = // Write the indexed entry from the objective coordinates into its indexed slot.
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    harmonyMemory[i],
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            RequireFiniteObjective(
                objectiveValues[i]);

            StoppingDecision initializationStop =
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            if (initializationStop.ShouldStop)
            { // Honor the current stop decision before attempting more search work.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    initializationStop,
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the termination handling within the positive stop branch.
        } // Finish the current indexed update before advancing i.

        double[] improvisedHarmony =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        for (int improvisation = 1;
             improvisation <= parameters.MaximumImprovisations;
             improvisation++)
        { // Process the current item selected by the improvisation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            double hmcr =
                SampleTruncatedNormal(
                    context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                    meanHmcr,
                    SelfAdaptiveGlobalBestHarmonySearchParameters
                        .HarmonyMemoryConsiderationRateStandardDeviation,
                    SelfAdaptiveGlobalBestHarmonySearchParameters
                        .HarmonyMemoryConsiderationRateMinimum,
                    SelfAdaptiveGlobalBestHarmonySearchParameters
                        .HarmonyMemoryConsiderationRateMaximum);

            double par =
                SampleTruncatedNormal(
                    context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                    meanPar,
                    SelfAdaptiveGlobalBestHarmonySearchParameters
                        .PitchAdjustmentRateStandardDeviation,
                    SelfAdaptiveGlobalBestHarmonySearchParameters
                        .PitchAdjustmentRateMinimum,
                    SelfAdaptiveGlobalBestHarmonySearchParameters
                        .PitchAdjustmentRateMaximum);

            int bestIndex = // Keep the best index available while comparing subsequent candidates.
                FindBestIndex(
                    objectiveValues, // Pass the objective coordinates to FindBestIndex.
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            int currentWorst =
                FindWorstIndex(
                    objectiveValues, // Pass the objective coordinates to FindWorstIndex.
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            double currentMinimumBandwidth =
                double.PositiveInfinity;

            double currentMaximumBandwidth =
                double.NegativeInfinity;

            for (int coordinate = 0; // Index this pass using the number of decision coordinates as its boundary.
                 coordinate < dimension;
                 coordinate++)
            { // Process the current item selected by the coordinate index.
                double bandwidth =
                    parameters.GetPitchAdjustmentBandwidth(
                        improvisation,
                        coordinateSpans[coordinate]);

                currentMinimumBandwidth =
                    Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                        currentMinimumBandwidth,
                        bandwidth);

                currentMaximumBandwidth =
                    Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                        currentMaximumBandwidth,
                        bandwidth);
            } // Finish the current indexed update before advancing coordinate.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new SelfAdaptiveGlobalBestHarmonySearchState(
                    Iteration: improvisation - 1, // Supply the iteration value explicitly at this interface boundary.
                    Phase: HarmonySearchPhase.Improvisation,
                    HarmonyMemorySize: harmonyMemorySize,
                    TotalImprovisations: improvisation - 1,
                    ReplacedWorstHarmony: false,
                    HarmonyMemoryConsiderationRate: hmcr,
                    PitchAdjustmentRate: par,
                    MeanHarmonyMemoryConsiderationRate: meanHmcr,
                    MeanPitchAdjustmentRate: meanPar,
                    LearningPeriodPosition: learningPeriodPosition,
                    SuccessfulSamplesInCurrentLearningPeriod:
                        successfulHmcr.Count,
                    LearningUpdates: learningUpdates,
                    LastCompletedLearningPeriodSuccessfulSamples:
                        lastCompletedLearningPeriodSuccessfulSamples,
                    MinimumCurrentBandwidth:
                        currentMinimumBandwidth,
                    MaximumCurrentBandwidth:
                        currentMaximumBandwidth,
                    MemoryBestFitness: // Capture the indexed entry from the objective coordinates in the state snapshot.
                        objectiveValues[bestIndex],
                    MemoryWorstFitness: // Capture the indexed entry from the objective coordinates in the state snapshot.
                        objectiveValues[currentWorst]);

            ImproviseHarmony(
                harmonyMemory,
                bestIndex,
                improvisedHarmony,
                hmcr,
                par,
                improvisation,
                coordinateSpans,
                parameters, // Pass the method-specific settings to ImproviseHarmony.
                searchSpace, // Pass the search-space representation and bounds to ImproviseHarmony.
                context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

            double candidateObjective = // Compute the proposed candidate objective once for the operations that follow.
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    improvisedHarmony,
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            RequireFiniteObjective(
                candidateObjective); // Pass the proposed candidate objective to RequireFiniteObjective.

            currentWorst =
                FindWorstIndex(
                    objectiveValues, // Pass the objective coordinates to FindWorstIndex.
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            bool replacedWorst =
                problem.Sense.IsBetter(
                    candidateObjective, // Pass the proposed candidate objective to IsBetter.
                    objectiveValues[currentWorst]);

            if (replacedWorst)
            {
                improvisedHarmony.AsSpan().CopyTo(
                    harmonyMemory[currentWorst]);

                objectiveValues[currentWorst] = // Write the indexed entry from the objective coordinates into its indexed slot.
                    candidateObjective;

                successfulHmcr.Add(
                    hmcr);

                successfulPar.Add(
                    par);
            }

            learningPeriodPosition++;

            if (learningPeriodPosition ==
                parameters.LearningPeriod)
            {
                lastCompletedLearningPeriodSuccessfulSamples =
                    successfulHmcr.Count;

                if (successfulHmcr.Count > 0)
                { // Apply the case selected by the size of the inputs or current state.
                    meanHmcr =
                        Average(
                            successfulHmcr);

                    meanPar =
                        Average(
                            successfulPar);
                } // Finish processing the size-dependent case.

                successfulHmcr.Clear();
                successfulPar.Clear();
                learningPeriodPosition = 0;
                learningUpdates++;
            }

            bestIndex =
                FindBestIndex(
                    objectiveValues, // Pass the objective coordinates to FindBestIndex.
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            int worstIndex = // Record the worst index for later lookup or update.
                FindWorstIndex(
                    objectiveValues, // Pass the objective coordinates to FindWorstIndex.
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new SelfAdaptiveGlobalBestHarmonySearchState(
                    Iteration: improvisation, // Supply the iteration value explicitly at this interface boundary.
                    Phase: HarmonySearchPhase.CompletedImprovisation,
                    HarmonyMemorySize: harmonyMemorySize,
                    TotalImprovisations: improvisation,
                    ReplacedWorstHarmony: replacedWorst,
                    HarmonyMemoryConsiderationRate: hmcr,
                    PitchAdjustmentRate: par,
                    MeanHarmonyMemoryConsiderationRate: meanHmcr,
                    MeanPitchAdjustmentRate: meanPar,
                    LearningPeriodPosition: learningPeriodPosition,
                    SuccessfulSamplesInCurrentLearningPeriod:
                        successfulHmcr.Count,
                    LearningUpdates: learningUpdates,
                    LastCompletedLearningPeriodSuccessfulSamples:
                        lastCompletedLearningPeriodSuccessfulSamples,
                    MinimumCurrentBandwidth:
                        currentMinimumBandwidth,
                    MaximumCurrentBandwidth:
                        currentMaximumBandwidth,
                    MemoryBestFitness: // Capture the indexed entry from the objective coordinates in the state snapshot.
                        objectiveValues[bestIndex],
                    MemoryWorstFitness: // Capture the indexed entry from the objective coordinates in the state snapshot.
                        objectiveValues[worstIndex]);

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
            StoppingDecision.Stop(
                "MaximumSelfAdaptiveGlobalBestHarmonySearchImprovisations",
                "The configured Self-Adaptive Global-best Harmony Search improvisation limit was reached."),
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static void ImproviseHarmony(
        double[][] harmonyMemory,
        int bestIndex,
        Span<double> destination,
        double harmonyMemoryConsiderationRate,
        double pitchAdjustmentRate,
        int generation,
        ReadOnlySpan<double> coordinateSpans,
        SelfAdaptiveGlobalBestHarmonySearchParameters parameters,
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Limit intermediate state for ImproviseHarmony to the current operation.
        ReadOnlySpan<double> lowerBounds =
            searchSpace.LowerBounds;

        ReadOnlySpan<double> upperBounds =
            searchSpace.UpperBounds;

        for (int coordinate = 0; // Walk the decision coordinates in representation order.
             coordinate < destination.Length;
             coordinate++)
        { // Process the current item selected by the coordinate index.
            bool memoryConsideration =
                random.NextDouble() <
                harmonyMemoryConsiderationRate;

            double value;

            if (memoryConsideration)
            { // Keep the work that requires this condition separate from its alternative.
                int sourceHarmony =
                    random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                        harmonyMemory.Length);

                value =
                    harmonyMemory[sourceHarmony][coordinate];

                double bandwidth =
                    parameters.GetPitchAdjustmentBandwidth(
                        generation, // Pass the current generation index to GetPitchAdjustmentBandwidth.
                        coordinateSpans[coordinate]);

                double direction =
                    random.NextDouble() < 0.5
                        ? -1.0
                        : 1.0;

                value +=
                    direction *
                    random.NextDouble() *
                    bandwidth;

                if (random.NextDouble() <
                    pitchAdjustmentRate)
                {
                    value =
                        harmonyMemory[bestIndex][coordinate];
                }
            } // Finish the selected case before the common continuation.
            else
            { // Handle the complementary case after the preceding condition failed.
                double lower = // Read the lower bound from the relevant indexed position.
                    lowerBounds[coordinate];

                double upper = // Read the upper bound from the relevant indexed position.
                    upperBounds[coordinate];

                value =
                    lower + // Include the lower bound as an additive contribution.
                    (random.NextDouble() *
                     (upper - lower));
            } // Finish the alternative path before continuing.

            if (!double.IsFinite(value)) // Guard against NaN or infinite values before subsequent numerical work.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Self-Adaptive Global-best Harmony Search produced a non-finite coordinate.");
            } // Keep the validation failure inside the guard condition.

            destination[coordinate] =
                value;
        } // Finish the current indexed update before advancing coordinate.

        // The literature defines SGHS for bounded continuous test problems.
        // Final clamping is the platform's explicit boundary-repair policy.
        searchSpace.Clamp(
            destination);
    } // Return control to the caller after ImproviseHarmony completes.

    private static double SampleTruncatedNormal(
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        double mean,
        double standardDeviation,
        double minimum,
        double maximum)
    { // Draw the values required by the sampling operation.
        while (true)
        { // Perform one pass while the loop condition still permits progress.
            double firstUniform;

            do
            { // Attempt the work before checking whether another pass is needed.
                firstUniform =
                    random.NextDouble();
            } // Evaluate the continuation rule after completing this attempt.
            while (firstUniform <= 0.0);

            double secondUniform =
                random.NextDouble();

            double standardNormal =
                Math.Sqrt( // Take the square root of the expression assembled below.
                    -2.0 *
                    Math.Log(
                        firstUniform)) *
                Math.Cos(
                    2.0 *
                    Math.PI *
                    secondUniform);

            double sample =
                mean + // Include the current mean as an additive contribution.
                (standardDeviation *
                 standardNormal);

            if (sample >= minimum &&
                sample <= maximum)
            {
                return sample;
            }
        } // Return to the condition before attempting another pass.
    } // End the sampling operation with the resulting value or output slots.

    private static double Average(
        List<double> values)
    { // Prepare the local state needed to produce the result of Average.
        double sum = 0.0; // Initialize the running sum before accumulating contributions.

        for (int i = 0;
             i < values.Count;
             i++)
        { // Process the current item selected by the i index.
            sum += // Accumulate this contribution in the running sum.
                values[i];
        } // Finish the current indexed update before advancing i.

        return
            sum /
            values.Count;
    } // End Average after resolving its result or failure path.

    private static int FindBestIndex(
        ReadOnlySpan<double> objectiveValues,
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of FindBestIndex.
        int bestIndex = 0; // Keep the best index available while comparing subsequent candidates.

        for (int i = 1; i < objectiveValues.Length; i++)
        { // Process the current item selected by the i index.
            if (sense.IsBetter( // Use the optimization direction to decide whether the proposed value improves the reference.
                objectiveValues[i],
                objectiveValues[bestIndex]))
            { // Enter the replacement path only for a better objective under the configured sense.
                bestIndex = i;
            } // Keep the improvement update within the successful comparison branch.
        } // Finish the current indexed update before advancing i.

        return bestIndex;
    } // End FindBestIndex after resolving its result or failure path.

    private static int FindWorstIndex(
        ReadOnlySpan<double> objectiveValues,
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of FindWorstIndex.
        int worstIndex = 0; // Record the worst index for later lookup or update.

        for (int i = 1; i < objectiveValues.Length; i++)
        { // Process the current item selected by the i index.
            if (sense.IsBetter( // Use the optimization direction to decide whether the proposed value improves the reference.
                objectiveValues[worstIndex],
                objectiveValues[i]))
            { // Enter the replacement path only for a better objective under the configured sense.
                worstIndex = i;
            } // Keep the improvement update within the successful comparison branch.
        } // Finish the current indexed update before advancing i.

        return worstIndex;
    } // End FindWorstIndex after resolving its result or failure path.

    private static void RequireFiniteObjective(
        double objective)
    { // Limit intermediate state for RequireFiniteObjective to the current operation.
        if (!double.IsFinite(objective))
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Self-Adaptive Global-best Harmony Search requires finite objective values.");
        } // Keep the validation failure inside the guard condition.
    } // Return control to the caller after RequireFiniteObjective completes.
} // End the scope of the members that make up SelfAdaptiveGlobalBestHarmonySearchOptimizer.
