using MetaheuristicsPlatform.Core;
using MetaheuristicsPlatform.Random;

namespace MetaheuristicsPlatform.Algorithms.TS;

/// <summary>
/// Creates the starting point of a Tabu Search trajectory.
/// </summary>
public interface ITabuSearchInitialSolutionGenerator<TSolution>
{
    /// <summary>Produces the solution used to start the tabu trajectory.</summary>
    /// <param name="problem">Problem whose domain and objective define the search.</param>
    /// <param name="random">Run-owned source available for stochastic initialization.</param>
    /// <returns>The candidate used as the trajectory's starting point.</returns>
    TSolution Create(
        IOptimizationProblem<TSolution> problem,
        IRandomSource random);
}
