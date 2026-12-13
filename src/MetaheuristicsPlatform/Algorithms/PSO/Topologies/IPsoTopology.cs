using MetaheuristicsPlatform.Graphs; // Bring the MetaheuristicsPlatform.Graphs contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Topologies namespace.

/// <summary>
/// Constructs the communication graph used by a PSO swarm.
/// This contract describes who can inform whom, not how neighbor information is aggregated.
/// </summary>
public interface IPsoTopology // Define the contract that implementations of IPsoTopology must supply.
{ // Keep the implementation and owned state for IPsoTopology within this type.
    /// <summary>Gets scientific and structural topology metadata.</summary>
    PsoTopologyDescriptor Descriptor { get; } // Gets scientific and structural topology metadata.

    /// <summary>Constructs or rebuilds the topology for the supplied swarm state.</summary>
    NeighborhoodGraph CreateGraph( // Constructs or rebuilds the topology for the supplied swarm state.
        PsoTopologyContext context, // Use the context carrying run state and services supplied by the caller.
        IRandomSource random); // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
} // End the scope of the members that make up IPsoTopology.