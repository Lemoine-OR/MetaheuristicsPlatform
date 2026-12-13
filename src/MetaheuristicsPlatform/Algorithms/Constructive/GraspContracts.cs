using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Constructive; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constructive namespace.

/// <summary>Direction in which the domain-defined GRASP greedy score is better.</summary>
public enum GraspGreedyScoreSense // Direction in which the domain-defined GRASP greedy score is better.
{ // Group the supported values of GraspGreedyScoreSense.
    /// <summary>Lower greedy scores are preferred.</summary>
    Minimize = 0, // Lower greedy scores are preferred.

    /// <summary>Higher greedy scores are preferred.</summary>
    Maximize = 1 // Higher greedy scores are preferred.
} // Close the set of named values used by this enumeration.

/// <summary>Allocation-free cursor over constructive GRASP candidates.</summary>
public interface IGraspCandidateEnumerator<TCandidate> // Define the contract that implementations of IGraspCandidateEnumerator must supply.
{ // Keep the implementation and owned state for IGraspCandidateEnumerator within this type.
    /// <summary>Moves to the next candidate.</summary>
    bool MoveNext(out TCandidate candidate); // Moves to the next candidate.
} // End the scope of the members that make up IGraspCandidateEnumerator.

/// <summary>
/// Domain model used by the canonical GRASP construction engine.
/// Scores are recomputed after every accepted component, which preserves the adaptive
/// part of Greedy Randomized Adaptive Search Procedures.
/// </summary>
public interface IGraspConstructionModel< // Define the contract that implementations of IGraspConstructionModel must supply.
    TSolution, // Keep the implementation generic over TSolution.
    TCandidate, // Keep the implementation generic over TCandidate.
    TEnumerator> // Keep the implementation generic over TEnumerator.
    where TEnumerator : struct, IGraspCandidateEnumerator<TCandidate> // Require TEnumerator to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for IGraspConstructionModel within this type.
    /// <summary>Gets whether lower or higher greedy scores are preferred.</summary>
    GraspGreedyScoreSense GreedyScoreSense { get; } // Gets whether lower or higher greedy scores are preferred.

    /// <summary>Creates the initial partial solution for one GRASP construction.</summary>
    TSolution CreateInitialSolution( // Creates the initial partial solution for one GRASP construction.
        IOptimizationProblem<TSolution> problem, // Use the problem definition supplied by the caller.
        IRandomSource random); // Use the supplied random stream so this operation participates in the caller's stochastic sequence.

    /// <summary>Returns whether the partial solution is complete and ready for objective evaluation.</summary>
    bool IsComplete( // Returns whether the partial solution is complete and ready for objective evaluation.
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        IOptimizationProblem<TSolution> problem); // Use the problem definition supplied by the caller.

    /// <summary>Creates a fresh candidate cursor for the current partial solution.</summary>
    TEnumerator GetCandidateEnumerator( // Creates a fresh candidate cursor for the current partial solution.
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        IOptimizationProblem<TSolution> problem); // Use the problem definition supplied by the caller.

    /// <summary>
    /// Computes the domain-owned greedy score of one candidate against the current partial solution.
    /// The score must be finite and side-effect free.
    /// </summary>
    double EvaluateGreedyScore( // Expose the result of evaluate greedy score through the double contract.
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        in TCandidate candidate, // Use the candidate solution supplied by the caller.
        IOptimizationProblem<TSolution> problem); // Use the problem definition supplied by the caller.

    /// <summary>Applies the selected construction component to the owned partial solution.</summary>
    void ApplyCandidate( // Applies the selected construction component to the owned partial solution.
        ref TSolution solution, // Allow this operation to update the caller's incumbent solution reference or value.
        in TCandidate candidate, // Use the candidate solution supplied by the caller.
        IOptimizationProblem<TSolution> problem); // Use the problem definition supplied by the caller.
} // End the scope of the members that make up IGraspConstructionModel.

/// <summary>Result of one canonical GRASP construction phase.</summary>
public readonly record struct GraspConstructionResult<TSolution>( // Keep the supplied values together in the GraspConstructionResult record.
    TSolution Solution, // Receive the solution through the TSolution contract.
    int ConstructionSteps, // Receive the construction steps through the int contract.
    long GreedyScoreEvaluations); // Receive the greedy score evaluations through the long contract.

/// <summary>Reusable GRASP construction procedure.</summary>
public interface IGraspConstructionProcedure<TSolution> // Define the contract that implementations of IGraspConstructionProcedure must supply.
{ // Keep the implementation and owned state for IGraspConstructionProcedure within this type.
    /// <summary>Builds one complete randomized greedy solution.</summary>
    GraspConstructionResult<TSolution> Construct( // Builds one complete randomized greedy solution.
        IOptimizationProblem<TSolution> problem, // Use the problem definition supplied by the caller.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        double alpha, // Receive the alpha through the double contract.
        int maximumConstructionSteps, // Receive the maximum construction steps through the int contract.
        CancellationToken cancellationToken); // Receive the cancellation signal owned by the caller.
} // End the scope of the members that make up IGraspConstructionProcedure.
