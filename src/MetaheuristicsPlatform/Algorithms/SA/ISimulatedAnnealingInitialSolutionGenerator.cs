using MetaheuristicsPlatform.Core;
using MetaheuristicsPlatform.Random;

namespace MetaheuristicsPlatform.Algorithms.SA;

/// <summary>
/// Creates the starting point of a simulated-annealing trajectory.
/// </summary>
/// <remarks>
/// This responsibility is intentionally separate from the optimization problem.
/// A generator may be random, constructive, heuristic, decoder-based, or deterministic.
/// </remarks>
/// <typeparam name="TSolution">Problem-specific solution representation.</typeparam>
public interface ISimulatedAnnealingInitialSolutionGenerator<TSolution>
{
    /// <summary>Creates a solution that the problem can evaluate and the optimizer can move.</summary>
    /// <param name="problem">The problem whose representation and constraints guide initialization.</param>
    /// <param name="random">The run-owned random stream, available to stochastic initializers.</param>
    /// <returns>The initial solution for the trajectory.</returns>
    TSolution Create(
        IOptimizationProblem<TSolution> problem,
        IRandomSource random);
}