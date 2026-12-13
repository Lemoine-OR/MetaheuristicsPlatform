using MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch; // Bring the MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch contracts into scope for this file.
using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the MetaheuristicsPlatform.Algorithms.Neighborhood contracts into scope for this file.
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch namespace.

/// <summary>Runs adaptive large neighborhood search using selected destroy and repair operators.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
/// <typeparam name="TRemoved">Information removed during destruction and retained for repair.</typeparam>
public sealed class AdaptiveLargeNeighborhoodSearchOptimizer<TSolution,TRemoved> : // Keep the state and operations for AdaptiveLargeNeighborhoodSearchOptimizer together.
    IMetaheuristic<TSolution,AdaptiveLargeNeighborhoodSearchParameters> // Provide the IMetaheuristic<TSolution,AdaptiveLargeNeighborhoodSearchParameters> contract through this implementation.
{ // Keep the implementation and owned state for AdaptiveLargeNeighborhoodSearchOptimizer within this type.
    private readonly INeighborhoodSearchInitialSolutionGenerator<TSolution> _initial; // Keep the initial as state owned by this type.
    private readonly AdaptiveLargeNeighborhoodDestroyOperator<TSolution,TRemoved>[] _destroyOperators; // Keep the destroy operators as state owned by this type.
    private readonly AdaptiveLargeNeighborhoodRepairOperator<TSolution,TRemoved>[] _repairOperators; // Keep the repair operators as state owned by this type.
    private readonly IEqualityComparer<TSolution> _solutionComparer; // Keep the solution comparer as state owned by this type.
    private readonly ILargeNeighborhoodAcceptancePolicy? _acceptanceOverride; // Keep the acceptance override as state owned by this type.
    private readonly IAdaptiveLargeNeighborhoodOperatorSelectionStrategy _selectionStrategy; // Keep the selection strategy as state owned by this type.

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initialSolutionGenerator">Generator that supplies the initial solution for a run.</param>
    /// <param name="destroyOperators">Destroy operations available to the adaptive selection policy.</param>
    /// <param name="repairOperators">Repair operations available to the adaptive selection policy.</param>
    /// <param name="solutionComparer">Comparer used when deciding whether solutions are equivalent.</param>
    public AdaptiveLargeNeighborhoodSearchOptimizer( // Creates the optimizer with the components it will use to execute a run.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialSolutionGenerator, // Generator that supplies the initial solution for a run.
        IEnumerable<AdaptiveLargeNeighborhoodDestroyOperator<TSolution,TRemoved>> destroyOperators, // Destroy operations available to the adaptive selection policy.
        IEnumerable<AdaptiveLargeNeighborhoodRepairOperator<TSolution,TRemoved>> repairOperators, // Repair operations available to the adaptive selection policy.
        IEqualityComparer<TSolution> solutionComparer) // Comparer used when deciding whether solutions are equivalent.
        : this( // Delegate initialization to the overload that takes the arguments below.
            initialSolutionGenerator, // Provide initialSolutionGenerator at input 1 to the delegated constructor.
            destroyOperators, // Provide destroyOperators at input 2 to the delegated constructor.
            repairOperators, // Provide repairOperators at input 3 to the delegated constructor.
            solutionComparer, // Provide solutionComparer at input 4 to the delegated constructor.
            acceptanceOverride: null, // Supply no value for argument 5 on this path.
            selectionStrategy: null) // Supply no value for argument 6 on this path.
    { // Establish the initial state of AdaptiveLargeNeighborhoodSearchOptimizer.
    } // Complete AdaptiveLargeNeighborhoodSearchOptimizer construction after its initialization steps.

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initialSolutionGenerator">Generator that supplies the initial solution for a run.</param>
    /// <param name="destroyOperators">Destroy operations available to the adaptive selection policy.</param>
    /// <param name="repairOperators">Repair operations available to the adaptive selection policy.</param>
    /// <param name="solutionComparer">Comparer used when deciding whether solutions are equivalent.</param>
    /// <param name="acceptanceOverride">Optional acceptance component that replaces the default policy.</param>
    public AdaptiveLargeNeighborhoodSearchOptimizer( // Creates the optimizer with the components it will use to execute a run.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialSolutionGenerator, // Generator that supplies the initial solution for a run.
        IEnumerable<AdaptiveLargeNeighborhoodDestroyOperator<TSolution,TRemoved>> destroyOperators, // Destroy operations available to the adaptive selection policy.
        IEnumerable<AdaptiveLargeNeighborhoodRepairOperator<TSolution,TRemoved>> repairOperators, // Repair operations available to the adaptive selection policy.
        IEqualityComparer<TSolution> solutionComparer, // Comparer used when deciding whether solutions are equivalent.
        ILargeNeighborhoodAcceptancePolicy? acceptanceOverride) // Optional acceptance component that replaces the default policy.
        : this( // Delegate initialization to the overload that takes the arguments below.
            initialSolutionGenerator, // Provide initialSolutionGenerator at input 1 to the delegated constructor.
            destroyOperators, // Provide destroyOperators at input 2 to the delegated constructor.
            repairOperators, // Provide repairOperators at input 3 to the delegated constructor.
            solutionComparer, // Provide solutionComparer at input 4 to the delegated constructor.
            acceptanceOverride, // Provide acceptanceOverride at input 5 to the delegated constructor.
            selectionStrategy: null) // Supply no value for argument 6 on this path.
    { // Establish the initial state of AdaptiveLargeNeighborhoodSearchOptimizer.
    } // Complete AdaptiveLargeNeighborhoodSearchOptimizer construction after its initialization steps.

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initialSolutionGenerator">Generator that supplies the initial solution for a run.</param>
    /// <param name="destroyOperators">Destroy operations available to the adaptive selection policy.</param>
    /// <param name="repairOperators">Repair operations available to the adaptive selection policy.</param>
    /// <param name="solutionComparer">Comparer used when deciding whether solutions are equivalent.</param>
    /// <param name="acceptanceOverride">Optional acceptance component that replaces the default policy.</param>
    /// <param name="selectionStrategy">Policy that selects the next operator or operator pair.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public AdaptiveLargeNeighborhoodSearchOptimizer( // Creates the optimizer with the components it will use to execute a run.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialSolutionGenerator, // Generator that supplies the initial solution for a run.
        IEnumerable<AdaptiveLargeNeighborhoodDestroyOperator<TSolution,TRemoved>> destroyOperators, // Destroy operations available to the adaptive selection policy.
        IEnumerable<AdaptiveLargeNeighborhoodRepairOperator<TSolution,TRemoved>> repairOperators, // Repair operations available to the adaptive selection policy.
        IEqualityComparer<TSolution> solutionComparer, // Comparer used when deciding whether solutions are equivalent.
        ILargeNeighborhoodAcceptancePolicy? acceptanceOverride, // Optional acceptance component that replaces the default policy.
        IAdaptiveLargeNeighborhoodOperatorSelectionStrategy? selectionStrategy) // Policy that selects the next operator or operator pair.
    { // Establish the initial state of AdaptiveLargeNeighborhoodSearchOptimizer.
        _initial = // Set the initial for later work on this path.
            initialSolutionGenerator ?? // Compute the next initial from the following expression.
            throw new ArgumentNullException(nameof(initialSolutionGenerator)); // Supply the fallback when the preferred value is unavailable.

        ArgumentNullException.ThrowIfNull(destroyOperators); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(repairOperators); // Apply the ThrowIfNull guard before using the current inputs.

        _destroyOperators = destroyOperators.ToArray(); // Replace the destroy operators with the value returned by ToArray.
        _repairOperators = repairOperators.ToArray(); // Replace the repair operators with the value returned by ToArray.

        _solutionComparer = // Set the solution comparer for later work on this path.
            solutionComparer ?? // Compute the next solution comparer from the following expression.
            throw new ArgumentNullException(nameof(solutionComparer)); // Supply the fallback when the preferred value is unavailable.

        _acceptanceOverride = // Set the acceptance override for later work on this path.
            acceptanceOverride; // Use this value for the acceptance override update.

        _selectionStrategy = // Set the selection strategy for later work on this path.
            selectionStrategy ?? // Compute the next selection strategy from the following expression.
            IndependentSegmentedRouletteOperatorSelectionStrategy.Instance; // Supply the fallback when the preferred value is unavailable.

        ValidateOperatorPool( // Check the preconditions enforced by ValidateOperatorPool before continuing.
            _destroyOperators.Select(item => item.Id), // Use the value computed by Select as an input to ValidateOperatorPool.
            "destroy"); // Supply the literal text used by ValidateOperatorPool on this path.

        ValidateOperatorPool( // Check the preconditions enforced by ValidateOperatorPool before continuing.
            _repairOperators.Select(item => item.Id), // Use the value computed by Select as an input to ValidateOperatorPool.
            "repair"); // Supply the literal text used by ValidateOperatorPool on this path.
    } // Complete AdaptiveLargeNeighborhoodSearchOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.AdaptiveLargeNeighborhoodSearch, // Set the id for later work on this path.
            Name = "Adaptive Large Neighborhood Search - Ropke-Pisinger", // Set the constructed object's name before using it.
            Acronym = "ALNS", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
            Families = MetaheuristicFamily.TrajectoryBased, // Set the constructed object's families before using it.
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.Neighborhood | // Compute the next mechanisms from the following expression.
                MetaheuristicMechanism.Trajectory | // Include this flag alongside the other capabilities described by the mask.
                MetaheuristicMechanism.Constructive | // Include this flag alongside the other capabilities described by the mask.
                MetaheuristicMechanism.MemoryBased | // Advertise the algorithm's use of retained search history.
                MetaheuristicMechanism.Adaptive, // Include this flag alongside the other capabilities described by the mask.
            SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
                SearchSpaceKind.Binary | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Integer | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Permutation | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Combinatorial | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Mixed, // Include mixed variable representations in the supported-space mask.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
            [ // Provide the following sequence in the order expected by its consumer.
                AdaptiveLargeNeighborhoodSearchReferences.RopkePisinger2006, // Include this entry in the order expected by the collection's consumer.
                AdaptiveLargeNeighborhoodSearchReferences.PisingerRopke2007 // Include this entry in the order expected by the collection's consumer.
            ] // Complete the sequence before passing its elements to the next operation.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public AdaptiveLargeNeighborhoodSearchParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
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
        AdaptiveLargeNeighborhoodSearchParameters parameters, // Algorithm-specific configuration for this run.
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

        ILargeNeighborhoodAcceptancePolicy acceptance = // Keep the acceptance local to the operation that uses it below.
            _acceptanceOverride ?? // Provide the initial value for the acceptance.
            new GeometricSimulatedAnnealingLargeNeighborhoodAcceptancePolicy( // Supply the fallback when the preferred value is unavailable.
                parameters.InitialTemperature, // Use the configured initial temperature for this operation.
                parameters.CoolingRate); // Use the configured cooling rate for this operation.

        IAdaptiveLargeNeighborhoodOperatorSelectionSession selectionSession = // Keep the selection session local to the operation that uses it below.
            _selectionStrategy.CreateSession( // Compute selection session from the inputs supplied in the following call.
                _destroyOperators.Length, // Use _destroyOperators's length as an input to CreateSession.
                _repairOperators.Length, // Use _repairOperators's length as an input to CreateSession.
                parameters); // Use the method-specific settings when building the requested state or component.

        var visited = // Keep the visited local to the operation that uses it below.
            new HashSet<TSolution>( // Construct the value used for visited before invoking its consumers.
                _solutionComparer); // Supply _solutionComparer as input 1 to HashSet<TSolution>.

        long destroyInvocations = 0; // Keep the destroy invocations local to the operation that uses it below.
        long repairInvocations = 0; // Keep the repair invocations local to the operation that uses it below.
        long acceptedCandidates = 0; // Keep the accepted candidates local to the operation that uses it below.
        long rejectedCandidates = 0; // Keep the rejected candidates local to the operation that uses it below.
        long segmentWeightUpdates = 0; // Keep the segment weight updates local to the operation that uses it below.

        var initialState = // Keep the initial state local to the operation that uses it below.
            CreateState( // Compute initial state from the inputs supplied in the following call.
                iterationsCompleted: 0, // Supply the iteration value explicitly at this interface boundary.
                segment: 1, // Set the segment input explicitly for CreateState.
                iterationInSegment: 0, // Supply the iteration value explicitly at this interface boundary.
                currentObjective: double.NaN, // Set the current objective input explicitly for CreateState.
                bestObjective: problem.Sense.WorstValue(), // Set the best objective input explicitly for CreateState.
                lastCandidateObjective: double.NaN, // Set the last candidate objective input explicitly for CreateState.
                destroyOperatorId: null, // Set the destroy operator id input explicitly for CreateState.
                repairOperatorId: null, // Set the repair operator id input explicitly for CreateState.
                destroyOperatorWeight: double.NaN, // Set the destroy operator weight input explicitly for CreateState.
                repairOperatorWeight: double.NaN, // Set the repair operator weight input explicitly for CreateState.
                lastReward: 0.0, // Set the last reward input explicitly for CreateState.
                lastCandidateAccepted: false, // Set the last candidate accepted input explicitly for CreateState.
                lastCandidateNovel: true, // Set the last candidate novel input explicitly for CreateState.
                destroyInvocations, // Carry the computed destroy invocations into CreateState.
                repairInvocations, // Carry the computed repair invocations into CreateState.
                acceptedCandidates, // Carry the computed accepted candidates into CreateState.
                rejectedCandidates, // Carry the computed rejected candidates into CreateState.
                segmentWeightUpdates); // Carry the computed segment weight updates into CreateState.

        context.Start(initialState); // Publish the initial algorithm state before recording search progress.

        TSolution current = // Compute the incumbent solution once for the operations that follow.
            _initial.Create( // Compute the incumbent solution using the operation and inputs below.
                problem, // Provide the objective and representation used to prepare the algorithm state.
                context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

        double currentObjective = // Compute the incumbent objective once for the operations that follow.
            context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                current, // Supply the incumbent solution to the evaluation operation.
                initialState); // Supply initialState as input 2 to Evaluate.

        RequireFiniteObjective(currentObjective); // Enforce the constraint checked by RequireFiniteObjective before using the value below.

        visited.Add( // Retain the supplied entry in the destination collection.
            solutionCloner.Clone( // Capture a copy for use independently of subsequent updates.
                current)); // Pass the incumbent solution to Clone.

        AdaptiveLargeNeighborhoodSearchState state = // Compute the current algorithm state once for the operations that follow.
            CreateState( // Compute the current algorithm state using the operation and inputs below.
                iterationsCompleted: 0, // Supply the iteration value explicitly at this interface boundary.
                segment: 1, // Set the segment input explicitly for CreateState.
                iterationInSegment: 0, // Supply the iteration value explicitly at this interface boundary.
                currentObjective, // Record the current incumbent objective in the progress snapshot.
                bestObjective: context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                lastCandidateObjective: currentObjective, // Record the current incumbent objective in the progress snapshot.
                destroyOperatorId: null, // Set the destroy operator id input explicitly for CreateState.
                repairOperatorId: null, // Set the repair operator id input explicitly for CreateState.
                destroyOperatorWeight: double.NaN, // Set the destroy operator weight input explicitly for CreateState.
                repairOperatorWeight: double.NaN, // Set the repair operator weight input explicitly for CreateState.
                lastReward: 0.0, // Set the last reward input explicitly for CreateState.
                lastCandidateAccepted: true, // Set the last candidate accepted input explicitly for CreateState.
                lastCandidateNovel: true, // Set the last candidate novel input explicitly for CreateState.
                destroyInvocations, // Carry the computed destroy invocations into CreateState.
                repairInvocations, // Carry the computed repair invocations into CreateState.
                acceptedCandidates, // Carry the computed accepted candidates into CreateState.
                rejectedCandidates, // Carry the computed rejected candidates into CreateState.
                segmentWeightUpdates); // Carry the computed segment weight updates into CreateState.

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

            AdaptiveLargeNeighborhoodOperatorSelection selection = // Keep the selection local to the operation that uses it below.
                selectionSession.Select( // Compute selection from the inputs supplied in the following call.
                    context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                    iteration); // Use the current iteration index when determining the next selection.

            int destroyIndex = // Record the destroy index for later lookup or update.
                selection.DestroyIndex; // Read the current destroy index into the local destroy index.

            int repairIndex = // Record the repair index for later lookup or update.
                selection.RepairIndex; // Read the current repair index into the local repair index.

            AdaptiveLargeNeighborhoodDestroyOperator<TSolution,TRemoved> destroy = // Keep the destroy local to the operation that uses it below.
                _destroyOperators[destroyIndex]; // Provide the initial value for the destroy.

            AdaptiveLargeNeighborhoodRepairOperator<TSolution,TRemoved> repair = // Keep the repair local to the operation that uses it below.
                _repairOperators[repairIndex]; // Provide the initial value for the repair.

            double bestBefore = // Keep the best before available while comparing subsequent candidates.
                context.State.BestFitness; // Read the current best fitness into the local best before.

            TSolution candidate = // Compute the candidate solution once for the operations that follow.
                solutionCloner.Clone( // Compute the candidate solution using the operation and inputs below.
                    current); // Pass the incumbent solution to Clone.

            TRemoved removed = // Keep the removed local to the operation that uses it below.
                destroy.Operator.Destroy( // Compute removed from the inputs supplied in the following call.
                    ref candidate, // Pass the candidate solution to Destroy.
                    parameters.DestructionSize, // Use the configured destruction size for this operation.
                    problem, // Pass the problem definition to Destroy.
                    context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

            destroyInvocations++; // Advance the destroy invocations after processing the current value.

            repair.Operator.Repair( // Perform the repair operation before continuing with this path.
                ref candidate, // Pass the candidate solution to the update or repair operation.
                in removed, // Pass removed by read-only reference to Repair.
                problem, // Pass the problem definition to the update or repair operation.
                context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

            repairInvocations++; // Advance the repair invocations after processing the current value.

            int segment = // Keep the segment local to the operation that uses it below.
                ((iteration - 1) / // Include this value in the accumulated sum.
                 parameters.SegmentLength) + // Use this denominator to scale the numerator.
                1; // Include this value in the accumulated sum.

            int iterationInSegment = // Keep the iteration in segment local to the operation that uses it below.
                ((iteration - 1) % // Include this value in the accumulated sum.
                 parameters.SegmentLength) + // Use this divisor to determine the remainder.
                1; // Include this value in the accumulated sum.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                CreateState( // Use the result of CreateState to refresh the state.
                    iterationsCompleted: iteration - 1, // Supply the iteration value explicitly at this interface boundary.
                    segment, // Carry the computed segment into CreateState.
                    iterationInSegment, // Carry the computed iteration in segment into CreateState.
                    currentObjective, // Record the current incumbent objective in the progress snapshot.
                    bestObjective: bestBefore, // Set the best objective input explicitly for CreateState.
                    lastCandidateObjective: double.NaN, // Set the last candidate objective input explicitly for CreateState.
                    destroyOperatorId: destroy.Id, // Set the destroy operator id input explicitly for CreateState.
                    repairOperatorId: repair.Id, // Set the repair operator id input explicitly for CreateState.
                    destroyOperatorWeight: selection.DestroySelectionMetric, // Set the destroy operator weight input explicitly for CreateState.
                    repairOperatorWeight: selection.RepairSelectionMetric, // Set the repair operator weight input explicitly for CreateState.
                    lastReward: 0.0, // Set the last reward input explicitly for CreateState.
                    lastCandidateAccepted: false, // Set the last candidate accepted input explicitly for CreateState.
                    lastCandidateNovel: false, // Set the last candidate novel input explicitly for CreateState.
                    destroyInvocations, // Carry the computed destroy invocations into CreateState.
                    repairInvocations, // Carry the computed repair invocations into CreateState.
                    acceptedCandidates, // Carry the computed accepted candidates into CreateState.
                    rejectedCandidates, // Carry the computed rejected candidates into CreateState.
                    segmentWeightUpdates); // Carry the computed segment weight updates into CreateState.

            double candidateObjective = // Compute the proposed candidate objective once for the operations that follow.
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    candidate, // Evaluate the proposed candidate through the run's accounting context.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            RequireFiniteObjective(candidateObjective); // Enforce the constraint checked by RequireFiniteObjective before using the value below.

            bool isNovel = // Keep the is novel local to the operation that uses it below.
                visited.Add( // Compute is novel from the inputs supplied in the following call.
                    solutionCloner.Clone( // Capture a copy for use independently of subsequent updates.
                        candidate)); // Pass the candidate solution to Clone.

            bool isNewGlobalBest = // Keep the is new global best local to the operation that uses it below.
                problem.Sense.IsBetter( // Compute is new global best from the inputs supplied in the following call.
                    candidateObjective, // Pass the proposed candidate objective to IsBetter.
                    bestBefore); // Supply bestBefore as input 2 to IsBetter.

            bool improvesCurrent = // Keep the improves current local to the operation that uses it below.
                problem.Sense.IsBetter( // Compute improves current from the inputs supplied in the following call.
                    candidateObjective, // Pass the proposed candidate objective to IsBetter.
                    currentObjective); // Pass the incumbent objective to IsBetter.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                state with // Produce the next snapshot by overriding selected fields of the current state.
                { // Select the fields overridden in the next snapshot.
                    BestObjective = context.State.BestFitness, // Set the constructed object's best objective before using it.
                    LastCandidateObjective = candidateObjective, // Set the constructed object's last candidate objective before using it.
                    LastCandidateNovel = isNovel // Set the constructed object's last candidate novel before using it.
                }; // Complete the initialized value before exposing it to subsequent work.

            stop = // Update the checkpoint decision for the current search step.
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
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
                    bestBefore); // Supply bestBefore as input 5 to LargeNeighborhoodAcceptanceContext.

            bool accepted = // Keep the accepted local to the operation that uses it below.
                acceptance.ShouldAccept( // Compute accepted from the inputs supplied in the following call.
                    in acceptanceContext, // Pass acceptanceContext by read-only reference to ShouldAccept.
                    context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

            double reward = // Keep the reward local to the operation that uses it below.
                AdaptiveLargeNeighborhoodAdaptation.DetermineReward( // Compute reward from the inputs supplied in the following call.
                    isNovel, // Supply isNovel as input 1 to DetermineReward.
                    isNewGlobalBest, // Supply isNewGlobalBest as input 2 to DetermineReward.
                    improvesCurrent, // Supply improvesCurrent as input 3 to DetermineReward.
                    accepted, // Supply accepted as input 4 to DetermineReward.
                    parameters); // Pass the method-specific settings to DetermineReward.

            selectionSession.RecordOutcome( // Run RecordOutcome at this point so subsequent work observes the recorded state.
                in selection, // Pass selection by read-only reference to RecordOutcome.
                reward); // Supply reward as input 2 to RecordOutcome.

            if (accepted) // Use the accepted flag to select this path.
            { // Keep the work that requires this condition separate from its alternative.
                current = candidate; // Update the incumbent solution for the current search step.
                currentObjective = candidateObjective; // Update the incumbent objective for the current search step.
                acceptedCandidates++; // Advance the accepted candidates after processing the current value.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                rejectedCandidates++; // Advance the rejected candidates after processing the current value.
            } // Finish the alternative path before continuing.

            selectionSession.CompleteIteration( // Perform the complete iteration operation before continuing with this path.
                iteration); // Carry the current iteration index across the search step boundary.

            segmentWeightUpdates = // Set the segment weight updates for later work on this path.
                selectionSession.SegmentUpdateCount; // Use this value for the segment weight updates update.

            AdaptiveLargeNeighborhoodOperatorSelection currentSelectionMetrics = // Keep the current selection metrics local to the operation that uses it below.
                selectionSession.GetCurrentSelectionMetrics( // Compute current selection metrics from the inputs supplied in the following call.
                    in selection, // Pass selection by read-only reference to GetCurrentSelectionMetrics.
                    iteration); // Use the current iteration index when determining the next selection.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                CreateState( // Use the result of CreateState to refresh the state.
                    iterationsCompleted: iteration, // Capture the current iteration index in the state snapshot.
                    segment, // Carry the computed segment into CreateState.
                    iterationInSegment, // Carry the computed iteration in segment into CreateState.
                    currentObjective, // Record the current incumbent objective in the progress snapshot.
                    bestObjective: context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                    lastCandidateObjective: candidateObjective, // Capture the proposed candidate objective in the state snapshot.
                    destroyOperatorId: destroy.Id, // Set the destroy operator id input explicitly for CreateState.
                    repairOperatorId: repair.Id, // Set the repair operator id input explicitly for CreateState.
                    destroyOperatorWeight: currentSelectionMetrics.DestroySelectionMetric, // Set the destroy operator weight input explicitly for CreateState.
                    repairOperatorWeight: currentSelectionMetrics.RepairSelectionMetric, // Set the repair operator weight input explicitly for CreateState.
                    lastReward: reward, // Set the last reward input explicitly for CreateState.
                    lastCandidateAccepted: accepted, // Set the last candidate accepted input explicitly for CreateState.
                    lastCandidateNovel: isNovel, // Set the last candidate novel input explicitly for CreateState.
                    destroyInvocations, // Carry the computed destroy invocations into CreateState.
                    repairInvocations, // Carry the computed repair invocations into CreateState.
                    acceptedCandidates, // Carry the computed accepted candidates into CreateState.
                    rejectedCandidates, // Carry the computed rejected candidates into CreateState.
                    segmentWeightUpdates); // Carry the computed segment weight updates into CreateState.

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
                "MaximumAdaptiveLargeNeighborhoodSearchIterations", // Supply the literal text used by Stop on this path.
                "The configured Adaptive Large Neighborhood Search iteration limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static void ValidateOperatorPool( // Check the supplied state or options before letting downstream operations use them.
        IEnumerable<string> ids, // Receive the ids through the IEnumerable<string> contract.
        string poolName) // Receive the pool name through the string contract.
    { // Check the preconditions handled by ValidateOperatorPool.
        string[] materialized = // Keep the materialized local to the operation that uses it below.
            ids.ToArray(); // Materialize the current sequence as an array for subsequent use.

        if (materialized.Length == 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                $"Adaptive LNS {poolName} operator pool must be non-empty."); // Report the diagnostic that identifies why this path cannot proceed.
        } // Continue into the operation only when the guard permits it.

        var seen = // Keep the seen local to the operation that uses it below.
            new HashSet<string>( // Construct the value used for seen before invoking its consumers.
                StringComparer.Ordinal); // Read the ordinal value for HashSet<string>.

        foreach (string id in materialized) // Process each id from the supplied sequence.
        { // Handle the current id from the input sequence.
            if (string.IsNullOrWhiteSpace(id)) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    $"Adaptive LNS {poolName} operator IDs must be non-empty."); // Report the diagnostic that identifies why this path cannot proceed.
            } // Continue into the operation only when the guard permits it.

            if (!seen.Add(id)) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    $"Adaptive LNS {poolName} operator ID '{id}' is duplicated."); // Report the diagnostic that identifies why this path cannot proceed.
            } // Continue into the operation only when the guard permits it.
        } // Finish the current id before advancing the sequence.
    } // Return normally once the applicable validation checks have passed.

    private static AdaptiveLargeNeighborhoodSearchState CreateState( // Construct the state consumed by the caller.
        int iterationsCompleted, // Receive the iterations completed through the int contract.
        int segment, // Receive the segment through the int contract.
        int iterationInSegment, // Receive the iteration in segment through the int contract.
        double currentObjective, // Receive the objective already associated with the incumbent solution.
        double bestObjective, // Use the best objective recorded so far supplied by the caller.
        double lastCandidateObjective, // Receive the last candidate objective through the double contract.
        string? destroyOperatorId, // Receive the destroy operator id through the string? contract.
        string? repairOperatorId, // Receive the repair operator id through the string? contract.
        double destroyOperatorWeight, // Receive the destroy operator weight through the double contract.
        double repairOperatorWeight, // Receive the repair operator weight through the double contract.
        double lastReward, // Receive the last reward through the double contract.
        bool lastCandidateAccepted, // Receive the last candidate accepted through the bool contract.
        bool lastCandidateNovel, // Receive the last candidate novel through the bool contract.
        long destroyInvocations, // Receive the destroy invocations through the long contract.
        long repairInvocations, // Receive the repair invocations through the long contract.
        long acceptedCandidates, // Receive the accepted candidates through the long contract.
        long rejectedCandidates, // Receive the rejected candidates through the long contract.
        long segmentWeightUpdates) => // Receive the segment weight updates through the long contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            iterationsCompleted, // Supply iterationsCompleted as input 1 to the enclosing constructor.
            segment, // Supply segment as input 2 to the enclosing constructor.
            iterationInSegment, // Supply iterationInSegment as input 3 to the enclosing constructor.
            currentObjective, // Initialize the constructed value using the incumbent objective.
            bestObjective, // Initialize the constructed value using the best objective recorded so far.
            lastCandidateObjective, // Supply lastCandidateObjective as input 6 to the enclosing constructor.
            destroyOperatorId, // Supply destroyOperatorId as input 7 to the enclosing constructor.
            repairOperatorId, // Supply repairOperatorId as input 8 to the enclosing constructor.
            destroyOperatorWeight, // Supply destroyOperatorWeight as input 9 to the enclosing constructor.
            repairOperatorWeight, // Supply repairOperatorWeight as input 10 to the enclosing constructor.
            lastReward, // Supply lastReward as input 11 to the enclosing constructor.
            lastCandidateAccepted, // Supply lastCandidateAccepted as input 12 to the enclosing constructor.
            lastCandidateNovel, // Supply lastCandidateNovel as input 13 to the enclosing constructor.
            destroyInvocations, // Supply destroyInvocations as input 14 to the enclosing constructor.
            repairInvocations, // Supply repairInvocations as input 15 to the enclosing constructor.
            acceptedCandidates, // Supply acceptedCandidates as input 16 to the enclosing constructor.
            rejectedCandidates, // Supply rejectedCandidates as input 17 to the enclosing constructor.
            segmentWeightUpdates); // Supply segmentWeightUpdates as input 18 to the enclosing constructor.

    private static void RequireFiniteObjective( // Guard objective processing against NaN and infinite scores.
        double objective) // Use the objective value supplied by the caller.
    { // Limit intermediate state for RequireFiniteObjective to the current operation.
        if (!double.IsFinite(objective)) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Adaptive Large Neighborhood Search requires finite objective values."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.
    } // Return control to the caller after RequireFiniteObjective completes.
} // End the scope of the members that make up AdaptiveLargeNeighborhoodSearchOptimizer.
