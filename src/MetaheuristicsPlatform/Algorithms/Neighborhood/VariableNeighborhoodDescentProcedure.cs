using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.Neighborhood; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Neighborhood namespace.

/// <summary>
/// Reusable Variable Neighborhood Descent (VND) procedure.
/// The ordered local-search neighborhoods are explored sequentially. A strict improvement
/// restarts the sequence at the first neighborhood; otherwise the next neighborhood is tried.
/// </summary>
public sealed class VariableNeighborhoodDescentProcedure<TSolution> : // Keep the state and operations for VariableNeighborhoodDescentProcedure together.
    ILocalSearchProcedure<TSolution> // Provide the ILocalSearchProcedure<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for VariableNeighborhoodDescentProcedure within this type.
    private readonly ILocalSearchProcedure<TSolution>[] _neighborhoods; // Keep the neighborhoods as state owned by this type.
    private readonly int _maximumNeighborhoodRestarts; // Keep the maximum neighborhood restarts as state owned by this type.

    /// <summary>Creates an ordered VND procedure.</summary>
    public VariableNeighborhoodDescentProcedure( // Creates an ordered VND procedure.
        IReadOnlyList<ILocalSearchProcedure<TSolution>> neighborhoods, // Receive the neighborhoods through the IReadOnlyList<ILocalSearchProcedure<TSolution>> contract.
        int maximumNeighborhoodRestarts = 10_000) // Receive the maximum neighborhood restarts through the int contract.
    { // Establish the initial state of VariableNeighborhoodDescentProcedure.
        ArgumentNullException.ThrowIfNull(neighborhoods); // Apply the ThrowIfNull guard before using the current inputs.

        if (neighborhoods.Count == 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "At least one local-search neighborhood is required.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(neighborhoods)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        if (maximumNeighborhoodRestarts <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(maximumNeighborhoodRestarts)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        _neighborhoods = new ILocalSearchProcedure<TSolution>[neighborhoods.Count]; // Set the neighborhoods for later work on this path.
        for (int i = 0; i < neighborhoods.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            _neighborhoods[i] = neighborhoods[i] ?? // Store this step's value in the selected entry of _neighborhoods.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Local-search neighborhoods must not contain null entries.", // Supply this fixed value at argument 1 of ArgumentException.
                    nameof(neighborhoods)); // Use the value computed by nameof as an input to ArgumentException.
        } // Finish the current indexed update before advancing i.

        _maximumNeighborhoodRestarts = maximumNeighborhoodRestarts; // Set the maximum neighborhood restarts for later work on this path.
    } // Complete VariableNeighborhoodDescentProcedure construction after its initialization steps.

    /// <summary>Number of ordered local-search neighborhoods.</summary>
    public int NeighborhoodCount => _neighborhoods.Length; // Number of ordered local-search neighborhoods.

    /// <inheritdoc />
    public LocalSearchProcedureResult Improve( // Run the local improvement and report its result through the shared procedure contract.
        ref TSolution solution, // Allow this operation to update the caller's incumbent solution reference or value.
        double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the local state needed to produce the result of Improve.
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.

        int neighborhoodIndex = 0; // Record the neighborhood index for later lookup or update.
        int restarts = 0; // Keep the restarts local to the operation that uses it below.
        long acceptedMoves = 0; // Initialize the accepted-move count before accumulating contributions.

        while (neighborhoodIndex < _neighborhoods.Length) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            double beforeFitness = currentFitness; // Keep the before fitness local to the operation that uses it below.

            LocalSearchProcedureResult result = // Keep the result local to the operation that uses it below.
                _neighborhoods[neighborhoodIndex].Improve( // Compute result from the inputs supplied in the following call.
                    ref solution, // Pass the solution representation to Improve.
                    currentFitness, // Pass the current fitness to Improve.
                    context, // Pass the context carrying run state and services to Improve.
                    solutionCloner, // Pass the solution snapshot policy to Improve.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            currentFitness = result.Fitness; // Update the current fitness for the current search step.
            acceptedMoves += result.AcceptedMoves; // Accumulate this contribution in the accepted-move count.

            if (result.StoppingDecision.ShouldStop) // Use the configured stopping decision before performing more search work.
            { // Honor the current stop decision before attempting more search work.
                return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
                    currentFitness, // Pass the current fitness to LocalSearchProcedureResult.
                    acceptedMoves, // Pass the accepted-move count to LocalSearchProcedureResult.
                    localOptimum: false, // Set the local optimum input explicitly for LocalSearchProcedureResult.
                    result.StoppingDecision); // Read the stopping decision value for LocalSearchProcedureResult.
            } // Keep the termination handling within the positive stop branch.

            if (context.Problem.Sense.IsBetter(currentFitness, beforeFitness)) // Use the predicate's outcome to decide whether to enter the guarded work.
            { // Enter the replacement path only for a better objective under the configured sense.
                restarts++; // Advance the restarts after processing the current value.

                if (restarts >= _maximumNeighborhoodRestarts) // Enter this case when the value reaches the upper side of the comparison boundary.
                { // Resolve this case immediately instead of running the rest of the operation.
                    return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
                        currentFitness, // Pass the current fitness to LocalSearchProcedureResult.
                        acceptedMoves, // Pass the accepted-move count to LocalSearchProcedureResult.
                        localOptimum: false, // Set the local optimum input explicitly for LocalSearchProcedureResult.
                        StoppingDecision.Continue("MaximumNeighborhoodRestarts")); // Use the value computed by Continue as an input to LocalSearchProcedureResult.
                } // Continue into the remaining work only when this early-return condition does not hold.

                neighborhoodIndex = 0; // Set the neighborhood index for later work on this path.
            } // Keep the improvement update within the successful comparison branch.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                neighborhoodIndex++; // Advance the neighborhood index before processing the next candidate.
            } // Finish the alternative path before continuing.

            var state = new VariableNeighborhoodDescentState( // Keep the state local to the operation that uses it below.
                NeighborhoodIndex: // Set the neighborhood index input explicitly for VariableNeighborhoodDescentState.
                    Math.Min(neighborhoodIndex + 1, _neighborhoods.Length), // Compute the current algorithm state using the operation and inputs below.
                NeighborhoodCount: _neighborhoods.Length, // Set the neighborhood count input explicitly for VariableNeighborhoodDescentState.
                NeighborhoodRestarts: restarts, // Set the neighborhood restarts input explicitly for VariableNeighborhoodDescentState.
                AcceptedLocalMoves: acceptedMoves); // Capture the accepted-move count in the state snapshot.

            StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
                    currentFitness, // Pass the current fitness to LocalSearchProcedureResult.
                    acceptedMoves, // Pass the accepted-move count to LocalSearchProcedureResult.
                    localOptimum: false, // Set the local optimum input explicitly for LocalSearchProcedureResult.
                    stop); // Pass the checkpoint decision to LocalSearchProcedureResult.
            } // Keep the early return scoped to a positive stop decision.
        } // Return to the condition before attempting another pass.

        return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
            currentFitness, // Pass the current fitness to LocalSearchProcedureResult.
            acceptedMoves, // Pass the accepted-move count to LocalSearchProcedureResult.
            localOptimum: true, // Set the local optimum input explicitly for LocalSearchProcedureResult.
            StoppingDecision.Continue("VariableNeighborhoodLocalOptimum")); // Use the value computed by Continue as an input to LocalSearchProcedureResult.
    } // End Improve after resolving its result or failure path.
} // End the scope of the members that make up VariableNeighborhoodDescentProcedure.

/// <summary>Observable state exposed while Variable Neighborhood Descent is running.</summary>
public readonly record struct VariableNeighborhoodDescentState( // Keep the supplied values together in the VariableNeighborhoodDescentState record.
    int NeighborhoodIndex, // Use the caller's neighborhood index to scope this operation.
    int NeighborhoodCount, // Use the caller's neighborhood count to scope this operation.
    int NeighborhoodRestarts, // Receive the neighborhood restarts through the int contract.
    long AcceptedLocalMoves); // Receive the accepted local moves through the long contract.
