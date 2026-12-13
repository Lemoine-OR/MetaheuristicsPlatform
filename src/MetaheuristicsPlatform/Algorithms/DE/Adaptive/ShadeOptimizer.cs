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

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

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
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = "shade-2013",
            Name = // Set the constructed object's name before using it.
                "Success-History Based Adaptive Differential Evolution",
            Acronym = "SHADE", // Set the constructed object's acronym before using it.
            SolutionModel = // Set the constructed object's solution model before using it.
                MetaheuristicSolutionModel.Population,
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
                    DeAdaptiveReferences.TanabeFukunaga2013
                } // Keep the array entries together as one ordered input.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public ShadeParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
        new(); // Start with a freshly constructed value using its default configuration.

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
            throw new NotSupportedException( // Reject an operation outside the contract supported by this implementation.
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
            new DePopulationBuffers( // Construct the value used for the parent population before invoking its consumers.
                populationSize, // Pass the active population size to DePopulationBuffers.
                dimension); // Pass the number of decision coordinates to DePopulationBuffers.

        var parameterBuffers =
            new DeParameterBuffers( // Construct the value used for parameter buffers before invoking its consumers.
                populationSize); // Pass the active population size to DeParameterBuffers.

        ShadeParameterAdaptationPolicy adaptation =
            parameters.CreateAdaptationPolicy();

        adaptation.Initialize(
            parameterBuffers,
            populationSize); // Use the active population size when building the requested state or component.

        var randomStreams =
            new DeTargetRandomStreams( // Construct the value used for the indexed random streams for this run before invoking its consumers.
                populationSize, // Pass the active population size to DeTargetRandomStreams.
                runtimeOptions.Seed,
                runtimeOptions.RandomSourceFactory);

        DeExternalArchive? archive =
            parameters.UseExternalArchive // Resolve the donor or solution archive using the condition that selects the appropriate value.
                ? new DeExternalArchive(
                    populationSize, // Pass the active population size to DeExternalArchive.
                    dimension) // Pass the number of decision coordinates to DeExternalArchive.
                : null;

        var ranking =
            new int[populationSize]; // Reserve the ordered storage for ranking before its entries are used.

        for (int i = 0; // Index this pass using the active population size as its boundary.
             i < populationSize; // Keep this pass within the range ending at populationSize.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            ranking[i] = i; // Store this step's value in the selected entry of ranking.
        } // Finish the current indexed update before advancing i.

        OptimizationSense rankingSense = problem.Sense;
        var rankingComparer = new DeFitnessIndexComparer(population, rankingSense);
        bool canPartition = rankingSense is OptimizationSense.Minimize or OptimizationSense.Maximize;
        Comparison<int> compareRank = rankingComparer.Compare;
        int pBestCount = // Track the p best count separately from the candidate data.
            Math.Clamp( // Project the value into the lower and upper limits supplied below.
                (int)Math.Ceiling(parameters.PBestFraction * populationSize), // Project this proposed value into the permitted interval.
                1, // Supply the smallest value admitted by the projection.
                populationSize); // Pass the active population size to Clamp.

        var feedback =
            GC.AllocateUninitializedArray<DeSelectionFeedback>( // Compute feedback from the inputs supplied in the following call.
                populationSize); // Pass the active population size to AllocateUninitializedArray.

        var selected =
            GC.AllocateUninitializedArray<bool>( // Compute selected from the inputs supplied in the following call.
                populationSize); // Pass the active population size to AllocateUninitializedArray.

        var successful =
            GC.AllocateUninitializedArray<bool>( // Compute successful from the inputs supplied in the following call.
                populationSize); // Pass the active population size to AllocateUninitializedArray.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<double[]>( // Create shared evaluation, stopping, and progress accounting for continuous vectors.
                Descriptor,
                problem, // Pass the problem definition to OptimizationContext<double[]>.
                solutionCloner, // Pass the solution snapshot policy to OptimizationContext<double[]>.
                stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<double[]>.
                runtimeOptions,
                callback, // Pass the progress observer to OptimizationContext<double[]>.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        long functionEvaluations = 0; // Initialize the objective-evaluation count before accumulating contributions.

        var state = // Compute the current algorithm state once for the operations that follow.
            CreateState( // Compute the current algorithm state using the operation and inputs below.
                populationSize, // Capture the active population size in the state snapshot.
                dimension, // Capture the number of decision coordinates in the state snapshot.
                successfulTrials: 0, // Set the successful trials input explicitly for CreateState.
                archiveCount: 0, // Set the archive count input explicitly for CreateState.
                adaptation); // Carry the computed adaptation into CreateState.

        context.Start(state); // Publish the initial state before advancing the search.

        InitializePopulation(
            population, // Use the parent population when building the requested state or component.
            continuousProblem.SearchSpace, // Use the dimension and bounds from the checked continuous problem contract.
            parameters.VariationExecution, // Use the caller's variation scheduling policy for movement or selection.
            randomStreams, // Use the indexed random streams for this run when building the requested state or component.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        EvaluatePopulation( // Evaluate the selected population buffer before committing any selection decisions.
            continuousProblem, // Supply the problem definition to the evaluation operation.
            parameters.EvaluationExecution, // Use the caller's scheduling policy for objective evaluation.
            population, // Supply the parent population to the evaluation operation.
            useTrialPopulation: false, // Select the parent buffer for initial evaluation or publication.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        functionEvaluations += // Charge the completed batch against the method's objective-evaluation counter.
            populationSize;

        CommitPopulationEvaluations( // Publish the evaluated fitness values to shared run accounting.
            context, // Pass the context carrying run state and services to CommitPopulationEvaluations.
            population, // Pass the parent population to CommitPopulationEvaluations.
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

        int generation = 0; // Initialize the current generation index before accumulating contributions.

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
                randomStreams); // Carry the indexed random streams for this run across the search step boundary.

            BuildTrialPopulation( // Construct trial vectors while leaving the parent generation available for every donor lookup.
                population, // Provide the population from which this generation reads or selects candidates.
                parameterBuffers,
                archive, // Pass the donor or solution archive to BuildTrialPopulation.
                ranking,
                pBestCount, // Use the current p best count for BuildTrialPopulation.
                continuousProblem.SearchSpace, // Use the dimension and bounds from the checked continuous problem contract.
                parameters, // Pass the method-specific settings to BuildTrialPopulation.
                randomStreams, // Pass the indexed random streams for this run to BuildTrialPopulation.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            EvaluatePopulation( // Evaluate the selected population buffer before committing any selection decisions.
                continuousProblem, // Supply the problem definition to the evaluation operation.
                parameters.EvaluationExecution, // Use the caller's scheduling policy for objective evaluation.
                population, // Supply the parent population to the evaluation operation.
                useTrialPopulation: true, // Select the trial buffer rather than the incumbent parents.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            functionEvaluations += // Charge the completed batch against the method's objective-evaluation counter.
                populationSize;

            CommitPopulationEvaluations( // Publish the evaluated fitness values to shared run accounting.
                context, // Pass the context carrying run state and services to CommitPopulationEvaluations.
                population, // Pass the parent population to CommitPopulationEvaluations.
                useTrialPopulation: true); // Select the trial buffer rather than the incumbent parents.

            int successes =
                CompareGeneration( // Compare trial and parent scores before overwriting either generation.
                    population, // Provide the population from which this generation reads or selects candidates.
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
                    archive, // Pass the donor or solution archive to ArchiveSuccessfulParents.
                    successful,
                    randomStreams); // Pass the indexed random streams for this run to ArchiveSuccessfulParents.
            } // Finish archive handling before continuing with generation work.

            CommitSelectedTrials( // Promote accepted trials after comparisons and archive handling are complete.
                population, // Provide the population from which this generation reads or selects candidates.
                selected,
                parameters.VariationExecution, // Use the caller's variation scheduling policy for movement or selection.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            adaptation.CompleteGeneration( // Feed the generation's success observations into future parameter sampling.
                in adaptationContext, // Pass the current generation and budget snapshot without making another value copy.
                parameterBuffers,
                feedback);

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                CreateState(
                    populationSize, // Capture the active population size in the state snapshot.
                    dimension, // Capture the number of decision coordinates in the state snapshot.
                    successes, // Carry the computed successes into CreateState.
                    archive?.Count ?? 0,
                    adaptation); // Carry the computed adaptation into CreateState.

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

    private static ShadeIterationState CreateState(
        int populationSize, // Use the number of active candidates rather than the allocated population capacity.
        int dimension, // Size the constructed representation for this many coordinates.
        int successfulTrials,
        int archiveCount, // Use the caller's archive count to scope this operation.
        ShadeParameterAdaptationPolicy adaptation)
    { // Prepare the inputs and configuration assembled by CreateState.
        ReadOnlySpan<double> memoryF =
            adaptation.Memory.DifferentialWeights;

        ReadOnlySpan<double> memoryCr =
            adaptation.Memory.CrossoverProbabilities;

        double sumF = 0.0;
        double sumCr = 0.0;

        for (int i = 0;
             i < memoryF.Length; // Keep this pass within the range ending at memoryF.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            sumF += memoryF[i];
            sumCr += memoryCr[i];
        } // Finish the current indexed update before advancing i.

        return new ShadeIterationState( // Package this path's result using ShadeIterationState.
            populationSize, // Capture the active population size in the state snapshot.
            dimension, // Capture the number of decision coordinates in the state snapshot.
            successfulTrials, // Carry the computed successful trials into ShadeIterationState.
            archiveCount, // Use the current archive count for ShadeIterationState.
            adaptation.MemoryPosition,
            sumF / memoryF.Length,
            sumCr / memoryCr.Length);
    } // Finish construction before returning the requested component or value.

    private static void InitializePopulation(
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        DeExecutionOptions execution,
        DeTargetRandomStreams randomStreams, // Use the indexed random streams for this run supplied by the caller.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the state consumed by the first search update.
        DeRangeExecutor.ForTargets(
            buffers.PopulationSize, // Pass the configured population size to ForTargets.
            buffers.Dimension, // Pass the number of decision coordinates to ForTargets.
            execution,
            (start, end) =>
            { // Keep the callback's work scoped to the current invocation.
                for (int target = start; // Process one target candidate per pass of this generation loop.
                     target < end; // Keep this pass within the range ending at end.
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
        ISpanContinuousOptimizationProblem problem, // Use the problem definition supplied by the caller.
        EvaluationExecutionOptions execution,
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        bool useTrialPopulation,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Keep the evaluation state and temporary results scoped to this call.
        EvaluationExecutor.ForCandidates(
            buffers.PopulationSize, // Pass the configured population size to ForCandidates.
            buffers.Dimension, // Pass the number of decision coordinates to ForCandidates.
            problem.EvaluationCharacteristics,
            execution,
            (start, end) =>
            { // Keep the callback's work scoped to the current invocation.
                for (int target = start; // Process one target candidate per pass of this generation loop.
                     target < end; // Keep this pass within the range ending at end.
                     target++) // Advance the target candidate index after accounting for the current item.
                { // Process the current item selected by the target index.
                    ReadOnlySpan<double> vector =
                        useTrialPopulation // Resolve vector using the condition that selects the appropriate value.
                            ? buffers.GetTrialVectorReadOnly(target)
                            : buffers.GetVectorReadOnly(target);

                    double fitness = // Compute the fitness data once for the operations that follow.
                        problem.Evaluate(vector); // Compute the fitness data using the operation and inputs below.

                    if (useTrialPopulation)
                    { // Keep the work that requires this condition separate from its alternative.
                        buffers.SetTrialFitness(
                            target, // Supply the target candidate index to the evaluation operation.
                            fitness); // Supply the fitness data to the evaluation operation.
                    } // Finish the selected case before the common continuation.
                    else // Select the alternative path when the preceding guard does not hold.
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
        OptimizationContext<double[]> context, // Use the context carrying run state and services supplied by the caller.
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        bool useTrialPopulation)
    { // Limit intermediate state for CommitPopulationEvaluations to the current operation.
        for (int target = 0; // Index this pass using the configured population size as its boundary.
             target < buffers.PopulationSize; // Keep this pass within the range ending at buffers.PopulationSize.
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            double value =
                useTrialPopulation // Resolve value using the condition that selects the appropriate value.
                    ? buffers.GetTrialFitness(target)
                    : buffers.GetFitness(target);

            if (context.WouldImprove(value))
            { // Keep the work that requires this condition separate from its alternative.
                double[] snapshot =
                    (useTrialPopulation
                        ? buffers.GetTrialVectorReadOnly(target)
                        : buffers.GetVectorReadOnly(target))
                    .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

                context.RegisterOwnedExternalEvaluationSnapshot(
                    snapshot,
                    value);
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                context.RegisterExternalEvaluation(
                    value);
            } // Finish the alternative path before continuing.
        } // Finish the current indexed update before advancing target.
    } // Return control to the caller after CommitPopulationEvaluations completes.

    private static void RankBestCandidates(
        Span<int> ranking,
        int pBestCount, // Use the caller's p best count to scope this operation.
        Comparison<int> compareRank,
        bool canPartition)
    { // Limit intermediate state for RankBestCandidates to the current operation.
        if (!canPartition || ranking.Length < 32 || pBestCount > ranking.Length / 2)
        { // Apply the case selected by the size of the inputs or current state.
            ranking.Sort(compareRank);
            return; // Exit this path before performing the remaining work of the operation.
        } // Finish processing the size-dependent case.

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
                return; // Exit this path before performing the remaining work of the operation.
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
                    break; // End the current traversal once this branch establishes its outcome.

                (ranking[low], ranking[high]) = (ranking[high], ranking[low]);
                low++;
                high--;
            } // Return to the condition before attempting another pass.

            if (lastBest <= high)
                right = high;
            else // Select the alternative path when the preceding guard does not hold.
                left = high + 1;
        } // Return to the condition before attempting another pass.

        ranking[..pBestCount].Sort(compareRank);
    } // Return control to the caller after RankBestCandidates completes.

    private static void BuildTrialPopulation(
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        DeParameterBuffers parameterBuffers,
        DeExternalArchive? archive, // Use the donor or solution archive supplied by the caller.
        int[] ranking,
        int pBestCount, // Use the caller's p best count to scope this operation.
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        ShadeParameters parameters, // Use the method-specific settings supplied by the caller.
        DeTargetRandomStreams randomStreams, // Use the indexed random streams for this run supplied by the caller.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Limit intermediate state for BuildTrialPopulation to the current operation.

        DeRangeExecutor.ForTargets(
            buffers.PopulationSize, // Pass the configured population size to ForTargets.
            buffers.Dimension, // Pass the number of decision coordinates to ForTargets.
            parameters.VariationExecution, // Use the caller's variation scheduling policy for movement or selection.
            (start, end) =>
            { // Keep the callback's work scoped to the current invocation.
                ReadOnlySpan<double> lower =
                    searchSpace.LowerBounds;

                ReadOnlySpan<double> upper =
                    searchSpace.UpperBounds;

                for (int target = start; // Process one target candidate per pass of this generation loop.
                     target < end; // Keep this pass within the range ending at end.
                     target++) // Advance the target candidate index after accounting for the current item.
                { // Process the current item selected by the target index.
                    IRandomSource random = // Resolve the random source used by the operations that follow.
                        randomStreams.Get(target); // Compute the caller's random stream using the operation and inputs below.

                    int pBest =
                        ranking[
                            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                                pBestCount)]; // Set the exclusive upper endpoint of the integer draw.

                    int r1;

                    do
                    { // Attempt the work before checking whether another pass is needed.
                        r1 =
                            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                                buffers.PopulationSize); // Pass the configured population size to NextInt32.
                    } // Evaluate the continuation rule after completing this attempt.
                    while (r1 == target);

                    bool r2FromArchive;
                    int r2Index;

                    SelectR2(
                        random, // Continue sampling from the stream supplied by the caller.
                        buffers.PopulationSize, // Use the configured population size when determining the next selection.
                        archive?.Count ?? 0,
                        target, // Use the target candidate index when determining the next selection.
                        r1,
                        out r2FromArchive, // Receive r2FromArchive as an output of SelectR2.
                        out r2Index); // Receive r2Index as an output of SelectR2.

                    DeControlParameters control =
                        parameterBuffers.GetTrial( // Compute control from the inputs supplied in the following call.
                            target); // Pass the target candidate index to GetTrial.

                    ReadOnlySpan<double> current = // Compute the incumbent solution once for the operations that follow.
                        buffers.GetVectorReadOnly( // Compute the incumbent solution using the operation and inputs below.
                            target); // Pass the target candidate index to GetVectorReadOnly.

                    ReadOnlySpan<double> pBestVector =
                        buffers.GetVectorReadOnly( // Compute p best vector from the inputs supplied in the following call.
                            pBest);

                    ReadOnlySpan<double> r1Vector =
                        buffers.GetVectorReadOnly( // Compute r1 vector from the inputs supplied in the following call.
                            r1);

                    ReadOnlySpan<double> r2Vector =
                        r2FromArchive // Resolve r2 vector using the condition that selects the appropriate value.
                            ? archive!.GetVectorReadOnly(
                                r2Index) // Use the current r2 index for GetVectorReadOnly.
                            : buffers.GetVectorReadOnly(
                                r2Index); // Use the current r2 index for GetVectorReadOnly.

                    Span<double> trial = // Compute the proposed trial representation once for the operations that follow.
                        buffers.GetTrialVector( // Compute the proposed trial representation using the operation and inputs below.
                            target); // Pass the target candidate index to GetTrialVector.

                    int forcedDimension =
                        random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                            buffers.Dimension); // Pass the number of decision coordinates to NextInt32.

                    for (int d = 0; // Index this pass using the number of decision coordinates as its boundary.
                         d < buffers.Dimension; // Keep this pass within the range ending at buffers.Dimension.
                         d++) // Advance the traversal index only after processing the current entry.
                    { // Process the current item selected by the d index.
                        bool fromMutant =
                            d == forcedDimension ||
                            random.NextDouble() <
                                control.CrossoverProbability;

                        if (!fromMutant)
                        {
                            trial[d] = // Load the indexed entry from the proposed trial representation from the selected buffer position.
                                current[d];

                            continue; // Leave this entry out of the remaining work for the current pass.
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
        int populationSize, // Use the number of active candidates rather than the allocated population capacity.
        int archiveCount, // Use the caller's archive count to scope this operation.
        int target, // Use the target candidate index supplied by the caller.
        int r1,
        out bool fromArchive, // Return the from archive through this output parameter.
        out int index) // Return the index through this output parameter.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        int unionCount = // Track the union count separately from the candidate data.
            populationSize + // Include the active population size as an additive contribution.
            archiveCount;

        while (true)
        { // Perform one pass while the loop condition still permits progress.
            int selected =
                random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                    unionCount); // Set the exclusive upper endpoint of the integer draw.

            if (selected < populationSize)
            {
                if (selected == target ||
                    selected == r1)
                {
                    continue; // Exclude the already selected target from this pass.
                }

                fromArchive = false;
                index = selected;
                return; // Exit this path before performing the remaining work of the operation.
            }

            fromArchive = true;
            index =
                selected -
                populationSize; // Use the active population size as the reference being subtracted.
            return;
        } // Return to the condition before attempting another pass.
    } // Return the selected item or outcome before the caller applies the next update.

    private static double HandleBoundary(
        double value,
        double targetValue,
        double lower, // Use the lower bound supplied by the caller.
        double upper, // Use the upper bound supplied by the caller.
        JadeBoundaryHandling handling)
    { // Prepare the local state needed to produce the result of HandleBoundary.
        if (value >= lower &&
            value <= upper)
        {
            return value; // Pass the resulting value back to the caller.
        }

        return handling switch
        { // Choose an outcome according to the incoming mode or category.
            JadeBoundaryHandling.MidpointToTarget =>
                value < lower
                    ? 0.5 * (lower + targetValue)
                    : 0.5 * (upper + targetValue),

            JadeBoundaryHandling.Clamp =>
                Math.Clamp( // Project the value into the lower and upper limits supplied below.
                    value, // Project this proposed value into the permitted interval.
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
        double lower, // Use the lower bound supplied by the caller.
        double upper) // Use the upper bound supplied by the caller.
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

        return modulo <= width // Choose the caller-visible result according to the condition below.
            ? lower + modulo
            : upper - (modulo - width);
    } // End Reflect after resolving its result or failure path.

    private static int CompareGeneration(
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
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
            buffers.PopulationSize); // Pass the configured population size to Clear.

        Array.Clear(
            successful,
            0,
            buffers.PopulationSize); // Pass the configured population size to Clear.

        int successCount = 0; // Track the success count separately from the candidate data.

        DeRangeExecutor.ForTargets(
            buffers.PopulationSize, // Pass the configured population size to ForTargets.
            buffers.Dimension, // Pass the number of decision coordinates to ForTargets.
            execution,
            (start, end) =>
            { // Keep the callback's work scoped to the current invocation.
                int localSuccesses = 0;

                for (int target = start; // Process one target candidate per pass of this generation loop.
                     target < end; // Keep this pass within the range ending at end.
                     target++) // Advance the target candidate index after accounting for the current item.
                { // Process the current item selected by the target index.
                    double parentFitness =
                        buffers.GetFitness( // Compute parent fitness from the inputs supplied in the following call.
                            target); // Supply the target candidate index to the evaluation operation.

                    double trialFitness = // Compute the proposed fitness once for the operations that follow.
                        buffers.GetTrialFitness( // Compute the proposed fitness using the operation and inputs below.
                            target); // Supply the target candidate index to the evaluation operation.

                    bool strictlyBetter =
                        sense.IsBetter( // Compute strictly better from the inputs supplied in the following call.
                            trialFitness, // Pass the proposed fitness to IsBetter.
                            parentFitness);

                    bool equal =
                        trialFitness ==
                        parentFitness;

                    selected[target] = // Store this step's value in the selected entry of selected.
                        strictlyBetter ||
                        equal;

                    successful[target] = // Store this step's value in the selected entry of successful.
                        strictlyBetter;

                    double improvement =
                        strictlyBetter // Resolve improvement using the condition that selects the appropriate value.
                            ? Math.Abs(
                                parentFitness -
                                trialFitness) // Use the proposed fitness as the reference being subtracted.
                            : 0.0;

                    feedback[target] = // Store this step's value in the selected entry of feedback.
                        new DeSelectionFeedback(
                            target, // Use the target candidate index when determining the next selection.
                            strictlyBetter,
                            parentFitness,
                            trialFitness, // Use the proposed fitness when determining the next selection.
                            improvement);

                    if (strictlyBetter)
                    {
                        localSuccesses++;
                    }
                } // Finish the current indexed update before advancing target.

                if (localSuccesses != 0)
                {
                    Interlocked.Add(
                        ref successCount, // Allow Add to update successCount in the caller's storage.
                        localSuccesses);
                }
            },
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        return successCount; // Pass the resulting success count back to the caller.
    } // End CompareGeneration after resolving its result or failure path.

    private static void ArchiveSuccessfulParents(
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        DeExternalArchive archive, // Use the donor or solution archive supplied by the caller.
        bool[] successful,
        DeTargetRandomStreams randomStreams) // Use the indexed random streams for this run supplied by the caller.
    { // Limit intermediate state for ArchiveSuccessfulParents to the current operation.
        for (int target = 0; // Index this pass using the configured population size as its boundary.
             target < buffers.PopulationSize; // Keep this pass within the range ending at buffers.PopulationSize.
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            if (!successful[target])
            {
                continue; // Leave this entry out of the remaining work for the current pass.
            }

            archive.Add(
                buffers.GetVectorReadOnly(target),
                randomStreams.Get(target));
        } // Finish the current indexed update before advancing target.
    } // Return control to the caller after ArchiveSuccessfulParents completes.

    private static void CommitSelectedTrials(
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        bool[] selected,
        DeExecutionOptions execution,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Limit intermediate state for CommitSelectedTrials to the current operation.
        DeRangeExecutor.ForTargets(
            buffers.PopulationSize, // Pass the configured population size to ForTargets.
            buffers.Dimension, // Pass the number of decision coordinates to ForTargets.
            execution,
            (start, end) =>
            { // Keep the callback's work scoped to the current invocation.
                for (int target = start; // Process one target candidate per pass of this generation loop.
                     target < end; // Keep this pass within the range ending at end.
                     target++) // Advance the target candidate index after accounting for the current item.
                { // Process the current item selected by the target index.
                    if (!selected[target])
                    {
                        continue; // Leave this entry out of the remaining work for the current pass.
                    }

                    buffers
                        .GetTrialVectorReadOnly(target)
                        .CopyTo(
                            buffers.GetVector(target)); // Write the copied values into this destination while preserving source order.

                    buffers.SetFitness(
                        target, // Supply the target candidate index to the evaluation operation.
                        buffers.GetTrialFitness(target));
                } // Finish the current indexed update before advancing target.
            },
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // Return control to the caller after CommitSelectedTrials completes.
} // End the scope of the members that make up ShadeOptimizer.
