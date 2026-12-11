using MetaheuristicsPlatform.Core; // Use the common problem contract to describe the domain.
using MetaheuristicsPlatform.Random; // Use the optimizer's random-source interface for reproducible initialization.

namespace MetaheuristicsPlatform.Algorithms.SA; // Keep the extension point next to its annealing consumer.

/// <summary>
/// Creates the starting point of a simulated-annealing trajectory.
/// </summary>
/// <remarks>
/// This responsibility is intentionally separate from the optimization problem.
/// A generator may be random, constructive, heuristic, decoder-based, or deterministic.
/// </remarks>
/// <typeparam name="TSolution">Problem-specific solution representation.</typeparam>
public interface ISimulatedAnnealingInitialSolutionGenerator<TSolution> // Parameterize initialization over the caller's solution representation.
{ // This contract supplies the starting point of the trajectory.
    /// <summary>Creates a solution that the problem can evaluate and the optimizer can move.</summary>
    /// <param name="problem">The problem whose representation and constraints guide initialization.</param>
    /// <param name="random">The run-owned random stream, available to stochastic initializers.</param>
    /// <returns>The initial solution for the trajectory.</returns>
    TSolution Create( // Delegate construction of the initial point to the domain implementation.
        IOptimizationProblem<TSolution> problem, // Provide the instance whose objective and constraints apply to the point.
        IRandomSource random); // Offer the run's stream to initializers that draw random values.
} // The optimizer handles objective evaluation and subsequent moves.
