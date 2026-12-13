using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.Neighborhood; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Neighborhood namespace.

/// <summary>
/// Standalone Variable Neighborhood Descent (VND) over an ordered sequence of reusable
/// local-search procedures.
/// </summary>
public sealed class VariableNeighborhoodDescentOptimizer<TSolution> : // Keep the state and operations for VariableNeighborhoodDescentOptimizer together.
    IMetaheuristic<TSolution, VariableNeighborhoodDescentParameters> // Provide the IMetaheuristic<TSolution, VariableNeighborhoodDescentParameters> contract through this implementation.
{ // Keep the implementation and owned state for VariableNeighborhoodDescentOptimizer within this type.
    private readonly INeighborhoodSearchInitialSolutionGenerator<TSolution> _initialGenerator; // Keep the initial generator as state owned by this type.
    private readonly ILocalSearchProcedure<TSolution>[] _neighborhoods; // Keep the neighborhoods as state owned by this type.

    /// <summary>Creates a standalone Variable Neighborhood Descent optimizer.</summary>
    public VariableNeighborhoodDescentOptimizer( // Creates a standalone Variable Neighborhood Descent optimizer.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialGenerator, // Receive the initial generator through the INeighborhoodSearchInitialSolutionGenerator<TSolution> contract.
        IReadOnlyList<ILocalSearchProcedure<TSolution>> neighborhoods) // Receive the neighborhoods through the IReadOnlyList<ILocalSearchProcedure<TSolution>> contract.
    { // Establish the initial state of VariableNeighborhoodDescentOptimizer.
        _initialGenerator = // Set the initial generator for later work on this path.
            initialGenerator ?? throw new ArgumentNullException(nameof(initialGenerator)); // Compute the next initial generator from the following expression.

        ArgumentNullException.ThrowIfNull(neighborhoods); // Apply the ThrowIfNull guard before using the current inputs.

        if (neighborhoods.Count == 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "At least one local-search neighborhood is required.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(neighborhoods)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        _neighborhoods = new ILocalSearchProcedure<TSolution>[neighborhoods.Count]; // Set the neighborhoods for later work on this path.
        for (int i = 0; i < neighborhoods.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            _neighborhoods[i] = neighborhoods[i] ?? // Store this step's value in the selected entry of _neighborhoods.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Local-search neighborhoods must not contain null entries.", // Supply this fixed value at argument 1 of ArgumentException.
                    nameof(neighborhoods)); // Use the value computed by nameof as an input to ArgumentException.
        } // Finish the current indexed update before advancing i.
    } // Complete VariableNeighborhoodDescentOptimizer construction after its initialization steps.

    /// <inheritdoc />
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the descriptor through this member.
    { // Supply the configuration values before the constructed object is used.
        Id = "variable-neighborhood-descent", // Set the id for later work on this path.
        Name = "Variable Neighborhood Descent", // Set the constructed object's name before using it.
        Acronym = "VND", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
        Families = MetaheuristicFamily.TrajectoryBased | MetaheuristicFamily.LocalSearch, // Set the constructed object's families before using it.
        Mechanisms = MetaheuristicMechanism.Neighborhood | MetaheuristicMechanism.Trajectory, // Set the constructed object's mechanisms before using it.
        SearchSpaces = SearchSpaceKind.Continuous | SearchSpaceKind.Binary | SearchSpaceKind.Integer | // Set the constructed object's search spaces before using it.
                       SearchSpaceKind.Permutation | SearchSpaceKind.Combinatorial | SearchSpaceKind.Mixed, // Include this flag alongside the other capabilities described by the mask.
        IsStochastic = false, // Set the constructed object's is stochastic before using it.
        References = new[] // Set the constructed object's references before using it.
        { // List the values in the order expected by the receiving operation.
            VariableNeighborhoodSearchReferences.MladenovicHansen1997, // Set entry 0 in the ordered data supplied by this initializer.
            VariableNeighborhoodSearchReferences.HansenMladenovic2001 // Set entry 1 in the ordered data supplied by this initializer.
        } // Keep the array entries together as one ordered input.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <inheritdoc />
    public VariableNeighborhoodDescentParameters CreateDefaultParameters() => new(); // Construct the default parameters consumed by the caller.

    /// <inheritdoc />
    public OptimizationResult<TSolution> Optimize( // Run the configured search using the objective, representation, and controls provided by the caller.
        IOptimizationProblem<TSolution> problem, // Use the problem definition supplied by the caller.
        VariableNeighborhoodDescentParameters parameters, // Use the method-specific settings supplied by the caller.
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

        TSolution solution = _initialGenerator.Create(problem, context.Random); // Compute the solution representation once for the operations that follow.
        double fitness = context.Evaluate(solution); // Compute the fitness data once for the operations that follow.

        StoppingDecision stop = context.EvaluateStopping(); // Check whether the current evaluation counters or state require termination.
        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        { // Take the requested termination path before starting another search step.
            return context.Complete(stop); // Finalize optimization through the shared context so its accounting is retained.
        } // Keep the early return scoped to a positive stop decision.

        var procedure = new VariableNeighborhoodDescentProcedure<TSolution>( // Keep the procedure local to the operation that uses it below.
            _neighborhoods, // Supply _neighborhoods as input 1 to VariableNeighborhoodDescentProcedure<TSolution>.
            parameters.MaximumNeighborhoodRestarts); // Use the configured maximum neighborhood restarts for this operation.

        LocalSearchProcedureResult result = procedure.Improve( // Keep the result local to the operation that uses it below.
            ref solution, // Pass the solution representation to Improve.
            fitness, // Pass the fitness data to Improve.
            context, // Pass the context carrying run state and services to Improve.
            solutionCloner, // Pass the solution snapshot policy to Improve.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        if (result.StoppingDecision.ShouldStop) // Use the configured stopping decision before performing more search work.
        { // Honor the current stop decision before attempting more search work.
            return context.Complete(result.StoppingDecision); // Finalize optimization through the shared context so its accounting is retained.
        } // Keep the termination handling within the positive stop branch.

        if (result.IsLocalOptimum) // Use the completed condition to select whether this branch may proceed.
        { // Resolve this case immediately instead of running the rest of the operation.
            return context.Complete( // Finalize the run using the stop decision and state supplied below.
                StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                    "VariableNeighborhoodLocalOptimum", // Supply the literal text used by Stop on this path.
                    "No strict improvement remains in any configured VND neighborhood.")); // Supply the literal text used by Stop on this path.
        } // Continue into the remaining work only when this early-return condition does not hold.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumNeighborhoodRestarts", // Supply the literal text used by Stop on this path.
                "The configured VND neighborhood-restart safety cap was reached.")); // Supply the literal text used by Stop on this path.
    } // End the run after its result or stopping path has been resolved.
} // End the scope of the members that make up VariableNeighborhoodDescentOptimizer.

/// <summary>
/// Canonical basic Variable Neighborhood Search (VNS) of Mladenovic and Hansen.
/// The optimizer systematically changes the shaking neighborhood, applies a reusable
/// local-search procedure, and restarts at the first neighborhood after a strict improvement.
/// </summary>
public sealed class VariableNeighborhoodSearchOptimizer<TSolution> : // Keep the state and operations for VariableNeighborhoodSearchOptimizer together.
    IMetaheuristic<TSolution, VariableNeighborhoodSearchParameters> // Provide the IMetaheuristic<TSolution, VariableNeighborhoodSearchParameters> contract through this implementation.
{ // Keep the implementation and owned state for VariableNeighborhoodSearchOptimizer within this type.
    private readonly INeighborhoodSearchInitialSolutionGenerator<TSolution> _initialGenerator; // Keep the initial generator as state owned by this type.
    private readonly ISolutionPerturbation<TSolution>[] _shakingNeighborhoods; // Keep the shaking neighborhoods as state owned by this type.
    private readonly ILocalSearchProcedure<TSolution> _localSearch; // Keep the local search as state owned by this type.

    /// <summary>Creates a canonical basic Variable Neighborhood Search composition.</summary>
    public VariableNeighborhoodSearchOptimizer( // Creates a canonical basic Variable Neighborhood Search composition.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialGenerator, // Receive the initial generator through the INeighborhoodSearchInitialSolutionGenerator<TSolution> contract.
        IReadOnlyList<ISolutionPerturbation<TSolution>> shakingNeighborhoods, // Receive the shaking neighborhoods through the IReadOnlyList<ISolutionPerturbation<TSolution>> contract.
        ILocalSearchProcedure<TSolution> localSearch) // Receive the local search through the ILocalSearchProcedure<TSolution> contract.
    { // Establish the initial state of VariableNeighborhoodSearchOptimizer.
        _initialGenerator = // Set the initial generator for later work on this path.
            initialGenerator ?? throw new ArgumentNullException(nameof(initialGenerator)); // Compute the next initial generator from the following expression.
        _localSearch = // Set the local search for later work on this path.
            localSearch ?? throw new ArgumentNullException(nameof(localSearch)); // Compute the next local search from the following expression.

        ArgumentNullException.ThrowIfNull(shakingNeighborhoods); // Apply the ThrowIfNull guard before using the current inputs.

        if (shakingNeighborhoods.Count == 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "At least one shaking neighborhood is required.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(shakingNeighborhoods)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        _shakingNeighborhoods = // Set the shaking neighborhoods for later work on this path.
            new ISolutionPerturbation<TSolution>[shakingNeighborhoods.Count]; // Use this value for the shaking neighborhoods update.

        for (int i = 0; i < shakingNeighborhoods.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            _shakingNeighborhoods[i] = shakingNeighborhoods[i] ?? // Store this step's value in the selected entry of _shakingNeighborhoods.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Shaking neighborhoods must not contain null entries.", // Supply this fixed value at argument 1 of ArgumentException.
                    nameof(shakingNeighborhoods)); // Use the value computed by nameof as an input to ArgumentException.
        } // Finish the current indexed update before advancing i.
    } // Complete VariableNeighborhoodSearchOptimizer construction after its initialization steps.

    /// <inheritdoc />
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the descriptor through this member.
    { // Supply the configuration values before the constructed object is used.
        Id = "variable-neighborhood-search-mladenovic-hansen", // Set the id for later work on this path.
        Name = "Variable Neighborhood Search - Mladenovic-Hansen", // Set the constructed object's name before using it.
        Acronym = "VNS", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
        Families = MetaheuristicFamily.TrajectoryBased | MetaheuristicFamily.LocalSearch, // Set the constructed object's families before using it.
        Mechanisms = MetaheuristicMechanism.Neighborhood | MetaheuristicMechanism.Trajectory, // Set the constructed object's mechanisms before using it.
        SearchSpaces = SearchSpaceKind.Continuous | SearchSpaceKind.Binary | SearchSpaceKind.Integer | // Set the constructed object's search spaces before using it.
                       SearchSpaceKind.Permutation | SearchSpaceKind.Combinatorial | SearchSpaceKind.Mixed, // Include this flag alongside the other capabilities described by the mask.
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = new[] // Set the constructed object's references before using it.
        { // List the values in the order expected by the receiving operation.
            VariableNeighborhoodSearchReferences.MladenovicHansen1997, // Set entry 0 in the ordered data supplied by this initializer.
            VariableNeighborhoodSearchReferences.HansenMladenovic2001 // Set entry 1 in the ordered data supplied by this initializer.
        } // Keep the array entries together as one ordered input.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <inheritdoc />
    public VariableNeighborhoodSearchParameters CreateDefaultParameters() => new(); // Construct the default parameters consumed by the caller.

    /// <inheritdoc />
    public OptimizationResult<TSolution> Optimize( // Run the configured search using the objective, representation, and controls provided by the caller.
        IOptimizationProblem<TSolution> problem, // Use the problem definition supplied by the caller.
        VariableNeighborhoodSearchParameters parameters, // Use the method-specific settings supplied by the caller.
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

        int acceptedCandidates = 0; // Keep the accepted candidates local to the operation that uses it below.
        long acceptedLocalMoves = 0; // Keep the accepted local moves local to the operation that uses it below.

        for (int cycle = 1; cycle <= parameters.MaximumCycles; cycle++) // Process the indexed range using cycle to select the current entry.
        { // Process the current item selected by the cycle index.
            int neighborhoodIndex = 0; // Record the neighborhood index for later lookup or update.

            while (neighborhoodIndex < _shakingNeighborhoods.Length) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                var state = new VariableNeighborhoodSearchState( // Keep the state local to the operation that uses it below.
                    CyclesCompleted: cycle - 1, // Set the cycles completed input explicitly for VariableNeighborhoodSearchState.
                    NeighborhoodIndex: neighborhoodIndex + 1, // Set the neighborhood index input explicitly for VariableNeighborhoodSearchState.
                    NeighborhoodCount: _shakingNeighborhoods.Length, // Set the neighborhood count input explicitly for VariableNeighborhoodSearchState.
                    AcceptedCandidates: acceptedCandidates, // Set the accepted candidates input explicitly for VariableNeighborhoodSearchState.
                    AcceptedLocalMoves: acceptedLocalMoves); // Set the accepted local moves input explicitly for VariableNeighborhoodSearchState.

                TSolution candidate = solutionCloner.Clone(current); // Compute the candidate solution once for the operations that follow.

                _shakingNeighborhoods[neighborhoodIndex].Perturb( // Perform the perturb operation before continuing with this path.
                    ref candidate, // Pass the candidate solution to Perturb.
                    problem, // Pass the problem definition to Perturb.
                    context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

                double candidateFitness = context.Evaluate(candidate, state); // Compute the proposed fitness once for the operations that follow.

                stop = context.EvaluateStopping(state); // Update the checkpoint decision for the current search step.
                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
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

                if (problem.Sense.IsBetter(candidateFitness, currentFitness)) // Use the predicate's outcome to decide whether to enter the guarded work.
                { // Enter the replacement path only for a better objective under the configured sense.
                    current = candidate; // Update the incumbent solution for the current search step.
                    currentFitness = candidateFitness; // Update the current fitness for the current search step.
                    acceptedCandidates++; // Advance the accepted candidates after processing the current value.
                    neighborhoodIndex = 0; // Set the neighborhood index for later work on this path.
                } // Keep the improvement update within the successful comparison branch.
                else // Select the alternative path when the preceding guard does not hold.
                { // Handle the complementary case after the preceding condition failed.
                    neighborhoodIndex++; // Advance the neighborhood index before processing the next candidate.
                } // Finish the alternative path before continuing.

                state = new VariableNeighborhoodSearchState( // Update the current algorithm state for the current search step.
                    CyclesCompleted: cycle - 1, // Set the cycles completed input explicitly for VariableNeighborhoodSearchState.
                    NeighborhoodIndex: // Set the neighborhood index input explicitly for VariableNeighborhoodSearchState.
                        Math.Min(neighborhoodIndex + 1, _shakingNeighborhoods.Length), // Resolve the extremum of the supplied values before using it below.
                    NeighborhoodCount: _shakingNeighborhoods.Length, // Set the neighborhood count input explicitly for VariableNeighborhoodSearchState.
                    AcceptedCandidates: acceptedCandidates, // Set the accepted candidates input explicitly for VariableNeighborhoodSearchState.
                    AcceptedLocalMoves: acceptedLocalMoves); // Set the accepted local moves input explicitly for VariableNeighborhoodSearchState.

                stop = context.EvaluateStopping(state); // Update the checkpoint decision for the current search step.
                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
                } // Keep the early return scoped to a positive stop decision.
            } // Return to the condition before attempting another pass.
        } // Finish the current indexed update before advancing cycle.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumVnsCycles", // Supply the literal text used by Stop on this path.
                "The configured Variable Neighborhood Search cycle limit was reached."), // Supply the literal text used by Stop on this path.
            new VariableNeighborhoodSearchState( // Construct the value consumed as input 2 to Complete.
                CyclesCompleted: parameters.MaximumCycles, // Use the configured maximum cycles for this operation.
                NeighborhoodIndex: _shakingNeighborhoods.Length, // Set the neighborhood index input explicitly for VariableNeighborhoodSearchState.
                NeighborhoodCount: _shakingNeighborhoods.Length, // Set the neighborhood count input explicitly for VariableNeighborhoodSearchState.
                AcceptedCandidates: acceptedCandidates, // Set the accepted candidates input explicitly for VariableNeighborhoodSearchState.
                AcceptedLocalMoves: acceptedLocalMoves)); // Set the accepted local moves input explicitly for VariableNeighborhoodSearchState.
    } // End the run after its result or stopping path has been resolved.
} // End the scope of the members that make up VariableNeighborhoodSearchOptimizer.

/// <summary>Observable state supplied to stopping criteria during Variable Neighborhood Search.</summary>
public readonly record struct VariableNeighborhoodSearchState( // Keep the supplied values together in the VariableNeighborhoodSearchState record.
    int CyclesCompleted, // Receive the cycles completed through the int contract.
    int NeighborhoodIndex, // Use the caller's neighborhood index to scope this operation.
    int NeighborhoodCount, // Use the caller's neighborhood count to scope this operation.
    int AcceptedCandidates, // Receive the accepted candidates through the int contract.
    long AcceptedLocalMoves); // Receive the accepted local moves through the long contract.
