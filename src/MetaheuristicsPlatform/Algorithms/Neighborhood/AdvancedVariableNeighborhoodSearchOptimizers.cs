using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.Neighborhood;

/// <summary>
/// Reduced Variable Neighborhood Search (RVNS): shaking plus neighborhood change,
/// deliberately omitting the local-improvement phase.
/// </summary>
public sealed class ReducedVariableNeighborhoodSearchOptimizer<TSolution> :
    IMetaheuristic<TSolution, ReducedVariableNeighborhoodSearchParameters>
{ // Keep the implementation and owned state for ReducedVariableNeighborhoodSearchOptimizer within this type.
    private readonly INeighborhoodSearchInitialSolutionGenerator<TSolution> _initialGenerator;
    private readonly ISolutionPerturbation<TSolution>[] _shakingNeighborhoods;

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initialGenerator">Generator that supplies the initial solution for a run.</param>
    /// <param name="shakingNeighborhoods">Neighborhoods available to the shaking phase.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public ReducedVariableNeighborhoodSearchOptimizer( // Creates the optimizer with the components it will use to execute a run.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialGenerator, // Generator that supplies the initial solution for a run.
        IReadOnlyList<ISolutionPerturbation<TSolution>> shakingNeighborhoods) // Neighborhoods available to the shaking phase.
    { // Establish the initial state of ReducedVariableNeighborhoodSearchOptimizer.
        _initialGenerator =
            initialGenerator ?? throw new ArgumentNullException(nameof(initialGenerator));
        _shakingNeighborhoods = CopyShakingNeighborhoods(shakingNeighborhoods);
    } // Complete ReducedVariableNeighborhoodSearchOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = "reduced-variable-neighborhood-search",
        Name = "Reduced Variable Neighborhood Search", // Set the constructed object's name before using it.
        Acronym = "RVNS", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
        Families = MetaheuristicFamily.TrajectoryBased | MetaheuristicFamily.LocalSearch, // Set the constructed object's families before using it.
        Mechanisms = MetaheuristicMechanism.Neighborhood | MetaheuristicMechanism.Trajectory, // Set the constructed object's mechanisms before using it.
        SearchSpaces = SearchSpaceKind.Continuous | SearchSpaceKind.Binary | // Set the constructed object's search spaces before using it.
                       SearchSpaceKind.Integer | SearchSpaceKind.Permutation | // Include this representation in the descriptor's supported-space mask.
                       SearchSpaceKind.Combinatorial | SearchSpaceKind.Mixed,
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = new[] // Set the constructed object's references before using it.
        { // List the values in the order expected by the receiving operation.
            VariableNeighborhoodSearchReferences.MladenovicHansen1997,
            VariableNeighborhoodSearchReferences.HansenMladenovic2001,
            AdvancedVariableNeighborhoodSearchReferences.HansenMladenovicTodosijevicHanafi2017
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

        var context = new OptimizationContext<TSolution>(
            Descriptor, problem, solutionCloner, stoppingCriterion,
            options, callback, cancellationToken); // Pass the configured execution controls to OptimizationContext<TSolution>.

        context.Start();

        TSolution current = _initialGenerator.Create(problem, context.Random); // Compute the incumbent solution once for the operations that follow.
        double currentFitness = context.Evaluate(current); // Compute the current fitness once for the operations that follow.

        StoppingDecision stop = context.EvaluateStopping(); // Check whether the current evaluation counters or state require termination.
        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        { // Take the requested termination path before starting another search step.
            return context.Complete(stop); // Finalize optimization through the shared context so its accounting is retained.
        } // Keep the early return scoped to a positive stop decision.

        int acceptedCandidates = 0;

        for (int cycle = 1; cycle <= parameters.MaximumCycles; cycle++)
        { // Process the current item selected by the cycle index.
            int neighborhoodIndex = 0; // Record the neighborhood index for later lookup or update.

            while (neighborhoodIndex < _shakingNeighborhoods.Length)
            { // Perform one pass while the loop condition still permits progress.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                AdvancedVariableNeighborhoodSearchState state = CreateState( // Compute the current algorithm state once for the operations that follow.
                    "RVNS", cycle - 1, neighborhoodIndex,
                    _shakingNeighborhoods.Length, acceptedCandidates, 0, 0);

                TSolution candidate = solutionCloner.Clone(current); // Compute the candidate solution once for the operations that follow.
                _shakingNeighborhoods[neighborhoodIndex].Perturb(
                    ref candidate, problem, context.Random); // Pass the candidate solution to Perturb.

                double candidateFitness = context.Evaluate(candidate, state); // Compute the proposed fitness once for the operations that follow.

                if (problem.Sense.IsBetter(candidateFitness, currentFitness))
                { // Enter the replacement path only for a better objective under the configured sense.
                    current = candidate; // Update the incumbent solution for the current search step.
                    currentFitness = candidateFitness; // Update the current fitness for the current search step.
                    acceptedCandidates++;
                    neighborhoodIndex = 0;
                } // Keep the improvement update within the successful comparison branch.
                else // Select the alternative path when the preceding guard does not hold.
                { // Handle the complementary case after the preceding condition failed.
                    neighborhoodIndex++; // Advance the neighborhood index before processing the next candidate.
                } // Finish the alternative path before continuing.

                state = CreateState( // Update the current algorithm state for the current search step.
                    "RVNS", cycle - 1, neighborhoodIndex,
                    _shakingNeighborhoods.Length, acceptedCandidates, 0, 0);

                // RVNS has no inner local-search moves, so one shaking decision is
                // the natural common iteration unit for callbacks/iteration stops.
                context.CompleteIteration(currentFitness, state);

                stop = context.EvaluateStopping(state); // Update the checkpoint decision for the current search step.
                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
                } // Keep the early return scoped to a positive stop decision.
            } // Return to the condition before attempting another pass.
        } // Finish the current indexed update before advancing cycle.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumReducedVnsCycles",
                "The configured Reduced VNS cycle limit was reached."),
            CreateState(
                "RVNS", parameters.MaximumCycles, _shakingNeighborhoods.Length,
                _shakingNeighborhoods.Length, acceptedCandidates, 0, 0));
    } // End the run after its result or stopping path has been resolved.

    private static ISolutionPerturbation<TSolution>[] CopyShakingNeighborhoods(
        IReadOnlyList<ISolutionPerturbation<TSolution>> shakingNeighborhoods)
    { // Perform this transfer without exposing intermediate buffer state.
        ArgumentNullException.ThrowIfNull(shakingNeighborhoods);

        if (shakingNeighborhoods.Count == 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "At least one shaking neighborhood is required.",
                nameof(shakingNeighborhoods));
        } // Continue into the operation only when the guard permits it.

        var copy =
            new ISolutionPerturbation<TSolution>[shakingNeighborhoods.Count]; // Reserve the ordered storage for copy before its entries are used.

        for (int i = 0; i < shakingNeighborhoods.Count; i++)
        { // Process the current item selected by the i index.
            copy[i] = shakingNeighborhoods[i] ?? // Store this step's value in the selected entry of copy.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Shaking neighborhoods must not contain null entries.",
                    nameof(shakingNeighborhoods));
        } // Finish the current indexed update before advancing i.

        return copy; // Pass the resulting copy back to the caller.
    } // Finish the transfer before its destination is used by subsequent operations.

    private static AdvancedVariableNeighborhoodSearchState CreateState(
        string variant,
        int cyclesCompleted,
        int neighborhoodIndex, // Use the caller's neighborhood index to scope this operation.
        int neighborhoodCount, // Use the caller's neighborhood count to scope this operation.
        int acceptedCandidates,
        long acceptedLocalMoves,
        int skewedAcceptances) =>
        new( // Assemble the target-typed result using the ordered inputs below.
            variant,
            cyclesCompleted,
            Math.Min(neighborhoodIndex + 1, neighborhoodCount),
            neighborhoodCount, // Use the current neighborhood count for the target-typed constructor.
            acceptedCandidates,
            acceptedLocalMoves,
            skewedAcceptances);
} // End the scope of the members that make up ReducedVariableNeighborhoodSearchOptimizer.

/// <summary>
/// General Variable Neighborhood Search (GVNS): VNS shaking followed by reusable VND.
/// </summary>
public sealed class GeneralVariableNeighborhoodSearchOptimizer<TSolution> :
    IMetaheuristic<TSolution, GeneralVariableNeighborhoodSearchParameters>
{ // Keep the implementation and owned state for GeneralVariableNeighborhoodSearchOptimizer within this type.
    private readonly INeighborhoodSearchInitialSolutionGenerator<TSolution> _initialGenerator;
    private readonly ISolutionPerturbation<TSolution>[] _shakingNeighborhoods;
    private readonly ILocalSearchProcedure<TSolution>[] _localSearchNeighborhoods;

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
        _initialGenerator =
            initialGenerator ?? throw new ArgumentNullException(nameof(initialGenerator));
        _shakingNeighborhoods = CopyShakingNeighborhoods(shakingNeighborhoods);

        ArgumentNullException.ThrowIfNull(localSearchNeighborhoods);

        if (localSearchNeighborhoods.Count == 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "At least one VND local-search neighborhood is required.",
                nameof(localSearchNeighborhoods));
        } // Continue into the operation only when the guard permits it.

        _localSearchNeighborhoods =
            new ILocalSearchProcedure<TSolution>[localSearchNeighborhoods.Count];

        for (int i = 0; i < localSearchNeighborhoods.Count; i++)
        { // Process the current item selected by the i index.
            _localSearchNeighborhoods[i] = localSearchNeighborhoods[i] ?? // Store this step's value in the selected entry of _localSearchNeighborhoods.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "VND local-search neighborhoods must not contain null entries.",
                    nameof(localSearchNeighborhoods));
        } // Finish the current indexed update before advancing i.
    } // Complete GeneralVariableNeighborhoodSearchOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = "general-variable-neighborhood-search",
        Name = "General Variable Neighborhood Search", // Set the constructed object's name before using it.
        Acronym = "GVNS", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
        Families = MetaheuristicFamily.TrajectoryBased | MetaheuristicFamily.LocalSearch, // Set the constructed object's families before using it.
        Mechanisms = MetaheuristicMechanism.Neighborhood | MetaheuristicMechanism.Trajectory, // Set the constructed object's mechanisms before using it.
        SearchSpaces = SearchSpaceKind.Continuous | SearchSpaceKind.Binary | // Set the constructed object's search spaces before using it.
                       SearchSpaceKind.Integer | SearchSpaceKind.Permutation | // Include this representation in the descriptor's supported-space mask.
                       SearchSpaceKind.Combinatorial | SearchSpaceKind.Mixed,
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = new[] // Set the constructed object's references before using it.
        { // List the values in the order expected by the receiving operation.
            VariableNeighborhoodSearchReferences.HansenMladenovic2001,
            AdvancedVariableNeighborhoodSearchReferences.HansenMladenovicTodosijevicHanafi2017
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

        var context = new OptimizationContext<TSolution>(
            Descriptor, problem, solutionCloner, stoppingCriterion,
            options, callback, cancellationToken); // Pass the configured execution controls to OptimizationContext<TSolution>.

        context.Start();

        TSolution current = _initialGenerator.Create(problem, context.Random); // Compute the incumbent solution once for the operations that follow.
        double currentFitness = context.Evaluate(current); // Compute the current fitness once for the operations that follow.

        StoppingDecision stop = context.EvaluateStopping(); // Check whether the current evaluation counters or state require termination.
        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        { // Take the requested termination path before starting another search step.
            return context.Complete(stop); // Finalize optimization through the shared context so its accounting is retained.
        } // Keep the early return scoped to a positive stop decision.

        var vnd = new VariableNeighborhoodDescentProcedure<TSolution>(
            _localSearchNeighborhoods,
            parameters.MaximumNeighborhoodRestarts); // Use the configured maximum neighborhood restarts for this operation.

        int acceptedCandidates = 0;
        long acceptedLocalMoves = 0;

        for (int cycle = 1; cycle <= parameters.MaximumCycles; cycle++)
        { // Process the current item selected by the cycle index.
            int neighborhoodIndex = 0; // Record the neighborhood index for later lookup or update.

            while (neighborhoodIndex < _shakingNeighborhoods.Length)
            { // Perform one pass while the loop condition still permits progress.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                AdvancedVariableNeighborhoodSearchState state = CreateState( // Compute the current algorithm state once for the operations that follow.
                    "GVNS", cycle - 1, neighborhoodIndex,
                    _shakingNeighborhoods.Length,
                    acceptedCandidates, acceptedLocalMoves, 0); // Carry the computed accepted candidates into CreateState.

                TSolution candidate = solutionCloner.Clone(current); // Compute the candidate solution once for the operations that follow.
                _shakingNeighborhoods[neighborhoodIndex].Perturb(
                    ref candidate, problem, context.Random); // Pass the candidate solution to Perturb.

                double candidateFitness = context.Evaluate(candidate, state); // Compute the proposed fitness once for the operations that follow.

                stop = context.EvaluateStopping(state); // Update the checkpoint decision for the current search step.
                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
                } // Keep the early return scoped to a positive stop decision.

                LocalSearchProcedureResult localResult = vnd.Improve(
                    ref candidate, // Pass the candidate solution to Improve.
                    candidateFitness, // Pass the proposed fitness to Improve.
                    context, // Pass the context carrying run state and services to Improve.
                    solutionCloner, // Pass the solution snapshot policy to Improve.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

                candidateFitness = localResult.Fitness; // Update the proposed fitness for the current search step.
                acceptedLocalMoves += localResult.AcceptedMoves;

                if (localResult.StoppingDecision.ShouldStop)
                { // Honor the current stop decision before attempting more search work.
                    return context.Complete(localResult.StoppingDecision); // Finalize optimization through the shared context so its accounting is retained.
                } // Keep the termination handling within the positive stop branch.

                if (problem.Sense.IsBetter(candidateFitness, currentFitness))
                { // Enter the replacement path only for a better objective under the configured sense.
                    current = candidate; // Update the incumbent solution for the current search step.
                    currentFitness = candidateFitness; // Update the current fitness for the current search step.
                    acceptedCandidates++;
                    neighborhoodIndex = 0;
                } // Keep the improvement update within the successful comparison branch.
                else // Select the alternative path when the preceding guard does not hold.
                { // Handle the complementary case after the preceding condition failed.
                    neighborhoodIndex++; // Advance the neighborhood index before processing the next candidate.
                } // Finish the alternative path before continuing.

                state = CreateState( // Update the current algorithm state for the current search step.
                    "GVNS", cycle - 1, neighborhoodIndex,
                    _shakingNeighborhoods.Length,
                    acceptedCandidates, acceptedLocalMoves, 0); // Carry the computed accepted candidates into CreateState.

                stop = context.EvaluateStopping(state); // Update the checkpoint decision for the current search step.
                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
                } // Keep the early return scoped to a positive stop decision.
            } // Return to the condition before attempting another pass.
        } // Finish the current indexed update before advancing cycle.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumGeneralVnsCycles",
                "The configured General VNS cycle limit was reached."),
            CreateState(
                "GVNS", parameters.MaximumCycles, _shakingNeighborhoods.Length,
                _shakingNeighborhoods.Length,
                acceptedCandidates, acceptedLocalMoves, 0)); // Carry the computed accepted candidates into CreateState.
    } // End the run after its result or stopping path has been resolved.

    private static ISolutionPerturbation<TSolution>[] CopyShakingNeighborhoods(
        IReadOnlyList<ISolutionPerturbation<TSolution>> shakingNeighborhoods)
    { // Perform this transfer without exposing intermediate buffer state.
        ArgumentNullException.ThrowIfNull(shakingNeighborhoods);

        if (shakingNeighborhoods.Count == 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "At least one shaking neighborhood is required.",
                nameof(shakingNeighborhoods));
        } // Continue into the operation only when the guard permits it.

        var copy =
            new ISolutionPerturbation<TSolution>[shakingNeighborhoods.Count]; // Reserve the ordered storage for copy before its entries are used.

        for (int i = 0; i < shakingNeighborhoods.Count; i++)
        { // Process the current item selected by the i index.
            copy[i] = shakingNeighborhoods[i] ?? // Store this step's value in the selected entry of copy.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Shaking neighborhoods must not contain null entries.",
                    nameof(shakingNeighborhoods));
        } // Finish the current indexed update before advancing i.

        return copy; // Pass the resulting copy back to the caller.
    } // Finish the transfer before its destination is used by subsequent operations.

    private static AdvancedVariableNeighborhoodSearchState CreateState(
        string variant,
        int cyclesCompleted,
        int neighborhoodIndex, // Use the caller's neighborhood index to scope this operation.
        int neighborhoodCount, // Use the caller's neighborhood count to scope this operation.
        int acceptedCandidates,
        long acceptedLocalMoves,
        int skewedAcceptances) =>
        new( // Assemble the target-typed result using the ordered inputs below.
            variant,
            cyclesCompleted,
            Math.Min(neighborhoodIndex + 1, neighborhoodCount),
            neighborhoodCount, // Use the current neighborhood count for the target-typed constructor.
            acceptedCandidates,
            acceptedLocalMoves,
            skewedAcceptances);
} // End the scope of the members that make up GeneralVariableNeighborhoodSearchOptimizer.

/// <summary>
/// Skewed Variable Neighborhood Search (SVNS): permits sufficiently distant
/// recentering while the common context independently protects best-so-far.
/// </summary>
public sealed class SkewedVariableNeighborhoodSearchOptimizer<TSolution> :
    IMetaheuristic<TSolution, SkewedVariableNeighborhoodSearchParameters>
{ // Keep the implementation and owned state for SkewedVariableNeighborhoodSearchOptimizer within this type.
    private readonly INeighborhoodSearchInitialSolutionGenerator<TSolution> _initialGenerator;
    private readonly ISolutionPerturbation<TSolution>[] _shakingNeighborhoods;
    private readonly ILocalSearchProcedure<TSolution> _localSearch;
    private readonly ISolutionDistance<TSolution> _distance;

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
        _initialGenerator =
            initialGenerator ?? throw new ArgumentNullException(nameof(initialGenerator));
        _localSearch =
            localSearch ?? throw new ArgumentNullException(nameof(localSearch));
        _distance = // Update the computed distance for the current search step.
            distance ?? throw new ArgumentNullException(nameof(distance));
        _shakingNeighborhoods = CopyShakingNeighborhoods(shakingNeighborhoods);
    } // Complete SkewedVariableNeighborhoodSearchOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = "skewed-variable-neighborhood-search-hansen-mladenovic-2001",
        Name = "Skewed Variable Neighborhood Search - Hansen-Mladenovic", // Set the constructed object's name before using it.
        Acronym = "SVNS", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
        Families = MetaheuristicFamily.TrajectoryBased | MetaheuristicFamily.LocalSearch, // Set the constructed object's families before using it.
        Mechanisms = MetaheuristicMechanism.Neighborhood | MetaheuristicMechanism.Trajectory, // Set the constructed object's mechanisms before using it.
        SearchSpaces = SearchSpaceKind.Continuous | SearchSpaceKind.Binary | // Set the constructed object's search spaces before using it.
                       SearchSpaceKind.Integer | SearchSpaceKind.Permutation | // Include this representation in the descriptor's supported-space mask.
                       SearchSpaceKind.Combinatorial | SearchSpaceKind.Mixed,
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = new[] // Set the constructed object's references before using it.
        { // List the values in the order expected by the receiving operation.
            VariableNeighborhoodSearchReferences.HansenMladenovic2001,
            AdvancedVariableNeighborhoodSearchReferences.HansenMladenovicTodosijevicHanafi2017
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

        var context = new OptimizationContext<TSolution>(
            Descriptor, problem, solutionCloner, stoppingCriterion,
            options, callback, cancellationToken); // Pass the configured execution controls to OptimizationContext<TSolution>.

        context.Start();

        TSolution current = _initialGenerator.Create(problem, context.Random); // Compute the incumbent solution once for the operations that follow.
        double currentFitness = context.Evaluate(current); // Compute the current fitness once for the operations that follow.

        StoppingDecision stop = context.EvaluateStopping(); // Check whether the current evaluation counters or state require termination.
        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        { // Take the requested termination path before starting another search step.
            return context.Complete(stop); // Finalize optimization through the shared context so its accounting is retained.
        } // Keep the early return scoped to a positive stop decision.

        int acceptedCandidates = 0;
        long acceptedLocalMoves = 0;
        int skewedAcceptances = 0;

        for (int cycle = 1; cycle <= parameters.MaximumCycles; cycle++)
        { // Process the current item selected by the cycle index.
            int neighborhoodIndex = 0; // Record the neighborhood index for later lookup or update.

            while (neighborhoodIndex < _shakingNeighborhoods.Length)
            { // Perform one pass while the loop condition still permits progress.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                AdvancedVariableNeighborhoodSearchState state = CreateState( // Compute the current algorithm state once for the operations that follow.
                    "SVNS", cycle - 1, neighborhoodIndex,
                    _shakingNeighborhoods.Length,
                    acceptedCandidates, acceptedLocalMoves, skewedAcceptances); // Carry the computed accepted candidates into CreateState.

                TSolution candidate = solutionCloner.Clone(current); // Compute the candidate solution once for the operations that follow.
                _shakingNeighborhoods[neighborhoodIndex].Perturb(
                    ref candidate, problem, context.Random); // Pass the candidate solution to Perturb.

                double candidateFitness = context.Evaluate(candidate, state); // Compute the proposed fitness once for the operations that follow.

                stop = context.EvaluateStopping(state); // Update the checkpoint decision for the current search step.
                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
                } // Keep the early return scoped to a positive stop decision.

                LocalSearchProcedureResult localResult = _localSearch.Improve(
                    ref candidate, // Pass the candidate solution to Improve.
                    candidateFitness, // Pass the proposed fitness to Improve.
                    context, // Pass the context carrying run state and services to Improve.
                    solutionCloner, // Pass the solution snapshot policy to Improve.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

                candidateFitness = localResult.Fitness; // Update the proposed fitness for the current search step.
                acceptedLocalMoves += localResult.AcceptedMoves;

                if (localResult.StoppingDecision.ShouldStop)
                { // Honor the current stop decision before attempting more search work.
                    return context.Complete(localResult.StoppingDecision); // Finalize optimization through the shared context so its accounting is retained.
                } // Keep the termination handling within the positive stop branch.

                bool accept =
                    problem.Sense.IsBetter(candidateFitness, currentFitness);

                if (!accept)
                {
                    double distance = // Compute the computed distance once for the operations that follow.
                        _distance.Distance(in current, in candidate); // Compute the computed distance using the operation and inputs below.

                    if (!double.IsFinite(distance) || distance < 0.0)
                    { // Reject values that fail the numeric validity check before further arithmetic.
                        throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                            "SVNS solution distance must be finite and non-negative.");
                    } // Keep the validation failure inside the guard condition.

                    double skewedCandidate =
                        problem.Sense == OptimizationSense.Minimize // Resolve skewed candidate using the condition that selects the appropriate value.
                            ? candidateFitness - parameters.Alpha * distance
                            : candidateFitness + parameters.Alpha * distance;

                    accept =
                        problem.Sense.IsBetter(skewedCandidate, currentFitness);

                    if (accept)
                    {
                        skewedAcceptances++;
                    }
                }

                if (accept)
                { // Keep the work that requires this condition separate from its alternative.
                    current = candidate; // Update the incumbent solution for the current search step.
                    currentFitness = candidateFitness; // Update the current fitness for the current search step.
                    acceptedCandidates++;
                    neighborhoodIndex = 0;
                } // Finish the selected case before the common continuation.
                else // Select the alternative path when the preceding guard does not hold.
                { // Handle the complementary case after the preceding condition failed.
                    neighborhoodIndex++; // Advance the neighborhood index before processing the next candidate.
                } // Finish the alternative path before continuing.

                state = CreateState( // Update the current algorithm state for the current search step.
                    "SVNS", cycle - 1, neighborhoodIndex,
                    _shakingNeighborhoods.Length,
                    acceptedCandidates, acceptedLocalMoves, skewedAcceptances); // Carry the computed accepted candidates into CreateState.

                stop = context.EvaluateStopping(state); // Update the checkpoint decision for the current search step.
                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
                } // Keep the early return scoped to a positive stop decision.
            } // Return to the condition before attempting another pass.
        } // Finish the current indexed update before advancing cycle.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumSkewedVnsCycles",
                "The configured Skewed VNS cycle limit was reached."),
            CreateState(
                "SVNS", parameters.MaximumCycles, _shakingNeighborhoods.Length,
                _shakingNeighborhoods.Length,
                acceptedCandidates, acceptedLocalMoves, skewedAcceptances)); // Carry the computed accepted candidates into CreateState.
    } // End the run after its result or stopping path has been resolved.

    private static ISolutionPerturbation<TSolution>[] CopyShakingNeighborhoods(
        IReadOnlyList<ISolutionPerturbation<TSolution>> shakingNeighborhoods)
    { // Perform this transfer without exposing intermediate buffer state.
        ArgumentNullException.ThrowIfNull(shakingNeighborhoods);

        if (shakingNeighborhoods.Count == 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "At least one shaking neighborhood is required.",
                nameof(shakingNeighborhoods));
        } // Continue into the operation only when the guard permits it.

        var copy =
            new ISolutionPerturbation<TSolution>[shakingNeighborhoods.Count]; // Reserve the ordered storage for copy before its entries are used.

        for (int i = 0; i < shakingNeighborhoods.Count; i++)
        { // Process the current item selected by the i index.
            copy[i] = shakingNeighborhoods[i] ?? // Store this step's value in the selected entry of copy.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Shaking neighborhoods must not contain null entries.",
                    nameof(shakingNeighborhoods));
        } // Finish the current indexed update before advancing i.

        return copy; // Pass the resulting copy back to the caller.
    } // Finish the transfer before its destination is used by subsequent operations.

    private static AdvancedVariableNeighborhoodSearchState CreateState(
        string variant,
        int cyclesCompleted,
        int neighborhoodIndex, // Use the caller's neighborhood index to scope this operation.
        int neighborhoodCount, // Use the caller's neighborhood count to scope this operation.
        int acceptedCandidates,
        long acceptedLocalMoves,
        int skewedAcceptances) =>
        new( // Assemble the target-typed result using the ordered inputs below.
            variant,
            cyclesCompleted,
            Math.Min(neighborhoodIndex + 1, neighborhoodCount),
            neighborhoodCount, // Use the current neighborhood count for the target-typed constructor.
            acceptedCandidates,
            acceptedLocalMoves,
            skewedAcceptances);
} // End the scope of the members that make up SkewedVariableNeighborhoodSearchOptimizer.
