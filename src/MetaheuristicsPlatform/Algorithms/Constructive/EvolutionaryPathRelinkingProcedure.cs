using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the MetaheuristicsPlatform.Algorithms.Neighborhood contracts into scope for this file.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.Constructive; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constructive namespace.

/// <summary>
/// Result of the generational evolutionary path-relinking intensification phase.
/// </summary>
public readonly record struct EvolutionaryPathRelinkingResult<TSolution>( // Keep the supplied values together in the EvolutionaryPathRelinkingResult record.
    TSolution BestSolution, // Receive the best solution through the TSolution contract.
    double BestFitness, // Receive the best fitness through the double contract.
    int GenerationsCompleted, // Receive the generations completed through the int contract.
    long PairRelinkings, // Receive the pair relinkings through the long contract.
    long PathSteps, // Receive the path steps through the long contract.
    long CandidateEvaluations, // Receive the candidate evaluations through the long contract.
    long AcceptedLocalMoves, // Receive the accepted local moves through the long contract.
    long ElitePoolUpdates, // Receive the elite pool updates through the long contract.
    StoppingDecision StoppingDecision); // Receive the stopping decision through the StoppingDecision contract.

/// <summary>
/// Generational evolutionary path relinking over a bounded quality/diversity elite population.
/// </summary>
/// <remarks>
/// Generation zero is the input elite set. At generation k, every unordered pair is
/// relinked and the resulting offspring compete for membership in a fresh generation.
/// Evolution stops when the new generation best does not strictly improve the previous
/// generation best, or when the configured safety cap/global stopping criterion is reached.
/// </remarks>
public sealed class EvolutionaryPathRelinkingProcedure<TSolution> // Keep the state and operations for EvolutionaryPathRelinkingProcedure together.
{ // Keep the implementation and owned state for EvolutionaryPathRelinkingProcedure within this type.
    private readonly IPathRelinkingProcedure<TSolution> _pathRelinking; // Keep the path relinking as state owned by this type.
    private readonly ILocalSearchProcedure<TSolution> _localSearch; // Keep the local search as state owned by this type.

    /// <summary>Creates a generational evolutionary path-relinking procedure.</summary>
    public EvolutionaryPathRelinkingProcedure( // Creates a generational evolutionary path-relinking procedure.
        IPathRelinkingProcedure<TSolution> pathRelinking, // Receive the path relinking through the IPathRelinkingProcedure<TSolution> contract.
        ILocalSearchProcedure<TSolution> localSearch) // Receive the local search through the ILocalSearchProcedure<TSolution> contract.
    { // Establish the initial state of EvolutionaryPathRelinkingProcedure.
        _pathRelinking = // Set the path relinking for later work on this path.
            pathRelinking ?? throw new ArgumentNullException(nameof(pathRelinking)); // Compute the next path relinking from the following expression.
        _localSearch = // Set the local search for later work on this path.
            localSearch ?? throw new ArgumentNullException(nameof(localSearch)); // Compute the next local search from the following expression.
    } // Complete EvolutionaryPathRelinkingProcedure construction after its initialization steps.

    /// <summary>
    /// Evolves the supplied elite population through exhaustive unordered-pair relinking.
    /// </summary>
    public EvolutionaryPathRelinkingResult<TSolution> Evolve( // Evolves the supplied elite population through exhaustive unordered-pair relinking.
        EliteSolutionPool<TSolution> initialPopulation, // Receive the initial population through the EliteSolutionPool<TSolution> contract.
        PathRelinkingExecutionOptions pathRelinkingOptions, // Receive the path relinking options through the PathRelinkingExecutionOptions contract.
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        int maximumGenerations, // Use the generation limit supplied by the caller.
        int maximumPathSteps, // Receive the maximum path steps through the int contract.
        bool improveOffspring, // Receive the improve offspring through the bool contract.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the local state needed to produce the result of Evolve.
        ArgumentNullException.ThrowIfNull(initialPopulation); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.

        if (maximumGenerations <= 0) // Handle the case where the generation limit has no positive value.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(maximumGenerations)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (maximumPathSteps <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(maximumPathSteps)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        pathRelinkingOptions.Validate(); // Check the preconditions enforced by Validate before continuing.

        if (!pathRelinkingOptions.IsCanonicalGreedyForward && // Reject the invalid input or state before the remaining operation can use it.
            _pathRelinking is not IAdvancedPathRelinkingProcedure<TSolution>) // Require this additional condition before taking the guarded path.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Advanced evolutionary path-relinking options require an " + // Include this value in the accumulated sum.
                "IAdvancedPathRelinkingProcedure<TSolution> implementation."); // Include this value in the accumulated sum.
        } // Continue into the operation only when the guard permits it.

        if (!initialPopulation.TryGetBest( // Reject the invalid input or state before the remaining operation can use it.
                out TSolution bestSolution, // Receive the best solution produced by TryGetBest in this scope.
                out double bestFitness)) // Receive the best fitness produced by TryGetBest in this scope.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Evolutionary path relinking requires a non-empty elite population."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        bestSolution = // Update the best solution retained so far for the current search step.
            solutionCloner.Clone(bestSolution); // Capture a copy for use independently of subsequent updates.

        if (initialPopulation.Count < 2) // Enter this case when the value reaches the lower side of the comparison boundary.
        { // Apply the case selected by the size of the inputs or current state.
            return new EvolutionaryPathRelinkingResult<TSolution>( // Package this path's result using EvolutionaryPathRelinkingResult<TSolution>.
                bestSolution, // Pass the best solution retained so far to EvolutionaryPathRelinkingResult<TSolution>.
                bestFitness, // Pass the best objective recorded so far to EvolutionaryPathRelinkingResult<TSolution>.
                GenerationsCompleted: 0, // Set the generations completed input explicitly for EvolutionaryPathRelinkingResult<TSolution>.
                PairRelinkings: 0, // Set the pair relinkings input explicitly for EvolutionaryPathRelinkingResult<TSolution>.
                PathSteps: 0, // Set the path steps input explicitly for EvolutionaryPathRelinkingResult<TSolution>.
                CandidateEvaluations: 0, // Supply the objective-call accounting for this operation or result.
                AcceptedLocalMoves: 0, // Set the accepted local moves input explicitly for EvolutionaryPathRelinkingResult<TSolution>.
                ElitePoolUpdates: 0, // Set the elite pool updates input explicitly for EvolutionaryPathRelinkingResult<TSolution>.
                StoppingDecision.Continue( // Use the value computed by Continue as an input to EvolutionaryPathRelinkingResult<TSolution>.
                    "EvolutionaryPathRelinkingInsufficientPopulation")); // Supply the literal text used by Continue on this path.
        } // Finish processing the size-dependent case.

        EliteSolutionPool<TSolution> population = // Keep the population local to the operation that uses it below.
            initialPopulation; // Keep initialPopulation as the initial population for this operation.

        int generationsCompleted = 0; // Keep the generations completed local to the operation that uses it below.
        long pairRelinkings = 0; // Keep the pair relinkings local to the operation that uses it below.
        long pathSteps = 0; // Keep the path steps local to the operation that uses it below.
        long candidateEvaluations = 0; // Initialize the number of candidate objective calls before accumulating contributions.
        long acceptedLocalMoves = 0; // Keep the accepted local moves local to the operation that uses it below.
        long elitePoolUpdates = 0; // Keep the elite pool updates local to the operation that uses it below.

        for (int generation = 1; // Index this pass using the generation limit as its boundary.
             generation <= maximumGenerations; // Keep this pass within the range ending at maximumGenerations.
             generation++) // Advance the current generation index after accounting for the current item.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            if (!population.TryGetBest( // Reject the invalid input or state before the remaining operation can use it.
                    out _, // Supply _ as input 1 to TryGetBest.
                    out double previousGenerationBest)) // Receive the previous generation best produced by TryGetBest in this scope.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Evolutionary path-relinking population unexpectedly became empty."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Continue into the operation only when the guard permits it.

            int populationCount = // Track the population count separately from the candidate data.
                population.Count; // Read the current count into the local population count.

            if (populationCount < 2) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Apply the case selected by the size of the inputs or current state.
                return CreateResult( // Return the result of the operation configured by the following arguments.
                    bestSolution, // Use the best solution retained so far when building the requested state or component.
                    bestFitness, // Use the best objective recorded so far when building the requested state or component.
                    generationsCompleted, // Carry the computed generations completed into CreateResult.
                    pairRelinkings, // Carry the computed pair relinkings into CreateResult.
                    pathSteps, // Carry the computed path steps into CreateResult.
                    candidateEvaluations, // Use the number of candidate objective calls when building the requested state or component.
                    acceptedLocalMoves, // Carry the computed accepted local moves into CreateResult.
                    elitePoolUpdates, // Carry the computed elite pool updates into CreateResult.
                    "EvolutionaryPathRelinkingPopulationCollapsed"); // Supply the literal text used by CreateResult on this path.
            } // Finish processing the size-dependent case.

            EliteSolutionPool<TSolution> nextPopulation = // Keep the next population local to the operation that uses it below.
                population.CreateEmptySibling(); // Use the result of CreateEmptySibling as the next population for subsequent work.

            for (int firstIndex = 0; // Process the indexed range using firstIndex to select the current entry.
                 firstIndex < populationCount - 1; // Keep this pass within the range ending at populationCount - 1.
                 firstIndex++) // Advance the first index before processing the next candidate.
            { // Process the current item selected by the firstIndex index.
                population.GetAt( // Perform the get at operation before continuing with this path.
                    firstIndex, // Use the current first index for GetAt.
                    out TSolution first, // Receive the first produced by GetAt in this scope.
                    out double firstFitness); // Receive the first fitness produced by GetAt in this scope.

                for (int secondIndex = firstIndex + 1; // Process the indexed range using secondIndex to select the current entry.
                     secondIndex < populationCount; // Keep this pass within the range ending at populationCount.
                     secondIndex++) // Advance the second index before processing the next candidate.
                { // Process the current item selected by the secondIndex index.
                    cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                    population.GetAt( // Perform the get at operation before continuing with this path.
                        secondIndex, // Use the current second index for GetAt.
                        out TSolution second, // Receive the second produced by GetAt in this scope.
                        out double secondFitness); // Receive the second fitness produced by GetAt in this scope.

                    pairRelinkings++; // Advance the pair relinkings after processing the current value.

                    PathRelinkingProcedureResult<TSolution> relinkingResult; // Reserve the local relinking result for the value established below.

                    if (_pathRelinking is // Use the specialized IAdvancedPathRelinkingProcedure<TSolution> path when the value supports that contract.
                        IAdvancedPathRelinkingProcedure<TSolution> advancedPathRelinking) // Use the completed condition to select whether this branch may proceed.
                    { // Keep the work that requires this condition separate from its alternative.
                        relinkingResult = // Replace the relinking result with the value returned by RelinkAdvanced.
                            advancedPathRelinking.RelinkAdvanced( // Use the result of RelinkAdvanced to refresh the relinking result.
                                in first, // Pass first by read-only reference to RelinkAdvanced.
                                firstFitness, // Supply firstFitness as input 2 to RelinkAdvanced.
                                in second, // Pass second by read-only reference to RelinkAdvanced.
                                secondFitness, // Supply secondFitness as input 4 to RelinkAdvanced.
                                pathRelinkingOptions, // Supply pathRelinkingOptions as input 5 to RelinkAdvanced.
                                context, // Pass the context carrying run state and services to RelinkAdvanced.
                                solutionCloner, // Pass the solution snapshot policy to RelinkAdvanced.
                                maximumPathSteps, // Supply maximumPathSteps as input 8 to RelinkAdvanced.
                                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
                    } // Finish the selected case before the common continuation.
                    else // Select the alternative path when the preceding guard does not hold.
                    { // Handle the complementary case after the preceding condition failed.
                        relinkingResult = // Replace the relinking result with the value returned by Relink.
                            _pathRelinking.Relink( // Use the result of Relink to refresh the relinking result.
                                in first, // Pass first by read-only reference to Relink.
                                firstFitness, // Supply firstFitness as input 2 to Relink.
                                in second, // Pass second by read-only reference to Relink.
                                context, // Pass the context carrying run state and services to Relink.
                                solutionCloner, // Pass the solution snapshot policy to Relink.
                                maximumPathSteps, // Supply maximumPathSteps as input 6 to Relink.
                                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
                    } // Finish the alternative path before continuing.

                    pathSteps += // Accumulate this contribution in the path steps.
                        relinkingResult.PathSteps; // Use this value for the path steps update.
                    candidateEvaluations += // Accumulate this contribution in the number of candidate objective calls.
                        relinkingResult.CandidateEvaluations; // Use this value for the candidate evaluations update.

                    if (relinkingResult.StoppingDecision.ShouldStop) // Use the configured stopping decision before performing more search work.
                    { // Honor the current stop decision before attempting more search work.
                        return new EvolutionaryPathRelinkingResult<TSolution>( // Package this path's result using EvolutionaryPathRelinkingResult<TSolution>.
                            bestSolution, // Pass the best solution retained so far to EvolutionaryPathRelinkingResult<TSolution>.
                            bestFitness, // Pass the best objective recorded so far to EvolutionaryPathRelinkingResult<TSolution>.
                            generationsCompleted, // Supply generationsCompleted as input 3 to EvolutionaryPathRelinkingResult<TSolution>.
                            pairRelinkings, // Supply pairRelinkings as input 4 to EvolutionaryPathRelinkingResult<TSolution>.
                            pathSteps, // Supply pathSteps as input 5 to EvolutionaryPathRelinkingResult<TSolution>.
                            candidateEvaluations, // Pass the number of candidate objective calls to EvolutionaryPathRelinkingResult<TSolution>.
                            acceptedLocalMoves, // Supply acceptedLocalMoves as input 7 to EvolutionaryPathRelinkingResult<TSolution>.
                            elitePoolUpdates, // Supply elitePoolUpdates as input 8 to EvolutionaryPathRelinkingResult<TSolution>.
                            relinkingResult.StoppingDecision); // Read the stopping decision value for EvolutionaryPathRelinkingResult<TSolution>.
                    } // Keep the termination handling within the positive stop branch.

                    TSolution offspring = // Keep the offspring local to the operation that uses it below.
                        relinkingResult.BestSolution; // Read the current best solution into the local offspring.
                    double offspringFitness = // Keep the offspring fitness local to the operation that uses it below.
                        relinkingResult.BestFitness; // Read the current best fitness into the local offspring fitness.

                    if (improveOffspring) // Use the improve offspring flag to select this path.
                    { // Keep the work that depends on this condition within the guarded path.
                        LocalSearchProcedureResult localResult = // Keep the local result local to the operation that uses it below.
                            _localSearch.Improve( // Compute local result from the inputs supplied in the following call.
                                ref offspring, // Allow Improve to update offspring in the caller's storage.
                                offspringFitness, // Supply offspringFitness as input 2 to Improve.
                                context, // Pass the context carrying run state and services to Improve.
                                solutionCloner, // Pass the solution snapshot policy to Improve.
                                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

                        offspringFitness = // Set the offspring fitness for later work on this path.
                            localResult.Fitness; // Use this value for the offspring fitness update.
                        acceptedLocalMoves += // Accumulate this contribution in the accepted local moves.
                            localResult.AcceptedMoves; // Use this value for the accepted local moves update.

                        if (localResult.StoppingDecision.ShouldStop) // Propagate a stop reported by local improvement to the enclosing search.
                        { // Honor the current stop decision before attempting more search work.
                            return new EvolutionaryPathRelinkingResult<TSolution>( // Package this path's result using EvolutionaryPathRelinkingResult<TSolution>.
                                bestSolution, // Pass the best solution retained so far to EvolutionaryPathRelinkingResult<TSolution>.
                                bestFitness, // Pass the best objective recorded so far to EvolutionaryPathRelinkingResult<TSolution>.
                                generationsCompleted, // Supply generationsCompleted as input 3 to EvolutionaryPathRelinkingResult<TSolution>.
                                pairRelinkings, // Supply pairRelinkings as input 4 to EvolutionaryPathRelinkingResult<TSolution>.
                                pathSteps, // Supply pathSteps as input 5 to EvolutionaryPathRelinkingResult<TSolution>.
                                candidateEvaluations, // Pass the number of candidate objective calls to EvolutionaryPathRelinkingResult<TSolution>.
                                acceptedLocalMoves, // Supply acceptedLocalMoves as input 7 to EvolutionaryPathRelinkingResult<TSolution>.
                                elitePoolUpdates, // Supply elitePoolUpdates as input 8 to EvolutionaryPathRelinkingResult<TSolution>.
                                localResult.StoppingDecision); // Read the stopping decision value for EvolutionaryPathRelinkingResult<TSolution>.
                        } // Keep the termination handling within the positive stop branch.
                    } // Rejoin the enclosing operation after handling this condition.

                    if (context.Problem.Sense.IsBetter( // Use the predicate's outcome to decide whether to enter the guarded work.
                            offspringFitness, // Supply offspringFitness as input 1 to IsBetter.
                            bestFitness)) // Pass the best objective recorded so far to IsBetter.
                    { // Enter the replacement path only for a better objective under the configured sense.
                        bestSolution = // Update the best solution retained so far for the current search step.
                            solutionCloner.Clone(offspring); // Capture a copy for use independently of subsequent updates.
                        bestFitness = // Update the best objective recorded so far for the current search step.
                            offspringFitness; // Use this value for the best fitness update.
                    } // Keep the improvement update within the successful comparison branch.

                    if (nextPopulation.TryAddEvolutionary( // Use the predicate's outcome to decide whether to enter the guarded work.
                            in offspring, // Pass offspring by read-only reference to TryAddEvolutionary.
                            offspringFitness, // Supply offspringFitness as input 2 to TryAddEvolutionary.
                            out _)) // Supply _ as input 3 to TryAddEvolutionary.
                    { // Keep the work that depends on this condition within the guarded path.
                        elitePoolUpdates++; // Advance the elite pool updates after processing the current value.
                    } // Rejoin the enclosing operation after handling this condition.

                    StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                        context.EvaluateStopping(); // Compute the checkpoint decision using the operation and inputs below.

                    if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                    { // Take the requested termination path before starting another search step.
                        return new EvolutionaryPathRelinkingResult<TSolution>( // Package this path's result using EvolutionaryPathRelinkingResult<TSolution>.
                            bestSolution, // Pass the best solution retained so far to EvolutionaryPathRelinkingResult<TSolution>.
                            bestFitness, // Pass the best objective recorded so far to EvolutionaryPathRelinkingResult<TSolution>.
                            generationsCompleted, // Supply generationsCompleted as input 3 to EvolutionaryPathRelinkingResult<TSolution>.
                            pairRelinkings, // Supply pairRelinkings as input 4 to EvolutionaryPathRelinkingResult<TSolution>.
                            pathSteps, // Supply pathSteps as input 5 to EvolutionaryPathRelinkingResult<TSolution>.
                            candidateEvaluations, // Pass the number of candidate objective calls to EvolutionaryPathRelinkingResult<TSolution>.
                            acceptedLocalMoves, // Supply acceptedLocalMoves as input 7 to EvolutionaryPathRelinkingResult<TSolution>.
                            elitePoolUpdates, // Supply elitePoolUpdates as input 8 to EvolutionaryPathRelinkingResult<TSolution>.
                            stop); // Pass the checkpoint decision to EvolutionaryPathRelinkingResult<TSolution>.
                    } // Keep the early return scoped to a positive stop decision.
                } // Finish the current indexed update before advancing secondIndex.
            } // Finish the current indexed update before advancing firstIndex.

            if (!nextPopulation.TryGetBest( // Handle the case rejected by the predicate.
                    out _, // Supply _ as input 1 to TryGetBest.
                    out double nextGenerationBest)) // Receive the next generation best produced by TryGetBest in this scope.
            { // Resolve this case immediately instead of running the rest of the operation.
                return CreateResult( // Return the result of the operation configured by the following arguments.
                    bestSolution, // Use the best solution retained so far when building the requested state or component.
                    bestFitness, // Use the best objective recorded so far when building the requested state or component.
                    generationsCompleted, // Carry the computed generations completed into CreateResult.
                    pairRelinkings, // Carry the computed pair relinkings into CreateResult.
                    pathSteps, // Carry the computed path steps into CreateResult.
                    candidateEvaluations, // Use the number of candidate objective calls when building the requested state or component.
                    acceptedLocalMoves, // Carry the computed accepted local moves into CreateResult.
                    elitePoolUpdates, // Carry the computed elite pool updates into CreateResult.
                    "EvolutionaryPathRelinkingNoAdmissibleOffspring"); // Supply the literal text used by CreateResult on this path.
            } // Continue into the remaining work only when this early-return condition does not hold.

            generationsCompleted++; // Advance the generations completed after processing the current value.

            if (!context.Problem.Sense.IsBetter( // Handle the case rejected by the predicate.
                    nextGenerationBest, // Supply nextGenerationBest as input 1 to IsBetter.
                    previousGenerationBest)) // Supply previousGenerationBest as input 2 to IsBetter.
            { // Enter the replacement path only for a better objective under the configured sense.
                return CreateResult( // Return the result of the operation configured by the following arguments.
                    bestSolution, // Use the best solution retained so far when building the requested state or component.
                    bestFitness, // Use the best objective recorded so far when building the requested state or component.
                    generationsCompleted, // Carry the computed generations completed into CreateResult.
                    pairRelinkings, // Carry the computed pair relinkings into CreateResult.
                    pathSteps, // Carry the computed path steps into CreateResult.
                    candidateEvaluations, // Use the number of candidate objective calls when building the requested state or component.
                    acceptedLocalMoves, // Carry the computed accepted local moves into CreateResult.
                    elitePoolUpdates, // Carry the computed elite pool updates into CreateResult.
                    "EvolutionaryPathRelinkingConverged"); // Supply the literal text used by CreateResult on this path.
            } // Keep the improvement update within the successful comparison branch.

            population = // Update the parent population for the current search step.
                nextPopulation; // Use this value for the population update.
        } // Finish the current indexed update before advancing generation.

        return CreateResult( // Return the result of the operation configured by the following arguments.
            bestSolution, // Use the best solution retained so far when building the requested state or component.
            bestFitness, // Use the best objective recorded so far when building the requested state or component.
            generationsCompleted, // Carry the computed generations completed into CreateResult.
            pairRelinkings, // Carry the computed pair relinkings into CreateResult.
            pathSteps, // Carry the computed path steps into CreateResult.
            candidateEvaluations, // Use the number of candidate objective calls when building the requested state or component.
            acceptedLocalMoves, // Carry the computed accepted local moves into CreateResult.
            elitePoolUpdates, // Carry the computed elite pool updates into CreateResult.
            "MaximumEvolutionaryPathRelinkingGenerations"); // Supply the literal text used by CreateResult on this path.
    } // End Evolve after resolving its result or failure path.

    private static EvolutionaryPathRelinkingResult<TSolution> CreateResult( // Construct the result consumed by the caller.
        TSolution bestSolution, // Use the best solution retained so far supplied by the caller.
        double bestFitness, // Use the best objective recorded so far supplied by the caller.
        int generationsCompleted, // Receive the generations completed through the int contract.
        long pairRelinkings, // Receive the pair relinkings through the long contract.
        long pathSteps, // Receive the path steps through the long contract.
        long candidateEvaluations, // Use the number of candidate objective calls supplied by the caller.
        long acceptedLocalMoves, // Receive the accepted local moves through the long contract.
        long elitePoolUpdates, // Receive the elite pool updates through the long contract.
        string criterion) => // Receive the criterion through the string contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            bestSolution, // Initialize the constructed value using the best solution retained so far.
            bestFitness, // Initialize the constructed value using the best objective recorded so far.
            generationsCompleted, // Supply generationsCompleted as input 3 to the enclosing constructor.
            pairRelinkings, // Supply pairRelinkings as input 4 to the enclosing constructor.
            pathSteps, // Supply pathSteps as input 5 to the enclosing constructor.
            candidateEvaluations, // Initialize the constructed value using the number of candidate objective calls.
            acceptedLocalMoves, // Supply acceptedLocalMoves as input 7 to the enclosing constructor.
            elitePoolUpdates, // Supply elitePoolUpdates as input 8 to the enclosing constructor.
            StoppingDecision.Continue(criterion)); // Use the value computed by Continue as argument 9.
} // End the scope of the members that make up EvolutionaryPathRelinkingProcedure.