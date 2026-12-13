using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Core; // Keep the following types in the MetaheuristicsPlatform.Core namespace.

/// <summary>
/// Standard result returned by a metaheuristic run.
/// </summary>
/// <typeparam name="TSolution">Solution representation.</typeparam>
public sealed record OptimizationResult<TSolution> // Group the inputs or result fields represented by OptimizationResult.
{ // Keep the implementation and owned state for OptimizationResult within this type.
    /// <summary>Gets the descriptor of the algorithm that produced the result.</summary>
    public required MetaheuristicDescriptor Algorithm { get; init; } // Gets the descriptor of the algorithm that produced the result.
    /// <summary>Gets the best solution recorded by the run.</summary>
    public required TSolution BestSolution { get; init; } // Gets the best solution recorded by the run.
    /// <summary>Gets the objective associated with the recorded best solution.</summary>
    public required double BestFitness { get; init; } // Gets the objective associated with the recorded best solution.
    /// <summary>Gets the statistics captured when the run completed.</summary>
    public required OptimizationRunStatistics Statistics { get; init; } // Gets the statistics captured when the run completed.
    /// <summary>Gets the decision that ended the run.</summary>
    public required StoppingDecision StopDecision { get; init; } // Gets the decision that ended the run.
    /// <summary>Gets the seed used to initialize the run's random stream.</summary>
    public required ulong Seed { get; init; } // Gets the seed used to initialize the run's random stream.
    /// <summary>Gets the identifier of the configured random-source factory.</summary>
    public required string RandomSourceId { get; init; } // Gets the identifier of the configured random-source factory.
} // End the scope of the members that make up OptimizationResult.