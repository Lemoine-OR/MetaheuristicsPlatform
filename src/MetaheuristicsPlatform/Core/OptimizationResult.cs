using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Core;

/// <summary>
/// Standard result returned by a metaheuristic run.
/// </summary>
/// <typeparam name="TSolution">Solution representation.</typeparam>
public sealed record OptimizationResult<TSolution>
{
    /// <summary>Gets the descriptor of the algorithm that produced the result.</summary>
    public required MetaheuristicDescriptor Algorithm { get; init; }
    /// <summary>Gets the best solution recorded by the run.</summary>
    public required TSolution BestSolution { get; init; }
    /// <summary>Gets the objective associated with the recorded best solution.</summary>
    public required double BestFitness { get; init; }
    /// <summary>Gets the statistics captured when the run completed.</summary>
    public required OptimizationRunStatistics Statistics { get; init; }
    /// <summary>Gets the decision that ended the run.</summary>
    public required StoppingDecision StopDecision { get; init; }
    /// <summary>Gets the seed used to initialize the run's random stream.</summary>
    public required ulong Seed { get; init; }
    /// <summary>Gets the identifier of the configured random-source factory.</summary>
    public required string RandomSourceId { get; init; }
}