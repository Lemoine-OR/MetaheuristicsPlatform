using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch;

/// <summary>Implements Improved Harmony Search Based on Differential Mutation Operator for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free minimization.</remarks>
public sealed class ImprovedHarmonySearchDifferentialMutationOptimizer :
    IMetaheuristic<double[], ImprovedHarmonySearchDifferentialMutationParameters>
{ // Keep the implementation and owned state for ImprovedHarmonySearchDifferentialMutationOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.ImprovedHarmonySearchDifferentialMutation,
            Name = "Improved Harmony Search Based on Differential Mutation Operator",
            Acronym = "IHSDE",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Other,
            Mechanisms = MetaheuristicMechanism.MemoryBased | MetaheuristicMechanism.Hybrid,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [ HarmonySearchReferences.YongLiuZhangFeng2012 ]
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public ImprovedHarmonySearchDifferentialMutationParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        ImprovedHarmonySearchDifferentialMutationParameters parameters, // Algorithm-specific configuration for this run.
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
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new NotSupportedException(
                "This published Harmony Search variant is implemented for minimization only.");
        } // Continue into the operation only when the guard permits it.

        if (problem is not ISpanContinuousOptimizationProblem continuousProblem) // Require the bounded continuous span contract before using its representation-specific path.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new NotSupportedException(
                "Improved Harmony Search Based on Differential Mutation Operator requires ISpanContinuousOptimizationProblem.");
        } // Continue into the operation only when the guard permits it.

        IBoundedContinuousSearchSpace searchSpace = continuousProblem.SearchSpace;
        int dimension = searchSpace.Dimension;
        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException("Positive dimension required.");
        } // Continue into the operation only when the guard permits it.

        int harmonyMemorySize = parameters.HarmonyMemorySize;
        double[][] harmonyMemory = new double[harmonyMemorySize][];
        double[] objectiveValues = new double[harmonyMemorySize];
        for (int i = 0; i < harmonyMemorySize; i++)
        { // Process the current item selected by the i index.
            harmonyMemory[i] = new double[dimension];
        } // Finish the current indexed update before advancing i.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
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

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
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
                context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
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

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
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
            { // Take the requested termination path before starting another search step.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Keep the early return scoped to a positive stop decision.
        } // Finish the current indexed update before advancing improvisation.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumImprovedHarmonySearchDifferentialMutationImprovisations",
                "The configured scientific Harmony Search improvisation limit was reached."),
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.


    private static void ImproviseHarmony(
        double[][] harmonyMemory,
        double[] objectiveValues,
        Span<double> destination,
        ImprovedHarmonySearchDifferentialMutationParameters parameters,
        IBoundedContinuousSearchSpace searchSpace,
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        int improvisation)
    {
        _ = objectiveValues;
        _ = improvisation;

        ReadOnlySpan<double> lower = searchSpace.LowerBounds;
        ReadOnlySpan<double> upper = searchSpace.UpperBounds;

        for (int coordinate = 0; coordinate < destination.Length; coordinate++) // Visit each element of destination in index order.
        { // Process the current item selected by the coordinate index.
            if (random.NextDouble() < parameters.HarmonyMemoryConsiderationRate)
            {
                int j = random.NextInt32(harmonyMemory.Length);
                int r1;
                do
                {
                    r1 = random.NextInt32(harmonyMemory.Length);
                }
                while (r1 == j);

                int r2;
                do
                {
                    r2 = random.NextInt32(harmonyMemory.Length);
                }
                while (r2 == j || r2 == r1);

                // Yong et al. (2012): F is uniformly sampled in [0.6,1].
                double scaleFactor = 0.6 + (0.4 * random.NextDouble());

                destination[coordinate] =
                    harmonyMemory[j][coordinate] +
                    scaleFactor *
                    (harmonyMemory[r1][coordinate] -
                     harmonyMemory[r2][coordinate]);
            }
            else
            { // Handle the complementary case after the preceding condition failed.
                destination[coordinate] =
                    lower[coordinate] +
                    random.NextDouble() *
                    (upper[coordinate] - lower[coordinate]);
            }
        } // Finish the current indexed update before advancing coordinate.

        searchSpace.Clamp(destination);
    }


    private static int FindBestIndex(
        ReadOnlySpan<double> values,
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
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
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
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
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Harmony Search variant requires finite objective values.");
        } // Keep the validation failure inside the guard condition.
    }

} // End the scope of the members that make up ImprovedHarmonySearchDifferentialMutationOptimizer.
