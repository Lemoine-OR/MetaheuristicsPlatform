namespace MetaheuristicsPlatform.Neighborhoods;

/// <summary>
/// Optional applicability predicate for neighborhoods that can cheaply reject a move
/// before application or evaluation.
/// </summary>
public interface IMoveApplicability<TSolution, TMove>
{
    /// <summary>Checks whether the given move can be applied to the supplied solution.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <param name="move">Move proposed for the solution.</param>
    /// <returns>True when the move is applicable.</returns>
    bool IsApplicable( // Checks whether the given move can be applied to the supplied solution.
        in TSolution solution, // Solution passed to the operation.
        in TMove move); // Move proposed for the solution.
}