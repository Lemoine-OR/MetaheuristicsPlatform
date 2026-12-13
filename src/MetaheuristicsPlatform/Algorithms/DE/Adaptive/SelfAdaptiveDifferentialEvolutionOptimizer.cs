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
/// Canonical self-adaptive Differential Evolution (jDE) of Brest et al. (2006).
/// </summary>
/// <remarks>
/// Implements DE/rand/1/bin with individual F_i and CR_i values.
/// Proposed control parameters are inherited only when their trial vector strictly
/// improves the corresponding parent.
///
/// Reference:
/// J. Brest, S. Greiner, B. Boskovic, M. Mernik, V. Zumer,
/// "Self-Adapting Control Parameters in Differential Evolution:
/// A Comparative Study on Numerical Benchmark Problems",
/// IEEE Transactions on Evolutionary Computation 10(6), 646-657, 2006.
/// DOI: 10.1109/TEVC.2006.872133.
/// </remarks>
public sealed class SelfAdaptiveDifferentialEvolutionOptimizer : // Keep the state and operations for SelfAdaptiveDifferentialEvolutionOptimizer together.
    IMetaheuristic<double[], JdeParameters> // Provide the IMetaheuristic<double[], JdeParameters> contract through this implementation.
{ // Keep the implementation and owned state for SelfAdaptiveDifferentialEvolutionOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = "jde-brest-2006", // Set the id for later work on this path.
            Name = "Self-Adaptive Differential Evolution", // Set the constructed object's name before using it.
            Acronym = "jDE", // Set the constructed object's acronym before using it.
            SolutionModel = // Set the constructed object's solution model before using it.
                MetaheuristicSolutionModel.Population, // Use this value for the solution model update.
            Families = // Group the implementation under the scientific families listed below.
                MetaheuristicFamily.Evolutionary, // Use this value for the families update.
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.EvolutionaryOperators | // Compute the next mechanisms from the following expression.
                MetaheuristicMechanism.Adaptive, // Include this flag alongside the other capabilities described by the mask.
            SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
                SearchSpaceKind.Continuous, // Use this value for the search spaces update.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    DeAdaptiveReferences.BrestEtAl2006 // Set entry 0 in the ordered data supplied by this initializer.
                } // Keep the array entries together as one ordered input.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public JdeParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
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
        JdeParameters parameters, // Algorithm-specific configuration for this run.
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
                "The high-performance continuous jDE implementation requires " + // Include this value in the accumulated sum.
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

        JdeParameterAdaptationPolicy adaptation = // Keep the adaptation local to the operation that uses it below.
            parameters.CreateAdaptationPolicy(); // Use the result of CreateAdaptationPolicy as the adaptation for subsequent work.

        adaptation.Initialize( // Prepare state through Initialize before consuming it.
            parameterBuffers, // Supply parameterBuffers as input 1 to Initialize.
            populationSize); // Use the active population size when building the requested state or component.

        var randomStreams = // Keep the random streams local to the operation that uses it below.
            new DeTargetRandomStreams( // Construct the value used for the indexed random streams for this run before invoking its consumers.
                populationSize, // Pass the active population size to DeTargetRandomStreams.
                runtimeOptions.Seed, // Read the seed value for DeTargetRandomStreams.
                runtimeOptions.RandomSourceFactory); // Read the random source factory value for DeTargetRandomStreams.

        var selectionFeedback = // Keep the selection feedback local to the operation that uses it below.
            GC.AllocateUninitializedArray<DeSelectionFeedback>( // Compute selection feedback from the inputs supplied in the following call.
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
            CreateIterationState( // Compute the current algorithm state using the operation and inputs below.
                populationSize, // Capture the active population size in the state snapshot.
                dimension, // Capture the number of decision coordinates in the state snapshot.
                acceptedTrials: 0, // Set the accepted trials input explicitly for CreateIterationState.
                parameterBuffers); // Carry the computed parameter buffers into CreateIterationState.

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

            int accepted = // Keep the accepted local to the operation that uses it below.
                SelectGeneration( // Compute accepted from the inputs supplied in the following call.
                    population, // Provide the population from which this generation reads or selects candidates.
                    parameterBuffers, // Carry the computed parameter buffers into SelectGeneration.
                    selectionFeedback, // Carry the computed selection feedback into SelectGeneration.
                    problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                    parameters.VariationExecution, // Use the caller's variation scheduling policy for movement or selection.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            adaptation.CompleteGeneration( // Feed the generation's success observations into future parameter sampling.
                in adaptationContext, // Pass the current generation and budget snapshot without making another value copy.
                parameterBuffers, // Supply parameterBuffers as input 2 to CompleteGeneration.
                selectionFeedback); // Supply selectionFeedback as input 3 to CompleteGeneration.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                CreateIterationState( // Use the result of CreateIterationState to refresh the state.
                    populationSize, // Capture the active population size in the state snapshot.
                    dimension, // Capture the number of decision coordinates in the state snapshot.
                    accepted, // Carry the computed accepted into CreateIterationState.
                    parameterBuffers); // Carry the computed parameter buffers into CreateIterationState.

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

    private static JdeIterationState CreateIterationState( // Construct the iteration state consumed by the caller.
        int populationSize, // Use the number of active candidates rather than the allocated population capacity.
        int dimension, // Size the constructed representation for this many coordinates.
        int acceptedTrials, // Receive the accepted trials through the int contract.
        DeParameterBuffers parameters) // Use the method-specific settings supplied by the caller.
    { // Prepare the inputs and configuration assembled by CreateIterationState.
        double sumF = 0.0; // Keep the sum f local to the operation that uses it below.
        double sumCr = 0.0; // Keep the sum cr local to the operation that uses it below.

        for (int target = 0; // Index this pass using the active population size as its boundary.
             target < populationSize; // Keep this pass within the range ending at populationSize.
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            DeControlParameters values = // Compute the coordinate values once for the operations that follow.
                parameters.GetParent( // Compute the coordinate values using the operation and inputs below.
                    target); // Pass the target candidate index to GetParent.

            sumF += // Accumulate this contribution in the sum f.
                values.DifferentialWeight; // Use this value for the sum f update.

            sumCr += // Accumulate this contribution in the sum cr.
                values.CrossoverProbability; // Use this value for the sum cr update.
        } // Finish the current indexed update before advancing target.

        return new JdeIterationState( // Package this path's result using JdeIterationState.
            populationSize, // Capture the active population size in the state snapshot.
            dimension, // Capture the number of decision coordinates in the state snapshot.
            acceptedTrials, // Carry the computed accepted trials into JdeIterationState.
            sumF / populationSize, // Use the normalized result as input 4 to JdeIterationState.
            sumCr / populationSize); // Use the normalized result as input 5 to JdeIterationState.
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
                        problem.Evaluate( // Compute the fitness data using the operation and inputs below.
                            vector); // Supply vector as input 1 to Evaluate.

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

    private static void BuildTrialPopulation( // Perform build trial population using the supplied inputs.
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        DeParameterBuffers parameterBuffers, // Receive the parameter buffers through the DeParameterBuffers contract.
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        JdeParameters parameters, // Use the method-specific settings supplied by the caller.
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
                        randomStreams.Get( // Compute the caller's random stream using the operation and inputs below.
                            target); // Pass the target candidate index to Get.

                    DeDistinctIndexSampler.Sample3( // Perform the sample3 operation before continuing with this path.
                        random, // Continue sampling from the stream supplied by the caller.
                        buffers.PopulationSize, // Use the configured population size when determining the next selection.
                        target, // Use the target candidate index when determining the next selection.
                        out int r1, // Receive the r1 produced by Sample3 in this scope.
                        out int r2, // Receive the r2 produced by Sample3 in this scope.
                        out int r3); // Receive the r3 produced by Sample3 in this scope.

                    DeControlParameters control = // Keep the control local to the operation that uses it below.
                        parameterBuffers.GetTrial( // Compute control from the inputs supplied in the following call.
                            target); // Pass the target candidate index to GetTrial.

                    Span<double> trial = // Compute the proposed trial representation once for the operations that follow.
                        buffers.GetTrialVector( // Compute the proposed trial representation using the operation and inputs below.
                            target); // Pass the target candidate index to GetTrialVector.

                    ReadOnlySpan<double> current = // Compute the incumbent solution once for the operations that follow.
                        buffers.GetVectorReadOnly( // Compute the incumbent solution using the operation and inputs below.
                            target); // Pass the target candidate index to GetVectorReadOnly.

                    int jRandom = // Keep the j random local to the operation that uses it below.
                        random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                            buffers.Dimension); // Pass the number of decision coordinates to NextInt32.

                    for (int d = 0; // Index this pass using the number of decision coordinates as its boundary.
                         d < buffers.Dimension; // Keep this pass within the range ending at buffers.Dimension.
                         d++) // Advance the traversal index only after processing the current entry.
                    { // Process the current item selected by the d index.
                        bool fromMutant = // Keep the from mutant local to the operation that uses it below.
                            d == jRandom || // Provide the initial value for the from mutant.
                            random.NextDouble() < // Draw the stochastic input from the current random source.
                                control.CrossoverProbability; // Use this value on the right side of the range comparison.

                        double value = // Keep the value local to the operation that uses it below.
                            fromMutant // Resolve value using the condition that selects the appropriate value.
                                ? buffers // Use this value when the preceding condition holds.
                                        .GetVectorReadOnly(r1)[d] + // Read or invoke the get vector read only member on the value produced above.
                                    control.DifferentialWeight * // Use this value as a factor in the product.
                                    (buffers // Use this value as a factor in the product.
                                            .GetVectorReadOnly(r2)[d] - // Read or invoke the get vector read only member on the value produced above.
                                     buffers // Subtract this value from the first term.
                                            .GetVectorReadOnly(r3)[d]) // Read or invoke the get vector read only member on the value produced above.
                                : current[d]; // Use this alternative when the preceding condition fails.

                        trial[d] = // Write the indexed entry from the proposed trial representation into its indexed slot.
                            HandleBoundary( // Use the result of HandleBoundary to refresh the selected buffer entry.
                                value, // Supply value as input 1 to HandleBoundary.
                                lower[d], // Pass the selected entry from lower to HandleBoundary.
                                upper[d], // Pass the selected entry from upper to HandleBoundary.
                                parameters.BoundaryHandling); // Use the configured boundary handling for this operation.
                    } // Finish the current indexed update before advancing d.
                } // Finish the current indexed update before advancing target.
            }, // Finish supplying this expression's values before proceeding to its consumer.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // Return control to the caller after BuildTrialPopulation completes.

    private static double HandleBoundary( // Expose the result of handle boundary through the double contract.
        double value, // Receive the value through the double contract.
        double lower, // Use the lower bound supplied by the caller.
        double upper, // Use the upper bound supplied by the caller.
        DeBoundaryHandling handling) // Receive the handling through the DeBoundaryHandling contract.
    { // Prepare the local state needed to produce the result of HandleBoundary.
        if (value >= lower && // Require all the stated predicates before taking this branch.
            value <= upper) // Require this additional predicate before entering the guarded branch.
        { // Resolve this case immediately instead of running the rest of the operation.
            return value; // Pass the resulting value back to the caller.
        } // Continue into the remaining work only when this early-return condition does not hold.

        return handling switch // Select the case or result associated with the current selector value.
        { // Choose an outcome according to the incoming mode or category.
            DeBoundaryHandling.Clamp => // Resolve the result for this explicit selection case.
                Math.Clamp( // Project the value into the lower and upper limits supplied below.
                    value, // Project this proposed value into the permitted interval.
                    lower, // Pass the lower bound to Clamp.
                    upper), // Pass the upper bound to Clamp.

            DeBoundaryHandling.Reflect => // Resolve the result for this explicit selection case.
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

    private static int SelectGeneration( // Expose the result of select generation through the int contract.
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        DeParameterBuffers parameterBuffers, // Receive the parameter buffers through the DeParameterBuffers contract.
        DeSelectionFeedback[] feedback, // Receive the feedback through the DeSelectionFeedback[] contract.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        DeExecutionOptions execution, // Receive the execution through the DeExecutionOptions contract.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        int accepted = 0; // Keep the accepted local to the operation that uses it below.

        DeRangeExecutor.ForTargets( // Dispatch the work over target indices using the selected execution policy.
            buffers.PopulationSize, // Pass the configured population size to ForTargets.
            buffers.Dimension, // Pass the number of decision coordinates to ForTargets.
            execution, // Supply execution as input 3 to ForTargets.
            (start, end) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                int localAccepted = 0; // Keep the local accepted local to the operation that uses it below.

                for (int target = start; // Process one target candidate per pass of this generation loop.
                     target < end; // Keep this pass within the range ending at end.
                     target++) // Advance the target candidate index after accounting for the current item.
                { // Process the current item selected by the target index.
                    double trialFitness = // Compute the proposed fitness once for the operations that follow.
                        buffers.GetTrialFitness( // Compute the proposed fitness using the operation and inputs below.
                            target); // Supply the target candidate index to the evaluation operation.

                    double parentFitness = // Keep the parent fitness local to the operation that uses it below.
                        buffers.GetFitness( // Compute parent fitness from the inputs supplied in the following call.
                            target); // Supply the target candidate index to the evaluation operation.

                    bool accept = // Keep the accept local to the operation that uses it below.
                        sense.IsBetter( // Compute accept from the inputs supplied in the following call.
                            trialFitness, // Pass the proposed fitness to IsBetter.
                            parentFitness); // Supply parentFitness as input 2 to IsBetter.

                    double improvement = // Keep the improvement local to the operation that uses it below.
                        accept // Resolve improvement using the condition that selects the appropriate value.
                            ? Math.Abs( // Use this value when the preceding condition holds.
                                parentFitness - // Use the parent fitness as the starting value of the difference.
                                trialFitness) // Use the proposed fitness as the reference being subtracted.
                            : 0.0; // Use this alternative when the preceding condition fails.

                    feedback[target] = // Store this step's value in the selected entry of feedback.
                        new DeSelectionFeedback( // Capture the observed parent–trial comparison for the generation's adaptation policy.
                            target, // Use the target candidate index when determining the next selection.
                            accept, // Supply accept as input 2 to DeSelectionFeedback.
                            parentFitness, // Supply parentFitness as input 3 to DeSelectionFeedback.
                            trialFitness, // Use the proposed fitness when determining the next selection.
                            improvement); // Supply improvement as input 5 to DeSelectionFeedback.

                    if (!accept) // Handle the case rejected by the predicate.
                    { // Exclude the current entry from the rest of this iteration.
                        continue; // Leave this entry out of the remaining work for the current pass.
                    } // Process only entries that survive this filter.

                    buffers // Use the current generation's buffer storage for this operation.
                        .GetTrialVectorReadOnly(target) // Read or invoke the get trial vector read only member on the value produced above.
                        .CopyTo( // Read or invoke the copy to member on the value produced above.
                            buffers.GetVector(target)); // Write the copied values into this destination while preserving source order.

                    buffers.SetFitness( // Write the objective into the fitness slot paired with this candidate.
                        target, // Supply the target candidate index to the evaluation operation.
                        trialFitness); // Supply the proposed fitness to the evaluation operation.

                    localAccepted++; // Advance the local accepted after processing the current value.
                } // Finish the current indexed update before advancing target.

                if (localAccepted != 0) // Handle the case where the compared values differ.
                { // Keep the work that depends on this condition within the guarded path.
                    Interlocked.Add( // Retain the supplied entry in the destination collection.
                        ref accepted, // Allow Add to update accepted in the caller's storage.
                        localAccepted); // Supply localAccepted as input 2 to Add.
                } // Rejoin the enclosing operation after handling this condition.
            }, // Finish supplying this expression's values before proceeding to its consumer.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        return accepted; // Pass the resulting accepted back to the caller.
    } // Return the selected item or outcome before the caller applies the next update.
} // End the scope of the members that make up SelfAdaptiveDifferentialEvolutionOptimizer.
