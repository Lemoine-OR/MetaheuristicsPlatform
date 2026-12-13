namespace MetaheuristicsPlatform.Evaluation;

/// <summary>Computes the objective/fitness of a decoded solution.</summary>
/// <typeparam name="TSolution">Decoded problem representation accepted by the objective.</typeparam>
public interface ISolutionEvaluator<in TSolution>
{
    /// <summary>Obtains the objective value for one decoded solution.</summary>
    /// <param name="solution">Problem solution to evaluate.</param>
    /// <param name="cancellationToken">Token the objective evaluation can observe.</param>
    /// <returns>The solution's objective value.</returns>
    double Evaluate( // Obtains the objective value for one decoded solution.
        TSolution solution, // Problem solution to evaluate.
        CancellationToken cancellationToken = default); // Token the objective evaluation can observe.
}