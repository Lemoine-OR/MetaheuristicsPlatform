using MetaheuristicsPlatform.Graphs;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies;

internal static class PsoTopologyUtilities
{
    internal static void AddOptionalSelfLoops(
        UndirectedGraphBuilder builder,
        bool includeSelf)
    {
        if (includeSelf)
        {
            builder.AddSelfLoops();
        }
    }

    internal static void ValidateSwarm(
        PsoTopologyContext context,
        IRandomSource? random = null)
    { // Check the preconditions handled by ValidateSwarm.
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.

        if (random is null)
        {
            return;
        }
    } // Return normally once the applicable validation checks have passed.
}