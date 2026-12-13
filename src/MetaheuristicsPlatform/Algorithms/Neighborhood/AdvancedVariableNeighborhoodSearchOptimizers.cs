using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.Neighborhood; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Neighborhood namespace.

/// <summary>
/// Reduced Variable Neighborhood Search (RVNS): shaking plus neighborhood change,
/// deliberately omitting the local-improvement phase.
/// </summary>
public sealed class ReducedVariableNeighborhoodSearchOptimizer<TSolution> : // Keep the state and operations for ReducedVariableNeighborhoodSearchOptimizer together.
    IMetaheuristic<TSolution, ReducedVariableNeighborhoodSearchParameters> // Provide the IMetaheuristic<TSolution, ReducedVariableNeighborhoodSearchParameters> contract through this implementation.
{ // Keep the implementation and owned state for ReducedVariableNeighborhoodSearchOptimizer within this type.
    private readonly INeighborhoodSearchInitialSolutionGenerator<TSolution> _initialGenerator; // Keep the initial generator as state owned by this type.
    private readonly ISolutionPerturbation<TSolution>[] _shakingNeighborhoods; // Keep the shaking neighborhoods as state owned by this type.

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initialGenerator">Generator that supplies the initial solution for a run.</param>
    /// <param name="shakingNeighborhoods">Neighborhoods available to the shaking phase.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public ReducedVariableNeighborhoodSearchOptimizer( // Creates the optimizer with the components it will use to execute a run.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialGenerator, // Generator that supplies the initial solution for a run.
        IReadOnlyList<ISolutionPerturbation<TSolution>> shakingNeighborhoods) // Neighborhoods available to the shaking phase.
    { // Establish the initial state of ReducedVariableNeighborhoodSearchOptimizer.
        _initialGenerator = // Set the initial generator for later work on this path.
            initialGenerator ?? throw new ArgumentNullException(nameof(initialGenerator)); // Compute the next initial generator from the following expression.
        _shakingNeighborhoods = CopyShakingNeighborhoods(shakingNeighborhoods); // Replace the shaking neighborhoods with the value returned by CopyShakingNeighborhoods.
    } // Complete ReducedVariableNeighborhoodSearchOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = "reduced-variable-neighborhood-search", // Set the id for later work on this path.
        Name = "Reduced Variable Neighborhood Search", // Set the constructed object's name before using it.
        Acronym = "RVNS", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
        Families = MetaheuristicFamily.TrajectoryBased | MetaheuristicFamily.LocalSearch, // Set the constructed object's families before using it.
        Mechanisms = MetaheuristicMechanism.Neighborhood | MetaheuristicMechanism.Trajectory, // Set the constructed object's mechanisms before using it.
        SearchSpaces = SearchSpaceKind.Continuous | SearchSpaceKind.Binary | // Set the constructed object's search spaces before using it.
                       SearchSpaceKind.Integer | SearchSpaceKind.Permutation | // Include this representation in the descriptor's supported-space mask.
                       SearchSpaceKind.Combinatorial | SearchSpaceKind.Mixed, // Include this flag alongside the other capabilities described by the mask.
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = new[] // Set the constructed object's references before using it.
        { // List the values in the order expected by the receiving operation.
            VariableNeighborhoodSearchReferences.MladenovicHansen1997, // Set entry 0 in the ordered data supplied by this initializer.
            VariableNeighborhoodSearchReferences.HansenMladenovic2001, // Set entry 1 in the ordered data supplied by this initializer.
            AdvancedVariableNeighborhoodSearchReferences.HansenMladenovicTodosijevicHanafi2017 // Set entry 2 in the ordered data supplied by this initializer.
        } // Keep the array entries together as one ordered input.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public ReducedVariableNeighborhoodSearchParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        ReducedVariableNeighborhoodSearchParameters parameters, // Algorithm-specific configuration for this run.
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

        var context = new OptimizationContext<TSolution>( // Keep the context local to the operation that uses it below.
            Descriptor, problem, solutionCloner, stoppingCriterion, // Supply Descriptor as input 1 to OptimizationContext<TSolution>.
            options, callback, cancellationToken); // Pass the configured execution controls to OptimizationContext<TSolution>.

        context.Start(); // Publish the start of the run before its search steps proceed.

        TSolution current = _initialGenerator.Create(problem, context.Random); // Compute the incumbent solution once for the operations that follow.
        double currentFitness = context.Evaluate(current); // Compute the current fitness once for the operations that follow.

        StoppingDecision stop = context.EvaluateStopping(); // Check whether the current evaluation counters or state require termination.
        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        { // Take the requested termination path before starting another search step.
            return context.Complete(stop); // Finalize optimization through the shared context so its accounting is retained.
        } // Keep the early return scoped to a positive stop decision.

        int acceptedCandidates = 0; // Keep the accepted candidates local to the operation that uses it below.

        for (int cycle = 1; cycle <= parameters.MaximumCycles; cycle++) // Process the indexed range using cycle to select the current entry.
        { // Process the current item selected by the cycle index.
            int neighborhoodIndex = 0; // Record the neighborhood index for later lookup or update.

            while (neighborhoodIndex < _shakingNeighborhoods.Length) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                AdvancedVariableNeighborhoodSearchState state = CreateState( // Compute the current algorithm state once for the operations that follow.
                    "RVNS", cycle - 1, neighborhoodIndex, // Supply the literal text used by CreateState on this path.
                    _shakingNeighborhoods.Length, acceptedCandidates, 0, 0); // Use _shakingNeighborhoods's length as an input to CreateState.

                TSolution candidate = solutionCloner.Clone(current); // Compute the candidate solution once for the operations that follow.
                _shakingNeighborhoods[neighborhoodIndex].Perturb( // Perform the perturb operation before continuing with this path.
                    ref candidate, problem, context.Random); // Pass the candidate solution to Perturb.

                double candidateFitness = context.Evaluate(candidate, state); // Compute the proposed fitness once for the operations that follow.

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

                state = CreateState( // Update the current algorithm state for the current search step.
                    "RVNS", cycle - 1, neighborhoodIndex, // Supply the literal text used by CreateState on this path.
                    _shakingNeighborhoods.Length, acceptedCandidates, 0, 0); // Use _shakingNeighborhoods's length as an input to CreateState.

                // RVNS has no inner local-search moves, so one shaking decision is
                // the natural common iteration unit for callbacks/iteration stops.
                context.CompleteIteration(currentFitness, state); // Perform the complete iteration operation before continuing with this path.

                stop = context.EvaluateStopping(state); // Update the checkpoint decision for the current search step.
                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
                } // Keep the early return scoped to a positive stop decision.
            } // Return to the condition before attempting another pass.
        } // Finish the current indexed update before advancing cycle.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumReducedVnsCycles", // Supply the literal text used by Stop on this path.
                "The configured Reduced VNS cycle limit was reached."), // Supply the literal text used by Stop on this path.
            CreateState( // Use the value computed by CreateState as an input to Complete.
                "RVNS", parameters.MaximumCycles, _shakingNeighborhoods.Length, // Supply the literal text used by CreateState on this path.
                _shakingNeighborhoods.Length, acceptedCandidates, 0, 0)); // Use _shakingNeighborhoods's length as an input to CreateState.
    } // End the run after its result or stopping path has been resolved.

    private static ISolutionPerturbation<TSolution>[] CopyShakingNeighborhoods( // Expose the result of copy shaking neighborhoods through the ISolutionPerturbation<TSolution>[] contract.
        IReadOnlyList<ISolutionPerturbation<TSolution>> shakingNeighborhoods) // Receive the shaking neighborhoods through the IReadOnlyList<ISolutionPerturbation<TSolution>> contract.
    { // Perform this transfer without exposing intermediate buffer state.
        ArgumentNullException.ThrowIfNull(shakingNeighborhoods); // Apply the ThrowIfNull guard before using the current inputs.

        if (shakingNeighborhoods.Count == 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "At least one shaking neighborhood is required.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(shakingNeighborhoods)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        var copy = // Keep the copy local to the operation that uses it below.
            new ISolutionPerturbation<TSolution>[shakingNeighborhoods.Count]; // Reserve the ordered storage for copy before its entries are used.

        for (int i = 0; i < shakingNeighborhoods.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            copy[i] = shakingNeighborhoods[i] ?? // Store this step's value in the selected entry of copy.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Shaking neighborhoods must not contain null entries.", // Supply this fixed value at argument 1 of ArgumentException.
                    nameof(shakingNeighborhoods)); // Use the value computed by nameof as an input to ArgumentException.
        } // Finish the current indexed update before advancing i.

        return copy; // Pass the resulting copy back to the caller.
    } // Finish the transfer before its destination is used by subsequent operations.

    private static AdvancedVariableNeighborhoodSearchState CreateState( // Construct the state consumed by the caller.
        string variant, // Receive the variant through the string contract.
        int cyclesCompleted, // Receive the cycles completed through the int contract.
        int neighborhoodIndex, // Use the caller's neighborhood index to scope this operation.
        int neighborhoodCount, // Use the caller's neighborhood count to scope this operation.
        int acceptedCandidates, // Receive the accepted candidates through the int contract.
        long acceptedLocalMoves, // Receive the accepted local moves through the long contract.
        int skewedAcceptances) => // Receive the skewed acceptances through the int contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            variant, // Supply variant as input 1 to the enclosing constructor.
            cyclesCompleted, // Supply cyclesCompleted as input 2 to the enclosing constructor.
            Math.Min(neighborhoodIndex + 1, neighborhoodCount), // Use the value computed by Min as argument 3.
            neighborhoodCount, // Use the current neighborhood count for the target-typed constructor.
            acceptedCandidates, // Supply acceptedCandidates as input 5 to the enclosing constructor.
            acceptedLocalMoves, // Supply acceptedLocalMoves as input 6 to the enclosing constructor.
            skewedAcceptances); // Supply skewedAcceptances as input 7 to the enclosing constructor.
} // End the scope of the members that make up ReducedVariableNeighborhoodSearchOptimizer.

/// <summary>
/// General Variable Neighborhood Search (GVNS): VNS shaking followed by reusable VND.
/// </summary>
public sealed class GeneralVariableNeighborhoodSearchOptimizer<TSolution> : // Keep the state and operations for GeneralVariableNeighborhoodSearchOptimizer together.
    IMetaheuristic<TSolution, GeneralVariableNeighborhoodSearchParameters> // Provide the IMetaheuristic<TSolution, GeneralVariableNeighborhoodSearchParameters> contract through this implementation.
{ // Keep the implementation and owned state for GeneralVariableNeighborhoodSearchOptimizer within this type.
    private readonly INeighborhoodSearchInitialSolutionGenerator<TSolution> _initialGenerator; // Keep the initial generator as state owned by this type.
    private readonly ISolutionPerturbation<TSolution>[] _shakingNeighborhoods; // Keep the shaking neighborhoods as state owned by this type.
    private readonly ILocalSearchProcedure<TSolution>[] _localSearchNeighborhoods; // Keep the local search neighborhoods as state owned by this type.

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initialGenerator">Generator that supplies the initial solution for a run.</param>
    /// <param name="shakingNeighborhoods">Neighborhoods available to the shaking phase.</param>
    /// <param name="localSearchNeighborhoods">Neighborhoods available to the local search phase.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public GeneralVariableNeighborhoodSearchOptimizer( // Creates the optimizer with the components it will use to execute a run.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialGenerator, // Generator that supplies the initial solution for a run.
        IReadOnlyList<ISolutionPerturbation<TSolution>> shakingNeighborhoods, // Neighborhoods available to the shaking phase.
        IReadOnlyList<ILocalSearchProcedure<TSolution>> localSearchNeighborhoods) // Neighborhoods available to the local search phase.
    { // Establish the initial state of GeneralVariableNeighborhoodSearchOptimizer.
        _initialGenerator = // Set the initial generator for later work on this path.
            initialGenerator ?? throw new ArgumentNullException(nameof(initialGenerator)); // Compute the next initial generator from the following expression.
        _shakingNeighborhoods = CopyShakingNeighborhoods(shakingNeighborhoods); // Replace the shaking neighborhoods with the value returned by CopyShakingNeighborhoods.

        ArgumentNullException.ThrowIfNull(localSearchNeighborhoods); // Apply the ThrowIfNull guard before using the current inputs.

        if (localSearchNeighborhoods.Count == 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "At least one VND local-search neighborhood is required.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(localSearchNeighborhoods)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        _localSearchNeighborhoods = // Set the local search neighborhoods for later work on this path.
            new ILocalSearchProcedure<TSolution>[localSearchNeighborhoods.Count]; // Use this value for the local search neighborhoods update.

        for (int i = 0; i < localSearchNeighborhoods.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            _localSearchNeighborhoods[i] = localSearchNeighborhoods[i] ?? // Store this step's value in the selected entry of _localSearchNeighborhoods.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "VND local-search neighborhoods must not contain null entries.", // Supply this fixed value at argument 1 of ArgumentException.
                    nameof(localSearchNeighborhoods)); // Use the value computed by nameof as an input to ArgumentException.
        } // Finish the current indexed update before advancing i.
    } // Complete GeneralVariableNeighborhoodSearchOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = "general-variable-neighborhood-search", // Set the id for later work on this path.
        Name = "General Variable Neighborhood Search", // Set the constructed object's name before using it.
        Acronym = "GVNS", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
        Families = MetaheuristicFamily.TrajectoryBased | MetaheuristicFamily.LocalSearch, // Set the constructed object's families before using it.
        Mechanisms = MetaheuristicMechanism.Neighborhood | MetaheuristicMechanism.Trajectory, // Set the constructed object's mechanisms before using it.
        SearchSpaces = SearchSpaceKind.Continuous | SearchSpaceKind.Binary | // Set the constructed object's search spaces before using it.
                       SearchSpaceKind.Integer | SearchSpaceKind.Permutation | // Include this representation in the descriptor's supported-space mask.
                       SearchSpaceKind.Combinatorial | SearchSpaceKind.Mixed, // Include this flag alongside the other capabilities described by the mask.
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = new[] // Set the constructed object's references before using it.
        { // List the values in the order expected by the receiving operation.
            VariableNeighborhoodSearchReferences.HansenMladenovic2001, // Set entry 0 in the ordered data supplied by this initializer.
            AdvancedVariableNeighborhoodSearchReferences.HansenMladenovicTodosijevicHanafi2017 // Set entry 1 in the ordered data supplied by this initializer.
        } // Keep the array entries together as one ordered input.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public GeneralVariableNeighborhoodSearchParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        GeneralVariableNeighborhoodSearchParameters parameters, // Algorithm-specific configuration for this run.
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

        var context = new OptimizationContext<TSolution>( // Keep the context local to the operation that uses it below.
            Descriptor, problem, solutionCloner, stoppingCriterion, // Supply Descriptor as input 1 to OptimizationContext<TSolution>.
            options, callback, cancellationToken); // Pass the configured execution controls to OptimizationContext<TSolution>.

        context.Start(); // Publish the start of the run before its search steps proceed.

        TSolution current = _initialGenerator.Create(problem, context.Random); // Compute the incumbent solution once for the operations that follow.
        double currentFitness = context.Evaluate(current); // Compute the current fitness once for the operations that follow.

        StoppingDecision stop = context.EvaluateStopping(); // Check whether the current evaluation counters or state require termination.
        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        { // Take the requested termination path before starting another search step.
            return context.Complete(stop); // Finalize optimization through the shared context so its accounting is retained.
        } // Keep the early return scoped to a positive stop decision.

        var vnd = new VariableNeighborhoodDescentProcedure<TSolution>( // Keep the vnd local to the operation that uses it below.
            _localSearchNeighborhoods, // Supply _localSearchNeighborhoods as input 1 to VariableNeighborhoodDescentProcedure<TSolution>.
            parameters.MaximumNeighborhoodRestarts); // Use the configured maximum neighborhood restarts for this operation.

        int acceptedCandidates = 0; // Keep the accepted candidates local to the operation that uses it below.
        long acceptedLocalMoves = 0; // Keep the accepted local moves local to the operation that uses it below.

        for (int cycle = 1; cycle <= parameters.MaximumCycles; cycle++) // Process the indexed range using cycle to select the current entry.
        { // Process the current item selected by the cycle index.
            int neighborhoodIndex = 0; // Record the neighborhood index for later lookup or update.

            while (neighborhoodIndex < _shakingNeighborhoods.Length) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                AdvancedVariableNeighborhoodSearchState state = CreateState( // Compute the current algorithm state once for the operations that follow.
                    "GVNS", cycle - 1, neighborhoodIndex, // Supply the literal text used by CreateState on this path.
                    _shakingNeighborhoods.Length, // Use _shakingNeighborhoods's length as an input to CreateState.
                    acceptedCandidates, acceptedLocalMoves, 0); // Carry the computed accepted candidates into CreateState.

                TSolution candidate = solutionCloner.Clone(current); // Compute the candidate solution once for the operations that follow.
                _shakingNeighborhoods[neighborhoodIndex].Perturb( // Perform the perturb operation before continuing with this path.
                    ref candidate, problem, context.Random); // Pass the candidate solution to Perturb.

                double candidateFitness = context.Evaluate(candidate, state); // Compute the proposed fitness once for the operations that follow.

                stop = context.EvaluateStopping(state); // Update the checkpoint decision for the current search step.
                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
                } // Keep the early return scoped to a positive stop decision.

                LocalSearchProcedureResult localResult = vnd.Improve( // Keep the local result local to the operation that uses it below.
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

                state = CreateState( // Update the current algorithm state for the current search step.
                    "GVNS", cycle - 1, neighborhoodIndex, // Supply the literal text used by CreateState on this path.
                    _shakingNeighborhoods.Length, // Use _shakingNeighborhoods's length as an input to CreateState.
                    acceptedCandidates, acceptedLocalMoves, 0); // Carry the computed accepted candidates into CreateState.

                stop = context.EvaluateStopping(state); // Update the checkpoint decision for the current search step.
                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
                } // Keep the early return scoped to a positive stop decision.
            } // Return to the condition before attempting another pass.
        } // Finish the current indexed update before advancing cycle.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumGeneralVnsCycles", // Supply the literal text used by Stop on this path.
                "The configured General VNS cycle limit was reached."), // Supply the literal text used by Stop on this path.
            CreateState( // Use the value computed by CreateState as an input to Complete.
                "GVNS", parameters.MaximumCycles, _shakingNeighborhoods.Length, // Supply the literal text used by CreateState on this path.
                _shakingNeighborhoods.Length, // Use _shakingNeighborhoods's length as an input to CreateState.
                acceptedCandidates, acceptedLocalMoves, 0)); // Carry the computed accepted candidates into CreateState.
    } // End the run after its result or stopping path has been resolved.

    private static ISolutionPerturbation<TSolution>[] CopyShakingNeighborhoods( // Expose the result of copy shaking neighborhoods through the ISolutionPerturbation<TSolution>[] contract.
        IReadOnlyList<ISolutionPerturbation<TSolution>> shakingNeighborhoods) // Receive the shaking neighborhoods through the IReadOnlyList<ISolutionPerturbation<TSolution>> contract.
    { // Perform this transfer without exposing intermediate buffer state.
        ArgumentNullException.ThrowIfNull(shakingNeighborhoods); // Apply the ThrowIfNull guard before using the current inputs.

        if (shakingNeighborhoods.Count == 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "At least one shaking neighborhood is required.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(shakingNeighborhoods)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        var copy = // Keep the copy local to the operation that uses it below.
            new ISolutionPerturbation<TSolution>[shakingNeighborhoods.Count]; // Reserve the ordered storage for copy before its entries are used.

        for (int i = 0; i < shakingNeighborhoods.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            copy[i] = shakingNeighborhoods[i] ?? // Store this step's value in the selected entry of copy.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Shaking neighborhoods must not contain null entries.", // Supply this fixed value at argument 1 of ArgumentException.
                    nameof(shakingNeighborhoods)); // Use the value computed by nameof as an input to ArgumentException.
        } // Finish the current indexed update before advancing i.

        return copy; // Pass the resulting copy back to the caller.
    } // Finish the transfer before its destination is used by subsequent operations.

    private static AdvancedVariableNeighborhoodSearchState CreateState( // Construct the state consumed by the caller.
        string variant, // Receive the variant through the string contract.
        int cyclesCompleted, // Receive the cycles completed through the int contract.
        int neighborhoodIndex, // Use the caller's neighborhood index to scope this operation.
        int neighborhoodCount, // Use the caller's neighborhood count to scope this operation.
        int acceptedCandidates, // Receive the accepted candidates through the int contract.
        long acceptedLocalMoves, // Receive the accepted local moves through the long contract.
        int skewedAcceptances) => // Receive the skewed acceptances through the int contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            variant, // Supply variant as input 1 to the enclosing constructor.
            cyclesCompleted, // Supply cyclesCompleted as input 2 to the enclosing constructor.
            Math.Min(neighborhoodIndex + 1, neighborhoodCount), // Use the value computed by Min as argument 3.
            neighborhoodCount, // Use the current neighborhood count for the target-typed constructor.
            acceptedCandidates, // Supply acceptedCandidates as input 5 to the enclosing constructor.
            acceptedLocalMoves, // Supply acceptedLocalMoves as input 6 to the enclosing constructor.
            skewedAcceptances); // Supply skewedAcceptances as input 7 to the enclosing constructor.
} // End the scope of the members that make up GeneralVariableNeighborhoodSearchOptimizer.

/// <summary>
/// Skewed Variable Neighborhood Search (SVNS): permits sufficiently distant
/// recentering while the common context independently protects best-so-far.
/// </summary>
public sealed class SkewedVariableNeighborhoodSearchOptimizer<TSolution> : // Keep the state and operations for SkewedVariableNeighborhoodSearchOptimizer together.
    IMetaheuristic<TSolution, SkewedVariableNeighborhoodSearchParameters> // Provide the IMetaheuristic<TSolution, SkewedVariableNeighborhoodSearchParameters> contract through this implementation.
{ // Keep the implementation and owned state for SkewedVariableNeighborhoodSearchOptimizer within this type.
    private readonly INeighborhoodSearchInitialSolutionGenerator<TSolution> _initialGenerator; // Keep the initial generator as state owned by this type.
    private readonly ISolutionPerturbation<TSolution>[] _shakingNeighborhoods; // Keep the shaking neighborhoods as state owned by this type.
    private readonly ILocalSearchProcedure<TSolution> _localSearch; // Keep the local search as state owned by this type.
    private readonly ISolutionDistance<TSolution> _distance; // Keep the distance as state owned by this type.

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initialGenerator">Generator that supplies the initial solution for a run.</param>
    /// <param name="shakingNeighborhoods">Neighborhoods available to the shaking phase.</param>
    /// <param name="localSearch">Local improvement procedure used by the search.</param>
    /// <param name="distance">Distance function or component used to compare solutions.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public SkewedVariableNeighborhoodSearchOptimizer( // Creates the optimizer with the components it will use to execute a run.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialGenerator, // Generator that supplies the initial solution for a run.
        IReadOnlyList<ISolutionPerturbation<TSolution>> shakingNeighborhoods, // Neighborhoods available to the shaking phase.
        ILocalSearchProcedure<TSolution> localSearch, // Local improvement procedure used by the search.
        ISolutionDistance<TSolution> distance) // Distance function or component used to compare solutions.
    { // Establish the initial state of SkewedVariableNeighborhoodSearchOptimizer.
        _initialGenerator = // Set the initial generator for later work on this path.
            initialGenerator ?? throw new ArgumentNullException(nameof(initialGenerator)); // Compute the next initial generator from the following expression.
        _localSearch = // Set the local search for later work on this path.
            localSearch ?? throw new ArgumentNullException(nameof(localSearch)); // Compute the next local search from the following expression.
        _distance = // Update the computed distance for the current search step.
            distance ?? throw new ArgumentNullException(nameof(distance)); // Compute the next distance from the following expression.
        _shakingNeighborhoods = CopyShakingNeighborhoods(shakingNeighborhoods); // Replace the shaking neighborhoods with the value returned by CopyShakingNeighborhoods.
    } // Complete SkewedVariableNeighborhoodSearchOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = "skewed-variable-neighborhood-search-hansen-mladenovic-2001", // Set the id for later work on this path.
        Name = "Skewed Variable Neighborhood Search - Hansen-Mladenovic", // Set the constructed object's name before using it.
        Acronym = "SVNS", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
        Families = MetaheuristicFamily.TrajectoryBased | MetaheuristicFamily.LocalSearch, // Set the constructed object's families before using it.
        Mechanisms = MetaheuristicMechanism.Neighborhood | MetaheuristicMechanism.Trajectory, // Set the constructed object's mechanisms before using it.
        SearchSpaces = SearchSpaceKind.Continuous | SearchSpaceKind.Binary | // Set the constructed object's search spaces before using it.
                       SearchSpaceKind.Integer | SearchSpaceKind.Permutation | // Include this representation in the descriptor's supported-space mask.
                       SearchSpaceKind.Combinatorial | SearchSpaceKind.Mixed, // Include this flag alongside the other capabilities described by the mask.
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = new[] // Set the constructed object's references before using it.
        { // List the values in the order expected by the receiving operation.
            VariableNeighborhoodSearchReferences.HansenMladenovic2001, // Set entry 0 in the ordered data supplied by this initializer.
            AdvancedVariableNeighborhoodSearchReferences.HansenMladenovicTodosijevicHanafi2017 // Set entry 1 in the ordered data supplied by this initializer.
        } // Keep the array entries together as one ordered input.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public SkewedVariableNeighborhoodSearchParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        SkewedVariableNeighborhoodSearchParameters parameters, // Algorithm-specific configuration for this run.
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

        var context = new OptimizationContext<TSolution>( // Keep the context local to the operation that uses it below.
            Descriptor, problem, solutionCloner, stoppingCriterion, // Supply Descriptor as input 1 to OptimizationContext<TSolution>.
            options, callback, cancellationToken); // Pass the configured execution controls to OptimizationContext<TSolution>.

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
        int skewedAcceptances = 0; // Keep the skewed acceptances local to the operation that uses it below.

        for (int cycle = 1; cycle <= parameters.MaximumCycles; cycle++) // Process the indexed range using cycle to select the current entry.
        { // Process the current item selected by the cycle index.
            int neighborhoodIndex = 0; // Record the neighborhood index for later lookup or update.

            while (neighborhoodIndex < _shakingNeighborhoods.Length) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                AdvancedVariableNeighborhoodSearchState state = CreateState( // Compute the current algorithm state once for the operations that follow.
                    "SVNS", cycle - 1, neighborhoodIndex, // Supply the literal text used by CreateState on this path.
                    _shakingNeighborhoods.Length, // Use _shakingNeighborhoods's length as an input to CreateState.
                    acceptedCandidates, acceptedLocalMoves, skewedAcceptances); // Carry the computed accepted candidates into CreateState.

                TSolution candidate = solutionCloner.Clone(current); // Compute the candidate solution once for the operations that follow.
                _shakingNeighborhoods[neighborhoodIndex].Perturb( // Perform the perturb operation before continuing with this path.
                    ref candidate, problem, context.Random); // Pass the candidate solution to Perturb.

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

                bool accept = // Keep the accept local to the operation that uses it below.
                    problem.Sense.IsBetter(candidateFitness, currentFitness); // Use the result of IsBetter as the accept for subsequent work.

                if (!accept) // Handle the case rejected by the predicate.
                { // Keep the work that depends on this condition within the guarded path.
                    double distance = // Compute the computed distance once for the operations that follow.
                        _distance.Distance(in current, in candidate); // Compute the computed distance using the operation and inputs below.

                    if (!double.IsFinite(distance) || distance < 0.0) // Reject the invalid input or state before the remaining operation can use it.
                    { // Reject values that fail the numeric validity check before further arithmetic.
                        throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                            "SVNS solution distance must be finite and non-negative."); // Supply this fixed value at argument 1 of InvalidOperationException.
                    } // Keep the validation failure inside the guard condition.

                    double skewedCandidate = // Keep the skewed candidate local to the operation that uses it below.
                        problem.Sense == OptimizationSense.Minimize // Resolve skewed candidate using the condition that selects the appropriate value.
                            ? candidateFitness - parameters.Alpha * distance // Use this value when the preceding condition holds.
                            : candidateFitness + parameters.Alpha * distance; // Use this alternative when the preceding condition fails.

                    accept = // Replace the accept with the value returned by IsBetter.
                        problem.Sense.IsBetter(skewedCandidate, currentFitness); // Use the result of IsBetter to refresh the accept.

                    if (accept) // Use the accept flag to select this path.
                    { // Keep the work that depends on this condition within the guarded path.
                        skewedAcceptances++; // Advance the skewed acceptances after processing the current value.
                    } // Rejoin the enclosing operation after handling this condition.
                } // Rejoin the enclosing operation after handling this condition.

                if (accept) // Use the accept flag to select this path.
                { // Keep the work that requires this condition separate from its alternative.
                    current = candidate; // Update the incumbent solution for the current search step.
                    currentFitness = candidateFitness; // Update the current fitness for the current search step.
                    acceptedCandidates++; // Advance the accepted candidates after processing the current value.
                    neighborhoodIndex = 0; // Set the neighborhood index for later work on this path.
                } // Finish the selected case before the common continuation.
                else // Select the alternative path when the preceding guard does not hold.
                { // Handle the complementary case after the preceding condition failed.
                    neighborhoodIndex++; // Advance the neighborhood index before processing the next candidate.
                } // Finish the alternative path before continuing.

                state = CreateState( // Update the current algorithm state for the current search step.
                    "SVNS", cycle - 1, neighborhoodIndex, // Supply the literal text used by CreateState on this path.
                    _shakingNeighborhoods.Length, // Use _shakingNeighborhoods's length as an input to CreateState.
                    acceptedCandidates, acceptedLocalMoves, skewedAcceptances); // Carry the computed accepted candidates into CreateState.

                stop = context.EvaluateStopping(state); // Update the checkpoint decision for the current search step.
                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
                } // Keep the early return scoped to a positive stop decision.
            } // Return to the condition before attempting another pass.
        } // Finish the current indexed update before advancing cycle.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumSkewedVnsCycles", // Supply the literal text used by Stop on this path.
                "The configured Skewed VNS cycle limit was reached."), // Supply the literal text used by Stop on this path.
            CreateState( // Use the value computed by CreateState as an input to Complete.
                "SVNS", parameters.MaximumCycles, _shakingNeighborhoods.Length, // Supply the literal text used by CreateState on this path.
                _shakingNeighborhoods.Length, // Use _shakingNeighborhoods's length as an input to CreateState.
                acceptedCandidates, acceptedLocalMoves, skewedAcceptances)); // Carry the computed accepted candidates into CreateState.
    } // End the run after its result or stopping path has been resolved.

    private static ISolutionPerturbation<TSolution>[] CopyShakingNeighborhoods( // Expose the result of copy shaking neighborhoods through the ISolutionPerturbation<TSolution>[] contract.
        IReadOnlyList<ISolutionPerturbation<TSolution>> shakingNeighborhoods) // Receive the shaking neighborhoods through the IReadOnlyList<ISolutionPerturbation<TSolution>> contract.
    { // Perform this transfer without exposing intermediate buffer state.
        ArgumentNullException.ThrowIfNull(shakingNeighborhoods); // Apply the ThrowIfNull guard before using the current inputs.

        if (shakingNeighborhoods.Count == 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "At least one shaking neighborhood is required.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(shakingNeighborhoods)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        var copy = // Keep the copy local to the operation that uses it below.
            new ISolutionPerturbation<TSolution>[shakingNeighborhoods.Count]; // Reserve the ordered storage for copy before its entries are used.

        for (int i = 0; i < shakingNeighborhoods.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            copy[i] = shakingNeighborhoods[i] ?? // Store this step's value in the selected entry of copy.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Shaking neighborhoods must not contain null entries.", // Supply this fixed value at argument 1 of ArgumentException.
                    nameof(shakingNeighborhoods)); // Use the value computed by nameof as an input to ArgumentException.
        } // Finish the current indexed update before advancing i.

        return copy; // Pass the resulting copy back to the caller.
    } // Finish the transfer before its destination is used by subsequent operations.

    private static AdvancedVariableNeighborhoodSearchState CreateState( // Construct the state consumed by the caller.
        string variant, // Receive the variant through the string contract.
        int cyclesCompleted, // Receive the cycles completed through the int contract.
        int neighborhoodIndex, // Use the caller's neighborhood index to scope this operation.
        int neighborhoodCount, // Use the caller's neighborhood count to scope this operation.
        int acceptedCandidates, // Receive the accepted candidates through the int contract.
        long acceptedLocalMoves, // Receive the accepted local moves through the long contract.
        int skewedAcceptances) => // Receive the skewed acceptances through the int contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            variant, // Supply variant as input 1 to the enclosing constructor.
            cyclesCompleted, // Supply cyclesCompleted as input 2 to the enclosing constructor.
            Math.Min(neighborhoodIndex + 1, neighborhoodCount), // Use the value computed by Min as argument 3.
            neighborhoodCount, // Use the current neighborhood count for the target-typed constructor.
            acceptedCandidates, // Supply acceptedCandidates as input 5 to the enclosing constructor.
            acceptedLocalMoves, // Supply acceptedLocalMoves as input 6 to the enclosing constructor.
            skewedAcceptances); // Supply skewedAcceptances as input 7 to the enclosing constructor.
} // End the scope of the members that make up SkewedVariableNeighborhoodSearchOptimizer.
