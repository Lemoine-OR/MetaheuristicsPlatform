using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.Neighborhood; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Neighborhood namespace.

/// <summary>
/// Sequential multi-start local search. Each start is generated independently and improved by the
/// same reusable local-search procedure while one common optimization context preserves exact
/// evaluation accounting, callbacks, stopping and best-so-far ownership.
/// </summary>
public sealed class MultiStartLocalSearchOptimizer<TSolution> : // Keep the state and operations for MultiStartLocalSearchOptimizer together.
    IMetaheuristic<TSolution, MultiStartLocalSearchParameters> // Provide the IMetaheuristic<TSolution, MultiStartLocalSearchParameters> contract through this implementation.
{ // Keep the implementation and owned state for MultiStartLocalSearchOptimizer within this type.
    private readonly INeighborhoodSearchInitialSolutionGenerator<TSolution> _initialGenerator; // Keep the initial generator as state owned by this type.
    private readonly ILocalSearchProcedure<TSolution> _localSearch; // Keep the local search as state owned by this type.

    /// <summary>Creates a multi-start local-search composition.</summary>
    public MultiStartLocalSearchOptimizer( // Creates a multi-start local-search composition.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialGenerator, // Receive the initial generator through the INeighborhoodSearchInitialSolutionGenerator<TSolution> contract.
        ILocalSearchProcedure<TSolution> localSearch) // Receive the local search through the ILocalSearchProcedure<TSolution> contract.
    { // Establish the initial state of MultiStartLocalSearchOptimizer.
        _initialGenerator = initialGenerator ?? throw new ArgumentNullException(nameof(initialGenerator)); // Set the initial generator for later work on this path.
        _localSearch = localSearch ?? throw new ArgumentNullException(nameof(localSearch)); // Set the local search for later work on this path.
    } // Complete MultiStartLocalSearchOptimizer construction after its initialization steps.

    /// <inheritdoc />
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the descriptor through this member.
    { // Supply the configuration values before the constructed object is used.
        Id = "multi-start-local-search", // Set the id for later work on this path.
        Name = "Multi-Start Local Search", // Set the constructed object's name before using it.
        Acronym = "MSLS", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
        Families = MetaheuristicFamily.TrajectoryBased | MetaheuristicFamily.LocalSearch, // Set the constructed object's families before using it.
        Mechanisms = MetaheuristicMechanism.Neighborhood | MetaheuristicMechanism.Trajectory, // Set the constructed object's mechanisms before using it.
        SearchSpaces = SearchSpaceKind.Continuous | SearchSpaceKind.Binary | SearchSpaceKind.Integer | // Set the constructed object's search spaces before using it.
                       SearchSpaceKind.Permutation | SearchSpaceKind.Combinatorial | SearchSpaceKind.Mixed, // Include this flag alongside the other capabilities described by the mask.
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = new[] // Set the constructed object's references before using it.
        { // List the values in the order expected by the receiving operation.
            NeighborhoodSearchReferences.Marti2003, // Set entry 0 in the ordered data supplied by this initializer.
            NeighborhoodSearchReferences.Talbi2009 // Set entry 1 in the ordered data supplied by this initializer.
        } // Keep the array entries together as one ordered input.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <inheritdoc />
    public MultiStartLocalSearchParameters CreateDefaultParameters() => new(); // Construct the default parameters consumed by the caller.

    /// <inheritdoc />
    public OptimizationResult<TSolution> Optimize( // Run the configured search using the objective, representation, and controls provided by the caller.
        IOptimizationProblem<TSolution> problem, // Use the problem definition supplied by the caller.
        MultiStartLocalSearchParameters parameters, // Use the method-specific settings supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        IOptimizationCallback<TSolution>? callback = null, // Use the progress observer supplied by the caller.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.
        ArgumentNullException.ThrowIfNull(stoppingCriterion); // Require the policy that controls termination at search checkpoints.
        parameters.Validate(); // Reject inconsistent search settings before using them.

        var context = new OptimizationContext<TSolution>( // Keep the context local to the operation that uses it below.
            Descriptor, // Supply Descriptor as input 1 to OptimizationContext<TSolution>.
            problem, // Pass the problem definition to OptimizationContext<TSolution>.
            solutionCloner, // Pass the solution snapshot policy to OptimizationContext<TSolution>.
            stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<TSolution>.
            options, // Pass the configured execution controls to OptimizationContext<TSolution>.
            callback, // Pass the progress observer to OptimizationContext<TSolution>.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        context.Start(); // Publish the start of the run before its search steps proceed.

        long acceptedMoves = 0; // Initialize the accepted-move count before accumulating contributions.

        for (int start = 1; start <= parameters.MaximumStarts; start++) // Process the indexed range using start to select the current entry.
        { // Process the current item selected by the start index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            TSolution solution = _initialGenerator.Create(problem, context.Random); // Compute the solution representation once for the operations that follow.
            double fitness = context.Evaluate( // Compute the fitness data once for the operations that follow.
                solution, // Supply the solution representation to the evaluation operation.
                new MultiStartLocalSearchState(start, acceptedMoves)); // Construct the value consumed as input 2 to Evaluate.

            StoppingDecision stop = context.EvaluateStopping( // Check whether the current evaluation counters or state require termination.
                new MultiStartLocalSearchState(start, acceptedMoves)); // Construct the value consumed as input 1 to EvaluateStopping.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete(stop); // Finalize optimization through the shared context so its accounting is retained.
            } // Keep the early return scoped to a positive stop decision.

            LocalSearchProcedureResult localResult = _localSearch.Improve( // Keep the local result local to the operation that uses it below.
                ref solution, // Pass the solution representation to Improve.
                fitness, // Pass the fitness data to Improve.
                context, // Pass the context carrying run state and services to Improve.
                solutionCloner, // Pass the solution snapshot policy to Improve.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            acceptedMoves += localResult.AcceptedMoves; // Accumulate this contribution in the accepted-move count.

            if (localResult.StoppingDecision.ShouldStop) // Propagate a stop reported by local improvement to the enclosing search.
            { // Honor the current stop decision before attempting more search work.
                return context.Complete(localResult.StoppingDecision); // Finalize optimization through the shared context so its accounting is retained.
            } // Keep the termination handling within the positive stop branch.

            stop = context.EvaluateStopping( // Update the checkpoint decision for the current search step.
                new MultiStartLocalSearchState(start, acceptedMoves)); // Construct the value consumed as input 1 to EvaluateStopping.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete(stop); // Finalize optimization through the shared context so its accounting is retained.
            } // Keep the early return scoped to a positive stop decision.
        } // Finish the current indexed update before advancing start.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumStarts", // Supply the literal text used by Stop on this path.
                "The configured multi-start limit was reached."), // Supply the literal text used by Stop on this path.
            new MultiStartLocalSearchState(parameters.MaximumStarts, acceptedMoves)); // Construct the value consumed as input 2 to Complete.
    } // End the run after its result or stopping path has been resolved.
} // End the scope of the members that make up MultiStartLocalSearchOptimizer.

/// <summary>
/// Iterated Local Search following the decomposition of Lourenço, Martin and Stützle:
/// initial solution, local search, perturbation, local search and acceptance criterion.
/// </summary>
public sealed class IteratedLocalSearchOptimizer<TSolution> : // Keep the state and operations for IteratedLocalSearchOptimizer together.
    IMetaheuristic<TSolution, IteratedLocalSearchParameters> // Provide the IMetaheuristic<TSolution, IteratedLocalSearchParameters> contract through this implementation.
{ // Keep the implementation and owned state for IteratedLocalSearchOptimizer within this type.
    private readonly INeighborhoodSearchInitialSolutionGenerator<TSolution> _initialGenerator; // Keep the initial generator as state owned by this type.
    private readonly ILocalSearchProcedure<TSolution> _localSearch; // Keep the local search as state owned by this type.
    private readonly ISolutionPerturbation<TSolution> _perturbation; // Keep the perturbation as state owned by this type.

    /// <summary>Creates an Iterated Local Search composition.</summary>
    public IteratedLocalSearchOptimizer( // Creates an Iterated Local Search composition.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialGenerator, // Receive the initial generator through the INeighborhoodSearchInitialSolutionGenerator<TSolution> contract.
        ILocalSearchProcedure<TSolution> localSearch, // Receive the local search through the ILocalSearchProcedure<TSolution> contract.
        ISolutionPerturbation<TSolution> perturbation) // Receive the perturbation through the ISolutionPerturbation<TSolution> contract.
    { // Establish the initial state of IteratedLocalSearchOptimizer.
        _initialGenerator = initialGenerator ?? throw new ArgumentNullException(nameof(initialGenerator)); // Set the initial generator for later work on this path.
        _localSearch = localSearch ?? throw new ArgumentNullException(nameof(localSearch)); // Set the local search for later work on this path.
        _perturbation = perturbation ?? throw new ArgumentNullException(nameof(perturbation)); // Set the perturbation for later work on this path.
    } // Complete IteratedLocalSearchOptimizer construction after its initialization steps.

    /// <inheritdoc />
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the descriptor through this member.
    { // Supply the configuration values before the constructed object is used.
        Id = "iterated-local-search-lourenco-martin-stutzle", // Set the id for later work on this path.
        Name = "Iterated Local Search - Lourenço-Martin-Stützle", // Set the constructed object's name before using it.
        Acronym = "ILS", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
        Families = MetaheuristicFamily.TrajectoryBased | MetaheuristicFamily.LocalSearch, // Set the constructed object's families before using it.
        Mechanisms = MetaheuristicMechanism.Neighborhood | MetaheuristicMechanism.Trajectory, // Set the constructed object's mechanisms before using it.
        SearchSpaces = SearchSpaceKind.Continuous | SearchSpaceKind.Binary | SearchSpaceKind.Integer | // Set the constructed object's search spaces before using it.
                       SearchSpaceKind.Permutation | SearchSpaceKind.Combinatorial | SearchSpaceKind.Mixed, // Include this flag alongside the other capabilities described by the mask.
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = new[] // Set the constructed object's references before using it.
        { // List the values in the order expected by the receiving operation.
            NeighborhoodSearchReferences.LourencoMartinStutzle2003, // Set entry 0 in the ordered data supplied by this initializer.
            NeighborhoodSearchReferences.Talbi2009 // Set entry 1 in the ordered data supplied by this initializer.
        } // Keep the array entries together as one ordered input.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <inheritdoc />
    public IteratedLocalSearchParameters CreateDefaultParameters() => new(); // Construct the default parameters consumed by the caller.

    /// <inheritdoc />
    public OptimizationResult<TSolution> Optimize( // Run the configured search using the objective, representation, and controls provided by the caller.
        IOptimizationProblem<TSolution> problem, // Use the problem definition supplied by the caller.
        IteratedLocalSearchParameters parameters, // Use the method-specific settings supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        IOptimizationCallback<TSolution>? callback = null, // Use the progress observer supplied by the caller.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.
        ArgumentNullException.ThrowIfNull(stoppingCriterion); // Require the policy that controls termination at search checkpoints.
        parameters.Validate(); // Reject inconsistent search settings before using them.

        var context = new OptimizationContext<TSolution>( // Keep the context local to the operation that uses it below.
            Descriptor, // Supply Descriptor as input 1 to OptimizationContext<TSolution>.
            problem, // Pass the problem definition to OptimizationContext<TSolution>.
            solutionCloner, // Pass the solution snapshot policy to OptimizationContext<TSolution>.
            stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<TSolution>.
            options, // Pass the configured execution controls to OptimizationContext<TSolution>.
            callback, // Pass the progress observer to OptimizationContext<TSolution>.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        context.Start(); // Publish the start of the run before its search steps proceed.

        TSolution current = _initialGenerator.Create(problem, context.Random); // Compute the incumbent solution once for the operations that follow.
        double currentFitness = context.Evaluate(current); // Compute the current fitness once for the operations that follow.

        StoppingDecision stop = context.EvaluateStopping(); // Check whether the current evaluation counters or state require termination.
        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        { // Take the requested termination path before starting another search step.
            return context.Complete(stop); // Finalize optimization through the shared context so its accounting is retained.
        } // Keep the early return scoped to a positive stop decision.

        LocalSearchProcedureResult initialLocalResult = _localSearch.Improve( // Keep the initial local result local to the operation that uses it below.
            ref current, // Pass the incumbent solution to Improve.
            currentFitness, // Pass the current fitness to Improve.
            context, // Pass the context carrying run state and services to Improve.
            solutionCloner, // Pass the solution snapshot policy to Improve.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
        currentFitness = initialLocalResult.Fitness; // Update the current fitness for the current search step.

        if (initialLocalResult.StoppingDecision.ShouldStop) // Use the configured stopping decision before performing more search work.
        { // Honor the current stop decision before attempting more search work.
            return context.Complete(initialLocalResult.StoppingDecision); // Finalize optimization through the shared context so its accounting is retained.
        } // Keep the termination handling within the positive stop branch.

        long acceptedLocalMoves = initialLocalResult.AcceptedMoves; // Keep the accepted local moves local to the operation that uses it below.
        int acceptedCandidates = 0; // Keep the accepted candidates local to the operation that uses it below.

        for (int iteration = 1; iteration <= parameters.MaximumIterations; iteration++) // Index this pass using the configured iteration limit as its boundary.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            TSolution candidate = solutionCloner.Clone(current); // Compute the candidate solution once for the operations that follow.
            _perturbation.Perturb(ref candidate, problem, context.Random); // Perform the perturb operation before continuing with this path.

            var state = new IteratedLocalSearchState( // Keep the state local to the operation that uses it below.
                iteration, // Capture the current iteration index in the state snapshot.
                acceptedCandidates, // Carry the computed accepted candidates into IteratedLocalSearchState.
                acceptedLocalMoves, // Carry the computed accepted local moves into IteratedLocalSearchState.
                parameters.Acceptance); // Use the configured acceptance for this operation.

            double candidateFitness = context.Evaluate(candidate, state); // Compute the proposed fitness once for the operations that follow.

            stop = context.EvaluateStopping(state); // Update the checkpoint decision for the current search step.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete(stop); // Finalize optimization through the shared context so its accounting is retained.
            } // Keep the early return scoped to a positive stop decision.

            LocalSearchProcedureResult localResult = _localSearch.Improve( // Keep the local result local to the operation that uses it below.
                ref candidate, // Pass the candidate solution to Improve.
                candidateFitness, // Pass the proposed fitness to Improve.
                context, // Pass the context carrying run state and services to Improve.
                solutionCloner, // Pass the solution snapshot policy to Improve.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
            candidateFitness = localResult.Fitness; // Update the proposed fitness for the current search step.
            acceptedLocalMoves += localResult.AcceptedMoves; // Accumulate this contribution in the accepted local moves.

            if (localResult.StoppingDecision.ShouldStop) // Propagate a stop reported by local improvement to the enclosing search.
            { // Honor the current stop decision before attempting more search work.
                return context.Complete(localResult.StoppingDecision); // Finalize optimization through the shared context so its accounting is retained.
            } // Keep the termination handling within the positive stop branch.

            if (ShouldAccept( // Use the predicate's outcome to decide whether to enter the guarded work.
                    problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                    candidateFitness, // Pass the proposed fitness to ShouldAccept.
                    currentFitness, // Pass the current fitness to ShouldAccept.
                    parameters.Acceptance)) // Use the configured acceptance for this operation.
            { // Keep the work that depends on this condition within the guarded path.
                current = candidate; // Update the incumbent solution for the current search step.
                currentFitness = candidateFitness; // Update the current fitness for the current search step.
                acceptedCandidates++; // Advance the accepted candidates after processing the current value.
            } // Rejoin the enclosing operation after handling this condition.

            state = new IteratedLocalSearchState( // Update the current algorithm state for the current search step.
                iteration, // Capture the current iteration index in the state snapshot.
                acceptedCandidates, // Carry the computed accepted candidates into IteratedLocalSearchState.
                acceptedLocalMoves, // Carry the computed accepted local moves into IteratedLocalSearchState.
                parameters.Acceptance); // Use the configured acceptance for this operation.

            stop = context.EvaluateStopping(state); // Update the checkpoint decision for the current search step.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Keep the early return scoped to a positive stop decision.
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumIlsIterations", // Supply the literal text used by Stop on this path.
                "The configured iterated-local-search cycle limit was reached."), // Supply the literal text used by Stop on this path.
            new IteratedLocalSearchState( // Construct the value consumed as input 2 to Complete.
                parameters.MaximumIterations, // Capture the configured iteration limit in the state snapshot.
                acceptedCandidates, // Carry the computed accepted candidates into IteratedLocalSearchState.
                acceptedLocalMoves, // Carry the computed accepted local moves into IteratedLocalSearchState.
                parameters.Acceptance)); // Use the configured acceptance for this operation.
    } // End the run after its result or stopping path has been resolved.

    private static bool ShouldAccept( // Expose the result of should accept through the bool contract.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double candidateFitness, // Use the proposed fitness supplied by the caller.
        double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
        NeighborhoodAcceptanceKind acceptance) // Receive the acceptance through the NeighborhoodAcceptanceKind contract.
    { // Prepare the local state needed to produce the result of ShouldAccept.
        if (double.IsNaN(candidateFitness)) // Use the predicate's outcome to decide whether to enter the guarded work.
        { // Resolve this case immediately instead of running the rest of the operation.
            return false; // Report the negative outcome for this path.
        } // Continue into the remaining work only when this early-return condition does not hold.

        return acceptance switch // Select the case or result associated with the current selector value.
        { // Choose an outcome according to the incoming mode or category.
            NeighborhoodAcceptanceKind.ImprovingOnly => // Resolve the result for this explicit selection case.
                sense.IsBetter(candidateFitness, currentFitness), // Select the case or result associated with the current selector value.
            NeighborhoodAcceptanceKind.ImprovingOrEqual => // Resolve the result for this explicit selection case.
                sense.IsBetter(candidateFitness, currentFitness) || // Allow this condition as an alternative to the preceding predicate.
                candidateFitness.Equals(currentFitness), // Allow this alternative condition to satisfy the check.
            NeighborhoodAcceptanceKind.Always => true, // Supply the result associated with this explicit selector value.
            _ => throw new ArgumentOutOfRangeException(nameof(acceptance)) // Use this fallback for modes that have no more specific branch.
        }; // Return the result of this expression to the caller.
    } // End ShouldAccept after resolving its result or failure path.
} // End the scope of the members that make up IteratedLocalSearchOptimizer.

/// <summary>Observable algorithm state supplied to custom stopping criteria during multi-start search.</summary>
public readonly record struct MultiStartLocalSearchState( // Keep the supplied values together in the MultiStartLocalSearchState record.
    int StartsCompleted, // Receive the starts completed through the int contract.
    long AcceptedLocalMoves); // Receive the accepted local moves through the long contract.

/// <summary>Observable algorithm state supplied to custom stopping criteria during ILS.</summary>
public readonly record struct IteratedLocalSearchState( // Keep the supplied values together in the IteratedLocalSearchState record.
    int IterationsCompleted, // Receive the iterations completed through the int contract.
    int AcceptedCandidates, // Receive the accepted candidates through the int contract.
    long AcceptedLocalMoves, // Receive the accepted local moves through the long contract.
    NeighborhoodAcceptanceKind Acceptance); // Receive the acceptance through the NeighborhoodAcceptanceKind contract.
