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
{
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
        {
            Id = MetaheuristicAlgorithmIds.LargeNeighborhoodSearch,
            Name = "Large Neighborhood Search - Shaw",
            Acronym = "LNS",
            SolutionModel = MetaheuristicSolutionModel.SingleSolution,
            Families = MetaheuristicFamily.TrajectoryBased,
            Mechanisms =
                MetaheuristicMechanism.Neighborhood |
                MetaheuristicMechanism.Trajectory |
                MetaheuristicMechanism.Constructive,
            SearchSpaces =
                SearchSpaceKind.Binary |
                SearchSpaceKind.Integer |
                SearchSpaceKind.Permutation |
                SearchSpaceKind.Combinatorial |
                SearchSpaceKind.Mixed,
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References =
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
    {
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.
        ArgumentNullException.ThrowIfNull(stoppingCriterion); // Require the policy that controls termination at search checkpoints.

        parameters.Validate(); // Reject inconsistent search settings before using them.

        var context =
            new OptimizationContext<TSolution>(
                Descriptor,
                problem,
                solutionCloner,
                stoppingCriterion,
                options,
                callback,
                cancellationToken);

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
                context.Random);

        double currentObjective =
            context.Evaluate(
                current,
                initialState);

        RequireFiniteObjective(
            currentObjective);

        LargeNeighborhoodSearchState state =
            CreateState(
                0,
                currentObjective,
                context.State.BestFitness,
                currentObjective,
                parameters.DestructionSize,
                destroyInvocations,
                repairInvocations,
                acceptedCandidates,
                rejectedCandidates);

        StoppingDecision stop =
            context.EvaluateStopping(
                state);

        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        {
            return context.Complete( // Finalize the run using the stop decision and state supplied below.
                stop,
                state);
        }

        for (int iteration = 1;
             iteration <= parameters.MaximumIterations;
             iteration++)
        {
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            TSolution candidate =
                solutionCloner.Clone(
                    current);

            TRemoved removed =
                _destroy.Destroy(
                    ref candidate,
                    parameters.DestructionSize,
                    problem,
                    context.Random);

            destroyInvocations++;

            _repair.Repair(
                ref candidate,
                in removed,
                problem,
                context.Random);

            repairInvocations++;

            state =
                CreateState(
                    iteration - 1,
                    currentObjective,
                    context.State.BestFitness,
                    double.NaN,
                    parameters.DestructionSize,
                    destroyInvocations,
                    repairInvocations,
                    acceptedCandidates,
                    rejectedCandidates);

            double candidateObjective =
                context.Evaluate(
                    candidate,
                    state);

            RequireFiniteObjective(
                candidateObjective);

            state =
                CreateState(
                    iteration - 1,
                    currentObjective,
                    context.State.BestFitness,
                    candidateObjective,
                    parameters.DestructionSize,
                    destroyInvocations,
                    repairInvocations,
                    acceptedCandidates,
                    rejectedCandidates);

            stop =
                context.EvaluateStopping(
                    state);

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            {
                // The candidate was fully repaired and evaluated, but the
                // destroy-repair-accept cycle is incomplete and is not counted.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    stop,
                    state);
            }

            var acceptanceContext =
                new LargeNeighborhoodAcceptanceContext(
                    problem.Sense,
                    iteration,
                    currentObjective,
                    candidateObjective,
                    context.State.BestFitness);

            if (_acceptance.ShouldAccept(
                    in acceptanceContext,
                    context.Random))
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

            state =
                CreateState(
                    iteration,
                    currentObjective,
                    context.State.BestFitness,
                    candidateObjective,
                    parameters.DestructionSize,
                    destroyInvocations,
                    repairInvocations,
                    acceptedCandidates,
                    rejectedCandidates);

            context.CompleteIteration(
                currentObjective,
                state);

            stop =
                context.EvaluateStopping(
                    state);

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            {
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    stop,
                    state);
            }
        }

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumLargeNeighborhoodSearchIterations",
                "The configured Large Neighborhood Search iteration limit was reached."),
            state);
    }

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
        {
            throw new InvalidOperationException(
                "Large Neighborhood Search requires finite objective values.");
        }
    }
}
