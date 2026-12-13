namespace MetaheuristicsPlatform.Graphs; // Keep the following types in the MetaheuristicsPlatform.Graphs namespace.

/// <summary>
/// Structural metrics for an undirected neighborhood graph.
/// Self-loops are excluded from structural degree, density and path metrics.
/// </summary>
public readonly record struct GraphMetrics( // Keep the supplied values together in the GraphMetrics record.
    int NodeCount, // Use the caller's node count to scope this operation.
    int EdgeCount, // Use the caller's edge count to scope this operation.
    int SelfLoopCount, // Use the caller's self loop count to scope this operation.
    int ConnectedComponents, // Receive the connected components through the int contract.
    int MinimumDegree, // Receive the minimum degree through the int contract.
    int MaximumDegree, // Receive the maximum degree through the int contract.
    double AverageDegree, // Receive the average degree through the double contract.
    double DegreeVariance, // Receive the degree variance through the double contract.
    double Density, // Receive the density through the double contract.
    int Diameter, // Receive the diameter through the int contract.
    double AveragePathLength, // Receive the average path length through the double contract.
    double AverageClusteringCoefficient); // Receive the average clustering coefficient through the double contract.