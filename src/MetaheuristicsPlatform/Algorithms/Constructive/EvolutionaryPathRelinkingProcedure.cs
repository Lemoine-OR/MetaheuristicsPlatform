using MetaheuristicsPlatform.Algorithms.Neighborhood;
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.Constructive;

/// <summary>
/// Result of the generational evolutionary path-relinking intensification phase.
/// </summary>
public readonly record struct EvolutionaryPathRelinkingResult<TSolution>(
    TSolution BestSolution,
    double BestFitness,
    int GenerationsCompleted,
    long PairRelinkings,
    long PathSteps,
    long CandidateEvaluations,
    long AcceptedLocalMoves,
    long ElitePoolUpdates,
    StoppingDecision StoppingDecision);

/// <summary>
/// Generational evolutionary path relinking over a bounded quality/diversity elite population.
/// </summary>
/// <remarks>
/// Generation zero is the input elite set. At generation k, every unordered pair is
/// relinked and the resulting offspring compete for membership in a fresh generation.
/// Evolution stops when the new generation best does not strictly improve the previous
/// generation best, or when the configured safety cap/global stopping criterion is reached.
/// </remarks>
public sealed class EvolutionaryPathRelinkingProcedure<TSolution>
{ // Keep the implementation and owned state for EvolutionaryPathRelinkingProcedure within this type.
    private readonly IPathRelinkingProcedure<TSolution> _pathRelinking;
    private readonly ILocalSearchProcedure<TSolution> _localSearch;

    /// <summary>Creates a generational evolutionary path-relinking procedure.</summary>
    public EvolutionaryPathRelinkingProcedure( // Creates a generational evolutionary path-relinking procedure.
        IPathRelinkingProcedure<TSolution> pathRelinking,
        ILocalSearchProcedure<TSolution> localSearch)
    { // Establish the initial state of EvolutionaryPathRelinkingProcedure.
        _pathRelinking =
            pathRelinking ?? throw new ArgumentNullException(nameof(pathRelinking));
        _localSearch =
            localSearch ?? throw new ArgumentNullException(nameof(localSearch));
    } // Complete EvolutionaryPathRelinkingProcedure construction after its initialization steps.

    /// <summary>
    /// Evolves the supplied elite population through exhaustive unordered-pair relinking.
    /// </summary>
    public EvolutionaryPathRelinkingResult<TSolution> Evolve( // Evolves the supplied elite population through exhaustive unordered-pair relinking.
        EliteSolutionPool<TSolution> initialPopulation,
        PathRelinkingExecutionOptions pathRelinkingOptions,
        OptimizationContext<TSolution> context,
        ISolutionCloner<TSolution> solutionCloner,
        int maximumGenerations,
        int maximumPathSteps,
        bool improveOffspring,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the local state needed to produce the result of Evolve.
        ArgumentNullException.ThrowIfNull(initialPopulation);
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.

        if (maximumGenerations <= 0) // Handle the case where the generation limit has no positive value.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(maximumGenerations));
        } // Continue into the operation only when the guard permits it.

        if (maximumPathSteps <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(maximumPathSteps));
        } // Continue into the operation only when the guard permits it.

        pathRelinkingOptions.Validate();

        if (!pathRelinkingOptions.IsCanonicalGreedyForward &&
            _pathRelinking is not IAdvancedPathRelinkingProcedure<TSolution>)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Advanced evolutionary path-relinking options require an " +
                "IAdvancedPathRelinkingProcedure<TSolution> implementation.");
        } // Continue into the operation only when the guard permits it.

        if (!initialPopulation.TryGetBest(
                out TSolution bestSolution,
                out double bestFitness))
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Evolutionary path relinking requires a non-empty elite population.");
        } // Continue into the operation only when the guard permits it.

        bestSolution = // Update the best solution retained so far for the current search step.
            solutionCloner.Clone(bestSolution);

        if (initialPopulation.Count < 2)
        { // Apply the case selected by the size of the inputs or current state.
            return new EvolutionaryPathRelinkingResult<TSolution>( // Package this path's result using EvolutionaryPathRelinkingResult<TSolution>.
                bestSolution, // Pass the best solution retained so far to EvolutionaryPathRelinkingResult<TSolution>.
                bestFitness, // Pass the best objective recorded so far to EvolutionaryPathRelinkingResult<TSolution>.
                GenerationsCompleted: 0,
                PairRelinkings: 0,
                PathSteps: 0,
                CandidateEvaluations: 0, // Supply the objective-call accounting for this operation or result.
                AcceptedLocalMoves: 0,
                ElitePoolUpdates: 0,
                StoppingDecision.Continue(
                    "EvolutionaryPathRelinkingInsufficientPopulation"));
        } // Finish processing the size-dependent case.

        EliteSolutionPool<TSolution> population =
            initialPopulation;

        int generationsCompleted = 0;
        long pairRelinkings = 0;
        long pathSteps = 0;
        long candidateEvaluations = 0; // Initialize the number of candidate objective calls before accumulating contributions.
        long acceptedLocalMoves = 0;
        long elitePoolUpdates = 0;

        for (int generation = 1; // Index this pass using the generation limit as its boundary.
             generation <= maximumGenerations;
             generation++) // Advance the current generation index after accounting for the current item.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            if (!population.TryGetBest(
                    out _,
                    out double previousGenerationBest))
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Evolutionary path-relinking population unexpectedly became empty.");
            } // Continue into the operation only when the guard permits it.

            int populationCount = // Track the population count separately from the candidate data.
                population.Count;

            if (populationCount < 2)
            { // Apply the case selected by the size of the inputs or current state.
                return CreateResult(
                    bestSolution, // Use the best solution retained so far when building the requested state or component.
                    bestFitness, // Use the best objective recorded so far when building the requested state or component.
                    generationsCompleted,
                    pairRelinkings,
                    pathSteps,
                    candidateEvaluations, // Use the number of candidate objective calls when building the requested state or component.
                    acceptedLocalMoves,
                    elitePoolUpdates,
                    "EvolutionaryPathRelinkingPopulationCollapsed");
            } // Finish processing the size-dependent case.

            EliteSolutionPool<TSolution> nextPopulation =
                population.CreateEmptySibling();

            for (int firstIndex = 0;
                 firstIndex < populationCount - 1;
                 firstIndex++) // Advance the first index before processing the next candidate.
            { // Process the current item selected by the firstIndex index.
                population.GetAt(
                    firstIndex,
                    out TSolution first,
                    out double firstFitness);

                for (int secondIndex = firstIndex + 1;
                     secondIndex < populationCount;
                     secondIndex++) // Advance the second index before processing the next candidate.
                { // Process the current item selected by the secondIndex index.
                    cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                    population.GetAt(
                        secondIndex,
                        out TSolution second,
                        out double secondFitness);

                    pairRelinkings++;

                    PathRelinkingProcedureResult<TSolution> relinkingResult;

                    if (_pathRelinking is
                        IAdvancedPathRelinkingProcedure<TSolution> advancedPathRelinking)
                    { // Keep the work that requires this condition separate from its alternative.
                        relinkingResult =
                            advancedPathRelinking.RelinkAdvanced(
                                in first,
                                firstFitness,
                                in second,
                                secondFitness,
                                pathRelinkingOptions,
                                context, // Pass the context carrying run state and services to RelinkAdvanced.
                                solutionCloner, // Pass the solution snapshot policy to RelinkAdvanced.
                                maximumPathSteps,
                                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
                    } // Finish the selected case before the common continuation.
                    else
                    { // Handle the complementary case after the preceding condition failed.
                        relinkingResult =
                            _pathRelinking.Relink(
                                in first,
                                firstFitness,
                                in second,
                                context, // Pass the context carrying run state and services to Relink.
                                solutionCloner, // Pass the solution snapshot policy to Relink.
                                maximumPathSteps,
                                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
                    } // Finish the alternative path before continuing.

                    pathSteps +=
                        relinkingResult.PathSteps;
                    candidateEvaluations += // Accumulate this contribution in the number of candidate objective calls.
                        relinkingResult.CandidateEvaluations;

                    if (relinkingResult.StoppingDecision.ShouldStop)
                    { // Honor the current stop decision before attempting more search work.
                        return new EvolutionaryPathRelinkingResult<TSolution>( // Package this path's result using EvolutionaryPathRelinkingResult<TSolution>.
                            bestSolution, // Pass the best solution retained so far to EvolutionaryPathRelinkingResult<TSolution>.
                            bestFitness, // Pass the best objective recorded so far to EvolutionaryPathRelinkingResult<TSolution>.
                            generationsCompleted,
                            pairRelinkings,
                            pathSteps,
                            candidateEvaluations, // Pass the number of candidate objective calls to EvolutionaryPathRelinkingResult<TSolution>.
                            acceptedLocalMoves,
                            elitePoolUpdates,
                            relinkingResult.StoppingDecision);
                    } // Keep the termination handling within the positive stop branch.

                    TSolution offspring =
                        relinkingResult.BestSolution;
                    double offspringFitness =
                        relinkingResult.BestFitness;

                    if (improveOffspring)
                    {
                        LocalSearchProcedureResult localResult =
                            _localSearch.Improve(
                                ref offspring,
                                offspringFitness,
                                context, // Pass the context carrying run state and services to Improve.
                                solutionCloner, // Pass the solution snapshot policy to Improve.
                                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

                        offspringFitness =
                            localResult.Fitness;
                        acceptedLocalMoves +=
                            localResult.AcceptedMoves;

                        if (localResult.StoppingDecision.ShouldStop)
                        { // Honor the current stop decision before attempting more search work.
                            return new EvolutionaryPathRelinkingResult<TSolution>( // Package this path's result using EvolutionaryPathRelinkingResult<TSolution>.
                                bestSolution, // Pass the best solution retained so far to EvolutionaryPathRelinkingResult<TSolution>.
                                bestFitness, // Pass the best objective recorded so far to EvolutionaryPathRelinkingResult<TSolution>.
                                generationsCompleted,
                                pairRelinkings,
                                pathSteps,
                                candidateEvaluations, // Pass the number of candidate objective calls to EvolutionaryPathRelinkingResult<TSolution>.
                                acceptedLocalMoves,
                                elitePoolUpdates,
                                localResult.StoppingDecision);
                        } // Keep the termination handling within the positive stop branch.
                    }

                    if (context.Problem.Sense.IsBetter(
                            offspringFitness,
                            bestFitness)) // Pass the best objective recorded so far to IsBetter.
                    { // Enter the replacement path only for a better objective under the configured sense.
                        bestSolution = // Update the best solution retained so far for the current search step.
                            solutionCloner.Clone(offspring);
                        bestFitness = // Update the best objective recorded so far for the current search step.
                            offspringFitness;
                    } // Keep the improvement update within the successful comparison branch.

                    if (nextPopulation.TryAddEvolutionary(
                            in offspring,
                            offspringFitness,
                            out _))
                    {
                        elitePoolUpdates++;
                    }

                    StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                        context.EvaluateStopping(); // Compute the checkpoint decision using the operation and inputs below.

                    if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                    { // Take the requested termination path before starting another search step.
                        return new EvolutionaryPathRelinkingResult<TSolution>( // Package this path's result using EvolutionaryPathRelinkingResult<TSolution>.
                            bestSolution, // Pass the best solution retained so far to EvolutionaryPathRelinkingResult<TSolution>.
                            bestFitness, // Pass the best objective recorded so far to EvolutionaryPathRelinkingResult<TSolution>.
                            generationsCompleted,
                            pairRelinkings,
                            pathSteps,
                            candidateEvaluations, // Pass the number of candidate objective calls to EvolutionaryPathRelinkingResult<TSolution>.
                            acceptedLocalMoves,
                            elitePoolUpdates,
                            stop); // Pass the checkpoint decision to EvolutionaryPathRelinkingResult<TSolution>.
                    } // Keep the early return scoped to a positive stop decision.
                } // Finish the current indexed update before advancing secondIndex.
            } // Finish the current indexed update before advancing firstIndex.

            if (!nextPopulation.TryGetBest(
                    out _,
                    out double nextGenerationBest))
            {
                return CreateResult(
                    bestSolution, // Use the best solution retained so far when building the requested state or component.
                    bestFitness, // Use the best objective recorded so far when building the requested state or component.
                    generationsCompleted,
                    pairRelinkings,
                    pathSteps,
                    candidateEvaluations, // Use the number of candidate objective calls when building the requested state or component.
                    acceptedLocalMoves,
                    elitePoolUpdates,
                    "EvolutionaryPathRelinkingNoAdmissibleOffspring");
            }

            generationsCompleted++;

            if (!context.Problem.Sense.IsBetter(
                    nextGenerationBest,
                    previousGenerationBest))
            { // Enter the replacement path only for a better objective under the configured sense.
                return CreateResult(
                    bestSolution, // Use the best solution retained so far when building the requested state or component.
                    bestFitness, // Use the best objective recorded so far when building the requested state or component.
                    generationsCompleted,
                    pairRelinkings,
                    pathSteps,
                    candidateEvaluations, // Use the number of candidate objective calls when building the requested state or component.
                    acceptedLocalMoves,
                    elitePoolUpdates,
                    "EvolutionaryPathRelinkingConverged");
            } // Keep the improvement update within the successful comparison branch.

            population = // Update the parent population for the current search step.
                nextPopulation;
        } // Finish the current indexed update before advancing generation.

        return CreateResult(
            bestSolution, // Use the best solution retained so far when building the requested state or component.
            bestFitness, // Use the best objective recorded so far when building the requested state or component.
            generationsCompleted,
            pairRelinkings,
            pathSteps,
            candidateEvaluations, // Use the number of candidate objective calls when building the requested state or component.
            acceptedLocalMoves,
            elitePoolUpdates,
            "MaximumEvolutionaryPathRelinkingGenerations");
    } // End Evolve after resolving its result or failure path.

    private static EvolutionaryPathRelinkingResult<TSolution> CreateResult(
        TSolution bestSolution,
        double bestFitness,
        int generationsCompleted,
        long pairRelinkings,
        long pathSteps,
        long candidateEvaluations,
        long acceptedLocalMoves,
        long elitePoolUpdates,
        string criterion) =>
        new(
            bestSolution, // Initialize the constructed value using the best solution retained so far.
            bestFitness, // Initialize the constructed value using the best objective recorded so far.
            generationsCompleted,
            pairRelinkings,
            pathSteps,
            candidateEvaluations, // Initialize the constructed value using the number of candidate objective calls.
            acceptedLocalMoves,
            elitePoolUpdates,
            StoppingDecision.Continue(criterion));
} // End the scope of the members that make up EvolutionaryPathRelinkingProcedure.