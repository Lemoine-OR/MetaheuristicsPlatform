using MetaheuristicsPlatform.Algorithms.GeneticAlgorithm;
using MetaheuristicsPlatform.Algorithms.Neighborhood;
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.Memetic;

/// <summary>
/// Generation-level memetic layer attached to the shared generational GA engine.
/// It never reimplements selection, crossover, mutation, elitism or common lifecycle logic.
/// </summary>
internal sealed class MemeticGeneticExecutionExtension<TSolution> :
    IGeneticAlgorithmExecutionExtension<TSolution>
{ // Keep the implementation and owned state for MemeticGeneticExecutionExtension within this type.
    private readonly ILocalSearchProcedure<TSolution> _localSearch;
    private readonly IMemeticLocalSearchPolicy _localSearchPolicy;
    private readonly IMemeticLearningPolicy _learningPolicy;

    private long _localSearchInvocations;
    private long _successfulLocalSearches;
    private long _acceptedLocalSearchMoves;
    private double _cumulativeLocalSearchGain;
    private int _consecutiveNonImprovingGenerations;
    private double _lastLocalSearchProbability;

    public MemeticGeneticExecutionExtension(
        ILocalSearchProcedure<TSolution> localSearch,
        IMemeticLocalSearchPolicy localSearchPolicy,
        IMemeticLearningPolicy learningPolicy)
    { // Establish the initial state of MemeticGeneticExecutionExtension.
        _localSearch =
            localSearch ??
            throw new ArgumentNullException(nameof(localSearch));

        _localSearchPolicy =
            localSearchPolicy ??
            throw new ArgumentNullException(nameof(localSearchPolicy));

        _learningPolicy =
            learningPolicy ??
            throw new ArgumentNullException(nameof(learningPolicy));
    } // Complete MemeticGeneticExecutionExtension construction after its initialization steps.

    public void Reset()
    { // Remove prior operation state before it can affect subsequent work.
        _localSearchInvocations = 0;
        _successfulLocalSearches = 0;
        _acceptedLocalSearchMoves = 0;
        _cumulativeLocalSearchGain = 0.0;
        _consecutiveNonImprovingGenerations = 0;
        _lastLocalSearchProbability = 0.0;
    } // Complete the reset before another operation uses this state.

    public object CreateAlgorithmState(
        in GeneticAlgorithmState state) =>
        new MemeticAlgorithmState(
            state.Generation,
            state.PopulationCount,
            state.OffspringEvaluated,
            state.ParentSelections,
            state.CrossoverEvents,
            state.MutationEvents,
            state.EliteCount,
            _localSearchInvocations,
            _successfulLocalSearches,
            _acceptedLocalSearchMoves,
            _cumulativeLocalSearchGain,
            _consecutiveNonImprovingGenerations,
            _lastLocalSearchProbability,
            _learningPolicy.Mode);

    public StoppingDecision ProcessCompletedGeneration(
        List<GeneticPopulationMember<TSolution>> nextPopulation,
        in GeneticAlgorithmState state,
        OptimizationContext<TSolution> context,
        ISolutionCloner<TSolution> solutionCloner,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the local state needed to produce the result of ProcessCompletedGeneration.
        ArgumentNullException.ThrowIfNull(nextPopulation);
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.

        int firstOffspringIndex = // Record the first offspring index for later lookup or update.
            Math.Clamp( // Project the value into the lower and upper limits supplied below.
                state.EliteCount,
                0,
                nextPopulation.Count);

        int offspringCount = // Track the offspring count separately from the candidate data.
            nextPopulation.Count -
            firstOffspringIndex;

        if (offspringCount <= 0)
        { // Apply the case selected by the size of the inputs or current state.
            return StoppingDecision.Continue(
                "NoMemeticOffspring");
        } // Finish processing the size-dependent case.

        int[]? ranks = null;

        if (_localSearchPolicy.RequiresRanking)
        {
            ranks =
                BuildOffspringRanks(
                    nextPopulation,
                    firstOffspringIndex,
                    context.Problem.Sense); // Pass the configured optimization direction to BuildOffspringRanks.
        }

        double bestObjective = // Compute the best objective recorded so far once for the operations that follow.
            BestObjective( // Compute the best objective recorded so far using the operation and inputs below.
                nextPopulation,
                context.Problem.Sense); // Pass the configured optimization direction to BestObjective.

        for (int index = firstOffspringIndex;
             index < nextPopulation.Count;
             index++)
        { // Process the current item selected by the index index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            GeneticPopulationMember<TSolution> member =
                nextPopulation[index];

            int offspringIndex = // Record the offspring index for later lookup or update.
                index -
                firstOffspringIndex;

            int offspringRank =
                ranks is null
                    ? offspringIndex
                    : ranks[index];

            var policyContext =
                new MemeticLocalSearchCandidateContext(
                    state.Generation,
                    offspringIndex,
                    offspringRank,
                    offspringCount,
                    member.Objective,
                    bestObjective, // Pass the best objective recorded so far to MemeticLocalSearchCandidateContext.
                    _consecutiveNonImprovingGenerations,
                    _localSearchInvocations,
                    _successfulLocalSearches);

            MemeticLocalSearchDecision localSearchDecision =
                _localSearchPolicy.Decide(
                    policyContext,
                    context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

            if (!double.IsFinite(
                    localSearchDecision.Probability) ||
                localSearchDecision.Probability < 0.0 ||
                localSearchDecision.Probability > 1.0)
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The memetic local-search policy returned an invalid probability.");
            } // Keep the validation failure inside the guard condition.

            _lastLocalSearchProbability =
                localSearchDecision.Probability;

            if (!localSearchDecision.Apply)
                continue;

            TSolution phenotype =
                solutionCloner.Clone(
                    member.Solution);

            LocalSearchProcedureResult localResult =
                _localSearch.Improve(
                    ref phenotype,
                    member.Objective,
                    context, // Pass the context carrying run state and services to Improve.
                    solutionCloner, // Pass the solution snapshot policy to Improve.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            _localSearchInvocations++;
            _acceptedLocalSearchMoves +=
                localResult.AcceptedMoves;

            if (context.Problem.Sense.IsBetter(
                    member.Objective,
                    localResult.Fitness))
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "A memetic local-search procedure returned a solution worse than its starting objective.");
            } // Continue into the operation only when the guard permits it.

            bool improved =
                context.Problem.Sense.IsBetter(
                    localResult.Fitness,
                    member.Objective);

            if (improved)
            {
                _successfulLocalSearches++;

                if (double.IsFinite(member.Objective) &&
                    double.IsFinite(localResult.Fitness))
                { // Handle the relevant numerical validity case before proceeding.
                    _cumulativeLocalSearchGain +=
                        context.Problem.Sense ==
                        OptimizationSense.Minimize // Treat lower objective values as preferable.
                            ? member.Objective -
                              localResult.Fitness
                            : localResult.Fitness -
                              member.Objective;
                } // Finish handling numerical validity before rejoining the common path.
            }

            var learningContext =
                new MemeticLearningContext(
                    member.Objective,
                    localResult.Fitness,
                    improved);

            MemeticLearningDecision learningDecision =
                _learningPolicy.Decide(
                    learningContext);

            if (double.IsNaN(
                    learningDecision.SelectionObjective))
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The memetic learning policy returned NaN as its selection objective.");
            } // Continue into the operation only when the guard permits it.

            nextPopulation[index] =
                new GeneticPopulationMember<TSolution>(
                    learningDecision.InheritImprovedPhenotype
                        ? phenotype
                        : member.Solution,
                    learningDecision.SelectionObjective);

            if (localResult.StoppingDecision.ShouldStop)
            { // Honor the current stop decision before attempting more search work.
                return localResult.StoppingDecision;
            } // Keep the termination handling within the positive stop branch.

            StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    CreateAlgorithmState(state)); // Compute the checkpoint decision using the operation and inputs below.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return stop; // Return the checkpoint decision to the caller.
        } // Finish the current indexed update before advancing index.

        return StoppingDecision.Continue(
            "MemeticGenerationImproved");
    } // End ProcessCompletedGeneration after resolving its result or failure path.

    public void CompleteGeneration(
        bool improvedGlobalBest)
    { // Resolve the final state and accounting for this operation.
        if (improvedGlobalBest)
        { // Keep the work that requires this condition separate from its alternative.
            _consecutiveNonImprovingGenerations = 0;
        } // Finish the selected case before the common continuation.
        else
        { // Handle the complementary case after the preceding condition failed.
            _consecutiveNonImprovingGenerations++;
        } // Finish the alternative path before continuing.
    } // Finish publication of this operation's outcome.

    private static int[] BuildOffspringRanks(
        IReadOnlyList<GeneticPopulationMember<TSolution>> population,
        int firstOffspringIndex,
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of BuildOffspringRanks.
        int[] indices = // Compute the selected indices once for the operations that follow.
            Enumerable // Compute the selected indices using the operation and inputs below.
                .Range(
                    firstOffspringIndex,
                    population.Count -
                    firstOffspringIndex)
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        Array.Sort(
            indices, // Pass the selected indices to Sort.
            (left, right) =>
                CompareObjectives(
                    population[left].Objective,
                    population[right].Objective,
                    sense)); // Use the objective direction as an input to the comparison.

        var ranks =
            new int[population.Count];

        for (int rank = 0;
             rank < indices.Length;
             rank++)
        { // Process the current item selected by the rank index.
            ranks[indices[rank]] =
                rank;
        } // Finish the current indexed update before advancing rank.

        return ranks;
    } // End BuildOffspringRanks after resolving its result or failure path.

    private static double BestObjective(
        IReadOnlyList<GeneticPopulationMember<TSolution>> population,
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of BestObjective.
        double best = // Keep the best available while comparing subsequent candidates.
            population[0].Objective;

        for (int index = 1;
             index < population.Count;
             index++)
        { // Process the current item selected by the index index.
            if (sense.IsBetter( // Use the optimization direction to decide whether the proposed value improves the reference.
                    population[index].Objective,
                    best)) // Pass the best solution retained so far to IsBetter.
            { // Enter the replacement path only for a better objective under the configured sense.
                best = // Update the best solution retained so far for the current search step.
                    population[index].Objective;
            } // Keep the improvement update within the successful comparison branch.
        } // Finish the current indexed update before advancing index.

        return best; // Return the best solution retained so far to the caller.
    } // End BestObjective after resolving its result or failure path.

    private static int CompareObjectives(
        double left,
        double right,
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of CompareObjectives.
        if (sense.IsBetter(left, right))
            return -1;

        if (sense.IsBetter(right, left))
            return 1;

        return 0;
    } // End CompareObjectives after resolving its result or failure path.
} // End the scope of the members that make up MemeticGeneticExecutionExtension.
