namespace MetaheuristicsPlatform.Trajectory.Moves; // Keep the following types in the MetaheuristicsPlatform.Trajectory.Moves namespace.

/// <summary>
/// Optional exact objective evaluator for a move without applying the move.
/// </summary>
/// <typeparam name="TSolution">Solution representation inspected by the evaluator.</typeparam>
/// <typeparam name="TMove">Proposal represented in the move operator's format.</typeparam>
/// <remarks>
/// Returning true promises that candidateObjective is the exact objective that a full
/// evaluation would return after applying the move.
/// </remarks>
public interface IMoveObjectiveDeltaEvaluator<TSolution, TMove> // Define the contract that implementations of IMoveObjectiveDeltaEvaluator must supply.
{ // Keep the implementation and owned state for IMoveObjectiveDeltaEvaluator within this type.
    /// <summary>Attempts to evaluate the proposed point through the pre-move state.</summary>
    /// <param name="solution">Current solution. The evaluator must preserve its state.</param>
    /// <param name="currentObjective">Exact objective associated with the current solution.</param>
    /// <param name="move">Proposed move to evaluate.</param>
    /// <param name="candidateObjective">Absolute objective of the proposed solution when successful.</param>
    /// <returns>True when the exact absolute objective is available. False requests full evaluation.</returns>
    bool TryEvaluateCandidateObjective( // Attempts to evaluate the proposed point through the pre-move state.
        in TSolution solution, // Current solution. The evaluator must preserve its state.
        double currentObjective, // Exact objective associated with the current solution.
        in TMove move, // Proposed move to evaluate.
        out double candidateObjective); // Absolute objective of the proposed solution when successful.
} // End the scope of the members that make up IMoveObjectiveDeltaEvaluator.