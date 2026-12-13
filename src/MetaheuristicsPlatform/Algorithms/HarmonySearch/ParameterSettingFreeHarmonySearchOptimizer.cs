using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch;

/// <summary>
/// Parameter-Setting-Free Harmony Search following Geem and Sim (2010).
/// </summary>
/// <remarks>
/// PSF-HS augments Harmony Memory with an Operation Type Matrix. During rehearsal,
/// HMCR and PAR are fixed at 0.5. During performance, each decision variable gets
/// its own HMCR/PAR from the operation types currently stored in the OTM.
/// </remarks>
public sealed class ParameterSettingFreeHarmonySearchOptimizer :
    IMetaheuristic<double[], ParameterSettingFreeHarmonySearchParameters>
{ // Keep the implementation and owned state for ParameterSettingFreeHarmonySearchOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.ParameterSettingFreeHarmonySearch,
            Name = "Parameter-Setting-Free Harmony Search",
            Acronym = "PSF-HS",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Other,
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.MemoryBased |
                MetaheuristicMechanism.Adaptive,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
            [
                HarmonySearchReferences.GeemSim2010ParameterSettingFree
            ]
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public ParameterSettingFreeHarmonySearchParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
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
            throw new NotSupportedException(
                "Parameter-Setting-Free Harmony Search requires ISpanContinuousOptimizationProblem.");
        } // Continue into the operation only when the guard permits it.

        IBoundedContinuousSearchSpace searchSpace =
            continuousProblem.SearchSpace;

        int dimension =
            searchSpace.Dimension;

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Parameter-Setting-Free Harmony Search requires a positive search-space dimension.");
        } // Continue into the operation only when the guard permits it.

        int harmonyMemorySize =
            parameters.HarmonyMemorySize;

        int rehearsalImprovisations =
            parameters.GetRehearsalImprovisations();

        double[][] harmonyMemory =
            new double[harmonyMemorySize][];

        double[] objectiveValues =
            new double[harmonyMemorySize];

        var operationTypeMemory =
            new ParameterSettingFreeHarmonySearchOperationType[
                harmonyMemorySize,
                dimension];

        for (int row = 0;
             row < harmonyMemorySize;
             row++)
        { // Process the current item selected by the row index.
            harmonyMemory[row] =
                new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

            for (int coordinate = 0;
                 coordinate < dimension;
                 coordinate++)
            { // Process the current item selected by the coordinate index.
                operationTypeMemory[row, coordinate] =
                    ParameterSettingFreeHarmonySearchOperationType.RandomSelection;
            } // Finish the current indexed update before advancing coordinate.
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

        ParameterSettingFreeHarmonySearchState state =
            BuildState(
                iteration: 0,
                phase: HarmonySearchPhase.Initialization,
                stage: ParameterSettingFreeHarmonySearchStage.RandomTuning,
                harmonyMemorySize,
                totalImprovisations: 0,
                rehearsalImprovisations,
                operationTypeMemory,
                fixedHmcr:
                    ParameterSettingFreeHarmonySearchParameters
                        .RehearsalHarmonyMemoryConsiderationRate,
                fixedPar:
                    ParameterSettingFreeHarmonySearchParameters
                        .RehearsalPitchAdjustmentRate,
                replacedWorstHarmony: false,
                memoryBestFitness: null,
                memoryWorstFitness: null);

        context.Start(state); // Publish the initial state before advancing the search.

        for (int row = 0;
             row < harmonyMemorySize;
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

        var candidateOperations =
            new ParameterSettingFreeHarmonySearchOperationType[
                dimension];

        double[] hmcr =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        double[] par =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        for (int improvisation = 1;
             improvisation <= parameters.MaximumImprovisations;
             improvisation++)
        { // Process the current item selected by the improvisation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            ParameterSettingFreeHarmonySearchStage stage =
                improvisation <= rehearsalImprovisations
                    ? ParameterSettingFreeHarmonySearchStage.Rehearsal
                    : ParameterSettingFreeHarmonySearchStage.Performance;

            if (stage ==
                ParameterSettingFreeHarmonySearchStage.Rehearsal)
            {
                Array.Fill(
                    hmcr,
                    ParameterSettingFreeHarmonySearchParameters
                        .RehearsalHarmonyMemoryConsiderationRate);

                Array.Fill(
                    par,
                    ParameterSettingFreeHarmonySearchParameters
                        .RehearsalPitchAdjustmentRate);
            }
            else
            { // Handle the complementary case after the preceding condition failed.
                CalculateAdaptiveRates(
                    operationTypeMemory,
                    hmcr,
                    par);
            }

            int worstIndex =
                FindWorstIndex(
                    objectiveValues,
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                BuildState(
                    iteration: improvisation - 1,
                    phase: HarmonySearchPhase.Improvisation,
                    stage,
                    harmonyMemorySize,
                    totalImprovisations: improvisation - 1,
                    rehearsalImprovisations,
                    operationTypeMemory,
                    hmcr,
                    par,
                    replacedWorstHarmony: false,
                    memoryBestFitness:
                        objectiveValues[
                            FindBestIndex(
                                objectiveValues,
                                problem.Sense)], // Carry the problem's minimize or maximize direction into this operation.
                    memoryWorstFitness:
                        objectiveValues[worstIndex]);

            ImproviseHarmony(
                harmonyMemory,
                candidate,
                candidateOperations,
                hmcr,
                par,
                parameters.PitchAdjustmentBandwidthFractionOfRange,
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
                    objectiveValues,
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            bool replacedWorst =
                problem.Sense.IsBetter(
                    candidateObjective,
                    objectiveValues[worstIndex]);

            if (replacedWorst)
            {
                candidate.AsSpan().CopyTo(
                    harmonyMemory[worstIndex]);

                objectiveValues[worstIndex] =
                    candidateObjective;

                for (int coordinate = 0;
                     coordinate < dimension;
                     coordinate++)
                { // Process the current item selected by the coordinate index.
                    operationTypeMemory[worstIndex, coordinate] =
                        candidateOperations[coordinate];
                } // Finish the current indexed update before advancing coordinate.
            }

            int bestIndex =
                FindBestIndex(
                    objectiveValues,
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            worstIndex =
                FindWorstIndex(
                    objectiveValues,
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            if (stage ==
                ParameterSettingFreeHarmonySearchStage.Performance)
            {
                CalculateAdaptiveRates(
                    operationTypeMemory,
                    hmcr,
                    par);
            }

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                BuildState(
                    iteration: improvisation,
                    phase: HarmonySearchPhase.CompletedImprovisation,
                    stage,
                    harmonyMemorySize,
                    totalImprovisations: improvisation,
                    rehearsalImprovisations,
                    operationTypeMemory,
                    hmcr,
                    par,
                    replacedWorstHarmony: replacedWorst,
                    memoryBestFitness:
                        objectiveValues[bestIndex],
                    memoryWorstFitness:
                        objectiveValues[worstIndex]);

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                objectiveValues[bestIndex],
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
                "MaximumParameterSettingFreeHarmonySearchImprovisations",
                "The configured Parameter-Setting-Free Harmony Search improvisation limit was reached."),
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static void CalculateAdaptiveRates(
        ParameterSettingFreeHarmonySearchOperationType[,] operationTypeMemory,
        Span<double> hmcr,
        Span<double> par)
    {
        int rows =
            operationTypeMemory.GetLength(0);

        int dimension =
            operationTypeMemory.GetLength(1);

        for (int coordinate = 0;
             coordinate < dimension;
             coordinate++)
        { // Process the current item selected by the coordinate index.
            int memoryCount = 0;
            int pitchCount = 0;

            for (int row = 0;
                 row < rows;
                 row++)
            { // Process the current item selected by the row index.
                switch (operationTypeMemory[row, coordinate])
                {
                    case ParameterSettingFreeHarmonySearchOperationType.MemoryConsideration:
                        memoryCount++;
                        break;

                    case ParameterSettingFreeHarmonySearchOperationType.PitchAdjustment:
                        pitchCount++;
                        break;
                }
            } // Finish the current indexed update before advancing row.

            int memoryOrPitch =
                memoryCount +
                pitchCount;

            hmcr[coordinate] =
                (double)memoryOrPitch /
                rows;

            // The paper's PAR denominator is count(Memory or Pitch).
            // If that count is zero, HMCR is exactly zero and the pitch branch
            // is unreachable. PAR=0 is the platform's explicit defensive
            // completion of this otherwise undefined 0/0 corner case.
            par[coordinate] =
                memoryOrPitch == 0
                    ? 0.0
                    : (double)pitchCount /
                      memoryOrPitch;
        } // Finish the current indexed update before advancing coordinate.
    }

    private static void ImproviseHarmony(
        double[][] harmonyMemory,
        Span<double> destination,
        Span<ParameterSettingFreeHarmonySearchOperationType> operations,
        ReadOnlySpan<double> hmcr,
        ReadOnlySpan<double> par,
        double bandwidthFraction,
        IBoundedContinuousSearchSpace searchSpace,
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    {
        ReadOnlySpan<double> lowerBounds =
            searchSpace.LowerBounds;

        ReadOnlySpan<double> upperBounds =
            searchSpace.UpperBounds;

        for (int coordinate = 0;
             coordinate < destination.Length;
             coordinate++)
        { // Process the current item selected by the coordinate index.
            double lower =
                lowerBounds[coordinate];

            double upper =
                upperBounds[coordinate];

            double value;

            if (random.NextDouble() <
                hmcr[coordinate])
            {
                int sourceHarmony =
                    random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                        harmonyMemory.Length);

                value =
                    harmonyMemory[sourceHarmony][coordinate];

                if (random.NextDouble() <
                    par[coordinate])
                {
                    double bandwidth =
                        bandwidthFraction *
                        (upper - lower);

                    value +=
                        ((2.0 * random.NextDouble()) - 1.0) *
                        bandwidth;

                    operations[coordinate] =
                        ParameterSettingFreeHarmonySearchOperationType.PitchAdjustment;
                }
                else
                { // Handle the complementary case after the preceding condition failed.
                    operations[coordinate] =
                        ParameterSettingFreeHarmonySearchOperationType.MemoryConsideration;
                }
            }
            else
            { // Handle the complementary case after the preceding condition failed.
                value =
                    lower +
                    (random.NextDouble() *
                     (upper - lower));

                operations[coordinate] =
                    ParameterSettingFreeHarmonySearchOperationType.RandomSelection;
            }

            if (!double.IsFinite(value))
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Parameter-Setting-Free Harmony Search produced a non-finite coordinate.");
            } // Keep the validation failure inside the guard condition.

            destination[coordinate] =
                value;
        } // Finish the current indexed update before advancing coordinate.

        searchSpace.Clamp(
            destination);
    }

    private static ParameterSettingFreeHarmonySearchState BuildState(
        int iteration,
        HarmonySearchPhase phase,
        ParameterSettingFreeHarmonySearchStage stage,
        int harmonyMemorySize,
        int totalImprovisations,
        int rehearsalImprovisations,
        ParameterSettingFreeHarmonySearchOperationType[,] operationTypeMemory,
        double fixedHmcr,
        double fixedPar,
        bool replacedWorstHarmony,
        double? memoryBestFitness,
        double? memoryWorstFitness)
    {
        return BuildState(
            iteration,
            phase,
            stage,
            harmonyMemorySize,
            totalImprovisations,
            rehearsalImprovisations,
            operationTypeMemory,
            ReadOnlySpan<double>.Empty,
            ReadOnlySpan<double>.Empty,
            replacedWorstHarmony,
            memoryBestFitness,
            memoryWorstFitness,
            fixedHmcr,
            fixedPar);
    }

    private static ParameterSettingFreeHarmonySearchState BuildState(
        int iteration,
        HarmonySearchPhase phase,
        ParameterSettingFreeHarmonySearchStage stage,
        int harmonyMemorySize,
        int totalImprovisations,
        int rehearsalImprovisations,
        ParameterSettingFreeHarmonySearchOperationType[,] operationTypeMemory,
        ReadOnlySpan<double> hmcr,
        ReadOnlySpan<double> par,
        bool replacedWorstHarmony,
        double? memoryBestFitness,
        double? memoryWorstFitness,
        double? fixedHmcr = null,
        double? fixedPar = null)
    {
        int randomCount = 0;
        int memoryCount = 0;
        int pitchCount = 0;

        foreach (ParameterSettingFreeHarmonySearchOperationType operation
                 in operationTypeMemory)
        { // Handle the current operation from the input sequence.
            switch (operation)
            {
                case ParameterSettingFreeHarmonySearchOperationType.RandomSelection:
                    randomCount++;
                    break;

                case ParameterSettingFreeHarmonySearchOperationType.MemoryConsideration:
                    memoryCount++;
                    break;

                case ParameterSettingFreeHarmonySearchOperationType.PitchAdjustment:
                    pitchCount++;
                    break;
            }
        } // Finish the current operation before advancing the sequence.

        double minimumHmcr =
            fixedHmcr ??
            (hmcr.Length == 0
                ? 0.0
                : Minimum(hmcr));

        double maximumHmcr =
            fixedHmcr ??
            (hmcr.Length == 0
                ? 0.0
                : Maximum(hmcr));

        double minimumPar =
            fixedPar ??
            (par.Length == 0
                ? 0.0
                : Minimum(par));

        double maximumPar =
            fixedPar ??
            (par.Length == 0
                ? 0.0
                : Maximum(par));

        return new ParameterSettingFreeHarmonySearchState(
            Iteration: iteration,
            Phase: phase,
            Stage: stage,
            HarmonyMemorySize: harmonyMemorySize,
            TotalImprovisations: totalImprovisations,
            RehearsalImprovisations: rehearsalImprovisations,
            RandomOperationCount: randomCount,
            MemoryOperationCount: memoryCount,
            PitchOperationCount: pitchCount,
            MinimumHarmonyMemoryConsiderationRate: minimumHmcr,
            MaximumHarmonyMemoryConsiderationRate: maximumHmcr,
            MinimumPitchAdjustmentRate: minimumPar,
            MaximumPitchAdjustmentRate: maximumPar,
            ReplacedWorstHarmony: replacedWorstHarmony,
            MemoryBestFitness: memoryBestFitness,
            MemoryWorstFitness: memoryWorstFitness);
    }

    private static double Minimum(
        ReadOnlySpan<double> values)
    {
        double result =
            values[0];

        for (int i = 1;
             i < values.Length;
             i++)
        { // Process the current item selected by the i index.
            result =
                Math.Min(
                    result,
                    values[i]);
        } // Finish the current indexed update before advancing i.

        return result;
    }

    private static double Maximum(
        ReadOnlySpan<double> values)
    {
        double result =
            values[0];

        for (int i = 1;
             i < values.Length;
             i++)
        { // Process the current item selected by the i index.
            result =
                Math.Max(
                    result,
                    values[i]);
        } // Finish the current indexed update before advancing i.

        return result;
    }

    private static int FindBestIndex(
        ReadOnlySpan<double> objectiveValues,
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    {
        int bestIndex = 0;

        for (int i = 1;
             i < objectiveValues.Length;
             i++)
        { // Process the current item selected by the i index.
            if (sense.IsBetter(
                objectiveValues[i],
                objectiveValues[bestIndex]))
            {
                bestIndex = i;
            }
        } // Finish the current indexed update before advancing i.

        return bestIndex;
    }

    private static int FindWorstIndex(
        ReadOnlySpan<double> objectiveValues,
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    {
        int worstIndex = 0;

        for (int i = 1;
             i < objectiveValues.Length;
             i++)
        { // Process the current item selected by the i index.
            if (sense.IsBetter(
                objectiveValues[worstIndex],
                objectiveValues[i]))
            {
                worstIndex = i;
            }
        } // Finish the current indexed update before advancing i.

        return worstIndex;
    }

    private static void RequireFiniteObjective(
        double objective)
    {
        if (!double.IsFinite(objective))
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Parameter-Setting-Free Harmony Search requires finite objective values.");
        } // Keep the validation failure inside the guard condition.
    }
} // End the scope of the members that make up ParameterSettingFreeHarmonySearchOptimizer.
