using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.AntColony; // Keep the following types in the MetaheuristicsPlatform.Algorithms.AntColony namespace.

/// <summary>
/// Generic canonical Ant System foundation of Dorigo, Maniezzo and Colorni.
/// Multiple ants construct complete solutions using proportional pheromone/heuristic
/// transitions. After every complete colony iteration, pheromone evaporates and every
/// ant contributes through the configured deposit policy.
/// </summary>
public sealed class AntSystemOptimizer< // Keep the state and operations for AntSystemOptimizer together.
    TSolution, // Keep the implementation generic over TSolution.
    TComponent, // Keep the implementation generic over TComponent.
    TPheromoneKey, // Keep the implementation generic over TPheromoneKey.
    TEnumerator> : // Keep the implementation generic over TEnumerator.
    IMetaheuristic<TSolution, AntSystemParameters> // Provide the IMetaheuristic<TSolution, AntSystemParameters> contract through this implementation.
    where TPheromoneKey : notnull // Require TPheromoneKey to satisfy the operations used by this generic implementation.
    where TEnumerator : struct, IAntColonyCandidateEnumerator<TComponent> // Require TEnumerator to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for AntSystemOptimizer within this type.
    private readonly AntSystemConstructionEngine< // Keep the construction as state owned by this type.
        TSolution, // Bind AntSystemConstructionEngine's generic slot 1 to TSolution.
        TComponent, // Bind AntSystemConstructionEngine's generic slot 2 to TComponent.
        TPheromoneKey, // Bind AntSystemConstructionEngine's generic slot 3 to TPheromoneKey.
        TEnumerator> _construction; // Bind AntSystemConstructionEngine's generic slot 4 to TEnumerator.

    private readonly IAntSystemDepositPolicy<TSolution> _depositPolicy; // Keep the deposit policy as state owned by this type.
    private readonly IEqualityComparer<TPheromoneKey>? _pheromoneKeyComparer; // Keep the pheromone key comparer as state owned by this type.

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="constructionModel">Problem-specific model used to construct candidate solutions.</param>
    /// <param name="depositPolicy">Policy that computes pheromone deposits.</param>
    /// <param name="pheromoneKeyComparer">Optional equality comparer for pheromone keys.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public AntSystemOptimizer( // Creates the optimizer with the components it will use to execute a run.
        IAntColonyConstructionModel< // Problem-specific model used to construct candidate solutions.
            TSolution, // Problem-specific model used to construct candidate solutions.
            TComponent, // Problem-specific model used to construct candidate solutions.
            TPheromoneKey, // Problem-specific model used to construct candidate solutions.
            TEnumerator> constructionModel, // Bind IAntColonyConstructionModel's generic slot 4 to TEnumerator.
        IAntSystemDepositPolicy<TSolution> depositPolicy, // Policy that computes pheromone deposits.
        IEqualityComparer<TPheromoneKey>? pheromoneKeyComparer = null) // Optional equality comparer for pheromone keys.
    { // Establish the initial state of AntSystemOptimizer.
        _construction = // Set the construction for later work on this path.
            new AntSystemConstructionEngine< // Use this value for the construction update.
                TSolution, // Bind AntSystemConstructionEngine's generic slot 1 to TSolution.
                TComponent, // Bind AntSystemConstructionEngine's generic slot 2 to TComponent.
                TPheromoneKey, // Bind AntSystemConstructionEngine's generic slot 3 to TPheromoneKey.
                TEnumerator>( // Bind AntSystemConstructionEngine's generic slot 4 to TEnumerator.
                constructionModel ?? // Use the fallback when the preferred value is absent.
                throw new ArgumentNullException(nameof(constructionModel))); // Supply the fallback when the preferred value is unavailable.

        _depositPolicy = // Set the deposit policy for later work on this path.
            depositPolicy ?? // Compute the next deposit policy from the following expression.
            throw new ArgumentNullException(nameof(depositPolicy)); // Supply the fallback when the preferred value is unavailable.

        _pheromoneKeyComparer = pheromoneKeyComparer; // Set the pheromone key comparer for later work on this path.
    } // Complete AntSystemOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = MetaheuristicAlgorithmIds.AntSystem, // Set the id for later work on this path.
        Name = "Ant System - Dorigo-Maniezzo-Colorni", // Set the constructed object's name before using it.
        Acronym = "AS", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
        Families = // Group the implementation under the scientific families listed below.
            MetaheuristicFamily.SwarmIntelligence | // Compute the next families from the following expression.
            MetaheuristicFamily.Constructive, // Include this flag alongside the other capabilities described by the mask.
        Mechanisms = // Record the operational mechanisms exposed in the descriptor.
            MetaheuristicMechanism.Swarm | // Compute the next mechanisms from the following expression.
            MetaheuristicMechanism.Constructive | // Include this flag alongside the other capabilities described by the mask.
            MetaheuristicMechanism.MemoryBased, // Include this flag alongside the other capabilities described by the mask.
        SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
            SearchSpaceKind.Binary | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Integer | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Permutation | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Combinatorial | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Mixed, // Include mixed variable representations in the supported-space mask.
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = // Associate the descriptor with its existing scientific reference records.
        [ // Provide the following sequence in the order expected by its consumer.
            AntSystemReferences.DorigoManiezzoColorni1996 // Include this entry in the order expected by the collection's consumer.
        ] // Complete the sequence before passing its elements to the next operation.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public AntSystemParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        AntSystemParameters parameters, // Algorithm-specific configuration for this run.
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
                _pheromoneKeyComparer); // Supply _pheromoneKeyComparer as input 3 to AntSystemPheromoneMemory<TPheromoneKey>.

        var state = // Keep the state local to the operation that uses it below.
            new AntSystemState( // Construct the value used for the current algorithm state before invoking its consumers.
                IterationsCompleted: 0, // Supply the iteration value explicitly at this interface boundary.
                AntsConstructed: 0, // Set the ants constructed input explicitly for AntSystemState.
                ConstructionSteps: 0, // Set the construction steps input explicitly for AntSystemState.
                TransitionEvaluations: 0, // Supply the objective-call accounting for this operation or result.
                PheromoneEntries: 0, // Set the pheromone entries input explicitly for AntSystemState.
                EvaporationRounds: 0, // Set the evaporation rounds input explicitly for AntSystemState.
                PheromoneDepositApplications: 0, // Set the pheromone deposit applications input explicitly for AntSystemState.
                LastIterationBestObjective: null); // Supply the iteration value explicitly at this interface boundary.

        context.Start(state); // Publish the initial state before advancing the search.

        long antsConstructed = 0; // Keep the ants constructed local to the operation that uses it below.
        long constructionSteps = 0; // Keep the construction steps local to the operation that uses it below.
        long transitionEvaluations = 0; // Keep the transition evaluations local to the operation that uses it below.
        long depositApplications = 0; // Keep the deposit applications local to the operation that uses it below.

        for (int iteration = 1; // Index this pass using the configured iteration limit as its boundary.
             iteration <= parameters.MaximumIterations; // Keep this pass within the range ending at parameters.MaximumIterations.
             iteration++) // Advance the current iteration index after accounting for the current item.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            var colony = // Keep the colony local to the operation that uses it below.
                new List<CompletedAnt>( // Construct the value used for colony before invoking its consumers.
                    parameters.AntCount); // Use the configured ant count for this operation.

            double? iterationBest = null; // Keep the iteration best local to the operation that uses it below.

            for (int ant = 0; // Process the indexed range using ant to select the current entry.
                 ant < parameters.AntCount; // Keep this pass within the range ending at parameters.AntCount.
                 ant++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the ant index.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                AntColonyConstructionResult<TSolution, TPheromoneKey> construction = // Keep the construction local to the operation that uses it below.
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

                state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                    new AntSystemState( // Use this value for the state update.
                        iteration - 1, // Pass the difference of these values to AntSystemState.
                        antsConstructed, // Carry the computed ants constructed into AntSystemState.
                        constructionSteps, // Carry the computed construction steps into AntSystemState.
                        transitionEvaluations, // Carry the computed transition evaluations into AntSystemState.
                        pheromones.Count, // Read the count value for AntSystemState.
                        pheromones.EvaporationRounds, // Read the evaporation rounds value for AntSystemState.
                        depositApplications, // Carry the computed deposit applications into AntSystemState.
                        iterationBest); // Carry the computed iteration best into AntSystemState.

                double objective = // Keep the candidate's scalar objective for the comparison or update below.
                    context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                        construction.Solution, // Use construction's solution as an input to Evaluate.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                if (!iterationBest.HasValue || // Take this branch when any of the stated alternatives holds.
                    problem.Sense.IsBetter( // Allow this alternative condition to satisfy the check.
                        objective, // Pass the objective value to IsBetter.
                        iterationBest.Value)) // Use iterationBest's value as an input to IsBetter.
                { // Enter the replacement path only for a better objective under the configured sense.
                    iterationBest = objective; // Set the iteration best for later work on this path.
                } // Keep the improvement update within the successful comparison branch.

                state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                    new AntSystemState( // Use this value for the state update.
                        iteration - 1, // Pass the difference of these values to AntSystemState.
                        antsConstructed, // Carry the computed ants constructed into AntSystemState.
                        constructionSteps, // Carry the computed construction steps into AntSystemState.
                        transitionEvaluations, // Carry the computed transition evaluations into AntSystemState.
                        pheromones.Count, // Read the count value for AntSystemState.
                        pheromones.EvaporationRounds, // Read the evaporation rounds value for AntSystemState.
                        depositApplications, // Carry the computed deposit applications into AntSystemState.
                        iterationBest); // Carry the computed iteration best into AntSystemState.

                colony.Add( // Retain the supplied entry in the destination collection.
                    new CompletedAnt( // Construct the value consumed as input 1 to Add.
                        construction.Solution, // Read the solution value for CompletedAnt.
                        construction.PheromoneKeys, // Read the pheromone keys value for CompletedAnt.
                        objective)); // Pass the objective value to CompletedAnt.

                StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                    context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
                } // Keep the early return scoped to a positive stop decision.
            } // Finish the current indexed update before advancing ant.

            pheromones.Evaporate(); // Perform the evaporate operation before continuing with this path.

            for (int ant = 0; // Process the indexed range using ant to select the current entry.
                 ant < colony.Count; // Keep this pass within the range ending at colony.Count.
                 ant++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the ant index.
                CompletedAnt completed = // Keep the completed local to the operation that uses it below.
                    colony[ant]; // Provide the initial value for the completed.

                double deposit = // Keep the deposit local to the operation that uses it below.
                    _depositPolicy.GetDeposit( // Compute deposit from the inputs supplied in the following call.
                        completed.Solution, // Use completed's solution as an input to GetDeposit.
                        completed.Objective, // Use completed's objective as an input to GetDeposit.
                        ant, // Supply ant as input 3 to GetDeposit.
                        parameters.AntCount, // Use the configured ant count for this operation.
                        problem); // Pass the problem definition to GetDeposit.

                if (!double.IsFinite(deposit) || // Reject the invalid input or state before the remaining operation can use it.
                    deposit < 0.0) // Allow this final alternative to satisfy the branch condition.
                { // Reject values that fail the numeric validity check before further arithmetic.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        $"Ant System deposit policy '{_depositPolicy.Id}' returned an invalid deposit."); // Report the diagnostic that identifies why this path cannot proceed.
                } // Keep the validation failure inside the guard condition.

                foreach (TPheromoneKey key in completed.PheromoneKeys) // Process each key from the supplied sequence.
                { // Handle the current key from the input sequence.
                    pheromones.Deposit(key, deposit); // Perform the deposit operation before continuing with this path.
                    depositApplications++; // Advance the deposit applications after processing the current value.
                } // Finish the current key before advancing the sequence.
            } // Finish the current indexed update before advancing ant.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new AntSystemState( // Use this value for the state update.
                    iteration, // Capture the current iteration index in the state snapshot.
                    antsConstructed, // Carry the computed ants constructed into AntSystemState.
                    constructionSteps, // Carry the computed construction steps into AntSystemState.
                    transitionEvaluations, // Carry the computed transition evaluations into AntSystemState.
                    pheromones.Count, // Read the count value for AntSystemState.
                    pheromones.EvaporationRounds, // Read the evaporation rounds value for AntSystemState.
                    depositApplications, // Carry the computed deposit applications into AntSystemState.
                    iterationBest); // Carry the computed iteration best into AntSystemState.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                iterationBest, // Supply iterationBest as input 1 to CompleteIteration.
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
                "MaximumAntSystemIterations", // Supply the literal text used by Stop on this path.
                "The configured Ant System iteration limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private sealed record CompletedAnt( // Keep the supplied values together in the CompletedAnt record.
        TSolution Solution, // Receive the solution through the TSolution contract.
        IReadOnlyList<TPheromoneKey> PheromoneKeys, // Receive the pheromone keys through the IReadOnlyList<TPheromoneKey> contract.
        double Objective); // Receive the objective through the double contract.
} // End the scope of the members that make up AntSystemOptimizer.
