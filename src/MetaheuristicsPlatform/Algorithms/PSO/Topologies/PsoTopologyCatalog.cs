namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Topologies namespace.

/// <summary>
/// Built-in topology factory catalog.
/// Parameterized methods expose conservative representative defaults.
/// </summary>
public static class PsoTopologyCatalog
{ // Keep the implementation and owned state for PsoTopologyCatalog within this type.
    /// <summary>Creates representative built-in topology instances.</summary>
    public static IReadOnlyList<IPsoTopology> CreateDefaults() => // Creates representative built-in topology instances.
        new IPsoTopology[]
        { // List the values in the order expected by the receiving operation.
            new FullyConnectedTopology(),
            new RingTopology(),
            new HubAndSpokeTopology(),
            new ToroidalVonNeumannTopology(),
            new RandomConnectedTopology(),
            new ClusteredTopology(clusterCount: 4),
            new WattsStrogatzSmallWorldTopology(),
            new BarabasiAlbertScaleFreeTopology()
        }; // Complete the initialized value before exposing it to subsequent work.
} // End the scope of the members that make up PsoTopologyCatalog.