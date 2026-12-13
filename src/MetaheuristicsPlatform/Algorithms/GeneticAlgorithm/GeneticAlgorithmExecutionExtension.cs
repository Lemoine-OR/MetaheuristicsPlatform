using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.GeneticAlgorithm; // Keep the following types in the MetaheuristicsPlatform.Algorithms.GeneticAlgorithm namespace.

/// <summary>
/// Internal generation-level extension point shared by the canonical GA and hybrid
/// population algorithms. The public GA runs with no extension.
/// </summary>
internal interface IGeneticAlgorithmExecutionExtension<TSolution> // Define the contract that implementations of IGeneticAlgorithmExecutionExtension must supply.
{ // Keep the implementation and owned state for IGeneticAlgorithmExecutionExtension within this type.
    /// <summary>Maps canonical GA execution counters to the algorithm-specific callback state.</summary>
    object CreateAlgorithmState(in GeneticAlgorithmState state); // Maps canonical GA execution counters to the algorithm-specific callback state.

    /// <summary>
    /// Applies an optional post-generation transformation after all offspring have been
    /// evaluated and before generational replacement becomes visible to the next iteration.
    /// </summary>
    StoppingDecision ProcessCompletedGeneration( // Expose the result of process completed generation through the StoppingDecision contract.
        List<GeneticPopulationMember<TSolution>> nextPopulation, // Receive the next population through the List<GeneticPopulationMember<TSolution>> contract.
        in GeneticAlgorithmState state, // Use the current algorithm state supplied by the caller.
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        CancellationToken cancellationToken); // Receive the cancellation signal owned by the caller.

    /// <summary>Receives the final global-improvement outcome of a completed generation.</summary>
    void CompleteGeneration(bool improvedGlobalBest); // Receives the final global-improvement outcome of a completed generation.
} // End the scope of the members that make up IGeneticAlgorithmExecutionExtension.
