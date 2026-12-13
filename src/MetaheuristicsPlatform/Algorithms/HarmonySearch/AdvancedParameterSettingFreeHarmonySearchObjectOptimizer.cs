using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch;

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
        new()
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
                MetaheuristicMechanism.MemoryBased |
                MetaheuristicMechanism.Adaptive,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
            [
                HarmonySearchReferences
                    .JeongParkGeemSim2020AdvancedParameterSettingFree
            ]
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
            throw new NotSupportedException(
                "The published Object PSF-HS Equation (7) is minimization-only.");
        } // Continue into the operation only when the guard permits it.

        if (problem is not ISpanContinuousOptimizationProblem continuousProblem) // Require the bounded continuous span contract before using its representation-specific path.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new NotSupportedException(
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
            searchSpace);

        int hms =
            parameters.HarmonyMemorySize;

        double[][] harmonyMemory =
            new double[hms][];

        double[] objectiveValues =
            new double[hms];

        for (int row = 0;
             row < hms;
             row++)
        { // Process the current item selected by the row index.
            harmonyMemory[row] =
                new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.
        } // Finish the current indexed update before advancing row.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<double[]>(
                Descriptor,
                problem,
                solutionCloner,
                stoppingCriterion,
                options,
                callback,
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        double bandwidthFraction =
            parameters.InitialPitchAdjustmentBandwidthFractionOfRange;

        AdvancedParameterSettingFreeHarmonySearchObjectState state =
            BuildState(
                iteration: 0,
                phase: HarmonySearchPhase.Initialization,
                isRehearsal: true,
                hms,
                totalImprovisations: 0,
                completedBandwidthBlocks: 0,
                parameters.TargetObjective,
                hmcr: parameters.RehearsalHarmonyMemoryConsiderationRate,
                par: parameters.RehearsalPitchAdjustmentRate,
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

            objectiveValues[row] =
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    harmonyMemory[row],
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            RequireFiniteObjective(
                objectiveValues[row]);

            int bestIndex =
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
            {
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    initializationStop,
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            }
        } // Finish the current indexed update before advancing row.

        double[] candidate =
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
                    context,
                    searchSpace,
                    harmonyMemory,
                    objectiveValues,
                    candidate,
                    parameters.RehearsalHarmonyMemoryConsiderationRate,
                    parameters.RehearsalPitchAdjustmentRate,
                    bandwidthFraction,
                    parameters,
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
            {
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    rehearsalStop,
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            }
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
                objectiveValues);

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
                    objectiveValues);

            double hmcr =
                parameters.GetObjectHarmonyMemoryConsiderationRate(
                    currentMean,
                    lossStart,
                    dimension);

            double par =
                AdvancedParameterSettingFreeHarmonySearchObjectParameters
                    .GetPitchAdjustmentRate(
                        hmcr,
                        dimension);

            totalImprovisations++;
            positionInBlock++;

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                RunOneImprovisation(
                    context,
                    searchSpace,
                    harmonyMemory,
                    objectiveValues,
                    candidate,
                    hmcr,
                    par,
                    bandwidthFraction,
                    parameters,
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
                        objectiveValues);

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
            IBoundedContinuousSearchSpace searchSpace,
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
    {
        int bestIndex =
            FindBestIndex(
                objectiveValues);

        int worstIndex =
            FindWorstIndex(
                objectiveValues);

        double currentMean =
            Mean(
                objectiveValues);

        AdvancedParameterSettingFreeHarmonySearchObjectState state =
            BuildState(
                iteration: totalImprovisations - 1,
                phase: HarmonySearchPhase.Improvisation,
                isRehearsal,
                harmonyMemory.Length,
                totalImprovisations: totalImprovisations - 1,
                completedBandwidthBlocks,
                parameters.TargetObjective,
                hmcr,
                par,
                currentMean,
                lossStart,
                bandwidthFraction,
                replacedWorst: false,
                best: objectiveValues[bestIndex],
                worst: objectiveValues[worstIndex]);

        ImproviseHarmony(
            harmonyMemory,
            candidate,
            hmcr,
            par,
            bandwidthFraction,
            searchSpace,
            context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

        double candidateObjective =
            context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                candidate, // Evaluate the proposed candidate through the run's accounting context.
                state); // Supply the algorithm's state snapshot for this lifecycle operation.

        RequireFiniteObjective(
            candidateObjective);

        worstIndex =
            FindWorstIndex(
                objectiveValues);

        bool replacedWorst =
            candidateObjective <
            objectiveValues[worstIndex];

        if (replacedWorst)
        {
            candidate.AsSpan().CopyTo(
                harmonyMemory[worstIndex]);

            objectiveValues[worstIndex] =
                candidateObjective;
        }

        bestIndex =
            FindBestIndex(
                objectiveValues);

        worstIndex =
            FindWorstIndex(
                objectiveValues);

        return
            BuildState(
                iteration: totalImprovisations,
                phase: HarmonySearchPhase.CompletedImprovisation,
                isRehearsal,
                harmonyMemory.Length,
                totalImprovisations,
                completedBandwidthBlocks,
                parameters.TargetObjective,
                hmcr,
                par,
                Mean(objectiveValues),
                lossStart,
                bandwidthFraction,
                replacedWorst,
                objectiveValues[bestIndex],
                objectiveValues[worstIndex]);
    }

    private static void ImproviseHarmony(
        double[][] harmonyMemory,
        Span<double> destination,
        double hmcr,
        double par,
        double bandwidthFraction,
        IBoundedContinuousSearchSpace searchSpace,
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    {
        ReadOnlySpan<double> lower =
            searchSpace.LowerBounds;

        ReadOnlySpan<double> upper =
            searchSpace.UpperBounds;

        for (int coordinate = 0;
             coordinate < destination.Length;
             coordinate++)
        { // Process the current item selected by the coordinate index.
            double value;

            if (random.NextDouble() <
                hmcr)
            {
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
                         lower[coordinate]);

                    value +=
                        ((2.0 * random.NextDouble()) - 1.0) *
                        bandwidth;
                }
            }
            else
            { // Handle the complementary case after the preceding condition failed.
                value =
                    lower[coordinate] +
                    random.NextDouble() *
                    (upper[coordinate] -
                     lower[coordinate]);
            }

            destination[coordinate] =
                value;
        } // Finish the current indexed update before advancing coordinate.

        searchSpace.Clamp(
            destination);
    }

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
            Iteration: iteration,
            Phase: phase,
            IsRehearsal: isRehearsal,
            HarmonyMemorySize: hms,
            TotalImprovisations: totalImprovisations,
            CompletedAdaptiveBandwidthBlocks: completedBandwidthBlocks,
            TargetObjective: target,
            HarmonyMemoryConsiderationRate: hmcr,
            PitchAdjustmentRate: par,
            CurrentHarmonyMemoryMean: mean,
            LossStart: lossStart,
            CurrentBandwidthFractionOfRange: bandwidthFraction,
            ReplacedWorstHarmony: replacedWorst,
            MemoryBestFitness: best,
            MemoryWorstFitness: worst);

    private static double Mean(
        ReadOnlySpan<double> values)
    {
        double sum = 0.0;

        for (int i = 0;
             i < values.Length;
             i++)
        { // Process the current item selected by the i index.
            sum +=
                values[i];
        } // Finish the current indexed update before advancing i.

        return
            sum /
            values.Length;
    }

    private static int FindBestIndex(
        ReadOnlySpan<double> values)
    {
        int index = 0;

        for (int i = 1;
             i < values.Length;
             i++)
        { // Process the current item selected by the i index.
            if (values[i] <
                values[index])
            {
                index = i;
            }
        } // Finish the current indexed update before advancing i.

        return index;
    }

    private static int FindWorstIndex(
        ReadOnlySpan<double> values)
    {
        int index = 0;

        for (int i = 1;
             i < values.Length;
             i++)
        { // Process the current item selected by the i index.
            if (values[i] >
                values[index])
            {
                index = i;
            }
        } // Finish the current indexed update before advancing i.

        return index;
    }

    private static void ValidateFinitePositiveSpans(
        IBoundedContinuousSearchSpace searchSpace)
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
                lower[i];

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
    {
        if (!double.IsFinite(objective))
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Object Advanced PSF-HS requires finite objective values.");
        } // Keep the validation failure inside the guard condition.
    }
} // End the scope of the members that make up AdvancedParameterSettingFreeHarmonySearchObjectOptimizer.
