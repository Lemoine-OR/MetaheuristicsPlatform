namespace MetaheuristicsPlatform.Trajectory.Moves; // Keep mutation contracts alongside the shared trajectory executor.

/// <summary>
/// Applies a move to a solution.
/// </summary>
/// <remarks>
/// The solution is passed by ref so the operator can mutate mutable representations
/// or replace immutable/value-type representations.
/// </remarks>
public interface IMoveOperator<TSolution, TMove> // Allow the solution representation and move representation to vary independently.
{ // The executor depends on this operation to realize proposals.
    /// <summary>Applies one move to the supplied solution.</summary>
    /// <param name="solution">Current solution to mutate or replace.</param>
    /// <param name="move">Move selected for this solution.</param>
    void Apply( // Perform the selected mutation through the problem-specific operator.
        ref TSolution solution, // Pass by reference so implementations can replace value or immutable representations.
        in TMove move); // Read the move without requiring an extra copy at the contract boundary.
} // Undo behavior is defined by a separate reversible-move contract.
