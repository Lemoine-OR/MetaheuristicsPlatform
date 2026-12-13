using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the MetaheuristicsPlatform.Algorithms.Neighborhood contracts into scope for this file.
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.IteratedGreedy; // Keep the following types in the MetaheuristicsPlatform.Algorithms.IteratedGreedy namespace.

/// <summary>
/// Generic Iterated Greedy optimizer following the destruction-reconstruction framework of
/// Ruiz and Stützle, with optional reusable local improvement and pluggable acceptance.
/// v0.38.0 adds optional destruction-size control and partial-solution improvement without
/// changing the canonical stable algorithm identity.
/// </summary>
public sealed class IteratedGreedyOptimizer<TSolution,TRemoved> : // Keep the state and operations for IteratedGreedyOptimizer together.
    IMetaheuristic<TSolution,IteratedGreedyParameters> // Provide the IMetaheuristic<TSolution,IteratedGreedyParameters> contract through this implementation.
{ // Keep the implementation and owned state for IteratedGreedyOptimizer within this type.
    private readonly INeighborhoodSearchInitialSolutionGenerator<TSolution> _initial; // Keep the initial as state owned by this type.
    private readonly IIteratedGreedyDestruction<TSolution,TRemoved> _destruction; // Keep the destruction as state owned by this type.
    private readonly IIteratedGreedyConstruction<TSolution,TRemoved> _construction; // Keep the construction as state owned by this type.
    private readonly IIteratedGreedyAcceptancePolicy _acceptance; // Keep the acceptance as state owned by this type.
    private readonly IIteratedGreedyDestructionSizePolicy _destructionSizePolicy; // Keep the destruction size policy as state owned by this type.
    private readonly IIteratedGreedyPartialSolutionImprovement<TSolution,TRemoved>? _partialSolutionImprovement; // Keep the partial solution improvement as state owned by this type.
    private readonly ILocalSearchProcedure<TSolution>? _localSearch; // Keep the local search as state owned by this type.

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initialSolutionGenerator">Generator that supplies the initial solution for a run.</param>
    /// <param name="destruction">Procedure that removes selected components from a solution.</param>
    /// <param name="construction">Construction method used to assemble a solution.</param>
    /// <param name="acceptance">Policy that decides whether to retain a proposed solution.</param>
    /// <param name="localSearch">Local improvement procedure used by the search.</param>
    public IteratedGreedyOptimizer( // Creates the optimizer with the components it will use to execute a run.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialSolutionGenerator, // Generator that supplies the initial solution for a run.
        IIteratedGreedyDestruction<TSolution,TRemoved> destruction, // Procedure that removes selected components from a solution.
        IIteratedGreedyConstruction<TSolution,TRemoved> construction, // Construction method used to assemble a solution.
        IIteratedGreedyAcceptancePolicy acceptance, // Policy that decides whether to retain a proposed solution.
        ILocalSearchProcedure<TSolution>? localSearch = null) // Local improvement procedure used by the search.
        : this( // Delegate initialization to the overload that takes the arguments below.
            initialSolutionGenerator, // Provide initialSolutionGenerator at input 1 to the delegated constructor.
            destruction, // Provide destruction at input 2 to the delegated constructor.
            construction, // Provide construction at input 3 to the delegated constructor.
            acceptance, // Provide acceptance at input 4 to the delegated constructor.
            FixedIteratedGreedyDestructionSizePolicy.Instance, // Use the instance value for input 5 to the delegated constructor.
            partialSolutionImprovement: null, // Supply no value for argument 6 on this path.
            localSearch: localSearch) // Provide localSearch at input 7 to the delegated constructor.
    { // Establish the initial state of IteratedGreedyOptimizer.
    } // Complete IteratedGreedyOptimizer construction after its initialization steps.

    /// <summary>
    /// Advanced composition constructor. The original constructor remains source compatible.
    /// </summary>
    public IteratedGreedyOptimizer( // Advanced composition constructor. The original constructor remains source compatible.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialSolutionGenerator, // Receive the initial solution generator through the INeighborhoodSearchInitialSolutionGenerator<TSolution> contract.
        IIteratedGreedyDestruction<TSolution,TRemoved> destruction, // Receive the destruction through the IIteratedGreedyDestruction<TSolution,TRemoved> contract.
        IIteratedGreedyConstruction<TSolution,TRemoved> construction, // Receive the construction through the IIteratedGreedyConstruction<TSolution,TRemoved> contract.
        IIteratedGreedyAcceptancePolicy acceptance, // Receive the acceptance through the IIteratedGreedyAcceptancePolicy contract.
        IIteratedGreedyDestructionSizePolicy destructionSizePolicy, // Receive the destruction size policy through the IIteratedGreedyDestructionSizePolicy contract.
        IIteratedGreedyPartialSolutionImprovement<TSolution,TRemoved>? partialSolutionImprovement = null, // Receive the partial solution improvement through the IIteratedGreedyPartialSolutionImprovement<TSolution,TRemoved>? contract.
        ILocalSearchProcedure<TSolution>? localSearch = null) // Receive the local search through the ILocalSearchProcedure<TSolution>? contract.
    { // Establish the initial state of IteratedGreedyOptimizer.
        _initial = // Set the initial for later work on this path.
            initialSolutionGenerator ?? // Compute the next initial from the following expression.
            throw new ArgumentNullException(nameof(initialSolutionGenerator)); // Supply the fallback when the preferred value is unavailable.

        _destruction = // Set the destruction for later work on this path.
            destruction ?? // Compute the next destruction from the following expression.
            throw new ArgumentNullException(nameof(destruction)); // Supply the fallback when the preferred value is unavailable.

        _construction = // Set the construction for later work on this path.
            construction ?? // Compute the next construction from the following expression.
            throw new ArgumentNullException(nameof(construction)); // Supply the fallback when the preferred value is unavailable.

        _acceptance = // Set the acceptance for later work on this path.
            acceptance ?? // Compute the next acceptance from the following expression.
            throw new ArgumentNullException(nameof(acceptance)); // Supply the fallback when the preferred value is unavailable.

        _destructionSizePolicy = // Set the destruction size policy for later work on this path.
            destructionSizePolicy ?? // Compute the next destruction size policy from the following expression.
            throw new ArgumentNullException(nameof(destructionSizePolicy)); // Supply the fallback when the preferred value is unavailable.

        _partialSolutionImprovement = // Set the partial solution improvement for later work on this path.
            partialSolutionImprovement; // Use this value for the partial solution improvement update.

        _localSearch = // Set the local search for later work on this path.
            localSearch; // Use this value for the local search update.
    } // Complete IteratedGreedyOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = "iterated-greedy-ruiz-stutzle-2007", // Set the id for later work on this path.
        Name = "Iterated Greedy - Ruiz-Stützle", // Set the constructed object's name before using it.
        Acronym = "IG", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
        Families = MetaheuristicFamily.TrajectoryBased | MetaheuristicFamily.Constructive, // Set the constructed object's families before using it.
        Mechanisms = MetaheuristicMechanism.Trajectory | MetaheuristicMechanism.Constructive, // Set the constructed object's mechanisms before using it.
        SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
            SearchSpaceKind.Binary | SearchSpaceKind.Integer | SearchSpaceKind.Permutation | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Combinatorial | SearchSpaceKind.Mixed, // Include this flag alongside the other capabilities described by the mask.
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = // Associate the descriptor with its existing scientific reference records.
        [ // Provide the following sequence in the order expected by its consumer.
            IteratedGreedyReferences.RuizStutzle2007, // Include this entry in the order expected by the collection's consumer.
            IteratedGreedyReferences.StutzleRuiz2025 // Include this entry in the order expected by the collection's consumer.
        ] // Complete the sequence before passing its elements to the next operation.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public IteratedGreedyParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        IteratedGreedyParameters parameters, // Algorithm-specific configuration for this run.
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
            Descriptor, // Supply Descriptor as input 1 to OptimizationContext<TSolution>.
            problem, // Pass the problem definition to OptimizationContext<TSolution>.
            solutionCloner, // Pass the solution snapshot policy to OptimizationContext<TSolution>.
            stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<TSolution>.
            options, // Pass the configured execution controls to OptimizationContext<TSolution>.
            callback, // Pass the progress observer to OptimizationContext<TSolution>.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        long acceptedCandidates = 0; // Keep the accepted candidates local to the operation that uses it below.
        long rejectedCandidates = 0; // Keep the rejected candidates local to the operation that uses it below.
        long localSearchInvocations = 0; // Keep the local search invocations local to the operation that uses it below.
        long acceptedLocalSearchMoves = 0; // Keep the accepted local search moves local to the operation that uses it below.
        int consecutiveNonImprovingIterations = 0; // Keep the consecutive non improving iterations local to the operation that uses it below.

        var initialState = new IteratedGreedyState( // Keep the initial state local to the operation that uses it below.
            0, // Supply this fixed value at argument 1 of IteratedGreedyState.
            double.NaN, // Read the na n value for IteratedGreedyState.
            problem.Sense.WorstValue(), // Use the value computed by WorstValue as an input to IteratedGreedyState.
            double.NaN, // Read the na n value for IteratedGreedyState.
            parameters.DestructionSize, // Use the configured destruction size for this operation.
            0,0,0,0); // Supply this fixed value at argument 6 of IteratedGreedyState.

        context.Start(initialState); // Publish the initial algorithm state before recording search progress.

        TSolution current = // Compute the incumbent solution once for the operations that follow.
            _initial.Create( // Compute the incumbent solution using the operation and inputs below.
                problem, // Provide the objective and representation used to prepare the algorithm state.
                context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

        double currentObjective = // Compute the incumbent objective once for the operations that follow.
            context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                current, // Supply the incumbent solution to the evaluation operation.
                initialState); // Supply initialState as input 2 to Evaluate.

        if (_localSearch is not null) // Use the completed condition to select whether this branch may proceed.
        { // Use the optional input only after verifying that it was supplied.
            LocalSearchProcedureResult initialImprovement = // Keep the initial improvement local to the operation that uses it below.
                _localSearch.Improve( // Compute initial improvement from the inputs supplied in the following call.
                    ref current, // Pass the incumbent solution to Improve.
                    currentObjective, // Pass the incumbent objective to Improve.
                    context, // Pass the context carrying run state and services to Improve.
                    solutionCloner, // Pass the solution snapshot policy to Improve.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            localSearchInvocations++; // Advance the local search invocations after processing the current value.
            acceptedLocalSearchMoves += // Accumulate this contribution in the accepted local search moves.
                initialImprovement.AcceptedMoves; // Use this value for the accepted local search moves update.

            currentObjective = // Update the incumbent objective for the current search step.
                initialImprovement.Fitness; // Use this value for the current objective update.

            if (initialImprovement.StoppingDecision.ShouldStop) // Use the configured stopping decision before performing more search work.
            { // Honor the current stop decision before attempting more search work.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    initialImprovement.StoppingDecision, // Use initialImprovement's stopping decision as an input to Complete.
                    CreateState( // Use the value computed by CreateState as an input to Complete.
                        0, // Use this fixed numeric input at argument 1 of CreateState.
                        currentObjective, // Record the current incumbent objective in the progress snapshot.
                        context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                        currentObjective, // Record the current incumbent objective in the progress snapshot.
                        parameters.DestructionSize, // Use the configured destruction size for this operation.
                        acceptedCandidates, // Carry the computed accepted candidates into CreateState.
                        rejectedCandidates, // Carry the computed rejected candidates into CreateState.
                        localSearchInvocations, // Carry the computed local search invocations into CreateState.
                        acceptedLocalSearchMoves)); // Carry the computed accepted local search moves into CreateState.
            } // Keep the termination handling within the positive stop branch.
        } // Rejoin the common path after processing the available optional input.

        IteratedGreedyState state = // Compute the current algorithm state once for the operations that follow.
            CreateState( // Compute the current algorithm state using the operation and inputs below.
                0, // Use this fixed numeric input at argument 1 of CreateState.
                currentObjective, // Record the current incumbent objective in the progress snapshot.
                context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                currentObjective, // Record the current incumbent objective in the progress snapshot.
                parameters.DestructionSize, // Use the configured destruction size for this operation.
                acceptedCandidates, // Carry the computed accepted candidates into CreateState.
                rejectedCandidates, // Carry the computed rejected candidates into CreateState.
                localSearchInvocations, // Carry the computed local search invocations into CreateState.
                acceptedLocalSearchMoves); // Carry the computed accepted local search moves into CreateState.

        StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
            context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.

        for (int iteration = 1; iteration <= parameters.MaximumIterations; iteration++) // Index this pass using the configured iteration limit as its boundary.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            long improvementCountBeforeIteration = // Keep the improvement count before iteration local to the operation that uses it below.
                context.State.ImprovementCount; // Read the current improvement count into the local improvement count before iteration.

            var sizeContext = // Keep the size context local to the operation that uses it below.
                new IteratedGreedyDestructionSizeContext( // Construct the value used for size context before invoking its consumers.
                    problem.Sense, // Pass the configured optimization direction to IteratedGreedyDestructionSizeContext.
                    iteration, // Pass the current iteration index to IteratedGreedyDestructionSizeContext.
                    parameters.DestructionSize, // Use the configured destruction size for this operation.
                    consecutiveNonImprovingIterations, // Supply consecutiveNonImprovingIterations as input 4 to IteratedGreedyDestructionSizeContext.
                    currentObjective, // Pass the incumbent objective to IteratedGreedyDestructionSizeContext.
                    context.State.BestFitness); // Pass the best recorded fitness to IteratedGreedyDestructionSizeContext.

            int destructionSize = // Keep the destruction size local to the operation that uses it below.
                _destructionSizePolicy.SelectDestructionSize( // Compute destruction size from the inputs supplied in the following call.
                    in sizeContext); // Pass sizeContext by read-only reference to SelectDestructionSize.

            if (destructionSize <= 0) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The Iterated Greedy destruction-size policy returned a non-positive size."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Continue into the operation only when the guard permits it.

            TSolution candidate = // Compute the candidate solution once for the operations that follow.
                solutionCloner.Clone(current); // Compute the candidate solution using the operation and inputs below.

            TRemoved removed = // Keep the removed local to the operation that uses it below.
                _destruction.Destroy( // Compute removed from the inputs supplied in the following call.
                    ref candidate, // Pass the candidate solution to Destroy.
                    destructionSize, // Use the current destruction size for Destroy.
                    problem, // Pass the problem definition to Destroy.
                    context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

            _partialSolutionImprovement?.Improve( // Complete the nested call or constructor before passing its value to the enclosing operation.
                ref candidate, // Complete the nested call or constructor before passing its value to the enclosing operation.
                in removed, // Complete the nested call or constructor before passing its value to the enclosing operation.
                problem, // Complete the nested call or constructor before passing its value to the enclosing operation.
                context.Random, // Complete the nested call or constructor before passing its value to the enclosing operation.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            _construction.Reconstruct( // Perform the reconstruct operation before continuing with this path.
                ref candidate, // Pass the candidate solution to Reconstruct.
                in removed, // Pass removed by read-only reference to Reconstruct.
                problem, // Pass the problem definition to Reconstruct.
                context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                CreateState( // Use the result of CreateState to refresh the state.
                    iteration - 1, // Pass the difference of these values to CreateState.
                    currentObjective, // Record the current incumbent objective in the progress snapshot.
                    context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                    double.NaN, // Read the na n value for CreateState.
                    destructionSize, // Use the current destruction size for CreateState.
                    acceptedCandidates, // Carry the computed accepted candidates into CreateState.
                    rejectedCandidates, // Carry the computed rejected candidates into CreateState.
                    localSearchInvocations, // Carry the computed local search invocations into CreateState.
                    acceptedLocalSearchMoves); // Carry the computed accepted local search moves into CreateState.

            double candidateObjective = // Compute the proposed candidate objective once for the operations that follow.
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    candidate, // Evaluate the proposed candidate through the run's accounting context.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            // Audit fix v0.38.0: stopping criteria now receive the objective of the
            // complete reconstructed candidate that has just been evaluated.
            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                CreateState( // Use the result of CreateState to refresh the state.
                    iteration - 1, // Pass the difference of these values to CreateState.
                    currentObjective, // Record the current incumbent objective in the progress snapshot.
                    context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                    candidateObjective, // Capture the proposed candidate objective in the state snapshot.
                    destructionSize, // Use the current destruction size for CreateState.
                    acceptedCandidates, // Carry the computed accepted candidates into CreateState.
                    rejectedCandidates, // Carry the computed rejected candidates into CreateState.
                    localSearchInvocations, // Carry the computed local search invocations into CreateState.
                    acceptedLocalSearchMoves); // Carry the computed accepted local search moves into CreateState.

            stop = // Update the checkpoint decision for the current search step.
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.

            if (_localSearch is not null) // Use the completed condition to select whether this branch may proceed.
            { // Use the optional input only after verifying that it was supplied.
                LocalSearchProcedureResult localResult = // Keep the local result local to the operation that uses it below.
                    _localSearch.Improve( // Compute local result from the inputs supplied in the following call.
                        ref candidate, // Pass the candidate solution to Improve.
                        candidateObjective, // Pass the proposed candidate objective to Improve.
                        context, // Pass the context carrying run state and services to Improve.
                        solutionCloner, // Pass the solution snapshot policy to Improve.
                        cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

                localSearchInvocations++; // Advance the local search invocations after processing the current value.
                acceptedLocalSearchMoves += // Accumulate this contribution in the accepted local search moves.
                    localResult.AcceptedMoves; // Use this value for the accepted local search moves update.

                candidateObjective = // Update the proposed candidate objective for the current search step.
                    localResult.Fitness; // Use this value for the candidate objective update.

                if (localResult.StoppingDecision.ShouldStop) // Propagate a stop reported by local improvement to the enclosing search.
                { // Honor the current stop decision before attempting more search work.
                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        localResult.StoppingDecision, // Use localResult's stopping decision as an input to Complete.
                        CreateState( // Use the value computed by CreateState as an input to Complete.
                            iteration - 1, // Pass the difference of these values to CreateState.
                            currentObjective, // Record the current incumbent objective in the progress snapshot.
                            context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                            candidateObjective, // Capture the proposed candidate objective in the state snapshot.
                            destructionSize, // Use the current destruction size for CreateState.
                            acceptedCandidates, // Carry the computed accepted candidates into CreateState.
                            rejectedCandidates, // Carry the computed rejected candidates into CreateState.
                            localSearchInvocations, // Carry the computed local search invocations into CreateState.
                            acceptedLocalSearchMoves)); // Carry the computed accepted local search moves into CreateState.
                } // Keep the termination handling within the positive stop branch.
            } // Rejoin the common path after processing the available optional input.

            var acceptanceContext = // Keep the acceptance context local to the operation that uses it below.
                new IteratedGreedyAcceptanceContext( // Construct the value used for acceptance context before invoking its consumers.
                    problem.Sense, // Pass the configured optimization direction to IteratedGreedyAcceptanceContext.
                    iteration, // Pass the current iteration index to IteratedGreedyAcceptanceContext.
                    currentObjective, // Pass the incumbent objective to IteratedGreedyAcceptanceContext.
                    candidateObjective, // Pass the proposed candidate objective to IteratedGreedyAcceptanceContext.
                    context.State.BestFitness); // Pass the best recorded fitness to IteratedGreedyAcceptanceContext.

            if (_acceptance.ShouldAccept( // Use the predicate's outcome to decide whether to enter the guarded work.
                    in acceptanceContext, // Pass acceptanceContext by read-only reference to ShouldAccept.
                    context.Random)) // Use the run-owned random stream instead of drawing from unrelated state.
            { // Keep the work that requires this condition separate from its alternative.
                current = // Update the incumbent solution for the current search step.
                    candidate; // Use this value for the current update.

                currentObjective = // Update the incumbent objective for the current search step.
                    candidateObjective; // Use this value for the current objective update.

                acceptedCandidates++; // Advance the accepted candidates after processing the current value.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                rejectedCandidates++; // Advance the rejected candidates after processing the current value.
            } // Finish the alternative path before continuing.

            if (context.State.ImprovementCount > // Enter this case when the value reaches the upper side of the comparison boundary.
                improvementCountBeforeIteration) // Use the improvement count before iteration on the right side of the range comparison.
            { // Apply the case selected by the size of the inputs or current state.
                consecutiveNonImprovingIterations = 0; // Set the consecutive non improving iterations for later work on this path.
            } // Finish processing the size-dependent case.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                consecutiveNonImprovingIterations = // Set the consecutive non improving iterations for later work on this path.
                    checked( // Use this value for the consecutive non improving iterations update.
                        consecutiveNonImprovingIterations + // Include the consecutive non improving iterations in the accumulated sum.
                        1); // Include this value in the accumulated sum.
            } // Finish the alternative path before continuing.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                CreateState( // Use the result of CreateState to refresh the state.
                    iteration, // Capture the current iteration index in the state snapshot.
                    currentObjective, // Record the current incumbent objective in the progress snapshot.
                    context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                    candidateObjective, // Capture the proposed candidate objective in the state snapshot.
                    destructionSize, // Use the current destruction size for CreateState.
                    acceptedCandidates, // Carry the computed accepted candidates into CreateState.
                    rejectedCandidates, // Carry the computed rejected candidates into CreateState.
                    localSearchInvocations, // Carry the computed local search invocations into CreateState.
                    acceptedLocalSearchMoves); // Carry the computed accepted local search moves into CreateState.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                currentObjective, // Record the current incumbent objective in the progress snapshot.
                state); // Publish the algorithm-specific state after completing this iteration.

            stop = // Update the checkpoint decision for the current search step.
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        } // Finish the current indexed update before advancing iteration.

        state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
            CreateState( // Use the result of CreateState to refresh the state.
                parameters.MaximumIterations, // Capture the configured iteration limit in the state snapshot.
                currentObjective, // Record the current incumbent objective in the progress snapshot.
                context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                currentObjective, // Record the current incumbent objective in the progress snapshot.
                parameters.DestructionSize, // Use the configured destruction size for this operation.
                acceptedCandidates, // Carry the computed accepted candidates into CreateState.
                rejectedCandidates, // Carry the computed rejected candidates into CreateState.
                localSearchInvocations, // Carry the computed local search invocations into CreateState.
                acceptedLocalSearchMoves); // Carry the computed accepted local search moves into CreateState.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumIteratedGreedyIterations", // Supply the literal text used by Stop on this path.
                "The configured Iterated Greedy cycle limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static IteratedGreedyState CreateState( // Construct the state consumed by the caller.
        int iterationsCompleted, // Receive the iterations completed through the int contract.
        double currentObjective, // Receive the objective already associated with the incumbent solution.
        double bestObjective, // Use the best objective recorded so far supplied by the caller.
        double lastCandidateObjective, // Receive the last candidate objective through the double contract.
        int destructionSize, // Use the caller's destruction size to scope this operation.
        long acceptedCandidates, // Receive the accepted candidates through the long contract.
        long rejectedCandidates, // Receive the rejected candidates through the long contract.
        long localSearchInvocations, // Receive the local search invocations through the long contract.
        long acceptedLocalSearchMoves) => // Receive the accepted local search moves through the long contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            iterationsCompleted, // Supply iterationsCompleted as input 1 to the enclosing constructor.
            currentObjective, // Initialize the constructed value using the incumbent objective.
            bestObjective, // Initialize the constructed value using the best objective recorded so far.
            lastCandidateObjective, // Supply lastCandidateObjective as input 4 to the enclosing constructor.
            destructionSize, // Use the current destruction size for the target-typed constructor.
            acceptedCandidates, // Supply acceptedCandidates as input 6 to the enclosing constructor.
            rejectedCandidates, // Supply rejectedCandidates as input 7 to the enclosing constructor.
            localSearchInvocations, // Supply localSearchInvocations as input 8 to the enclosing constructor.
            acceptedLocalSearchMoves); // Supply acceptedLocalSearchMoves as input 9 to the enclosing constructor.
} // End the scope of the members that make up IteratedGreedyOptimizer.
