using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

/// <summary>
/// Creates the starting point of a Tabu Search trajectory.
/// </summary>
public interface ITabuSearchInitialSolutionGenerator<TSolution> // Define the contract that implementations of ITabuSearchInitialSolutionGenerator must supply.
{ // Keep the implementation and owned state for ITabuSearchInitialSolutionGenerator within this type.
    /// <summary>Produces the solution used to start the tabu trajectory.</summary>
    /// <param name="problem">Problem whose domain and objective define the search.</param>
    /// <param name="random">Run-owned source available for stochastic initialization.</param>
    /// <returns>The candidate used as the trajectory's starting point.</returns>
    TSolution Create( // Produces the solution used to start the tabu trajectory.
        IOptimizationProblem<TSolution> problem, // Problem whose domain and objective define the search.
        IRandomSource random); // Run-owned source available for stochastic initialization.
} // End the scope of the members that make up ITabuSearchInitialSolutionGenerator.
