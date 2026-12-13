using System.Numerics;
using MetaheuristicsPlatform.Algorithms.DE.Execution;
using MetaheuristicsPlatform.Algorithms.DE.Random;
using MetaheuristicsPlatform.Algorithms.DE.State;
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive;

/// <summary>
/// Success-History based Adaptive Differential Evolution (SHADE).
/// </summary>
/// <remarks>
/// Implements Tanabe and Fukunaga (2013):
/// DE/current-to-pbest/1/bin, external archive, and circular historical memories
/// of successful F and CR settings.
///
/// DOI: 10.1109/CEC.2013.6557555.
/// </remarks>
public sealed class ShadeOptimizer :
    IMetaheuristic<double[], ShadeParameters>
{ // Keep the implementation and owned state for ShadeOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        { // Supply the configuration values before the constructed object is used.
            Id = "shade-2013",
            Name =
                "Success-History Based Adaptive Differential Evolution",
            Acronym = "SHADE",
            SolutionModel =
                MetaheuristicSolutionModel.Population,
            Families = // Group the implementation under the scientific families listed below.
                MetaheuristicFamily.Evolutionary,
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.EvolutionaryOperators |
                MetaheuristicMechanism.Adaptive |
                MetaheuristicMechanism.MemoryBased,
            SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
                SearchSpaceKind.Continuous,
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[]
                { // List the values in the order expected by the receiving operation.
                    DeAdaptiveReferences.TanabeFukunaga2013
                } // Keep the array entries together as one ordered input.
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public ShadeParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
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
        ShadeParameters parameters, // Algorithm-specific configuration for this run.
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
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new NotSupportedException(
                "The high-performance continuous SHADE implementation requires " +
                "ISpanContinuousOptimizationProblem.");
        } // Continue into the operation only when the guard permits it.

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

        ShadeParameterAdaptationPolicy adaptation =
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
             i < populationSize;
             i++)
        { // Process the current item selected by the i index.
            ranking[i] = i;
        } // Finish the current indexed update before advancing i.

        OptimizationSense rankingSense = problem.Sense;
        var rankingComparer = new DeFitnessIndexComparer(population, rankingSense);
        bool canPartition = rankingSense is OptimizationSense.Minimize or OptimizationSense.Maximize;
        Comparison<int> compareRank = rankingComparer.Compare;
        int pBestCount =
            Math.Clamp( // Project the value into the lower and upper limits supplied below.
                (int)Math.Ceiling(parameters.PBestFraction * populationSize),
                1,
                populationSize);

        var feedback =
            GC.AllocateUninitializedArray<DeSelectionFeedback>(
                populationSize);

        var selected =
            GC.AllocateUninitializedArray<bool>(
                populationSize);

        var successful =
            GC.AllocateUninitializedArray<bool>(
                populationSize);

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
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
            CreateState(
                populationSize,
                dimension,
                successfulTrials: 0,
                archiveCount: 0,
                adaptation);

        context.Start(state); // Publish the initial state before advancing the search.

        InitializePopulation(
            population,
            continuousProblem.SearchSpace,
            parameters.VariationExecution, // Use the caller's variation scheduling policy for movement or selection.
            randomStreams,
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        EvaluatePopulation( // Evaluate the selected population buffer before committing any selection decisions.
            continuousProblem,
            parameters.EvaluationExecution, // Use the caller's scheduling policy for objective evaluation.
            population,
            useTrialPopulation: false, // Select the parent buffer for initial evaluation or publication.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        functionEvaluations += // Charge the completed batch against the method's objective-evaluation counter.
            populationSize;

        CommitPopulationEvaluations( // Publish the evaluated fitness values to shared run accounting.
            context,
            population,
            useTrialPopulation: false); // Select the parent buffer for initial evaluation or publication.

        StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
            context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                state); // Supply the algorithm's state snapshot for this lifecycle operation.

        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        { // Take the requested termination path before starting another search step.
            return context.Complete( // Finalize the run using the stop decision and state supplied below.
                stop, // Attach the current termination decision when finalizing the run.
                state); // Supply the algorithm's state snapshot for this lifecycle operation.
        } // Keep the early return scoped to a positive stop decision.

        int generation = 0;

        while (true)
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            generation++; // Advance the generation counter before parameter adaptation and trial construction.

            RankBestCandidates(ranking, pBestCount, compareRank, canPartition); // Refresh the elite donor subset using the current parent fitness ranking.

            var adaptationContext = // Collect generation and budget information before sampling adaptive control parameters.
                new DeGenerationAdaptationContext( // Package the information the adaptation policy needs at its generation boundary.
                    Generation: generation, // Expose the current generation number to the adaptation policy.
                    ActivePopulationSize: populationSize, // Use the active parent count when the adaptation policy samples target parameters.
                    FunctionEvaluations: functionEvaluations, // Pass the objective calls consumed before preparing this generation.
                    MaximumFunctionEvaluations: null); // Leave the generation policy without a separate fixed objective-call budget in this variant.

            adaptation.PrepareGeneration( // Prepare mutation and crossover parameters before generating trials from the parent population.
                in adaptationContext, // Pass the current generation and budget snapshot without making another value copy.
                parameterBuffers,
                randomStreams);

            BuildTrialPopulation( // Construct trial vectors while leaving the parent generation available for every donor lookup.
                population,
                parameterBuffers,
                archive,
                ranking,
                pBestCount,
                continuousProblem.SearchSpace,
                parameters,
                randomStreams,
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            EvaluatePopulation( // Evaluate the selected population buffer before committing any selection decisions.
                continuousProblem,
                parameters.EvaluationExecution, // Use the caller's scheduling policy for objective evaluation.
                population,
                useTrialPopulation: true, // Select the trial buffer rather than the incumbent parents.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            functionEvaluations += // Charge the completed batch against the method's objective-evaluation counter.
                populationSize;

            CommitPopulationEvaluations( // Publish the evaluated fitness values to shared run accounting.
                context,
                population,
                useTrialPopulation: true); // Select the trial buffer rather than the incumbent parents.

            int successes =
                CompareGeneration( // Compare trial and parent scores before overwriting either generation.
                    population,
                    feedback,
                    selected,
                    successful,
                    problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                    parameters.VariationExecution, // Use the caller's variation scheduling policy for movement or selection.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            if (archive is not null)
            { // Use the optional donor archive only when the variant maintains one.
                ArchiveSuccessfulParents( // Preserve displaced parents for use as donor vectors in later generations.
                    population,
                    archive,
                    successful,
                    randomStreams);
            } // Finish archive handling before continuing with generation work.

            CommitSelectedTrials( // Promote accepted trials after comparisons and archive handling are complete.
                population,
                selected,
                parameters.VariationExecution, // Use the caller's variation scheduling policy for movement or selection.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            adaptation.CompleteGeneration( // Feed the generation's success observations into future parameter sampling.
                in adaptationContext, // Pass the current generation and budget snapshot without making another value copy.
                parameterBuffers,
                feedback);

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                CreateState(
                    populationSize,
                    dimension,
                    successes,
                    archive?.Count ?? 0,
                    adaptation);

            context.CompleteIteration( // Publish the completed generation before checking the stopping policy.
                context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                state); // Publish the algorithm-specific state after completing this iteration.

            stop =
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    stop, // Attach the current termination decision when finalizing the run.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the early return scoped to a positive stop decision.
        } // Return to the condition before attempting another pass.
    } // End the run after its result or stopping path has been resolved.

    private static ShadeIterationState CreateState(
        int populationSize,
        int dimension, // Size the constructed representation for this many coordinates.
        int successfulTrials,
        int archiveCount,
        ShadeParameterAdaptationPolicy adaptation)
    { // Prepare the inputs and configuration assembled by CreateState.
        ReadOnlySpan<double> memoryF =
            adaptation.Memory.DifferentialWeights;

        ReadOnlySpan<double> memoryCr =
            adaptation.Memory.CrossoverProbabilities;

        double sumF = 0.0;
        double sumCr = 0.0;

        for (int i = 0;
             i < memoryF.Length;
             i++)
        { // Process the current item selected by the i index.
            sumF += memoryF[i];
            sumCr += memoryCr[i];
        } // Finish the current indexed update before advancing i.

        return new ShadeIterationState(
            populationSize,
            dimension,
            successfulTrials,
            archiveCount,
            adaptation.MemoryPosition,
            sumF / memoryF.Length,
            sumCr / memoryCr.Length);
    } // Finish construction before returning the requested component or value.

    private static void InitializePopulation(
        DePopulationBuffers buffers,
        IBoundedContinuousSearchSpace searchSpace,
        DeExecutionOptions execution,
        DeTargetRandomStreams randomStreams,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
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
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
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
                    .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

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

    private static void RankBestCandidates(
        Span<int> ranking,
        int pBestCount,
        Comparison<int> compareRank,
        bool canPartition)
    {
        if (!canPartition || ranking.Length < 32 || pBestCount > ranking.Length / 2)
        {
            ranking.Sort(compareRank);
            return;
        }

        int left = 0;
        int right = ranking.Length - 1;
        int lastBest = pBestCount - 1;
        int remainingPartitions = 2 * (BitOperations.Log2((uint)ranking.Length) + 1);

        // Until the cutoff is isolated, leave each partition wholly on its side
        // of the final prefix. Only the prefix needs the original sorted order.
        while (left < right)
        { // Perform one pass while the loop condition still permits progress.
            if (remainingPartitions-- == 0)
            {
                ranking.Sort(compareRank);
                return;
            }

            int pivot = ranking[left + (right - left) / 2];
            int low = left;
            int high = right;
            while (true)
            { // Perform one pass while the loop condition still permits progress.
                while (compareRank(ranking[low], pivot) < 0)
                    low++;
                while (compareRank(ranking[high], pivot) > 0)
                    high--;
                if (low >= high)
                    break;

                (ranking[low], ranking[high]) = (ranking[high], ranking[low]);
                low++;
                high--;
            } // Return to the condition before attempting another pass.

            if (lastBest <= high)
                right = high;
            else
                left = high + 1;
        } // Return to the condition before attempting another pass.

        ranking[..pBestCount].Sort(compareRank);
    }

    private static void BuildTrialPopulation(
        DePopulationBuffers buffers,
        DeParameterBuffers parameterBuffers,
        DeExternalArchive? archive,
        int[] ranking,
        int pBestCount,
        IBoundedContinuousSearchSpace searchSpace,
        ShadeParameters parameters,
        DeTargetRandomStreams randomStreams,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    {

        DeRangeExecutor.ForTargets(
            buffers.PopulationSize,
            buffers.Dimension,
            parameters.VariationExecution, // Use the caller's variation scheduling policy for movement or selection.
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
                    IRandomSource random = // Resolve the random source used by the operations that follow.
                        randomStreams.Get(target);

                    int pBest =
                        ranking[
                            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                                pBestCount)];

                    int r1;

                    do
                    {
                        r1 =
                            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                                buffers.PopulationSize);
                    }
                    while (r1 == target);

                    bool r2FromArchive;
                    int r2Index;

                    SelectR2(
                        random, // Continue sampling from the stream supplied by the caller.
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

                    int forcedDimension =
                        random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                            buffers.Dimension);

                    for (int d = 0;
                         d < buffers.Dimension;
                         d++)
                    { // Process the current item selected by the d index.
                        bool fromMutant =
                            d == forcedDimension ||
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
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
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
                random.NextInt32( // Select an integer index using the supplied random stream and bounds.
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
                Math.Clamp( // Project the value into the lower and upper limits supplied below.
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
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        DeExecutionOptions execution,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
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
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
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
} // End the scope of the members that make up ShadeOptimizer.
