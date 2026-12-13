using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch;

/// <summary>Implements Novel Self-Adaptive Harmony Search for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free minimization.</remarks>
public sealed class NovelSelfAdaptiveHarmonySearchOptimizer :
    IMetaheuristic<double[], NovelSelfAdaptiveHarmonySearchParameters>
{ // Keep the implementation and owned state for NovelSelfAdaptiveHarmonySearchOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.NovelSelfAdaptiveHarmonySearch,
            Name = "Novel Self-Adaptive Harmony Search",
            Acronym = "NSHS",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Other,
            Mechanisms = MetaheuristicMechanism.MemoryBased | MetaheuristicMechanism.Adaptive,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [ HarmonySearchReferences.Luo2013NovelSelfAdaptive ]
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public NovelSelfAdaptiveHarmonySearchParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        NovelSelfAdaptiveHarmonySearchParameters parameters, // Algorithm-specific configuration for this run.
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

        if (problem.Sense != OptimizationSense.Minimize)
        {
            throw new NotSupportedException(
                "This published Harmony Search variant is implemented for minimization only.");
        }

        if (problem is not ISpanContinuousOptimizationProblem continuousProblem)
        {
            throw new NotSupportedException(
                "Novel Self-Adaptive Harmony Search requires ISpanContinuousOptimizationProblem.");
        }

        IBoundedContinuousSearchSpace searchSpace = continuousProblem.SearchSpace;
        int dimension = searchSpace.Dimension;
        if (dimension <= 0)
        {
            throw new InvalidOperationException("Positive dimension required.");
        }

        int harmonyMemorySize = parameters.HarmonyMemorySize;
        double[][] harmonyMemory = new double[harmonyMemorySize][];
        double[] objectiveValues = new double[harmonyMemorySize];
        for (int i = 0; i < harmonyMemorySize; i++)
        { // Process the current item selected by the i index.
            harmonyMemory[i] = new double[dimension];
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
                HarmonyMemoryConsiderationRate: parameters.HarmonyMemoryConsiderationRate,
                PitchAdjustmentRate: parameters.ReportedPitchAdjustmentRate,
                PitchAdjustmentBandwidth: parameters.ReportedPitchAdjustmentBandwidth,
                MemoryBestFitness: null,
                MemoryWorstFitness: null);

        context.Start(state); // Publish the initial state before advancing the search.

        for (int i = 0; i < harmonyMemorySize; i++)
        { // Process the current item selected by the i index.
            searchSpace.Sample(context.Random, harmonyMemory[i]);
            objectiveValues[i] = context.Evaluate(harmonyMemory[i], state);
            RequireFiniteObjective(objectiveValues[i]);

            StoppingDecision initializationStop = context.EvaluateStopping(state);
            if (initializationStop.ShouldStop)
            {
                return context.Complete(initializationStop, state);
            }
        } // Finish the current indexed update before advancing i.

        double[] candidate = new double[dimension];

        for (int improvisation = 1;
             improvisation <= parameters.MaximumImprovisations;
             improvisation++)
        { // Process the current item selected by the improvisation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int worstIndex = FindWorstIndex(objectiveValues, problem.Sense);
            int bestIndex = FindBestIndex(objectiveValues, problem.Sense);

            state =
                new HarmonySearchState(
                    Iteration: improvisation - 1,
                    Phase: HarmonySearchPhase.Improvisation,
                    HarmonyMemorySize: harmonyMemory.Length,
                    TotalImprovisations: improvisation - 1,
                    ReplacedWorstHarmony: false,
                    HarmonyMemoryConsiderationRate: parameters.HarmonyMemoryConsiderationRate,
                    PitchAdjustmentRate: parameters.ReportedPitchAdjustmentRate,
                    PitchAdjustmentBandwidth: parameters.ReportedPitchAdjustmentBandwidth,
                    MemoryBestFitness: objectiveValues[bestIndex],
                    MemoryWorstFitness: objectiveValues[worstIndex]);

            ImproviseHarmony(
                harmonyMemory,
                objectiveValues,
                candidate,
                parameters,
                searchSpace,
                context.Random,
                improvisation);

            double candidateObjective = context.Evaluate(candidate, state);
            RequireFiniteObjective(candidateObjective);

            worstIndex = FindWorstIndex(objectiveValues, problem.Sense);
            double replacedObjective = objectiveValues[worstIndex];
            bool replacedWorst =
                problem.Sense.IsBetter(candidateObjective, replacedObjective);

            if (replacedWorst)
            {
                candidate.AsSpan().CopyTo(harmonyMemory[worstIndex]);
                objectiveValues[worstIndex] = candidateObjective;
            }

            bestIndex = FindBestIndex(objectiveValues, problem.Sense);
            worstIndex = FindWorstIndex(objectiveValues, problem.Sense);

            state =
                new HarmonySearchState(
                    Iteration: improvisation,
                    Phase: HarmonySearchPhase.CompletedImprovisation,
                    HarmonyMemorySize: harmonyMemory.Length,
                    TotalImprovisations: improvisation,
                    ReplacedWorstHarmony: replacedWorst,
                    HarmonyMemoryConsiderationRate: parameters.HarmonyMemoryConsiderationRate,
                    PitchAdjustmentRate: parameters.ReportedPitchAdjustmentRate,
                    PitchAdjustmentBandwidth: parameters.ReportedPitchAdjustmentBandwidth,
                    MemoryBestFitness: objectiveValues[bestIndex],
                    MemoryWorstFitness: objectiveValues[worstIndex]);

            context.CompleteIteration(objectiveValues[bestIndex], state);

            StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            {
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            }
        } // Finish the current indexed update before advancing improvisation.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumNovelSelfAdaptiveHarmonySearchImprovisations",
                "The configured scientific Harmony Search improvisation limit was reached."),
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.


    private static void ImproviseHarmony(
        double[][] harmonyMemory,
        double[] objectiveValues,
        Span<double> destination,
        NovelSelfAdaptiveHarmonySearchParameters parameters,
        IBoundedContinuousSearchSpace searchSpace,
        IRandomSource random,
        int improvisation)
    {
        ReadOnlySpan<double> lower = searchSpace.LowerBounds;
        ReadOnlySpan<double> upper = searchSpace.UpperBounds;

        int bestIndex = FindBestIndex(
            objectiveValues,
            OptimizationSense.Minimize);
        int worstIndex = FindWorstIndex(
            objectiveValues,
            OptimizationSense.Minimize);

        double mean = 0.0;
        for (int i = 0; i < objectiveValues.Length; i++) // Visit each element of objectiveValues in index order.
        { // Process the current item selected by the i index.
            mean += objectiveValues[i];
        } // Finish the current indexed update before advancing i.
        mean /= objectiveValues.Length;

        double variance = 0.0;
        for (int i = 0; i < objectiveValues.Length; i++) // Visit each element of objectiveValues in index order.
        { // Process the current item selected by the i index.
            double delta = objectiveValues[i] - mean;
            variance += delta * delta;
        } // Finish the current indexed update before advancing i.
        variance /= objectiveValues.Length;
        double fstd = Math.Sqrt(variance);

        double hmcr =
            NovelSelfAdaptiveHarmonySearchParameters
                .GetHarmonyMemoryConsiderationRate(destination.Length);

        for (int coordinate = 0; coordinate < destination.Length; coordinate++) // Visit each element of destination in index order.
        { // Process the current item selected by the coordinate index.
            if (random.NextDouble() < hmcr)
            {
                destination[coordinate] =
                    harmonyMemory[random.NextInt32(harmonyMemory.Length)][coordinate];
            }
            else if (fstd > parameters.FitnessStandardDeviationThreshold)
            {
                destination[coordinate] =
                    lower[coordinate] +
                    random.NextDouble() *
                    (upper[coordinate] - lower[coordinate]);
            }
            else
            { // Handle the complementary case after the preceding condition failed.
                double best = harmonyMemory[bestIndex][coordinate];
                double worst = harmonyMemory[worstIndex][coordinate];
                destination[coordinate] =
                    best + random.NextDouble() * (worst - best);
            }

            double perturbation;
            if (fstd > parameters.FitnessStandardDeviationThreshold)
            {
                double schedule =
                    1.0 -
                    ((double)improvisation /
                     parameters.MaximumImprovisations);

                perturbation =
                    ((upper[coordinate] - lower[coordinate]) / 100.0) *
                    schedule *
                    ((2.0 * random.NextDouble()) - 1.0);
            }
            else
            { // Handle the complementary case after the preceding condition failed.
                perturbation =
                    parameters.FitnessStandardDeviationThreshold *
                    ((2.0 * random.NextDouble()) - 1.0);
            }

            destination[coordinate] += perturbation;
        } // Finish the current indexed update before advancing coordinate.

        searchSpace.Clamp(destination);
    }


    private static int FindBestIndex(
        ReadOnlySpan<double> values,
        OptimizationSense sense)
    {
        int index = 0;
        for (int i = 1; i < values.Length; i++)
        { // Process the current item selected by the i index.
            if (sense.IsBetter(values[i], values[index]))
            {
                index = i;
            }
        } // Finish the current indexed update before advancing i.
        return index;
    }

    private static int FindWorstIndex(
        ReadOnlySpan<double> values,
        OptimizationSense sense)
    {
        int index = 0;
        for (int i = 1; i < values.Length; i++)
        { // Process the current item selected by the i index.
            if (sense.IsBetter(values[index], values[i]))
            {
                index = i;
            }
        } // Finish the current indexed update before advancing i.
        return index;
    }

    private static void RequireFiniteObjective(double value)
    {
        if (!double.IsFinite(value))
        {
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Harmony Search variant requires finite objective values.");
        }
    }

} // End the scope of the members that make up NovelSelfAdaptiveHarmonySearchOptimizer.
