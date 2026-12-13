using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.Constructive;

/// <summary>
/// Domain distance used by path relinking.
/// Zero means that the two solutions expose the same path-relinking attributes.
/// </summary>
public interface IPathRelinkingDistance<TSolution>
{ // Keep the implementation and owned state for IPathRelinkingDistance within this type.
    /// <summary>Returns a finite non-negative integral distance between two solutions.</summary>
    int GetDistance( // Returns a finite non-negative integral distance between two solutions.
        in TSolution first,
        in TSolution second,
        IOptimizationProblem<TSolution> problem); // Use the problem definition supplied by the caller.
} // End the scope of the members that make up IPathRelinkingDistance.

/// <summary>
/// Enumerates moves that introduce attributes of a guiding solution into the current solution.
/// Implementations should expose only target-directed moves. The generic engine verifies that
/// the selected move strictly decreases the configured path distance.
/// </summary>
public interface IPathRelinkingNeighborhood<
    TSolution,
    TMove,
    TEnumerator>
    where TEnumerator : struct, INeighborhoodEnumerator<TMove>
{ // Keep the implementation and owned state for IPathRelinkingNeighborhood within this type.
    /// <summary>Creates an allocation-free cursor over target-directed path moves.</summary>
    TEnumerator GetEnumerator( // Creates an allocation-free cursor over target-directed path moves.
        in TSolution current, // Use the incumbent solution supplied by the caller.
        in TSolution guiding,
        IOptimizationProblem<TSolution> problem); // Use the problem definition supplied by the caller.
} // End the scope of the members that make up IPathRelinkingNeighborhood.

/// <summary>Result of one path-relinking invocation.</summary>
public readonly record struct PathRelinkingProcedureResult<TSolution>(
    TSolution BestSolution,
    double BestFitness,
    int PathSteps,
    long CandidateEvaluations,
    bool ReachedGuidingSolution,
    StoppingDecision StoppingDecision);

/// <summary>
/// Reusable path-relinking procedure. It shares the active OptimizationContext so objective
/// probes, callbacks, stopping and best-so-far promotion remain globally exact.
/// </summary>
public interface IPathRelinkingProcedure<TSolution>
{ // Keep the implementation and owned state for IPathRelinkingProcedure within this type.
    /// <summary>Explores a path from an initiating solution toward a guiding elite solution.</summary>
    PathRelinkingProcedureResult<TSolution> Relink( // Explores a path from an initiating solution toward a guiding elite solution.
        in TSolution initiatingSolution,
        double initiatingFitness,
        in TSolution guidingSolution,
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        int maximumPathSteps,
        CancellationToken cancellationToken); // Receive the cancellation signal owned by the caller.
} // End the scope of the members that make up IPathRelinkingProcedure.

/// <summary>
/// Optional advanced capability implemented by procedures that support direction,
/// mixed trajectories, truncation and greedy-randomized move selection. The guiding
/// fitness is supplied explicitly so backward and mixed strategies never re-evaluate
/// an elite endpoint merely to recover a value already known by the elite pool.
/// </summary>
public interface IAdvancedPathRelinkingProcedure<TSolution> :
    IPathRelinkingProcedure<TSolution>
{ // Keep the implementation and owned state for IAdvancedPathRelinkingProcedure within this type.
    /// <summary>Explores one or more paths according to the supplied execution policies.</summary>
    PathRelinkingProcedureResult<TSolution> RelinkAdvanced( // Explores one or more paths according to the supplied execution policies.
        in TSolution initiatingSolution,
        double initiatingFitness,
        in TSolution guidingSolution,
        double guidingFitness,
        PathRelinkingExecutionOptions executionOptions, // Use the configured execution controls supplied by the caller.
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        int maximumPathSteps,
        CancellationToken cancellationToken); // Receive the cancellation signal owned by the caller.
} // End the scope of the members that make up IAdvancedPathRelinkingProcedure.