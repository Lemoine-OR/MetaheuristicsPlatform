namespace MetaheuristicsPlatform.Algorithms.Neighborhood; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Neighborhood namespace.

/// <summary>
/// Domain-owned distance used by Skewed Variable Neighborhood Search.
/// </summary>
public interface ISolutionDistance<TSolution> // Define the contract that implementations of ISolutionDistance must supply.
{ // Keep the implementation and owned state for ISolutionDistance within this type.
    /// <summary>Returns a finite non-negative distance between two feasible solutions.</summary>
    double Distance( // Returns a finite non-negative distance between two feasible solutions.
        in TSolution first, // Receive the first through the TSolution contract.
        in TSolution second); // Receive the second through the TSolution contract.
} // End the scope of the members that make up ISolutionDistance.

/// <summary>Observable state shared by the advanced VNS variants.</summary>
public readonly record struct AdvancedVariableNeighborhoodSearchState( // Keep the supplied values together in the AdvancedVariableNeighborhoodSearchState record.
    string Variant, // Receive the variant through the string contract.
    int CyclesCompleted, // Receive the cycles completed through the int contract.
    int NeighborhoodIndex, // Use the caller's neighborhood index to scope this operation.
    int NeighborhoodCount, // Use the caller's neighborhood count to scope this operation.
    int AcceptedCandidates, // Receive the accepted candidates through the int contract.
    long AcceptedLocalMoves, // Receive the accepted local moves through the long contract.
    int SkewedAcceptances); // Receive the skewed acceptances through the int contract.
