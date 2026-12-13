using MetaheuristicsPlatform.Algorithms.DE.Execution;
using MetaheuristicsPlatform.Algorithms.DE.Random;
using MetaheuristicsPlatform.Algorithms.DE.State;
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Execution;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive;

/// <summary>
/// JADE adaptive Differential Evolution with optional external archive.
/// </summary>
/// <remarks>
/// Implements DE/current-to-pbest/1/bin with adaptive F/CR means and the optional
/// external archive of Zhang and Sanderson (2009).
/// DOI: 10.1109/TEVC.2009.2014613.
/// </remarks>
public sealed class JadeOptimizer :
    IMetaheuristic<double[], JadeParameters>
{ // Keep the implementation and owned state for JadeOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = "jade-2009",
            Name =
                "JADE: Adaptive Differential Evolution With Optional External Archive",
            Acronym = "JADE",
            SolutionModel =
                MetaheuristicSolutionModel.Population,
            Families =
                MetaheuristicFamily.Evolutionary,
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.EvolutionaryOperators |
                MetaheuristicMechanism.Adaptive |
                MetaheuristicMechanism.MemoryBased,
            SearchSpaces =
                SearchSpaceKind.Continuous,
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[]
                {
                    DeAdaptiveReferences.ZhangSanderson2009
                }
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public JadeParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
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
        JadeParameters parameters, // Algorithm-specific configuration for this run.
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

        if (problem is not
            ISpanContinuousOptimizationProblem continuousProblem)
        {
            throw new NotSupportedException(
                "The high-performance continuous JADE implementation requires " +
                "ISpanContinuousOptimizationProblem.");
        }

        OptimizationOptions runtimeOptions =
            options ??
            new OptimizationOptions();

        runtimeOptions.Validate();

        int populationSize =
            parameters.PopulationSize;

        int dimension =
            continuousProblem.SearchSpace.Dimension;

        var population =
            new DePopulationBuffers(
                populationSize,
                dimension);

        var parameterBuffers =
            new DeParameterBuffers(
                populationSize);

        JadeParameterAdaptationPolicy adaptation =
            parameters.CreateAdaptationPolicy();

        adaptation.Initialize(
            parameterBuffers,
            populationSize);

        var randomStreams =
            new DeTargetRandomStreams(
                populationSize,
                runtimeOptions.Seed,
                runtimeOptions.RandomSourceFactory);

        DeExternalArchive? archive =
            parameters.UseExternalArchive
                ? new DeExternalArchive(
                    populationSize,
                    dimension)
                : null;

        var ranking =
            new int[populationSize];

        for (int i = 0;
             i < ranking.Length;
             i++)
        { // Process the current item selected by the i index.
            ranking[i] = i;
        } // Finish the current indexed update before advancing i.

        var rankingComparer =
            new DeFitnessIndexComparer(
                population,
                problem.Sense);

        var feedback =
            GC.AllocateUninitializedArray<DeSelectionFeedback>(
                populationSize);

        var selected =
            GC.AllocateUninitializedArray<bool>(
                populationSize);

        var successful =
            GC.AllocateUninitializedArray<bool>(
                populationSize);

        var context =
            new OptimizationContext<double[]>(
                Descriptor,
                problem,
                solutionCloner,
                stoppingCriterion,
                runtimeOptions,
                callback,
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        long functionEvaluations = 0;

        var state =
            new JadeIterationState(
                populationSize,
                dimension,
                SuccessfulTrials: 0,
                ArchiveCount: 0,
                adaptation.MeanDifferentialWeight,
                adaptation.MeanCrossoverProbability);

        context.Start(state); // Publish the initial state before advancing the search.

        InitializePopulation(
            population,
            continuousProblem.SearchSpace,
            parameters.VariationExecution,
            randomStreams,
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        EvaluatePopulation(
            continuousProblem,
            parameters.EvaluationExecution,
            population,
            useTrialPopulation: false,
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        functionEvaluations +=
            populationSize;

        CommitPopulationEvaluations(
            context,
            population,
            useTrialPopulation: false);

        StoppingDecision stop =
            context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                state); // Supply the algorithm's state snapshot for this lifecycle operation.

        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        {
            return context.Complete( // Finalize the run using the stop decision and state supplied below.
                stop, // Attach the current termination decision when finalizing the run.
                state); // Supply the algorithm's state snapshot for this lifecycle operation.
        }

        int generation = 0;

        while (true)
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            generation++;

            Array.Sort(
                ranking,
                0,
                populationSize,
                rankingComparer);

            var adaptationContext =
                new DeGenerationAdaptationContext(
                    Generation: generation,
                    ActivePopulationSize: populationSize,
                    FunctionEvaluations: functionEvaluations,
                    MaximumFunctionEvaluations: null);

            adaptation.PrepareGeneration(
                in adaptationContext,
                parameterBuffers,
                randomStreams);

            BuildTrialPopulation(
                population,
                parameterBuffers,
                archive,
                ranking,
                continuousProblem.SearchSpace,
                parameters,
                randomStreams,
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            EvaluatePopulation(
                continuousProblem,
                parameters.EvaluationExecution,
                population,
                useTrialPopulation: true,
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            functionEvaluations +=
                populationSize;

            CommitPopulationEvaluations(
                context,
                population,
                useTrialPopulation: true);

            int successes =
                CompareGeneration(
                    population,
                    feedback,
                    selected,
                    successful,
                    problem.Sense,
                    parameters.VariationExecution,
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            if (archive is not null)
            {
                ArchiveSuccessfulParents(
                    population,
                    archive,
                    successful,
                    randomStreams);
            }

            CommitSelectedTrials(
                population,
                selected,
                parameters.VariationExecution,
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            adaptation.CompleteGeneration(
                in adaptationContext,
                parameterBuffers,
                feedback);

            state =
                new JadeIterationState(
                    populationSize,
                    dimension,
                    successes,
                    archive?.Count ?? 0,
                    adaptation.MeanDifferentialWeight,
                    adaptation.MeanCrossoverProbability);

            context.CompleteIteration(
                context.State.BestFitness,
                state);

            stop =
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            {
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    stop, // Attach the current termination decision when finalizing the run.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            }
        } // Return to the condition before attempting another pass.
    } // End the run after its result or stopping path has been resolved.

    private static void InitializePopulation(
        DePopulationBuffers buffers,
        IBoundedContinuousSearchSpace searchSpace,
        DeExecutionOptions execution,
        DeTargetRandomStreams randomStreams,
        CancellationToken cancellationToken)
    { // Prepare the state consumed by the first search update.
        DeRangeExecutor.ForTargets(
            buffers.PopulationSize,
            buffers.Dimension,
            execution,
            (start, end) =>
            {
                for (int target = start;
                     target < end;
                     target++)
                { // Process the current item selected by the target index.
                    searchSpace.Sample(
                        randomStreams.Get(target),
                        buffers.GetVector(target));
                } // Finish the current indexed update before advancing target.
            },
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // End initialization after setting up the initial search state.

    private static void EvaluatePopulation(
        ISpanContinuousOptimizationProblem problem,
        EvaluationExecutionOptions execution,
        DePopulationBuffers buffers,
        bool useTrialPopulation,
        CancellationToken cancellationToken)
    { // Keep the evaluation state and temporary results scoped to this call.
        EvaluationExecutor.ForCandidates(
            buffers.PopulationSize,
            buffers.Dimension,
            problem.EvaluationCharacteristics,
            execution,
            (start, end) =>
            {
                for (int target = start;
                     target < end;
                     target++)
                { // Process the current item selected by the target index.
                    ReadOnlySpan<double> vector =
                        useTrialPopulation
                            ? buffers.GetTrialVectorReadOnly(target)
                            : buffers.GetVectorReadOnly(target);

                    double fitness =
                        problem.Evaluate(vector);

                    if (useTrialPopulation)
                    {
                        buffers.SetTrialFitness(
                            target,
                            fitness);
                    }
                    else
                    { // Handle the complementary case after the preceding condition failed.
                        buffers.SetFitness(
                            target,
                            fitness);
                    }
                } // Finish the current indexed update before advancing target.
            },
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // Finish this evaluation path before returning control to the caller.

    private static void CommitPopulationEvaluations(
        OptimizationContext<double[]> context,
        DePopulationBuffers buffers,
        bool useTrialPopulation)
    {
        for (int target = 0;
             target < buffers.PopulationSize;
             target++)
        { // Process the current item selected by the target index.
            double value =
                useTrialPopulation
                    ? buffers.GetTrialFitness(target)
                    : buffers.GetFitness(target);

            if (context.WouldImprove(value))
            {
                double[] snapshot =
                    (useTrialPopulation
                        ? buffers.GetTrialVectorReadOnly(target)
                        : buffers.GetVectorReadOnly(target))
                    .ToArray();

                context.RegisterOwnedExternalEvaluationSnapshot(
                    snapshot,
                    value);
            }
            else
            { // Handle the complementary case after the preceding condition failed.
                context.RegisterExternalEvaluation(
                    value);
            }
        } // Finish the current indexed update before advancing target.
    }

    private static void BuildTrialPopulation(
        DePopulationBuffers buffers,
        DeParameterBuffers parameterBuffers,
        DeExternalArchive? archive,
        int[] ranking,
        IBoundedContinuousSearchSpace searchSpace,
        JadeParameters parameters,
        DeTargetRandomStreams randomStreams,
        CancellationToken cancellationToken)
    {
        int pBestCount =
            Math.Clamp(
                (int)Math.Ceiling(
                    parameters.PBestFraction *
                    buffers.PopulationSize),
                1,
                buffers.PopulationSize);

        DeRangeExecutor.ForTargets(
            buffers.PopulationSize,
            buffers.Dimension,
            parameters.VariationExecution,
            (start, end) =>
            {
                ReadOnlySpan<double> lower =
                    searchSpace.LowerBounds;

                ReadOnlySpan<double> upper =
                    searchSpace.UpperBounds;

                for (int target = start;
                     target < end;
                     target++)
                { // Process the current item selected by the target index.
                    IRandomSource random =
                        randomStreams.Get(target);

                    int pBest =
                        ranking[
                            random.NextInt32(
                                pBestCount)];

                    int r1;

                    do
                    {
                        r1 =
                            random.NextInt32(
                                buffers.PopulationSize);
                    }
                    while (r1 == target);

                    bool r2FromArchive;
                    int r2Index;

                    SelectR2(
                        random,
                        buffers.PopulationSize,
                        archive?.Count ?? 0,
                        target,
                        r1,
                        out r2FromArchive,
                        out r2Index);

                    DeControlParameters control =
                        parameterBuffers.GetTrial(
                            target);

                    ReadOnlySpan<double> current =
                        buffers.GetVectorReadOnly(
                            target);

                    ReadOnlySpan<double> pBestVector =
                        buffers.GetVectorReadOnly(
                            pBest);

                    ReadOnlySpan<double> r1Vector =
                        buffers.GetVectorReadOnly(
                            r1);

                    ReadOnlySpan<double> r2Vector =
                        r2FromArchive
                            ? archive!.GetVectorReadOnly(
                                r2Index)
                            : buffers.GetVectorReadOnly(
                                r2Index);

                    Span<double> trial =
                        buffers.GetTrialVector(
                            target);

                    int jRandom =
                        random.NextInt32(
                            buffers.Dimension);

                    for (int d = 0;
                         d < buffers.Dimension;
                         d++)
                    { // Process the current item selected by the d index.
                        bool fromMutant =
                            d == jRandom ||
                            random.NextDouble() <
                                control.CrossoverProbability;

                        if (!fromMutant)
                        {
                            trial[d] =
                                current[d];

                            continue;
                        }

                        double mutant =
                            current[d] +
                            control.DifferentialWeight *
                                (pBestVector[d] -
                                 current[d]) +
                            control.DifferentialWeight *
                                (r1Vector[d] -
                                 r2Vector[d]);

                        trial[d] =
                            HandleBoundary(
                                mutant,
                                current[d],
                                lower[d],
                                upper[d],
                                parameters.BoundaryHandling);
                    } // Finish the current indexed update before advancing d.
                } // Finish the current indexed update before advancing target.
            },
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    }

    private static void SelectR2(
        IRandomSource random,
        int populationSize,
        int archiveCount,
        int target,
        int r1,
        out bool fromArchive,
        out int index)
    {
        int unionCount =
            populationSize +
            archiveCount;

        while (true)
        { // Perform one pass while the loop condition still permits progress.
            int selected =
                random.NextInt32(
                    unionCount);

            if (selected < populationSize)
            {
                if (selected == target ||
                    selected == r1)
                {
                    continue;
                }

                fromArchive = false;
                index = selected;
                return;
            }

            fromArchive = true;
            index =
                selected -
                populationSize;
            return;
        } // Return to the condition before attempting another pass.
    }

    private static double HandleBoundary(
        double value,
        double targetValue,
        double lower,
        double upper,
        JadeBoundaryHandling handling)
    {
        if (value >= lower &&
            value <= upper)
        {
            return value;
        }

        return handling switch
        {
            JadeBoundaryHandling.MidpointToTarget =>
                value < lower
                    ? 0.5 * (lower + targetValue)
                    : 0.5 * (upper + targetValue),

            JadeBoundaryHandling.Clamp =>
                Math.Clamp(
                    value,
                    lower,
                    upper),

            JadeBoundaryHandling.Reflect =>
                Reflect(
                    value,
                    lower,
                    upper),

            _ =>
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(handling))
        };
    }

    private static double Reflect(
        double value,
        double lower,
        double upper)
    {
        double width =
            upper - lower;

        double period =
            2.0 * width;

        double shifted =
            value - lower;

        double modulo =
            shifted % period;

        if (modulo < 0.0)
        {
            modulo += period;
        }

        return modulo <= width
            ? lower + modulo
            : upper - (modulo - width);
    }

    private static int CompareGeneration(
        DePopulationBuffers buffers,
        DeSelectionFeedback[] feedback,
        bool[] selected,
        bool[] successful,
        OptimizationSense sense,
        DeExecutionOptions execution,
        CancellationToken cancellationToken)
    {
        Array.Clear(
            selected,
            0,
            buffers.PopulationSize);

        Array.Clear(
            successful,
            0,
            buffers.PopulationSize);

        int successCount = 0;

        DeRangeExecutor.ForTargets(
            buffers.PopulationSize,
            buffers.Dimension,
            execution,
            (start, end) =>
            {
                int localSuccesses = 0;

                for (int target = start;
                     target < end;
                     target++)
                { // Process the current item selected by the target index.
                    double parentFitness =
                        buffers.GetFitness(
                            target);

                    double trialFitness =
                        buffers.GetTrialFitness(
                            target);

                    bool strictlyBetter =
                        sense.IsBetter(
                            trialFitness,
                            parentFitness);

                    bool equal =
                        trialFitness ==
                        parentFitness;

                    selected[target] =
                        strictlyBetter ||
                        equal;

                    successful[target] =
                        strictlyBetter;

                    double improvement =
                        strictlyBetter
                            ? Math.Abs(
                                parentFitness -
                                trialFitness)
                            : 0.0;

                    feedback[target] =
                        new DeSelectionFeedback(
                            target,
                            strictlyBetter,
                            parentFitness,
                            trialFitness,
                            improvement);

                    if (strictlyBetter)
                    {
                        localSuccesses++;
                    }
                } // Finish the current indexed update before advancing target.

                if (localSuccesses != 0)
                {
                    Interlocked.Add(
                        ref successCount,
                        localSuccesses);
                }
            },
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        return successCount;
    }

    private static void ArchiveSuccessfulParents(
        DePopulationBuffers buffers,
        DeExternalArchive archive,
        bool[] successful,
        DeTargetRandomStreams randomStreams)
    {
        // Deterministic target order is intentional.
        // Parents are archived before selected trials overwrite them.
        for (int target = 0;
             target < buffers.PopulationSize;
             target++)
        { // Process the current item selected by the target index.
            if (!successful[target])
            {
                continue;
            }

            archive.Add(
                buffers.GetVectorReadOnly(target),
                randomStreams.Get(target));
        } // Finish the current indexed update before advancing target.
    }

    private static void CommitSelectedTrials(
        DePopulationBuffers buffers,
        bool[] selected,
        DeExecutionOptions execution,
        CancellationToken cancellationToken)
    {
        DeRangeExecutor.ForTargets(
            buffers.PopulationSize,
            buffers.Dimension,
            execution,
            (start, end) =>
            {
                for (int target = start;
                     target < end;
                     target++)
                { // Process the current item selected by the target index.
                    if (!selected[target])
                    {
                        continue;
                    }

                    buffers
                        .GetTrialVectorReadOnly(target)
                        .CopyTo(
                            buffers.GetVector(target));

                    buffers.SetFitness(
                        target,
                        buffers.GetTrialFitness(target));
                } // Finish the current indexed update before advancing target.
            },
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    }
} // End the scope of the members that make up JadeOptimizer.
