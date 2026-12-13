using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.AntColony; // Keep the following types in the MetaheuristicsPlatform.Algorithms.AntColony namespace.

/// <summary>Allocation-free cursor over feasible construction components for one ant.</summary>
public interface IAntColonyCandidateEnumerator<TComponent> // Define the contract that implementations of IAntColonyCandidateEnumerator must supply.
{ // Keep the implementation and owned state for IAntColonyCandidateEnumerator within this type.
    /// <summary>Moves to the next feasible construction component.</summary>
    bool MoveNext(out TComponent component); // Moves to the next feasible construction component.
} // End the scope of the members that make up IAntColonyCandidateEnumerator.

/// <summary>
/// Domain contract used by the generic Ant System construction engine.
/// The model owns feasibility, heuristic information and the mapping from a
/// construction decision to its pheromone-memory key.
/// </summary>
public interface IAntColonyConstructionModel< // Define the contract that implementations of IAntColonyConstructionModel must supply.
    TSolution, // Keep the implementation generic over TSolution.
    TComponent, // Keep the implementation generic over TComponent.
    TPheromoneKey, // Keep the implementation generic over TPheromoneKey.
    TEnumerator> // Keep the implementation generic over TEnumerator.
    where TPheromoneKey : notnull // Require TPheromoneKey to satisfy the operations used by this generic implementation.
    where TEnumerator : struct, IAntColonyCandidateEnumerator<TComponent> // Require TEnumerator to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for IAntColonyConstructionModel within this type.
    /// <summary>Creates a fresh empty/partial solution for one ant.</summary>
    TSolution CreateInitialSolution( // Creates a fresh empty/partial solution for one ant.
        IOptimizationProblem<TSolution> problem, // Use the problem definition supplied by the caller.
        IRandomSource random); // Use the supplied random stream so this operation participates in the caller's stochastic sequence.

    /// <summary>Returns whether the partial solution is complete.</summary>
    bool IsComplete( // Returns whether the partial solution is complete.
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        IOptimizationProblem<TSolution> problem); // Use the problem definition supplied by the caller.

    /// <summary>Creates a fresh cursor over feasible next components.</summary>
    TEnumerator GetCandidateEnumerator( // Creates a fresh cursor over feasible next components.
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        IOptimizationProblem<TSolution> problem); // Use the problem definition supplied by the caller.

    /// <summary>
    /// Maps one feasible decision to the pheromone-memory key reinforced when that
    /// decision belongs to a completed ant solution.
    /// </summary>
    TPheromoneKey GetPheromoneKey( // Expose the result of get pheromone key through the TPheromoneKey contract.
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        in TComponent component, // Receive the component through the TComponent contract.
        IOptimizationProblem<TSolution> problem); // Use the problem definition supplied by the caller.

    /// <summary>
    /// Returns the strictly-positive domain heuristic information eta for this
    /// decision when beta is positive.
    /// </summary>
    double EvaluateHeuristic( // Expose the result of evaluate heuristic through the double contract.
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        in TComponent component, // Receive the component through the TComponent contract.
        IOptimizationProblem<TSolution> problem); // Use the problem definition supplied by the caller.

    /// <summary>Applies the selected construction component to the owned partial solution.</summary>
    void ApplyComponent( // Applies the selected construction component to the owned partial solution.
        ref TSolution solution, // Allow this operation to update the caller's incumbent solution reference or value.
        in TComponent component, // Receive the component through the TComponent contract.
        IOptimizationProblem<TSolution> problem); // Use the problem definition supplied by the caller.
} // End the scope of the members that make up IAntColonyConstructionModel.

/// <summary>Result of one ant construction.</summary>
public readonly record struct AntColonyConstructionResult<TSolution, TPheromoneKey>( // Keep the supplied values together in the AntColonyConstructionResult record.
    TSolution Solution, // Receive the solution through the TSolution contract.
    IReadOnlyList<TPheromoneKey> PheromoneKeys, // Receive the pheromone keys through the IReadOnlyList<TPheromoneKey> contract.
    int ConstructionSteps, // Receive the construction steps through the int contract.
    long TransitionEvaluations) // Receive the transition evaluations through the long contract.
    where TPheromoneKey : notnull; // Require TPheromoneKey to satisfy the operations used by this generic implementation.

/// <summary>Computes the non-negative pheromone deposit assigned to one completed ant.</summary>
public interface IAntSystemDepositPolicy<TSolution> // Define the contract that implementations of IAntSystemDepositPolicy must supply.
{ // Keep the implementation and owned state for IAntSystemDepositPolicy within this type.
    /// <summary>Stable component identifier.</summary>
    string Id { get; } // Stable component identifier.

    /// <summary>Returns the deposit multiplier applied to every used pheromone key.</summary>
    double GetDeposit( // Returns the deposit multiplier applied to every used pheromone key.
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        double objective, // Use the objective value supplied by the caller.
        int antIndex, // Use the caller's ant index to scope this operation.
        int antCount, // Use the caller's ant count to scope this operation.
        IOptimizationProblem<TSolution> problem); // Use the problem definition supplied by the caller.
} // End the scope of the members that make up IAntSystemDepositPolicy.
