using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.ScatterSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.ScatterSearch namespace.

/// <summary>
/// Generic Scatter Search foundation implementing the five-method template:
/// diversification generation, improvement, reference-set update,
/// subset generation and solution combination.
/// </summary>
public sealed class ScatterSearchOptimizer<TSolution> : // Keep the state and operations for ScatterSearchOptimizer together.
    IMetaheuristic<TSolution,ScatterSearchParameters> // Provide the IMetaheuristic<TSolution,ScatterSearchParameters> contract through this implementation.
{ // Keep the implementation and owned state for ScatterSearchOptimizer within this type.
    private readonly IScatterSearchDiversificationGenerationMethod<TSolution> _diversification; // Keep the diversification as state owned by this type.
    private readonly IScatterSearchImprovementMethod<TSolution>? _improvement; // Keep the improvement as state owned by this type.
    private readonly IScatterSearchReferenceSetUpdateMethod<TSolution> _referenceSetUpdate; // Keep the reference set update as state owned by this type.
    private readonly IScatterSearchSubsetGenerationMethod<TSolution> _subsetGeneration; // Keep the subset generation as state owned by this type.
    private readonly IScatterSearchSolutionCombinationMethod<TSolution> _combination; // Keep the combination as state owned by this type.
    private readonly IScatterSearchDistance<TSolution> _distance; // Keep the distance as state owned by this type.
    private readonly IScatterSearchReferenceSetRebuildingMethod<TSolution>? _referenceSetRebuilding; // Keep the reference set rebuilding as state owned by this type.

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="diversification">Procedure used to produce diversified solutions.</param>
    /// <param name="combination">Procedure used to combine selected reference points.</param>
    /// <param name="distance">Distance function or component used to compare solutions.</param>
    /// <param name="improvement">Improvement method or callback applied to the candidate.</param>
    public ScatterSearchOptimizer( // Creates the optimizer with the components it will use to execute a run.
        IScatterSearchDiversificationGenerationMethod<TSolution> diversification, // Procedure used to produce diversified solutions.
        IScatterSearchSolutionCombinationMethod<TSolution> combination, // Procedure used to combine selected reference points.
        IScatterSearchDistance<TSolution> distance, // Distance function or component used to compare solutions.
        IScatterSearchImprovementMethod<TSolution>? improvement = null) // Improvement method or callback applied to the candidate.
        : this( // Delegate initialization to the overload that takes the arguments below.
            diversification, // Provide diversification at input 1 to the delegated constructor.
            improvement, // Provide improvement at input 2 to the delegated constructor.
            new ClassicalScatterSearchReferenceSetUpdateMethod<TSolution>(), // Construct the value consumed as argument 3.
            new PairwiseNewScatterSearchSubsetGenerationMethod<TSolution>(), // Construct the value consumed as argument 4.
            combination, // Provide combination at input 5 to the delegated constructor.
            distance) // Provide the computed distance at input 6 to the delegated constructor.
    { // Establish the initial state of ScatterSearchOptimizer.
    } // Complete ScatterSearchOptimizer construction after its initialization steps.

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="diversification">Procedure used to produce diversified solutions.</param>
    /// <param name="improvement">Improvement method or callback applied to the candidate.</param>
    /// <param name="referenceSetUpdate">Policy used to incorporate candidates into the reference set.</param>
    /// <param name="subsetGeneration">Procedure used to select subsets for solution combination.</param>
    /// <param name="combination">Procedure used to combine selected reference points.</param>
    /// <param name="distance">Distance function or component used to compare solutions.</param>
    public ScatterSearchOptimizer( // Creates the optimizer with the components it will use to execute a run.
        IScatterSearchDiversificationGenerationMethod<TSolution> diversification, // Procedure used to produce diversified solutions.
        IScatterSearchImprovementMethod<TSolution>? improvement, // Improvement method or callback applied to the candidate.
        IScatterSearchReferenceSetUpdateMethod<TSolution> referenceSetUpdate, // Policy used to incorporate candidates into the reference set.
        IScatterSearchSubsetGenerationMethod<TSolution> subsetGeneration, // Procedure used to select subsets for solution combination.
        IScatterSearchSolutionCombinationMethod<TSolution> combination, // Procedure used to combine selected reference points.
        IScatterSearchDistance<TSolution> distance) // Distance function or component used to compare solutions.
        : this( // Delegate initialization to the overload that takes the arguments below.
            diversification, // Provide diversification at input 1 to the delegated constructor.
            improvement, // Provide improvement at input 2 to the delegated constructor.
            referenceSetUpdate, // Provide referenceSetUpdate at input 3 to the delegated constructor.
            subsetGeneration, // Provide subsetGeneration at input 4 to the delegated constructor.
            combination, // Provide combination at input 5 to the delegated constructor.
            distance, // Provide the computed distance at input 6 to the delegated constructor.
            referenceSetRebuilding: null) // Supply no value for argument 7 on this path.
    { // Establish the initial state of ScatterSearchOptimizer.
    } // Complete ScatterSearchOptimizer construction after its initialization steps.

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="diversification">Procedure used to produce diversified solutions.</param>
    /// <param name="improvement">Improvement method or callback applied to the candidate.</param>
    /// <param name="referenceSetUpdate">Policy used to incorporate candidates into the reference set.</param>
    /// <param name="subsetGeneration">Procedure used to select subsets for solution combination.</param>
    /// <param name="combination">Procedure used to combine selected reference points.</param>
    /// <param name="distance">Distance function or component used to compare solutions.</param>
    /// <param name="referenceSetRebuilding">Optional procedure used to rebuild the reference set.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public ScatterSearchOptimizer( // Creates the optimizer with the components it will use to execute a run.
        IScatterSearchDiversificationGenerationMethod<TSolution> diversification, // Procedure used to produce diversified solutions.
        IScatterSearchImprovementMethod<TSolution>? improvement, // Improvement method or callback applied to the candidate.
        IScatterSearchReferenceSetUpdateMethod<TSolution> referenceSetUpdate, // Policy used to incorporate candidates into the reference set.
        IScatterSearchSubsetGenerationMethod<TSolution> subsetGeneration, // Procedure used to select subsets for solution combination.
        IScatterSearchSolutionCombinationMethod<TSolution> combination, // Procedure used to combine selected reference points.
        IScatterSearchDistance<TSolution> distance, // Distance function or component used to compare solutions.
        IScatterSearchReferenceSetRebuildingMethod<TSolution>? referenceSetRebuilding) // Optional procedure used to rebuild the reference set.
    { // Establish the initial state of ScatterSearchOptimizer.
        _diversification = // Set the diversification for later work on this path.
            diversification ?? // Compute the next diversification from the following expression.
            throw new ArgumentNullException(nameof(diversification)); // Supply the fallback when the preferred value is unavailable.

        _improvement = // Set the improvement for later work on this path.
            improvement; // Use this value for the improvement update.

        _referenceSetUpdate = // Set the reference set update for later work on this path.
            referenceSetUpdate ?? // Compute the next reference set update from the following expression.
            throw new ArgumentNullException(nameof(referenceSetUpdate)); // Supply the fallback when the preferred value is unavailable.

        _subsetGeneration = // Set the subset generation for later work on this path.
            subsetGeneration ?? // Compute the next subset generation from the following expression.
            throw new ArgumentNullException(nameof(subsetGeneration)); // Supply the fallback when the preferred value is unavailable.

        _combination = // Set the combination for later work on this path.
            combination ?? // Compute the next combination from the following expression.
            throw new ArgumentNullException(nameof(combination)); // Supply the fallback when the preferred value is unavailable.

        _distance = // Update the computed distance for the current search step.
            distance ?? // Compute the next distance from the following expression.
            throw new ArgumentNullException(nameof(distance)); // Supply the fallback when the preferred value is unavailable.

        _referenceSetRebuilding = // Set the reference set rebuilding for later work on this path.
            referenceSetRebuilding; // Use this value for the reference set rebuilding update.
    } // Complete ScatterSearchOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = "scatter-search-marti-laguna-glover-2006", // Set the id for later work on this path.
        Name = "Scatter Search", // Set the constructed object's name before using it.
        Acronym = "SS", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
        Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
        Mechanisms = // Record the operational mechanisms exposed in the descriptor.
            MetaheuristicMechanism.EvolutionaryOperators | // Compute the next mechanisms from the following expression.
            MetaheuristicMechanism.MemoryBased | // Advertise the algorithm's use of retained search history.
            MetaheuristicMechanism.Constructive, // Include this flag alongside the other capabilities described by the mask.
        SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
            SearchSpaceKind.Continuous | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Binary | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Integer | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Permutation | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Combinatorial | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Mixed, // Include mixed variable representations in the supported-space mask.
        IsStochastic = false, // Set the constructed object's is stochastic before using it.
        References = // Associate the descriptor with its existing scientific reference records.
        [ // Provide the following sequence in the order expected by its consumer.
            ScatterSearchReferences.MartiLagunaGlover2006, // Include this entry in the order expected by the collection's consumer.
            ScatterSearchReferences.LagunaMarti2003, // Include this entry in the order expected by the collection's consumer.
            ScatterSearchReferences.GloverLagunaMarti2004 // Include this entry in the order expected by the collection's consumer.
        ] // Complete the sequence before passing its elements to the next operation.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public ScatterSearchParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        ScatterSearchParameters parameters, // Algorithm-specific configuration for this run.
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

        int diversificationEvaluated = 0; // Keep the diversification evaluated local to the operation that uses it below.
        long subsetsGenerated = 0; // Keep the subsets generated local to the operation that uses it below.
        long combinedEvaluated = 0; // Keep the combined evaluated local to the operation that uses it below.
        long referenceSetUpdates = 0; // Keep the reference set updates local to the operation that uses it below.
        long improvementInvocations = 0; // Keep the improvement invocations local to the operation that uses it below.
        int referenceSetRebuilds = 0; // Keep the reference set rebuilds local to the operation that uses it below.

        var state = // Keep the state local to the operation that uses it below.
            new ScatterSearchState( // Construct the value used for the current algorithm state before invoking its consumers.
                0, // Supply this fixed value at argument 1 of ScatterSearchState.
                0, // Supply this fixed value at argument 2 of ScatterSearchState.
                0, // Supply this fixed value at argument 3 of ScatterSearchState.
                0, // Supply this fixed value at argument 4 of ScatterSearchState.
                0, // Supply this fixed value at argument 5 of ScatterSearchState.
                0, // Supply this fixed value at argument 6 of ScatterSearchState.
                0, // Supply this fixed value at argument 7 of ScatterSearchState.
                0); // Supply this fixed value at argument 8 of ScatterSearchState.

        context.Start(state); // Publish the initial state before advancing the search.

        var population = // Keep the population local to the operation that uses it below.
            new List<ScatterSearchReferencePoint<TSolution>>( // Construct the value used for the parent population before invoking its consumers.
                parameters.DiversificationPopulationSize); // Use the configured diversification population size for this operation.

        for (int i = 0; i < parameters.DiversificationPopulationSize; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            TSolution solution = // Compute the solution representation once for the operations that follow.
                _diversification.Generate( // Compute the solution representation using the operation and inputs below.
                    problem, // Pass the problem definition to Generate.
                    context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

            if (_improvement is not null) // Use the completed condition to select whether this branch may proceed.
            { // Use the optional input only after verifying that it was supplied.
                _improvement.Improve( // Perform the improve operation before continuing with this path.
                    ref solution, // Pass the solution representation to Improve.
                    problem, // Pass the problem definition to Improve.
                    context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

                improvementInvocations++; // Advance the improvement invocations after processing the current value.
            } // Rejoin the common path after processing the available optional input.

            double objective = // Keep the candidate's scalar objective for the comparison or update below.
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    solution, // Supply the solution representation to the evaluation operation.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            diversificationEvaluated++; // Advance the diversification evaluated after processing the current value.

            population.Add( // Retain the supplied entry in the destination collection.
                new ScatterSearchReferencePoint<TSolution>( // Construct the value consumed as input 1 to Add.
                    solutionCloner.Clone(solution), // Capture a copy for use independently of subsequent updates.
                    objective, // Pass the objective value to ScatterSearchReferencePoint<TSolution>.
                    isNew: true)); // Set the is new input explicitly for ScatterSearchReferencePoint<TSolution>.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new ScatterSearchState( // Use this value for the state update.
                    0, // Supply this fixed value at argument 1 of ScatterSearchState.
                    diversificationEvaluated, // Carry the computed diversification evaluated into ScatterSearchState.
                    0, // Supply this fixed value at argument 3 of ScatterSearchState.
                    0, // Supply this fixed value at argument 4 of ScatterSearchState.
                    subsetsGenerated, // Carry the computed subsets generated into ScatterSearchState.
                    combinedEvaluated, // Carry the computed combined evaluated into ScatterSearchState.
                    referenceSetUpdates, // Carry the computed reference set updates into ScatterSearchState.
                    improvementInvocations); // Carry the computed improvement invocations into ScatterSearchState.

            StoppingDecision initialStop = // Keep the initial stop local to the operation that uses it below.
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (initialStop.ShouldStop) // Use the configured stopping decision before performing more search work.
                return context.Complete(initialStop, state); // Finalize optimization through the shared context so its accounting is retained.
        } // Finish the current indexed update before advancing i.

        var referenceSet = // Keep the reference set local to the operation that uses it below.
            new List<ScatterSearchReferencePoint<TSolution>>( // Construct the value used for reference set before invoking its consumers.
                parameters.ReferenceSetSize); // Use the configured reference set size for this operation.

        _referenceSetUpdate.Initialize( // Prepare state through Initialize before consuming it.
            referenceSet, // Supply referenceSet as input 1 to Initialize.
            population, // Use the parent population when building the requested state or component.
            parameters.ReferenceSetSize, // Use the configured reference set size for this operation.
            parameters.QualityReferenceSetSize, // Use the configured quality reference set size for this operation.
            _distance, // Use the computed distance when building the requested state or component.
            problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
            solutionCloner); // Use the caller's snapshot policy when retaining candidate state.

        state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
            CreateState( // Use the result of CreateState to refresh the state.
                0, // Use this fixed numeric input at argument 1 of CreateState.
                diversificationEvaluated, // Carry the computed diversification evaluated into CreateState.
                referenceSet, // Carry the computed reference set into CreateState.
                subsetsGenerated, // Carry the computed subsets generated into CreateState.
                combinedEvaluated, // Carry the computed combined evaluated into CreateState.
                referenceSetUpdates, // Carry the computed reference set updates into CreateState.
                improvementInvocations); // Carry the computed improvement invocations into CreateState.

        StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
            context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.

        for (int iteration = 1; // Index this pass using the configured iteration limit as its boundary.
             iteration <= parameters.MaximumIterations; // Keep this pass within the range ending at parameters.MaximumIterations.
             iteration++) // Advance the current iteration index after accounting for the current item.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            IReadOnlyList<ScatterSearchSubset<TSolution>> subsets = // Keep the subsets local to the operation that uses it below.
                _subsetGeneration.Generate(referenceSet); // Use the result of Generate as the subsets for subsequent work.

            subsetsGenerated += // Accumulate this contribution in the subsets generated.
                subsets.Count; // Use this value for the subsets generated update.

            foreach (ScatterSearchReferencePoint<TSolution> point in referenceSet) // Process each point from the supplied sequence.
                point.IsNew = false; // Update the is new on the existing instance.

            if (subsets.Count == 0) // Apply the case that requires these values to match.
            { // Apply the case selected by the size of the inputs or current state.
                state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                    CreateState( // Use the result of CreateState to refresh the state.
                        iteration - 1, // Pass the difference of these values to CreateState.
                        diversificationEvaluated, // Carry the computed diversification evaluated into CreateState.
                        referenceSet, // Carry the computed reference set into CreateState.
                        subsetsGenerated, // Carry the computed subsets generated into CreateState.
                        combinedEvaluated, // Carry the computed combined evaluated into CreateState.
                        referenceSetUpdates, // Carry the computed reference set updates into CreateState.
                        improvementInvocations); // Carry the computed improvement invocations into CreateState.

                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                        "ReferenceSetStable", // Supply the literal text used by Stop on this path.
                        "No new reference subset remains to be combined."), // Supply the literal text used by Stop on this path.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Finish processing the size-dependent case.

            long updatesBeforeIteration = // Keep the updates before iteration local to the operation that uses it below.
                referenceSetUpdates; // Keep referenceSetUpdates as the initial updates before iteration for this operation.

            bool refreshImmediately = false; // Keep the refresh immediately local to the operation that uses it below.

            foreach (ScatterSearchSubset<TSolution> subset in subsets) // Process each subset from the supplied sequence.
            { // Handle the current subset from the input sequence.
                IEnumerable<TSolution> combined = // Keep the combined local to the operation that uses it below.
                    _combination.Combine( // Provide the initial value for the combined.
                        subset, // Supply subset as input 1 to Combine.
                        problem, // Pass the problem definition to Combine.
                        context.Random) ?? // Use the run-owned random stream instead of drawing from unrelated state.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "The Scatter Search combination method returned null."); // Supply this fixed value at argument 1 of InvalidOperationException.

                foreach (TSolution rawCandidate in combined) // Process each raw candidate from the supplied sequence.
                { // Handle the current rawCandidate from the input sequence.
                    cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                    // A combination method may return a RefSet-owned object.
                    // Clone before optional improvement so domain code cannot mutate
                    // a reference solution through aliasing.
                    TSolution candidate = // Compute the candidate solution once for the operations that follow.
                        solutionCloner.Clone(rawCandidate); // Compute the candidate solution using the operation and inputs below.

                    if (_improvement is not null) // Use the completed condition to select whether this branch may proceed.
                    { // Use the optional input only after verifying that it was supplied.
                        _improvement.Improve( // Perform the improve operation before continuing with this path.
                            ref candidate, // Pass the candidate solution to Improve.
                            problem, // Pass the problem definition to Improve.
                            context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

                        improvementInvocations++; // Advance the improvement invocations after processing the current value.
                    } // Rejoin the common path after processing the available optional input.

                    state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                        CreateState( // Use the result of CreateState to refresh the state.
                            iteration - 1, // Pass the difference of these values to CreateState.
                            diversificationEvaluated, // Carry the computed diversification evaluated into CreateState.
                            referenceSet, // Carry the computed reference set into CreateState.
                            subsetsGenerated, // Carry the computed subsets generated into CreateState.
                            combinedEvaluated, // Carry the computed combined evaluated into CreateState.
                            referenceSetUpdates, // Carry the computed reference set updates into CreateState.
                            improvementInvocations); // Carry the computed improvement invocations into CreateState.

                    double objective = // Keep the candidate's scalar objective for the comparison or update below.
                        context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                            candidate, // Evaluate the proposed candidate through the run's accounting context.
                            state); // Supply the algorithm's state snapshot for this lifecycle operation.

                    combinedEvaluated++; // Advance the combined evaluated after processing the current value.

                    var candidatePoint = // Keep the candidate point local to the operation that uses it below.
                        new ScatterSearchReferencePoint<TSolution>( // Construct the value used for candidate point before invoking its consumers.
                            candidate, // Pass the candidate solution to ScatterSearchReferencePoint<TSolution>.
                            objective, // Pass the objective value to ScatterSearchReferencePoint<TSolution>.
                            isNew: true); // Set the is new input explicitly for ScatterSearchReferencePoint<TSolution>.

                    if (_referenceSetUpdate.TryUpdate( // Use the predicate's outcome to decide whether to enter the guarded work.
                            referenceSet, // Supply referenceSet as input 1 to TryUpdate.
                            candidatePoint, // Supply candidatePoint as input 2 to TryUpdate.
                            _distance, // Pass the computed distance to TryUpdate.
                            problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                            solutionCloner)) // Pass the solution snapshot policy to TryUpdate.
                    { // Keep the work that depends on this condition within the guarded path.
                        referenceSetUpdates++; // Advance the reference set updates after processing the current value.

                        if (parameters.ReferenceSetRefreshMode == // Apply the case that requires these values to match.
                            ScatterSearchReferenceSetRefreshMode.DynamicImmediate) // Compare the preceding value against this reference.
                        { // Keep the work that depends on this condition within the guarded path.
                            refreshImmediately = true; // Set the refresh immediately for later work on this path.
                        } // Rejoin the enclosing operation after handling this condition.
                    } // Rejoin the enclosing operation after handling this condition.

                    state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                        CreateState( // Use the result of CreateState to refresh the state.
                            iteration - 1, // Pass the difference of these values to CreateState.
                            diversificationEvaluated, // Carry the computed diversification evaluated into CreateState.
                            referenceSet, // Carry the computed reference set into CreateState.
                            subsetsGenerated, // Carry the computed subsets generated into CreateState.
                            combinedEvaluated, // Carry the computed combined evaluated into CreateState.
                            referenceSetUpdates, // Carry the computed reference set updates into CreateState.
                            improvementInvocations); // Carry the computed improvement invocations into CreateState.

                    stop = // Update the checkpoint decision for the current search step.
                        context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

                    if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                        return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.

                    if (refreshImmediately) // Use the refresh immediately flag to select this path.
                        break; // End the current traversal once this branch establishes its outcome.
                } // Finish the current rawCandidate before advancing the sequence.

                if (refreshImmediately) // Use the refresh immediately flag to select this path.
                    break; // End the current traversal once this branch establishes its outcome.
            } // Finish the current subset before advancing the sequence.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                CreateState( // Use the result of CreateState to refresh the state.
                    iteration, // Capture the current iteration index in the state snapshot.
                    diversificationEvaluated, // Carry the computed diversification evaluated into CreateState.
                    referenceSet, // Carry the computed reference set into CreateState.
                    subsetsGenerated, // Carry the computed subsets generated into CreateState.
                    combinedEvaluated, // Carry the computed combined evaluated into CreateState.
                    referenceSetUpdates, // Carry the computed reference set updates into CreateState.
                    improvementInvocations); // Carry the computed improvement invocations into CreateState.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                state); // Publish the algorithm-specific state after completing this iteration.

            stop = // Update the checkpoint decision for the current search step.
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.

            if (refreshImmediately) // Use the refresh immediately flag to select this path.
                continue; // Leave this entry out of the remaining work for the current pass.

            if (referenceSetUpdates == updatesBeforeIteration) // Apply the case that requires these values to match.
            { // Keep the work that depends on this condition within the guarded path.
                if (_referenceSetRebuilding is not null && // Require all the stated predicates before taking this branch.
                    referenceSetRebuilds < parameters.MaximumReferenceSetRebuilds) // Require this additional predicate before entering the guarded branch.
                { // Keep the work that depends on this condition within the guarded path.
                    var rebuildPopulation = // Keep the rebuild population local to the operation that uses it below.
                        new List<ScatterSearchReferencePoint<TSolution>>( // Construct the value used for rebuild population before invoking its consumers.
                            parameters.RebuildDiversificationPopulationSize); // Use the configured rebuild diversification population size for this operation.

                    for (int rebuildIndex = 0; // Process the indexed range using rebuildIndex to select the current entry.
                         rebuildIndex < parameters.RebuildDiversificationPopulationSize; // Keep this pass within the range ending at parameters.RebuildDiversificationPopulationSize.
                         rebuildIndex++) // Advance the rebuild index before processing the next candidate.
                    { // Process the current item selected by the rebuildIndex index.
                        cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                        TSolution rebuildSolution = // Keep the rebuild solution local to the operation that uses it below.
                            _diversification.Generate( // Compute rebuild solution from the inputs supplied in the following call.
                                problem, // Pass the problem definition to Generate.
                                context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

                        if (_improvement is not null) // Use the completed condition to select whether this branch may proceed.
                        { // Use the optional input only after verifying that it was supplied.
                            _improvement.Improve( // Perform the improve operation before continuing with this path.
                                ref rebuildSolution, // Allow Improve to update rebuildSolution in the caller's storage.
                                problem, // Pass the problem definition to Improve.
                                context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

                            improvementInvocations++; // Advance the improvement invocations after processing the current value.
                        } // Rejoin the common path after processing the available optional input.

                        double rebuildObjective = // Keep the rebuild objective local to the operation that uses it below.
                            context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                                rebuildSolution, // Supply rebuildSolution as input 1 to Evaluate.
                                state); // Supply the algorithm's state snapshot for this lifecycle operation.

                        diversificationEvaluated++; // Advance the diversification evaluated after processing the current value.

                        rebuildPopulation.Add( // Retain the supplied entry in the destination collection.
                            new ScatterSearchReferencePoint<TSolution>( // Construct the value consumed as input 1 to Add.
                                solutionCloner.Clone(rebuildSolution), // Capture a copy for use independently of subsequent updates.
                                rebuildObjective, // Supply rebuildObjective as input 2 to ScatterSearchReferencePoint<TSolution>.
                                isNew: true)); // Set the is new input explicitly for ScatterSearchReferencePoint<TSolution>.

                        state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                            CreateState( // Use the result of CreateState to refresh the state.
                                iteration, // Capture the current iteration index in the state snapshot.
                                diversificationEvaluated, // Carry the computed diversification evaluated into CreateState.
                                referenceSet, // Carry the computed reference set into CreateState.
                                subsetsGenerated, // Carry the computed subsets generated into CreateState.
                                combinedEvaluated, // Carry the computed combined evaluated into CreateState.
                                referenceSetUpdates, // Carry the computed reference set updates into CreateState.
                                improvementInvocations); // Carry the computed improvement invocations into CreateState.

                        StoppingDecision rebuildStop = // Keep the rebuild stop local to the operation that uses it below.
                            context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

                        if (rebuildStop.ShouldStop) // Use the configured stopping decision before performing more search work.
                            return context.Complete(rebuildStop, state); // Finalize optimization through the shared context so its accounting is retained.
                    } // Finish the current indexed update before advancing rebuildIndex.

                    if (_referenceSetRebuilding.TryRebuild( // Use the predicate's outcome to decide whether to enter the guarded work.
                            referenceSet, // Supply referenceSet as input 1 to TryRebuild.
                            rebuildPopulation, // Supply rebuildPopulation as input 2 to TryRebuild.
                            parameters.QualityReferenceSetSize, // Use the configured quality reference set size for this operation.
                            _distance, // Pass the computed distance to TryRebuild.
                            problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                            solutionCloner)) // Pass the solution snapshot policy to TryRebuild.
                    { // Keep the work that depends on this condition within the guarded path.
                        referenceSetRebuilds++; // Advance the reference set rebuilds after processing the current value.
                        continue; // Leave this entry out of the remaining work for the current pass.
                    } // Rejoin the enclosing operation after handling this condition.
                } // Rejoin the enclosing operation after handling this condition.

                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                        "ReferenceSetStable", // Supply the literal text used by Stop on this path.
                        "The complete Scatter Search round produced no accepted RefSet update and no enabled RefSet rebuild refreshed the search."), // Supply the literal text used by Stop on this path.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Rejoin the enclosing operation after handling this condition.
        } // Finish the current indexed update before advancing iteration.

        state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
            CreateState( // Use the result of CreateState to refresh the state.
                parameters.MaximumIterations, // Capture the configured iteration limit in the state snapshot.
                diversificationEvaluated, // Carry the computed diversification evaluated into CreateState.
                referenceSet, // Carry the computed reference set into CreateState.
                subsetsGenerated, // Carry the computed subsets generated into CreateState.
                combinedEvaluated, // Carry the computed combined evaluated into CreateState.
                referenceSetUpdates, // Carry the computed reference set updates into CreateState.
                improvementInvocations); // Carry the computed improvement invocations into CreateState.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumScatterSearchIterations", // Supply the literal text used by Stop on this path.
                "The configured Scatter Search round limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static ScatterSearchState CreateState( // Construct the state consumed by the caller.
        int iterationsCompleted, // Receive the iterations completed through the int contract.
        int diversificationEvaluated, // Receive the diversification evaluated through the int contract.
        IReadOnlyList<ScatterSearchReferencePoint<TSolution>> referenceSet, // Receive the reference set through the IReadOnlyList<ScatterSearchReferencePoint<TSolution>> contract.
        long subsetsGenerated, // Receive the subsets generated through the long contract.
        long combinedEvaluated, // Receive the combined evaluated through the long contract.
        long referenceSetUpdates, // Receive the reference set updates through the long contract.
        long improvementInvocations) // Receive the improvement invocations through the long contract.
    { // Prepare the inputs and configuration assembled by CreateState.
        int newReferenceSolutions = // Keep the new reference solutions local to the operation that uses it below.
            referenceSet.Count( // Compute new reference solutions from the inputs supplied in the following call.
                static point => point.IsNew); // Provide the callback that supplies this argument's behavior when invoked.

        return new ScatterSearchState( // Package this path's result using ScatterSearchState.
            iterationsCompleted, // Carry the computed iterations completed into ScatterSearchState.
            diversificationEvaluated, // Carry the computed diversification evaluated into ScatterSearchState.
            referenceSet.Count, // Read the count value for ScatterSearchState.
            newReferenceSolutions, // Carry the computed new reference solutions into ScatterSearchState.
            subsetsGenerated, // Carry the computed subsets generated into ScatterSearchState.
            combinedEvaluated, // Carry the computed combined evaluated into ScatterSearchState.
            referenceSetUpdates, // Carry the computed reference set updates into ScatterSearchState.
            improvementInvocations); // Carry the computed improvement invocations into ScatterSearchState.
    } // Finish construction before returning the requested component or value.
} // End the scope of the members that make up ScatterSearchOptimizer.
