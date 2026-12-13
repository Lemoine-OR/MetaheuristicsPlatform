namespace MetaheuristicsPlatform.Trajectory.Moves; // Keep the following types in the MetaheuristicsPlatform.Trajectory.Moves namespace.

/// <summary>
/// Move operator that can restore the exact pre-move solution without cloning it.
/// </summary>
/// <typeparam name="TSolution">Solution state modified by a move.</typeparam>
/// <typeparam name="TMove">The sampled move description.</typeparam>
/// <typeparam name="TUndo">Token that records the details needed to reverse one application.</typeparam>
/// <remarks>Capture the token from the same solution state and move that will be passed to the inherited apply operation.</remarks>
public interface IReversibleMoveOperator< // Define the contract that implementations of IReversibleMoveOperator must supply.
    TSolution, // Keep the implementation generic over TSolution.
    TMove, // Keep the implementation generic over TMove.
    TUndo> : // Keep the implementation generic over TUndo.
    IMoveOperator<TSolution, TMove> // Provide the IMoveOperator<TSolution, TMove> contract through this implementation.
{ // Keep the implementation and owned state for IReversibleMoveOperator within this type.
    /// <summary>Reads the pre-move state needed for rollback.</summary>
    /// <param name="solution">Solution immediately before the move.</param>
    /// <param name="move">Move about to be applied.</param>
    /// <returns>Token paired with this state and move application.</returns>
    TUndo CaptureUndo( // Reads the pre-move state needed for rollback.
        in TSolution solution, // Solution immediately before the move.
        in TMove move); // Move about to be applied.

    /// <summary>Restores the solution to its state immediately before the corresponding move.</summary>
    /// <param name="solution">Solution immediately after the move.</param>
    /// <param name="move">Previously applied move.</param>
    /// <param name="undo">Token captured immediately before applying that move.</param>
    void Undo( // Restores the solution to its state immediately before the corresponding move.
        ref TSolution solution, // Solution immediately after the move.
        in TMove move, // Previously applied move.
        in TUndo undo); // Token captured immediately before applying that move.
} // End the scope of the members that make up IReversibleMoveOperator.