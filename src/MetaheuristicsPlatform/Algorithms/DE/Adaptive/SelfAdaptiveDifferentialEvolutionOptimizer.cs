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
public sealed class SelfAdaptiveDifferentialEvolutionOptimizer :
    IMetaheuristic<double[], JdeParameters>
{ // Keep the implementation and owned state for SelfAdaptiveDifferentialEvolutionOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = "jde-brest-2006",
            Name = "Self-Adaptive Differential Evolution", // Set the constructed object's name before using it.
            Acronym = "jDE", // Set the constructed object's acronym before using it.
            SolutionModel = // Set the constructed object's solution model before using it.
                MetaheuristicSolutionModel.Population,
            Families = // Group the implementation under the scientific families listed below.
                MetaheuristicFamily.Evolutionary,
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.EvolutionaryOperators |
                MetaheuristicMechanism.Adaptive,
            SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
                SearchSpaceKind.Continuous,
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    DeAdaptiveReferences.BrestEtAl2006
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

        if (problem is not
            ISpanContinuousOptimizationProblem continuousProblem)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new NotSupportedException( // Reject an operation outside the contract supported by this implementation.
                "The high-performance continuous jDE implementation requires " +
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

        JdeParameterAdaptationPolicy adaptation =
            parameters.CreateAdaptationPolicy();

        adaptation.Initialize(
            parameterBuffers,
            populationSize); // Use the active population size when building the requested state or component.

        var randomStreams =
            new DeTargetRandomStreams( // Construct the value used for the indexed random streams for this run before invoking its consumers.
                populationSize, // Pass the active population size to DeTargetRandomStreams.
                runtimeOptions.Seed,
                runtimeOptions.RandomSourceFactory);

        var selectionFeedback =
            GC.AllocateUninitializedArray<DeSelectionFeedback>( // Compute selection feedback from the inputs supplied in the following call.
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
            CreateIterationState( // Compute the current algorithm state using the operation and inputs below.
                populationSize, // Capture the active population size in the state snapshot.
                dimension, // Capture the number of decision coordinates in the state snapshot.
                acceptedTrials: 0, // Set the accepted trials input explicitly for CreateIterationState.
                parameterBuffers); // Carry the computed parameter buffers into CreateIterationState.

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

            int accepted =
                SelectGeneration( // Compute accepted from the inputs supplied in the following call.
                    population, // Provide the population from which this generation reads or selects candidates.
                    parameterBuffers, // Carry the computed parameter buffers into SelectGeneration.
                    selectionFeedback, // Carry the computed selection feedback into SelectGeneration.
                    problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                    parameters.VariationExecution, // Use the caller's variation scheduling policy for movement or selection.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            adaptation.CompleteGeneration( // Feed the generation's success observations into future parameter sampling.
                in adaptationContext, // Pass the current generation and budget snapshot without making another value copy.
                parameterBuffers,
                selectionFeedback);

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                CreateIterationState(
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

    private static JdeIterationState CreateIterationState(
        int populationSize, // Use the number of active candidates rather than the allocated population capacity.
        int dimension, // Size the constructed representation for this many coordinates.
        int acceptedTrials,
        DeParameterBuffers parameters) // Use the method-specific settings supplied by the caller.
    { // Prepare the inputs and configuration assembled by CreateIterationState.
        double sumF = 0.0;
        double sumCr = 0.0;

        for (int target = 0; // Index this pass using the active population size as its boundary.
             target < populationSize; // Keep this pass within the range ending at populationSize.
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            DeControlParameters values = // Compute the coordinate values once for the operations that follow.
                parameters.GetParent( // Compute the coordinate values using the operation and inputs below.
                    target); // Pass the target candidate index to GetParent.

            sumF +=
                values.DifferentialWeight;

            sumCr +=
                values.CrossoverProbability;
        } // Finish the current indexed update before advancing target.

        return new JdeIterationState( // Package this path's result using JdeIterationState.
            populationSize, // Capture the active population size in the state snapshot.
            dimension, // Capture the number of decision coordinates in the state snapshot.
            acceptedTrials, // Carry the computed accepted trials into JdeIterationState.
            sumF / populationSize,
            sumCr / populationSize);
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
                        problem.Evaluate( // Compute the fitness data using the operation and inputs below.
                            vector);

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

    private static void BuildTrialPopulation(
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        DeParameterBuffers parameterBuffers,
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        JdeParameters parameters, // Use the method-specific settings supplied by the caller.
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
                        randomStreams.Get( // Compute the caller's random stream using the operation and inputs below.
                            target); // Pass the target candidate index to Get.

                    DeDistinctIndexSampler.Sample3(
                        random, // Continue sampling from the stream supplied by the caller.
                        buffers.PopulationSize, // Use the configured population size when determining the next selection.
                        target, // Use the target candidate index when determining the next selection.
                        out int r1,
                        out int r2,
                        out int r3);

                    DeControlParameters control =
                        parameterBuffers.GetTrial( // Compute control from the inputs supplied in the following call.
                            target); // Pass the target candidate index to GetTrial.

                    Span<double> trial = // Compute the proposed trial representation once for the operations that follow.
                        buffers.GetTrialVector( // Compute the proposed trial representation using the operation and inputs below.
                            target); // Pass the target candidate index to GetTrialVector.

                    ReadOnlySpan<double> current = // Compute the incumbent solution once for the operations that follow.
                        buffers.GetVectorReadOnly( // Compute the incumbent solution using the operation and inputs below.
                            target); // Pass the target candidate index to GetVectorReadOnly.

                    int jRandom =
                        random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                            buffers.Dimension); // Pass the number of decision coordinates to NextInt32.

                    for (int d = 0; // Index this pass using the number of decision coordinates as its boundary.
                         d < buffers.Dimension; // Keep this pass within the range ending at buffers.Dimension.
                         d++) // Advance the traversal index only after processing the current entry.
                    { // Process the current item selected by the d index.
                        bool fromMutant =
                            d == jRandom ||
                            random.NextDouble() <
                                control.CrossoverProbability;

                        double value =
                            fromMutant // Resolve value using the condition that selects the appropriate value.
                                ? buffers
                                        .GetVectorReadOnly(r1)[d] +
                                    control.DifferentialWeight *
                                    (buffers
                                            .GetVectorReadOnly(r2)[d] -
                                     buffers
                                            .GetVectorReadOnly(r3)[d])
                                : current[d];

                        trial[d] = // Write the indexed entry from the proposed trial representation into its indexed slot.
                            HandleBoundary(
                                value,
                                lower[d],
                                upper[d],
                                parameters.BoundaryHandling); // Use the configured boundary handling for this operation.
                    } // Finish the current indexed update before advancing d.
                } // Finish the current indexed update before advancing target.
            },
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // Return control to the caller after BuildTrialPopulation completes.

    private static double HandleBoundary(
        double value,
        double lower, // Use the lower bound supplied by the caller.
        double upper, // Use the upper bound supplied by the caller.
        DeBoundaryHandling handling)
    { // Prepare the local state needed to produce the result of HandleBoundary.
        if (value >= lower &&
            value <= upper)
        {
            return value; // Pass the resulting value back to the caller.
        }

        return handling switch
        { // Choose an outcome according to the incoming mode or category.
            DeBoundaryHandling.Clamp =>
                Math.Clamp( // Project the value into the lower and upper limits supplied below.
                    value, // Project this proposed value into the permitted interval.
                    lower, // Pass the lower bound to Clamp.
                    upper), // Pass the upper bound to Clamp.

            DeBoundaryHandling.Reflect =>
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

    private static int SelectGeneration(
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        DeParameterBuffers parameterBuffers,
        DeSelectionFeedback[] feedback,
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        DeExecutionOptions execution,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        int accepted = 0;

        DeRangeExecutor.ForTargets(
            buffers.PopulationSize, // Pass the configured population size to ForTargets.
            buffers.Dimension, // Pass the number of decision coordinates to ForTargets.
            execution,
            (start, end) =>
            { // Keep the callback's work scoped to the current invocation.
                int localAccepted = 0;

                for (int target = start; // Process one target candidate per pass of this generation loop.
                     target < end; // Keep this pass within the range ending at end.
                     target++) // Advance the target candidate index after accounting for the current item.
                { // Process the current item selected by the target index.
                    double trialFitness = // Compute the proposed fitness once for the operations that follow.
                        buffers.GetTrialFitness( // Compute the proposed fitness using the operation and inputs below.
                            target); // Supply the target candidate index to the evaluation operation.

                    double parentFitness =
                        buffers.GetFitness( // Compute parent fitness from the inputs supplied in the following call.
                            target); // Supply the target candidate index to the evaluation operation.

                    bool accept =
                        sense.IsBetter( // Compute accept from the inputs supplied in the following call.
                            trialFitness, // Pass the proposed fitness to IsBetter.
                            parentFitness);

                    double improvement =
                        accept // Resolve improvement using the condition that selects the appropriate value.
                            ? Math.Abs(
                                parentFitness -
                                trialFitness) // Use the proposed fitness as the reference being subtracted.
                            : 0.0;

                    feedback[target] = // Store this step's value in the selected entry of feedback.
                        new DeSelectionFeedback(
                            target, // Use the target candidate index when determining the next selection.
                            accept,
                            parentFitness,
                            trialFitness, // Use the proposed fitness when determining the next selection.
                            improvement);

                    if (!accept)
                    {
                        continue; // Leave this entry out of the remaining work for the current pass.
                    }

                    buffers
                        .GetTrialVectorReadOnly(target)
                        .CopyTo(
                            buffers.GetVector(target)); // Write the copied values into this destination while preserving source order.

                    buffers.SetFitness(
                        target, // Supply the target candidate index to the evaluation operation.
                        trialFitness); // Supply the proposed fitness to the evaluation operation.

                    localAccepted++;
                } // Finish the current indexed update before advancing target.

                if (localAccepted != 0)
                {
                    Interlocked.Add(
                        ref accepted, // Allow Add to update accepted in the caller's storage.
                        localAccepted);
                }
            },
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        return accepted; // Pass the resulting accepted back to the caller.
    } // Return the selected item or outcome before the caller applies the next update.
} // End the scope of the members that make up SelfAdaptiveDifferentialEvolutionOptimizer.
