namespace MetaheuristicsPlatform.Evaluation; // Keep the following types in the MetaheuristicsPlatform.Evaluation namespace.

/// <summary>Computes the objective/fitness of a decoded solution.</summary>
/// <typeparam name="TSolution">Decoded problem representation accepted by the objective.</typeparam>
public interface ISolutionEvaluator<in TSolution> // Define the contract that implementations of ISolutionEvaluator must supply.
{ // Keep the implementation and owned state for ISolutionEvaluator within this type.
    /// <summary>Obtains the objective value for one decoded solution.</summary>
    /// <param name="solution">Problem solution to evaluate.</param>
    /// <param name="cancellationToken">Token the objective evaluation can observe.</param>
    /// <returns>The solution's objective value.</returns>
    double Evaluate( // Obtains the objective value for one decoded solution.
        TSolution solution, // Problem solution to evaluate.
        CancellationToken cancellationToken = default); // Token the objective evaluation can observe.
} // End the scope of the members that make up ISolutionEvaluator.