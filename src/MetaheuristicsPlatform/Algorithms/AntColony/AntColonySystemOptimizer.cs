using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.AntColony; // Keep the following types in the MetaheuristicsPlatform.Algorithms.AntColony namespace.

/// <summary>
/// Generic Ant Colony System of Dorigo and Gambardella (1997).
/// </summary>
public sealed class AntColonySystemOptimizer< // Keep the state and operations for AntColonySystemOptimizer together.
    TSolution, // Keep the implementation generic over TSolution.
    TComponent, // Keep the implementation generic over TComponent.
    TPheromoneKey, // Keep the implementation generic over TPheromoneKey.
    TEnumerator> : // Keep the implementation generic over TEnumerator.
    IMetaheuristic<TSolution, AntColonySystemParameters> // Provide the IMetaheuristic<TSolution, AntColonySystemParameters> contract through this implementation.
    where TPheromoneKey : notnull // Require TPheromoneKey to satisfy the operations used by this generic implementation.
    where TEnumerator : struct, IAntColonyCandidateEnumerator<TComponent> // Require TEnumerator to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for AntColonySystemOptimizer within this type.
    private readonly AntSystemConstructionEngine< // Keep the construction as state owned by this type.
        TSolution,TComponent,TPheromoneKey,TEnumerator> _construction; // Bind AntSystemConstructionEngine's generic slot 1 to TSolution.
    private readonly IAntSystemDepositPolicy<TSolution> _depositPolicy; // Keep the deposit policy as state owned by this type.
    private readonly IEqualityComparer<TPheromoneKey>? _pheromoneKeyComparer; // Keep the pheromone key comparer as state owned by this type.

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="constructionModel">Problem-specific model used to construct candidate solutions.</param>
    /// <param name="depositPolicy">Policy that computes pheromone deposits.</param>
    /// <param name="pheromoneKeyComparer">Optional equality comparer for pheromone keys.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public AntColonySystemOptimizer( // Creates the optimizer with the components it will use to execute a run.
        IAntColonyConstructionModel< // Problem-specific model used to construct candidate solutions.
            TSolution,TComponent,TPheromoneKey,TEnumerator> constructionModel, // Bind IAntColonyConstructionModel's generic slot 1 to TSolution.
        IAntSystemDepositPolicy<TSolution> depositPolicy, // Policy that computes pheromone deposits.
        IEqualityComparer<TPheromoneKey>? pheromoneKeyComparer = null) // Optional equality comparer for pheromone keys.
    { // Establish the initial state of AntColonySystemOptimizer.
        _construction = // Set the construction for later work on this path.
            new AntSystemConstructionEngine< // Use this value for the construction update.
                TSolution,TComponent,TPheromoneKey,TEnumerator>( // Bind AntSystemConstructionEngine's generic slot 1 to TSolution.
                constructionModel ?? // Use the fallback when the preferred value is absent.
                throw new ArgumentNullException(nameof(constructionModel))); // Supply the fallback when the preferred value is unavailable.

        _depositPolicy = // Set the deposit policy for later work on this path.
            depositPolicy ?? // Compute the next deposit policy from the following expression.
            throw new ArgumentNullException(nameof(depositPolicy)); // Supply the fallback when the preferred value is unavailable.

        _pheromoneKeyComparer = pheromoneKeyComparer; // Set the pheromone key comparer for later work on this path.
    } // Complete AntColonySystemOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = MetaheuristicAlgorithmIds.AntColonySystem, // Set the id for later work on this path.
        Name = "Ant Colony System - Dorigo-Gambardella", // Set the constructed object's name before using it.
        Acronym = "ACS", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
        Families = // Group the implementation under the scientific families listed below.
            MetaheuristicFamily.SwarmIntelligence | // Compute the next families from the following expression.
            MetaheuristicFamily.Constructive, // Include this flag alongside the other capabilities described by the mask.
        Mechanisms = // Record the operational mechanisms exposed in the descriptor.
            MetaheuristicMechanism.Swarm | // Compute the next mechanisms from the following expression.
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
        References = [ AntSystemReferences.DorigoGambardella1997 ] // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public AntColonySystemParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        AntColonySystemParameters parameters, // Algorithm-specific configuration for this run.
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

        // ACS does not globally evaporate every trail at every iteration:
        // local updates affect traversed keys and global update affects the
        // best-so-far path only.
        var pheromones = // Keep the pheromones local to the operation that uses it below.
            new AntSystemPheromoneMemory<TPheromoneKey>( // Construct the value used for pheromones before invoking its consumers.
                parameters.InitialPheromone, // Use the configured initial pheromone for this operation.
                evaporationRate: 0.0, // Set the evaporation rate input explicitly for AntSystemPheromoneMemory<TPheromoneKey>.
                _pheromoneKeyComparer); // Supply _pheromoneKeyComparer as input 3 to AntSystemPheromoneMemory<TPheromoneKey>.

        AdvancedAntColonyState state = default; // Keep the state local to the operation that uses it below.
        context.Start(state); // Publish the initial state before advancing the search.

        TSolution? bestSolution = default; // Keep the best solution available while comparing subsequent candidates.
        IReadOnlyList<TPheromoneKey>? bestPath = null; // Keep the best path available while comparing subsequent candidates.
        double bestObjective = problem.Sense.WorstValue(); // Compute the best objective recorded so far once for the operations that follow.
        bool hasBest = false; // Keep the has best local to the operation that uses it below.

        long antsConstructed = 0; // Keep the ants constructed local to the operation that uses it below.
        long constructionSteps = 0; // Keep the construction steps local to the operation that uses it below.
        long transitionEvaluations = 0; // Keep the transition evaluations local to the operation that uses it below.
        long globalUpdates = 0; // Keep the global updates local to the operation that uses it below.
        long localUpdates = 0; // Keep the local updates local to the operation that uses it below.
        int nonImproving = 0; // Keep the non improving local to the operation that uses it below.

        for (int iteration = 1; // Index this pass using the configured iteration limit as its boundary.
             iteration <= parameters.MaximumIterations; // Keep this pass within the range ending at parameters.MaximumIterations.
             iteration++) // Advance the current iteration index after accounting for the current item.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            double? iterationBest = null; // Keep the iteration best local to the operation that uses it below.
            bool improvedThisIteration = false; // Keep the improved this iteration local to the operation that uses it below.

            for (int ant = 0; ant < parameters.AntCount; ant++) // Process the indexed range using ant to select the current entry.
            { // Process the current item selected by the ant index.
                AntColonyConstructionResult<TSolution,TPheromoneKey> construction = // Keep the construction local to the operation that uses it below.
                    _construction.Construct( // Compute construction from the inputs supplied in the following call.
                        problem, // Pass the problem definition to Construct.
                        context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                        pheromones, // Supply pheromones as input 3 to Construct.
                        alpha: 1.0, // Set the alpha input explicitly for Construct.
                        beta: parameters.Beta, // Use the configured beta for this operation.
                        maximumConstructionSteps: parameters.MaximumConstructionSteps, // Use the configured maximum construction steps for this operation.
                        cancellationToken, // Pass the caller's cancellation signal to Construct.
                        exploitationProbability: parameters.ExploitationProbability, // Use the configured exploitation probability for this operation.
                        selectedKeyUpdate: // Set the selected key update input explicitly for Construct.
                            key => // Supply a callback that the enclosing operation invokes with its current input.
                            { // Keep the callback's work scoped to the current invocation.
                                double current = pheromones.Get(key); // Compute the incumbent solution once for the operations that follow.
                                double updated = // Keep the updated local to the operation that uses it below.
                                    (1.0 - parameters.LocalUpdateRate) * current + // Provide the initial value for the updated.
                                    parameters.LocalUpdateRate * parameters.InitialPheromone; // Add this contribution to the preceding terms.
                                pheromones.Set(key, updated); // Perform the set operation before continuing with this path.
                                localUpdates++; // Advance the local updates after processing the current value.
                            }); // Finish supplying the callback before returning from the enclosing call.

                antsConstructed++; // Advance the ants constructed after processing the current value.
                constructionSteps += construction.ConstructionSteps; // Accumulate this contribution in the construction steps.
                transitionEvaluations += construction.TransitionEvaluations; // Accumulate this contribution in the transition evaluations.

                state = new AdvancedAntColonyState( // Update the current algorithm state for the current search step.
                    iteration - 1, // Pass the difference of these values to AdvancedAntColonyState.
                    antsConstructed, // Carry the computed ants constructed into AdvancedAntColonyState.
                    constructionSteps, // Carry the computed construction steps into AdvancedAntColonyState.
                    transitionEvaluations, // Carry the computed transition evaluations into AdvancedAntColonyState.
                    pheromones.Count, // Read the count value for AdvancedAntColonyState.
                    globalUpdates, // Carry the computed global updates into AdvancedAntColonyState.
                    localUpdates, // Carry the computed local updates into AdvancedAntColonyState.
                    0, // Supply this fixed value at argument 8 of AdvancedAntColonyState.
                    nonImproving, // Carry the computed non improving into AdvancedAntColonyState.
                    iterationBest); // Carry the computed iteration best into AdvancedAntColonyState.

                double objective = // Keep the candidate's scalar objective for the comparison or update below.
                    context.Evaluate(construction.Solution, state); // Compute the objective value using the operation and inputs below.

                if (!iterationBest.HasValue || // Take this branch when any of the stated alternatives holds.
                    problem.Sense.IsBetter(objective, iterationBest.Value)) // Allow this alternative condition to satisfy the check.
                { // Enter the replacement path only for a better objective under the configured sense.
                    iterationBest = objective; // Set the iteration best for later work on this path.
                } // Keep the improvement update within the successful comparison branch.

                if (!hasBest || // Take this branch when any of the stated alternatives holds.
                    problem.Sense.IsBetter(objective, bestObjective)) // Allow this alternative condition to satisfy the check.
                { // Enter the replacement path only for a better objective under the configured sense.
                    bestObjective = objective; // Update the best objective recorded so far for the current search step.
                    bestSolution = solutionCloner.Clone(construction.Solution); // Update the best solution retained so far for the current search step.
                    bestPath = construction.PheromoneKeys.ToArray(); // Replace the best path with the value returned by ToArray.
                    hasBest = true; // Set the has best for later work on this path.
                    improvedThisIteration = true; // Set the improved this iteration for later work on this path.
                } // Keep the improvement update within the successful comparison branch.

                StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                    context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
                } // Keep the early return scoped to a positive stop decision.
            } // Finish the current indexed update before advancing ant.

            if (!hasBest || bestSolution is null || bestPath is null) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "ACS completed a colony without a valid best solution."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Continue into the operation only when the guard permits it.

            double delta = // Keep the delta local to the operation that uses it below.
                _depositPolicy.GetDeposit( // Compute delta from the inputs supplied in the following call.
                    in bestSolution, // Pass the best solution retained so far to GetDeposit.
                    bestObjective, // Pass the best objective recorded so far to GetDeposit.
                    0, // Use this fixed numeric input at argument 3 of GetDeposit.
                    1, // Use this fixed numeric input at argument 4 of GetDeposit.
                    problem); // Pass the problem definition to GetDeposit.

            if (!double.IsFinite(delta) || delta < 0.0) // Reject the invalid input or state before the remaining operation can use it.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "ACS deposit policy returned an invalid global deposit."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Keep the validation failure inside the guard condition.

            foreach (TPheromoneKey key in bestPath) // Process each key from the supplied sequence.
            { // Handle the current key from the input sequence.
                double current = pheromones.Get(key); // Compute the incumbent solution once for the operations that follow.
                double updated = // Keep the updated local to the operation that uses it below.
                    (1.0 - parameters.GlobalEvaporationRate) * current + // Provide the initial value for the updated.
                    parameters.GlobalEvaporationRate * delta; // Add this contribution to the preceding terms.
                pheromones.Set(key, updated); // Perform the set operation before continuing with this path.
                globalUpdates++; // Advance the global updates after processing the current value.
            } // Finish the current key before advancing the sequence.

            nonImproving = // Set the non improving for later work on this path.
                improvedThisIteration // Select the next non improving through the condition below.
                    ? 0 // Use this value when the preceding condition holds.
                    : nonImproving + 1; // Use this alternative when the preceding condition fails.

            state = new AdvancedAntColonyState( // Update the current algorithm state for the current search step.
                iteration, // Capture the current iteration index in the state snapshot.
                antsConstructed, // Carry the computed ants constructed into AdvancedAntColonyState.
                constructionSteps, // Carry the computed construction steps into AdvancedAntColonyState.
                transitionEvaluations, // Carry the computed transition evaluations into AdvancedAntColonyState.
                pheromones.Count, // Read the count value for AdvancedAntColonyState.
                globalUpdates, // Carry the computed global updates into AdvancedAntColonyState.
                localUpdates, // Carry the computed local updates into AdvancedAntColonyState.
                0, // Supply this fixed value at argument 8 of AdvancedAntColonyState.
                nonImproving, // Carry the computed non improving into AdvancedAntColonyState.
                iterationBest); // Carry the computed iteration best into AdvancedAntColonyState.

            context.CompleteIteration(iterationBest, state); // Perform the complete iteration operation before continuing with this path.

            StoppingDecision iterationStop = // Keep the iteration stop local to the operation that uses it below.
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (iterationStop.ShouldStop) // Honor the stopping decision before starting another iteration.
            { // Honor the current stop decision before attempting more search work.
                return context.Complete(iterationStop, state); // Finalize optimization through the shared context so its accounting is retained.
            } // Keep the termination handling within the positive stop branch.
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumAntColonySystemIterations", // Supply the literal text used by Stop on this path.
                "The configured Ant Colony System iteration limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.
} // End the scope of the members that make up AntColonySystemOptimizer.
