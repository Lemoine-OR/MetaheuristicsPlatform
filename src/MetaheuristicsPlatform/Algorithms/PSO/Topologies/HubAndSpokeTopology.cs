using MetaheuristicsPlatform.Graphs; // Bring the MetaheuristicsPlatform.Graphs contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Topologies namespace.

/// <summary>
/// One central hub connected to every other particle.
/// Kennedy and Mendes (2002) call this structure "star".
/// </summary>
public sealed class HubAndSpokeTopology : IPsoTopology // Provide the IPsoTopology contract through HubAndSpokeTopology.
{ // Keep the implementation and owned state for HubAndSpokeTopology within this type.
    /// <summary>Creates the communication topology with the supplied structure.</summary>
    /// <param name="hubIndex">Index of the particle that acts as the hub.</param>
    /// <param name="includeSelf">Whether particles can appear in their own neighborhoods.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public HubAndSpokeTopology(int hubIndex = 0, bool includeSelf = true) // Creates the communication topology with the supplied structure.
    { // Establish the initial state of HubAndSpokeTopology.
        if (hubIndex < 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(hubIndex)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        HubIndex = hubIndex; // Set the hub index for later work on this path.
        IncludeSelf = includeSelf; // Set the include self for later work on this path.
    } // Complete HubAndSpokeTopology construction after its initialization steps.

    /// <summary>The index of the particle that acts as the hub.</summary>
    public int HubIndex { get; } // The index of the particle that acts as the hub.
    /// <summary>Whether particles can appear in their own neighborhoods.</summary>
    public bool IncludeSelf { get; } // Whether particles can appear in their own neighborhoods.

    /// <summary>Gets scientific and structural topology metadata.</summary>
    public PsoTopologyDescriptor Descriptor { get; } = new() // Expose the descriptor through this member.
    { // Supply the configuration values before the constructed object is used.
        Id = "hub-and-spoke", // Set the id for later work on this path.
        Name = "Hub-and-Spoke", // Set the constructed object's name before using it.
        Aliases = new[] { "star (Kennedy & Mendes 2002)" }, // Set the constructed object's aliases before using it.
        Dynamics = PsoTopologyDynamics.Static, // Set the constructed object's dynamics before using it.
        IsPublishedExactVariant = true, // Set the constructed object's is published exact variant before using it.
        Notes = "Named structurally to avoid the literature ambiguity where 'star' is sometimes used for gbest.", // Set the constructed object's notes before using it.
        References = new[] { PsoTopologyReferences.KennedyMendes2002 } // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Constructs or rebuilds the topology for the supplied swarm state.</summary>
    public NeighborhoodGraph CreateGraph( // Constructs or rebuilds the topology for the supplied swarm state.
        PsoTopologyContext context, // Use the context carrying run state and services supplied by the caller.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the inputs and configuration assembled by CreateGraph.
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (HubIndex >= context.SwarmSize) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(HubIndex), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "Hub index must be smaller than swarm size."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        var builder = new UndirectedGraphBuilder(context.SwarmSize); // Keep the builder local to the operation that uses it below.

        for (int i = 0; i < context.SwarmSize; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (i != HubIndex) // Handle the case where the compared values differ.
            { // Keep the work that depends on this condition within the guarded path.
                builder.AddEdge(HubIndex, i); // Perform the add edge operation before continuing with this path.
            } // Rejoin the enclosing operation after handling this condition.
        } // Finish the current indexed update before advancing i.

        PsoTopologyUtilities.AddOptionalSelfLoops(builder, IncludeSelf); // Perform the add optional self loops operation before continuing with this path.
        return builder.Build(); // Return the result produced by Build directly to the caller.
    } // Finish construction before returning the requested component or value.
} // End the scope of the members that make up HubAndSpokeTopology.