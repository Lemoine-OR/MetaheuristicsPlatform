namespace MetaheuristicsPlatform.Graphs;

/// <summary>
/// Structural metrics for an undirected neighborhood graph.
/// Self-loops are excluded from structural degree, density and path metrics.
/// </summary>
public readonly record struct GraphMetrics(
    int NodeCount, // Use the caller's node count to scope this operation.
    int EdgeCount, // Use the caller's edge count to scope this operation.
    int SelfLoopCount, // Use the caller's self loop count to scope this operation.
    int ConnectedComponents,
    int MinimumDegree,
    int MaximumDegree,
    double AverageDegree,
    double DegreeVariance,
    double Density,
    int Diameter,
    double AveragePathLength,
    double AverageClusteringCoefficient);