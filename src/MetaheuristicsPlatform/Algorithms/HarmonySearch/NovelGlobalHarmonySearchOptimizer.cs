using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch;

/// <summary>
/// Novel Global Harmony Search following Zou, Gao, Wu and Li (2010).
/// </summary>
/// <remarks>
/// NGHS removes HMCR, PAR and BW. Each coordinate is position-updated from the
/// current worst harmony toward the bounded reflection of the current best harmony,
/// then optionally replaced by uniform genetic mutation. The new harmony replaces
/// the current worst harmony unconditionally, exactly as in the published NGHS.
/// </remarks>
public sealed class NovelGlobalHarmonySearchOptimizer :
    IMetaheuristic<double[], NovelGlobalHarmonySearchParameters>
{
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.NovelGlobalHarmonySearch,
            Name = "Novel Global Harmony Search",
            Acronym = "NGHS",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Other,
            Mechanisms =
                MetaheuristicMechanism.MemoryBased |
                MetaheuristicMechanism.Adaptive,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References =
            [
                HarmonySearchReferences.ZouGaoWuLi2010NovelGlobal
            ]
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public NovelGlobalHarmonySearchParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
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
        NovelGlobalHarmonySearchParameters parameters, // Algorithm-specific configuration for this run.
        ISolutionCloner<double[]> solutionCloner, // Cloner used to capture independent solution snapshots.
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        IOptimizationCallback<double[]>? callback = null, // Optional observer of the optimization lifecycle.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    {
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.
        ArgumentNullException.ThrowIfNull(stoppingCriterion); // Require the policy that controls termination at search checkpoints.

        parameters.Validate(); // Reject inconsistent search settings before using them.

        if (problem is not ISpanContinuousOptimizationProblem continuousProblem)
        {
            throw new NotSupportedException(
                "Novel Global Harmony Search requires ISpanContinuousOptimizationProblem.");
        }

        IBoundedContinuousSearchSpace searchSpace =
            continuousProblem.SearchSpace;

        int dimension =
            searchSpace.Dimension;

        if (dimension <= 0)
        {
            throw new InvalidOperationException(
                "Novel Global Harmony Search requires a positive search-space dimension.");
        }

        int harmonyMemorySize =
            parameters.HarmonyMemorySize;

        double[][] harmonyMemory =
            new double[harmonyMemorySize][];

        double[] objectiveValues =
            new double[harmonyMemorySize];

        for (int i = 0; i < harmonyMemorySize; i++)
        {
            harmonyMemory[i] =
                new double[dimension];
        }

        var context =
            new OptimizationContext<double[]>(
                Descriptor,
                problem,
                solutionCloner,
                stoppingCriterion,
                options,
                callback,
                cancellationToken);

        NovelGlobalHarmonySearchState state =
            new(
                Iteration: 0,
                Phase: HarmonySearchPhase.Initialization,
                HarmonyMemorySize: harmonyMemorySize,
                TotalImprovisations: 0,
                MutationProbability:
                    parameters.MutationProbability,
                MutatedCoordinateCount: 0,
                UnconditionallyReplacedWorstHarmony: false,
                CandidateWasStrictlyBetterThanReplacedWorst: false,
                CandidateFitness: null,
                ReplacedWorstFitness: null,
                MemoryBestFitness: null,
                MemoryWorstFitness: null);

        context.Start(state);

        for (int i = 0; i < harmonyMemorySize; i++)
        {
            searchSpace.Sample(
                context.Random,
                harmonyMemory[i]);

            objectiveValues[i] =
                context.Evaluate(
                    harmonyMemory[i],
                    state);

            RequireFiniteObjective(
                objectiveValues[i]);

            StoppingDecision initializationStop =
                context.EvaluateStopping(
                    state);

            if (initializationStop.ShouldStop)
            {
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    initializationStop,
                    state);
            }
        }

        double[] improvisedHarmony =
            new double[dimension];

        for (int improvisation = 1;
             improvisation <= parameters.MaximumImprovisations;
             improvisation++)
        {
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int bestIndex =
                FindBestIndex(
                    objectiveValues,
                    problem.Sense);

            int worstIndex =
                FindWorstIndex(
                    objectiveValues,
                    problem.Sense);

            state =
                new NovelGlobalHarmonySearchState(
                    Iteration: improvisation - 1,
                    Phase: HarmonySearchPhase.Improvisation,
                    HarmonyMemorySize: harmonyMemorySize,
                    TotalImprovisations: improvisation - 1,
                    MutationProbability:
                        parameters.MutationProbability,
                    MutatedCoordinateCount: 0,
                    UnconditionallyReplacedWorstHarmony: false,
                    CandidateWasStrictlyBetterThanReplacedWorst: false,
                    CandidateFitness: null,
                    ReplacedWorstFitness:
                        objectiveValues[worstIndex],
                    MemoryBestFitness:
                        objectiveValues[bestIndex],
                    MemoryWorstFitness:
                        objectiveValues[worstIndex]);

            int mutatedCoordinates =
                ImproviseHarmony(
                    harmonyMemory[bestIndex],
                    harmonyMemory[worstIndex],
                    improvisedHarmony,
                    parameters.MutationProbability,
                    searchSpace,
                    context.Random);

            double candidateObjective =
                context.Evaluate(
                    improvisedHarmony,
                    state);

            RequireFiniteObjective(
                candidateObjective);

            double replacedWorstObjective =
                objectiveValues[worstIndex];

            bool candidateWasStrictlyBetter =
                problem.Sense.IsBetter(
                    candidateObjective,
                    replacedWorstObjective);

            // Canonical NGHS replacement is unconditional: the new harmony
            // replaces the current worst harmony even when it is not better.
            improvisedHarmony.AsSpan().CopyTo(
                harmonyMemory[worstIndex]);

            objectiveValues[worstIndex] =
                candidateObjective;

            bestIndex =
                FindBestIndex(
                    objectiveValues,
                    problem.Sense);

            worstIndex =
                FindWorstIndex(
                    objectiveValues,
                    problem.Sense);

            state =
                new NovelGlobalHarmonySearchState(
                    Iteration: improvisation,
                    Phase: HarmonySearchPhase.CompletedImprovisation,
                    HarmonyMemorySize: harmonyMemorySize,
                    TotalImprovisations: improvisation,
                    MutationProbability:
                        parameters.MutationProbability,
                    MutatedCoordinateCount:
                        mutatedCoordinates,
                    UnconditionallyReplacedWorstHarmony: true,
                    CandidateWasStrictlyBetterThanReplacedWorst:
                        candidateWasStrictlyBetter,
                    CandidateFitness:
                        candidateObjective,
                    ReplacedWorstFitness:
                        replacedWorstObjective,
                    MemoryBestFitness:
                        objectiveValues[bestIndex],
                    MemoryWorstFitness:
                        objectiveValues[worstIndex]);

            context.CompleteIteration(
                objectiveValues[bestIndex],
                state);

            StoppingDecision stop =
                context.EvaluateStopping(
                    state);

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            {
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    stop,
                    state);
            }
        }

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumNovelGlobalHarmonySearchImprovisations",
                "The configured Novel Global Harmony Search improvisation limit was reached."),
            state);
    }

    private static int ImproviseHarmony(
        ReadOnlySpan<double> bestHarmony,
        ReadOnlySpan<double> worstHarmony,
        Span<double> destination,
        double mutationProbability,
        IBoundedContinuousSearchSpace searchSpace,
        IRandomSource random)
    {
        ReadOnlySpan<double> lowerBounds =
            searchSpace.LowerBounds;

        ReadOnlySpan<double> upperBounds =
            searchSpace.UpperBounds;

        int mutatedCoordinates = 0;

        for (int coordinate = 0;
             coordinate < destination.Length;
             coordinate++)
        {
            double lower =
                lowerBounds[coordinate];

            double upper =
                upperBounds[coordinate];

            double reflectedBest =
                (2.0 * bestHarmony[coordinate]) -
                worstHarmony[coordinate];

            if (reflectedBest > upper)
            {
                reflectedBest =
                    upper;
            }
            else if (reflectedBest < lower)
            {
                reflectedBest =
                    lower;
            }

            double value =
                worstHarmony[coordinate] +
                (random.NextDouble() *
                 (reflectedBest -
                  worstHarmony[coordinate]));

            if (random.NextDouble() <=
                mutationProbability)
            {
                value =
                    lower +
                    (random.NextDouble() *
                     (upper - lower));

                mutatedCoordinates++;
            }

            if (!double.IsFinite(value))
            {
                throw new InvalidOperationException(
                    "Novel Global Harmony Search produced a non-finite coordinate.");
            }

            destination[coordinate] =
                value;
        }

        return mutatedCoordinates;
    }

    private static int FindBestIndex(
        ReadOnlySpan<double> objectiveValues,
        OptimizationSense sense)
    {
        int bestIndex = 0;

        for (int i = 1; i < objectiveValues.Length; i++)
        {
            if (sense.IsBetter(
                objectiveValues[i],
                objectiveValues[bestIndex]))
            {
                bestIndex = i;
            }
        }

        return bestIndex;
    }

    private static int FindWorstIndex(
        ReadOnlySpan<double> objectiveValues,
        OptimizationSense sense)
    {
        int worstIndex = 0;

        for (int i = 1; i < objectiveValues.Length; i++)
        {
            if (sense.IsBetter(
                objectiveValues[worstIndex],
                objectiveValues[i]))
            {
                worstIndex = i;
            }
        }

        return worstIndex;
    }

    private static void RequireFiniteObjective(
        double objective)
    {
        if (!double.IsFinite(objective))
        {
            throw new InvalidOperationException(
                "Novel Global Harmony Search requires finite objective values.");
        }
    }
}
