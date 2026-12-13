using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the MetaheuristicsPlatform.Algorithms.Neighborhood contracts into scope for this file.
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch namespace.

/// <summary>
/// Generic Large Neighborhood Search foundation following Shaw's destroy-and-repair
/// large-neighborhood principle.
/// </summary>
public sealed class LargeNeighborhoodSearchOptimizer<TSolution,TRemoved> : // Keep the state and operations for LargeNeighborhoodSearchOptimizer together.
    IMetaheuristic<TSolution,LargeNeighborhoodSearchParameters> // Provide the IMetaheuristic<TSolution,LargeNeighborhoodSearchParameters> contract through this implementation.
{ // Keep the implementation and owned state for LargeNeighborhoodSearchOptimizer within this type.
    private readonly INeighborhoodSearchInitialSolutionGenerator<TSolution> _initial; // Keep the initial as state owned by this type.
    private readonly ILargeNeighborhoodDestroyOperator<TSolution,TRemoved> _destroy; // Keep the destroy as state owned by this type.
    private readonly ILargeNeighborhoodRepairOperator<TSolution,TRemoved> _repair; // Keep the repair as state owned by this type.
    private readonly ILargeNeighborhoodAcceptancePolicy _acceptance; // Keep the acceptance as state owned by this type.

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initialSolutionGenerator">Generator that supplies the initial solution for a run.</param>
    /// <param name="destroy">Operator used to remove parts of a candidate solution.</param>
    /// <param name="repair">Operator that repairs or reconstructs a candidate.</param>
    public LargeNeighborhoodSearchOptimizer( // Creates the optimizer with the components it will use to execute a run.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialSolutionGenerator, // Generator that supplies the initial solution for a run.
        ILargeNeighborhoodDestroyOperator<TSolution,TRemoved> destroy, // Operator used to remove parts of a candidate solution.
        ILargeNeighborhoodRepairOperator<TSolution,TRemoved> repair) // Operator that repairs or reconstructs a candidate.
        : this( // Delegate initialization to the overload that takes the arguments below.
            initialSolutionGenerator, // Provide initialSolutionGenerator at input 1 to the delegated constructor.
            destroy, // Provide destroy at input 2 to the delegated constructor.
            repair, // Provide repair at input 3 to the delegated constructor.
            ImprovingOnlyLargeNeighborhoodAcceptancePolicy.Instance) // Use the instance value for input 4 to the delegated constructor.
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
        _initial = // Set the initial for later work on this path.
            initialSolutionGenerator ?? // Compute the next initial from the following expression.
            throw new ArgumentNullException(nameof(initialSolutionGenerator)); // Supply the fallback when the preferred value is unavailable.

        _destroy = // Set the destroy for later work on this path.
            destroy ?? // Compute the next destroy from the following expression.
            throw new ArgumentNullException(nameof(destroy)); // Supply the fallback when the preferred value is unavailable.

        _repair = // Set the repair for later work on this path.
            repair ?? // Compute the next repair from the following expression.
            throw new ArgumentNullException(nameof(repair)); // Supply the fallback when the preferred value is unavailable.

        _acceptance = // Set the acceptance for later work on this path.
            acceptance ?? // Compute the next acceptance from the following expression.
            throw new ArgumentNullException(nameof(acceptance)); // Supply the fallback when the preferred value is unavailable.
    } // Complete LargeNeighborhoodSearchOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.LargeNeighborhoodSearch, // Set the id for later work on this path.
            Name = "Large Neighborhood Search - Shaw", // Set the constructed object's name before using it.
            Acronym = "LNS", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
            Families = MetaheuristicFamily.TrajectoryBased, // Set the constructed object's families before using it.
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.Neighborhood | // Compute the next mechanisms from the following expression.
                MetaheuristicMechanism.Trajectory | // Include this flag alongside the other capabilities described by the mask.
                MetaheuristicMechanism.Constructive, // Include this flag alongside the other capabilities described by the mask.
            SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
                SearchSpaceKind.Binary | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Integer | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Permutation | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Combinatorial | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Mixed, // Include mixed variable representations in the supported-space mask.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
            [ // Provide the following sequence in the order expected by its consumer.
                LargeNeighborhoodSearchReferences.Shaw1998, // Include this entry in the order expected by the collection's consumer.
                LargeNeighborhoodSearchReferences.PisingerRopke2010 // Include this entry in the order expected by the collection's consumer.
            ] // Complete the sequence before passing its elements to the next operation.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public LargeNeighborhoodSearchParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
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
            new OptimizationContext<TSolution>( // Construct the value used for the context carrying run state and services before invoking its consumers.
                Descriptor, // Supply Descriptor as input 1 to OptimizationContext<TSolution>.
                problem, // Pass the problem definition to OptimizationContext<TSolution>.
                solutionCloner, // Pass the solution snapshot policy to OptimizationContext<TSolution>.
                stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<TSolution>.
                options, // Pass the configured execution controls to OptimizationContext<TSolution>.
                callback, // Pass the progress observer to OptimizationContext<TSolution>.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        long destroyInvocations = 0; // Keep the destroy invocations local to the operation that uses it below.
        long repairInvocations = 0; // Keep the repair invocations local to the operation that uses it below.
        long acceptedCandidates = 0; // Keep the accepted candidates local to the operation that uses it below.
        long rejectedCandidates = 0; // Keep the rejected candidates local to the operation that uses it below.

        var initialState = // Keep the initial state local to the operation that uses it below.
            new LargeNeighborhoodSearchState( // Construct the value used for initial state before invoking its consumers.
                0, // Supply this fixed value at argument 1 of LargeNeighborhoodSearchState.
                double.NaN, // Read the na n value for LargeNeighborhoodSearchState.
                problem.Sense.WorstValue(), // Use the value computed by WorstValue as an input to LargeNeighborhoodSearchState.
                double.NaN, // Read the na n value for LargeNeighborhoodSearchState.
                parameters.DestructionSize, // Use the configured destruction size for this operation.
                destroyInvocations, // Carry the computed destroy invocations into LargeNeighborhoodSearchState.
                repairInvocations, // Carry the computed repair invocations into LargeNeighborhoodSearchState.
                acceptedCandidates, // Carry the computed accepted candidates into LargeNeighborhoodSearchState.
                rejectedCandidates); // Carry the computed rejected candidates into LargeNeighborhoodSearchState.

        context.Start(initialState); // Publish the initial algorithm state before recording search progress.

        TSolution current = // Compute the incumbent solution once for the operations that follow.
            _initial.Create( // Compute the incumbent solution using the operation and inputs below.
                problem, // Provide the objective and representation used to prepare the algorithm state.
                context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

        double currentObjective = // Compute the incumbent objective once for the operations that follow.
            context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                current, // Supply the incumbent solution to the evaluation operation.
                initialState); // Supply initialState as input 2 to Evaluate.

        RequireFiniteObjective( // Check that the objective can participate in comparisons with finite values.
            currentObjective); // Pass the incumbent objective to RequireFiniteObjective.

        LargeNeighborhoodSearchState state = // Compute the current algorithm state once for the operations that follow.
            CreateState( // Compute the current algorithm state using the operation and inputs below.
                0, // Use this fixed numeric input at argument 1 of CreateState.
                currentObjective, // Record the current incumbent objective in the progress snapshot.
                context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                currentObjective, // Record the current incumbent objective in the progress snapshot.
                parameters.DestructionSize, // Use the configured destruction size for this operation.
                destroyInvocations, // Carry the computed destroy invocations into CreateState.
                repairInvocations, // Carry the computed repair invocations into CreateState.
                acceptedCandidates, // Carry the computed accepted candidates into CreateState.
                rejectedCandidates); // Carry the computed rejected candidates into CreateState.

        StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
            context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                state); // Supply the algorithm's state snapshot for this lifecycle operation.

        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        { // Take the requested termination path before starting another search step.
            return context.Complete( // Finalize the run using the stop decision and state supplied below.
                stop, // Attach the current termination decision when finalizing the run.
                state); // Supply the algorithm's state snapshot for this lifecycle operation.
        } // Keep the early return scoped to a positive stop decision.

        for (int iteration = 1; // Index this pass using the configured iteration limit as its boundary.
             iteration <= parameters.MaximumIterations; // Keep this pass within the range ending at parameters.MaximumIterations.
             iteration++) // Advance the current iteration index after accounting for the current item.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            TSolution candidate = // Compute the candidate solution once for the operations that follow.
                solutionCloner.Clone( // Compute the candidate solution using the operation and inputs below.
                    current); // Pass the incumbent solution to Clone.

            TRemoved removed = // Keep the removed local to the operation that uses it below.
                _destroy.Destroy( // Compute removed from the inputs supplied in the following call.
                    ref candidate, // Pass the candidate solution to Destroy.
                    parameters.DestructionSize, // Use the configured destruction size for this operation.
                    problem, // Pass the problem definition to Destroy.
                    context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

            destroyInvocations++; // Advance the destroy invocations after processing the current value.

            _repair.Repair( // Perform the repair operation before continuing with this path.
                ref candidate, // Pass the candidate solution to the update or repair operation.
                in removed, // Pass removed by read-only reference to Repair.
                problem, // Pass the problem definition to the update or repair operation.
                context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

            repairInvocations++; // Advance the repair invocations after processing the current value.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                CreateState( // Use the result of CreateState to refresh the state.
                    iteration - 1, // Pass the difference of these values to CreateState.
                    currentObjective, // Record the current incumbent objective in the progress snapshot.
                    context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                    double.NaN, // Read the na n value for CreateState.
                    parameters.DestructionSize, // Use the configured destruction size for this operation.
                    destroyInvocations, // Carry the computed destroy invocations into CreateState.
                    repairInvocations, // Carry the computed repair invocations into CreateState.
                    acceptedCandidates, // Carry the computed accepted candidates into CreateState.
                    rejectedCandidates); // Carry the computed rejected candidates into CreateState.

            double candidateObjective = // Compute the proposed candidate objective once for the operations that follow.
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    candidate, // Evaluate the proposed candidate through the run's accounting context.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            RequireFiniteObjective( // Check that the objective can participate in comparisons with finite values.
                candidateObjective); // Pass the proposed candidate objective to RequireFiniteObjective.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                CreateState( // Use the result of CreateState to refresh the state.
                    iteration - 1, // Pass the difference of these values to CreateState.
                    currentObjective, // Record the current incumbent objective in the progress snapshot.
                    context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                    candidateObjective, // Capture the proposed candidate objective in the state snapshot.
                    parameters.DestructionSize, // Use the configured destruction size for this operation.
                    destroyInvocations, // Carry the computed destroy invocations into CreateState.
                    repairInvocations, // Carry the computed repair invocations into CreateState.
                    acceptedCandidates, // Carry the computed accepted candidates into CreateState.
                    rejectedCandidates); // Carry the computed rejected candidates into CreateState.

            stop = // Update the checkpoint decision for the current search step.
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

            var acceptanceContext = // Keep the acceptance context local to the operation that uses it below.
                new LargeNeighborhoodAcceptanceContext( // Construct the value used for acceptance context before invoking its consumers.
                    problem.Sense, // Pass the configured optimization direction to LargeNeighborhoodAcceptanceContext.
                    iteration, // Pass the current iteration index to LargeNeighborhoodAcceptanceContext.
                    currentObjective, // Pass the incumbent objective to LargeNeighborhoodAcceptanceContext.
                    candidateObjective, // Pass the proposed candidate objective to LargeNeighborhoodAcceptanceContext.
                    context.State.BestFitness); // Pass the best recorded fitness to LargeNeighborhoodAcceptanceContext.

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

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                CreateState( // Use the result of CreateState to refresh the state.
                    iteration, // Capture the current iteration index in the state snapshot.
                    currentObjective, // Record the current incumbent objective in the progress snapshot.
                    context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                    candidateObjective, // Capture the proposed candidate objective in the state snapshot.
                    parameters.DestructionSize, // Use the configured destruction size for this operation.
                    destroyInvocations, // Carry the computed destroy invocations into CreateState.
                    repairInvocations, // Carry the computed repair invocations into CreateState.
                    acceptedCandidates, // Carry the computed accepted candidates into CreateState.
                    rejectedCandidates); // Carry the computed rejected candidates into CreateState.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                currentObjective, // Record the current incumbent objective in the progress snapshot.
                state); // Publish the algorithm-specific state after completing this iteration.

            stop = // Update the checkpoint decision for the current search step.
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
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumLargeNeighborhoodSearchIterations", // Supply the literal text used by Stop on this path.
                "The configured Large Neighborhood Search iteration limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static LargeNeighborhoodSearchState CreateState( // Construct the state consumed by the caller.
        int iterationsCompleted, // Receive the iterations completed through the int contract.
        double currentObjective, // Receive the objective already associated with the incumbent solution.
        double bestObjective, // Use the best objective recorded so far supplied by the caller.
        double lastCandidateObjective, // Receive the last candidate objective through the double contract.
        int destructionSize, // Use the caller's destruction size to scope this operation.
        long destroyInvocations, // Receive the destroy invocations through the long contract.
        long repairInvocations, // Receive the repair invocations through the long contract.
        long acceptedCandidates, // Receive the accepted candidates through the long contract.
        long rejectedCandidates) => // Receive the rejected candidates through the long contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            iterationsCompleted, // Supply iterationsCompleted as input 1 to the enclosing constructor.
            currentObjective, // Initialize the constructed value using the incumbent objective.
            bestObjective, // Initialize the constructed value using the best objective recorded so far.
            lastCandidateObjective, // Supply lastCandidateObjective as input 4 to the enclosing constructor.
            destructionSize, // Use the current destruction size for the target-typed constructor.
            destroyInvocations, // Supply destroyInvocations as input 6 to the enclosing constructor.
            repairInvocations, // Supply repairInvocations as input 7 to the enclosing constructor.
            acceptedCandidates, // Supply acceptedCandidates as input 8 to the enclosing constructor.
            rejectedCandidates); // Supply rejectedCandidates as input 9 to the enclosing constructor.

    private static void RequireFiniteObjective( // Guard objective processing against NaN and infinite scores.
        double objective) // Use the objective value supplied by the caller.
    { // Limit intermediate state for RequireFiniteObjective to the current operation.
        if (!double.IsFinite(objective)) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Large Neighborhood Search requires finite objective values."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.
    } // Return control to the caller after RequireFiniteObjective completes.
} // End the scope of the members that make up LargeNeighborhoodSearchOptimizer.
