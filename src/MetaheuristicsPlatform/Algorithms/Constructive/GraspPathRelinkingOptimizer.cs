using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the MetaheuristicsPlatform.Algorithms.Neighborhood contracts into scope for this file.
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.Constructive; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constructive namespace.

/// <summary>
/// GRASP with quality/diversity elite memory, configurable pairwise path relinking,
/// and optional generational evolutionary path-relinking post-optimization.
/// </summary>
public sealed class GraspPathRelinkingOptimizer<TSolution> : // Keep the state and operations for GraspPathRelinkingOptimizer together.
    IMetaheuristic<TSolution, GraspPathRelinkingParameters> // Provide the IMetaheuristic<TSolution, GraspPathRelinkingParameters> contract through this implementation.
{ // Keep the implementation and owned state for GraspPathRelinkingOptimizer within this type.
    private readonly IGraspConstructionProcedure<TSolution> _construction; // Keep the construction as state owned by this type.
    private readonly ILocalSearchProcedure<TSolution> _localSearch; // Keep the local search as state owned by this type.
    private readonly IPathRelinkingProcedure<TSolution> _pathRelinking; // Keep the path relinking as state owned by this type.
    private readonly IPathRelinkingDistance<TSolution> _distance; // Keep the distance as state owned by this type.

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="construction">Construction method used to assemble a solution.</param>
    /// <param name="localSearch">Local improvement procedure used by the search.</param>
    /// <param name="pathRelinking">Procedure that explores paths between selected solutions.</param>
    /// <param name="distance">Distance function or component used to compare solutions.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public GraspPathRelinkingOptimizer( // Creates the optimizer with the components it will use to execute a run.
        IGraspConstructionProcedure<TSolution> construction, // Construction method used to assemble a solution.
        ILocalSearchProcedure<TSolution> localSearch, // Local improvement procedure used by the search.
        IPathRelinkingProcedure<TSolution> pathRelinking, // Procedure that explores paths between selected solutions.
        IPathRelinkingDistance<TSolution> distance) // Distance function or component used to compare solutions.
    { // Establish the initial state of GraspPathRelinkingOptimizer.
        _construction = // Set the construction for later work on this path.
            construction ?? throw new ArgumentNullException(nameof(construction)); // Compute the next construction from the following expression.
        _localSearch = // Set the local search for later work on this path.
            localSearch ?? throw new ArgumentNullException(nameof(localSearch)); // Compute the next local search from the following expression.
        _pathRelinking = // Set the path relinking for later work on this path.
            pathRelinking ?? throw new ArgumentNullException(nameof(pathRelinking)); // Compute the next path relinking from the following expression.
        _distance = // Update the computed distance for the current search step.
            distance ?? throw new ArgumentNullException(nameof(distance)); // Compute the next distance from the following expression.
    } // Complete GraspPathRelinkingOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = "grasp-path-relinking", // Set the id for later work on this path.
        Name = "GRASP with Path Relinking", // Set the constructed object's name before using it.
        Acronym = "GRASP-PR", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
        Families = // Group the implementation under the scientific families listed below.
            MetaheuristicFamily.Constructive | // Compute the next families from the following expression.
            MetaheuristicFamily.LocalSearch | // Include this flag alongside the other capabilities described by the mask.
            MetaheuristicFamily.Hybrid, // Include hybrid search in the descriptor's family classification.
        Mechanisms = // Record the operational mechanisms exposed in the descriptor.
            MetaheuristicMechanism.Constructive | // Compute the next mechanisms from the following expression.
            MetaheuristicMechanism.Neighborhood | // Include this flag alongside the other capabilities described by the mask.
            MetaheuristicMechanism.MemoryBased | // Advertise the algorithm's use of retained search history.
            MetaheuristicMechanism.Hybrid, // Include this flag alongside the other capabilities described by the mask.
        SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
            SearchSpaceKind.Binary | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Integer | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Permutation | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Combinatorial | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Mixed, // Include mixed variable representations in the supported-space mask.
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = // Associate the descriptor with its existing scientific reference records.
        [ // Provide the following sequence in the order expected by its consumer.
            GraspReferences.FeoResende1995, // Include this entry in the order expected by the collection's consumer.
            GraspReferences.ResendeRibeiro2003, // Include this entry in the order expected by the collection's consumer.
            GraspReferences.ResendeWerneck2004, // Include this entry in the order expected by the collection's consumer.
            GraspReferences.AiexResendePardalosToraldo2005, // Include this entry in the order expected by the collection's consumer.
            GraspReferences.ResendeMartiGallegoDuarte2010, // Include this entry in the order expected by the collection's consumer.
            GraspReferences.RibeiroResende2012 // Include this entry in the order expected by the collection's consumer.
        ] // Complete the sequence before passing its elements to the next operation.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public GraspPathRelinkingParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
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
    public OptimizationResult<TSolution> Optimize( // Start the platform lifecycle with the problem and policies chosen by the caller.
        IOptimizationProblem<TSolution> problem, // Problem that supplies the objective and its optimization direction.
        GraspPathRelinkingParameters parameters, // Algorithm-specific configuration for this run.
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

        PathRelinkingExecutionOptions pathRelinkingOptions = // Keep the path relinking options local to the operation that uses it below.
            parameters.CreatePathRelinkingExecutionOptions(); // Use the result of CreatePathRelinkingExecutionOptions as the path relinking options for subsequent work.

        PathRelinkingExecutionOptions evolutionaryOptions = // Keep the evolutionary options local to the operation that uses it below.
            parameters.CreateEvolutionaryPathRelinkingExecutionOptions(); // Use the result of CreateEvolutionaryPathRelinkingExecutionOptions as the evolutionary options for subsequent work.

        if ((!pathRelinkingOptions.IsCanonicalGreedyForward || // Reject the invalid input or state before the remaining operation can use it.
             (parameters.EvolutionaryPathRelinkingEnabled && // Allow this alternative condition to satisfy the check.
              !evolutionaryOptions.IsCanonicalGreedyForward)) && // Require this additional condition before taking the guarded path.
            _pathRelinking is not IAdvancedPathRelinkingProcedure<TSolution>) // Require this additional condition before taking the guarded path.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Advanced path-relinking parameters require an " + // Include this value in the accumulated sum.
                "IAdvancedPathRelinkingProcedure<TSolution> implementation."); // Include this value in the accumulated sum.
        } // Continue into the operation only when the guard permits it.

        var context = new OptimizationContext<TSolution>( // Keep the context local to the operation that uses it below.
            Descriptor, // Supply Descriptor as input 1 to OptimizationContext<TSolution>.
            problem, // Pass the problem definition to OptimizationContext<TSolution>.
            solutionCloner, // Pass the solution snapshot policy to OptimizationContext<TSolution>.
            stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<TSolution>.
            options, // Pass the configured execution controls to OptimizationContext<TSolution>.
            callback, // Pass the progress observer to OptimizationContext<TSolution>.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        var elitePool = new EliteSolutionPool<TSolution>( // Keep the elite pool local to the operation that uses it below.
            parameters.ElitePoolSize, // Use the configured elite pool size for this operation.
            parameters.MinimumEliteDistance, // Use the configured minimum elite distance for this operation.
            _distance, // Pass the computed distance to EliteSolutionPool<TSolution>.
            problem, // Pass the problem definition to EliteSolutionPool<TSolution>.
            solutionCloner); // Pass the solution snapshot policy to EliteSolutionPool<TSolution>.

        var state = CreateState( // Compute the current algorithm state once for the operations that follow.
            outerIterationsCompleted: 0, // Supply the iteration value explicitly at this interface boundary.
            constructionSteps: 0, // Set the construction steps input explicitly for CreateState.
            greedyScoreEvaluations: 0, // Supply the objective-call accounting for this operation or result.
            acceptedLocalMoves: 0, // Set the accepted local moves input explicitly for CreateState.
            pathRelinkingInvocations: 0, // Set the path relinking invocations input explicitly for CreateState.
            pathSteps: 0, // Set the path steps input explicitly for CreateState.
            pathCandidateEvaluations: 0, // Supply the objective-call accounting for this operation or result.
            elitePoolCount: 0, // Set the elite pool count input explicitly for CreateState.
            elitePoolUpdates: 0); // Set the elite pool updates input explicitly for CreateState.

        context.Start(state); // Publish the initial state before advancing the search.

        long totalConstructionSteps = 0; // Keep the total construction steps local to the operation that uses it below.
        long totalGreedyScoreEvaluations = 0; // Keep the total greedy score evaluations local to the operation that uses it below.
        long totalAcceptedLocalMoves = 0; // Keep the total accepted local moves local to the operation that uses it below.
        long pathRelinkingInvocations = 0; // Keep the path relinking invocations local to the operation that uses it below.
        long totalPathSteps = 0; // Keep the total path steps local to the operation that uses it below.
        long totalPathCandidateEvaluations = 0; // Keep the total path candidate evaluations local to the operation that uses it below.
        long elitePoolUpdates = 0; // Keep the elite pool updates local to the operation that uses it below.

        int evolutionaryGenerationsCompleted = 0; // Keep the evolutionary generations completed local to the operation that uses it below.
        long evolutionaryPairRelinkings = 0; // Keep the evolutionary pair relinkings local to the operation that uses it below.
        long evolutionaryPathSteps = 0; // Keep the evolutionary path steps local to the operation that uses it below.
        long evolutionaryCandidateEvaluations = 0; // Keep the evolutionary candidate evaluations local to the operation that uses it below.
        long evolutionaryAcceptedLocalMoves = 0; // Keep the evolutionary accepted local moves local to the operation that uses it below.
        long evolutionaryElitePoolUpdates = 0; // Keep the evolutionary elite pool updates local to the operation that uses it below.

        for (int outerIteration = 1; // Index this pass using the configured iteration limit as its boundary.
             outerIteration <= parameters.MaximumIterations; // Keep this pass within the range ending at parameters.MaximumIterations.
             outerIteration++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the outerIteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            GraspConstructionResult<TSolution> constructionResult = // Keep the construction result local to the operation that uses it below.
                _construction.Construct( // Compute construction result from the inputs supplied in the following call.
                    problem, // Pass the problem definition to Construct.
                    context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                    parameters.Alpha, // Use the configured alpha for this operation.
                    parameters.MaximumConstructionSteps, // Use the configured maximum construction steps for this operation.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            totalConstructionSteps += // Accumulate this contribution in the total construction steps.
                constructionResult.ConstructionSteps; // Use this value for the total construction steps update.
            totalGreedyScoreEvaluations += // Accumulate this contribution in the total greedy score evaluations.
                constructionResult.GreedyScoreEvaluations; // Use this value for the total greedy score evaluations update.

            TSolution solution = // Keep the solution local to the operation that uses it below.
                constructionResult.Solution; // Read the current solution into the local solution.

            state = CreateState( // Update the current algorithm state for the current search step.
                outerIteration - 1, // Pass the difference of these values to CreateState.
                totalConstructionSteps, // Carry the computed total construction steps into CreateState.
                totalGreedyScoreEvaluations, // Carry the computed total greedy score evaluations into CreateState.
                totalAcceptedLocalMoves, // Carry the computed total accepted local moves into CreateState.
                pathRelinkingInvocations, // Carry the computed path relinking invocations into CreateState.
                totalPathSteps, // Carry the computed total path steps into CreateState.
                totalPathCandidateEvaluations, // Carry the computed total path candidate evaluations into CreateState.
                elitePool.Count, // Use elitePool's count as an input to CreateState.
                elitePoolUpdates); // Carry the computed elite pool updates into CreateState.

            double fitness = // Compute the fitness data once for the operations that follow.
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    solution, // Supply the solution representation to the evaluation operation.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Keep the early return scoped to a positive stop decision.

            LocalSearchProcedureResult localResult = // Keep the local result local to the operation that uses it below.
                _localSearch.Improve( // Compute local result from the inputs supplied in the following call.
                    ref solution, // Pass the solution representation to Improve.
                    fitness, // Pass the fitness data to Improve.
                    context, // Pass the context carrying run state and services to Improve.
                    solutionCloner, // Pass the solution snapshot policy to Improve.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            fitness = // Update the fitness data for the current search step.
                localResult.Fitness; // Use this value for the fitness update.
            totalAcceptedLocalMoves += // Accumulate this contribution in the total accepted local moves.
                localResult.AcceptedMoves; // Use this value for the total accepted local moves update.

            if (localResult.StoppingDecision.ShouldStop) // Propagate a stop reported by local improvement to the enclosing search.
            { // Honor the current stop decision before attempting more search work.
                state = CreateState( // Update the current algorithm state for the current search step.
                    outerIteration - 1, // Pass the difference of these values to CreateState.
                    totalConstructionSteps, // Carry the computed total construction steps into CreateState.
                    totalGreedyScoreEvaluations, // Carry the computed total greedy score evaluations into CreateState.
                    totalAcceptedLocalMoves, // Carry the computed total accepted local moves into CreateState.
                    pathRelinkingInvocations, // Carry the computed path relinking invocations into CreateState.
                    totalPathSteps, // Carry the computed total path steps into CreateState.
                    totalPathCandidateEvaluations, // Carry the computed total path candidate evaluations into CreateState.
                    elitePool.Count, // Use elitePool's count as an input to CreateState.
                    elitePoolUpdates); // Carry the computed elite pool updates into CreateState.

                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    localResult.StoppingDecision, // Use localResult's stopping decision as an input to Complete.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the termination handling within the positive stop branch.

            if (elitePool.TrySelectGuide( // Use the predicate's outcome to decide whether to enter the guarded work.
                    in solution, // Use the solution representation when determining the next selection.
                    context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                    out TSolution guidingSolution, // Receive the guiding solution produced by TrySelectGuide in this scope.
                    out double guidingFitness)) // Receive the guiding fitness produced by TrySelectGuide in this scope.
            { // Keep the work that depends on this condition within the guarded path.
                pathRelinkingInvocations++; // Advance the path relinking invocations after processing the current value.

                PathRelinkingProcedureResult<TSolution> relinkingResult; // Reserve the local relinking result for the value established below.

                if (_pathRelinking is // Use the specialized IAdvancedPathRelinkingProcedure<TSolution> path when the value supports that contract.
                    IAdvancedPathRelinkingProcedure<TSolution> advancedPathRelinking) // Use the completed condition to select whether this branch may proceed.
                { // Keep the work that requires this condition separate from its alternative.
                    relinkingResult = // Replace the relinking result with the value returned by RelinkAdvanced.
                        advancedPathRelinking.RelinkAdvanced( // Use the result of RelinkAdvanced to refresh the relinking result.
                            in solution, // Pass the solution representation to RelinkAdvanced.
                            fitness, // Pass the fitness data to RelinkAdvanced.
                            in guidingSolution, // Pass guidingSolution by read-only reference to RelinkAdvanced.
                            guidingFitness, // Supply guidingFitness as input 4 to RelinkAdvanced.
                            pathRelinkingOptions, // Supply pathRelinkingOptions as input 5 to RelinkAdvanced.
                            context, // Pass the context carrying run state and services to RelinkAdvanced.
                            solutionCloner, // Pass the solution snapshot policy to RelinkAdvanced.
                            parameters.MaximumPathSteps, // Use the configured maximum path steps for this operation.
                            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
                } // Finish the selected case before the common continuation.
                else // Select the alternative path when the preceding guard does not hold.
                { // Handle the complementary case after the preceding condition failed.
                    relinkingResult = // Replace the relinking result with the value returned by Relink.
                        _pathRelinking.Relink( // Use the result of Relink to refresh the relinking result.
                            in solution, // Pass the solution representation to Relink.
                            fitness, // Pass the fitness data to Relink.
                            in guidingSolution, // Pass guidingSolution by read-only reference to Relink.
                            context, // Pass the context carrying run state and services to Relink.
                            solutionCloner, // Pass the solution snapshot policy to Relink.
                            parameters.MaximumPathSteps, // Use the configured maximum path steps for this operation.
                            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
                } // Finish the alternative path before continuing.

                totalPathSteps += // Accumulate this contribution in the total path steps.
                    relinkingResult.PathSteps; // Use this value for the total path steps update.
                totalPathCandidateEvaluations += // Accumulate this contribution in the total path candidate evaluations.
                    relinkingResult.CandidateEvaluations; // Use this value for the total path candidate evaluations update.

                if (relinkingResult.StoppingDecision.ShouldStop) // Use the configured stopping decision before performing more search work.
                { // Honor the current stop decision before attempting more search work.
                    state = CreateState( // Update the current algorithm state for the current search step.
                        outerIteration - 1, // Pass the difference of these values to CreateState.
                        totalConstructionSteps, // Carry the computed total construction steps into CreateState.
                        totalGreedyScoreEvaluations, // Carry the computed total greedy score evaluations into CreateState.
                        totalAcceptedLocalMoves, // Carry the computed total accepted local moves into CreateState.
                        pathRelinkingInvocations, // Carry the computed path relinking invocations into CreateState.
                        totalPathSteps, // Carry the computed total path steps into CreateState.
                        totalPathCandidateEvaluations, // Carry the computed total path candidate evaluations into CreateState.
                        elitePool.Count, // Use elitePool's count as an input to CreateState.
                        elitePoolUpdates); // Carry the computed elite pool updates into CreateState.

                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        relinkingResult.StoppingDecision, // Use relinkingResult's stopping decision as an input to Complete.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.
                } // Keep the termination handling within the positive stop branch.

                solution = // Update the solution representation for the current search step.
                    relinkingResult.BestSolution; // Use this value for the solution update.
                fitness = // Update the fitness data for the current search step.
                    relinkingResult.BestFitness; // Use this value for the fitness update.
            } // Rejoin the enclosing operation after handling this condition.

            if (elitePool.TryAdd( // Use the predicate's outcome to decide whether to enter the guarded work.
                    in solution, // Pass the solution representation to TryAdd.
                    fitness, // Pass the fitness data to TryAdd.
                    out _)) // Supply _ as input 3 to TryAdd.
            { // Keep the work that depends on this condition within the guarded path.
                elitePoolUpdates++; // Advance the elite pool updates after processing the current value.
            } // Rejoin the enclosing operation after handling this condition.

            state = CreateState( // Update the current algorithm state for the current search step.
                outerIteration, // Carry the computed outer iteration into CreateState.
                totalConstructionSteps, // Carry the computed total construction steps into CreateState.
                totalGreedyScoreEvaluations, // Carry the computed total greedy score evaluations into CreateState.
                totalAcceptedLocalMoves, // Carry the computed total accepted local moves into CreateState.
                pathRelinkingInvocations, // Carry the computed path relinking invocations into CreateState.
                totalPathSteps, // Carry the computed total path steps into CreateState.
                totalPathCandidateEvaluations, // Carry the computed total path candidate evaluations into CreateState.
                elitePool.Count, // Use elitePool's count as an input to CreateState.
                elitePoolUpdates); // Carry the computed elite pool updates into CreateState.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                fitness, // Carry the fitness data across the search step boundary.
                state); // Publish the algorithm-specific state after completing this iteration.

            stop = // Update the checkpoint decision for the current search step.
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Keep the early return scoped to a positive stop decision.
        } // Finish the current indexed update before advancing outerIteration.

        if (parameters.EvolutionaryPathRelinkingEnabled && // Require all the stated predicates before taking this branch.
            elitePool.Count >= 2) // Require this additional predicate before entering the guarded branch.
        { // Apply the case selected by the size of the inputs or current state.
            var evolutionaryProcedure = // Keep the evolutionary procedure local to the operation that uses it below.
                new EvolutionaryPathRelinkingProcedure<TSolution>( // Construct the value used for evolutionary procedure before invoking its consumers.
                    _pathRelinking, // Supply _pathRelinking as input 1 to EvolutionaryPathRelinkingProcedure<TSolution>.
                    _localSearch); // Supply _localSearch as input 2 to EvolutionaryPathRelinkingProcedure<TSolution>.

            EvolutionaryPathRelinkingResult<TSolution> evolutionaryResult = // Keep the evolutionary result local to the operation that uses it below.
                evolutionaryProcedure.Evolve( // Compute evolutionary result from the inputs supplied in the following call.
                    elitePool, // Supply elitePool as input 1 to Evolve.
                    evolutionaryOptions, // Supply evolutionaryOptions as input 2 to Evolve.
                    context, // Pass the context carrying run state and services to Evolve.
                    solutionCloner, // Pass the solution snapshot policy to Evolve.
                    parameters.MaximumEvolutionaryGenerations, // Use the configured maximum evolutionary generations for this operation.
                    parameters.MaximumEvolutionaryPathSteps, // Use the configured maximum evolutionary path steps for this operation.
                    parameters.ImproveEvolutionaryOffspring, // Use the configured improve evolutionary offspring for this operation.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            evolutionaryGenerationsCompleted = // Set the evolutionary generations completed for later work on this path.
                evolutionaryResult.GenerationsCompleted; // Use this value for the evolutionary generations completed update.
            evolutionaryPairRelinkings = // Set the evolutionary pair relinkings for later work on this path.
                evolutionaryResult.PairRelinkings; // Use this value for the evolutionary pair relinkings update.
            evolutionaryPathSteps = // Set the evolutionary path steps for later work on this path.
                evolutionaryResult.PathSteps; // Use this value for the evolutionary path steps update.
            evolutionaryCandidateEvaluations = // Set the evolutionary candidate evaluations for later work on this path.
                evolutionaryResult.CandidateEvaluations; // Use this value for the evolutionary candidate evaluations update.
            evolutionaryAcceptedLocalMoves = // Set the evolutionary accepted local moves for later work on this path.
                evolutionaryResult.AcceptedLocalMoves; // Use this value for the evolutionary accepted local moves update.
            evolutionaryElitePoolUpdates = // Set the evolutionary elite pool updates for later work on this path.
                evolutionaryResult.ElitePoolUpdates; // Use this value for the evolutionary elite pool updates update.

            pathRelinkingInvocations += // Accumulate this contribution in the path relinking invocations.
                evolutionaryPairRelinkings; // Use this value for the path relinking invocations update.
            totalPathSteps += // Accumulate this contribution in the total path steps.
                evolutionaryPathSteps; // Use this value for the total path steps update.
            totalPathCandidateEvaluations += // Accumulate this contribution in the total path candidate evaluations.
                evolutionaryCandidateEvaluations; // Use this value for the total path candidate evaluations update.
            totalAcceptedLocalMoves += // Accumulate this contribution in the total accepted local moves.
                evolutionaryAcceptedLocalMoves; // Use this value for the total accepted local moves update.
            elitePoolUpdates += // Accumulate this contribution in the elite pool updates.
                evolutionaryElitePoolUpdates; // Use this value for the elite pool updates update.

            state = CreateState( // Update the current algorithm state for the current search step.
                parameters.MaximumIterations, // Capture the configured iteration limit in the state snapshot.
                totalConstructionSteps, // Carry the computed total construction steps into CreateState.
                totalGreedyScoreEvaluations, // Carry the computed total greedy score evaluations into CreateState.
                totalAcceptedLocalMoves, // Carry the computed total accepted local moves into CreateState.
                pathRelinkingInvocations, // Carry the computed path relinking invocations into CreateState.
                totalPathSteps, // Carry the computed total path steps into CreateState.
                totalPathCandidateEvaluations, // Carry the computed total path candidate evaluations into CreateState.
                elitePool.Count, // Use elitePool's count as an input to CreateState.
                elitePoolUpdates, // Carry the computed elite pool updates into CreateState.
                evolutionaryGenerationsCompleted, // Carry the computed evolutionary generations completed into CreateState.
                evolutionaryPairRelinkings, // Carry the computed evolutionary pair relinkings into CreateState.
                evolutionaryPathSteps, // Carry the computed evolutionary path steps into CreateState.
                evolutionaryCandidateEvaluations, // Carry the computed evolutionary candidate evaluations into CreateState.
                evolutionaryAcceptedLocalMoves, // Carry the computed evolutionary accepted local moves into CreateState.
                evolutionaryElitePoolUpdates); // Carry the computed evolutionary elite pool updates into CreateState.

            if (evolutionaryResult.StoppingDecision.ShouldStop) // Use the configured stopping decision before performing more search work.
            { // Honor the current stop decision before attempting more search work.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    evolutionaryResult.StoppingDecision, // Use evolutionaryResult's stopping decision as an input to Complete.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the termination handling within the positive stop branch.
        } // Finish processing the size-dependent case.

        string completionMessage = // Keep the completion message local to the operation that uses it below.
            parameters.EvolutionaryPathRelinkingEnabled // Resolve completion message using the condition that selects the appropriate value.
                ? "The configured GRASP Path Relinking outer-iteration limit was reached and the enabled evolutionary path-relinking post-optimization phase completed." // Use this value when the preceding condition holds.
                : "The configured GRASP Path Relinking outer-iteration limit was reached."; // Use this alternative when the preceding condition fails.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumGraspPathRelinkingIterations", // Supply the literal text used by Stop on this path.
                completionMessage), // Supply completionMessage as input 2 to Stop.
            CreateState( // Use the value computed by CreateState as an input to Complete.
                parameters.MaximumIterations, // Capture the configured iteration limit in the state snapshot.
                totalConstructionSteps, // Carry the computed total construction steps into CreateState.
                totalGreedyScoreEvaluations, // Carry the computed total greedy score evaluations into CreateState.
                totalAcceptedLocalMoves, // Carry the computed total accepted local moves into CreateState.
                pathRelinkingInvocations, // Carry the computed path relinking invocations into CreateState.
                totalPathSteps, // Carry the computed total path steps into CreateState.
                totalPathCandidateEvaluations, // Carry the computed total path candidate evaluations into CreateState.
                elitePool.Count, // Use elitePool's count as an input to CreateState.
                elitePoolUpdates, // Carry the computed elite pool updates into CreateState.
                evolutionaryGenerationsCompleted, // Carry the computed evolutionary generations completed into CreateState.
                evolutionaryPairRelinkings, // Carry the computed evolutionary pair relinkings into CreateState.
                evolutionaryPathSteps, // Carry the computed evolutionary path steps into CreateState.
                evolutionaryCandidateEvaluations, // Carry the computed evolutionary candidate evaluations into CreateState.
                evolutionaryAcceptedLocalMoves, // Carry the computed evolutionary accepted local moves into CreateState.
                evolutionaryElitePoolUpdates)); // Carry the computed evolutionary elite pool updates into CreateState.
    } // End the run after its result or stopping path has been resolved.

    private static GraspPathRelinkingState CreateState( // Construct the state consumed by the caller.
        int outerIterationsCompleted, // Receive the outer iterations completed through the int contract.
        long constructionSteps, // Receive the construction steps through the long contract.
        long greedyScoreEvaluations, // Receive the greedy score evaluations through the long contract.
        long acceptedLocalMoves, // Receive the accepted local moves through the long contract.
        long pathRelinkingInvocations, // Receive the path relinking invocations through the long contract.
        long pathSteps, // Receive the path steps through the long contract.
        long pathCandidateEvaluations, // Receive the path candidate evaluations through the long contract.
        int elitePoolCount, // Use the caller's elite pool count to scope this operation.
        long elitePoolUpdates, // Receive the elite pool updates through the long contract.
        int evolutionaryGenerationsCompleted = 0, // Receive the evolutionary generations completed through the int contract.
        long evolutionaryPairRelinkings = 0, // Receive the evolutionary pair relinkings through the long contract.
        long evolutionaryPathSteps = 0, // Receive the evolutionary path steps through the long contract.
        long evolutionaryCandidateEvaluations = 0, // Receive the evolutionary candidate evaluations through the long contract.
        long evolutionaryAcceptedLocalMoves = 0, // Receive the evolutionary accepted local moves through the long contract.
        long evolutionaryElitePoolUpdates = 0) => // Receive the evolutionary elite pool updates through the long contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            outerIterationsCompleted, // Supply outerIterationsCompleted as input 1 to the enclosing constructor.
            constructionSteps, // Supply constructionSteps as input 2 to the enclosing constructor.
            greedyScoreEvaluations, // Supply greedyScoreEvaluations as input 3 to the enclosing constructor.
            acceptedLocalMoves, // Supply acceptedLocalMoves as input 4 to the enclosing constructor.
            pathRelinkingInvocations, // Supply pathRelinkingInvocations as input 5 to the enclosing constructor.
            pathSteps, // Supply pathSteps as input 6 to the enclosing constructor.
            pathCandidateEvaluations, // Supply pathCandidateEvaluations as input 7 to the enclosing constructor.
            elitePoolCount, // Use the current elite pool count for the target-typed constructor.
            elitePoolUpdates) // Supply elitePoolUpdates as input 9 to the enclosing constructor.
        { // Supply the configuration values before the constructed object is used.
            EvolutionaryGenerationsCompleted = // Set the constructed object's evolutionary generations completed before using it.
                evolutionaryGenerationsCompleted, // Use this value for the evolutionary generations completed update.
            EvolutionaryPairRelinkings = // Set the constructed object's evolutionary pair relinkings before using it.
                evolutionaryPairRelinkings, // Use this value for the evolutionary pair relinkings update.
            EvolutionaryPathSteps = // Set the constructed object's evolutionary path steps before using it.
                evolutionaryPathSteps, // Use this value for the evolutionary path steps update.
            EvolutionaryCandidateEvaluations = // Set the constructed object's evolutionary candidate evaluations before using it.
                evolutionaryCandidateEvaluations, // Use this value for the evolutionary candidate evaluations update.
            EvolutionaryAcceptedLocalMoves = // Set the constructed object's evolutionary accepted local moves before using it.
                evolutionaryAcceptedLocalMoves, // Use this value for the evolutionary accepted local moves update.
            EvolutionaryElitePoolUpdates = // Set the constructed object's evolutionary elite pool updates before using it.
                evolutionaryElitePoolUpdates // Use this value for the evolutionary elite pool updates update.
        }; // Complete the initialized value before exposing it to subsequent work.
} // End the scope of the members that make up GraspPathRelinkingOptimizer.

/// <summary>Observable state for GRASP with Path Relinking.</summary>
public readonly record struct GraspPathRelinkingState( // Keep the supplied values together in the GraspPathRelinkingState record.
    int OuterIterationsCompleted, // Receive the outer iterations completed through the int contract.
    long ConstructionSteps, // Receive the construction steps through the long contract.
    long GreedyScoreEvaluations, // Receive the greedy score evaluations through the long contract.
    long AcceptedLocalMoves, // Receive the accepted local moves through the long contract.
    long PathRelinkingInvocations, // Receive the path relinking invocations through the long contract.
    long PathSteps, // Receive the path steps through the long contract.
    long PathCandidateEvaluations, // Receive the path candidate evaluations through the long contract.
    int ElitePoolCount, // Use the caller's elite pool count to scope this operation.
    long ElitePoolUpdates) // Receive the elite pool updates through the long contract.
{ // Keep the implementation and owned state for GraspPathRelinkingState within this type.
    /// <summary>The completed evolutionary relinking generations.</summary>
    public int EvolutionaryGenerationsCompleted { get; init; } // The completed evolutionary relinking generations.

    /// <summary>The pair relinking operations in the evolutionary phase.</summary>
    public long EvolutionaryPairRelinkings { get; init; } // The pair relinking operations in the evolutionary phase.

    /// <summary>The path steps taken in the evolutionary phase.</summary>
    public long EvolutionaryPathSteps { get; init; } // The path steps taken in the evolutionary phase.

    /// <summary>The candidates evaluated in the evolutionary phase.</summary>
    public long EvolutionaryCandidateEvaluations { get; init; } // The candidates evaluated in the evolutionary phase.

    /// <summary>The local improvement moves accepted in the evolutionary phase.</summary>
    public long EvolutionaryAcceptedLocalMoves { get; init; } // The local improvement moves accepted in the evolutionary phase.

    /// <summary>The elite pool changes in the evolutionary phase.</summary>
    public long EvolutionaryElitePoolUpdates { get; init; } // The elite pool changes in the evolutionary phase.
} // End the scope of the members that make up GraspPathRelinkingState.
