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

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// L-SHADE: SHADE 1.1 with Linear Population Size Reduction.
/// </summary>
/// <remarks>
/// Reference:
/// R. Tanabe, A. S. Fukunaga,
/// "Improving the Search Performance of SHADE Using Linear Population Size Reduction",
/// IEEE CEC 2014, 1658-1665.
/// DOI: 10.1109/CEC.2014.6900380.
/// </remarks>
public sealed class LShadeOptimizer :
    IMetaheuristic<double[], LShadeParameters>
{ // Keep the implementation and owned state for LShadeOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = "lshade-2014",
            Name =
                "L-SHADE: SHADE with Linear Population Size Reduction",
            Acronym = "L-SHADE",
            SolutionModel =
                MetaheuristicSolutionModel.VariablePopulation,
            Families = // Group the implementation under the scientific families listed below.
                MetaheuristicFamily.Evolutionary,
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.EvolutionaryOperators |
                MetaheuristicMechanism.Adaptive | // Advertise the algorithm's adaptive update mechanism.
                MetaheuristicMechanism.MemoryBased,
            SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
                SearchSpaceKind.Continuous,
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    DeAdaptiveReferences.TanabeFukunaga2014
                } // Keep the array entries together as one ordered input.
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public LShadeParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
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
        LShadeParameters parameters, // Algorithm-specific configuration for this run.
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
            throw new NotSupportedException( // Reject an operation outside the contract supported by this implementation.
                "The high-performance continuous L-SHADE implementation requires " +
                "ISpanContinuousOptimizationProblem.");
        } // Continue into the operation only when the guard permits it.

        OptimizationOptions runtimeOptions =
            options ??
            new OptimizationOptions();

        runtimeOptions.Validate();

        int dimension =
            continuousProblem.SearchSpace.Dimension;

        int initialPopulationSize =
            parameters.ResolveInitialPopulationSize(
                dimension); // Pass the number of decision coordinates to ResolveInitialPopulationSize.

        long maximumFunctionEvaluations =
            parameters.ResolveMaximumFunctionEvaluations(
                dimension); // Pass the number of decision coordinates to ResolveMaximumFunctionEvaluations.

        if (maximumFunctionEvaluations <
            initialPopulationSize)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "The L-SHADE evaluation budget must cover the initial population.",
                nameof(parameters));
        } // Continue into the operation only when the guard permits it.

        int maximumArchiveCapacity =
            parameters.ResolveArchiveCapacity(
                initialPopulationSize);

        var population =
            new DePopulationBuffers(
                initialPopulationSize,
                dimension); // Pass the number of decision coordinates to DePopulationBuffers.

        var parameterBuffers =
            new DeParameterBuffers(
                initialPopulationSize);

        var adaptation =
            new LShadeParameterAdaptationPolicy(
                parameters.MemorySize, // Use the configured memory size for this operation.
                parameters.InitialMemoryValue, // Use the configured initial memory value for this operation.
                parameters.DistributionScale); // Use the configured distribution scale for this operation.

        adaptation.Initialize(
            parameterBuffers,
            initialPopulationSize);

        var randomStreams =
            new DeTargetRandomStreams(
                initialPopulationSize,
                runtimeOptions.Seed,
                runtimeOptions.RandomSourceFactory);

        IRandomSource archiveRandom =
            runtimeOptions.RandomSourceFactory.Create(
                runtimeOptions.Seed ^
                0xD1B54A32D192ED03UL);

        DeExternalArchive? archive =
            parameters.UseExternalArchive
                ? new DeExternalArchive(
                    maximumArchiveCapacity,
                    dimension) // Pass the number of decision coordinates to DeExternalArchive.
                : null;

        var ranking =
            new int[
                initialPopulationSize];

        var survivorIndices =
            new int[
                initialPopulationSize];

        var feedback =
            GC.AllocateUninitializedArray<DeSelectionFeedback>(
                initialPopulationSize);

        var selected =
            GC.AllocateUninitializedArray<bool>(
                initialPopulationSize);

        var successful =
            GC.AllocateUninitializedArray<bool>(
                initialPopulationSize);

        OptimizationSense rankingSense = problem.Sense;
        var rankingComparer = new DeFitnessIndexComparer(population, rankingSense);
        double[] rankingKeys = new double[initialPopulationSize];

        var schedule =
            new LShadePopulationSchedule();

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<double[]>( // Create shared evaluation, stopping, and progress accounting for continuous vectors.
                Descriptor,
                problem, // Pass the problem definition to OptimizationContext<double[]>.
                solutionCloner, // Pass the solution snapshot policy to OptimizationContext<double[]>.
                stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<double[]>.
                runtimeOptions,
                callback, // Pass the progress observer to OptimizationContext<double[]>.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        int activePopulationSize =
            initialPopulationSize;

        int archiveLimit =
            parameters.ResolveArchiveCapacity(
                activePopulationSize);

        long functionEvaluations = 0; // Initialize the objective-evaluation count before accumulating contributions.

        var state = // Compute the current algorithm state once for the operations that follow.
            CreateState( // Compute the current algorithm state using the operation and inputs below.
                initialPopulationSize,
                activePopulationSize,
                parameters.MinimumPopulationSize, // Use the configured minimum population size for this operation.
                dimension, // Capture the number of decision coordinates in the state snapshot.
                successfulTrials: 0,
                archive?.Count ?? 0,
                archiveLimit,
                adaptation.MemoryPosition,
                functionEvaluations, // Capture the objective-evaluation count in the state snapshot.
                maximumFunctionEvaluations);

        context.Start(state); // Publish the initial state before advancing the search.

        InitializePopulation(
            population, // Use the parent population when building the requested state or component.
            activePopulationSize,
            continuousProblem.SearchSpace, // Use the dimension and bounds from the checked continuous problem contract.
            parameters.VariationExecution, // Use the caller's variation scheduling policy for movement or selection.
            randomStreams, // Use the indexed random streams for this run when building the requested state or component.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        EvaluatePopulation( // Evaluate the selected population buffer before committing any selection decisions.
            continuousProblem, // Supply the problem definition to the evaluation operation.
            parameters.EvaluationExecution, // Use the caller's scheduling policy for objective evaluation.
            population, // Supply the parent population to the evaluation operation.
            activePopulationSize,
            useTrialPopulation: false, // Select the parent buffer for initial evaluation or publication.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        functionEvaluations += // Charge the completed batch against the method's objective-evaluation counter.
            activePopulationSize;

        CommitPopulationEvaluations( // Publish the evaluated fitness values to shared run accounting.
            context, // Pass the context carrying run state and services to CommitPopulationEvaluations.
            population, // Pass the parent population to CommitPopulationEvaluations.
            activePopulationSize,
            useTrialPopulation: false); // Select the parent buffer for initial evaluation or publication.

        state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
            state with
            {
                FunctionEvaluations =
                    functionEvaluations
            };

        StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
            context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                state); // Supply the algorithm's state snapshot for this lifecycle operation.

        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        { // Take the requested termination path before starting another search step.
            return context.Complete( // Finalize the run using the stop decision and state supplied below.
                stop, // Attach the current termination decision when finalizing the run.
                state); // Supply the algorithm's state snapshot for this lifecycle operation.
        } // Keep the early return scoped to a positive stop decision.

        int generation = 0; // Initialize the current generation index before accumulating contributions.
        bool rankingIsCurrent = false;

        while (true)
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            generation++; // Advance the generation counter before parameter adaptation and trial construction.

            if (!rankingIsCurrent)
            {
                RankPopulation(population, ranking, rankingKeys, activePopulationSize, rankingSense, rankingComparer);
            }

            rankingIsCurrent = false;

            var adaptationContext = // Collect generation and budget information before sampling adaptive control parameters.
                new DeGenerationAdaptationContext( // Package the information the adaptation policy needs at its generation boundary.
                    Generation: generation, // Expose the current generation number to the adaptation policy.
                    ActivePopulationSize:
                        activePopulationSize,
                    FunctionEvaluations: // Carry the objective-evaluation count across the search step boundary.
                        functionEvaluations,
                    MaximumFunctionEvaluations: // Supply the objective-call accounting for this operation or result.
                        maximumFunctionEvaluations);

            adaptation.PrepareGeneration( // Prepare mutation and crossover parameters before generating trials from the parent population.
                in adaptationContext, // Pass the current generation and budget snapshot without making another value copy.
                parameterBuffers,
                randomStreams); // Carry the indexed random streams for this run across the search step boundary.

            BuildTrialPopulation( // Construct trial vectors while leaving the parent generation available for every donor lookup.
                population, // Provide the population from which this generation reads or selects candidates.
                parameterBuffers,
                archive, // Pass the donor or solution archive to BuildTrialPopulation.
                ranking,
                activePopulationSize,
                continuousProblem.SearchSpace, // Use the dimension and bounds from the checked continuous problem contract.
                parameters, // Pass the method-specific settings to BuildTrialPopulation.
                randomStreams, // Pass the indexed random streams for this run to BuildTrialPopulation.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            EvaluatePopulation( // Evaluate the selected population buffer before committing any selection decisions.
                continuousProblem, // Supply the problem definition to the evaluation operation.
                parameters.EvaluationExecution, // Use the caller's scheduling policy for objective evaluation.
                population, // Supply the parent population to the evaluation operation.
                activePopulationSize,
                useTrialPopulation: true, // Select the trial buffer rather than the incumbent parents.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            functionEvaluations += // Charge the completed batch against the method's objective-evaluation counter.
                activePopulationSize;

            CommitPopulationEvaluations( // Publish the evaluated fitness values to shared run accounting.
                context, // Pass the context carrying run state and services to CommitPopulationEvaluations.
                population, // Pass the parent population to CommitPopulationEvaluations.
                activePopulationSize,
                useTrialPopulation: true); // Select the trial buffer rather than the incumbent parents.

            int successes =
                CompareGeneration( // Compare trial and parent scores before overwriting either generation.
                    population, // Provide the population from which this generation reads or selects candidates.
                    activePopulationSize,
                    feedback,
                    selected,
                    successful,
                    problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                    parameters.VariationExecution, // Use the caller's variation scheduling policy for movement or selection.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            if (archive is not null) // Use the donor or solution archive only when available.
            { // Use the optional donor archive only when the variant maintains one.
                ArchiveSuccessfulParents( // Preserve displaced parents for use as donor vectors in later generations.
                    population, // Pass the parent population to ArchiveSuccessfulParents.
                    activePopulationSize,
                    archive, // Pass the donor or solution archive to ArchiveSuccessfulParents.
                    successful,
                    archiveRandom);

                archive.TrimToCount(
                    archiveLimit,
                    archiveRandom);
            } // Finish archive handling before continuing with generation work.

            CommitSelectedTrials( // Promote accepted trials after comparisons and archive handling are complete.
                population, // Provide the population from which this generation reads or selects candidates.
                activePopulationSize,
                selected,
                parameters.VariationExecution, // Use the caller's variation scheduling policy for movement or selection.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            adaptation.CompleteGeneration( // Feed the generation's success observations into future parameter sampling.
                in adaptationContext, // Pass the current generation and budget snapshot without making another value copy.
                parameterBuffers,
                feedback);

            int targetPopulationSize =
                schedule.GetTargetPopulationSize(
                    initialPopulationSize,
                    activePopulationSize,
                    parameters.MinimumPopulationSize, // Use the configured minimum population size for this operation.
                    functionEvaluations, // Pass the objective-evaluation count to GetTargetPopulationSize.
                    maximumFunctionEvaluations);

            if (targetPopulationSize <
                activePopulationSize)
            {
                activePopulationSize =
                    ReducePopulation(
                        population, // Pass the parent population to ReducePopulation.
                        parameterBuffers,
                        ranking,
                        survivorIndices,
                        rankingKeys,
                        rankingSense,
                        rankingComparer,
                        activePopulationSize,
                        targetPopulationSize);
                rankingIsCurrent = true;
            }

            archiveLimit =
                parameters.ResolveArchiveCapacity(
                    activePopulationSize);

            if (archive is not null) // Use the donor or solution archive only when available.
            { // Use the optional donor archive only when the variant maintains one.
                archive.TrimToCount(
                    archiveLimit,
                    archiveRandom);
            } // Finish archive handling before continuing with generation work.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                CreateState(
                    initialPopulationSize,
                    activePopulationSize,
                    parameters.MinimumPopulationSize, // Use the configured minimum population size for this operation.
                    dimension, // Capture the number of decision coordinates in the state snapshot.
                    successes,
                    archive?.Count ?? 0,
                    archiveLimit,
                    adaptation.MemoryPosition,
                    functionEvaluations, // Capture the objective-evaluation count in the state snapshot.
                    maximumFunctionEvaluations);

            context.CompleteIteration( // Publish the completed generation before checking the stopping policy.
                context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                state); // Publish the algorithm-specific state after completing this iteration.

            stop = // Update the checkpoint decision for the current search step.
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

    private static LShadeIterationState CreateState(
        int initialPopulationSize,
        int activePopulationSize,
        int minimumPopulationSize,
        int dimension, // Size the constructed representation for this many coordinates.
        int successfulTrials,
        int archiveCount,
        int archiveLimit,
        int memoryPosition,
        long functionEvaluations,
        long maximumFunctionEvaluations) =>
        new(
            initialPopulationSize,
            activePopulationSize,
            minimumPopulationSize,
            dimension, // Initialize the constructed value using the number of decision coordinates.
            successfulTrials,
            archiveCount,
            archiveLimit,
            memoryPosition,
            functionEvaluations, // Initialize the constructed value using the objective-evaluation count.
            maximumFunctionEvaluations);

    private static void PrepareRanking(
        int[] ranking,
        int activePopulationSize)
    { // Limit intermediate state for PrepareRanking to the current operation.
        for (int i = 0;
             i < activePopulationSize;
             i++)
        { // Process the current item selected by the i index.
            ranking[i] = i;
        } // Finish the current indexed update before advancing i.
    } // Return control to the caller after PrepareRanking completes.

    private static void InitializePopulation(
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        int activePopulationSize,
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        DeExecutionOptions execution,
        DeTargetRandomStreams randomStreams,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the state consumed by the first search update.
        DeRangeExecutor.ForTargets(
            activePopulationSize,
            buffers.Dimension, // Pass the number of decision coordinates to ForTargets.
            execution,
            (start, end) =>
            { // Keep the callback's work scoped to the current invocation.
                for (int target = start; // Process one target candidate per pass of this generation loop.
                     target < end;
                     target++) // Advance the target candidate index after accounting for the current item.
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
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        int activePopulationSize,
        bool useTrialPopulation,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Keep the evaluation state and temporary results scoped to this call.
        EvaluationExecutor.ForCandidates(
            activePopulationSize,
            buffers.Dimension, // Pass the number of decision coordinates to ForCandidates.
            problem.EvaluationCharacteristics,
            execution,
            (start, end) =>
            { // Keep the callback's work scoped to the current invocation.
                for (int target = start; // Process one target candidate per pass of this generation loop.
                     target < end;
                     target++) // Advance the target candidate index after accounting for the current item.
                { // Process the current item selected by the target index.
                    ReadOnlySpan<double> vector =
                        useTrialPopulation
                            ? buffers.GetTrialVectorReadOnly(
                                target) // Pass the target candidate index to GetTrialVectorReadOnly.
                            : buffers.GetVectorReadOnly(
                                target); // Pass the target candidate index to GetVectorReadOnly.

                    double fitness = // Compute the fitness data once for the operations that follow.
                        problem.Evaluate( // Compute the fitness data using the operation and inputs below.
                            vector);

                    if (useTrialPopulation)
                    { // Keep the work that requires this condition separate from its alternative.
                        buffers.SetTrialFitness(
                            target, // Supply the target candidate index to the evaluation operation.
                            fitness); // Supply the fitness data to the evaluation operation.
                    } // Finish the selected case before the common continuation.
                    else
                    { // Handle the complementary case after the preceding condition failed.
                        buffers.SetFitness(
                            target, // Supply the target candidate index to the evaluation operation.
                            fitness); // Supply the fitness data to the evaluation operation.
                    } // Finish the alternative path before continuing.
                } // Finish the current indexed update before advancing target.
            },
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // Finish this evaluation path before returning control to the caller.

    private static void CommitPopulationEvaluations(
        OptimizationContext<double[]> context,
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        int activePopulationSize,
        bool useTrialPopulation)
    { // Limit intermediate state for CommitPopulationEvaluations to the current operation.
        for (int target = 0; // Process one target candidate per pass of this generation loop.
             target < activePopulationSize;
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            double value =
                useTrialPopulation
                    ? buffers.GetTrialFitness(
                        target) // Supply the target candidate index to the evaluation operation.
                    : buffers.GetFitness(
                        target); // Supply the target candidate index to the evaluation operation.

            if (context.WouldImprove(value))
            { // Keep the work that requires this condition separate from its alternative.
                double[] snapshot =
                    (useTrialPopulation
                        ? buffers.GetTrialVectorReadOnly(
                            target) // Pass the target candidate index to GetTrialVectorReadOnly.
                        : buffers.GetVectorReadOnly(
                            target)) // Pass the target candidate index to GetVectorReadOnly.
                    .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

                context.RegisterOwnedExternalEvaluationSnapshot(
                    snapshot,
                    value);
            } // Finish the selected case before the common continuation.
            else
            { // Handle the complementary case after the preceding condition failed.
                context.RegisterExternalEvaluation(
                    value);
            } // Finish the alternative path before continuing.
        } // Finish the current indexed update before advancing target.
    } // Return control to the caller after CommitPopulationEvaluations completes.

    private static void BuildTrialPopulation(
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        DeParameterBuffers parameterBuffers,
        DeExternalArchive? archive,
        int[] ranking,
        int activePopulationSize,
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        LShadeParameters parameters,
        DeTargetRandomStreams randomStreams,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Limit intermediate state for BuildTrialPopulation to the current operation.
        int pBestCount = // Track the p best count separately from the candidate data.
            Math.Clamp( // Project the value into the lower and upper limits supplied below.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    2,
                    (int)Math.Round(
                        parameters.PBestFraction *
                        activePopulationSize,
                        MidpointRounding.AwayFromZero)),
                1,
                activePopulationSize);

        DeRangeExecutor.ForTargets(
            activePopulationSize,
            buffers.Dimension, // Pass the number of decision coordinates to ForTargets.
            parameters.VariationExecution, // Use the caller's variation scheduling policy for movement or selection.
            (start, end) =>
            { // Keep the callback's work scoped to the current invocation.
                ReadOnlySpan<double> lower =
                    searchSpace.LowerBounds;

                ReadOnlySpan<double> upper =
                    searchSpace.UpperBounds;

                for (int target = start; // Process one target candidate per pass of this generation loop.
                     target < end;
                     target++) // Advance the target candidate index after accounting for the current item.
                { // Process the current item selected by the target index.
                    IRandomSource random = // Resolve the random source used by the operations that follow.
                        randomStreams.Get(target); // Compute the caller's random stream using the operation and inputs below.

                    int pBest =
                        ranking[
                            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                                pBestCount)];

                    int r1;

                    do
                    { // Attempt the work before checking whether another pass is needed.
                        r1 =
                            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                                activePopulationSize);
                    } // Evaluate the continuation rule after completing this attempt.
                    while (r1 == target);

                    bool r2FromArchive;
                    int r2Index;

                    SelectR2(
                        random, // Continue sampling from the stream supplied by the caller.
                        activePopulationSize,
                        archive?.Count ?? 0,
                        target, // Use the target candidate index when determining the next selection.
                        r1,
                        out r2FromArchive,
                        out r2Index);

                    DeControlParameters control =
                        parameterBuffers.GetTrial(
                            target); // Pass the target candidate index to GetTrial.

                    ReadOnlySpan<double> current = // Compute the incumbent solution once for the operations that follow.
                        buffers.GetVectorReadOnly( // Compute the incumbent solution using the operation and inputs below.
                            target); // Pass the target candidate index to GetVectorReadOnly.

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

                    Span<double> trial = // Compute the proposed trial representation once for the operations that follow.
                        buffers.GetTrialVector( // Compute the proposed trial representation using the operation and inputs below.
                            target); // Pass the target candidate index to GetTrialVector.

                    int forcedDimension =
                        random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                            buffers.Dimension); // Pass the number of decision coordinates to NextInt32.

                    for (int d = 0; // Index this pass using the number of decision coordinates as its boundary.
                         d < buffers.Dimension;
                         d++)
                    { // Process the current item selected by the d index.
                        bool fromMutant =
                            d == forcedDimension ||
                            random.NextDouble() <=
                                control.CrossoverProbability;

                        if (!fromMutant)
                        {
                            trial[d] = // Load the indexed entry from the proposed trial representation from the selected buffer position.
                                current[d];

                            continue;
                        }

                        double mutant =
                            current[d] + // Include the indexed entry from the incumbent solution as an additive contribution.
                            control.DifferentialWeight *
                                (pBestVector[d] -
                                 current[d]) + // Use the indexed entry from the incumbent solution as the reference being subtracted.
                            control.DifferentialWeight *
                                (r1Vector[d] -
                                 r2Vector[d]);

                        trial[d] = // Write the indexed entry from the proposed trial representation into its indexed slot.
                            HandleBoundary(
                                mutant,
                                current[d],
                                lower[d],
                                upper[d],
                                parameters.BoundaryHandling); // Use the configured boundary handling for this operation.
                    } // Finish the current indexed update before advancing d.
                } // Finish the current indexed update before advancing target.
            },
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // Return control to the caller after BuildTrialPopulation completes.

    private static void SelectR2(
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        int activePopulationSize,
        int archiveCount,
        int target,
        int r1,
        out bool fromArchive,
        out int index)
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        int unionCount = // Track the union count separately from the candidate data.
            activePopulationSize +
            archiveCount;

        while (true)
        { // Perform one pass while the loop condition still permits progress.
            int selected =
                random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                    unionCount);

            if (selected <
                activePopulationSize)
            {
                if (selected == target ||
                    selected == r1)
                {
                    continue; // Exclude the already selected target from this pass.
                }

                fromArchive = false;
                index = selected;
                return;
            }

            fromArchive = true;
            index =
                selected -
                activePopulationSize;

            return;
        } // Return to the condition before attempting another pass.
    } // Return the selected item or outcome before the caller applies the next update.

    private static double HandleBoundary(
        double value,
        double targetValue,
        double lower,
        double upper,
        JadeBoundaryHandling handling)
    { // Prepare the local state needed to produce the result of HandleBoundary.
        if (value >= lower &&
            value <= upper)
        {
            return value;
        }

        return handling switch
        { // Choose an outcome according to the incoming mode or category.
            JadeBoundaryHandling.MidpointToTarget =>
                value < lower
                    ? 0.5 *
                        (lower + targetValue)
                    : 0.5 *
                        (upper + targetValue),

            JadeBoundaryHandling.Clamp =>
                Math.Clamp( // Project the value into the lower and upper limits supplied below.
                    value,
                    lower, // Pass the lower bound to Clamp.
                    upper), // Pass the upper bound to Clamp.

            JadeBoundaryHandling.Reflect =>
                Reflect(
                    value,
                    lower, // Pass the lower bound to Reflect.
                    upper), // Pass the upper bound to Reflect.

            _ => // Use this fallback for modes that have no more specific branch.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(handling))
        };
    } // End HandleBoundary after resolving its result or failure path.

    private static double Reflect(
        double value,
        double lower,
        double upper)
    { // Prepare the local state needed to produce the result of Reflect.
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
            : upper -
                (modulo - width);
    } // End Reflect after resolving its result or failure path.

    private static int CompareGeneration(
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        int activePopulationSize,
        DeSelectionFeedback[] feedback,
        bool[] selected,
        bool[] successful,
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        DeExecutionOptions execution,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the local state needed to produce the result of CompareGeneration.
        Array.Clear(
            selected,
            0,
            activePopulationSize);

        Array.Clear(
            successful,
            0,
            activePopulationSize);

        int successCount = 0; // Track the success count separately from the candidate data.

        DeRangeExecutor.ForTargets(
            activePopulationSize,
            buffers.Dimension, // Pass the number of decision coordinates to ForTargets.
            execution,
            (start, end) =>
            { // Keep the callback's work scoped to the current invocation.
                int localSuccesses = 0;

                for (int target = start; // Process one target candidate per pass of this generation loop.
                     target < end;
                     target++) // Advance the target candidate index after accounting for the current item.
                { // Process the current item selected by the target index.
                    double parentFitness =
                        buffers.GetFitness(
                            target); // Supply the target candidate index to the evaluation operation.

                    double trialFitness = // Compute the proposed fitness once for the operations that follow.
                        buffers.GetTrialFitness( // Compute the proposed fitness using the operation and inputs below.
                            target); // Supply the target candidate index to the evaluation operation.

                    bool strictlyBetter =
                        sense.IsBetter(
                            trialFitness, // Pass the proposed fitness to IsBetter.
                            parentFitness);

                    bool equal =
                        trialFitness ==
                        parentFitness;

                    selected[target] =
                        strictlyBetter ||
                        equal;

                    successful[target] =
                        strictlyBetter;

                    feedback[target] =
                        new DeSelectionFeedback(
                            target, // Use the target candidate index when determining the next selection.
                            strictlyBetter,
                            parentFitness,
                            trialFitness, // Use the proposed fitness when determining the next selection.
                            strictlyBetter
                                ? Math.Abs(
                                    parentFitness -
                                    trialFitness) // Use the proposed fitness as the reference being subtracted.
                                : 0.0);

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
    } // End CompareGeneration after resolving its result or failure path.

    private static void ArchiveSuccessfulParents(
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        int activePopulationSize,
        DeExternalArchive archive,
        bool[] successful,
        IRandomSource archiveRandom) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Limit intermediate state for ArchiveSuccessfulParents to the current operation.
        for (int target = 0; // Process one target candidate per pass of this generation loop.
             target < activePopulationSize;
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            if (!successful[target])
            {
                continue;
            }

            archive.Add(
                buffers.GetVectorReadOnly(
                    target), // Pass the target candidate index to GetVectorReadOnly.
                archiveRandom);
        } // Finish the current indexed update before advancing target.
    } // Return control to the caller after ArchiveSuccessfulParents completes.

    private static void CommitSelectedTrials(
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        int activePopulationSize,
        bool[] selected,
        DeExecutionOptions execution,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Limit intermediate state for CommitSelectedTrials to the current operation.
        DeRangeExecutor.ForTargets(
            activePopulationSize,
            buffers.Dimension, // Pass the number of decision coordinates to ForTargets.
            execution,
            (start, end) =>
            { // Keep the callback's work scoped to the current invocation.
                for (int target = start; // Process one target candidate per pass of this generation loop.
                     target < end;
                     target++) // Advance the target candidate index after accounting for the current item.
                { // Process the current item selected by the target index.
                    if (!selected[target])
                    {
                        continue;
                    }

                    buffers
                        .GetTrialVectorReadOnly(
                            target) // Pass the target candidate index to GetTrialVectorReadOnly.
                        .CopyTo(
                            buffers.GetVector(
                                target)); // Pass the target candidate index to GetVector.

                    buffers.SetFitness(
                        target, // Supply the target candidate index to the evaluation operation.
                        buffers.GetTrialFitness(
                            target)); // Supply the target candidate index to the evaluation operation.
                } // Finish the current indexed update before advancing target.
            },
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // Return control to the caller after CommitSelectedTrials completes.

    private static void RankPopulation(
        DePopulationBuffers population,
        int[] ranking,
        double[] keys,
        int count,
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        DeFitnessIndexComparer rankingComparer)
    { // Limit intermediate state for RankPopulation to the current operation.
        PrepareRanking(ranking, count);
        if (sense is not (OptimizationSense.Minimize or OptimizationSense.Maximize))
        {
            Array.Sort(ranking, 0, count, rankingComparer);
            return;
        }

        ReadOnlySpan<double> fitness = population.FitnessReadOnly;
        bool maximize = sense == OptimizationSense.Maximize;
        for (int i = 0; i < count; i++)
        { // Process the current item selected by the i index.
            double value = fitness[i];
            keys[i] = double.IsNaN(value) ? double.PositiveInfinity : maximize ? -value : value;
        } // Finish the current indexed update before advancing i.

        Array.Sort(keys, ranking, 0, count);

        // The primitive sort gives the fitness order. Resolve equal keys with
        // the canonical comparer, including the NaN and infinity group.
        for (int start = 0; start < count;)
        { // Process the current item selected by the start index.
            int end = start + 1;
            while (end < count && keys[end] == keys[start])
                end++;

            if (end - start > 1)
                Array.Sort(ranking, start, end - start, rankingComparer);

            start = end;
        } // Finish the current indexed update before advancing start.
    } // Return control to the caller after RankPopulation completes.


    private static int ReducePopulation(
        DePopulationBuffers population,
        DeParameterBuffers parameterBuffers,
        int[] ranking,
        int[] survivorIndices,
        double[] rankingKeys,
        OptimizationSense rankingSense, // Interpret objective comparisons using the caller's direction.
        DeFitnessIndexComparer rankingComparer,
        int activePopulationSize,
        int targetPopulationSize)
    { // Prepare the local state needed to produce the result of ReducePopulation.
        if (targetPopulationSize >=
            activePopulationSize)
        {
            return activePopulationSize;
        }

        RankPopulation(population, ranking, rankingKeys, activePopulationSize, rankingSense, rankingComparer);

        // Survivors retain their original relative order during compaction.
        // A missing index is marked until the new position is known.
        Array.Fill(survivorIndices, -1, 0, activePopulationSize);
        for (int rank = 0; rank < targetPopulationSize; rank++)
            survivorIndices[ranking[rank]] = 0;

        int write = 0;
        for (int read = 0; read < activePopulationSize; read++)
        { // Process the current item selected by the read index.
            if (survivorIndices[read] < 0)
                continue;

            survivorIndices[read] = write;

            if (write != read)
            {
                population
                    .GetVectorReadOnly(read)
                    .CopyTo(
                        population.GetVector(write));

                population.SetFitness(
                    write,
                    population.GetFitness(read));

                DeControlParameters parentParameters =
                    parameterBuffers.GetParent(read);

                DeControlParameters trialParameters =
                    parameterBuffers.GetTrial(read);

                parameterBuffers.SetParent(
                    write,
                    in parentParameters);

                parameterBuffers.SetTrial(
                    write,
                    in trialParameters);
            }

            write++;
        } // Finish the current indexed update before advancing read.

        if (write != targetPopulationSize)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "L-SHADE population compaction did not produce the requested size.");
        } // Continue into the operation only when the guard permits it.

        for (int rank = 0; rank < targetPopulationSize; rank++)
            ranking[rank] = survivorIndices[ranking[rank]];

        return targetPopulationSize;
    } // End ReducePopulation after resolving its result or failure path.
} // End the scope of the members that make up LShadeOptimizer.
