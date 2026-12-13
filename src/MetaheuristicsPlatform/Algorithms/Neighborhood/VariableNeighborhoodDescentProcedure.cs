using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.Neighborhood;

/// <summary>
/// Reusable Variable Neighborhood Descent (VND) procedure.
/// The ordered local-search neighborhoods are explored sequentially. A strict improvement
/// restarts the sequence at the first neighborhood; otherwise the next neighborhood is tried.
/// </summary>
public sealed class VariableNeighborhoodDescentProcedure<TSolution> :
    ILocalSearchProcedure<TSolution>
{ // Keep the implementation and owned state for VariableNeighborhoodDescentProcedure within this type.
    private readonly ILocalSearchProcedure<TSolution>[] _neighborhoods;
    private readonly int _maximumNeighborhoodRestarts;

    /// <summary>Creates an ordered VND procedure.</summary>
    public VariableNeighborhoodDescentProcedure( // Creates an ordered VND procedure.
        IReadOnlyList<ILocalSearchProcedure<TSolution>> neighborhoods,
        int maximumNeighborhoodRestarts = 10_000)
    { // Establish the initial state of VariableNeighborhoodDescentProcedure.
        ArgumentNullException.ThrowIfNull(neighborhoods);

        if (neighborhoods.Count == 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "At least one local-search neighborhood is required.",
                nameof(neighborhoods));
        } // Continue into the operation only when the guard permits it.

        if (maximumNeighborhoodRestarts <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(maximumNeighborhoodRestarts));
        } // Continue into the operation only when the guard permits it.

        _neighborhoods = new ILocalSearchProcedure<TSolution>[neighborhoods.Count];
        for (int i = 0; i < neighborhoods.Count; i++)
        { // Process the current item selected by the i index.
            _neighborhoods[i] = neighborhoods[i] ??
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Local-search neighborhoods must not contain null entries.",
                    nameof(neighborhoods));
        } // Finish the current indexed update before advancing i.

        _maximumNeighborhoodRestarts = maximumNeighborhoodRestarts;
    } // Complete VariableNeighborhoodDescentProcedure construction after its initialization steps.

    /// <summary>Number of ordered local-search neighborhoods.</summary>
    public int NeighborhoodCount => _neighborhoods.Length; // Number of ordered local-search neighborhoods.

    /// <inheritdoc />
    public LocalSearchProcedureResult Improve(
        ref TSolution solution,
        double currentFitness,
        OptimizationContext<TSolution> context,
        ISolutionCloner<TSolution> solutionCloner,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    {
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.

        int neighborhoodIndex = 0;
        int restarts = 0;
        long acceptedMoves = 0;

        while (neighborhoodIndex < _neighborhoods.Length)
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            double beforeFitness = currentFitness;

            LocalSearchProcedureResult result =
                _neighborhoods[neighborhoodIndex].Improve(
                    ref solution,
                    currentFitness,
                    context,
                    solutionCloner,
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            currentFitness = result.Fitness;
            acceptedMoves += result.AcceptedMoves;

            if (result.StoppingDecision.ShouldStop)
            {
                return new LocalSearchProcedureResult(
                    currentFitness,
                    acceptedMoves,
                    localOptimum: false,
                    result.StoppingDecision);
            }

            if (context.Problem.Sense.IsBetter(currentFitness, beforeFitness))
            {
                restarts++;

                if (restarts >= _maximumNeighborhoodRestarts)
                {
                    return new LocalSearchProcedureResult(
                        currentFitness,
                        acceptedMoves,
                        localOptimum: false,
                        StoppingDecision.Continue("MaximumNeighborhoodRestarts"));
                }

                neighborhoodIndex = 0;
            }
            else
            { // Handle the complementary case after the preceding condition failed.
                neighborhoodIndex++;
            }

            var state = new VariableNeighborhoodDescentState(
                NeighborhoodIndex:
                    Math.Min(neighborhoodIndex + 1, _neighborhoods.Length),
                NeighborhoodCount: _neighborhoods.Length,
                NeighborhoodRestarts: restarts,
                AcceptedLocalMoves: acceptedMoves);

            StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return new LocalSearchProcedureResult(
                    currentFitness,
                    acceptedMoves,
                    localOptimum: false,
                    stop);
            } // Keep the early return scoped to a positive stop decision.
        } // Return to the condition before attempting another pass.

        return new LocalSearchProcedureResult(
            currentFitness,
            acceptedMoves,
            localOptimum: true,
            StoppingDecision.Continue("VariableNeighborhoodLocalOptimum"));
    }
} // End the scope of the members that make up VariableNeighborhoodDescentProcedure.

/// <summary>Observable state exposed while Variable Neighborhood Descent is running.</summary>
public readonly record struct VariableNeighborhoodDescentState(
    int NeighborhoodIndex,
    int NeighborhoodCount,
    int NeighborhoodRestarts,
    long AcceptedLocalMoves);
