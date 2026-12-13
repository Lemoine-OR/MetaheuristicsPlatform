using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch;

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
public sealed class AdvancedParameterSettingFreeHarmonySearchIterationOptimizer :
    IMetaheuristic<
        double[],
        AdvancedParameterSettingFreeHarmonySearchIterationParameters>
{
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id =
                MetaheuristicAlgorithmIds
                    .AdvancedParameterSettingFreeHarmonySearchIteration,
            Name =
                "Advanced Parameter-Setting-Free Harmony Search - Iteration Scheme",
            Acronym = "APSF-HS-I",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Other,
            Mechanisms =
                MetaheuristicMechanism.MemoryBased |
                MetaheuristicMechanism.Adaptive,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References =
            [
                HarmonySearchReferences
                    .JeongParkGeemSim2020AdvancedParameterSettingFree
            ]
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public AdvancedParameterSettingFreeHarmonySearchIterationParameters // Expose the default configuration separately from the active run.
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
        AdvancedParameterSettingFreeHarmonySearchIterationParameters parameters, // Algorithm-specific configuration for this run.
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
                "Iteration Advanced PSF-HS requires ISpanContinuousOptimizationProblem.");
        }

        IBoundedContinuousSearchSpace searchSpace =
            continuousProblem.SearchSpace;

        int dimension =
            searchSpace.Dimension;

        if (dimension <= 0)
        {
            throw new InvalidOperationException(
                "Iteration Advanced PSF-HS requires a positive dimension.");
        }

        ValidateFinitePositiveSpans(
            searchSpace);

        int harmonyMemorySize =
            parameters.HarmonyMemorySize;

        double[][] harmonyMemory =
            new double[harmonyMemorySize][];

        double[] objectiveValues =
            new double[harmonyMemorySize];

        for (int row = 0;
             row < harmonyMemorySize;
             row++)
        {
            harmonyMemory[row] =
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

        GetBandwidthRange(
            searchSpace,
            parameters.PitchAdjustmentBandwidthFractionOfRange,
            out double minimumBandwidth,
            out double maximumBandwidth);

        AdvancedParameterSettingFreeHarmonySearchIterationState state =
            new(
                Iteration: 0,
                Phase: HarmonySearchPhase.Initialization,
                HarmonyMemorySize: harmonyMemorySize,
                TotalImprovisations: 0,
                HarmonyMemoryConsiderationRate: 0.0,
                PitchAdjustmentRate: 0.0,
                MinimumPitchAdjustmentBandwidth: minimumBandwidth,
                MaximumPitchAdjustmentBandwidth: maximumBandwidth,
                ReplacedWorstHarmony: false,
                MemoryBestFitness: null,
                MemoryWorstFitness: null);

        context.Start(
            state);

        for (int row = 0;
             row < harmonyMemorySize;
             row++)
        {
            searchSpace.Sample(
                context.Random,
                harmonyMemory[row]);

            objectiveValues[row] =
                context.Evaluate(
                    harmonyMemory[row],
                    state);

            RequireFiniteObjective(
                objectiveValues[row]);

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

        double[] candidate =
            new double[dimension];

        for (int improvisation = 1;
             improvisation <= parameters.MaximumImprovisations;
             improvisation++)
        {
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            double hmcr =
                parameters.GetHarmonyMemoryConsiderationRate(
                    improvisation,
                    dimension);

            double par =
                AdvancedParameterSettingFreeHarmonySearchIterationParameters
                    .GetPitchAdjustmentRate(
                        hmcr,
                        dimension);

            int bestIndex =
                FindBestIndex(
                    objectiveValues,
                    problem.Sense);

            int worstIndex =
                FindWorstIndex(
                    objectiveValues,
                    problem.Sense);

            state =
                new AdvancedParameterSettingFreeHarmonySearchIterationState(
                    Iteration: improvisation - 1,
                    Phase: HarmonySearchPhase.Improvisation,
                    HarmonyMemorySize: harmonyMemorySize,
                    TotalImprovisations: improvisation - 1,
                    HarmonyMemoryConsiderationRate: hmcr,
                    PitchAdjustmentRate: par,
                    MinimumPitchAdjustmentBandwidth: minimumBandwidth,
                    MaximumPitchAdjustmentBandwidth: maximumBandwidth,
                    ReplacedWorstHarmony: false,
                    MemoryBestFitness: objectiveValues[bestIndex],
                    MemoryWorstFitness: objectiveValues[worstIndex]);

            ImproviseHarmony(
                harmonyMemory,
                candidate,
                hmcr,
                par,
                parameters.PitchAdjustmentBandwidthFractionOfRange,
                searchSpace,
                context.Random);

            double candidateObjective =
                context.Evaluate(
                    candidate,
                    state);

            RequireFiniteObjective(
                candidateObjective);

            worstIndex =
                FindWorstIndex(
                    objectiveValues,
                    problem.Sense);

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
            }

            bestIndex =
                FindBestIndex(
                    objectiveValues,
                    problem.Sense);

            worstIndex =
                FindWorstIndex(
                    objectiveValues,
                    problem.Sense);

            state =
                new AdvancedParameterSettingFreeHarmonySearchIterationState(
                    Iteration: improvisation,
                    Phase: HarmonySearchPhase.CompletedImprovisation,
                    HarmonyMemorySize: harmonyMemorySize,
                    TotalImprovisations: improvisation,
                    HarmonyMemoryConsiderationRate: hmcr,
                    PitchAdjustmentRate: par,
                    MinimumPitchAdjustmentBandwidth: minimumBandwidth,
                    MaximumPitchAdjustmentBandwidth: maximumBandwidth,
                    ReplacedWorstHarmony: replacedWorst,
                    MemoryBestFitness: objectiveValues[bestIndex],
                    MemoryWorstFitness: objectiveValues[worstIndex]);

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
                "MaximumAdvancedParameterSettingFreeHarmonySearchIterationImprovisations",
                "The configured iteration Advanced PSF-HS improvisation limit was reached."),
            state);
    }

    private static void ImproviseHarmony(
        double[][] harmonyMemory,
        Span<double> destination,
        double hmcr,
        double par,
        double bandwidthFraction,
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
        {
            double lower =
                lowerBounds[coordinate];

            double upper =
                upperBounds[coordinate];

            double value;

            if (random.NextDouble() <
                hmcr)
            {
                int sourceHarmony =
                    random.NextInt32(
                        harmonyMemory.Length);

                value =
                    harmonyMemory[sourceHarmony][coordinate];

                if (random.NextDouble() <
                    par)
                {
                    double bandwidth =
                        bandwidthFraction *
                        (upper - lower);

                    value +=
                        ((2.0 * random.NextDouble()) - 1.0) *
                        bandwidth;
                }
            }
            else
            { // Handle the complementary case after the preceding condition failed.
                value =
                    lower +
                    (random.NextDouble() *
                     (upper - lower));
            }

            if (!double.IsFinite(value))
            {
                throw new InvalidOperationException(
                    "Iteration Advanced PSF-HS produced a non-finite coordinate.");
            }

            destination[coordinate] =
                value;
        }

        searchSpace.Clamp(
            destination);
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
        {
            double span =
                upper[i] -
                lower[i];

            if (!double.IsFinite(span) ||
                span <= 0.0)
            {
                throw new InvalidOperationException(
                    "Iteration Advanced PSF-HS requires finite positive coordinate spans.");
            }
        }
    } // Return normally once the applicable validation checks have passed.

    private static void GetBandwidthRange(
        IBoundedContinuousSearchSpace searchSpace,
        double bandwidthFraction,
        out double minimum,
        out double maximum)
    {
        ReadOnlySpan<double> lower =
            searchSpace.LowerBounds;

        ReadOnlySpan<double> upper =
            searchSpace.UpperBounds;

        minimum =
            double.PositiveInfinity;

        maximum =
            double.NegativeInfinity;

        for (int i = 0;
             i < lower.Length;
             i++)
        {
            double bandwidth =
                bandwidthFraction *
                (upper[i] - lower[i]);

            minimum =
                Math.Min(
                    minimum,
                    bandwidth);

            maximum =
                Math.Max(
                    maximum,
                    bandwidth);
        }
    }

    private static int FindBestIndex(
        ReadOnlySpan<double> objectiveValues,
        OptimizationSense sense)
    {
        int bestIndex = 0;

        for (int i = 1;
             i < objectiveValues.Length;
             i++)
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

        for (int i = 1;
             i < objectiveValues.Length;
             i++)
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
                "Iteration Advanced PSF-HS requires finite objective values.");
        }
    }
}
