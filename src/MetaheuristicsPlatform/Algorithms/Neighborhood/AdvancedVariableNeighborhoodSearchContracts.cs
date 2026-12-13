namespace MetaheuristicsPlatform.Algorithms.Neighborhood;

/// <summary>
/// Domain-owned distance used by Skewed Variable Neighborhood Search.
/// </summary>
public interface ISolutionDistance<TSolution>
{ // Keep the implementation and owned state for ISolutionDistance within this type.
    /// <summary>Returns a finite non-negative distance between two feasible solutions.</summary>
    double Distance( // Returns a finite non-negative distance between two feasible solutions.
        in TSolution first,
        in TSolution second);
} // End the scope of the members that make up ISolutionDistance.

/// <summary>Observable state shared by the advanced VNS variants.</summary>
public readonly record struct AdvancedVariableNeighborhoodSearchState(
    string Variant,
    int CyclesCompleted,
    int NeighborhoodIndex, // Use the caller's neighborhood index to scope this operation.
    int NeighborhoodCount, // Use the caller's neighborhood count to scope this operation.
    int AcceptedCandidates,
    long AcceptedLocalMoves,
    int SkewedAcceptances);
