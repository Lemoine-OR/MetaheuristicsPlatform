namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Topologies namespace.

/// <summary>
/// Built-in topology factory catalog.
/// Parameterized methods expose conservative representative defaults.
/// </summary>
public static class PsoTopologyCatalog // Keep the state and operations for PsoTopologyCatalog together.
{ // Keep the implementation and owned state for PsoTopologyCatalog within this type.
    /// <summary>Creates representative built-in topology instances.</summary>
    public static IReadOnlyList<IPsoTopology> CreateDefaults() => // Creates representative built-in topology instances.
        new IPsoTopology[] // Produce the result of CreateDefaults from this expression.
        { // List the values in the order expected by the receiving operation.
            new FullyConnectedTopology(), // Set entry 0 in the ordered data supplied by this initializer.
            new RingTopology(), // Set entry 1 in the ordered data supplied by this initializer.
            new HubAndSpokeTopology(), // Set entry 2 in the ordered data supplied by this initializer.
            new ToroidalVonNeumannTopology(), // Set entry 3 in the ordered data supplied by this initializer.
            new RandomConnectedTopology(), // Set entry 4 in the ordered data supplied by this initializer.
            new ClusteredTopology(clusterCount: 4), // Set entry 5 in the ordered data supplied by this initializer.
            new WattsStrogatzSmallWorldTopology(), // Set entry 6 in the ordered data supplied by this initializer.
            new BarabasiAlbertScaleFreeTopology() // Set entry 7 in the ordered data supplied by this initializer.
        }; // Complete the initialized value before exposing it to subsequent work.
} // End the scope of the members that make up PsoTopologyCatalog.