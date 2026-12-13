using MetaheuristicsPlatform.Graphs;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies;

internal static class PsoTopologyUtilities
{ // Keep the implementation and owned state for PsoTopologyUtilities within this type.
    internal static void AddOptionalSelfLoops(
        UndirectedGraphBuilder builder,
        bool includeSelf)
    { // Limit intermediate state for AddOptionalSelfLoops to the current operation.
        if (includeSelf)
        {
            builder.AddSelfLoops();
        }
    } // Return control to the caller after AddOptionalSelfLoops completes.

    internal static void ValidateSwarm(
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