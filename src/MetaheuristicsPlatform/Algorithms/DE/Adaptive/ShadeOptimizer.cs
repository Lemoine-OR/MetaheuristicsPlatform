using System.Numerics; // Bring the System.Numerics contracts into scope for this file.
using MetaheuristicsPlatform.Algorithms.DE.Execution; // Bring the MetaheuristicsPlatform.Algorithms.DE.Execution contracts into scope for this file.
using MetaheuristicsPlatform.Algorithms.DE.Random; // Bring the MetaheuristicsPlatform.Algorithms.DE.Random contracts into scope for this file.
using MetaheuristicsPlatform.Algorithms.DE.State; // Bring the MetaheuristicsPlatform.Algorithms.DE.State contracts into scope for this file.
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
public sealed class ShadeOptimizer : // Keep the state and operations for ShadeOptimizer together.
    IMetaheuristic<double[], ShadeParameters> // Provide the IMetaheuristic<double[], ShadeParameters> contract through this implementation.
{ // Keep the implementation and owned state for ShadeOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = "shade-2013", // Set the id for later work on this path.
            Name = // Set the constructed object's name before using it.
                "Success-History Based Adaptive Differential Evolution", // Use this value for the name update.
            Acronym = "SHADE", // Set the constructed object's acronym before using it.
            SolutionModel = // Set the constructed object's solution model before using it.
                MetaheuristicSolutionModel.Population, // Use this value for the solution model update.
            Families = // Group the implementation under the scientific families listed below.
                MetaheuristicFamily.Evolutionary, // Use this value for the families update.
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.EvolutionaryOperators | // Compute the next mechanisms from the following expression.
                MetaheuristicMechanism.Adaptive | // Advertise the algorithm's adaptive update mechanism.
                MetaheuristicMechanism.MemoryBased, // Include this flag alongside the other capabilities described by the mask.
            SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
                SearchSpaceKind.Continuous, // Use this value for the search spaces update.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    DeAdaptiveReferences.TanabeFukunaga2013 // Set entry 0 in the ordered data supplied by this initializer.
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

        if (problem is not // Reject the invalid input or state before the remaining operation can use it.
            ISpanContinuousOptimizationProblem continuousProblem) // Use the completed condition to select whether this branch may proceed.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new NotSupportedException( // Reject an operation outside the contract supported by this implementation.
                "The high-performance continuous SHADE implementation requires " + // Include this value in the accumulated sum.
                "ISpanContinuousOptimizationProblem."); // Include this value in the accumulated sum.
        } // Continue into the operation only when the guard permits it.

        OptimizationOptions runtimeOptions = // Keep the runtime options local to the operation that uses it below.
            options ?? // Provide the initial value for the runtime options.
            new OptimizationOptions(); // Supply the fallback when the preferred value is unavailable.

        runtimeOptions.Validate(); // Check the preconditions enforced by Validate before continuing.

        int populationSize = // Keep the population size local to the operation that uses it below.
            parameters.PopulationSize; // Read the current population size into the local population size.

        int dimension = // Resolve the number of coordinates before allocating or traversing candidate storage.
            continuousProblem.SearchSpace.Dimension; // Read the current dimension into the local dimension.

        var population = // Keep the population local to the operation that uses it below.
            new DePopulationBuffers( // Construct the value used for the parent population before invoking its consumers.
                populationSize, // Pass the active population size to DePopulationBuffers.
                dimension); // Pass the number of decision coordinates to DePopulationBuffers.

        var parameterBuffers = // Keep the parameter buffers local to the operation that uses it below.
            new DeParameterBuffers( // Construct the value used for parameter buffers before invoking its consumers.
                populationSize); // Pass the active population size to DeParameterBuffers.

        ShadeParameterAdaptationPolicy adaptation = // Keep the adaptation local to the operation that uses it below.
            parameters.CreateAdaptationPolicy(); // Use the result of CreateAdaptationPolicy as the adaptation for subsequent work.

        adaptation.Initialize( // Prepare state through Initialize before consuming it.
            parameterBuffers, // Supply parameterBuffers as input 1 to Initialize.
            populationSize); // Use the active population size when building the requested state or component.

        var randomStreams = // Keep the random streams local to the operation that uses it below.
            new DeTargetRandomStreams( // Construct the value used for the indexed random streams for this run before invoking its consumers.
                populationSize, // Pass the active population size to DeTargetRandomStreams.
                runtimeOptions.Seed, // Read the seed value for DeTargetRandomStreams.
                runtimeOptions.RandomSourceFactory); // Read the random source factory value for DeTargetRandomStreams.

        DeExternalArchive? archive = // Keep the archive local to the operation that uses it below.
            parameters.UseExternalArchive // Resolve the donor or solution archive using the condition that selects the appropriate value.
                ? new DeExternalArchive( // Use this value when the preceding condition holds.
                    populationSize, // Pass the active population size to DeExternalArchive.
                    dimension) // Pass the number of decision coordinates to DeExternalArchive.
                : null; // Use this alternative when the preceding condition fails.

        var ranking = // Keep the ranking local to the operation that uses it below.
            new int[populationSize]; // Reserve the ordered storage for ranking before its entries are used.

        for (int i = 0; // Index this pass using the active population size as its boundary.
             i < populationSize; // Keep this pass within the range ending at populationSize.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            ranking[i] = i; // Store this step's value in the selected entry of ranking.
        } // Finish the current indexed update before advancing i.

        OptimizationSense rankingSense = problem.Sense; // Keep the ranking sense local to the operation that uses it below.
        var rankingComparer = new DeFitnessIndexComparer(population, rankingSense); // Keep the ranking comparer local to the operation that uses it below.
        bool canPartition = rankingSense is OptimizationSense.Minimize or OptimizationSense.Maximize; // Keep the can partition local to the operation that uses it below.
        Comparison<int> compareRank = rankingComparer.Compare; // Keep the compare rank local to the operation that uses it below.
        int pBestCount = // Track the p best count separately from the candidate data.
            Math.Clamp( // Project the value into the lower and upper limits supplied below.
                (int)Math.Ceiling(parameters.PBestFraction * populationSize), // Project this proposed value into the permitted interval.
                1, // Supply the smallest value admitted by the projection.
                populationSize); // Pass the active population size to Clamp.

        var feedback = // Keep the feedback local to the operation that uses it below.
            GC.AllocateUninitializedArray<DeSelectionFeedback>( // Compute feedback from the inputs supplied in the following call.
                populationSize); // Pass the active population size to AllocateUninitializedArray.

        var selected = // Keep the selected local to the operation that uses it below.
            GC.AllocateUninitializedArray<bool>( // Compute selected from the inputs supplied in the following call.
                populationSize); // Pass the active population size to AllocateUninitializedArray.

        var successful = // Keep the successful local to the operation that uses it below.
            GC.AllocateUninitializedArray<bool>( // Compute successful from the inputs supplied in the following call.
                populationSize); // Pass the active population size to AllocateUninitializedArray.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<double[]>( // Create shared evaluation, stopping, and progress accounting for continuous vectors.
                Descriptor, // Supply Descriptor as input 1 to OptimizationContext<double[]>.
                problem, // Pass the problem definition to OptimizationContext<double[]>.
                solutionCloner, // Pass the solution snapshot policy to OptimizationContext<double[]>.
                stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<double[]>.
                runtimeOptions, // Supply runtimeOptions as input 5 to OptimizationContext<double[]>.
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

        InitializePopulation( // Prepare state through InitializePopulation before consuming it.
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
            populationSize; // Use this value for the function evaluations update.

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

        while (true) // Use the exit checks inside the loop to determine when the work is finished.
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
                parameterBuffers, // Supply parameterBuffers as input 2 to PrepareGeneration.
                randomStreams); // Carry the indexed random streams for this run across the search step boundary.

            BuildTrialPopulation( // Construct trial vectors while leaving the parent generation available for every donor lookup.
                population, // Provide the population from which this generation reads or selects candidates.
                parameterBuffers, // Supply parameterBuffers as input 2 to BuildTrialPopulation.
                archive, // Pass the donor or solution archive to BuildTrialPopulation.
                ranking, // Supply ranking as input 4 to BuildTrialPopulation.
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
                populationSize; // Use this value for the function evaluations update.

            CommitPopulationEvaluations( // Publish the evaluated fitness values to shared run accounting.
                context, // Pass the context carrying run state and services to CommitPopulationEvaluations.
                population, // Pass the parent population to CommitPopulationEvaluations.
                useTrialPopulation: true); // Select the trial buffer rather than the incumbent parents.

            int successes = // Keep the successes local to the operation that uses it below.
                CompareGeneration( // Compare trial and parent scores before overwriting either generation.
                    population, // Provide the population from which this generation reads or selects candidates.
                    feedback, // Supply feedback as input 2 to CompareGeneration.
                    selected, // Supply selected as input 3 to CompareGeneration.
                    successful, // Supply successful as input 4 to CompareGeneration.
                    problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                    parameters.VariationExecution, // Use the caller's variation scheduling policy for movement or selection.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            if (archive is not null) // Use the donor or solution archive only when available.
            { // Use the optional donor archive only when the variant maintains one.
                ArchiveSuccessfulParents( // Preserve displaced parents for use as donor vectors in later generations.
                    population, // Pass the parent population to ArchiveSuccessfulParents.
                    archive, // Pass the donor or solution archive to ArchiveSuccessfulParents.
                    successful, // Supply successful as input 3 to ArchiveSuccessfulParents.
                    randomStreams); // Pass the indexed random streams for this run to ArchiveSuccessfulParents.
            } // Finish archive handling before continuing with generation work.

            CommitSelectedTrials( // Promote accepted trials after comparisons and archive handling are complete.
                population, // Provide the population from which this generation reads or selects candidates.
                selected, // Supply selected as input 2 to CommitSelectedTrials.
                parameters.VariationExecution, // Use the caller's variation scheduling policy for movement or selection.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            adaptation.CompleteGeneration( // Feed the generation's success observations into future parameter sampling.
                in adaptationContext, // Pass the current generation and budget snapshot without making another value copy.
                parameterBuffers, // Supply parameterBuffers as input 2 to CompleteGeneration.
                feedback); // Supply feedback as input 3 to CompleteGeneration.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                CreateState( // Use the result of CreateState to refresh the state.
                    populationSize, // Capture the active population size in the state snapshot.
                    dimension, // Capture the number of decision coordinates in the state snapshot.
                    successes, // Carry the computed successes into CreateState.
                    archive?.Count ?? 0, // Report the current archive size and use zero when the optional archive is absent.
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

    private static ShadeIterationState CreateState( // Construct the state consumed by the caller.
        int populationSize, // Use the number of active candidates rather than the allocated population capacity.
        int dimension, // Size the constructed representation for this many coordinates.
        int successfulTrials, // Receive the successful trials through the int contract.
        int archiveCount, // Use the caller's archive count to scope this operation.
        ShadeParameterAdaptationPolicy adaptation) // Receive the adaptation through the ShadeParameterAdaptationPolicy contract.
    { // Prepare the inputs and configuration assembled by CreateState.
        ReadOnlySpan<double> memoryF = // Keep the memory f local to the operation that uses it below.
            adaptation.Memory.DifferentialWeights; // Read the current differential weights into the local memory f.

        ReadOnlySpan<double> memoryCr = // Keep the memory cr local to the operation that uses it below.
            adaptation.Memory.CrossoverProbabilities; // Read the current crossover probabilities into the local memory cr.

        double sumF = 0.0; // Keep the sum f local to the operation that uses it below.
        double sumCr = 0.0; // Keep the sum cr local to the operation that uses it below.

        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < memoryF.Length; // Keep this pass within the range ending at memoryF.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            sumF += memoryF[i]; // Accumulate this contribution in the sum f.
            sumCr += memoryCr[i]; // Accumulate this contribution in the sum cr.
        } // Finish the current indexed update before advancing i.

        return new ShadeIterationState( // Package this path's result using ShadeIterationState.
            populationSize, // Capture the active population size in the state snapshot.
            dimension, // Capture the number of decision coordinates in the state snapshot.
            successfulTrials, // Carry the computed successful trials into ShadeIterationState.
            archiveCount, // Use the current archive count for ShadeIterationState.
            adaptation.MemoryPosition, // Read the memory position value for ShadeIterationState.
            sumF / memoryF.Length, // Use the normalized result as input 6 to ShadeIterationState.
            sumCr / memoryCr.Length); // Use the normalized result as input 7 to ShadeIterationState.
    } // Finish construction before returning the requested component or value.

    private static void InitializePopulation( // Perform initialize population using the supplied inputs.
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        DeExecutionOptions execution, // Receive the execution through the DeExecutionOptions contract.
        DeTargetRandomStreams randomStreams, // Use the indexed random streams for this run supplied by the caller.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the state consumed by the first search update.
        DeRangeExecutor.ForTargets( // Dispatch the work over target indices using the selected execution policy.
            buffers.PopulationSize, // Pass the configured population size to ForTargets.
            buffers.Dimension, // Pass the number of decision coordinates to ForTargets.
            execution, // Supply execution as input 3 to ForTargets.
            (start, end) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                for (int target = start; // Process one target candidate per pass of this generation loop.
                     target < end; // Keep this pass within the range ending at end.
                     target++) // Advance the target candidate index after accounting for the current item.
                { // Process the current item selected by the target index.
                    searchSpace.Sample( // Sample an initial candidate using the configured representation and bounds.
                        randomStreams.Get(target), // Use the value computed by Get as an input to Sample.
                        buffers.GetVector(target)); // Use the value computed by GetVector as an input to Sample.
                } // Finish the current indexed update before advancing target.
            }, // Finish supplying this expression's values before proceeding to its consumer.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // End initialization after setting up the initial search state.

    private static void EvaluatePopulation( // Perform evaluate population using the supplied inputs.
        ISpanContinuousOptimizationProblem problem, // Use the problem definition supplied by the caller.
        EvaluationExecutionOptions execution, // Receive the execution through the EvaluationExecutionOptions contract.
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        bool useTrialPopulation, // Receive the use trial population through the bool contract.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Keep the evaluation state and temporary results scoped to this call.
        EvaluationExecutor.ForCandidates( // Dispatch the evaluation work using the requested execution policy.
            buffers.PopulationSize, // Pass the configured population size to ForCandidates.
            buffers.Dimension, // Pass the number of decision coordinates to ForCandidates.
            problem.EvaluationCharacteristics, // Use problem's evaluation characteristics as an input to ForCandidates.
            execution, // Supply execution as input 4 to ForCandidates.
            (start, end) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                for (int target = start; // Process one target candidate per pass of this generation loop.
                     target < end; // Keep this pass within the range ending at end.
                     target++) // Advance the target candidate index after accounting for the current item.
                { // Process the current item selected by the target index.
                    ReadOnlySpan<double> vector = // Keep the vector local to the operation that uses it below.
                        useTrialPopulation // Resolve vector using the condition that selects the appropriate value.
                            ? buffers.GetTrialVectorReadOnly(target) // Use this value when the preceding condition holds.
                            : buffers.GetVectorReadOnly(target); // Use this alternative when the preceding condition fails.

                    double fitness = // Compute the fitness data once for the operations that follow.
                        problem.Evaluate(vector); // Compute the fitness data using the operation and inputs below.

                    if (useTrialPopulation) // Use the use trial population flag to select this path.
                    { // Keep the work that requires this condition separate from its alternative.
                        buffers.SetTrialFitness( // Perform the set trial fitness operation before continuing with this path.
                            target, // Supply the target candidate index to the evaluation operation.
                            fitness); // Supply the fitness data to the evaluation operation.
                    } // Finish the selected case before the common continuation.
                    else // Select the alternative path when the preceding guard does not hold.
                    { // Handle the complementary case after the preceding condition failed.
                        buffers.SetFitness( // Write the objective into the fitness slot paired with this candidate.
                            target, // Supply the target candidate index to the evaluation operation.
                            fitness); // Supply the fitness data to the evaluation operation.
                    } // Finish the alternative path before continuing.
                } // Finish the current indexed update before advancing target.
            }, // Finish supplying this expression's values before proceeding to its consumer.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // Finish this evaluation path before returning control to the caller.

    private static void CommitPopulationEvaluations( // Perform commit population evaluations using the supplied inputs.
        OptimizationContext<double[]> context, // Use the context carrying run state and services supplied by the caller.
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        bool useTrialPopulation) // Receive the use trial population through the bool contract.
    { // Limit intermediate state for CommitPopulationEvaluations to the current operation.
        for (int target = 0; // Index this pass using the configured population size as its boundary.
             target < buffers.PopulationSize; // Keep this pass within the range ending at buffers.PopulationSize.
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            double value = // Keep the value local to the operation that uses it below.
                useTrialPopulation // Resolve value using the condition that selects the appropriate value.
                    ? buffers.GetTrialFitness(target) // Use this value when the preceding condition holds.
                    : buffers.GetFitness(target); // Use this alternative when the preceding condition fails.

            if (context.WouldImprove(value)) // Use the predicate's outcome to decide whether to enter the guarded work.
            { // Keep the work that requires this condition separate from its alternative.
                double[] snapshot = // Keep the snapshot local to the operation that uses it below.
                    (useTrialPopulation // Materialize the current sequence as an array for subsequent use.
                        ? buffers.GetTrialVectorReadOnly(target) // Use this value when the preceding condition holds.
                        : buffers.GetVectorReadOnly(target)) // Use this alternative when the preceding condition fails.
                    .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

                context.RegisterOwnedExternalEvaluationSnapshot( // Perform the register owned external evaluation snapshot operation before continuing with this path.
                    snapshot, // Supply snapshot as input 1 to RegisterOwnedExternalEvaluationSnapshot.
                    value); // Supply value as input 2 to RegisterOwnedExternalEvaluationSnapshot.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                context.RegisterExternalEvaluation( // Update run accounting for an objective that was evaluated outside the context's own evaluator.
                    value); // Supply value as input 1 to RegisterExternalEvaluation.
            } // Finish the alternative path before continuing.
        } // Finish the current indexed update before advancing target.
    } // Return control to the caller after CommitPopulationEvaluations completes.

    private static void RankBestCandidates( // Perform rank best candidates using the supplied inputs.
        Span<int> ranking, // Receive the ranking through the Span<int> contract.
        int pBestCount, // Use the caller's p best count to scope this operation.
        Comparison<int> compareRank, // Receive the compare rank through the Comparison<int> contract.
        bool canPartition) // Receive the can partition through the bool contract.
    { // Limit intermediate state for RankBestCandidates to the current operation.
        if (!canPartition || ranking.Length < 32 || pBestCount > ranking.Length / 2) // Take this branch when any of the stated alternatives holds.
        { // Apply the case selected by the size of the inputs or current state.
            ranking.Sort(compareRank); // Order the supplied entries before the next selection or lookup.
            return; // Exit this path before performing the remaining work of the operation.
        } // Finish processing the size-dependent case.

        int left = 0; // Keep the left local to the operation that uses it below.
        int right = ranking.Length - 1; // Keep the right local to the operation that uses it below.
        int lastBest = pBestCount - 1; // Keep the last best local to the operation that uses it below.
        int remainingPartitions = 2 * (BitOperations.Log2((uint)ranking.Length) + 1); // Keep the remaining partitions local to the operation that uses it below.

        // Until the cutoff is isolated, leave each partition wholly on its side
        // of the final prefix. Only the prefix needs the original sorted order.
        while (left < right) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            if (remainingPartitions-- == 0) // Apply the case that requires these values to match.
            { // Keep the work that depends on this condition within the guarded path.
                ranking.Sort(compareRank); // Order the supplied entries before the next selection or lookup.
                return; // Exit this path before performing the remaining work of the operation.
            } // Rejoin the enclosing operation after handling this condition.

            int pivot = ranking[left + (right - left) / 2]; // Keep the pivot local to the operation that uses it below.
            int low = left; // Keep the low local to the operation that uses it below.
            int high = right; // Keep the high local to the operation that uses it below.
            while (true) // Use the exit checks inside the loop to determine when the work is finished.
            { // Perform one pass while the loop condition still permits progress.
                while (compareRank(ranking[low], pivot) < 0) // Recheck the continuation condition before performing another pass.
                    low++; // Advance the low after processing the current value.
                while (compareRank(ranking[high], pivot) > 0) // Recheck the continuation condition before performing another pass.
                    high--; // Reduce the high after the current step.
                if (low >= high) // Enter this case when the value reaches the upper side of the comparison boundary.
                    break; // End the current traversal once this branch establishes its outcome.

                (ranking[low], ranking[high]) = (ranking[high], ranking[low]); // Store the updated value for later work in this operation.
                low++; // Advance the low after processing the current value.
                high--; // Reduce the high after the current step.
            } // Return to the condition before attempting another pass.

            if (lastBest <= high) // Enter this case when the value reaches the lower side of the comparison boundary.
                right = high; // Set the right for later work on this path.
            else // Select the alternative path when the preceding guard does not hold.
                left = high + 1; // Set the left for later work on this path.
        } // Return to the condition before attempting another pass.

        ranking[..pBestCount].Sort(compareRank); // Order the supplied entries before the next selection or lookup.
    } // Return control to the caller after RankBestCandidates completes.

    private static void BuildTrialPopulation( // Perform build trial population using the supplied inputs.
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        DeParameterBuffers parameterBuffers, // Receive the parameter buffers through the DeParameterBuffers contract.
        DeExternalArchive? archive, // Use the donor or solution archive supplied by the caller.
        int[] ranking, // Receive the ranking through the int[] contract.
        int pBestCount, // Use the caller's p best count to scope this operation.
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        ShadeParameters parameters, // Use the method-specific settings supplied by the caller.
        DeTargetRandomStreams randomStreams, // Use the indexed random streams for this run supplied by the caller.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Limit intermediate state for BuildTrialPopulation to the current operation.

        DeRangeExecutor.ForTargets( // Dispatch the work over target indices using the selected execution policy.
            buffers.PopulationSize, // Pass the configured population size to ForTargets.
            buffers.Dimension, // Pass the number of decision coordinates to ForTargets.
            parameters.VariationExecution, // Use the caller's variation scheduling policy for movement or selection.
            (start, end) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                ReadOnlySpan<double> lower = // Read the lower endpoints through a non-owning view of the configured bounds.
                    searchSpace.LowerBounds; // Read the current lower bounds into the local lower.

                ReadOnlySpan<double> upper = // Read the upper endpoints through a non-owning view of the configured bounds.
                    searchSpace.UpperBounds; // Read the current upper bounds into the local upper.

                for (int target = start; // Process one target candidate per pass of this generation loop.
                     target < end; // Keep this pass within the range ending at end.
                     target++) // Advance the target candidate index after accounting for the current item.
                { // Process the current item selected by the target index.
                    IRandomSource random = // Resolve the random source used by the operations that follow.
                        randomStreams.Get(target); // Compute the caller's random stream using the operation and inputs below.

                    int pBest = // Keep the p best local to the operation that uses it below.
                        ranking[ // Provide the initial value for the p best.
                            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                                pBestCount)]; // Set the exclusive upper endpoint of the integer draw.

                    int r1; // Reserve the local r1 for the value established below.

                    do // Run the search or sampling step once before checking whether it must repeat.
                    { // Attempt the work before checking whether another pass is needed.
                        r1 = // Replace the r1 with the value returned by NextInt32.
                            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                                buffers.PopulationSize); // Pass the configured population size to NextInt32.
                    } // Evaluate the continuation rule after completing this attempt.
                    while (r1 == target); // Use the condition to decide whether to repeat after the completed pass.

                    bool r2FromArchive; // Reserve the local r2 from archive for the value established below.
                    int r2Index; // Reserve the local r2 index for the value established below.

                    SelectR2( // Perform the select r2 operation before continuing with this path.
                        random, // Continue sampling from the stream supplied by the caller.
                        buffers.PopulationSize, // Use the configured population size when determining the next selection.
                        archive?.Count ?? 0, // Report the current archive size and use zero when the optional archive is absent.
                        target, // Use the target candidate index when determining the next selection.
                        r1, // Supply r1 as input 5 to SelectR2.
                        out r2FromArchive, // Receive r2FromArchive as an output of SelectR2.
                        out r2Index); // Receive r2Index as an output of SelectR2.

                    DeControlParameters control = // Keep the control local to the operation that uses it below.
                        parameterBuffers.GetTrial( // Compute control from the inputs supplied in the following call.
                            target); // Pass the target candidate index to GetTrial.

                    ReadOnlySpan<double> current = // Compute the incumbent solution once for the operations that follow.
                        buffers.GetVectorReadOnly( // Compute the incumbent solution using the operation and inputs below.
                            target); // Pass the target candidate index to GetVectorReadOnly.

                    ReadOnlySpan<double> pBestVector = // Keep the p best vector local to the operation that uses it below.
                        buffers.GetVectorReadOnly( // Compute p best vector from the inputs supplied in the following call.
                            pBest); // Supply pBest as input 1 to GetVectorReadOnly.

                    ReadOnlySpan<double> r1Vector = // Keep the r1 vector local to the operation that uses it below.
                        buffers.GetVectorReadOnly( // Compute r1 vector from the inputs supplied in the following call.
                            r1); // Supply r1 as input 1 to GetVectorReadOnly.

                    ReadOnlySpan<double> r2Vector = // Keep the r2 vector local to the operation that uses it below.
                        r2FromArchive // Resolve r2 vector using the condition that selects the appropriate value.
                            ? archive!.GetVectorReadOnly( // Use this value when the preceding condition holds.
                                r2Index) // Use the current r2 index for GetVectorReadOnly.
                            : buffers.GetVectorReadOnly( // Use this alternative when the preceding condition fails.
                                r2Index); // Use the current r2 index for GetVectorReadOnly.

                    Span<double> trial = // Compute the proposed trial representation once for the operations that follow.
                        buffers.GetTrialVector( // Compute the proposed trial representation using the operation and inputs below.
                            target); // Pass the target candidate index to GetTrialVector.

                    int forcedDimension = // Keep the forced dimension local to the operation that uses it below.
                        random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                            buffers.Dimension); // Pass the number of decision coordinates to NextInt32.

                    for (int d = 0; // Index this pass using the number of decision coordinates as its boundary.
                         d < buffers.Dimension; // Keep this pass within the range ending at buffers.Dimension.
                         d++) // Advance the traversal index only after processing the current entry.
                    { // Process the current item selected by the d index.
                        bool fromMutant = // Keep the from mutant local to the operation that uses it below.
                            d == forcedDimension || // Provide the initial value for the from mutant.
                            random.NextDouble() < // Draw the stochastic input from the current random source.
                                control.CrossoverProbability; // Use this value on the right side of the range comparison.

                        if (!fromMutant) // Handle the case rejected by the predicate.
                        { // Keep the work that depends on this condition within the guarded path.
                            trial[d] = // Load the indexed entry from the proposed trial representation from the selected buffer position.
                                current[d]; // Read the selected indexed value into the selected buffer entry.

                            continue; // Leave this entry out of the remaining work for the current pass.
                        } // Rejoin the enclosing operation after handling this condition.

                        double mutant = // Keep the mutant local to the operation that uses it below.
                            current[d] + // Include the indexed entry from the incumbent solution as an additive contribution.
                            control.DifferentialWeight * // Use this value as a factor in the product.
                                (pBestVector[d] - // Use this value as a factor in the product.
                                 current[d]) + // Use the indexed entry from the incumbent solution as the reference being subtracted.
                            control.DifferentialWeight * // Use this value as a factor in the product.
                                (r1Vector[d] - // Use this value as a factor in the product.
                                 r2Vector[d]); // Subtract this value from the first term.

                        trial[d] = // Write the indexed entry from the proposed trial representation into its indexed slot.
                            HandleBoundary( // Use the result of HandleBoundary to refresh the selected buffer entry.
                                mutant, // Supply mutant as input 1 to HandleBoundary.
                                current[d], // Pass the selected entry from current to HandleBoundary.
                                lower[d], // Pass the selected entry from lower to HandleBoundary.
                                upper[d], // Pass the selected entry from upper to HandleBoundary.
                                parameters.BoundaryHandling); // Use the configured boundary handling for this operation.
                    } // Finish the current indexed update before advancing d.
                } // Finish the current indexed update before advancing target.
            }, // Finish supplying this expression's values before proceeding to its consumer.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // Return control to the caller after BuildTrialPopulation completes.

    private static void SelectR2( // Perform select r2 using the supplied inputs.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        int populationSize, // Use the number of active candidates rather than the allocated population capacity.
        int archiveCount, // Use the caller's archive count to scope this operation.
        int target, // Use the target candidate index supplied by the caller.
        int r1, // Perform select r2 using the supplied inputs.
        out bool fromArchive, // Return the from archive through this output parameter.
        out int index) // Return the index through this output parameter.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        int unionCount = // Track the union count separately from the candidate data.
            populationSize + // Include the active population size as an additive contribution.
            archiveCount; // Include the archive count in the accumulated sum.

        while (true) // Use the exit checks inside the loop to determine when the work is finished.
        { // Perform one pass while the loop condition still permits progress.
            int selected = // Keep the selected local to the operation that uses it below.
                random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                    unionCount); // Set the exclusive upper endpoint of the integer draw.

            if (selected < populationSize) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Keep the work that depends on this condition within the guarded path.
                if (selected == target || // Take this branch when any of the stated alternatives holds.
                    selected == r1) // Allow this final alternative to satisfy the branch condition.
                { // Exclude the current entry from the rest of this iteration.
                    continue; // Exclude the already selected target from this pass.
                } // Process only entries that survive this filter.

                fromArchive = false; // Set the from archive for later work on this path.
                index = selected; // Set the index for later work on this path.
                return; // Exit this path before performing the remaining work of the operation.
            } // Rejoin the enclosing operation after handling this condition.

            fromArchive = true; // Set the from archive for later work on this path.
            index = // Set the index for later work on this path.
                selected - // Use the selected as the starting value of the difference.
                populationSize; // Use the active population size as the reference being subtracted.
            return; // Leave the operation without executing the remaining statements.
        } // Return to the condition before attempting another pass.
    } // Return the selected item or outcome before the caller applies the next update.

    private static double HandleBoundary( // Expose the result of handle boundary through the double contract.
        double value, // Receive the value through the double contract.
        double targetValue, // Receive the target value through the double contract.
        double lower, // Use the lower bound supplied by the caller.
        double upper, // Use the upper bound supplied by the caller.
        JadeBoundaryHandling handling) // Receive the handling through the JadeBoundaryHandling contract.
    { // Prepare the local state needed to produce the result of HandleBoundary.
        if (value >= lower && // Require all the stated predicates before taking this branch.
            value <= upper) // Require this additional predicate before entering the guarded branch.
        { // Resolve this case immediately instead of running the rest of the operation.
            return value; // Pass the resulting value back to the caller.
        } // Continue into the remaining work only when this early-return condition does not hold.

        return handling switch // Select the case or result associated with the current selector value.
        { // Choose an outcome according to the incoming mode or category.
            JadeBoundaryHandling.MidpointToTarget => // Resolve the result for this explicit selection case.
                value < lower // Use the comparison to select the applicable bound or range case.
                    ? 0.5 * (lower + targetValue) // Use this value when the preceding condition holds.
                    : 0.5 * (upper + targetValue), // Use this alternative when the preceding condition fails.

            JadeBoundaryHandling.Clamp => // Resolve the result for this explicit selection case.
                Math.Clamp( // Project the value into the lower and upper limits supplied below.
                    value, // Project this proposed value into the permitted interval.
                    lower, // Pass the lower bound to Clamp.
                    upper), // Pass the upper bound to Clamp.

            JadeBoundaryHandling.Reflect => // Resolve the result for this explicit selection case.
                Reflect( // Supply the final input to Reflect before using its outcome.
                    value, // Supply value as input 1 to Reflect.
                    lower, // Pass the lower bound to Reflect.
                    upper), // Pass the upper bound to Reflect.

            _ => // Use this fallback for modes that have no more specific branch.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(handling)) // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        }; // Return the result of this expression to the caller.
    } // End HandleBoundary after resolving its result or failure path.

    private static double Reflect( // Expose the result of reflect through the double contract.
        double value, // Receive the value through the double contract.
        double lower, // Use the lower bound supplied by the caller.
        double upper) // Use the upper bound supplied by the caller.
    { // Prepare the local state needed to produce the result of Reflect.
        double width = // Keep the width local to the operation that uses it below.
            upper - lower; // Provide the initial value for the width.

        double period = // Keep the period local to the operation that uses it below.
            2.0 * width; // Provide the initial value for the period.

        double shifted = // Keep the shifted local to the operation that uses it below.
            value - lower; // Provide the initial value for the shifted.

        double modulo = // Keep the modulo local to the operation that uses it below.
            shifted % period; // Provide the initial value for the modulo.

        if (modulo < 0.0) // Enter this case when the value reaches the lower side of the comparison boundary.
        { // Keep the work that depends on this condition within the guarded path.
            modulo += period; // Accumulate this contribution in the modulo.
        } // Rejoin the enclosing operation after handling this condition.

        return modulo <= width // Choose the caller-visible result according to the condition below.
            ? lower + modulo // Use this value when the preceding condition holds.
            : upper - (modulo - width); // Use this alternative when the preceding condition fails.
    } // End Reflect after resolving its result or failure path.

    private static int CompareGeneration( // Expose the result of compare generation through the int contract.
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        DeSelectionFeedback[] feedback, // Receive the feedback through the DeSelectionFeedback[] contract.
        bool[] selected, // Receive the selected through the bool[] contract.
        bool[] successful, // Receive the successful through the bool[] contract.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        DeExecutionOptions execution, // Receive the execution through the DeExecutionOptions contract.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the local state needed to produce the result of CompareGeneration.
        Array.Clear( // Discard the previous contents before this storage is reused.
            selected, // Supply selected as input 1 to Clear.
            0, // Use this fixed numeric input at argument 2 of Clear.
            buffers.PopulationSize); // Pass the configured population size to Clear.

        Array.Clear( // Discard the previous contents before this storage is reused.
            successful, // Supply successful as input 1 to Clear.
            0, // Use this fixed numeric input at argument 2 of Clear.
            buffers.PopulationSize); // Pass the configured population size to Clear.

        int successCount = 0; // Track the success count separately from the candidate data.

        DeRangeExecutor.ForTargets( // Dispatch the work over target indices using the selected execution policy.
            buffers.PopulationSize, // Pass the configured population size to ForTargets.
            buffers.Dimension, // Pass the number of decision coordinates to ForTargets.
            execution, // Supply execution as input 3 to ForTargets.
            (start, end) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                int localSuccesses = 0; // Keep the local successes local to the operation that uses it below.

                for (int target = start; // Process one target candidate per pass of this generation loop.
                     target < end; // Keep this pass within the range ending at end.
                     target++) // Advance the target candidate index after accounting for the current item.
                { // Process the current item selected by the target index.
                    double parentFitness = // Keep the parent fitness local to the operation that uses it below.
                        buffers.GetFitness( // Compute parent fitness from the inputs supplied in the following call.
                            target); // Supply the target candidate index to the evaluation operation.

                    double trialFitness = // Compute the proposed fitness once for the operations that follow.
                        buffers.GetTrialFitness( // Compute the proposed fitness using the operation and inputs below.
                            target); // Supply the target candidate index to the evaluation operation.

                    bool strictlyBetter = // Keep the strictly better local to the operation that uses it below.
                        sense.IsBetter( // Compute strictly better from the inputs supplied in the following call.
                            trialFitness, // Pass the proposed fitness to IsBetter.
                            parentFitness); // Supply parentFitness as input 2 to IsBetter.

                    bool equal = // Keep the equal local to the operation that uses it below.
                        trialFitness == // Provide the initial value for the equal.
                        parentFitness; // Compare the preceding value against this reference.

                    selected[target] = // Store this step's value in the selected entry of selected.
                        strictlyBetter || // Compute the next selected buffer entry from the following expression.
                        equal; // Allow this alternative condition to satisfy the check.

                    successful[target] = // Store this step's value in the selected entry of successful.
                        strictlyBetter; // Store the updated value for later work in this operation.

                    double improvement = // Keep the improvement local to the operation that uses it below.
                        strictlyBetter // Resolve improvement using the condition that selects the appropriate value.
                            ? Math.Abs( // Use this value when the preceding condition holds.
                                parentFitness - // Use the parent fitness as the starting value of the difference.
                                trialFitness) // Use the proposed fitness as the reference being subtracted.
                            : 0.0; // Use this alternative when the preceding condition fails.

                    feedback[target] = // Store this step's value in the selected entry of feedback.
                        new DeSelectionFeedback( // Capture the observed parent–trial comparison for the generation's adaptation policy.
                            target, // Use the target candidate index when determining the next selection.
                            strictlyBetter, // Supply strictlyBetter as input 2 to DeSelectionFeedback.
                            parentFitness, // Supply parentFitness as input 3 to DeSelectionFeedback.
                            trialFitness, // Use the proposed fitness when determining the next selection.
                            improvement); // Supply improvement as input 5 to DeSelectionFeedback.

                    if (strictlyBetter) // Use the strictly better flag to select this path.
                    { // Keep the work that depends on this condition within the guarded path.
                        localSuccesses++; // Advance the local successes after processing the current value.
                    } // Rejoin the enclosing operation after handling this condition.
                } // Finish the current indexed update before advancing target.

                if (localSuccesses != 0) // Handle the case where the compared values differ.
                { // Keep the work that depends on this condition within the guarded path.
                    Interlocked.Add( // Retain the supplied entry in the destination collection.
                        ref successCount, // Allow Add to update successCount in the caller's storage.
                        localSuccesses); // Supply localSuccesses as input 2 to Add.
                } // Rejoin the enclosing operation after handling this condition.
            }, // Finish supplying this expression's values before proceeding to its consumer.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        return successCount; // Pass the resulting success count back to the caller.
    } // End CompareGeneration after resolving its result or failure path.

    private static void ArchiveSuccessfulParents( // Perform archive successful parents using the supplied inputs.
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        DeExternalArchive archive, // Use the donor or solution archive supplied by the caller.
        bool[] successful, // Receive the successful through the bool[] contract.
        DeTargetRandomStreams randomStreams) // Use the indexed random streams for this run supplied by the caller.
    { // Limit intermediate state for ArchiveSuccessfulParents to the current operation.
        for (int target = 0; // Index this pass using the configured population size as its boundary.
             target < buffers.PopulationSize; // Keep this pass within the range ending at buffers.PopulationSize.
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            if (!successful[target]) // Handle the case rejected by the predicate.
            { // Exclude the current entry from the rest of this iteration.
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Process only entries that survive this filter.

            archive.Add( // Retain the supplied entry in the destination collection.
                buffers.GetVectorReadOnly(target), // Use the value computed by GetVectorReadOnly as an input to Add.
                randomStreams.Get(target)); // Use the value computed by Get as an input to Add.
        } // Finish the current indexed update before advancing target.
    } // Return control to the caller after ArchiveSuccessfulParents completes.

    private static void CommitSelectedTrials( // Perform commit selected trials using the supplied inputs.
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        bool[] selected, // Receive the selected through the bool[] contract.
        DeExecutionOptions execution, // Receive the execution through the DeExecutionOptions contract.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Limit intermediate state for CommitSelectedTrials to the current operation.
        DeRangeExecutor.ForTargets( // Dispatch the work over target indices using the selected execution policy.
            buffers.PopulationSize, // Pass the configured population size to ForTargets.
            buffers.Dimension, // Pass the number of decision coordinates to ForTargets.
            execution, // Supply execution as input 3 to ForTargets.
            (start, end) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                for (int target = start; // Process one target candidate per pass of this generation loop.
                     target < end; // Keep this pass within the range ending at end.
                     target++) // Advance the target candidate index after accounting for the current item.
                { // Process the current item selected by the target index.
                    if (!selected[target]) // Handle the case rejected by the predicate.
                    { // Exclude the current entry from the rest of this iteration.
                        continue; // Leave this entry out of the remaining work for the current pass.
                    } // Process only entries that survive this filter.

                    buffers // Use the current generation's buffer storage for this operation.
                        .GetTrialVectorReadOnly(target) // Read or invoke the get trial vector read only member on the value produced above.
                        .CopyTo( // Read or invoke the copy to member on the value produced above.
                            buffers.GetVector(target)); // Write the copied values into this destination while preserving source order.

                    buffers.SetFitness( // Write the objective into the fitness slot paired with this candidate.
                        target, // Supply the target candidate index to the evaluation operation.
                        buffers.GetTrialFitness(target)); // Use the value computed by GetTrialFitness as an input to SetFitness.
                } // Finish the current indexed update before advancing target.
            }, // Finish supplying this expression's values before proceeding to its consumer.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // Return control to the caller after CommitSelectedTrials completes.
} // End the scope of the members that make up ShadeOptimizer.
