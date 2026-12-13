using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.Neighborhood;

/// <summary>
/// Sequential multi-start local search. Each start is generated independently and improved by the
/// same reusable local-search procedure while one common optimization context preserves exact
/// evaluation accounting, callbacks, stopping and best-so-far ownership.
/// </summary>
public sealed class MultiStartLocalSearchOptimizer<TSolution> :
    IMetaheuristic<TSolution, MultiStartLocalSearchParameters>
{ // Keep the implementation and owned state for MultiStartLocalSearchOptimizer within this type.
    private readonly INeighborhoodSearchInitialSolutionGenerator<TSolution> _initialGenerator;
    private readonly ILocalSearchProcedure<TSolution> _localSearch;

    /// <summary>Creates a multi-start local-search composition.</summary>
    public MultiStartLocalSearchOptimizer( // Creates a multi-start local-search composition.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialGenerator,
        ILocalSearchProcedure<TSolution> localSearch)
    { // Establish the initial state of MultiStartLocalSearchOptimizer.
        _initialGenerator = initialGenerator ?? throw new ArgumentNullException(nameof(initialGenerator));
        _localSearch = localSearch ?? throw new ArgumentNullException(nameof(localSearch));
    } // Complete MultiStartLocalSearchOptimizer construction after its initialization steps.

    /// <inheritdoc />
    public MetaheuristicDescriptor Descriptor { get; } = new()
    { // Supply the configuration values before the constructed object is used.
        Id = "multi-start-local-search",
        Name = "Multi-Start Local Search",
        Acronym = "MSLS",
        SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
        Families = MetaheuristicFamily.TrajectoryBased | MetaheuristicFamily.LocalSearch,
        Mechanisms = MetaheuristicMechanism.Neighborhood | MetaheuristicMechanism.Trajectory,
        SearchSpaces = SearchSpaceKind.Continuous | SearchSpaceKind.Binary | SearchSpaceKind.Integer |
                       SearchSpaceKind.Permutation | SearchSpaceKind.Combinatorial | SearchSpaceKind.Mixed,
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = new[]
        { // List the values in the order expected by the receiving operation.
            NeighborhoodSearchReferences.Marti2003,
            NeighborhoodSearchReferences.Talbi2009
        } // Keep the array entries together as one ordered input.
    };

    /// <inheritdoc />
    public MultiStartLocalSearchParameters CreateDefaultParameters() => new();

    /// <inheritdoc />
    public OptimizationResult<TSolution> Optimize(
        IOptimizationProblem<TSolution> problem,
        MultiStartLocalSearchParameters parameters,
        ISolutionCloner<TSolution> solutionCloner,
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        IOptimizationCallback<TSolution>? callback = null,
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.
        ArgumentNullException.ThrowIfNull(stoppingCriterion); // Require the policy that controls termination at search checkpoints.
        parameters.Validate(); // Reject inconsistent search settings before using them.

        var context = new OptimizationContext<TSolution>(
            Descriptor,
            problem,
            solutionCloner,
            stoppingCriterion,
            options,
            callback,
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        context.Start();

        long acceptedMoves = 0;

        for (int start = 1; start <= parameters.MaximumStarts; start++)
        { // Process the current item selected by the start index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            TSolution solution = _initialGenerator.Create(problem, context.Random);
            double fitness = context.Evaluate(
                solution,
                new MultiStartLocalSearchState(start, acceptedMoves));

            StoppingDecision stop = context.EvaluateStopping( // Check whether the current evaluation counters or state require termination.
                new MultiStartLocalSearchState(start, acceptedMoves));
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete(stop);
            } // Keep the early return scoped to a positive stop decision.

            LocalSearchProcedureResult localResult = _localSearch.Improve(
                ref solution,
                fitness,
                context,
                solutionCloner,
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            acceptedMoves += localResult.AcceptedMoves;

            if (localResult.StoppingDecision.ShouldStop)
            {
                return context.Complete(localResult.StoppingDecision);
            }

            stop = context.EvaluateStopping(
                new MultiStartLocalSearchState(start, acceptedMoves));
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete(stop);
            } // Keep the early return scoped to a positive stop decision.
        } // Finish the current indexed update before advancing start.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumStarts",
                "The configured multi-start limit was reached."),
            new MultiStartLocalSearchState(parameters.MaximumStarts, acceptedMoves));
    } // End the run after its result or stopping path has been resolved.
} // End the scope of the members that make up MultiStartLocalSearchOptimizer.

/// <summary>
/// Iterated Local Search following the decomposition of Lourenço, Martin and Stützle:
/// initial solution, local search, perturbation, local search and acceptance criterion.
/// </summary>
public sealed class IteratedLocalSearchOptimizer<TSolution> :
    IMetaheuristic<TSolution, IteratedLocalSearchParameters>
{ // Keep the implementation and owned state for IteratedLocalSearchOptimizer within this type.
    private readonly INeighborhoodSearchInitialSolutionGenerator<TSolution> _initialGenerator;
    private readonly ILocalSearchProcedure<TSolution> _localSearch;
    private readonly ISolutionPerturbation<TSolution> _perturbation;

    /// <summary>Creates an Iterated Local Search composition.</summary>
    public IteratedLocalSearchOptimizer( // Creates an Iterated Local Search composition.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialGenerator,
        ILocalSearchProcedure<TSolution> localSearch,
        ISolutionPerturbation<TSolution> perturbation)
    { // Establish the initial state of IteratedLocalSearchOptimizer.
        _initialGenerator = initialGenerator ?? throw new ArgumentNullException(nameof(initialGenerator));
        _localSearch = localSearch ?? throw new ArgumentNullException(nameof(localSearch));
        _perturbation = perturbation ?? throw new ArgumentNullException(nameof(perturbation));
    } // Complete IteratedLocalSearchOptimizer construction after its initialization steps.

    /// <inheritdoc />
    public MetaheuristicDescriptor Descriptor { get; } = new()
    { // Supply the configuration values before the constructed object is used.
        Id = "iterated-local-search-lourenco-martin-stutzle",
        Name = "Iterated Local Search - Lourenço-Martin-Stützle",
        Acronym = "ILS",
        SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
        Families = MetaheuristicFamily.TrajectoryBased | MetaheuristicFamily.LocalSearch,
        Mechanisms = MetaheuristicMechanism.Neighborhood | MetaheuristicMechanism.Trajectory,
        SearchSpaces = SearchSpaceKind.Continuous | SearchSpaceKind.Binary | SearchSpaceKind.Integer |
                       SearchSpaceKind.Permutation | SearchSpaceKind.Combinatorial | SearchSpaceKind.Mixed,
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = new[]
        { // List the values in the order expected by the receiving operation.
            NeighborhoodSearchReferences.LourencoMartinStutzle2003,
            NeighborhoodSearchReferences.Talbi2009
        } // Keep the array entries together as one ordered input.
    };

    /// <inheritdoc />
    public IteratedLocalSearchParameters CreateDefaultParameters() => new();

    /// <inheritdoc />
    public OptimizationResult<TSolution> Optimize(
        IOptimizationProblem<TSolution> problem,
        IteratedLocalSearchParameters parameters,
        ISolutionCloner<TSolution> solutionCloner,
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        IOptimizationCallback<TSolution>? callback = null,
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.
        ArgumentNullException.ThrowIfNull(stoppingCriterion); // Require the policy that controls termination at search checkpoints.
        parameters.Validate(); // Reject inconsistent search settings before using them.

        var context = new OptimizationContext<TSolution>(
            Descriptor,
            problem,
            solutionCloner,
            stoppingCriterion,
            options,
            callback,
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        context.Start();

        TSolution current = _initialGenerator.Create(problem, context.Random);
        double currentFitness = context.Evaluate(current);

        StoppingDecision stop = context.EvaluateStopping(); // Check whether the current evaluation counters or state require termination.
        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        { // Take the requested termination path before starting another search step.
            return context.Complete(stop);
        } // Keep the early return scoped to a positive stop decision.

        LocalSearchProcedureResult initialLocalResult = _localSearch.Improve(
            ref current,
            currentFitness,
            context,
            solutionCloner,
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
        currentFitness = initialLocalResult.Fitness;

        if (initialLocalResult.StoppingDecision.ShouldStop)
        {
            return context.Complete(initialLocalResult.StoppingDecision);
        }

        long acceptedLocalMoves = initialLocalResult.AcceptedMoves;
        int acceptedCandidates = 0;

        for (int iteration = 1; iteration <= parameters.MaximumIterations; iteration++)
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            TSolution candidate = solutionCloner.Clone(current);
            _perturbation.Perturb(ref candidate, problem, context.Random);

            var state = new IteratedLocalSearchState(
                iteration,
                acceptedCandidates,
                acceptedLocalMoves,
                parameters.Acceptance);

            double candidateFitness = context.Evaluate(candidate, state);

            stop = context.EvaluateStopping(state);
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete(stop);
            } // Keep the early return scoped to a positive stop decision.

            LocalSearchProcedureResult localResult = _localSearch.Improve(
                ref candidate,
                candidateFitness,
                context,
                solutionCloner,
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
            candidateFitness = localResult.Fitness;
            acceptedLocalMoves += localResult.AcceptedMoves;

            if (localResult.StoppingDecision.ShouldStop)
            {
                return context.Complete(localResult.StoppingDecision);
            }

            if (ShouldAccept(
                    problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                    candidateFitness,
                    currentFitness,
                    parameters.Acceptance))
            {
                current = candidate;
                currentFitness = candidateFitness;
                acceptedCandidates++;
            }

            state = new IteratedLocalSearchState(
                iteration,
                acceptedCandidates,
                acceptedLocalMoves,
                parameters.Acceptance);

            stop = context.EvaluateStopping(state);
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Keep the early return scoped to a positive stop decision.
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumIlsIterations",
                "The configured iterated-local-search cycle limit was reached."),
            new IteratedLocalSearchState(
                parameters.MaximumIterations,
                acceptedCandidates,
                acceptedLocalMoves,
                parameters.Acceptance));
    } // End the run after its result or stopping path has been resolved.

    private static bool ShouldAccept(
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double candidateFitness,
        double currentFitness,
        NeighborhoodAcceptanceKind acceptance)
    {
        if (double.IsNaN(candidateFitness))
        {
            return false;
        }

        return acceptance switch
        {
            NeighborhoodAcceptanceKind.ImprovingOnly =>
                sense.IsBetter(candidateFitness, currentFitness),
            NeighborhoodAcceptanceKind.ImprovingOrEqual =>
                sense.IsBetter(candidateFitness, currentFitness) ||
                candidateFitness.Equals(currentFitness),
            NeighborhoodAcceptanceKind.Always => true,
            _ => throw new ArgumentOutOfRangeException(nameof(acceptance))
        };
    }
} // End the scope of the members that make up IteratedLocalSearchOptimizer.

/// <summary>Observable algorithm state supplied to custom stopping criteria during multi-start search.</summary>
public readonly record struct MultiStartLocalSearchState(
    int StartsCompleted,
    long AcceptedLocalMoves);

/// <summary>Observable algorithm state supplied to custom stopping criteria during ILS.</summary>
public readonly record struct IteratedLocalSearchState(
    int IterationsCompleted,
    int AcceptedCandidates,
    long AcceptedLocalMoves,
    NeighborhoodAcceptanceKind Acceptance);
