using MetaheuristicsPlatform.Algorithms.DE.Execution;
using MetaheuristicsPlatform.Algorithms.DE.Random;
using MetaheuristicsPlatform.Algorithms.DE.State;
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Evaluation; // Use shared objective evaluation and result-handling services.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.DE;

/// <summary>
/// High-performance synchronous/generational continuous Differential Evolution.
/// </summary>
public sealed class DifferentialEvolutionOptimizer :
    IMetaheuristic<double[], DifferentialEvolutionParameters>
{ // Keep the implementation and owned state for DifferentialEvolutionOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        { // Supply the configuration values before the constructed object is used.
            Id = "de-continuous",
            Name = "Differential Evolution",
            Acronym = "DE",
            SolutionModel =
                MetaheuristicSolutionModel.Population,
            Families = // Group the implementation under the scientific families listed below.
                MetaheuristicFamily.Evolutionary,
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.EvolutionaryOperators,
            SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
                SearchSpaceKind.Continuous,
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[]
                { // List the values in the order expected by the receiving operation.
                    DifferentialEvolutionReferences.StornPrice1997
                } // Keep the array entries together as one ordered input.
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public DifferentialEvolutionParameters // Expose the default configuration separately from the active run.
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
        DifferentialEvolutionParameters parameters, // Algorithm-specific configuration for this run.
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
                "The high-performance continuous DE requires " +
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

        var buffers =
            new DePopulationBuffers(
                populationSize,
                dimension);

        var randomStreams =
            new DeTargetRandomStreams(
                populationSize,
                runtimeOptions.Seed,
                runtimeOptions.RandomSourceFactory);

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<double[]>(
                Descriptor,
                problem,
                solutionCloner,
                stoppingCriterion,
                runtimeOptions,
                callback,
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        var state =
            new DeIterationState(
                populationSize,
                dimension,
                parameters.MutationStrategy,
                parameters.CrossoverStrategy,
                AcceptedTrials: 0);

        context.Start(state); // Publish the initial state before advancing the search.

        InitializePopulation(
            buffers,
            continuousProblem.SearchSpace,
            parameters.VariationExecution, // Use the caller's variation scheduling policy for movement or selection.
            randomStreams,
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        EvaluatePopulation( // Evaluate the selected population buffer before committing any selection decisions.
            continuousProblem,
            parameters.EvaluationExecution, // Use the caller's scheduling policy for objective evaluation.
            buffers,
            useTrialPopulation: false, // Select the parent buffer for initial evaluation or publication.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        CommitPopulationEvaluations( // Publish the evaluated fitness values to shared run accounting.
            context,
            buffers,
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

        while (true)
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int bestIndex =
                FindBestIndex(
                    buffers.FitnessReadOnly,
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            BuildTrialPopulation( // Construct trial vectors while leaving the parent generation available for every donor lookup.
                buffers,
                continuousProblem.SearchSpace,
                parameters,
                randomStreams,
                bestIndex,
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            EvaluatePopulation( // Evaluate the selected population buffer before committing any selection decisions.
                continuousProblem,
                parameters.EvaluationExecution, // Use the caller's scheduling policy for objective evaluation.
                buffers,
                useTrialPopulation: true, // Select the trial buffer rather than the incumbent parents.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            CommitPopulationEvaluations( // Publish the evaluated fitness values to shared run accounting.
                context,
                buffers,
                useTrialPopulation: true); // Select the trial buffer rather than the incumbent parents.

            int accepted =
                SelectGeneration(
                    buffers,
                    problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                    parameters.VariationExecution, // Use the caller's variation scheduling policy for movement or selection.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new DeIterationState(
                    populationSize,
                    dimension,
                    parameters.MutationStrategy,
                    parameters.CrossoverStrategy,
                    accepted);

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
                        problem.Evaluate(
                            vector);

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
        ReadOnlySpan<double> fitness =
            useTrialPopulation
                ? buffers.TrialFitness
                : buffers.Fitness;

        for (int target = 0;
             target < buffers.PopulationSize;
             target++)
        { // Process the current item selected by the target index.
            double value =
                fitness[target];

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

    private static int FindBestIndex(
        ReadOnlySpan<double> fitness,
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    {
        if (fitness.Length == 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Population fitness cannot be empty.",
                nameof(fitness));
        } // Continue into the operation only when the guard permits it.

        int bestIndex = 0;
        double best = fitness[0];

        for (int i = 1;
             i < fitness.Length;
             i++)
        { // Process the current item selected by the i index.
            double candidate =
                fitness[i];

            if (sense.IsBetter(
                    candidate,
                    best))
            {
                best =
                    candidate;

                bestIndex =
                    i;
            }
        } // Finish the current indexed update before advancing i.

        return bestIndex;
    }

    private static void BuildTrialPopulation(
        DePopulationBuffers buffers,
        IBoundedContinuousSearchSpace searchSpace,
        DifferentialEvolutionParameters parameters,
        DeTargetRandomStreams randomStreams,
        int bestIndex,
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
                        randomStreams.Get(
                            target);

                    Span<double> trial =
                        buffers.GetTrialVector(
                            target);

                    ReadOnlySpan<double> current =
                        buffers.GetVectorReadOnly(
                            target);

                    switch (parameters.CrossoverStrategy)
                    {
                        case DeCrossoverStrategy.Binomial:
                            BuildBinomialTrial(
                                buffers,
                                target,
                                bestIndex,
                                current,
                                trial,
                                lower,
                                upper,
                                parameters,
                                random);
                            break;

                        case DeCrossoverStrategy.Exponential:
                            BuildExponentialTrial(
                                buffers,
                                target,
                                bestIndex,
                                current,
                                trial,
                                lower,
                                upper,
                                parameters,
                                random);
                            break;

                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                } // Finish the current indexed update before advancing target.
            },
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    }

    private static void BuildBinomialTrial(
        DePopulationBuffers buffers,
        int target,
        int bestIndex,
        ReadOnlySpan<double> current,
        Span<double> trial,
        ReadOnlySpan<double> lower,
        ReadOnlySpan<double> upper,
        DifferentialEvolutionParameters parameters,
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    {
        int jRandom =
            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                buffers.Dimension);

        GetDonorIndices(
            buffers.PopulationSize,
            target,
            parameters.MutationStrategy,
            random,
            out int r1,
            out int r2,
            out int r3,
            out int r4,
            out int r5);

        for (int d = 0;
             d < buffers.Dimension;
             d++)
        { // Process the current item selected by the d index.
            bool fromMutant =
                d == jRandom ||
                random.NextDouble() <
                    parameters.CrossoverProbability;

            double value =
                fromMutant
                    ? MutantComponent(
                        buffers,
                        target,
                        bestIndex,
                        d,
                        r1,
                        r2,
                        r3,
                        r4,
                        r5,
                        parameters)
                    : current[d];

            trial[d] =
                HandleBoundary(
                    value,
                    lower[d],
                    upper[d],
                    parameters.BoundaryHandling);
        } // Finish the current indexed update before advancing d.
    }

    private static void BuildExponentialTrial(
        DePopulationBuffers buffers,
        int target,
        int bestIndex,
        ReadOnlySpan<double> current,
        Span<double> trial,
        ReadOnlySpan<double> lower,
        ReadOnlySpan<double> upper,
        DifferentialEvolutionParameters parameters,
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    {
        current.CopyTo(
            trial);

        GetDonorIndices(
            buffers.PopulationSize,
            target,
            parameters.MutationStrategy,
            random,
            out int r1,
            out int r2,
            out int r3,
            out int r4,
            out int r5);

        int startDimension =
            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                buffers.Dimension);

        int length = 1;

        while (length <
                    buffers.Dimension &&
               random.NextDouble() <
                    parameters.CrossoverProbability)
        { // Perform one pass while the loop condition still permits progress.
            length++;
        } // Return to the condition before attempting another pass.

        for (int offset = 0;
             offset < length;
             offset++)
        { // Process the current item selected by the offset index.
            int d =
                startDimension + offset;

            if (d >= buffers.Dimension)
            {
                d -= buffers.Dimension;
            }

            double value =
                MutantComponent(
                    buffers,
                    target,
                    bestIndex,
                    d,
                    r1,
                    r2,
                    r3,
                    r4,
                    r5,
                    parameters);

            trial[d] =
                HandleBoundary(
                    value,
                    lower[d],
                    upper[d],
                    parameters.BoundaryHandling);
        } // Finish the current indexed update before advancing offset.
    }

    private static void GetDonorIndices(
        int populationSize,
        int target,
        DeMutationStrategy strategy,
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        out int r1,
        out int r2,
        out int r3,
        out int r4,
        out int r5)
    {
        r4 = -1;
        r5 = -1;

        if (strategy ==
            DeMutationStrategy.Rand2)
        {
            DeDistinctIndexSampler.Sample5(
                random, // Continue sampling from the stream supplied by the caller.
                populationSize,
                target,
                out r1,
                out r2,
                out r3,
                out r4,
                out r5);

            return;
        }

        DeDistinctIndexSampler.Sample3(
            random, // Continue sampling from the stream supplied by the caller.
            populationSize,
            target,
            out r1,
            out r2,
            out r3);
    }

    private static double MutantComponent(
        DePopulationBuffers buffers,
        int target,
        int bestIndex,
        int dimension,
        int r1,
        int r2,
        int r3,
        int r4,
        int r5,
        DifferentialEvolutionParameters parameters)
    {
        double f =
            parameters.DifferentialWeight;

        return parameters.MutationStrategy switch
        {
            DeMutationStrategy.Rand1 =>
                Component(buffers, r1, dimension) +
                f *
                (Component(buffers, r2, dimension) -
                 Component(buffers, r3, dimension)),

            DeMutationStrategy.Best1 =>
                Component(buffers, bestIndex, dimension) +
                f *
                (Component(buffers, r1, dimension) -
                 Component(buffers, r2, dimension)),

            DeMutationStrategy.CurrentToBest1 =>
                Component(buffers, target, dimension) +
                f *
                (Component(buffers, bestIndex, dimension) -
                 Component(buffers, target, dimension)) +
                f *
                (Component(buffers, r1, dimension) -
                 Component(buffers, r2, dimension)),

            DeMutationStrategy.Rand2 =>
                Component(buffers, r1, dimension) +
                f *
                (Component(buffers, r2, dimension) -
                 Component(buffers, r3, dimension)) +
                f *
                (Component(buffers, r4, dimension) -
                 Component(buffers, r5, dimension)),

            _ =>
                throw new ArgumentOutOfRangeException()
        };
    }

    private static double Component(
        DePopulationBuffers buffers,
        int target,
        int dimension) =>
        buffers.GetVectorReadOnly(
            target)[dimension];

    private static double HandleBoundary(
        double value,
        double lower,
        double upper,
        DeBoundaryHandling handling)
    {
        if (value >= lower &&
            value <= upper)
        {
            return value;
        }

        return handling switch
        {
            DeBoundaryHandling.Clamp =>
                Math.Clamp( // Project the value into the lower and upper limits supplied below.
                    value,
                    lower,
                    upper),

            DeBoundaryHandling.Reflect =>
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

    private static int SelectGeneration(
        DePopulationBuffers buffers,
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        DeExecutionOptions execution,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    {
        int accepted = 0;

        DeRangeExecutor.ForTargets(
            buffers.PopulationSize,
            buffers.Dimension,
            execution,
            (start, end) =>
            {
                int localAccepted = 0;

                for (int target = start;
                     target < end;
                     target++)
                { // Process the current item selected by the target index.
                    double trialFitness =
                        buffers.GetTrialFitness(
                            target);

                    double currentFitness =
                        buffers.GetFitness(
                            target);

                    if (sense.IsBetter(
                            trialFitness,
                            currentFitness) ||
                        trialFitness ==
                            currentFitness)
                    {
                        buffers
                            .GetTrialVectorReadOnly(target)
                            .CopyTo(
                                buffers.GetVector(target));

                        buffers.SetFitness(
                            target,
                            trialFitness);

                        localAccepted++;
                    }
                } // Finish the current indexed update before advancing target.

                if (localAccepted != 0)
                {
                    Interlocked.Add(
                        ref accepted,
                        localAccepted);
                }
            },
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        return accepted;
    }
} // End the scope of the members that make up DifferentialEvolutionOptimizer.
