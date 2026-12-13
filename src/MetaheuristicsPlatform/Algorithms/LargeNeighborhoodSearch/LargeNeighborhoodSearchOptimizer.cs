using MetaheuristicsPlatform.Algorithms.Neighborhood;
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch;

/// <summary>
/// Generic Large Neighborhood Search foundation following Shaw's destroy-and-repair
/// large-neighborhood principle.
/// </summary>
public sealed class LargeNeighborhoodSearchOptimizer<TSolution,TRemoved> :
    IMetaheuristic<TSolution,LargeNeighborhoodSearchParameters>
{ // Keep the implementation and owned state for LargeNeighborhoodSearchOptimizer within this type.
    private readonly INeighborhoodSearchInitialSolutionGenerator<TSolution> _initial;
    private readonly ILargeNeighborhoodDestroyOperator<TSolution,TRemoved> _destroy;
    private readonly ILargeNeighborhoodRepairOperator<TSolution,TRemoved> _repair;
    private readonly ILargeNeighborhoodAcceptancePolicy _acceptance;

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initialSolutionGenerator">Generator that supplies the initial solution for a run.</param>
    /// <param name="destroy">Operator used to remove parts of a candidate solution.</param>
    /// <param name="repair">Operator that repairs or reconstructs a candidate.</param>
    public LargeNeighborhoodSearchOptimizer( // Creates the optimizer with the components it will use to execute a run.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialSolutionGenerator, // Generator that supplies the initial solution for a run.
        ILargeNeighborhoodDestroyOperator<TSolution,TRemoved> destroy, // Operator used to remove parts of a candidate solution.
        ILargeNeighborhoodRepairOperator<TSolution,TRemoved> repair) // Operator that repairs or reconstructs a candidate.
        : this(
            initialSolutionGenerator,
            destroy,
            repair,
            ImprovingOnlyLargeNeighborhoodAcceptancePolicy.Instance)
    { // Establish the initial state of LargeNeighborhoodSearchOptimizer.
    } // Complete LargeNeighborhoodSearchOptimizer construction after its initialization steps.

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initialSolutionGenerator">Generator that supplies the initial solution for a run.</param>
    /// <param name="destroy">Operator used to remove parts of a candidate solution.</param>
    /// <param name="repair">Operator that repairs or reconstructs a candidate.</param>
    /// <param name="acceptance">Policy that decides whether to retain a proposed solution.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public LargeNeighborhoodSearchOptimizer( // Creates the optimizer with the components it will use to execute a run.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialSolutionGenerator, // Generator that supplies the initial solution for a run.
        ILargeNeighborhoodDestroyOperator<TSolution,TRemoved> destroy, // Operator used to remove parts of a candidate solution.
        ILargeNeighborhoodRepairOperator<TSolution,TRemoved> repair, // Operator that repairs or reconstructs a candidate.
        ILargeNeighborhoodAcceptancePolicy acceptance) // Policy that decides whether to retain a proposed solution.
    { // Establish the initial state of LargeNeighborhoodSearchOptimizer.
        _initial =
            initialSolutionGenerator ??
            throw new ArgumentNullException(nameof(initialSolutionGenerator));

        _destroy =
            destroy ??
            throw new ArgumentNullException(nameof(destroy));

        _repair =
            repair ??
            throw new ArgumentNullException(nameof(repair));

        _acceptance =
            acceptance ??
            throw new ArgumentNullException(nameof(acceptance));
    } // Complete LargeNeighborhoodSearchOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.LargeNeighborhoodSearch,
            Name = "Large Neighborhood Search - Shaw",
            Acronym = "LNS",
            SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
            Families = MetaheuristicFamily.TrajectoryBased,
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.Neighborhood |
                MetaheuristicMechanism.Trajectory |
                MetaheuristicMechanism.Constructive,
            SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
                SearchSpaceKind.Binary | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Integer | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Permutation | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Combinatorial | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Mixed,
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
            [
                LargeNeighborhoodSearchReferences.Shaw1998,
                LargeNeighborhoodSearchReferences.PisingerRopke2010
            ]
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public LargeNeighborhoodSearchParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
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
    public OptimizationResult<TSolution> Optimize( // Start the platform lifecycle with the problem and policies chosen by the caller.
        IOptimizationProblem<TSolution> problem, // Problem that supplies the objective and its optimization direction.
        LargeNeighborhoodSearchParameters parameters, // Algorithm-specific configuration for this run.
        ISolutionCloner<TSolution> solutionCloner, // Cloner used to capture independent solution snapshots.
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        IOptimizationCallback<TSolution>? callback = null, // Optional observer of the optimization lifecycle.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.
        ArgumentNullException.ThrowIfNull(stoppingCriterion); // Require the policy that controls termination at search checkpoints.

        parameters.Validate(); // Reject inconsistent search settings before using them.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<TSolution>(
                Descriptor,
                problem,
                solutionCloner,
                stoppingCriterion,
                options,
                callback,
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        long destroyInvocations = 0;
        long repairInvocations = 0;
        long acceptedCandidates = 0;
        long rejectedCandidates = 0;

        var initialState =
            new LargeNeighborhoodSearchState(
                0,
                double.NaN,
                problem.Sense.WorstValue(),
                double.NaN,
                parameters.DestructionSize,
                destroyInvocations,
                repairInvocations,
                acceptedCandidates,
                rejectedCandidates);

        context.Start(initialState);

        TSolution current =
            _initial.Create(
                problem,
                context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

        double currentObjective =
            context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                current,
                initialState);

        RequireFiniteObjective(
            currentObjective);

        LargeNeighborhoodSearchState state =
            CreateState(
                0,
                currentObjective,
                context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                currentObjective,
                parameters.DestructionSize,
                destroyInvocations,
                repairInvocations,
                acceptedCandidates,
                rejectedCandidates);

        StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
            context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                state); // Supply the algorithm's state snapshot for this lifecycle operation.

        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        { // Take the requested termination path before starting another search step.
            return context.Complete( // Finalize the run using the stop decision and state supplied below.
                stop, // Attach the current termination decision when finalizing the run.
                state); // Supply the algorithm's state snapshot for this lifecycle operation.
        } // Keep the early return scoped to a positive stop decision.

        for (int iteration = 1;
             iteration <= parameters.MaximumIterations;
             iteration++)
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            TSolution candidate =
                solutionCloner.Clone(
                    current);

            TRemoved removed =
                _destroy.Destroy(
                    ref candidate,
                    parameters.DestructionSize,
                    problem,
                    context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

            destroyInvocations++;

            _repair.Repair(
                ref candidate,
                in removed,
                problem,
                context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

            repairInvocations++;

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                CreateState(
                    iteration - 1,
                    currentObjective,
                    context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                    double.NaN,
                    parameters.DestructionSize,
                    destroyInvocations,
                    repairInvocations,
                    acceptedCandidates,
                    rejectedCandidates);

            double candidateObjective =
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    candidate, // Evaluate the proposed candidate through the run's accounting context.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            RequireFiniteObjective(
                candidateObjective);

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                CreateState(
                    iteration - 1,
                    currentObjective,
                    context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                    candidateObjective,
                    parameters.DestructionSize,
                    destroyInvocations,
                    repairInvocations,
                    acceptedCandidates,
                    rejectedCandidates);

            stop =
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                // The candidate was fully repaired and evaluated, but the
                // destroy-repair-accept cycle is incomplete and is not counted.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    stop, // Attach the current termination decision when finalizing the run.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the early return scoped to a positive stop decision.

            var acceptanceContext =
                new LargeNeighborhoodAcceptanceContext(
                    problem.Sense,
                    iteration,
                    currentObjective,
                    candidateObjective,
                    context.State.BestFitness);

            if (_acceptance.ShouldAccept(
                    in acceptanceContext,
                    context.Random)) // Use the run-owned random stream instead of drawing from unrelated state.
            {
                current =
                    candidate;

                currentObjective =
                    candidateObjective;

                acceptedCandidates++;
            }
            else
            { // Handle the complementary case after the preceding condition failed.
                rejectedCandidates++;
            }

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                CreateState(
                    iteration,
                    currentObjective,
                    context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                    candidateObjective,
                    parameters.DestructionSize,
                    destroyInvocations,
                    repairInvocations,
                    acceptedCandidates,
                    rejectedCandidates);

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                currentObjective,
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
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumLargeNeighborhoodSearchIterations",
                "The configured Large Neighborhood Search iteration limit was reached."),
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static LargeNeighborhoodSearchState CreateState(
        int iterationsCompleted,
        double currentObjective,
        double bestObjective,
        double lastCandidateObjective,
        int destructionSize,
        long destroyInvocations,
        long repairInvocations,
        long acceptedCandidates,
        long rejectedCandidates) =>
        new(
            iterationsCompleted,
            currentObjective,
            bestObjective,
            lastCandidateObjective,
            destructionSize,
            destroyInvocations,
            repairInvocations,
            acceptedCandidates,
            rejectedCandidates);

    private static void RequireFiniteObjective(
        double objective)
    {
        if (!double.IsFinite(objective))
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Large Neighborhood Search requires finite objective values.");
        } // Keep the validation failure inside the guard condition.
    }
} // End the scope of the members that make up LargeNeighborhoodSearchOptimizer.
