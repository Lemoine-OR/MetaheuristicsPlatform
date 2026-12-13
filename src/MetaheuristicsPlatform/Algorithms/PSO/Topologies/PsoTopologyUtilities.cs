using MetaheuristicsPlatform.Graphs; // Bring the MetaheuristicsPlatform.Graphs contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Topologies namespace.

internal static class PsoTopologyUtilities // Keep the state and operations for PsoTopologyUtilities together.
{ // Keep the implementation and owned state for PsoTopologyUtilities within this type.
    internal static void AddOptionalSelfLoops( // Perform add optional self loops using the supplied inputs.
        UndirectedGraphBuilder builder, // Receive the builder through the UndirectedGraphBuilder contract.
        bool includeSelf) // Receive the include self through the bool contract.
    { // Limit intermediate state for AddOptionalSelfLoops to the current operation.
        if (includeSelf) // Use the include self flag to select this path.
        { // Keep the work that depends on this condition within the guarded path.
            builder.AddSelfLoops(); // Perform the add self loops operation before continuing with this path.
        } // Rejoin the enclosing operation after handling this condition.
    } // Return control to the caller after AddOptionalSelfLoops completes.

    internal static void ValidateSwarm( // Check the supplied state or options before letting downstream operations use them.
        PsoTopologyContext context, // Use the context carrying run state and services supplied by the caller.
        IRandomSource? random = null) // Use the caller's random stream supplied by the caller.
    { // Check the preconditions handled by ValidateSwarm.
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.

        if (random is null) // Handle missing the caller's random stream.
        { // Handle the path where no optional value is available.
            return; // Exit this path before performing the remaining work of the operation.
        } // Keep the missing-value handling separate from the common path.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up PsoTopologyUtilities.