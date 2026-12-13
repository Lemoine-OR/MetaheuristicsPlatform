using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.AntColony; // Keep the following types in the MetaheuristicsPlatform.Algorithms.AntColony namespace.

/// <summary>
/// Generic MAX-MIN Ant System of Stutzle and Hoos (2000).
/// </summary>
public sealed class MaxMinAntSystemOptimizer< // Keep the state and operations for MaxMinAntSystemOptimizer together.
    TSolution, // Keep the implementation generic over TSolution.
    TComponent, // Keep the implementation generic over TComponent.
    TPheromoneKey, // Keep the implementation generic over TPheromoneKey.
    TEnumerator> : // Keep the implementation generic over TEnumerator.
    IMetaheuristic<TSolution, MaxMinAntSystemParameters> // Provide the IMetaheuristic<TSolution, MaxMinAntSystemParameters> contract through this implementation.
    where TPheromoneKey : notnull // Require TPheromoneKey to satisfy the operations used by this generic implementation.
    where TEnumerator : struct, IAntColonyCandidateEnumerator<TComponent> // Require TEnumerator to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for MaxMinAntSystemOptimizer within this type.
    private readonly AntSystemConstructionEngine< // Keep the construction as state owned by this type.
        TSolution,TComponent,TPheromoneKey,TEnumerator> _construction; // Bind AntSystemConstructionEngine's generic slot 1 to TSolution.
    private readonly IAntSystemDepositPolicy<TSolution> _depositPolicy; // Keep the deposit policy as state owned by this type.
    private readonly IEqualityComparer<TPheromoneKey>? _pheromoneKeyComparer; // Keep the pheromone key comparer as state owned by this type.

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="constructionModel">Problem-specific model used to construct candidate solutions.</param>
    /// <param name="depositPolicy">Policy that computes pheromone deposits.</param>
    /// <param name="pheromoneKeyComparer">Optional equality comparer for pheromone keys.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public MaxMinAntSystemOptimizer( // Creates the optimizer with the components it will use to execute a run.
        IAntColonyConstructionModel< // Problem-specific model used to construct candidate solutions.
            TSolution,TComponent,TPheromoneKey,TEnumerator> constructionModel, // Bind IAntColonyConstructionModel's generic slot 1 to TSolution.
        IAntSystemDepositPolicy<TSolution> depositPolicy, // Policy that computes pheromone deposits.
        IEqualityComparer<TPheromoneKey>? pheromoneKeyComparer = null) // Optional equality comparer for pheromone keys.
    { // Establish the initial state of MaxMinAntSystemOptimizer.
        _construction = // Set the construction for later work on this path.
            new AntSystemConstructionEngine< // Use this value for the construction update.
                TSolution,TComponent,TPheromoneKey,TEnumerator>( // Bind AntSystemConstructionEngine's generic slot 1 to TSolution.
                constructionModel ?? // Use the fallback when the preferred value is absent.
                throw new ArgumentNullException(nameof(constructionModel))); // Supply the fallback when the preferred value is unavailable.

        _depositPolicy = // Set the deposit policy for later work on this path.
            depositPolicy ?? // Compute the next deposit policy from the following expression.
            throw new ArgumentNullException(nameof(depositPolicy)); // Supply the fallback when the preferred value is unavailable.

        _pheromoneKeyComparer = pheromoneKeyComparer; // Set the pheromone key comparer for later work on this path.
    } // Complete MaxMinAntSystemOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = MetaheuristicAlgorithmIds.MaxMinAntSystem, // Set the id for later work on this path.
        Name = "MAX-MIN Ant System - Stutzle-Hoos", // Set the constructed object's name before using it.
        Acronym = "MMAS", // Set the constructed object's acronym before using it.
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
        References = [ AntSystemReferences.StutzleHoos2000 ] // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public MaxMinAntSystemParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        MaxMinAntSystemParameters parameters, // Algorithm-specific configuration for this run.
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

        var pheromones = // Keep the pheromones local to the operation that uses it below.
            new AntSystemPheromoneMemory<TPheromoneKey>( // Construct the value used for pheromones before invoking its consumers.
                parameters.InitialPheromone, // Use the configured initial pheromone for this operation.
                parameters.EvaporationRate, // Use the configured evaporation rate for this operation.
                _pheromoneKeyComparer, // Supply _pheromoneKeyComparer as input 3 to AntSystemPheromoneMemory<TPheromoneKey>.
                parameters.MinimumPheromone, // Use the configured minimum pheromone for this operation.
                parameters.MaximumPheromone); // Use the configured maximum pheromone for this operation.

        AdvancedAntColonyState state = default; // Keep the state local to the operation that uses it below.
        context.Start(state); // Publish the initial state before advancing the search.

        TSolution? globalBestSolution = default; // Keep the global best solution local to the operation that uses it below.
        IReadOnlyList<TPheromoneKey>? globalBestPath = null; // Keep the global best path local to the operation that uses it below.
        double globalBestObjective = problem.Sense.WorstValue(); // Keep the global best objective local to the operation that uses it below.
        bool hasGlobalBest = false; // Keep the has global best local to the operation that uses it below.

        long antsConstructed = 0; // Keep the ants constructed local to the operation that uses it below.
        long constructionSteps = 0; // Keep the construction steps local to the operation that uses it below.
        long transitionEvaluations = 0; // Keep the transition evaluations local to the operation that uses it below.
        long globalUpdates = 0; // Keep the global updates local to the operation that uses it below.
        int restarts = 0; // Keep the restarts local to the operation that uses it below.
        int nonImproving = 0; // Keep the non improving local to the operation that uses it below.

        for (int iteration = 1; // Index this pass using the configured iteration limit as its boundary.
             iteration <= parameters.MaximumIterations; // Keep this pass within the range ending at parameters.MaximumIterations.
             iteration++) // Advance the current iteration index after accounting for the current item.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            TSolution? iterationBestSolution = default; // Keep the iteration best solution local to the operation that uses it below.
            IReadOnlyList<TPheromoneKey>? iterationBestPath = null; // Keep the iteration best path local to the operation that uses it below.
            double iterationBestObjective = problem.Sense.WorstValue(); // Keep the iteration best objective local to the operation that uses it below.
            bool hasIterationBest = false; // Keep the has iteration best local to the operation that uses it below.
            bool improvedThisIteration = false; // Keep the improved this iteration local to the operation that uses it below.

            for (int ant = 0; ant < parameters.AntCount; ant++) // Process the indexed range using ant to select the current entry.
            { // Process the current item selected by the ant index.
                AntColonyConstructionResult<TSolution,TPheromoneKey> construction = // Keep the construction local to the operation that uses it below.
                    _construction.Construct( // Compute construction from the inputs supplied in the following call.
                        problem, // Pass the problem definition to Construct.
                        context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                        pheromones, // Supply pheromones as input 3 to Construct.
                        parameters.Alpha, // Use the configured alpha for this operation.
                        parameters.Beta, // Use the configured beta for this operation.
                        parameters.MaximumConstructionSteps, // Use the configured maximum construction steps for this operation.
                        cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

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
                    0, // Supply this fixed value at argument 7 of AdvancedAntColonyState.
                    restarts, // Carry the computed restarts into AdvancedAntColonyState.
                    nonImproving, // Carry the computed non improving into AdvancedAntColonyState.
                    hasIterationBest ? iterationBestObjective : null); // Select the argument value according to the condition of this call path.

                double objective = // Keep the candidate's scalar objective for the comparison or update below.
                    context.Evaluate(construction.Solution, state); // Compute the objective value using the operation and inputs below.

                if (!hasIterationBest || // Take this branch when any of the stated alternatives holds.
                    problem.Sense.IsBetter(objective, iterationBestObjective)) // Allow this alternative condition to satisfy the check.
                { // Enter the replacement path only for a better objective under the configured sense.
                    iterationBestObjective = objective; // Set the iteration best objective for later work on this path.
                    iterationBestSolution = solutionCloner.Clone(construction.Solution); // Replace the iteration best solution with the value returned by Clone.
                    iterationBestPath = construction.PheromoneKeys.ToArray(); // Replace the iteration best path with the value returned by ToArray.
                    hasIterationBest = true; // Set the has iteration best for later work on this path.
                } // Keep the improvement update within the successful comparison branch.

                if (!hasGlobalBest || // Take this branch when any of the stated alternatives holds.
                    problem.Sense.IsBetter(objective, globalBestObjective)) // Allow this alternative condition to satisfy the check.
                { // Enter the replacement path only for a better objective under the configured sense.
                    globalBestObjective = objective; // Set the global best objective for later work on this path.
                    globalBestSolution = solutionCloner.Clone(construction.Solution); // Update the global best solution for the current search step.
                    globalBestPath = construction.PheromoneKeys.ToArray(); // Replace the global best path with the value returned by ToArray.
                    hasGlobalBest = true; // Set the has global best for later work on this path.
                    improvedThisIteration = true; // Set the improved this iteration for later work on this path.
                } // Keep the improvement update within the successful comparison branch.

                StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                    context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
                } // Keep the early return scoped to a positive stop decision.
            } // Finish the current indexed update before advancing ant.

            if (!hasIterationBest || // Reject the invalid input or state before the remaining operation can use it.
                iterationBestSolution is null || // Allow this alternative condition to satisfy the check.
                iterationBestPath is null || // Allow this alternative condition to satisfy the check.
                !hasGlobalBest || // Allow this alternative condition to satisfy the check.
                globalBestSolution is null || // Allow this alternative condition to satisfy the check.
                globalBestPath is null) // Allow this alternative condition to satisfy the check.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "MMAS completed a colony without a valid best solution."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Continue into the operation only when the guard permits it.

            pheromones.Evaporate(); // Perform the evaporate operation before continuing with this path.

            TSolution reinforcementSolution; // Reserve the local reinforcement solution for the value established below.
            IReadOnlyList<TPheromoneKey> reinforcementPath; // Reserve the local reinforcement path for the value established below.
            double reinforcementObjective; // Reserve the local reinforcement objective for the value established below.

            if (parameters.BestSource == // Apply the case that requires these values to match.
                MaxMinAntSystemBestSource.IterationBest) // Compare the preceding value against this reference.
            { // Keep the work that requires this condition separate from its alternative.
                reinforcementSolution = iterationBestSolution; // Set the reinforcement solution for later work on this path.
                reinforcementPath = iterationBestPath; // Set the reinforcement path for later work on this path.
                reinforcementObjective = iterationBestObjective; // Set the reinforcement objective for later work on this path.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                reinforcementSolution = globalBestSolution; // Set the reinforcement solution for later work on this path.
                reinforcementPath = globalBestPath; // Set the reinforcement path for later work on this path.
                reinforcementObjective = globalBestObjective; // Set the reinforcement objective for later work on this path.
            } // Finish the alternative path before continuing.

            double deposit = // Keep the deposit local to the operation that uses it below.
                _depositPolicy.GetDeposit( // Compute deposit from the inputs supplied in the following call.
                    in reinforcementSolution, // Pass reinforcementSolution by read-only reference to GetDeposit.
                    reinforcementObjective, // Supply reinforcementObjective as input 2 to GetDeposit.
                    0, // Use this fixed numeric input at argument 3 of GetDeposit.
                    1, // Use this fixed numeric input at argument 4 of GetDeposit.
                    problem); // Pass the problem definition to GetDeposit.

            if (!double.IsFinite(deposit) || deposit < 0.0) // Reject the invalid input or state before the remaining operation can use it.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "MMAS deposit policy returned an invalid deposit."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Keep the validation failure inside the guard condition.

            foreach (TPheromoneKey key in reinforcementPath) // Process each key from the supplied sequence.
            { // Handle the current key from the input sequence.
                pheromones.Deposit(key, deposit); // Perform the deposit operation before continuing with this path.
                globalUpdates++; // Advance the global updates after processing the current value.
            } // Finish the current key before advancing the sequence.

            nonImproving = // Set the non improving for later work on this path.
                improvedThisIteration // Select the next non improving through the condition below.
                    ? 0 // Use this value when the preceding condition holds.
                    : nonImproving + 1; // Use this alternative when the preceding condition fails.

            if (parameters.RestartAfterNonImprovingIterations > 0 && // Require all the stated predicates before taking this branch.
                nonImproving >= parameters.RestartAfterNonImprovingIterations) // Require this additional predicate before entering the guarded branch.
            { // Keep the work that depends on this condition within the guarded path.
                pheromones.Reset(); // Prepare state through Reset before consuming it.
                restarts++; // Advance the restarts after processing the current value.
                nonImproving = 0; // Set the non improving for later work on this path.
            } // Rejoin the enclosing operation after handling this condition.

            state = new AdvancedAntColonyState( // Update the current algorithm state for the current search step.
                iteration, // Capture the current iteration index in the state snapshot.
                antsConstructed, // Carry the computed ants constructed into AdvancedAntColonyState.
                constructionSteps, // Carry the computed construction steps into AdvancedAntColonyState.
                transitionEvaluations, // Carry the computed transition evaluations into AdvancedAntColonyState.
                pheromones.Count, // Read the count value for AdvancedAntColonyState.
                globalUpdates, // Carry the computed global updates into AdvancedAntColonyState.
                0, // Supply this fixed value at argument 7 of AdvancedAntColonyState.
                restarts, // Carry the computed restarts into AdvancedAntColonyState.
                nonImproving, // Carry the computed non improving into AdvancedAntColonyState.
                iterationBestObjective); // Carry the computed iteration best objective into AdvancedAntColonyState.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                iterationBestObjective, // Supply iterationBestObjective as input 1 to CompleteIteration.
                state); // Publish the algorithm-specific state after completing this iteration.

            StoppingDecision iterationStop = // Keep the iteration stop local to the operation that uses it below.
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (iterationStop.ShouldStop) // Honor the stopping decision before starting another iteration.
            { // Honor the current stop decision before attempting more search work.
                return context.Complete(iterationStop, state); // Finalize optimization through the shared context so its accounting is retained.
            } // Keep the termination handling within the positive stop branch.
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumMaxMinAntSystemIterations", // Supply the literal text used by Stop on this path.
                "The configured MAX-MIN Ant System iteration limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.
} // End the scope of the members that make up MaxMinAntSystemOptimizer.
