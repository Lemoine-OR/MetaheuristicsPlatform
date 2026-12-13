using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch;

/// <summary>
/// Improved Harmony Search following Mahdavi, Fesanghary and Damangir (2007).
/// </summary>
/// <remarks>
/// The canonical 2001 Harmony Search optimizer remains a separate stable public identity.
/// IHS keeps HMCR fixed and dynamically schedules PAR and bw with the published equations.
/// </remarks>
public sealed class ImprovedHarmonySearchOptimizer :
    IMetaheuristic<double[], ImprovedHarmonySearchParameters>
{ // Keep the implementation and owned state for ImprovedHarmonySearchOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.ImprovedHarmonySearch,
            Name = "Improved Harmony Search",
            Acronym = "IHS",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Other,
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.MemoryBased |
                MetaheuristicMechanism.Adaptive,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
            [
                HarmonySearchReferences.MahdaviFesangharyDamangir2007
            ]
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public ImprovedHarmonySearchParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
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

        if (problem is not ISpanContinuousOptimizationProblem continuousProblem)
        {
            throw new NotSupportedException(
                "Improved Harmony Search requires ISpanContinuousOptimizationProblem.");
        }

        IBoundedContinuousSearchSpace searchSpace =
            continuousProblem.SearchSpace;

        int dimension =
            searchSpace.Dimension;

        if (dimension <= 0)
        {
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Improved Harmony Search requires a positive search-space dimension.");
        }

        int harmonyMemorySize =
            parameters.HarmonyMemorySize;

        double[][] harmonyMemory =
            new double[harmonyMemorySize][];

        double[] objectiveValues =
            new double[harmonyMemorySize];

        for (int i = 0; i < harmonyMemorySize; i++)
        { // Process the current item selected by the i index.
            harmonyMemory[i] =
                new double[dimension];
        } // Finish the current indexed update before advancing i.

        var context =
            new OptimizationContext<double[]>(
                Descriptor,
                problem,
                solutionCloner,
                stoppingCriterion,
                options,
                callback,
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        HarmonySearchState state =
            new(
                Iteration: 0,
                Phase: HarmonySearchPhase.Initialization,
                HarmonyMemorySize: harmonyMemorySize,
                TotalImprovisations: 0,
                ReplacedWorstHarmony: false,
                HarmonyMemoryConsiderationRate:
                    parameters.HarmonyMemoryConsiderationRate,
                PitchAdjustmentRate:
                    parameters.MinimumPitchAdjustmentRate,
                PitchAdjustmentBandwidth:
                    parameters.MaximumPitchAdjustmentBandwidth,
                MemoryBestFitness: null,
                MemoryWorstFitness: null);

        context.Start(state); // Publish the initial state before advancing the search.

        for (int i = 0; i < harmonyMemorySize; i++)
        { // Process the current item selected by the i index.
            searchSpace.Sample(
                context.Random,
                harmonyMemory[i]);

            objectiveValues[i] =
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    harmonyMemory[i],
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            RequireFiniteObjective(
                objectiveValues[i]);

            StoppingDecision initializationStop =
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            if (initializationStop.ShouldStop)
            {
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    initializationStop,
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            }
        } // Finish the current indexed update before advancing i.

        double[] improvisedHarmony =
            new double[dimension];

        for (int improvisation = 1;
             improvisation <= parameters.MaximumImprovisations;
             improvisation++)
        { // Process the current item selected by the improvisation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            double pitchAdjustmentRate =
                parameters.GetPitchAdjustmentRate(
                    improvisation);

            double pitchAdjustmentBandwidth =
                parameters.GetPitchAdjustmentBandwidth(
                    improvisation);

            int currentWorst =
                FindWorstIndex(
                    objectiveValues,
                    problem.Sense);

            state =
                new HarmonySearchState(
                    Iteration: improvisation - 1,
                    Phase: HarmonySearchPhase.Improvisation,
                    HarmonyMemorySize: harmonyMemorySize,
                    TotalImprovisations: improvisation - 1,
                    ReplacedWorstHarmony: false,
                    HarmonyMemoryConsiderationRate:
                        parameters.HarmonyMemoryConsiderationRate,
                    PitchAdjustmentRate:
                        pitchAdjustmentRate,
                    PitchAdjustmentBandwidth:
                        pitchAdjustmentBandwidth,
                    MemoryBestFitness:
                        FindBestObjective(
                            objectiveValues,
                            problem.Sense),
                    MemoryWorstFitness:
                        objectiveValues[currentWorst]);

            ImproviseHarmony(
                harmonyMemory,
                improvisedHarmony,
                parameters.HarmonyMemoryConsiderationRate,
                pitchAdjustmentRate,
                pitchAdjustmentBandwidth,
                searchSpace,
                context.Random);

            double candidateObjective =
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    improvisedHarmony,
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            RequireFiniteObjective(
                candidateObjective);

            currentWorst =
                FindWorstIndex(
                    objectiveValues,
                    problem.Sense);

            bool replacedWorst =
                problem.Sense.IsBetter(
                    candidateObjective,
                    objectiveValues[currentWorst]);

            if (replacedWorst)
            {
                improvisedHarmony.AsSpan().CopyTo(
                    harmonyMemory[currentWorst]);

                objectiveValues[currentWorst] =
                    candidateObjective;
            }

            int bestIndex =
                FindBestIndex(
                    objectiveValues,
                    problem.Sense);

            int worstIndex =
                FindWorstIndex(
                    objectiveValues,
                    problem.Sense);

            state =
                new HarmonySearchState(
                    Iteration: improvisation,
                    Phase: HarmonySearchPhase.CompletedImprovisation,
                    HarmonyMemorySize: harmonyMemorySize,
                    TotalImprovisations: improvisation,
                    ReplacedWorstHarmony: replacedWorst,
                    HarmonyMemoryConsiderationRate:
                        parameters.HarmonyMemoryConsiderationRate,
                    PitchAdjustmentRate:
                        pitchAdjustmentRate,
                    PitchAdjustmentBandwidth:
                        pitchAdjustmentBandwidth,
                    MemoryBestFitness:
                        objectiveValues[bestIndex],
                    MemoryWorstFitness:
                        objectiveValues[worstIndex]);

            context.CompleteIteration(
                objectiveValues[bestIndex],
                state);

            StoppingDecision stop =
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            {
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    stop, // Attach the current termination decision when finalizing the run.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            }
        } // Finish the current indexed update before advancing improvisation.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumImprovedHarmonySearchImprovisations",
                "The configured Improved Harmony Search improvisation limit was reached."),
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static void ImproviseHarmony(
        double[][] harmonyMemory,
        Span<double> destination,
        double harmonyMemoryConsiderationRate,
        double pitchAdjustmentRate,
        double pitchAdjustmentBandwidth,
        IBoundedContinuousSearchSpace searchSpace,
        IRandomSource random)
    {
        ReadOnlySpan<double> lowerBounds =
            searchSpace.LowerBounds;

        ReadOnlySpan<double> upperBounds =
            searchSpace.UpperBounds;

        for (int coordinate = 0;
             coordinate < destination.Length;
             coordinate++)
        { // Process the current item selected by the coordinate index.
            bool memoryConsideration =
                random.NextDouble() <
                harmonyMemoryConsiderationRate;

            double value;

            if (memoryConsideration)
            {
                int sourceHarmony =
                    random.NextInt32(
                        harmonyMemory.Length);

                value =
                    harmonyMemory[sourceHarmony][coordinate];

                bool pitchAdjustment =
                    random.NextDouble() <
                    pitchAdjustmentRate;

                if (pitchAdjustment)
                {
                    double direction =
                        random.NextDouble() < 0.5
                            ? -1.0
                            : 1.0;

                    double distance =
                        random.NextDouble() *
                        pitchAdjustmentBandwidth;

                    value +=
                        direction *
                        distance;
                }
            }
            else
            { // Handle the complementary case after the preceding condition failed.
                double lower =
                    lowerBounds[coordinate];

                double upper =
                    upperBounds[coordinate];

                value =
                    lower +
                    (random.NextDouble() *
                     (upper - lower));
            }

            if (!double.IsFinite(value))
            {
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Improved Harmony Search produced a non-finite improvised coordinate.");
            }

            destination[coordinate] =
                value;
        } // Finish the current indexed update before advancing coordinate.

        searchSpace.Clamp(
            destination);
    }

    private static int FindBestIndex(
        ReadOnlySpan<double> objectiveValues,
        OptimizationSense sense)
    {
        int bestIndex = 0;

        for (int i = 1; i < objectiveValues.Length; i++)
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
        OptimizationSense sense)
    {
        int worstIndex = 0;

        for (int i = 1; i < objectiveValues.Length; i++)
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

    private static double FindBestObjective(
        ReadOnlySpan<double> objectiveValues,
        OptimizationSense sense) =>
        objectiveValues[
            FindBestIndex(
                objectiveValues,
                sense)];

    private static void RequireFiniteObjective(
        double objective)
    {
        if (!double.IsFinite(objective))
        {
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Improved Harmony Search requires finite objective values.");
        }
    }
} // End the scope of the members that make up ImprovedHarmonySearchOptimizer.
