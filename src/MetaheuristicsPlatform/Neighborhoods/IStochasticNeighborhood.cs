using MetaheuristicsPlatform.Random; // Use the platform random source so sampling can share the run's stream.

namespace MetaheuristicsPlatform.Neighborhoods; // Keep stochastic proposals separate from their eventual acceptance.

/// <summary>
/// Samples an applicable move from the neighborhood of the current solution.
/// </summary>
/// <remarks>
/// TMove is intentionally unconstrained so high-performance move descriptions can be
/// readonly structs with no heap allocation.
/// </remarks>
public interface IStochasticNeighborhood<TSolution, TMove> // Let each problem define a sampler for its own solution and move representations.
{ // The sampler supplies applicable proposals through a single call.
    /// <summary>Attempts to sample an applicable move for the current solution.</summary>
    /// <param name="solution">Current solution used to determine applicability.</param>
    /// <param name="random">Run-owned random source available for sampling.</param>
    /// <param name="move">Sampled move when the operation succeeds.</param>
    /// <returns>True when a move was sampled.</returns>
    bool TrySampleMove( // Attempt sampling without forcing the caller to handle exhaustion as an exception.
        in TSolution solution, // Use the current solution to determine which proposals are applicable.
        IRandomSource random, // Provide the run-owned random source to the implementation.
        out TMove move); // Receive a move only when sampling succeeds.
} // Applying and evaluating the sampled move are separate operations.
