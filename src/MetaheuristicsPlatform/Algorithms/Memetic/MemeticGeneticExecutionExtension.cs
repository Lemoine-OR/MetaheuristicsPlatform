using MetaheuristicsPlatform.Algorithms.GeneticAlgorithm; // Bring the MetaheuristicsPlatform.Algorithms.GeneticAlgorithm contracts into scope for this file.
using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the MetaheuristicsPlatform.Algorithms.Neighborhood contracts into scope for this file.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.Memetic; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Memetic namespace.

/// <summary>
/// Generation-level memetic layer attached to the shared generational GA engine.
/// It never reimplements selection, crossover, mutation, elitism or common lifecycle logic.
/// </summary>
internal sealed class MemeticGeneticExecutionExtension<TSolution> : // Keep the state and operations for MemeticGeneticExecutionExtension together.
    IGeneticAlgorithmExecutionExtension<TSolution> // Provide the IGeneticAlgorithmExecutionExtension<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for MemeticGeneticExecutionExtension within this type.
    private readonly ILocalSearchProcedure<TSolution> _localSearch; // Keep the local search as state owned by this type.
    private readonly IMemeticLocalSearchPolicy _localSearchPolicy; // Keep the local search policy as state owned by this type.
    private readonly IMemeticLearningPolicy _learningPolicy; // Keep the learning policy as state owned by this type.

    private long _localSearchInvocations; // Keep the local search invocations as state owned by this type.
    private long _successfulLocalSearches; // Keep the successful local searches as state owned by this type.
    private long _acceptedLocalSearchMoves; // Keep the accepted local search moves as state owned by this type.
    private double _cumulativeLocalSearchGain; // Keep the cumulative local search gain as state owned by this type.
    private int _consecutiveNonImprovingGenerations; // Keep the consecutive non improving generations as state owned by this type.
    private double _lastLocalSearchProbability; // Keep the last local search probability as state owned by this type.

    public MemeticGeneticExecutionExtension( // Initialize a MemeticGeneticExecutionExtension with the state supplied by its caller.
        ILocalSearchProcedure<TSolution> localSearch, // Receive the local search through the ILocalSearchProcedure<TSolution> contract.
        IMemeticLocalSearchPolicy localSearchPolicy, // Receive the local search policy through the IMemeticLocalSearchPolicy contract.
        IMemeticLearningPolicy learningPolicy) // Receive the learning policy through the IMemeticLearningPolicy contract.
    { // Establish the initial state of MemeticGeneticExecutionExtension.
        _localSearch = // Set the local search for later work on this path.
            localSearch ?? // Compute the next local search from the following expression.
            throw new ArgumentNullException(nameof(localSearch)); // Supply the fallback when the preferred value is unavailable.

        _localSearchPolicy = // Set the local search policy for later work on this path.
            localSearchPolicy ?? // Compute the next local search policy from the following expression.
            throw new ArgumentNullException(nameof(localSearchPolicy)); // Supply the fallback when the preferred value is unavailable.

        _learningPolicy = // Set the learning policy for later work on this path.
            learningPolicy ?? // Compute the next learning policy from the following expression.
            throw new ArgumentNullException(nameof(learningPolicy)); // Supply the fallback when the preferred value is unavailable.
    } // Complete MemeticGeneticExecutionExtension construction after its initialization steps.

    public void Reset() // Perform reset using the supplied inputs.
    { // Remove prior operation state before it can affect subsequent work.
        _localSearchInvocations = 0; // Set the local search invocations for later work on this path.
        _successfulLocalSearches = 0; // Set the successful local searches for later work on this path.
        _acceptedLocalSearchMoves = 0; // Set the accepted local search moves for later work on this path.
        _cumulativeLocalSearchGain = 0.0; // Set the cumulative local search gain for later work on this path.
        _consecutiveNonImprovingGenerations = 0; // Set the consecutive non improving generations for later work on this path.
        _lastLocalSearchProbability = 0.0; // Set the last local search probability for later work on this path.
    } // Complete the reset before another operation uses this state.

    public object CreateAlgorithmState( // Construct the algorithm state consumed by the caller.
        in GeneticAlgorithmState state) => // Use the current algorithm state supplied by the caller.
        new MemeticAlgorithmState( // Produce the result of CreateAlgorithmState from this expression.
            state.Generation, // Read the generation value for MemeticAlgorithmState.
            state.PopulationCount, // Read the population count value for MemeticAlgorithmState.
            state.OffspringEvaluated, // Read the offspring evaluated value for MemeticAlgorithmState.
            state.ParentSelections, // Read the parent selections value for MemeticAlgorithmState.
            state.CrossoverEvents, // Read the crossover events value for MemeticAlgorithmState.
            state.MutationEvents, // Read the mutation events value for MemeticAlgorithmState.
            state.EliteCount, // Read the elite count value for MemeticAlgorithmState.
            _localSearchInvocations, // Carry the computed local search invocations into MemeticAlgorithmState.
            _successfulLocalSearches, // Carry the computed successful local searches into MemeticAlgorithmState.
            _acceptedLocalSearchMoves, // Carry the computed accepted local search moves into MemeticAlgorithmState.
            _cumulativeLocalSearchGain, // Carry the computed cumulative local search gain into MemeticAlgorithmState.
            _consecutiveNonImprovingGenerations, // Carry the computed consecutive non improving generations into MemeticAlgorithmState.
            _lastLocalSearchProbability, // Carry the computed last local search probability into MemeticAlgorithmState.
            _learningPolicy.Mode); // Read the mode value for MemeticAlgorithmState.

    public StoppingDecision ProcessCompletedGeneration( // Expose the result of process completed generation through the StoppingDecision contract.
        List<GeneticPopulationMember<TSolution>> nextPopulation, // Receive the next population through the List<GeneticPopulationMember<TSolution>> contract.
        in GeneticAlgorithmState state, // Use the current algorithm state supplied by the caller.
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the local state needed to produce the result of ProcessCompletedGeneration.
        ArgumentNullException.ThrowIfNull(nextPopulation); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.

        int firstOffspringIndex = // Record the first offspring index for later lookup or update.
            Math.Clamp( // Project the value into the lower and upper limits supplied below.
                state.EliteCount, // Project this proposed value into the permitted interval.
                0, // Supply the smallest value admitted by the projection.
                nextPopulation.Count); // Supply the largest value admitted by the projection.

        int offspringCount = // Track the offspring count separately from the candidate data.
            nextPopulation.Count - // Use this value as the starting value of the difference.
            firstOffspringIndex; // Subtract the first offspring index from the first term.

        if (offspringCount <= 0) // Enter this case when the value reaches the lower side of the comparison boundary.
        { // Apply the case selected by the size of the inputs or current state.
            return StoppingDecision.Continue( // Return the result of the operation configured by the following arguments.
                "NoMemeticOffspring"); // Supply the literal text used by Continue on this path.
        } // Finish processing the size-dependent case.

        int[]? ranks = null; // Keep the ranks local to the operation that uses it below.

        if (_localSearchPolicy.RequiresRanking) // Use the completed condition to select whether this branch may proceed.
        { // Keep the work that depends on this condition within the guarded path.
            ranks = // Replace the ranks with the value returned by BuildOffspringRanks.
                BuildOffspringRanks( // Use the result of BuildOffspringRanks to refresh the ranks.
                    nextPopulation, // Supply nextPopulation as input 1 to BuildOffspringRanks.
                    firstOffspringIndex, // Use the current first offspring index for BuildOffspringRanks.
                    context.Problem.Sense); // Pass the configured optimization direction to BuildOffspringRanks.
        } // Rejoin the enclosing operation after handling this condition.

        double bestObjective = // Compute the best objective recorded so far once for the operations that follow.
            BestObjective( // Compute the best objective recorded so far using the operation and inputs below.
                nextPopulation, // Supply nextPopulation as input 1 to BestObjective.
                context.Problem.Sense); // Pass the configured optimization direction to BestObjective.

        for (int index = firstOffspringIndex; // Process the indexed range using index to select the current entry.
             index < nextPopulation.Count; // Keep this pass within the range ending at nextPopulation.Count.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            GeneticPopulationMember<TSolution> member = // Keep the member local to the operation that uses it below.
                nextPopulation[index]; // Provide the initial value for the member.

            int offspringIndex = // Record the offspring index for later lookup or update.
                index - // Use the index as the starting value of the difference.
                firstOffspringIndex; // Subtract the first offspring index from the first term.

            int offspringRank = // Keep the offspring rank local to the operation that uses it below.
                ranks is null // Resolve offspring rank using the condition that selects the appropriate value.
                    ? offspringIndex // Use this value when the preceding condition holds.
                    : ranks[index]; // Use this alternative when the preceding condition fails.

            var policyContext = // Keep the policy context local to the operation that uses it below.
                new MemeticLocalSearchCandidateContext( // Construct the value used for policy context before invoking its consumers.
                    state.Generation, // Read the generation value for MemeticLocalSearchCandidateContext.
                    offspringIndex, // Use the current offspring index for MemeticLocalSearchCandidateContext.
                    offspringRank, // Supply offspringRank as input 3 to MemeticLocalSearchCandidateContext.
                    offspringCount, // Use the current offspring count for MemeticLocalSearchCandidateContext.
                    member.Objective, // Read the objective value for MemeticLocalSearchCandidateContext.
                    bestObjective, // Pass the best objective recorded so far to MemeticLocalSearchCandidateContext.
                    _consecutiveNonImprovingGenerations, // Supply _consecutiveNonImprovingGenerations as input 7 to MemeticLocalSearchCandidateContext.
                    _localSearchInvocations, // Supply _localSearchInvocations as input 8 to MemeticLocalSearchCandidateContext.
                    _successfulLocalSearches); // Supply _successfulLocalSearches as input 9 to MemeticLocalSearchCandidateContext.

            MemeticLocalSearchDecision localSearchDecision = // Keep the local search decision local to the operation that uses it below.
                _localSearchPolicy.Decide( // Compute local search decision from the inputs supplied in the following call.
                    policyContext, // Supply policyContext as input 1 to Decide.
                    context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

            if (!double.IsFinite( // Reject the invalid input or state before the remaining operation can use it.
                    localSearchDecision.Probability) || // Use localSearchDecision's probability as an input to IsFinite.
                localSearchDecision.Probability < 0.0 || // Allow this condition as an alternative to the preceding predicate.
                localSearchDecision.Probability > 1.0) // Allow this final alternative to satisfy the branch condition.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The memetic local-search policy returned an invalid probability."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Keep the validation failure inside the guard condition.

            _lastLocalSearchProbability = // Set the last local search probability for later work on this path.
                localSearchDecision.Probability; // Use this value for the last local search probability update.

            if (!localSearchDecision.Apply) // Handle the case rejected by the predicate.
                continue; // Leave this entry out of the remaining work for the current pass.

            TSolution phenotype = // Keep the phenotype local to the operation that uses it below.
                solutionCloner.Clone( // Compute phenotype from the inputs supplied in the following call.
                    member.Solution); // Use member's solution as an input to Clone.

            LocalSearchProcedureResult localResult = // Keep the local result local to the operation that uses it below.
                _localSearch.Improve( // Compute local result from the inputs supplied in the following call.
                    ref phenotype, // Allow Improve to update phenotype in the caller's storage.
                    member.Objective, // Use member's objective as an input to Improve.
                    context, // Pass the context carrying run state and services to Improve.
                    solutionCloner, // Pass the solution snapshot policy to Improve.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            _localSearchInvocations++; // Advance the local search invocations after processing the current value.
            _acceptedLocalSearchMoves += // Accumulate this contribution in the accepted local search moves.
                localResult.AcceptedMoves; // Use this value for the accepted local search moves update.

            if (context.Problem.Sense.IsBetter( // Reject the invalid input or state before the remaining operation can use it.
                    member.Objective, // Use member's objective as an input to IsBetter.
                    localResult.Fitness)) // Use localResult's fitness as an input to IsBetter.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "A memetic local-search procedure returned a solution worse than its starting objective."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Continue into the operation only when the guard permits it.

            bool improved = // Keep the improved local to the operation that uses it below.
                context.Problem.Sense.IsBetter( // Compute improved from the inputs supplied in the following call.
                    localResult.Fitness, // Use localResult's fitness as an input to IsBetter.
                    member.Objective); // Use member's objective as an input to IsBetter.

            if (improved) // Use the improved flag to select this path.
            { // Keep the work that depends on this condition within the guarded path.
                _successfulLocalSearches++; // Advance the successful local searches after processing the current value.

                if (double.IsFinite(member.Objective) && // Require all the stated predicates before taking this branch.
                    double.IsFinite(localResult.Fitness)) // Require this additional condition before taking the guarded path.
                { // Handle the relevant numerical validity case before proceeding.
                    _cumulativeLocalSearchGain += // Accumulate this contribution in the cumulative local search gain.
                        context.Problem.Sense == // Select the next cumulative local search gain through the condition below.
                        OptimizationSense.Minimize // Treat lower objective values as preferable.
                            ? member.Objective - // Use this value when the preceding condition holds.
                              localResult.Fitness // Subtract this value from the first term.
                            : localResult.Fitness - // Use this alternative when the preceding condition fails.
                              member.Objective; // Subtract this value from the first term.
                } // Finish handling numerical validity before rejoining the common path.
            } // Rejoin the enclosing operation after handling this condition.

            var learningContext = // Keep the learning context local to the operation that uses it below.
                new MemeticLearningContext( // Construct the value used for learning context before invoking its consumers.
                    member.Objective, // Read the objective value for MemeticLearningContext.
                    localResult.Fitness, // Read the fitness value for MemeticLearningContext.
                    improved); // Supply improved as input 3 to MemeticLearningContext.

            MemeticLearningDecision learningDecision = // Keep the learning decision local to the operation that uses it below.
                _learningPolicy.Decide( // Compute learning decision from the inputs supplied in the following call.
                    learningContext); // Supply learningContext as input 1 to Decide.

            if (double.IsNaN( // Reject the invalid input or state before the remaining operation can use it.
                    learningDecision.SelectionObjective)) // Use learningDecision's selection objective as an input to IsNaN.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The memetic learning policy returned NaN as its selection objective."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Continue into the operation only when the guard permits it.

            nextPopulation[index] = // Store this step's value in the selected entry of nextPopulation.
                new GeneticPopulationMember<TSolution>( // Construct the GeneticPopulationMember<TSolution> value consumed at this point.
                    learningDecision.InheritImprovedPhenotype // Select the argument value according to the condition of this call path.
                        ? phenotype // Use this value when the preceding condition holds.
                        : member.Solution, // Use this alternative when the preceding condition fails.
                    learningDecision.SelectionObjective); // Read the selection objective value for GeneticPopulationMember<TSolution>.

            if (localResult.StoppingDecision.ShouldStop) // Propagate a stop reported by local improvement to the enclosing search.
            { // Honor the current stop decision before attempting more search work.
                return localResult.StoppingDecision; // Expose the resulting stopping decision to the caller.
            } // Keep the termination handling within the positive stop branch.

            StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    CreateAlgorithmState(state)); // Compute the checkpoint decision using the operation and inputs below.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return stop; // Return the checkpoint decision to the caller.
        } // Finish the current indexed update before advancing index.

        return StoppingDecision.Continue( // Return the result of the operation configured by the following arguments.
            "MemeticGenerationImproved"); // Supply the literal text used by Continue on this path.
    } // End ProcessCompletedGeneration after resolving its result or failure path.

    public void CompleteGeneration( // Perform complete generation using the supplied inputs.
        bool improvedGlobalBest) // Receive the improved global best through the bool contract.
    { // Resolve the final state and accounting for this operation.
        if (improvedGlobalBest) // Use the improved global best flag to select this path.
        { // Keep the work that requires this condition separate from its alternative.
            _consecutiveNonImprovingGenerations = 0; // Set the consecutive non improving generations for later work on this path.
        } // Finish the selected case before the common continuation.
        else // Select the alternative path when the preceding guard does not hold.
        { // Handle the complementary case after the preceding condition failed.
            _consecutiveNonImprovingGenerations++; // Advance the consecutive non improving generations after processing the current value.
        } // Finish the alternative path before continuing.
    } // Finish publication of this operation's outcome.

    private static int[] BuildOffspringRanks( // Expose the result of build offspring ranks through the int[] contract.
        IReadOnlyList<GeneticPopulationMember<TSolution>> population, // Use the parent population supplied by the caller.
        int firstOffspringIndex, // Use the caller's first offspring index to scope this operation.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of BuildOffspringRanks.
        int[] indices = // Compute the selected indices once for the operations that follow.
            Enumerable // Compute the selected indices using the operation and inputs below.
                .Range( // Read or invoke the range member on the value produced above.
                    firstOffspringIndex, // Use the current first offspring index for Range.
                    population.Count - // Use this value as the starting value of the difference.
                    firstOffspringIndex) // Subtract the first offspring index from the first term.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        Array.Sort( // Order the supplied entries before the next selection or lookup.
            indices, // Pass the selected indices to Sort.
            (left, right) => // Supply a callback that the enclosing operation invokes with its current input.
                CompareObjectives( // Supply the final input to CompareObjectives before using its outcome.
                    population[left].Objective, // Read the objective value for CompareObjectives.
                    population[right].Objective, // Read the objective value for CompareObjectives.
                    sense)); // Use the objective direction as an input to the comparison.

        var ranks = // Keep the ranks local to the operation that uses it below.
            new int[population.Count]; // Reserve the ordered storage for ranks before its entries are used.

        for (int rank = 0; // Process the indexed range using rank to select the current entry.
             rank < indices.Length; // Keep this pass within the range ending at indices.Length.
             rank++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the rank index.
            ranks[indices[rank]] = // Store this step's value in the selected entry of ranks.
                rank; // Store the updated value for later work in this operation.
        } // Finish the current indexed update before advancing rank.

        return ranks; // Pass the resulting ranks back to the caller.
    } // End BuildOffspringRanks after resolving its result or failure path.

    private static double BestObjective( // Expose the result of best objective through the double contract.
        IReadOnlyList<GeneticPopulationMember<TSolution>> population, // Use the parent population supplied by the caller.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of BestObjective.
        double best = // Keep the best available while comparing subsequent candidates.
            population[0].Objective; // Read the current objective into the local best.

        for (int index = 1; // Process the indexed range using index to select the current entry.
             index < population.Count; // Keep this pass within the range ending at population.Count.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            if (sense.IsBetter( // Use the optimization direction to decide whether the proposed value improves the reference.
                    population[index].Objective, // Read the objective value for IsBetter.
                    best)) // Pass the best solution retained so far to IsBetter.
            { // Enter the replacement path only for a better objective under the configured sense.
                best = // Update the best solution retained so far for the current search step.
                    population[index].Objective; // Use this value for the best update.
            } // Keep the improvement update within the successful comparison branch.
        } // Finish the current indexed update before advancing index.

        return best; // Return the best solution retained so far to the caller.
    } // End BestObjective after resolving its result or failure path.

    private static int CompareObjectives( // Expose the result of compare objectives through the int contract.
        double left, // Receive the left through the double contract.
        double right, // Receive the right through the double contract.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of CompareObjectives.
        if (sense.IsBetter(left, right)) // Use the predicate's outcome to decide whether to enter the guarded work.
            return -1; // Return the signed result selected by this branch.

        if (sense.IsBetter(right, left)) // Use the predicate's outcome to decide whether to enter the guarded work.
            return 1; // Return the ordering result selected by the comparison above.

        return 0; // Return the ordering result selected by the comparison above.
    } // End CompareObjectives after resolving its result or failure path.
} // End the scope of the members that make up MemeticGeneticExecutionExtension.
